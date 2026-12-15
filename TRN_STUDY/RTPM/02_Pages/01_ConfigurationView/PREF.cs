using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace RTPM
{
    public partial class PREF
    {
        #region static

        private static readonly object _getLocker = new object();
        private static readonly object _setLocker = new object();
        private static readonly string _FileName = "Settings\\rtpm.pref";
        private static PREF _Pref;

        public static PREF Get()
        {
            if (_Pref == null)
            {
                lock (_getLocker)
                {
                    JSON.FrJsonFile(out _Pref, _FileName);
                    if (_Pref == null)
                    {
                        _Pref = new PREF();
                    }
                }
            }
            return _Pref;
        }

        public static void Set()
        {
            if (_Pref != null)
            {
                lock (_setLocker)
                {
                    JSON.ToJsonFile(_Pref, _FileName);
                }
            }
        }

        #endregion

        public bool IsChartReversed { get; set; } = false;

        public int MmiSyncDelayTime_sec { get; set; } = 0;

        public bool UseDebugLog { get; set; }

        public ProfileType ProfileType { get; set; } = ProfileType.SMP306;

        public int Ramp1Unit { get; set; } = 30;
        
        public int Ramp2Unit { get; set; } = 20;
        
        public int CoolUnit { get; set; } = 20;

        public bool UseSimulation { get; set; } = false;

        public string ImageFilePath { get; set; }

        public bool UseZoneDisplay { get; set; } = false;

        public bool ShowPcbMoveMarker { get; set; } = true;
    }

}
