using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference 
{
    public static class Ex_double
    {
        public static decimal ToDecimal(this double src)
        {
            return Convert.ToDecimal(src);
        }
        public static string ToHex(this double dec, int digit = 4)
        {
            return ((int)dec).ToHex(digit);
        }
        public static bool InRange(this double dst, double min, double max)
        {
            return min <= dst && dst <= max;
        }
        public static bool OutOfRange(this double dst, double min, double max)
        {
            return max < dst || dst < min;
        }
        public static bool IsDiff(this double src, ref double dst)
        {
            if (dst != src)
            {
                dst = src;
                return true;
            }
            return false;
        }

        public static double TryToDouble(this object value)
        {
            if (value == null)
                return 0;
            
            if (value.ToString().IsNullOrEmpty())
                return 0;

            double.TryParse(value.ToString(), out double result);

            return result;
        }

    }
}
