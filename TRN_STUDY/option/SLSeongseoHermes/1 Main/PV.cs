using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SLSeongseoHermes
{
    public class PV
    {
        #region static
        private static readonly object locker = new object();
        private static PV pv;

        public static PV Get
        {
            get
            {
                if (pv == null)
                {
                    lock (locker)
                    {
                        pv = new PV();
                    }
                }
                return pv;
            }
        }
        #endregion

    }
}
