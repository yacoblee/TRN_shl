using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace TsmStandard.HandScannerJobChange
{
    public class HandScannerSV
    {
        private static readonly object _lock = new object();
        private static readonly string _path = "Settings\\HandScanner.sv";

        private static HandScannerSV _sv;

        public static HandScannerSV Get
        {
            get
            {
                if (_sv == null)
                {
                    lock (_lock)
                    {
                        JSON.FrJsonFile(out _sv, _path);
                        if (_sv == null)
                        {
                            _sv = new HandScannerSV();
                        }
                    }
                }
                return _sv;
            }
        }

        public static void Set()
        {
            if (_sv != null)
            {
                JSON.ToJsonFile(_sv, _path);
            }
        }

        public string PortName { get; set; } = "COM10";
        public int Boudrate { get; set; } = 9600;
        public Point Location { get; set; } = new Point(0, 0);
    }
}
