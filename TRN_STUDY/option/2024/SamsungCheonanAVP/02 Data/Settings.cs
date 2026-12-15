using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace SamsungCheonanAVP
{
    public class Settings
    {
        private static readonly object locker = new object();
        private static readonly string filePath = @"Settings\SamsungCheonanAVP.dat";
        private static Settings settings;

        public static Settings Get
        {
            get
            {
                if(settings == null)
                {
                    lock (locker)
                    {
                        JSON.FrJsonFile(out settings, filePath);
                        if(settings == null)
                        {
                            settings = new Settings();
                        }
                    }
                }
                return settings;
            }
        }
        public static void Set()
        {
            if(settings != null)
            {
                JSON.ToJsonFile(settings, filePath);
            }
        }

        public int HostPort { get; set; } = 10000;

        public string FdcFileSaveDir { get; set; } = @"C:\SLDO";
    }
}
