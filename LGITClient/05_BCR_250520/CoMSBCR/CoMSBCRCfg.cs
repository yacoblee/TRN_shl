using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace LgitClient.BCR_250520
{
    public class CoMSBCRCfg
    {
        private static readonly string _filePath = @"Settings\CoMSBCR.cfg";
        private static readonly object _locker = new object();
        private static CoMSBCRCfg _cfg;

        public static CoMSBCRCfg Get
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

        public bool UseBCR { get; set; } = true;
        public string IPAddress { get; set; } = "192.168.1.20";
        public int PortNo { get; set; } = 6000;
        public int NetworkNo { get; set; } = 1;
        public int PlcNo { get; set; } = 1;
        public int CpuTime { get; set; } = 10;

    }
}
