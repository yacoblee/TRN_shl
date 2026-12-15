using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PJELEC
{
    public class PV
    {
        #region STATIC

        private static readonly object locker = new object();
        private static PV pv;

        public static PV Get
        {
            get
            {
                if( pv == null )
                {
                    lock( locker )
                    {
                        pv = new PV();
                    }
                }
                return pv;
            }
        }

        #endregion

        public enum MODE { NONE = 0, IDLE = 1, RUN = 2, STOP = 3 }
        public MODE Mode
        {
            get
            {
                if( IsAlarmed )
                {
                    return MODE.STOP;
                }
                else if( IsAutoMode && IsStandby && IsPcbExists && !IsAlarmed )
                {
                    return MODE.RUN;
                }
                else
                {
                    return MODE.IDLE;
                }
            }
        }
        public MODE OldMode { get; set; }

        public bool IsStandby { get; set; } = false;
        public bool IsPcbExists { get; set; } = false;
        public bool IsAutoMode { get; set; } = false;
        public bool IsAlarmed { get; set; } = false;

        public Queue<string> Barcode { get; set; } = new Queue<string>();
        public float O2 { get; set; } = 0;
        public float FAN_RPM1 { get; set; } = 0;
        public float FAN_RPM2 { get; set; } = 0;
        public float FAN_RPM3 { get; set; } = 0;
        public float SPEED1 { get; set; } = 0;
        
        public float TEMP1 { get; set; } = 0;
        public float TEMP2 { get; set; } = 0;
        public float TEMP3 { get; set; } = 0;
        public float TEMP4 { get; set; } = 0;
        public float TEMP5 { get; set; } = 0;
        public float TEMP6 { get; set; } = 0;
        public float TEMP7 { get; set; } = 0;
        public float TEMP8 { get; set; } = 0;
        public float TEMP9 { get; set; } = 0;
        
        public float TEMP10 { get; set; } = 0;
        public float TEMP11 { get; set; } = 0;
        public float TEMP12 { get; set; } = 0;
        public float TEMP13 { get; set; } = 0;
        public float TEMP14 { get; set; } = 0;
        public float TEMP15 { get; set; } = 0;
        public float TEMP16 { get; set; } = 0;
        public float TEMP17 { get; set; } = 0;
        public float TEMP18 { get; set; } = 0;
        public float TEMP19 { get; set; } = 0;
        
        public float TEMP20 { get; set; } = 0;
        public float TEMP21 { get; set; } = 0;
        public float TEMP22 { get; set; } = 0;
        public float TEMP23 { get; set; } = 0;
        public float TEMP24 { get; set; } = 0;
        public float TEMP25 { get; set; } = 0;
        public float TEMP26 { get; set; } = 0;
        public float TEMP27 { get; set; } = 0;
        public float TEMP28 { get; set; } = 0;
        public float TEMP29 { get; set; } = 0;

        public float TEMP30 { get; set; } = 0;
        public float TEMP31 { get; set; } = 0;
        public float TEMP32 { get; set; } = 0;

    }
}
