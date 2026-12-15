using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IljinElectronicsIcheon.Data
{
    public class IljinMesConfig
    {
        private const string SectionName = "IljinMes";


        public bool IsPassiveMode { get; set; } = false;
        public bool UseAutoStart { get; set; } = false;
        public bool UseMes { get; set; } = true;
        public string Ip { get; set; } = "192.168.100.254";
        public int Port { get; set; } = 9000;
        public int ReconnectInterval { get; set; } = 1;
        public int Timeout { get; set; } = 3000;
        public int ResendCount { get; set; } = 2;
        public string EquipmentId { get; set; } = "L1250";
        public string Side { get; set; } = "TOP";


        public void Save()
        {
            IljinAppConfig.Save(SectionName, this);
        }

        public static IljinMesConfig Load()
        {
            return IljinAppConfig.Load<IljinMesConfig>(SectionName);
        }
    }
}
