using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using TsmReference;

namespace TSM_Reflow
{
    public class FmsTmpSettings
    {
        private static readonly object Locker = new object();
        private static readonly string FilePath = "Settings\\FmsTmpMntSettings.dat";
        private static FmsTmpSettings Data;

        public static FmsTmpSettings Get
        {
            get
            {
                if(Data == null)
                {
                    lock (Locker)
                    {
                        JSON.FrJsonFile(out Data, FilePath);
                        if (Data == null)
                        {
                            Data = new FmsTmpSettings();
                        }
                    }
                }
                return Data;
            }
        }
        public static void Set()
        {
            if(Data != null)
            {
                lock (Locker)
                {
                    JSON.ToJsonFile(Data, FilePath);
                }
            }
        }

        public int Count { get; set; } = 4;
        public int[] Uppers { get; set; } = new int[4] { 70, 70, 70, 70 };
        public int[] Lowers { get; set; } = new int[4] { 0, 0, 0, 0};
    }
}
