using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MitsubishiPLC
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

        public string[] DM { get; set; } = new string[2000];
        public string[] RM { get; set; } = new string[4000];
    }
}
