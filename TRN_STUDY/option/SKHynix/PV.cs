using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SKHynix
{
    public partial class PV
    {
        public enum EQP_STATE
        {
            DOWN = 0,   // IDLE과 RUN이 아닌 모든 상태.
            IDLE,       // 장비 안정화 (O) + 리플로우 내 제품 (X)
            RUN         // 장비 안정화 (O) + 리플로우 내 제품 (O)
        }
        public EQP_STATE EqpState {
            get
            {
                if( EqpStandby && PcbExists )
                    return EQP_STATE.RUN;
                else if( EqpStandby && !PcbExists )
                    return EQP_STATE.IDLE;
                else
                    return EQP_STATE.DOWN;
            }
        }
        public bool EqpStandby { get; set; } = false;
        public bool PcbExists { get; set; } = false;

        public enum DUMMY_MODE { OFF = 0, ON }
        public DUMMY_MODE DummyMode { get; set; } = DUMMY_MODE.OFF;
        public int DummyCountPV { get; set; } = 0;
        public int DummyCountSV { get; set; } = 0;

        public enum CTRL_MODE { Offline = 0, OnlineLocal, OnlineRemote }
        public CTRL_MODE CtrlMode { get; set; } = CTRL_MODE.Offline;

        public bool[] AlarmState { get; set; } = new bool[51];
        public bool IsAlarm { get => AlarmState.Any( x => x ); }

        public string SW_VER { get; set; }
        public string RCP_NAME { get; set; }

        public float[] TMP { get; set; } = new float[32];
        public float[] BMS { get; set; } = new float[5];
        public float[] CVS { get; set; } = new float[2];
        public float PPM { get; set; }

        public bool PCBExists { get; set; }

        public float[] SUCTION_SPEED { get; set; } = new float[12];

        public float[] RPPM_PPM_PV { get; set; } = new float[12];

        public float[] RTPM_Sensor_PV { get; set; } = new float[12];

        // CH
        public float[] RTPM_CH_1stSoakTIM { get; set; } = new float[6];
        public float[] RTPM_CH_1stSoakPWI { get; set; } = new float[6];
        public float[] RTPM_CH_1stSoakSLP { get; set; } = new float[6];

        public float[] RTPM_CH_PreHeatingTIM { get; set; } = new float[6];
        public float[] RTPM_CH_PreHeatingPWI { get; set; } = new float[6];
        public float[] RTPM_CH_PreHeatingSLP { get; set; } = new float[6];

        public float[] RTPM_CH_2ndSoakTIM { get; set; } = new float[6];
        public float[] RTPM_CH_2ndSoakPWI { get; set; } = new float[6];
        public float[] RTPM_CH_2ndSoakSLP { get; set; } = new float[6];

        public float[] RTPM_CH_ReflowTIM { get; set; } = new float[6];
        public float[] RTPM_CH_ReflowPWI { get; set; } = new float[6];

        public float[] RTPM_CH_CoolingDownTIM { get; set; } = new float[6];
        public float[] RTPM_CH_CoolingDownPWI { get; set; } = new float[6];
        public float[] RTPM_CH_CoolingDownSLP { get; set; } = new float[6];

        public float[] RTPM_CH_PeakTMP { get; set; } = new float[6];
        public float[] RTPM_CH_PeakPWI { get; set; } = new float[6];

        // TC
        public float[] RTPM_TC_1stSoakTIM { get; set; } = new float[6];
        public float[] RTPM_TC_1stSoakPWI { get; set; } = new float[6];
        public float[] RTPM_TC_1stSoakSLP { get; set; } = new float[6];

        public float[] RTPM_TC_PreHeatingTIM { get; set; } = new float[6];
        public float[] RTPM_TC_PreHeatingPWI { get; set; } = new float[6];
        public float[] RTPM_TC_PreHeatingSLP { get; set; } = new float[6];

        public float[] RTPM_TC_2ndSoakTIM { get; set; } = new float[6];
        public float[] RTPM_TC_2ndSoakPWI { get; set; } = new float[6];
        public float[] RTPM_TC_2ndSoakSLP { get; set; } = new float[6];

        public float[] RTPM_TC_ReflowTIM { get; set; } = new float[6];
        public float[] RTPM_TC_ReflowPWI { get; set; } = new float[6];

        public float[] RTPM_TC_CoolingDownTIM { get; set; } = new float[6];
        public float[] RTPM_TC_CoolingDownPWI { get; set; } = new float[6];
        public float[] RTPM_TC_CoolingDownSLP { get; set; } = new float[6];

        public float[] RTPM_TC_PeakTMP { get; set; } = new float[6];
        public float[] RTPM_TC_PeakPWI { get; set; } = new float[6];
    }

    public partial class PV
    {
        private static PV _status;
        private static object _Lock = new object();

        public static PV Get()
        {
            if( _status == null )
            {
                lock( _Lock )
                {
                    _status = new PV();
                }
            }
            return _status;
        }
    }
}
