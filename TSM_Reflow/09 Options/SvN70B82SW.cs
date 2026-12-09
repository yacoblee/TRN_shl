using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TSM_Reflow
{
    public class SvN70B82SW
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\SvN70B92SW.ini";
        private static SvN70B82SW _sv;

        public static SvN70B82SW Get
        {
            get
            {
                if(_sv == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _sv, _filePath);
                        if (_sv == null)
                        {
                            _sv = new SvN70B82SW();
                        }
                    }
                }

                return _sv;
            }
        }

        public static void Set()
        {
            if(_sv != null)
            {
                JSON.ToJsonFile(_sv, _filePath);
            }
        }

        public string AmessFilePath { get; set; } = @"C:\AMESS\FDC.test";

        public string FdcDirPath { get; set; } = @"C:\SLDO";

        public string TargetFdcDirPath { get; set; } = @"C:\EDIP";

    }
}
