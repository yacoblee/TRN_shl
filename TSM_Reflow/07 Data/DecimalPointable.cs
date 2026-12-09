using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TSM_Reflow.Data
{
    public class DecimalPointable
    {
        private static object _Locker = new object();
        private static DecimalPointable decimalPointable;
        public static DecimalPointable Get() {
            if (decimalPointable == null) {
                lock(_Locker)
                    decimalPointable = new DecimalPointable();
            }
            return decimalPointable;
        }

        public bool USE;

        public double MultiplyTen(int num) {
            if (USE)
                return (double)((float)num * 10f);
            else
                return (double)num;
        }

        public double DivideTen(int num) {
            if (USE) 
                return (double)((float)num * 0.1f);
            else
                return (double)num;
        }
    }
}
