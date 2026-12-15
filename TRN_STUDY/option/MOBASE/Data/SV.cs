using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MOBASE
{
    public class SV
    {
        #region Static
        private static readonly string FilePath = @"Settings\MOBASE_SV.json";
        private static readonly object Locker = new object();
        private static SV sv;

        public static SV Get
        {
            get
            {
                if (sv == null)
                {
                    lock (Locker)
                    {
                        JSON.FrJsonFile(out sv, FilePath);
                        if (sv == null)
                            sv = new SV();
                    }
                }
                return sv;
            }
        }

        public static void Set()
        {
            if (sv != null)
            {
                lock (Locker)
                {
                    JSON.ToJsonFile(sv, FilePath);
                }
            }
        }
        #endregion

        public string ID;
        public string PW;
        public string HOSTIP;
        public string PORT;
        public string SERVICENAME;

        public string CORCD;
        public string BIZCD;
        public string WORKORDER;
        public string PARTNO;
        
        public string FACILITYNO;
        
        

        

    }
}
