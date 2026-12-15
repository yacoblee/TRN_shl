using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace ExhaustDuctControl
{
    public class CFG
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\ExhaustDuctControl.cfg";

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
        public bool[] Enableds { get; set; } = new bool[4];
        public string[] Titles { get; set; } = new string[4];

        public decimal[] DuctPressureUcls { get; set; } = new decimal[4];
        public decimal[] DuctPressureLcls { get; set; } = new decimal[4];

        public decimal[] DuctOpeningDegreeSvs { get; set; } = new decimal[4] { 100, 100, 100, 100 };
        public decimal[] DuctStartSpeeds { get; set; } = new decimal[4] { 100, 100, 100, 100 };
        public decimal[] DuctMaxSpeeds { get; set; } = new decimal[4] { 50, 50, 50, 50 };
        public decimal[] DuctAccelerationTimes { get; set; } = new decimal[4] { 100, 100, 100, 100 };
        public decimal[] DuctDecelerationTimes { get; set; } = new decimal[4] { 100, 100, 100, 100 };



    }
}
