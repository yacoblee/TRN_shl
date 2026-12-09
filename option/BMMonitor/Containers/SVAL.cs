using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace RPMS
{
    public class SVAL
    {
        static string filepath = @"Settings\RPMS.dat";
        static object locker = new object();
        static SVAL sv;

        public static SVAL Get()
        {
            if( sv == null )
            {
                lock( locker )
                {
                    JSON.FrJsonFile( out sv, filepath );
                    if( sv == null ) sv = new SVAL();
                }
            }
            return sv;
        }

        public static void Set()
        {
            if( sv != null )
            {
                lock( locker )
                {
                    JSON.ToJsonFile( sv, filepath );
                }
            }
        }

        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 19200;
        public int TimeoutInterval_s { get; set; } = 10;
        public int RequestInterval_s { get; set; } = 30;
        public int StopDetectionInterval_s { get; set; } = 60;
        public Dictionary<int, int> RequestAddress { get; set; } = new Dictionary<int, int>()
        {
            { 0, 16 },
            { 16, 16 }
        };

        public List<int> SVIdxs { get; set; }

        public List<int> UCLs { get; set; }

        public List<int> LCLs { get; set; }

        /// <summary>
        /// Enabel the rpm display of the blower motor.
        /// </summary>
        public bool UseRPMS { get; set; }

        public bool RPMS_IsVisible { get; set; }

        public bool RPMS_EnableCoolMotors { get; set; }

        public bool RPMS_HideValues { get; set; }

        public bool RPMS_UseBot { get; set; } = true;
    }
}
