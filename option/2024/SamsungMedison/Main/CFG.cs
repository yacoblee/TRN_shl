using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SamsungMedison
{
    public class CFG
    {
        #region static

        private static readonly object _locker = new object();
        private static readonly string _filePath = "Settings\\SamsungMedison.dat";
        private static CFG _dat;

        public static CFG Get
        {
            get
            {
                if (_dat == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _dat, _filePath);
                    }
                }
                return _dat;
            }
        }

        public static void Set()
        {
            if (_dat != null)
            {
                lock (_locker)
                {
                    JSON.ToJsonFile(_dat, _filePath);
                }
            }
        }

        #endregion

        public bool Enabled { get; set; } = false;

        public decimal TotalCvWidth { get; set; } = 686;

        public decimal MinGapBetween1LaneAnd2Lane { get; set; } = 50;
    }
}
