using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RTPM.RunProfile
{
    /// <summary>
    /// UISYS 원시 XLS의 시간 및 온도 셀을 해독합니다.
    /// 일반 Excel 형식은 기존 가져오기 경로에서 처리합니다.
    /// </summary>
    // Record layouts: https://github.com/python-excel/xlrd/blob/master/xlrd/sheet.py
    internal static class UisysLegacyXlsReader
    {
        /// <summary>
        /// UISYS 원시 XLS의 기록 시간과 온도 채널을 검증하여 읽습니다.
        /// </summary>
        internal static bool TryRead(string filename, out object[,] values)
        {
            values = null;
            using (var stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var reader = new BinaryReader(stream))
            {
                if (stream.Length < 4) return false;
                if (reader.ReadUInt16() != 0x0809 || reader.ReadUInt16() != 8) return false;
                if (stream.Length < 12) throw new InvalidDataException("Truncated UISYS XLS BOF record.");
                if (reader.ReadUInt16() != 0 || reader.ReadUInt16() != 0x0010 || reader.ReadUInt32() != 0)
                    throw new InvalidDataException("Unsupported UISYS raw XLS BOF record.");

                var cells = new Dictionary<int, object>();
                int lastRow = -1;
                int lastColumn = -1;
                bool ended = false;
                while (stream.Position < stream.Length)
                {
                    if (stream.Length - stream.Position < 4) throw new InvalidDataException("Truncated UISYS XLS record header.");
                    ushort type = reader.ReadUInt16();
                    ushort length = reader.ReadUInt16();
                    if (length > stream.Length - stream.Position) throw new InvalidDataException("Truncated UISYS XLS record.");
                    if (type == 0x000a)
                    {
                        if (length != 0 || stream.Position != stream.Length) throw new InvalidDataException("Invalid UISYS XLS EOF record.");
                        ended = true;
                        break;
                    }
                    byte[] data = reader.ReadBytes(length);
                    if ((type != 0x0203 && type != 0x0204) || length < 6)
                        throw new InvalidDataException("Unsupported UISYS raw XLS record.");
                    int row = BitConverter.ToUInt16(data, 0);
                    int column = BitConverter.ToUInt16(data, 2);
                    if (column > 16) throw new InvalidDataException("Unsupported UISYS XLS column.");
                    object value;
                    if (type == 0x0203)
                    {
                        if (row == 0 || length != 14) throw new InvalidDataException("Invalid UISYS XLS NUMBER record.");
                        double number = BitConverter.ToDouble(data, 6);
                        if (double.IsNaN(number) || double.IsInfinity(number)) throw new InvalidDataException("Invalid UISYS XLS numeric cell.");
                        value = number;
                    }
                    else
                    {
                        if (row != 0 || length < 8 || length > 12 || BitConverter.ToUInt16(data, 6) != length - 8)
                            throw new InvalidDataException("Invalid UISYS XLS LABEL record.");
                        value = Encoding.ASCII.GetString(data, 8, length - 8);
                    }
                    int key = (row << 5) + column;
                    if (cells.ContainsKey(key)) throw new InvalidDataException("Duplicate UISYS XLS cell.");
                    cells.Add(key, value);
                    lastRow = Math.Max(lastRow, row);
                    lastColumn = Math.Max(lastColumn, column);
                }
                if (!ended || lastRow < 2 || lastColumn < 1) throw new InvalidDataException("Incomplete UISYS XLS profile.");
                values = new object[lastRow + 1, lastColumn + 1];
                for (int row = 0; row <= lastRow; row++)
                {
                    for (int column = 0; column <= lastColumn; column++)
                    {
                        object value;
                        if (!cells.TryGetValue((row << 5) + column, out value)) throw new InvalidDataException("Missing UISYS XLS cell.");
                        if (row == 0)
                        {
                            string expected = column == 0 ? "Sec" : "Ch" + column;
                            if (!string.Equals(value as string, expected, StringComparison.OrdinalIgnoreCase))
                                throw new InvalidDataException("Invalid UISYS XLS channel header.");
                        }
                        else if (!(value is double)) throw new InvalidDataException("Non-numeric UISYS XLS profile cell.");
                        values[row, column] = value;
                    }
                }
                GetSamplingTime(values, 0, 1, lastColumn);
                return true;
            }
        }

        /// <summary>
        /// 기록 시간이 일정하게 증가하는지 확인하고 샘플 간격을 구합니다.
        /// </summary>
        internal static double GetSamplingTime(object[,] values, int timeColumn, int firstChannel, int lastChannel)
        {
            int firstRow = values.GetLowerBound(0) + 1;
            int lastRow = values.GetUpperBound(0);
            if (lastRow <= firstRow || timeColumn < values.GetLowerBound(1) || timeColumn > values.GetUpperBound(1) || firstChannel < values.GetLowerBound(1) || lastChannel < firstChannel || lastChannel > values.GetUpperBound(1))
                throw new InvalidDataException("UISYS profile requires time and temperature samples.");
            string timeHeader = NormalizeHeader(Convert.ToString(values[firstRow - 1, timeColumn]));
            if (timeHeader != "Sec") throw new InvalidDataException("UISYS profile has no elapsed time header.");
            for (int column = firstChannel; column <= lastChannel; column++)
            {
                string header = NormalizeHeader(Convert.ToString(values[firstRow - 1, column]));
                int number = column - firstChannel + 1;
                if (header != "Ch" + number && header != "TC" + number && header != "Sensor" + number)
                    throw new InvalidDataException("UISYS channels must have consecutive numbered headers.");
            }
            double interval = 0;
            double previous = 0;
            for (int row = firstRow; row <= lastRow; row++)
            {
                double time = ReadFinite(values[row, timeColumn]);
                if (row > firstRow)
                {
                    double delta = time - previous;
                    if (double.IsNaN(delta) || double.IsInfinity(delta) || delta <= 0 || (interval > 0 && Math.Abs(delta - interval) > 0.000001))
                        throw new InvalidDataException("UISYS elapsed times must increase at a constant interval.");
                    if (interval == 0) interval = delta;
                }
                for (int column = firstChannel; column <= lastChannel; column++) ReadFinite(values[row, column]);
                previous = time;
            }
            return interval;
        }

        /// <summary>
        /// 기록 시간과 온도 채널의 머리글 표기를 정규화합니다.
        /// </summary>
        internal static string NormalizeHeader(string value)
        {
            value = (value ?? "").Trim();
            if (string.Equals(value, "Sec", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "Seconds", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "Time(sec)", StringComparison.OrdinalIgnoreCase)) return "Sec";
            foreach (string prefix in new[] { "Ch", "TC", "Sensor" })
                if (value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return prefix + value.Substring(prefix.Length);
            return value;
        }

        private static double ReadFinite(object value)
        {
            if (value == null) throw new InvalidDataException("Missing UISYS profile sample.");
            double number;
            try { number = Convert.ToDouble(value); }
            catch (Exception ex) when (ex is FormatException || ex is InvalidCastException || ex is OverflowException)
            { throw new InvalidDataException("Invalid UISYS profile sample.", ex); }
            if (double.IsNaN(number) || double.IsInfinity(number)) throw new InvalidDataException("Invalid UISYS profile sample.");
            return number;
        }
    }
}