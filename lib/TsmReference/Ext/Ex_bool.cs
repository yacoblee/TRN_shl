using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public static class Ex_bool
    {
        public static bool IsDiff(this bool src, ref bool dst)
        {
            if (dst != src)
            {
                dst = src;
                return true;
            }
            return false;
        }
        public static int ToInt(this bool src)
        {
            return Convert.ToInt32(src);
        }
    }
}
