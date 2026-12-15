using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace MitsubishiPLC
{
    public class SV
    {
        #region static
        private static readonly object locker = new object();
        private static readonly string filePath = @"Settings\SV.ini";

        private static SV sv;

        public static SV Get
        {
            get
            {
                if (sv == null)
                {
                    lock (locker)
                    {
                        JSON.FrJsonFile(out sv, filePath);
                        if (sv == null)
                        {
                            sv = new SV();
                        }
                    }
                }
                return sv;
            }
        }

        public static void Set()
        {
            if (sv != null)
            {
                lock (locker)
                {
                    JSON.ToJsonFile(sv, filePath);
                }
            }
        }
        #endregion

        public string IP { get; set; } = "192.168.250.250";

        public int Port { get; set; } = 15000;

        //public string LogDirPath { get; set; } = @"C:\PLCLogger\Log";

        public int LogIntervalSec { get; set; } = 1;

        public int NetworkNo { get; set; }
        public int PlcNo {get;set;}
        public int IONo {get;set;}
        public int StationNo {get;set;}
        public int CpuTime {get;set;}
    }
}
