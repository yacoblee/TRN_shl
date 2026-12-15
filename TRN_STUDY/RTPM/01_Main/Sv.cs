using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace RTPM
{
    public class Sv
    {
        private static string _filePath = @"Settings\sv.dat";
        private static object _locker = new object();
        private static Sv _sv;

        public static Sv Get
        {
            get
            {
                if(_sv == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _sv, _filePath);
                        if (_sv == null)
                            _sv = new Sv();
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

        public double SamplingTime { get; set; } = 0.5d;

        public double CalibrationStartTime { get; set; }
    }
}
