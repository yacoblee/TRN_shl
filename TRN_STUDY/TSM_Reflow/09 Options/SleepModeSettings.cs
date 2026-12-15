using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using TsmReference;

namespace TSM_Reflow
{
    public partial class SleepModeSV
    {
        private static SleepModeSV _Data;
        private static readonly object _GetLocker = new object();
        private static readonly object _SetLocker = new object();
        private static readonly string _FilePathWithExt = "SleepModeSV.dat";


        public static SleepModeSV Get()
        {
            if( _Data == null )
            {
                lock( _GetLocker )
                {
                    JSON.FrJsonFile( out _Data, _FilePathWithExt );
                    if( _Data == null )
                    {
                        _Data = new SleepModeSV();
                    }
                }
            }

            return _Data;
        }

        public static void Set()
        {
            if( _Data != null )
            {
                lock( _SetLocker )
                {
                    JSON.ToJsonFile( _Data, _FilePathWithExt );
                }
            }
        }

        public override string ToString()
        {
            return JSON.ToJson( _Data );
        }

        // Wakeup Mode. V190902

        public string Wakeup_FileNameWithExt { get; set; } = PREF.Get().SetCurrentJobFileName;

        public string Wakeup_FilePath => Path.Combine( PREF2.Get.JobDirPath, Wakeup_FileNameWithExt );

        // Sleep Mode Lv1. V190902

        public bool SleepMode1_Enabled { get; set; }

        public string SleepMode1_FileNameWithExt { get; set; } = "SleepLv1.tsm";

        public string SleepMode1_FilePath => Path.Combine( PREF2.Get.JobDirPath, SleepMode1_FileNameWithExt );

        public int SleepMode1_Interval { get; set; }

        // Sleep Mode Lv2. V190902

        public bool SleepMode2_Enabled { get; set; }

        public string SleepMode2_FileNameWithExt { get; set; } = "SleepLv2.tsm";

        public string SleepMode2_FilePath => Path.Combine( PREF2.Get.JobDirPath, SleepMode2_FileNameWithExt );

        public int SleepMode2_Interval { get; set; }
    }
}
