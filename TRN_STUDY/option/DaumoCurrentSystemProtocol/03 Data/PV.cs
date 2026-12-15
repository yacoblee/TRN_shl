using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace DaumoEcMonitorHeaters
{
    public class PV
    {
        #region static
        private static readonly object _Locker = new object();
        private static PV _PV;

        public static PV Get
        {
            get
            {
                if (_PV == null)
                {
                    lock (_Locker)
                    {
                        _PV = new PV();
                    }
                }
                return _PV;
            }
        }
        #endregion

        public double[] ECs { get; set; } = new double[32];
        public double[] EcMaxs { get; set; } = new double[32];
    }
}
