using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TsmStandard.BarcodeSystem
{
    public class CFG
    {
        private static readonly object locker = new object();
        private static readonly string filepath = @"Settings\TsmStandard_BarcodeSystem.cfg";
        private static CFG sv;

        public static CFG Get()
        {
            if (sv == null)
            {
                lock (locker)
                {
                    JSON.FrJsonFile(out sv, filepath);
                }
            }
            return sv;
        }

        public static void Set()
        {
            if (sv != null)
            {
                lock (locker)
                {
                    JSON.ToJsonFile(sv, filepath); 
                }
            }
        }

        public bool UseScanner { get; set; } = false;

        public bool UseAutoPcbControl { get; set; } = false;
        public int BcdStartIndex { get; set; } = 0;
        public int BcdLength { get; set; } = 8;
        public int JobStartIndex { get; set; } = 0;

        public bool UseAutoJobChange { get; set; } = false;

        public bool UseInputEventLog { get; set; } = false;
        public bool UseOutputEventLog { get; set; } = false;

        public string ScannerIP { get; set; } = "192.168.100.101";
        public int ScannerPort { get; set; } = 9004;

        public int ScanIntervalSec { get; set; } = 5;
    }
}
