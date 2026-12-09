using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference 
{
    public static class Ex_short
    {
        public static string ToHex(this ushort src, int digit = 4)
        {
            return src.ToString($"X{digit}");
        }
        public static bool IsBitOn(this ushort val, int bit)
        {
            int num = 1 << bit;
            return (val & num) == num;
        }
        public static bool IsBitOn(this ushort val, Enum _enum)
        {
            int bit = _enum.ToInt();
            int num = 1 << bit;
            return (val & num) == num;
        }
        public static string ToHex(this short src, int digit = 4)
        {
            var hex = src.ToString("X4");
            return hex.PadLeft(digit, '0').Substring(hex.Length - digit, digit);
        }
        public static bool IsBitOn(this short val, int bit)
        {
            int num = 1 << bit;
            return (val & num) == num;
        }
        public static bool IsBitOn(this short val, Enum _enum)
        {
            int bit = _enum.ToInt();
            int num = 1 << bit;
            return (val & num) == num;
        }
        public static bool IsDiff(this short src, ref short dst) // Word
        {
            if (dst != src)
            {
                dst = src;
                return true;
            }
            return false;
        }
    }
}
