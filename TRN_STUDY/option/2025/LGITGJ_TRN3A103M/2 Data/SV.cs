using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace LGITGJ_TRN3A103M
{
    public class SV
    {
        private static readonly object _lock = new object();
        private static readonly string _filePath = @"Settings\LGITGJ_TRN3A103M\SV.dat";
        private static SV _sv;

        public static SV Get
        {
            get
            {
                if (_sv == null)
                {
                    lock (_lock)
                    {
                        JSON.FrJsonFile(out _sv, _filePath);
                    }
                }

                return _sv;
            }
        }

        public static void Set()
        {
            if (_sv != null)
            {
                lock (_lock)
                {
                    JSON.ToJsonFile(_sv, _filePath);
                }
            }
        }

        public bool UseLotID { get; set; }
        public bool UseRecipeDownload { get; set; }

        public string ScannerIP { get; set; }
        public decimal ScannerPort { get; set; }
        public decimal ScannerConnectionTimeout { get; set; }

        public string MesIP { get; set; }
        public decimal MesPort { get; set; }
        public decimal MesConnectionTimeout { get; set; }
        public decimal MesReplyTimeout { get; set; }
    }
}
