using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TSMClientForSEG
{
    public class PV
    {
        private static readonly object _locker = new object();
        private static PV _pv;

        public static PV Get
        {
            get
            {
                if (_pv == null)
                {
                    lock (_locker)
                    {
                        _pv = new PV();
                    }
                }
                return _pv;
            }
        }

        public string RecipeDir { get; set; } = @"C:\TSM\TSM_Reflow\Job";

        public string NowJobName1 { get; set; }

        public string NewJobName1 { get; set; }

        public string NowJobName2 { get; set; }

        public string NewJobName2 { get; set; }

        public JOB NowJob1 { get; set; }
        public JOB NowJob2 { get; set; }
        public JOB NewJob1 { get; set; }
        public JOB NewJob2 { get; set; }

        public bool IsJob1Equal { get; set; }

        public bool IsJob2Equal { get; set; }

        public string[] RecipeList { get; set; }

        public bool IsAlarmed { get; set; }

        public string AlarmCode { get; set; }

        public string AlarmMessage { get; set; }

        public bool RecipeChangeInProgress { get; set; }

        public bool ReflowStandby { get; set; }

        public string LampState { get; set; } = "000";

        /// <summary>
        /// 1: 작업, 2: 대기
        /// </summary>
        public string GetMWaitResult(int lane)
        {
            var result = 2;

            if (lane == 0)
            {
                if (PcbCntExistingInReflow.Any(x => x > 0))
                {
                    result = 1;
                }
            }
            else if (lane == 1)
            {
                if (PcbCntExistingInReflow[0] > 0)
                {
                    result = 1;
                }
            }
            else
            {
                if (PcbCntExistingInReflow[1] > 0)
                {
                    result = 1;
                }
            }

            return result.ToString();
        }

        public string GetMWaitTime(int lane)
        {
            var result = 0;

            if (lane == 0) // All
            {
                result = MWaitTime_s.Max();
            }
            else if (lane == 1)
            {
                result = MWaitTime_s[0];
            }
            else
            {
                result = MWaitTime_s[1];
            }

            return result.ToString();
        }

        // 제품 배출 예상 완료 시간 (초)
        public int[] MWaitTime_s { get; set; } = new int[2];

        public string[] MWaitParams { get; set; } = new string[2];

        /// <summary>
        /// 0: 기종변경, 1: 작업, 2: 대기, 
        /// </summary>
        public string GetMStatusResult(string lane)
        {
            var result = 0;

            if (lane == "T")
            {
                if (PcbCntExistingInReflow.Any(x => x > 0))
                    result = 1;
                else if (!ReflowStandby)
                    result = 0;
                else 
                    result = 2;
            }
            else if (lane == "F")
            {
                if (PcbCntExistingInReflow[0] > 0)
                    result = 1;
                else if (!ReflowStandby)
                    result = 0;
                else
                    result = 2;
            }
            else
            {
                if (PcbCntExistingInReflow[1] > 0)
                    result = 1;
                else if (!ReflowStandby)
                    result = 0;
                else
                    result = 2;
            }

            return result.ToString();

        }

        public int[] PcbCntExistingInReflow { get; set; } = new int[4];

    }
}
