using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HSMS;
using TsmReference;
using System.Threading.Tasks;
using System.Collections;
using TSM_Reflow.Login;
using System.IO;
using System.Runtime.Remoting.Channels;

namespace TSM_Reflow
{
    public partial class PV : IPV
    {
        #region Private Fields
        private float[] _tmpPv = new float[32];
        private float[] _bmsPv = new float[5];
        private float[] _cvsPv = new float[2];
        private decimal[] _cvwPv = new decimal[2];
        private float _airPv = 0;


        //private bool _isGreen = false;
        private bool _isAirCalib = false;
        private bool _isTmpCalib = false;
        bool _isTCCalibStart = false;
        bool _isTCCalibStop = false;
        bool _isN2CalibStart = false;
        bool _isN2CalibStop = false;

        private TOWER_LAMP _lamp;
        private int[] _icnt = new int[4];
        private int[] _ocnt = new int[4];

        private float _accPower;
        private float _curPower;
        private float _accFlow;
        private float _curFlow;

        bool _login = false;
        string _loginId = string.Empty;

        LOGIN_LV _loginLv = LOGIN_LV.LOGOUT;

        private bool[] _smemaBlock = { false, false, false, false };
        private int _D40_Switch = 0;
        private readonly object D1206Locker = new object();
        private int d1206 = 0;
        private readonly object D1207Locker = new object();
        private int d1207 = 0;
        private string _NewBarcode = string.Empty;
        private int d1258 = 0;
        private readonly object D1258Locker = new object();
        private int d1280 = 0;
        private readonly object D1280Locker = new object();

        private readonly object D3602Locker = new object();
        private int d3602 = 0;
        private readonly object D3603Locker = new object();
        private int d3603 = 10;


        #endregion

        public PV()
        {
            RTPM_FDC1_SEN = string.Empty;
            RTPM_FDC1_RST = string.Empty;
            RTPM_FDC1_RST_4Line = string.Empty;
            RPPM_FDC1_PRF = string.Empty;
        }

        //public NLogger5 DebugLog { get; set; } = new NLogger5("MMI_DEBUG", "MMI_DEBUG");

        public bool RTSMConnected { get; set; } = false;

        public int D1300PcbDropErrorDelayTime { get; set; } = 0;

        public string RTPM_FDC1_SEN { get; set; }
        public string RTPM_FDC1_RST { get; set; }
        public string RTPM_FDC1_SoakDwell { get; set; }
        public string RTPM_FDC1_RST_4Line { get; set; }
        public string RPPM_FDC1_PRF { get; set; }
        public float[] TmpPv => _tmpPv;
        public float[] BmsPv => _bmsPv;
        public float[] SctPv { get; private set; } = new float[12];
        public float[] CvsPvConverted => _cvsPv;
        public decimal[] CvwPvs => _cvwPv;
        public float AirPv
        {
            get => _airPv;
            set
            {
                if (_airPv != value)
                {
                    var pre = _airPv;
                    _airPv = value;
                    Air_ValueChanged?.Invoke(pre, value);

                    IsAirError = _airSv <= _airPv;
                }
            }
        }
        public bool IsN2Calibrating
        {
            get
            {
                return _isAirCalib;
            }
            set
            {
                _isAirCalib = value;
            }
        }
        public bool IsTCCalibrating
        {
            get
            {
                return _isTmpCalib;
            }

            set
            {
                _isTmpCalib = value;
            }
        }
        public bool IsTCCalibStart
        {
            get
            {
                return _isTCCalibStart;
            }

            set
            {
                _isTCCalibStart = value;
            }
        }
        public bool IsTCCalibStop
        {
            get
            {
                return _isTCCalibStop;
            }

            set
            {
                _isTCCalibStop = value;
            }
        }
        public bool IsN2CalibStart
        {
            get
            {
                return _isN2CalibStart;
            }

            set
            {
                _isN2CalibStart = value;
            }
        }
        public bool IsN2CalibStop
        {
            get
            {
                return _isN2CalibStop;
            }

            set
            {
                _isN2CalibStop = value;
            }
        }
        public TOWER_LAMP Lamp
        {
            get
            {
                return _lamp;
            }

            set
            {
                if (_lamp != value)
                {
                    _lamp = value;
                    Lamp_StateChanged?.Invoke(value);
                }
            }
        }
        public float AccPower
        {
            get
            {
                return _accPower;
            }

            set
            {
                if (_accPower != value)
                {
                    var pre = _accPower;
                    _accPower = value;
                    AccPowerChanged?.Invoke(pre, value);
                }
            }
        }
        public float CurPower
        {
            get
            {
                return _curPower;
            }

            set
            {
                if (_curPower != value)
                {
                    var pre = _curPower;
                    _curPower = value;
                    CurPowerChanged?.Invoke(pre, value);
                }
            }
        }
        public float AccFlow
        {
            get
            {
                return _accFlow;
            }

            set
            {
                if (_accFlow != value)
                {
                    var pre = _accFlow;
                    _accFlow = value;
                    AccFlowChanged?.Invoke(pre, value);
                }
            }
        }
        public float CurFlow
        {
            get
            {
                return _curFlow;
            }

            set
            {
                if (_curFlow != value)
                {
                    var pre = _curFlow;
                    _curFlow = value;
                    CurFlowChanged?.Invoke(pre, value);
                }
            }
        }
        public LOGIN_LV LoginLv
        {
            get
            {
                return _loginLv;
            }

            set
            {
                _loginLv = value;
            }
        }
        public bool Login
        {
            get
            {
                return _login;
            }

            set
            {
                if (_login != value)
                {
                    _login = value;
                    if (!_login)
                    {
                        LoginLv = LOGIN_LV.LOGOUT;
                        LoginId = string.Empty;
                    }
                }
            }
        }
        public string LoginId
        {
            get
            {
                return _loginId;
            }

            set
            {
                _loginId = value;
            }
        }
        public bool ASE_ForwardEquipReady { get; set; } = false;
        public decimal[] AcwPvs { get; set; } = new decimal[2];
        public int D40_Switch
        {
            get
            {
                return _D40_Switch;
            }

            set
            {
                _D40_Switch = value;
            }
        }
        private bool[] _hasHighTempAlarm = new bool[32];
        public int UpsValue { get; set; } = 0;
        public float[] EfficiencyOfHeaters { get; set; } = new float[32];
        public bool PcbExistsAll { get => PcbExists?.Any(x => x) ?? false; }
        public bool[] PcbExists { get; set; } = new bool[4];
        public int[] PcbExistingCounts { get; set; } = new int[4];

        // PLC에 설정 변경 명령을 보낼 때 질소 모드 등이 안바뀌게 하는 목적으로 쓸 때 이 값을 기본으로 사용한다.
        public int D39Writeonly
        {
            get
            {
                var val = 0;

                val = val.SetBit(REF.D39.B09_AIR_MODE, D39Readonly[9]);
                val = val.SetBit(REF.D39.B11_AIR_PPM, D39Readonly[11]);
                val = val.SetBit(REF.D39.B12_SUB_MOTOR_OFF_SWITCH, D39Readonly[12]);

                return val;
            }
        }
        private int d1155 = 0;
        private readonly object D1155Locker = new object();
        public int D1155
        {
            get => d1155;
            set
            {
                lock (D1155Locker)
                {
                    d1155 = value;
                }
            }
        }

        public int D1206
        {
            get => d1206;
            set
            {
                lock (D1206Locker)
                {
                    d1206 = value;
                }
            }
        }
        public int D1207
        {
            get => d1207;
            set
            {
                lock (D1207Locker)
                {
                    d1207 = value;
                }
            }
        }

        public int D1258
        {
            get => d1258;
            set
            {
                lock (D1258Locker)
                {
                    d1258 = value;
                }

            }
        }
        public int D1280
        {
            get => d1280;
            set
            {
                lock (D1280Locker)
                {
                    d1280 = value;
                }

            }
        }


        public int D3602
        {
            get => d3602;
            set
            {
                lock (D3602Locker)
                {
                    d3602 = value;
                }
            }
        }

        public int D3603
        {
            get => d3603;
            set
            {
                lock (D3603Locker)
                {
                    d3603 = value;
                }
            }
        }
        public bool[] BCD_TriggerState { get; set; } = new bool[4];
        public string OldBarcode { get; private set; } = string.Empty;
        public string NewBarcode
        {
            get => _NewBarcode;
            set
            {
                OldBarcode = _NewBarcode;
                _NewBarcode = value;
            }
        }

        public bool[] FmsCoolingMotorErrors { get; set; } = new bool[6];

        public bool[] FmsCirculatingMotorErrors { get; set; } = new bool[3];

        public bool[] AutoCleaningMotorErrors { get; set; } = new bool[2];

        public bool IsPcbInputWaitingForSamsungTowerLamp { get; set; }
        public BcdSysType D5549_BcdSysType { get; set; } = BcdSysType.NONE;

        private REFLOW_MODE _mode;
        public REFLOW_MODE ReflowMode
        {
            get => _mode;
            set
            {
                if (_mode != value)
                {
                    _mode = value;
                    ModeChanged?.Invoke(value);
                }
            }
        }

        public string JobNameNoExt => System.IO.Path.GetFileNameWithoutExtension(_jobFilePath);

        private string _jobFilePath;
        public string JobFilePath
        {
            get
            {
                return _jobFilePath;
            }

            set
            {
                if (_jobFilePath != value)
                {
                    _jobFilePath = value;
                    JobSelected?.Invoke(value);
                }
            }
        }

        public string[] JobNames
        {
            get
            {
                if (!Directory.Exists(PREF2.Get.JobDirPath))
                    return null;
                var fileNameArray = Directory.GetFiles(PREF2.Get.JobDirPath, "*" + REF.JOB_FILE_EXTENSION);
                if (fileNameArray == null)
                    return null;
                if (fileNameArray.Length < 0)
                    return null;

                var list = new List<string>();
                foreach (string name in fileNameArray)
                {
                    if (System.IO.File.GetAttributes(name) != FileAttributes.Hidden)
                    {
                        list.Add(Path.GetFileName(name));
                    }
                }

                return list.ToArray();
            }
        }

        public string[] JobNamesNoExt => JobNames.Select(x => x.GetFileNameNoExt()).ToArray();

        private bool _Standby = false;
        public bool IsReflowStandby
        {
            get { return _Standby; }
            set
            {
                if (_Standby != value)
                {
                    _Standby = value;
                    StandbyChanged?.Invoke(value);
                }
            }
        }

        public bool IsN2Stabilized => PLC.Get[DM.D41_SWITCH].IsBitOn(11);
        public bool IsTempStabilized => PLC.Get[DM.D41_SWITCH].IsBitOn(13);

        //lkb 26.03.01
        public bool is1LanePWBOK => PLC.Get[DM.D3602_STD_TSM_BARCODE].IsBitOn(1);
        // NAMUGA / 1Lane Barcode 인식 완료 상태
        public bool is1LaneScannerOK => PLC.Get[DM.D3602_STD_TSM_BARCODE].IsBitOn(2);
        //lkb 26.03.01
        public bool is2LanePWBOK => PLC.Get[DM.D3602_STD_TSM_BARCODE].IsBitOn(5);
        // NAMUGA / 2Lane Barcode 인식 완료 상태
        public bool is2LaneScannerOK => PLC.Get[DM.D3602_STD_TSM_BARCODE].IsBitOn(6);
        
        private bool _isAlarm = false;
        public bool IsAlarmed
        {
            get { return _isAlarm; }
            set
            {
                if (_isAlarm != value)
                {
                    _isAlarm = value;
                    AlarmedChanged?.Invoke(value);
                }
            }
        }

        public bool IsAutoRun => ReflowMode == REFLOW_MODE.AUTO;
        public bool IsManuRun => ReflowMode == REFLOW_MODE.MANUAL;
        public bool IsAutoStop => ReflowMode == REFLOW_MODE.AUTOSTOP;
        public bool IsStop => ReflowMode == REFLOW_MODE.STOP;

        // 260307 jdh 전시회
        private int _n2Pressure;
        public int N2Pressure
        {
            get { return _n2Pressure; }
            set
            {
                if (_n2Pressure != value)
                {
                    _n2Pressure = value;
                    N2PressureChanged?.Invoke(_n2Pressure);
                }
            }
        }

        private int _frontZoneFlowRateSv;
        public int FrontZoneFlowRateSv
        {
            get { return _frontZoneFlowRateSv; }
            set
            {
                if (_frontZoneFlowRateSv != value)
                {
                    _frontZoneFlowRateSv = value;
                }
            }
        }
        private int _frontZoneFlowRatePv;
        public int FrontZoneFlowRatePv
        {
            get { return _frontZoneFlowRatePv; }
            set
            {
                if (_frontZoneFlowRatePv != value)
                {
                    bool isFront = true;
                    _frontZoneFlowRatePv = value;
                    FlowRatePvChanged?.Invoke(isFront, _frontZoneFlowRatePv);
                }
            }
        }
        private int _exitZoneFlowRateSv;
        public int ExitZoneFlowRateSv
        {
            get { return _exitZoneFlowRateSv; }
            set
            {
                if (_exitZoneFlowRateSv != value)
                {
                    _exitZoneFlowRateSv = value;
                }
            }
        }
        private int _exitZoneFlowRatePv;
        public int ExitZoneFlowRatePv
        {
            get { return _exitZoneFlowRatePv; }
            set
            {
                if (_exitZoneFlowRatePv != value)
                {
                    bool isFront = false;
                    _exitZoneFlowRatePv = value;
                    FlowRatePvChanged?.Invoke(isFront, _exitZoneFlowRatePv);
                }
            }
        }
        private int _o2AnalyzerSolValveState;
        public int O2AnalyzerSolValveState
        {
            get { return _o2AnalyzerSolValveState; }
            set
            {
                if (_o2AnalyzerSolValveState != value)
                {
                    _o2AnalyzerSolValveState = value;
                    O2AnalyzerSolValveStateChanged?.Invoke(_o2AnalyzerSolValveState);
                }
            }
        }


        // methods

        public void SetTmp(int idx, float val)
        {
            if (idx < 32 && _tmpPv[idx] != val)
            {
                var pre = _tmpPv[idx];
                _tmpPv[idx] = val;

                Tmp_ValueChanged?.Invoke(idx, pre, val);
            }
        }
        public void SetBms(int idx, float val)
        {
            if (idx < 5 && _bmsPv[idx] != val)
            {
                var pre = _bmsPv[idx];
                _bmsPv[idx] = val;
                Bms_ValueChanged?.Invoke(idx, pre, val);
            }
        }
        public void SetCvsPv(int idx, float val)
        {
            if (idx < 2 && _cvsPv[idx] != val)
            {
                var pre = _cvsPv[idx];
                _cvsPv[idx] = val;
                Cvs_ValueChanged?.Invoke(idx, pre, val);
            }
        }
        public void SetCvw(int idx, decimal val)
        {
            if (idx < 2 && _cvwPv[idx] != val)
            {
                var pre = _cvwPv[idx];
                _cvwPv[idx] = val;
                Cvw_ValueChanged?.Invoke(idx, pre, val);
            }
        }
        public void SetICnt(int lane, int cnt)
        {
            if (_icnt[lane] != cnt)
            {
                _icnt[lane] = cnt;
                PcbIcntChanged?.Invoke(_icnt.Aggregate((x1, x2) => x1 + x2));
            }
        }
        public void SetOCnt(int lane, int cnt)
        {
            if (_ocnt[lane] != cnt)
            {
                _ocnt[lane] = cnt;
                PcbOcntChanged?.Invoke(_ocnt.Aggregate((x1, x2) => x1 + x2));
            }
        }
        public int GetICnt(int lane)
        {
            return _icnt[lane];
        }
        public int GetOCnt(int lane)
        {
            return _ocnt[lane];
        }
        public void SetSmemaBlock(int lane, bool block)
        {
            if (_smemaBlock[lane] != block)
            {
                _smemaBlock[lane] = block;
                SmemaBlockChanged?.Invoke(lane, block);
            }
        }
        public void SetAcw(int id, int val)
        {
            if (AcwPvs == null)
                return;

            if (AcwPvs[id] != val)
            {
                AcwPvs[id] = val;
                Acw_ValueChanged?.Invoke(id);
            }
        }
        public void SetHighTempAlarm(int id, bool state)
        {
            if (_hasHighTempAlarm[id] != state)
            {
                _hasHighTempAlarm[id] = state;
                for (var i = 0; i < _hasHighTempAlarm?.Length; i++)
                {
                    if (_hasHighTempAlarm[i])
                    {
                        HighTempAlarmChanged?.Invoke(true);
                        return;
                    }
                }
                HighTempAlarmChanged?.Invoke(false);
            }
        }
        public void SetEfficiencyOfHeaters(int index, float value)
        {
            if (EfficiencyOfHeaters == null || !index.Inside(32))
                return;

            if (EfficiencyOfHeaters[index] != value)
            {
                EfficiencyOfHeaters[index] = value;
                EfficiencyOfHeatersChanged?.Invoke(index, value);
            }
        }
        public bool AIR_IsOutOfRange()
        {
            return AirPv.OutOfRange(PV.Get.AirLcl, PV.Get.AirUcl);
        }
        public bool BMS_IsOutOfRange(int idx)
        {
            return BmsPv[idx].OutOfRange(PV.Get.BmsLcl[idx], PV.Get.BmsUcl[idx]);
        }
        public bool CVS_IsOutOfRange(int idx)
        {
            return CvsPvConverted[idx].OutOfRange(PV.Get.CvsLcl[idx], PV.Get.CvsUcl[idx]);
        }
        public bool CVW_IsOutOfRange(int idx)
        {
            return CvwPvs[idx].OutOfRange(PV.Get.CvwToleranceLcl[idx], PV.Get.CvwToleranceUcl[idx]);
        }
        public bool ACW_IsOutOfRange(int idx)
        {
            return AcwPvs[idx].OutOfRange((decimal)PV.Get.AcwToleranceLcl[idx], (decimal)PV.Get.AcwToleranceUcl[idx]);
        }

        public void GetCurrentData()
        {
            ModeChanged?.Invoke(_mode);
            JobSelected?.Invoke(_jobFilePath);
            StandbyChanged?.Invoke(_Standby);
            AlarmedChanged?.Invoke(_isAlarm);
        }

        // New 220613

        /// <summary>
        /// Cm, M, Inch, mm, NA
        /// </summary>
        //public string CvsUnit => PREF.Get().GetCvsUnitString();

        //public string CvsNames => PREF.Get().SetCvsName;

        //public string CvwNames => PREF.Get().SetCvwName;

        //public int CvwOrigin => PREF.Get().SetCvwOrg;


        private string _airMode = "N2";
        private string _BmsUnit = string.Empty;
        private string _CvsUnit = string.Empty;
        private string _airUnit = string.Empty;

        private int _HeatZoneCount = 0;
        private int _EntrZoneCount = 0;
        private int _CoolZoneCount = 0;
        private int _exitZoneCount = 0;
        private float[] _tmpSv = new float[32];
        private float[] _bmsSv = new float[5];
        private float[] _cvsSv = new float[2];
        private decimal[] _cvwSv = new decimal[2];
        private float _airSv = 0;
        private float _productInputO2InterlockULValue = 1000;//lkb 260914 풍산 제품투입 인터락 산소농도
        private float _productInputO2InterlockLLValue = 500;//lkb 260914 풍산 제품투입 인터락 산소농도
        private decimal smemaInterval = -1;
        private bool subFanTurnOff = false;
        private int heaterStopTimeWhenPcbDrop = -1;
        private int n2BlockingTime = -1;
        private int pcbStopCheckTime = 0;
        private decimal[] _acvw = new decimal[2];
        private decimal _acwOffset = 0m;
        private decimal _acwTolerance = -1m;
        private decimal _cvwTolerance = -1m;
        private decimal cvwOffset = 0;
        private float _airUpperLimit;
        private float _airLowerLimit;
        private float _bmsUpperLimit = 0f;
        private float _bmsLowerLimit = 0f;
        private float _cvsUpperLimit = 0f;
        private float _cvsLowerLimit = 0f;
        float[] _PsaFlowrate = new float[5];
        float[] _TempErrorUppers = new float[32];
        float[] _TempErrorLowers = new float[32];
        float[] _TempWarningUppers = new float[32];
        float[] _TempWarningLowers = new float[32];

        public void SetTmpSv(int idx, float val)
        {
            if (idx < 32 && _tmpSv[idx] != val)
            {
                var pre = _tmpSv[idx];
                _tmpSv[idx] = val;
                TmpSvChanged?.Invoke(idx, pre, val);
            }
        }
        public void SetBmsSv(int idx, float val)
        {
            if (idx < 5 && _bmsSv[idx] != val)
            {
                var pre = _bmsSv[idx];
                _bmsSv[idx] = val;

                BmsLcl[idx] = val - BmsLowerLimit;
                BmsUcl[idx] = val + BmsUpperLimit;

                BmsSvChanged?.Invoke(idx, pre, val);
            }
        }
        public void SetCvsSv(int idx, float val)
        {
            if (idx < 2 && _cvsSv[idx] != val)
            {
                var pre = _cvsSv[idx];
                _cvsSv[idx] = val;

                CvsLcl[idx] = val - CvsLowerLimit;
                CvsUcl[idx] = val + CvsUpperLimit;

                CvsSvChanged?.Invoke(idx, pre, val);
            }
        }
        public void SetCvwSv(int idx, decimal val)
        {
            if (idx < 2 && _cvwSv[idx] != val)
            {
                var pre = _cvwSv[idx];
                _cvwSv[idx] = val;

                CvwToleranceLcl[idx] = val - D159CvwTolerance;
                CvwToleranceUcl[idx] = val + D159CvwTolerance;

                CvwSvChanged?.Invoke(idx, pre, val);
            }
        }

        public void SetBmsName(int id, string value)
        {
            if (BmsNames[id] != value)
            {
                BmsNames[id] = value;
                BmsNamesChanged?.Invoke(id, value);
            }
        }
        public string GetBmsName(int id)
        {
            return BmsNames[id];
        }
        public void ClearName()
        {
            Array.Clear(BmsNames, 0, BmsNames.Length);
            Array.Clear(CvsNames, 0, CvsNames.Length);
            Array.Clear(CvwNames, 0, CvwNames.Length);
        }
        public void SetCvsName(int id, string value)
        {
            if (CvsNames[id] != value)
            {
                CvsNames[id] = value;
                CvsNamesChanged?.Invoke(id, value);
            }
        }
        public string GetCvsName(int id)
        {
            return CvsNames[id];
        }
        public void SetCvwName(int id, string value)
        {
            if (CvwNames[id] != value)
            {
                CvwNames[id] = value;
                CvwNamesChanged?.Invoke(id, value);
            }
        }
        public string GetCvwName(int id)
        {
            return CvwNames[id];
        }

        public string[] BmsNames { get; set; } = new string[5];
        public string[] CvsNames { get; set; } = new string[2];
        public string[] CvwNames { get; set; } = new string[2];

        public float[] TmpSv { get { return _tmpSv; } }

        public float[] BmsSv { get { return _bmsSv; } }
        public float[] SctSv { get; private set; } = new float[12];
        /// <summary>
        /// converted value;
        /// </summary>
        public float[] CvsSvConverted { get { return _cvsSv; } }

        public decimal[] CvwSvs { get { return _cvwSv; } }
        public float AirSv
        {
            get { return _airSv; }
            set
            {
                if (_airSv != value)
                {
                    var pre = _airSv;
                    _airSv = value;
                    AirSvChanged?.Invoke(pre, value);

                    IsAirError = _airSv <= _airPv;
                }
            }
        }

        public float ProductInputO2InterlockULValue
        {
            get { return _productInputO2InterlockULValue; }
            set
            {
                if (_productInputO2InterlockULValue != value)
                {
                    var pre = _productInputO2InterlockULValue;
                    _productInputO2InterlockULValue = value;
                }
            }
        }

        public float ProductInputO2InterlockLLValue
        {
            get { return _productInputO2InterlockLLValue; }
            set
            {
                if (_productInputO2InterlockLLValue != value)
                {
                    var pre = _productInputO2InterlockLLValue;
                    _productInputO2InterlockLLValue = value;
                }
            }
        }

        private bool _isAirError = false;
        public bool IsAirError
        {
            get => _isAirError;
            set
            {
                if (_isAirError != value)
                {
                    _isAirError = value;
                    OnIsAirErrorChanged();
                }
            }
        }
        public event TEvent IsAirErrorChanged;
        protected virtual void OnIsAirErrorChanged()
        {
            IsAirErrorChanged?.Invoke(this);
        }

        public decimal D260SmemaInterval
        {
            get
            {
                return smemaInterval;
            }

            set
            {
                if (smemaInterval != value)
                {
                    smemaInterval = value;
                    SmemaIntervalChanged?.Invoke(value);
                }
            }
        }
        public bool SubFanTurnOff
        {
            get
            {
                return subFanTurnOff;
            }

            set
            {
                if (subFanTurnOff != value)
                {
                    subFanTurnOff = value;
                    SubFanTurnOffChanged?.Invoke(value);
                }
            }
        }
        public int HeaterStopTimeWhenPcbDrop
        {
            get
            {
                return heaterStopTimeWhenPcbDrop;
            }

            set
            {
                if (heaterStopTimeWhenPcbDrop != value)
                {
                    heaterStopTimeWhenPcbDrop = value;
                }
            }
        }
        public int D261N2BlockingTime
        {
            get
            {
                return n2BlockingTime;
            }

            set
            {
                if (n2BlockingTime != value)
                {
                    n2BlockingTime = value;
                    N2BlockingTimeChanged?.Invoke(value);
                }
            }
        }
        public string AirUnit
        {
            get
            {
                return _airUnit;
            }

            set
            {
                if (_airUnit != value)
                {
                    _airUnit = value;
                    AirUnitChanged?.Invoke(value);
                }
            }
        }
        public string AirMode
        {
            get
            {
                return _airMode;
            }

            set
            {
                if (_airMode != value)
                {
                    AirModeChanged?.Invoke(value);
                }
                _airMode = value;
            }
        }
        public string BmsUnit
        {
            get
            {
                return _BmsUnit;
            }

            set
            {
                if (_BmsUnit != value)
                {
                    _BmsUnit = value;
                    BmsUnitChanged?.Invoke(value);
                }
            }
        }
        public string CvsUnit
        {
            get
            {
                return _CvsUnit;
            }

            set
            {
                if (_CvsUnit != value)
                {
                    _CvsUnit = value;
                    CvsUnitChanged?.Invoke(value);
                }
            }
        }
        public int HeatZoneCount
        {
            get
            {
                return _HeatZoneCount;
            }

            set
            {
                if (_HeatZoneCount != value)
                {
                    _HeatZoneCount = value;
                    HeatZoneCountChanged?.Invoke(value);
                }
            }
        }
        public int EntrZoneCount
        {
            get
            {
                return _EntrZoneCount;
            }

            set
            {
                if (_EntrZoneCount != value)
                {
                    _EntrZoneCount = value;
                    EntrZoneCountChanged?.Invoke(value);
                }
            }
        }
        public int CoolZoneCount
        {
            get
            {
                return _CoolZoneCount;
            }

            set
            {
                if (_CoolZoneCount != value)
                {
                    _CoolZoneCount = value;
                    CoolZoneCountChanged?.Invoke(value);
                }
            }
        }
        public int ExitZoneCount
        {
            get => _exitZoneCount;
            set
            {
                if (_exitZoneCount != value)
                {
                    _exitZoneCount = value;
                    ExitZoneCountChanged?.Invoke(value);
                }
            }
        }

        public bool UseHZTopOnly { get; set; }
        public bool UseEZ { get; set; }
        public bool UseCZ { get; set; }
        public int NumHZ => UseHZTopOnly ? HeatZoneCount : HeatZoneCount * 2;
        public int IdxEZ => NumHZ;
        public int NumEZ => UseEZ ? 1 : 0;
        public int IdxCZ => IdxEZ + NumEZ;
        public int NumCZ => UseCZ ? CoolZoneCount : 0;
        public int D286PcbStopErrorCheckTime
        {
            get
            {
                return pcbStopCheckTime;
            }

            set
            {
                if (pcbStopCheckTime != value)
                {
                    pcbStopCheckTime = value;
                    PcbStopCheckTimeChanged?.Invoke(value);
                }
            }
        }
        public decimal[] AcwSvs
        {
            get
            {
                return _acvw;
            }

            set
            {
                _acvw = value;
                for (var i = 0; i < _acvw?.Length && i < value?.Length; i++)
                {
                    if (AcwSvs[i] != value[i])
                    {
                        AcwSvs[i] = value[i];
                        AcwsChanged?.Invoke(i);
                    }
                }
            }
        }
        public decimal AcwOffset
        {
            get { return _acwOffset; }
            set { _acwOffset = value; }
        }
        public decimal AcwTolerance
        {
            get { return _acwTolerance; }
            set
            {
                _acwTolerance = value;
                for (int i = 0; i < AcwSvs?.Length; i++)
                {
                    AcwToleranceUcl[i] = AcwSvs[i] + value;
                    AcwToleranceLcl[i] = AcwSvs[i] - value;
                }
            }
        }

        public decimal D159CvwTolerance
        {
            get { return _cvwTolerance; }
            set
            {
                if (_cvwTolerance != value)
                {
                    _cvwTolerance = value;
                    CvwLowerLimitChanged?.Invoke((decimal)value);
                    CvwUpperLimitChanged?.Invoke((decimal)value);
                }
                for (int i = 0; i < CvwSvs?.Length; i++)
                {
                    CvwToleranceUcl[i] = CvwSvs[i] + value;
                    CvwToleranceLcl[i] = CvwSvs[i] - value;
                }
            }
        }

        public decimal CvwOffset
        {
            get => cvwOffset;
            set
            {
                if (cvwOffset != value)
                {
                    cvwOffset = value;

                    CvwOffsetChanged?.Invoke(cvwOffset);
                }
            }
        }
        public float AirUcl => AirSv + AirUpperLimit;
        public float AirLcl => AirSv - AirLowerLimit;
        public float AirUpperLimit
        {
            get => _airUpperLimit;
            set
            {
                if (_airUpperLimit != value)
                {
                    _airUpperLimit = value;
                    AirUpperLimitChanged?.Invoke((decimal)value);
                }
            }
        }
        public float AirLowerLimit
        {
            get => _airLowerLimit;
            set
            {
                if (_airLowerLimit != value)
                {
                    _airLowerLimit = value;
                    AirLowerLimitChanged?.Invoke((decimal)value);
                }
            }
        }
        public float[] BmsUcl { get; } = new float[5];
        public float[] BmsLcl { get; } = new float[5];
        public float BmsUpperLimit
        {
            get => _bmsUpperLimit;
            set
            {
                if (_bmsUpperLimit != value)
                {
                    _bmsUpperLimit = value;
                    BmsUpperLimitChanged?.Invoke((decimal)value);
                }
                for (int i = 0; i < BmsUcl?.Length; i++)
                {
                    BmsUcl[i] = BmsSv[i] + value;
                }
            }
        }
        public float BmsLowerLimit
        {
            get => _bmsLowerLimit;
            set
            {
                if (_bmsLowerLimit != value)
                {
                    _bmsLowerLimit = value;
                    BmsLowerLimitChanged?.Invoke((decimal)value);
                }
                for (int i = 0; i < BmsLcl?.Length; i++)
                {
                    BmsLcl[i] = BmsSv[i] - value;
                }
            }
        }
        public float[] CvsUcl { get; } = new float[2];
        public float[] CvsLcl { get; } = new float[2];
        public float CvsUpperLimit
        {
            get => _cvsUpperLimit;
            set
            {
                if (_cvsUpperLimit != value)
                {
                    _cvsUpperLimit = value;
                    CvsUpperLimitChanged?.Invoke((decimal)value);
                }
                for (int i = 0; i < CvsUcl?.Length; i++)
                {
                    CvsUcl[i] = CvsSvConverted[i] + value;
                }
            }
        }
        public float CvsLowerLimit
        {
            get => _cvsLowerLimit;
            set
            {
                if (_cvsLowerLimit != value)
                {
                    _cvsLowerLimit = value;
                    CvsLowerLimitChanged?.Invoke((decimal)value);
                }
                for (int i = 0; i < CvsLcl?.Length; i++)
                {
                    CvsLcl[i] = CvsSvConverted[i] - value;
                }
            }
        }
        public decimal[] CvwToleranceUcl { get; } = new decimal[2];
        public decimal[] CvwToleranceLcl { get; } = new decimal[2];
        public decimal[] AcwToleranceUcl { get; } = new decimal[2];
        public decimal[] AcwToleranceLcl { get; } = new decimal[2];

        public int PcbInputWaitTime_Sec { get; set; } = 60;

        public int[] AlarmLevels { get; set; } = new int[20];

        public BitArray D39Readonly { get; set; } = new BitArray(16);

        public bool[] D42Readonly { get; set; } = new bool[16];

        public bool N2Mode { get; set; }

        public int IndexAlarms3 => 34;
        
        public int IndexAlarms4 => 51;

        // 261107 jdh 알람5 추가
        public int IndexAlarms5 => 67;

        public int IndexAlarmLevels2 => 22;

        public int IndexLevelsOfAlarms3 => PREF2.Get.UseAlarmLevels2 ? 34 : 22;

        public int IndexLevelsOfAlarms4 => PREF2.Get.UseAlarmLevels2 ? 50 : 38;

        // 261107 jdh 알람5 추가
        public int IndexLevelsOfAlarms5 => PREF2.Get.UseAlarmLevels2 ? 67 : 54;

        public string JobFileName => PREF.Get().SetCurrentJobFileName;

        // 외부 프로젝트로 정보를 보내기 위해 사용한다. 예를 들면 FDC에서 사용한다.
        public float[] PresentSetting_PSA
        {
            get => _PsaFlowrate;
            set
            {
                if (_PsaFlowrate.SequenceEqual(value) == false)
                {
                    _PsaFlowrate = value;
                    PsaFlowrateChanged?.Invoke(_PsaFlowrate);
                }
            }
        }

        // 외부 프로젝트로 정보를 보내기 위해 사용한다. 예를 들면 FDC에서 사용한다.
        public void SetSetting_PSA()
        {
            try
            {
                var i = PREF.Get().PSASettingIndex;
                var settings = PREF.Get().PSASettings;

                if (0 < i && i <= settings.Length)
                {
                    PresentSetting_PSA = new float[5]
                    {
                        settings[i]?.Flow               ?? 0f,
                        settings[i]?.Flow * 0.06f       ?? 0f,
                        settings[i]?.Flow * 2.11888f    ?? 0f,
                        settings[i]?.O2Level          ?? 0f,
                        settings[i]?.SwingTimeD234          ?? 0f,
                    };
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMIException.Error(ex);
            }
        }



        public float[] TempErrorUppers
        {
            get => _TempErrorUppers;
            set
            {
                if (value == null)
                    return;

                if (_TempErrorUppers?.SequenceEqual(value) == false)
                {
                    _TempErrorUppers = value;
                    TempErrorUppersChanged?.Invoke(_TempErrorUppers);
                }
            }
        }
        public float[] TempErrorLowers
        {
            get => _TempErrorLowers;
            set
            {
                if (value == null)
                    return;

                if (_TempErrorLowers?.SequenceEqual(value) == false)
                {
                    _TempErrorLowers = value;
                    TempErrorLowersChanged?.Invoke(_TempErrorLowers);
                }
            }
        }
        public float[] TempWarningUppers
        {
            get => _TempWarningUppers;
            set
            {
                if (value == null)
                    return;

                if (_TempWarningUppers?.SequenceEqual(value) == false)
                {
                    _TempWarningUppers = value;
                    TempWarningUppersChanged?.Invoke(_TempWarningUppers);
                }
            }
        }

        public float[] TempWarningLowers
        {
            get => _TempWarningLowers;
            set
            {
                if (value == null)
                    return;

                if (_TempWarningLowers?.SequenceEqual(value) == false)
                {
                    _TempWarningLowers = value;
                    TempWarningLowersChanged?.Invoke(_TempWarningLowers);
                }
            }
        }

        public int D5001ConveyorSpeedPulse { get; set; }

        #region PCB

        public int PCbInCount { get; set; }
        public int PcbOutCount { get; set; }

        public int[] InCountOfLanes => _icnt;
        public int[] OutCountOfLanes => _ocnt;

        #endregion

        /// <summary>
        /// 읽은 데이터가 변경됐는지 확인용이다.
        /// </summary>
        public int[] DMemory { get; set; } = new int[10000];

        /// <summary>
        /// 데이터를 쓸 때 사용하는 변수다.
        /// </summary>
        public int[] WriteDM { get; set; } = new int[10000];

        public Dictionary<EAlarmID, string> AlarmMessages { get; set; } = new Dictionary<EAlarmID, string>();

        public CVS_UNIT CvsUnit1
        {
            get
            {
                var unit = CVS_UNIT.MM;
                switch (CvsUnit.ToLower())
                {
                    case "mm/min": unit = CVS_UNIT.MM; break;
                    case "cm/min": unit = CVS_UNIT.CM; break;
                    case "m/min": unit = CVS_UNIT.M; break;
                    case "inch/min": unit = CVS_UNIT.INCH; break;
                }
                return unit;
            }
        }

        /// <summary>
        /// Hz의 경우 25 Hz = 2500으로 반환한다.
        /// </summary>
        public decimal ConvertBmsUnitToHZ(decimal dispVal)
        {
            if (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM)
            {
                var rpm = dispVal;
                return rpm / 60 * 100;
            }
            else
            {
                var hz = dispVal;
                return hz * 100;
            }
        }

        /// <summary>
        /// 25Hz = 2500으로 반환한다.
        /// </summary>
        public decimal ConvertBmsFromHZ(decimal hz)
        {
            decimal ret = hz;

            if (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM)
            {
                ret = (hz * 60) / 100;
            }
            else if (PREF.Get().SetBlowerUnit == PREF.BLOWER_HZ)
            {
                ret = hz / 100;
            }

            return ret;
        }

        public decimal ConvertCvsFromMM(decimal mmPerMin)
        {
            decimal convCvs = 0;
            switch (PREF.Get().SetCvsUnit)
            {
                case (int)PREF.CVS_M: // mm/min -> m/min
                    convCvs = Math.Round(mmPerMin * 0.001m, 3);
                    break;

                case (int)PREF.CVS_INCH: // mm/min -> inch/min
                    convCvs = Math.Round(mmPerMin * 0.0393701m, 1);
                    break;

                case (int)PREF.CVS_CM: // mm/min -> cm/min
                    convCvs = Math.Round(mmPerMin * 0.1m, 1);
                    break;

                case (int)PREF.CVS_mm:
                    convCvs = mmPerMin;
                    break;
            }
            return convCvs;
        }

        public decimal ConvertCvsUnitToMM(decimal dispVal)
        {
            decimal mmPerMin = 0;
            switch (PREF.Get().SetCvsUnit)
            {
                case (int)PREF.CVS_M:
                    mmPerMin = Math.Round(dispVal * 1000m, 2);
                    break;

                case (int)PREF.CVS_INCH:
                    mmPerMin = Math.Round(dispVal * 25.4m, 1);
                    break;

                case (int)PREF.CVS_CM:
                    mmPerMin = Math.Round(dispVal * 10m, 1);
                    break;

                case (int)PREF.CVS_mm:
                    mmPerMin = dispVal;
                    break;
            }
            return mmPerMin;
        }

        public TArray<decimal> CvsSvMmPerMin { get; set; } = new TArray<decimal>(2);


    }


    // 변경 알림 이벤트 허브
    public partial class PV 
    {
        public event Action<int> Acw_ValueChanged;
        public event Action<int, float, float> Tmp_ValueChanged;
        public event Action<int, float, float> Bms_ValueChanged;
        public event Action<int, float, float> Cvs_ValueChanged;
        // 260307 jdh 전시회
        public event Action<int> N2PressureChanged;
        public event Action<bool, int> FlowRatePvChanged;
        public event Action<int> O2AnalyzerSolValveStateChanged;

        public event Action<int, decimal, decimal> Cvw_ValueChanged;
        public event Action<float, float> Air_ValueChanged;
        public event Action<TOWER_LAMP> Lamp_StateChanged;
        public event Action<int> PcbIcntChanged;
        public event Action<int> PcbOcntChanged;
        public event Action<float, float> AccPowerChanged;
        public event Action<float, float> CurPowerChanged;
        public event Action<float, float> AccFlowChanged;
        public event Action<float, float> CurFlowChanged;
        public event Action<int, bool> SmemaBlockChanged;
        public event Action<bool> HighTempAlarmChanged;
        public event Action<int, float> EfficiencyOfHeatersChanged;
        public event Action<REFLOW_MODE> ModeChanged;
        public event Action<string> JobSelected;
        public event Action<bool> StandbyChanged;
        public event Action<bool> AlarmedChanged;
        public event Action<int> AcwsChanged;
        public event Action<string> BmsUnitChanged;
        public event Action<string> CvsUnitChanged;
        public event Action<string> AirUnitChanged;
        public event Action<int, string> BmsNamesChanged;
        public event Action<int, string> CvsNamesChanged;
        public event Action<int, string> CvwNamesChanged;
        public event Action<int> HeatZoneCountChanged;
        public event Action<int> EntrZoneCountChanged;
        public event Action<int> CoolZoneCountChanged;
        public event Action<int> ExitZoneCountChanged;
        public event Action<int, float, float> TmpSvChanged;
        public event Action<int, float, float> BmsSvChanged;
        public event Action<int, float, float> CvsSvChanged;
        public event Action<int, decimal, decimal> CvwSvChanged;
        public event Action<float, float> AirSvChanged;
        public event Action<string> AirModeChanged;
        public event Action<int> N2BlockingTimeChanged;
        public event Action<int> PcbStopCheckTimeChanged;
        public event Action<bool> SubFanTurnOffChanged;
        public event Action<decimal> SmemaIntervalChanged;
        public event Action<decimal> AirLowerLimitChanged;
        public event Action<decimal> AirUpperLimitChanged;
        public event Action<decimal> CvsLowerLimitChanged;
        public event Action<decimal> CvsUpperLimitChanged;
        public event Action<decimal> CvwLowerLimitChanged;
        public event Action<decimal> CvwUpperLimitChanged;
        public event Action<decimal> BmsLowerLimitChanged;
        public event Action<decimal> BmsUpperLimitChanged;
        public event Action<decimal> CvwOffsetChanged;
        public event Action<float[]> PsaFlowrateChanged;
        public event Action<float[]> TempErrorUppersChanged;
        public event Action<float[]> TempErrorLowersChanged;
        public event Action<float[]> TempWarningUppersChanged;
        public event Action<float[]> TempWarningLowersChanged;
    }



    //멀티스레드 환경에서도 인스턴스가 중복 생성되지 않도록 보호
    public partial class PV 
    {
        private static PV _rsv;
        private static object _Lock = new object(); 
        public static PV Get
        {
            get
            {
                if (_rsv == null)
                {
                    lock (_Lock) // lock 으로 잠금 획득, 다른 클래스에서 접근하려고 하면  false 로 접근이 안되고 기존 클래스 종료 될때 까지 PV() 객체 생성 불가함
                    {
                        _rsv = new PV();
                    }
                }

                return _rsv;
            }
        }
    }

    public enum EQSTATUS
    {
        NONE = 0,
        READY,
        IDLE,
        RUN,
        STOP
    }
}
