using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DktSecsGem.SelfTest.Wire
{
    internal sealed class SecsItem
    {
        public byte Format { get; private set; }
        public object Value { get; private set; }
        public IList<SecsItem> Children { get; private set; }

        private SecsItem(byte format, object value, IList<SecsItem> children)
        {
            Format = format;
            Value = value;
            Children = children ?? new List<SecsItem>().AsReadOnly();
        }

        public bool IsList { get { return Format == 0x00; } }

        public long AsInt64()
        {
            if (Value is byte) return (byte)Value;
            if (Value is sbyte) return (sbyte)Value;
            if (Value is ushort) return (ushort)Value;
            if (Value is short) return (short)Value;
            if (Value is uint) return (uint)Value;
            if (Value is int) return (int)Value;
            if (Value is ulong) return checked((long)(ulong)Value);
            if (Value is long) return (long)Value;
            throw new InvalidOperationException("SECS item is not an integer scalar (format 0x" + Format.ToString("X2") + ").");
        }

        public static SecsItem Parse(byte[] bytes)
        {
            if (bytes == null) throw new ArgumentNullException("bytes");
            var offset = 0;
            var item = Parse(bytes, ref offset);
            if (offset != bytes.Length) throw new InvalidOperationException("Trailing SECS-II bytes: " + (bytes.Length - offset));
            return item;
        }

        private static SecsItem Parse(byte[] bytes, ref int offset)
        {
            if (offset >= bytes.Length) throw new InvalidOperationException("Missing SECS-II item header.");
            var header = bytes[offset++];
            var format = (byte)(header & 0xFC);
            var lengthBytes = header & 0x03;
            if (lengthBytes < 1 || lengthBytes > 3) throw new InvalidOperationException("Invalid SECS-II length byte count.");
            if (offset + lengthBytes > bytes.Length) throw new InvalidOperationException("Truncated SECS-II length.");
            var length = 0;
            for (var i = 0; i < lengthBytes; i++) length = (length << 8) | bytes[offset++];

            if (format == 0x00)
            {
                var children = new List<SecsItem>();
                for (var i = 0; i < length; i++) children.Add(Parse(bytes, ref offset));
                return new SecsItem(format, null, children.AsReadOnly());
            }

            if (offset + length > bytes.Length) throw new InvalidOperationException("Truncated SECS-II value.");
            object value;
            switch (format)
            {
                case 0x20: value = Slice(bytes, offset, length); break;
                case 0x24: value = length == 1 ? (object)(bytes[offset] != 0) : Slice(bytes, offset, length); break;
                case 0x40: value = Encoding.ASCII.GetString(bytes, offset, length); break;
                case 0x64: value = length == 1 ? (object)unchecked((sbyte)bytes[offset]) : Slice(bytes, offset, length); break;
                case 0x68: value = length == 2 ? (object)(short)ReadUnsigned(bytes, offset, 2) : Slice(bytes, offset, length); break;
                case 0x70: value = length == 4 ? (object)(int)ReadUnsigned(bytes, offset, 4) : Slice(bytes, offset, length); break;
                case 0x90: value = length == 4 ? (object)ReadFloat4(bytes, offset) : Slice(bytes, offset, length); break;
                case 0xA4: value = length == 1 ? (object)bytes[offset] : Slice(bytes, offset, length); break;
                case 0xA8: value = length == 2 ? (object)(ushort)ReadUnsigned(bytes, offset, 2) : Slice(bytes, offset, length); break;
                case 0xB0: value = length == 4 ? (object)(uint)ReadUnsigned(bytes, offset, 4) : Slice(bytes, offset, length); break;
                default: value = Slice(bytes, offset, length); break;
            }
            offset += length;
            return new SecsItem(format, value, null);
        }

        public string ToSml()
        {
            var builder = new StringBuilder();
            AppendSml(builder, 0);
            return builder.ToString();
        }

        private void AppendSml(StringBuilder builder, int depth)
        {
            var indent = new string(' ', depth * 2);
            if (IsList)
            {
                builder.Append(indent).Append("<L[").Append(Children.Count).AppendLine("]");
                foreach (var child in Children) child.AppendSml(builder, depth + 1);
                builder.Append(indent).AppendLine(">");
                return;
            }
            builder.Append(indent).Append('<').Append(FormatName(Format)).Append(' ');
            if (Value is string) builder.Append('"').Append((string)Value).Append('"');
            else if (Value is byte[]) builder.Append(BitConverter.ToString((byte[])Value).Replace("-", " "));
            else if (Value is float) builder.Append(((float)Value).ToString("R", CultureInfo.InvariantCulture));
            else builder.Append(Convert.ToString(Value, CultureInfo.InvariantCulture));
            builder.AppendLine(">");
        }

        private static string FormatName(byte format)
        {
            switch (format)
            {
                case 0x20: return "B"; case 0x24: return "BOOLEAN"; case 0x40: return "A";
                case 0x64: return "I1"; case 0x68: return "I2"; case 0x70: return "I4";
                case 0x90: return "F4"; case 0xA4: return "U1"; case 0xA8: return "U2"; case 0xB0: return "U4";
                default: return "FORMAT_" + format.ToString("X2");
            }
        }

        private static byte[] Slice(byte[] bytes, int offset, int length)
        {
            var result = new byte[length];
            Buffer.BlockCopy(bytes, offset, result, 0, length);
            return result;
        }

        private static ulong ReadUnsigned(byte[] bytes, int offset, int count)
        {
            ulong value = 0;
            for (var i = 0; i < count; i++) value = (value << 8) | bytes[offset + i];
            return value;
        }

        private static float ReadFloat4(byte[] bytes, int offset)
        {
            var value = new byte[4];
            Buffer.BlockCopy(bytes, offset, value, 0, 4);
            if (BitConverter.IsLittleEndian) Array.Reverse(value);
            return BitConverter.ToSingle(value, 0);
        }
    }
}
