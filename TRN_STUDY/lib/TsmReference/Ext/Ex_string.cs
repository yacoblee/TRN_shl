using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Drawing;
using Newtonsoft.Json;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Globalization;
using System.Reflection;
using System.Collections;
using System.IO;

namespace TsmReference
{
    public static partial class EX
    {
        public static void OutputString(this string s, string msg)
        {
            Console.WriteLine("[{0}] {1}", s, msg);
        }
        
        public static bool IsInteger(this string s)
        {
            int ret;

            if (int.TryParse(s, out ret))
                return true;

            return false;
        }
        
        public static bool IsDigit(this string src)
        {
            return src.ToUpper().All(x => ('0' <= x && x <= '9') || x == '.' || x == '-') && src.LastIndexOf('-') < 1 && src.LastIndexOf('.') > 0;
        }
        
        public static decimal ToDecimal(this string src)
        {
            decimal retVal;
            decimal.TryParse(src, out retVal);
            return retVal;
        }

        public static decimal ToDecimal(this string src, decimal min, decimal max)
        {
            decimal retVal;
            decimal.TryParse(src, out retVal);
            retVal = retVal < min ? min :
                retVal > max ? max :
                retVal;
            return retVal;
        }

        public static int ToInt(this string dec)
        {
            double.TryParse(dec, out double val);

            return (int) val;
        }

        public static int ToInt(this string dec, int lcl, int ucl)
        {
            int.TryParse(dec, out int val);

            if (val < lcl)
            {
                val = lcl;
            }
            if (ucl < val)
            {
                val = ucl;
            }

            return val;
        }

        public static int ToInt(this char dec)
        {
            double.TryParse($"{dec}", out double val);
            return (int) val;
        }
        
        public static byte HexToByte(this string src)
        {
            return Convert.ToByte(src, 16);
        }
        
        public static byte[] HexToBytes(this string word)
        {
            if (word.IsNullOrEmpty())
                return null;
            if (word.Length < 4)
                return null;

            var temp = word.Substring(0, 4);

            return new byte[]
            {
                temp.Substring(2, 2).HexToByte(),
                temp.Substring(0, 2).HexToByte(),
            };
        }
        
        public static byte[] HexsToBytes(this string word)
        {
            if (string.IsNullOrEmpty(word))
                return null;

            var bytes = new byte[word.Length / 2];

            var edIdx = bytes.Length - 1;
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[edIdx - i] = word.Substring(i * 2, 2).HexToByte();
            }

            return bytes;
        }
        
        public static double ToDouble(this string dec)
        {
            double retVal;
            double.TryParse(dec, out retVal);
            return retVal;
        }

        public static double ToDouble(this string dec, double min, double max)
        {
            double retVal;
            double.TryParse(dec, out retVal);
            retVal = retVal < min ? min :
                retVal > max ? max :
                retVal;

            return retVal;
        }

        public static float ToFloat(this string dec)
        {
            float retVal;
            float.TryParse(dec, out retVal);

            return retVal;
        }

        public static float ToFloat(this string dec, float min, float max)
        {
            float retVal;
            float.TryParse(dec, out retVal);

            retVal = retVal < min ? min :
                retVal > max ? max :
                retVal;

            return retVal;
        }

        public static int[] HexsToInts(this string hexs)
        {
            var ints = new List<int>();

            if (hexs.Length % 4 == 0)
            {
                for (int i = 0; i < hexs.Length; i += 4)
                {
                    ints.Add(string.Concat(hexs.Skip(i).Take(4)).HexToInt());
                }
                return ints.ToArray();
            }
            else
            {
                return null;
            }
        }
        
        public static string StringToAsciiHex(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            var bytes = Encoding.ASCII.GetBytes(text);
            var hexs = bytes.BytesToHexs();

            return hexs;
        }
        
        public static bool IsHex(this string hex)
        {
            return hex.ToUpper().All(x => ('0' <= x && x <= '9') || ('A' <= x && x <= 'F'));
        }
        
        /// <summary>
        /// 12AB (H) => AB12 (H)
        /// </summary>
        public static string ChangeHexPos(this string hex)
        {
            return $"{hex[2]}{hex[3]}{hex[0]}{hex[1]}";
        }
        
        public static int HexToInt(this string hex)
        {
            if (hex.All(x => ('0' <= x && x <= '9') || ('A' <= x && x <= 'F') || ('a' <= x && x <= 'f')))
            {
                return Convert.ToInt32(hex, 16);
            }
            return 0;
        }
        
        public static short HexToInt16(this string hex)
        {
            if (hex.All(x => ('0' <= x && x <= '9') || ('A' <= x && x <= 'F') || ('a' <= x && x <= 'f')))
            {
                return Convert.ToInt16(hex, 16);
            }
            return 0;
        }
        
        public static ushort HexToUInt16(this string hex)
        {
            if (hex.All(x => ('0' <= x && x <= '9') || ('A' <= x && x <= 'F') || ('a' <= x && x <= 'f')))
            {
                return Convert.ToUInt16(hex.ToUpper(), 16);
            }
            return 0;
        }
        
        public static long HexToLong(this string hex)
        {
            if (hex.All(x => ('0' <= x && x <= '9') || ('A' <= x && x <= 'F') || ('a' <= x && x <= 'f')))
                return Convert.ToInt64(hex, 16);
            return 0;
        }
        
        public static ulong HexToUlong(this string hex)
        {
            if (hex.All(x => ('0' <= x && x <= '9') || ('A' <= x && x <= 'F') || ('a' <= x && x <= 'f')))
                return Convert.ToUInt64(hex, 16);
            return 0;
        }
        
        public static int BinToInt(this string bin)
        {
            if (bin.All(x => x == '0' || x == '1'))
                return Convert.ToInt32(bin, 2);
            return 0;
        }
        
        public static byte[] StringToBytes(this string arr, Encoding encoding)
        {
            return encoding.GetBytes(arr);
        }
        
        public static string StringToBytesString(this string num, Encoding encoding)
        {
            var data = encoding.GetBytes(num);
            return data.BytesToString();
        }
        
        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }
        
        public static bool IsNotNullOrEmpty(this string str)
        {
            return !string.IsNullOrEmpty(str);
        }
        
        public static bool ToBool(this string src)
        {
            var upper = src.ToUpper();
            if (upper == "TRUE" || upper == "FALSE")
            {
                bool retVal;
                bool.TryParse(src, out retVal);
                return retVal;
            }
            else
            {
                return Convert.ToBoolean(src.ToInt());
            }
        }
        
        public static string ToMaxString(this string src, int length)
        {
            if (string.IsNullOrEmpty(src))
                return "";
            return src.Length > length ? src.Substring(0, length) : src;
        }
        
        public static string ToFixString(this string src, int length, char str = ' ')
        {
            if (string.IsNullOrEmpty(src))
                return "";
            return src.Length > length ? src.Substring(0, length) : src.PadRight(length, str);
        }
        
        public static string AsciiToString(this string hex)
        {
            var sb = new StringBuilder();

            for (var i = 0; i < hex?.Length; i += 2)
            {
                var split = hex.Substring(i, 2);
                var ascii = split.HexToInt();
                sb.Append((char) ascii);
            }

            return sb.ToString();
        }
        public static string AsciiWordToSwapString(this string hex)
        {
            var sb = new StringBuilder();

            for (var i = 0; i < hex?.Length; i += 4)
            {
                var split1 = hex.Substring(i, 2);
                var split2 = hex.Substring(i + 2, 2);
                var ascii1 = split1.HexToInt();
                var ascii2 = split2.HexToInt();
                sb.Append($"{(char)ascii2}{(char)ascii1}");
            }

            return sb.ToString();
        }

        public static string[] GetSplitedString(this string src, char division)
        {
            if (string.IsNullOrEmpty(src))
                return null;

            var separated = src.Split(division);
            for (var i = 0; i < separated.Length; i++)
            {
                separated[i] = separated[i].Trim();
            }
            return separated;
        }
        
        public static string GetCombinedString(this string[] src, char division)
        {
            var dst = new StringBuilder();
            for (var i = 0; i < src?.Length; i++)
            {
                dst.Append(src[i]);
                dst.Append(division);
            }
            if (src?.Length > 0)
                dst.Remove(dst.Length - 1, 1);

            return dst.ToString();
        }
        
        public static bool IsDiff(this string src, ref string dst)
        {
            if (dst != src)
            {
                dst = src;
                return true;
            }
            return false;
        }
        
        /// <summary>
        /// {stx}{src}{etx} => {src}
        /// </summary>
        /// <param name="src"></param>
        /// <param name="stx"></param>
        /// <param name="etx"></param>
        /// <returns></returns>
        public static string Substring(this string src, string stx, string etx)
        {
            //var sti = src.IndexOf( stx ) + stx.Length;
            //var eti = src.IndexOf( etx );
            //return src.Substring( sti, eti - sti );

            if (string.IsNullOrEmpty(src))
                return null;

            var isHeaderNull = string.IsNullOrEmpty(stx);
            var isTerminatorNull = string.IsNullOrEmpty(etx);

            if (!isHeaderNull)
            {
                var idx = src.IndexOf(stx);
                if (idx >= 0)
                {
                    src = string.Concat(src.Skip(idx + stx.Length));
                }
            }

            if (!isTerminatorNull)
            {
                var idx = src.IndexOf(etx);
                if (idx >= 0)
                {
                    src = string.Concat(src.Take(idx));
                }
            }

            return src;
        }
        
        /// <summary>
        /// {src1}{stx}{src}{etx}{src2} => {src1}{src2}
        /// </summary>
        public static string Remove(this string src, string stx, string etx)
        {
            //var sti = src.IndexOf( stx );
            //var eti = src.IndexOf( etx ) + stx.Length;
            //return src.Remove( sti, eti - sti );
            if (string.IsNullOrEmpty(src))
                return null;

            var dst1 = "";
            var dst2 = "";

            var isHeaderNull = string.IsNullOrEmpty(stx);
            var isTerminatorNull = string.IsNullOrEmpty(etx);

            if (!isHeaderNull)
            {
                var idx = src.IndexOf(stx);
                if (idx >= 0)
                {
                    dst1 = string.Concat(src.Take(idx));
                }
            }

            if (!isTerminatorNull)
            {
                var idx = src.IndexOf(etx);
                if (idx >= 0)
                {
                    dst2 = string.Concat(src.Skip(idx + etx.Length));
                }
            }

            return dst1 + dst2;
        }
        
        public static string Remove(this string src, string remove)
        {
            if (string.IsNullOrEmpty(src))
                return src;

            if (string.IsNullOrEmpty(remove))
                return src;

            return src.Replace(remove, "");
        }
        
        public static string RemoveLast(this string src, int count = 1)
        {
            if (src == null)
                return "";
            if (src.Length - count < 0)
                return "";
            return src.Substring(0, src.Length - count);
        }
        
        public static string RemoveFirst(this string src, int count = 1)
        {
            if (src == null)
                return "";
            if (src.Length - count < 0)
                return "";
            return src.Substring(count, src.Length - count);
        }
        
        public static string TakeFirst(this string src, int count = 1)
        {
            if (src == null)
                return "";
            if (src.Length - count < 0)
                return "";
            return src.Remove(count, src.Length - count);
        }
        
        public static string TakeLast(this string src, int count = 1)
        {
            if (src == null)
                return "";
            if (src.Length - count < 0)
                return "";
            return src.Remove(0, src.Length - count);
        }
        
        public static string SkipLeft(this string src, int count)
        {
            if (string.IsNullOrEmpty(src))
                return null;
            if (src.Length < 0)
                return null;
            if (count < 0)
                return null;
            if (src.Length < count)
                return null;
            return src.Substring(count, src.Length - count);
        }
        
        public static string SkipRight(this string src, int count)
        {
            if (string.IsNullOrEmpty(src))
                return null;
            if (src.Length < 0)
                return null;
            if (count < 0)
                return null;
            if (src.Length < count)
                return null;
            return src.Substring(0, src.Length - count);
        }
        
        public static string AddFirst(this string source, string addingString)
        {
            return addingString + source;
        }
        
        public static string AddLast(this string source, string addingString)
        {
            return source + addingString;
        }
        
        public static string[] SplitString(this string src, string stx, string etx)
        {
            var list = new List<string>();

            for (int i = 0; i < src.Length; i++)
            {
                var sti = src.IndexOf(stx, i);
                var edi = src.IndexOf(etx, i);

                if (sti < edi)
                {
                    i = edi;
                    list.Add(src.Substring(sti, (edi + 1) - sti));
                }
                else
                    break;
            }

            return list.ToArray();
        }
        
        public static string[] SplitLine(this string src, StringSplitOptions opt = StringSplitOptions.RemoveEmptyEntries)
        {
            if (string.IsNullOrEmpty(src))
                return null;

            return src?.Remove("\r").Split(new char[] { '\n' }, opt);
        }

        public static string[] SplitCount(this string s, int count)
        {
            if (string.IsNullOrEmpty(s))
                return null;

            var ret = new List<string>();

            var remainder = s.Length % count;

            for (int i = 0; i < s.Length; i += count)
            {
                if (i + count <= s.Length)
                    ret.Add(s.Substring(i, count));
                else
                    ret.Add(s.Substring(i, remainder));
            }

            return ret.ToArray();
        }
        
        public static string Join(this string[] src, string separator)
        {
            if (src == null)
                return null;

            return string.Join(separator, src);
        }
        
        public static string Join(this List<string> src, string separator)
        {
            if (src == null)
                return null;

            return string.Join(separator, src);
        }
        
        public static T ToEnum<T>(this string src) where T : struct
        {
            Enum.TryParse(src, out T dst);
            return dst;
        }
        
        public static string TryGet(this string src)
        {
            if (string.IsNullOrEmpty(src))
                return null;
            if (string.IsNullOrWhiteSpace(src))
                return null;

            return src;
        }
        
        public static DateTime ToDateTime(this string value)
        {
            DateTime.TryParse(value, out DateTime time);
            return time;
        }
        
        public static DateTime ToDateTime(this string value, string format)
        {
            DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime time);
            return time;
        }
        
        public static TimeSpan ToTimeSpan(this string value, string format)
        {
            TimeSpan.TryParseExact(value, format, CultureInfo.InvariantCulture, out TimeSpan time);
            return time;
        }

        public static byte ToByte(this string value)
        {
            byte.TryParse(value, out byte result);
            return result;
        }
        
        public static string[] Split(this string src, string seperator)
        {
            if (string.IsNullOrEmpty(src))
                return new string[] { src };

            if (seperator.IsNullOrEmpty())
                return new string[] { src };

            if (src.IndexOf(seperator) < 0)
                return new string[] { src };

            var resultList = new List<string>();
            var removed = src;
            while (removed.IndexOf(seperator) >= 0)
            {
                var index = removed.IndexOf(seperator);
                var taken = removed.Take(index).Concat();
                removed = removed.Skip(index + seperator.Length).Concat();
                if (!taken.IsNullOrEmpty())
                {
                    resultList.Add(taken);
                }
            }
            if (!removed.IsNullOrEmpty())
            {
                resultList.Add(removed);
            }
            return resultList.ToArray();
        }
        
        public static bool FileExists(this string path)
        {
            if (path.IsNullOrEmpty())
            {
                return false;
            }

            return File.Exists(path);
        }
        
        public static int GetDecimalPlace(this string value)
        {
            var dotIndex = value.IndexOf('.');

            return dotIndex >= 1 ? value.Length - (dotIndex + 1) : 0;
        }
        
        public static string[] GetFileNames(this string dirPath, string searchPattern = "*.*")
        {
            if (dirPath.IsNullOrEmpty())
                return new string[] { };

            if (!Directory.Exists(dirPath))
                return new string[] { };

            try
            {
                return Directory.GetFiles(dirPath, searchPattern, SearchOption.AllDirectories);
            }
            catch (Exception)
            {
                return new string[] { };
            }
        }
        
        public static string[] GetFileNamesNoExt(this string dirPath, string searchPattern = "*.*")
        {
            if (dirPath.IsNullOrEmpty())
                return new string[] { };

            if (!Directory.Exists(dirPath))
                return new string[] { };

            try
            {
                return Directory.GetFiles(dirPath, searchPattern, SearchOption.AllDirectories).Select(x => Path.GetFileNameWithoutExtension(x)).ToArray();
            }
            catch (Exception)
            {
                return new string[] { };
            }
        }
        
        public static string GetFileNameNoExt(this string path)
        {
            return Path.GetFileNameWithoutExtension(path);
        }
        
        public static string GetFileName(this string path)
        {
            return Path.GetFileName(path);
        }
        
        public static FileInfo GetFileInfo(this string path)
        {
            return new FileInfo(path);
        }
        
        public static string GetDirName(this string path)
        {
            return Path.GetDirectoryName(path);
        }

    }
}
