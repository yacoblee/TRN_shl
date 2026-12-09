using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RTPM {
    public class StatusValues {
        private static StatusValues _sv;
        static object _Locker = new object();

        public static StatusValues Get() {
            if (_sv == null )
            {
                lock( _Locker )
                {
                    _sv = new StatusValues();
                }
            }
            return _sv;
        }

        // =========================

        public StatusValues() {
            ProfileRecipe = string.Empty;
            ProfileResults = string.Empty;
            Sensors = string.Empty;
            ProfilePwis = string.Empty;
        }

        // fdc v1
        public string FDC1_SEN { get; set; }
        public string FDC1_RST { get; set; }
        public string FDC1_SoakDwell { get; set; }
        public string FDC1_RST_4Line { get; set; }

        // fdc v2
        public string ProfileRecipe { get; set; }
        public string ProfileResults { get; set; }
        public string Sensors { get; set; }
        public string ProfilePwis { get; set; }

        // standard
        public string RTPM_SEN { get; set; }
        public string RTPM_SVs { get; set; }
        public string RTPM_CHs { get; set; }
        public string RTPM_TCs { get; set; }
    }
}
