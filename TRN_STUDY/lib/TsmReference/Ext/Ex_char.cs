using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public static class Ex_char
    {
        public static bool IsDiff(this char src, ref char dst)
        {
            if (dst != src)
            {
                dst = src;
                return true;
            }
            return false;
        }
        public static string Concat(this IEnumerable<char> src)
        {
            return string.Concat(src);
        }
    }
}
