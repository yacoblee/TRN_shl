using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace STD_TSM
{
    public class SV
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\STD_TSM.sv";
        private static SV _cfg;

        public static SV Get
        {
            get
            {
                if (_cfg == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _cfg, _filePath);
                    }
                }
                return _cfg;
            }
        }

        public static void Set()
        {
            if (_cfg != null)
            {
                JSON.ToJsonFile(_cfg, _filePath);
            }
        }

        public bool UseBarcodeScanner { get; set; } = true;
        public bool UseAutoInputControl { get; set; } = true;
        public bool UseAutoJobChange { get; set; } = true;
        public bool UseSaveInputLog { get; set; } = true;
        public decimal BarcodeDigitNumber { get; set; } = 22;
        public string[] IPs { get; set; } = { "192.168.100.100", "192.168.100.101" };
        public int[] Ports { get; set; } = { 9004, 9005 };
        public int[] ScanIntervals { get; set; } = new int[] { 5, 5 };
        public bool[] BarcodeDigits { get; set; } = new bool[22];
        public Dictionary<string, string> MatchingData { get; set; } = new Dictionary<string, string>();
        // 261125 LKB 제품배출 허용시간 (sec)
        public int ProductExitTimeout { get; set; } = 10;
    }
}
