using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace Ajinextek
{
    public class SV
    {
        private static readonly object locker = new object();
        private static readonly string filePath = @"Settings\Ajinextek.dat";

        private static SV data;

        public static SV Get
        {
            get
            {
                if(data == null)
                {
                    lock (locker)
                    {
                        JSON.FrJsonFile(out data, filePath);
                        if (data == null)
                            data = new SV();
                    }
                }

                return data;
            }
        }

        public static void Set()
        {
            if(data != null)
            {
                JSON.ToJsonFile(data, filePath);
            }
        }

        public bool Enabled { get; set; } = false;

        public string IP { get; set; } = "192.168.10.209";

        public string Port { get; set; } = "51529";

        public string ServiceName { get; set; } = "IDAT";

        public string UserID { get; set; } = "SMT_IF";

        public string UserPW { get; set; } = "SMTUSER";

        public string EqCode { get; set; } = "REFLOW01";

        public int InsertInterval { get; set; } = 1;

        public string ScannerIP { get; set; } = "192.168.100.100";

        public string ScannerPort { get; set; } = "9004";

        public int ScanInterval { get; set; } = 5;
    }
}
