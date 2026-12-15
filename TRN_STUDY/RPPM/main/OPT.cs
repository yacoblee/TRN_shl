using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace RPPM
{
    public class OPT
    {
        private readonly static object _locker = new object();
        private readonly static object _locker2 = new object();
        private readonly static string _filepath = @"Settings\Option.dat";
        private static OPT _opt;

        public static OPT Get
        {
            get
            {
                if (_opt == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _opt, _filepath);
                    }
                }
                return _opt;
            }
        }

        public static void Set()
        {
            if (_opt != null)
            {
                lock (_locker2)
                {
                    JSON.ToJsonFile(_opt, _filepath); 
                }
            }
        }

        public ECompany Company { get; set; } = ECompany.Default;

        public int AlarmDelayCycle { get; set; } = 3;
    }
}
