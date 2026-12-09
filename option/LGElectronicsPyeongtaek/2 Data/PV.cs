using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using TsmReference;

namespace LGEPyeongTaek
{
    public class PV
    {
        private static readonly object _locker = new object();

        private static PV _pv;

        public static PV Get
        {
            get
            {
                if (_pv == null)
                {
                    lock (_locker)
                        _pv = new PV();
                }
                return _pv;
            }
        }

        public IRF RF { get; set; }
    }
}
