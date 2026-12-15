using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace TSM_Reflow
{
    public class SamsungMobileSettings
    {
        public int SaveInterval = 1;
        public string SaveDirectoryPath = $@".\SamsungMobileLog";

        private static string filePath = @"samsungMobileSettings.json";
        private static object locker = new object();
        private static SamsungMobileSettings config;
        public static SamsungMobileSettings Get()
        {
            if (config == null)
            {
                lock(locker)
                {
                    JSON.FrJsonFile(out config, filePath);
                    if (config == null)
                        config = new SamsungMobileSettings();
                }
            }
            return config;
        }
        public static void Set()
        {
            if (config == null)
            {
                lock(locker)
                {
                    config = new SamsungMobileSettings();
                }
            }
            if(config != null)
            {
                JSON.ToJsonFile(config, filePath);
            }
        }
    }
}
