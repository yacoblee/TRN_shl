using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace HanYangSemiConductorVietnam
{
    public partial class HanYangConfig
    {
        private static readonly object setLocker = new object();
        private static readonly object getLocker = new object();
        private static readonly string filePath = @"Settings\HanYang.cfg";
        private static HanYangConfig _dat;

        public static HanYangConfig Get
        {
            get
            {
                if (_dat == null)
                {
                    lock (getLocker)
                    {
                        JSON.FrJsonFile(out _dat, filePath);
                    }
                }
                return _dat;
            }
        }

        public static void Set()
        {
            if (_dat != null)
            {
                lock (setLocker)
                {
                    JSON.ToJsonFile(_dat, filePath);
                }
            }
        }
        
        public bool UseDigit { get; set; } = false;

        public int Digit { get; set; } = 10;
    }

}
