using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitGwangju.Data
{
    public class LgitGwangjuMesConfig
    {
        private const string SectionName = "LgitGwangjuMes";

        public bool IsPassiveMode { get; set; } = true;
        public bool UseAutoStart { get; set; } = false;
        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 5000;
        public int ReconnectInterval { get; set; } = 1;
        public int Timeout { get; set; } = 100;
        public int ResendCount { get; set; } = 2;
        public int Line { get; set; } = 0;
        public int RmsLevel { get; set; } = 0;
        public int ModelIdType { get; set; } = 0;
        public string Password { get; set; } = "0000";
        public void Save()
        {
            LgitGwangjuAppConfig.Save(SectionName, this);
        }

        public static LgitGwangjuMesConfig Load()
        {
            return LgitGwangjuAppConfig.Load<LgitGwangjuMesConfig>(SectionName);
        }
    }
}
