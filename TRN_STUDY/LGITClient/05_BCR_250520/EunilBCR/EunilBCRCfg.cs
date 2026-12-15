using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace LgitClient.BCR_250520
{
    public class EunilBCRCfg
    {
        private static readonly string _filePath = @"Settings\EunilBCR.cfg";
        private static readonly object _locker = new object();
        private static EunilBCRCfg _cfg;

        public static EunilBCRCfg Get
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
                lock (_locker)
                {
                    JSON.ToJsonFile(_cfg, _filePath);
                }
            }
        }

        public bool UseBCR { get; set; } = false;

        public string IPAddress { get; set; } = "192.168.100.100";

        public int PortNo { get; set; } = 9999;
    }
}
