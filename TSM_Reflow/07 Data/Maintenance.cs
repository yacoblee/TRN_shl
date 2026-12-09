using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TSM_Reflow
{
    public class Maintenance
    {
        private static Maintenance _sub;
        private static object _lock = new object();

        public static Maintenance Get {
            get {
                if( _sub == null ) {
                    lock( _lock ) {
                        _sub = new Maintenance();
                    }
                }
                return _sub;
            }
        }

        public Maintenance()
        {
            Array.Clear( settingTimes, 0, settingTimes.Length );
            Array.Clear( targetTimes, 0, targetTimes.Length );
            SettingTimes[0] = 15;
        }

        private int[] settingTimes = new int[10];
        private int[] targetTimes = new int[10];

        public int[] SettingTimes {
            get {
                return settingTimes;
            }

            set {
                settingTimes = value;
            }
        }

        public int[] RemainingTimes {
            get {
                return targetTimes;
            }

            set {
                targetTimes = value;
            }
        }

        //private DateTime[] _settingTimes = new DateTime[10];
        //public DateTime[] SettingTimes
        //{
        //    get { return _settingTimes; }
        //    set { _settingTimes = value; }
        //}
    }
}
