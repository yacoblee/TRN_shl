using LgitGwangju.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitGwangju.Data
{
    public class LgitGwangjuConfig
    {
        private const string SectionName = "Lgit";

        public bool IsAlarmState { get; set; } = false;

        public string AlarmText { get; set; } = "";

        public string AlarmLogPath { get; set; } = "";

        public bool UseLog { get; set; } = true;

        public string LogPath { get; set; } = "";

        public void Save()
        {
            LgitGwangjuAppConfig.Save(SectionName, this);
        }

        public static LgitGwangjuConfig Load()
        {
            return LgitGwangjuAppConfig.Load<LgitGwangjuConfig>(SectionName);
        }
    }
}
