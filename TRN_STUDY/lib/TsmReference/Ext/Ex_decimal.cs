using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public static class Ex_decimal
    {
        public static int ToInt(this decimal src)
        {
            return Convert.ToInt32(src);
        }
        public static double ToDouble(this decimal src)
        {
            return Convert.ToDouble(src);
        }
        public static float ToFloat(this decimal src)
        {
            return (float)src.ToDouble();
        }
        public static string ToHex(this decimal src, int digit = 4)
        {
            var hex = ((int)src).ToString($"X{digit}");
            return hex.PadLeft(digit, '0').Substring(hex.Length - digit, digit);
        }
        public static bool OutOfRange(this decimal value, decimal min, decimal max)
        {
            return max < value || value < min;
        }

        public static decimal TryToDeciaml(this string text)
        {
            decimal.TryParse(text, out decimal result);
            return result;
        }

        public static decimal Round(this decimal value, int decimalPlace)
        {
            return Math.Round(value, decimalPlace);
        }
    }
}
