using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace MCProtocol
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

        public bool Connected { get; set; }

        public int[] DM { get; set; } = new int[2000];
    }
}
