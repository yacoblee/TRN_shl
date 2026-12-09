using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace HanYangSemiConductorVietnam
{
    public class SV
    {
        #region static
        private static readonly object _locker = new object();
        private static readonly string _filePath = "Settings\\HanYangSemiConductorVietnam.dat";
        private static SV _dat;

        public static SV Get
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

        public Dictionary<string, string> MatchingData { get; set; } = new Dictionary<string, string>();
    }
}
