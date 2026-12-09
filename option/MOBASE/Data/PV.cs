using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOBASE
{
    public class PV
    {
        #region Static
        private static readonly object Locker = new object();
        private static PV pv;

        public static PV Get
        {
            get
            {
                if (pv == null)
                {
                    lock (Locker)
                    {
                        pv = new PV();
                    }
                }
                return pv;
            }
        }
        #endregion

        public string SERIALNO;
        public string PASSYN;

        public string STARTDATE;
        public string STARTTIME;

        public string ENDDATE;
        public string ENDTIME;

        public string FILENAME;
    }
}
