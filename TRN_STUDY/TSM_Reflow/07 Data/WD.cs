using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TSM_Reflow
{
    public class WD
    {
        #region Static
        private static readonly object locker = new object();
        private static readonly string filePath = @"Settings\WD.dat";

        private static WD wd;

        public static WD Get
        {
            get
            {
                if (wd == null)
                {
                    lock (locker)
                    {
                        JSON.FrJsonFile(out wd, filePath);
                        if (wd == null)
                        {
                            wd = new WD();
                        }
                    }
                }
                return wd;
            }
        }

        public static void Set()
        {
            if (wd != null)
            {
                JSON.ToJsonFile(wd, filePath);
            }
        }
        #endregion

        /// <summary>
        /// For Temp Warning
        /// </summary>
        public float[] Tmps { get; set; } = new float[32];

        public float[] TmpErrUcls { get; set; } = new float[32];

        public float[] TmpErrLcls { get; set; } = new float[32];

        public float[] TmpWrnUcls { get; set; } = new float[32];

        public float[] TmpWrnLcls { get; set; } = new float[32];

        public void ClearTmpWrns()
        {
            TmpWrnUcls = new float[32];
            TmpWrnLcls = new float[32];
        }

        public void ClearTmpErrs()
        {
            TmpErrUcls = new float[32];
            TmpErrLcls = new float[32];
        }

        public float GetTmpWrnUcl4Plc(int index)
        {
            var value = Tmps[index] + (TmpWrnUcls[index] - 1);
            if (value < 0)
            {
                value = 0;
            }
            if (65535 < value)
            {
                value = 65535;
            }
            if (PREF.Get().useTmpWithDecimalPoint)
            {
                return value * 10f;
            }
            else
            {
                return value;
            }
        }

        public float GetTmpWrnLcl4Plc(int index)
        {
            var value = Tmps[index] - (TmpWrnLcls[index] - 1);
            if (value < 0)
            {
                value = 0;
            }
            if (65535 < value)
            {
                value = 65535;
            }
            if (PREF.Get().useTmpWithDecimalPoint)
            {
                return value * 10f;
            }
            else
            {
                return value;
            }
        }
    }
}
