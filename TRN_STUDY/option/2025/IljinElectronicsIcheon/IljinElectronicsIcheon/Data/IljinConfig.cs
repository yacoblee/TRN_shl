using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IljinElectronicsIcheon.Data
{
    public class IljinConfig
    {
        private const string SectionName = "Iljin";


        public bool IsAlarmState { get; set; } = false;

        public string AlarmText { get; set; } = "";

        public string XmlFileSavePath { get; set; } = "";

        public string AlarmLogPath { get; set; } = "";

        public bool UseLog { get; set; } = true;

        public string LogPath { get; set; } = "";


        public void Save()
        {
            IljinAppConfig.Save(SectionName, this);
        }

        public static IljinConfig Load()
        {
            return IljinAppConfig.Load<IljinConfig>(SectionName);
        }
    }
}
