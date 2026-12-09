using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TSM_Reflow
{
    public class SSGJSv
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\SSGJ.dat";
        private static SSGJSv _sv;

        public static SSGJSv Get
        {
            get
            {
                if(_sv == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _sv, _filePath);
                        if (_sv == null)
                            _sv = new SSGJSv();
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

        public string Job1 { get; set; }

        public string Job2 { get; set; }
    }
}
