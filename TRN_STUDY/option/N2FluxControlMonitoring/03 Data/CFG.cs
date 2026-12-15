using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace N2FlowrateControl
{
    public class CFG
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\N2FlowrateControl.cfg";

        private static CFG _cfg;

        public static CFG Get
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

        public bool Use { get; set; } = false;

        public int LogInterval { get; set; } = 0;

        public bool[] Enableds { get; set; } = new bool[10];

        public string[] Names { get; set; } = new string[10];

        public decimal[] Svs { get; set; } = new decimal[10] {400, 300, 60, 80, 30, 60, 60, 60, 60, 60 };

        public decimal[] Ucls { get; set; } = new decimal[10] {100, 100, 100, 100, 100, 100, 100, 100, 100, 100};

        public decimal[] Lcls { get; set; } = new decimal[10] {10, 10, 10, 10, 10, 10, 10, 10, 10, 10};

    }
}
