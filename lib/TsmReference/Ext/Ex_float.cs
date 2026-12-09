using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference 
{
    public static class Ex_float
    {
        public static decimal ToDecimal(this float value)
        {
            return Convert.ToDecimal(value);
        }

        public static string ToHex(this float dec, int digit = 4)
        {
            return ((int)dec).ToHex(digit);
        }
        public static bool InBoundary(this float dst, float min, float max)
        {
            return min < dst && dst < max;
        }
        public static bool OutOfBoundary(this float value, float min, float max)
        {
            return value <= min || max <= value;
        }
        public static bool InRange(this float dst, float min, float max)
        {
            return min <= dst && dst <= max;
        }
        public static bool OutOfRange(this float value, float min, float max)
        {
            return max < value || value < min;
        }
        public static bool IsDiffAndInput(this float src, ref float dst) //DWord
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
