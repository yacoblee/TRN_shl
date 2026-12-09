using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace EcocabMexico
{
    public class SV
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\EcocabMexico.sv";

        private static SV _sv;

        public static SV Get
        {
            get
            {
                if (_sv == null)
                {
                    lock (_locker)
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
                JSON.ToJsonFile(_sv, _filePath);
            }
        }

        public bool IsAutoPcbControlEnabled { get; set; } = true;
        public bool IsAutoRecipeChangeEnabled { get; set; } = true;

        public string IP { get; set; } = "192.168.100.100";
        public decimal Port { get; set; } = 9004;
        public decimal ScanInterval { get; set; } = 1;

        public bool[] BarcodeDigits { get; set; } = new bool[18];
        public Dictionary<string, string> MatchingData { get; set; } = new Dictionary<string, string>();

    }
}
