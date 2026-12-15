using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using TsmReference;

namespace TSM_Reflow
{
    public partial class AutoCleanSettings
    {
        private static AutoCleanSettings _Data;
        private static readonly object _GetLocker = new object();
        private static readonly object _SetLocker = new object();
        private static readonly string _FilePathWithExt = "Settings//AutoCleanSettings.dat";


        public static AutoCleanSettings Get
        {
            get
            {
                if (_Data == null)
                {
                    lock (_GetLocker)
                    {
                        JSON.FrJsonFile(out _Data, _FilePathWithExt);
                        if (_Data == null)
                        {
                            _Data = new AutoCleanSettings();
                        }
                    }
                }

                return _Data;
            }
        }

        public static void Set()
        {
            if (_Data != null)
            {
                lock (_SetLocker)
                {
                    JSON.ToJsonFile(_Data, _FilePathWithExt);
                }
            }
        }

        public override string ToString()
        {
            return JSON.ToJson(_Data);
        }

        public string Wakeup_FileNameWithExt { get; set; } = PREF.Get().SetCurrentJobFileName;

        public string Wakeup_FilePath => Path.Combine(PREF2.Get.JobDirPath, Wakeup_FileNameWithExt);

        public int WakeupTime_sec { get; set; } = 30 * 60;

        public bool IsUsed { get; set; }

        public string Clean_FileNameWithExt => "AutoCleaning.tsm";

        public string Clean_FilePath => Path.Combine(PREF2.Get.JobDirPath, Clean_FileNameWithExt);

        public enum ModeAfterCleanOption
        {
            AutoStop,
            AutoRun,
            ManualRun,
        }
        public ModeAfterCleanOption ModeAfterCleaning { get; set; } = ModeAfterCleanOption.AutoStop;
    }
}
