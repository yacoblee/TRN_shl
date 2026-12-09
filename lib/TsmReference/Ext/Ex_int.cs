using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference 
{
    public static class Ex_int
    {
        public static T ToEnum<T>(this int src) where T : Enum
        {
            return (T)Enum.ToObject(typeof(T), src);
        }
        
        public static string ToHex(this int src, int digit = 4)
        {
            var hex = src >= 0 ? src.ToString($"X{digit}") : ((short)src).ToString($"X{digit}");

            return hex.PadLeft(digit, '0').Substring(hex.Length - digit, digit);
        }
        
        public static string ToBin(this int dec, int digit = 4)
        {
            return Convert.ToString(dec, 2).PadLeft(digit, '0');
        }
        
        public static bool IsBitOn(this int val, int bit)
        {
            int num = 1 << bit;
            return (val & num) == num;
        }
        
        public static int SetBit(this int val, int bit)
        {
            return val | (1 << bit);
        }

        public static int SetBit(this int src, params int[] bit)
        {
            int rst = src;
            for (var i = 0; i < bit?.Length; i++)
            {
                rst = rst.SetBit(bit[i]);
            }
            return rst;
        }
        
        public static int ResetBit(this int val, int bit)
        {
            int ret = val & (~(1 << bit));
            return ret;
        }

        public static int ResetBit(this int src, params int[] bit)
        {
            int rst = src;
            for (var i = 0; i < bit?.Length; i++)
            {
                rst = rst.ResetBit(bit[i]);
            }
            return rst;
        }

        public static bool XOR(this int val, int dst, int bit)
        {
            return val.IsBitOn(bit) ^ dst.IsBitOn(bit);
        }

        public static int SetBit(this int val, bool on, params int[] bits)
        {
            var returnValue = val;

            for (int i = 0; i < bits?.Length; i++)
            {
                returnValue = on ? returnValue.SetBit(bits[i]) : returnValue.ResetBit(bits[i]);
            }

            return returnValue;
        }

        public static bool IsBitOn(this int val, Enum _enum)
        {
            int bit = _enum.ToInt();
            int num = 1 << bit;
            return (val & num) == num;
        }

        public static int SetBit(this int val, Enum _enum)
        {
            int bit = _enum.ToInt();
            return val | (1 << bit);
        }

        public static int SetBit(this int val, Enum _enum, bool on)
        {
            int bit = _enum.ToInt();
            return on ? val.SetBit(bit) : val.ResetBit(bit);
        }

        public static int SetBit(this int src, params Enum[] _enum)
        {
            int rst = src;
            for (var i = 0; i < _enum?.Length; i++)
            {
                int bit = _enum[i].ToInt();
                rst = rst.SetBit(bit);
            }
            return rst;
        }

        public static int ResetBit(this int src, params Enum[] _enum)
        {
            int rst = src;
            for (var i = 0; i < _enum?.Length; i++)
            {
                int bit = _enum[i].ToInt();
                rst = rst.ResetBit(bit);
            }
            return rst;
        }

        public static int ResetBit(this int val, Enum _enum)
        {
            int bit = _enum.ToInt();
            int ret = val & (~(1 << bit));
            return ret;
        }

        public static bool InBoundary(this int dst, int min, int max)
        {
            return min < dst && dst < max;
        }

        public static bool InRange(this int dst, int min, int max)
        {
            return min <= dst && dst <= max;
        }

        public static bool OutOfRange(this int value, int min, int max)
        {
            return max < value || value < min;
        }

        public static bool Inside(this int dst, int st, int length)
        {
            return (st <= dst) && (dst < (st + length));
        }

        public static bool Inside(this int dst, Enum st, int length)
        {
            var st1 = st.ToInt();
            return (st1 <= dst) && (dst < (st1 + length));
        }

        public static bool Inside(this int dst, int length)
        {
            return 0 <= dst && dst < length;
        }

        public static bool Equal(this int val, Enum _enum)
        {
            return val == _enum.ToInt();
        }

        public static string ToFixString(this int src, int length)
        {
            var str = src.ToString();

            if (string.IsNullOrEmpty(str))
                return "".PadLeft(length, '0');

            return str.Length > length ? str.Substring(0, length) : str.PadLeft(length, '0');
        }

        public static bool IsOdd(this int num)
        {
            return num % 2 != 0;
        }

        public static bool IsEven(this int num)
        {
            return num % 2 == 0;
        }

        public static BitArray IntToBitArray(this int value)
        {
            return new BitArray(BitConverter.GetBytes(value));
        }

        public static int BitArrayToInt(this BitArray bitArray)
        {
            if (bitArray.Length > 32) {
                return default;
            }

            var array = new int[1];
            bitArray.CopyTo(array, 0);

            return array[0];
        }

        public static BitArray UshortToBitArray(this ushort value)
        {
            return new BitArray(BitConverter.GetBytes(value));
        }
    }
}
