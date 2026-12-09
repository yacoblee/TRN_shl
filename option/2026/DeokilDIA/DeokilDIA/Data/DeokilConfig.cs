using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeokilDIA.Data
{
    public class DeokilConfig
    {
        private const string SectionName = "Deokil";


        public bool IsAlarmState { get; set; } = false;

        public string AlarmText { get; set; } = "";

        public string AlarmLogPath { get; set; } = "";

        public bool UseLog { get; set; } = true;

        public string LogPath { get; set; } = "";


        public void Save()
        {
            DeokilAppConfig.Save(SectionName, this);
        }

        public static DeokilConfig Load()
        {
            return DeokilAppConfig.Load<DeokilConfig>(SectionName);
        }
    }
}

