using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IljinElectronicsIcheon.Data
{
    public class IljinCognexConfig
    {
        private const string SectionName = "IljinCognex";


        public bool IsPassiveMode { get; set; } = false;
        public bool UseAutoStart { get; set; } = false;
        public bool UseBarcode { get; set; } = true;
        public string Ip { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 23;
        public int ReconnectInterval { get; set; } = 1;


        public void Save()
        {
            IljinAppConfig.Save(SectionName, this);
        }

        public static IljinCognexConfig Load()
        {
            return IljinAppConfig.Load<IljinCognexConfig>(SectionName);
        }
    }
}
