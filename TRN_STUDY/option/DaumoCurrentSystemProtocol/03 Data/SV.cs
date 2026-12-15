using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaumoEcMonitorHeaters
{
    public class SV
    {
        #region static
        private static readonly object _Locker = new object();
        private static SV _SV;

        public static SV Get
        {
            get
            {
                if (_SV == null)
                {
                    lock (_Locker)
                    {
                        _SV = new SV();
                    }
                }
                return _SV;
            }
        }
        #endregion


    }
}
