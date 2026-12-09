using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace LGEPyeongTaek
{
    public class SV
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\LGEPyeongTaek.dat";

        private static SV _sv;

        public static SV Get
        {
            get
            {
                if(_sv == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _sv, _filePath);
                        if (_sv == null)
                            _sv = new SV();

                    }
                }
                return _sv;
            }
        }

        public static void Set()
        {
            if(_sv != null)
            {
                JSON.ToJsonFile(_sv, _filePath);
            }
        }

        public string IP { get; set; } = "192.168.0.1";

        public int Port { get; set; } = 5000;

        public string Line { get; set; } = "1";

        public string Lane { get; set; } = "1";

        public string WorkPlace { get; set; } = "TOP";

        public bool UseJobChange { get; set; } = true;

        public int S6F12_S6F13Timeout { get; set; } = 360;

        public int S6F13_S6F14Timeout { get; set; } = 10;

        public int StateViewFormXPoint { get; set; } = 0;

        public int StateViewFormYPoint { get; set; } = 0;

        public decimal CommunicationCheckIntervalSeconds { get; set; } = 1800;
    }
}
