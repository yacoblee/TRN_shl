using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LGITGJ_TRN3A103M._2_Data
{
    public class PV
    {
        private static readonly object _lock = new object();
        private static PV _dat;

        public static PV Get
        {
            get
            {
                if (_dat == null)
                {
                    _dat = new PV();
                }
                return _dat;
            }
        }


    }
}
