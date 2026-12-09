using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TSMClientForSEG
{
    public class SV
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\Preference.dat";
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
                        if(_sv == null)
                        {
                            _sv = new SV();
                        }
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

        //public string IP { get; set; } = "192.168.0.1";

        public int Port { get; set; } = 7682;

        public string EquipmentName { get; set; } = "Reflow";

        public int RetryNumber { get; set; } = 3; // 0 ~ 10 회

        public int RetryInterval { get; set; } = 500; // 500밀리초 (0 ~ 10분)

        public int SameJobDelayTime { get; set; } = 30; // 30초

    }
}
