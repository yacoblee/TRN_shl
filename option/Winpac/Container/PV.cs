using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace Winpac
{
    public partial class PV
    {
        public enum EQP_STATE
        {
            DOWN = 0,   // IDLE과 RUN이 아닌 모든 상태.
            IDLE,       // 장비 안정화 (O) + 리플로우 내 제품 (X)
            RUN         // 장비 안정화 (O) + 리플로우 내 제품 (O)
        }
        public string EqpStatus
        {
            get
            {
                if (EqpStandby && PcbExists)
                {
                    return EQP_STATE.RUN.ToString();
                }
                else if (EqpStandby && !PcbExists)
                {
                    return EQP_STATE.IDLE.ToString();
                }
                else
                {
                    return EQP_STATE.DOWN.ToString();
                }
            }
        }
        public bool EqpStandby { get; set; } = false;
        public bool PcbExists { get; set; } = false;

        public enum CTRL_MODE { Offline = 0, OnlineLocal, OnlineRemote }
        public CTRL_MODE CtrlMode { get; set; } = CTRL_MODE.Offline;

        public bool[] AlarmState { get; set; } = new bool[51];
        public bool IsAlarm { get => AlarmState.Any(x => x); }
    }

    public partial class PV
    {
        private static PV _status;
        private static object _Lock = new object();

        public static PV Get()
        {
            if (_status == null)
            {
                lock (_Lock)
                {
                    _status = new PV();
                }
            }
            return _status;
        }
    }
}
