using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

using TsmReference;

namespace JLTech
{
    public class DAT
    {
        #region static
        private readonly static object locker = new object();
        private readonly static string filePath = @"Settings\JLTech.dat";

        private static DAT dat;

        public static DAT Get
        {
            get
            {
                if (dat == null)
                {
                    lock (locker)
                    {
                        JSON.FrJsonFile(out dat, filePath);
                        if (dat == null) dat = new DAT();
                    }
                }
                return dat;
            }
        }

        public static void Set()
        {
            if (dat != null)
            {
                JSON.ToJsonFile(dat, filePath);
            }
        }
        #endregion

        public bool ScannerEnabled { get; set; } = true;

        public string ScannerIP { get; set; } = "192.168.100.100";

        public ushort ScannerPort { get; set; } = 9004;

        public ushort ScannerScanInterval { get; set; } = 1;

        public string LogDirPath { get; set; } = @"C:\TSM\TSM_Reflow\Log\JLTechLog";

        public Point StatusFormLocation { get; set; }

    }
}
