using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RPPM
{
    public class PV
    {
        private static readonly object _locker = new object();
        private static PV _pv;

        public static PV Get()
        {
            if(_pv == null )
            {
                lock( _locker )
                {
                    _pv = new PV();
                }
            }
            return _pv;
        }

        public bool PCBExists { get; set; } = false;

        public int AlarmCycle_SpecOutCount { get; set; } = 0;

    }
}
