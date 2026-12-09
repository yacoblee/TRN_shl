using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow
{
    public partial class PREF
    {
        private static PREF _Preference;
        private static object _getLocker = new object();
        private static object _setLocker = new object();
        private static string _filepath = "Settings\\Reflow.dat";

        public static PREF Get()
        {
            if (_Preference == null)
            {
                lock (_getLocker)
                {
                    JSON.FrJsonFile(out _Preference, _filepath);
                    if (_Preference == null)
                    {
                        _Preference = new PREF();
                        //Set();
                    }
                    bool normalizedSecsGemType = _Preference.SecsGemType == LegacyDktSecsGemType;
                    if (normalizedSecsGemType)
                    {
                        if (_Preference.IsUseSECS_GEM)
                            _Preference.CompanyIndex = (int)COMPANY.DKT;
                        _Preference.IsUseSECS_GEM = false;
                        _Preference.SecsGemType = 0;
                    }
                    else if (_Preference.SecsGemType < 0 || _Preference.SecsGemType > TsmStandardSecsGemType)
                    {
                        _Preference.SecsGemType = 0;
                        normalizedSecsGemType = true;
                    }
                    _Preference.InitializeLanguage();
                    if (normalizedSecsGemType)
                        Set();
                }
            }
            return _Preference;
        }

        public static void Set()
        {
            if (_Preference != null)
            {
                lock (_setLocker)
                {
                    JSON.ToJsonFile(_Preference, _filepath);
                }
            }
        }
    }

    //[Serializable]
    public partial class PREF : ICloneable
    {
        #region Serialized
        private string Sequencer = "COM1";
        private string UPSSequencer = "COM1";
        private string Company = "TSM Co.,Ltd.";
        private string Type = "TRN I-E93M";
        private bool DirectionLeftToRight = true; //진행 방향 true : >>>, false <<<
        private int ZoneNo = 9;
        private int CoolNo = 3;
        private string BlowerName = "Heat Top, Heat Bot, Cool";
        private string CvsName = "C/V Speed";
        private string CvwName = "C/V WIDTH";
        private bool N2ModeOnly;
        private bool AirMode = false; // N2 = false, O2 = true.
        private bool _usePSA;
        private bool PSAModeChange = true;
        private bool _usePSATuning;
        private bool N2QuickCharge;
        private int[][][] HeaterSteps = new int[2][][];
        private int currentHeaterStep;
        private int CvwOrg = 415;
        private int TempMax = 400;
        private int PWBMonitor = 1;
        private int ASTime = 20;
        private bool Lubication = true; //오일주급사용여부
        private bool nowLubication = true;
        private int CvsUnit = 0; //0->Cm, 1->M, 2->Inch
        private int BlowerUnit = 0; //0->Hz, 1->RPM
        private bool TempOffsetSW;
        private int[] _tempOffsetTop = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private int[] _tempOffsetBot = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private string[] InputNames1 = {"", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", ""};

        private string[] OutputNames1 = {"", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", ""};

        private string[] InputNames2 = {"", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", ""};

        private string[] OutputNames2 = {"", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", "",
                                     "", "", "", "", "", "", "", ""};
        private bool[] messageChange = new bool[50];
        private int[] TempLowerTopLimit = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private int[] TempLowerBottomLimit = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private int[] TempUpperTopLimit = { 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350 };
        private int[] TempUpperBottomLimit = { 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350, 350 };
        private int[] FanLowerLimit = { 15, 15, 15, 15, 15 };
        private int[] FanUpperLimit = { 45, 45, 45, 45, 45 };
        private float[] CvsLowerLimit = { 30.0f, 30.0f };
        private float[] CvsUpperLimit = { 160.0f, 160.0f };
        private float[] CvwLowerLimit = { 50.0f, 50.0f };
        private float[] CvwUpperLimit = { 410.0f, 410.0f };
        private int PcbStopLowerLimit = 0;
        private int PcbStopUpperLimit = 99;
        private int PpmLowerLimit = 0;
        private int PpmUpperLimit = 5000;
        private int PpmPercentLowerLimit = 0;
        private int PpmPercentUpperLimit = 6;
        private string adminID = "tsm";
        private string adminPW = "0000";
        private int language = 1;
        private string languageName = "Korean";
        private Dictionary<string, Dictionary<string, string>> users;
        private string currentJobFileName;
        private int LoginAfterAction;
        private bool LoginAfterAutoRunMode;
        private bool AutoStopAfterPcOff = true;
        private bool PcOFFByAutoStop;
        private string UserID;
        private string UserPassword;
        private int UserType;
        private bool _UsePSASettings;
        private int _PresentNo_ValveControlSetting_BuiltInPSA;
        private FluxOptionProperties[] _ValveControlSettings_BuiltInPSA;

        private int PVLogSaveTime = 1;
        private bool PVLogUse = true;
        private string PVSubLogDirectory;
        private bool PVSubLogUse;

        private string FDCLogDirectory;
        private bool FDCLogUse;

        private string StatusLogDirectory = "C:\\TSM_Status";
        private bool StatusLogUse;
        private int LineNumber;
        private string MachineLaneType = "Single";

        private bool FrontZoneUse = true;
        private bool CoolZoneUse = true;

        private bool TopTempControlModel;

        private int ImageType = 3;

        private bool CleanMode = false;
        private int CleanTime = 30;// min
        private int CleanFrontTemp = 100;
        private int[] CleanCoolTemp = { 100, 100, 100, 100, 100 };
        private int CleanBlowerHz = 1500; // 10Hz  2000 -> 20Hz
        private int CleanAfterAction = 0;

        private bool CoolMotorOnOff;
        private bool SmemaOnOff = true;

        private int BoardXSize = 10;

        private int PSASwingTimeMin = 5;
        private int PSASwingTimeMax = 110;

        private string PSASwingTimeCommand;
        private string PSASwingTimeCommand1;

        private int N2SupplyType;

        private bool UseElectricEnergy;
        private bool UseFlowMeter;
        private int FlowMeterUnit = 0;

        private bool UseMotorSensor;
        private int TopMotorSensors = 0x03ff;
        private int BottomMotorSensors = 0x03ff;
        private int CoolMotorSensors = 0x0003;

        private int[] LubricationTimes = { 72, 240, 120 };//min, max, default;

        private int AutoLogoutTime;

        private bool IsNavigatorMode;

        private ArrayList hardwareChannelAssigns;
        private ArrayList SVTempNotChannelAssigns;

        private bool IsUseSECS_GEM;
        private int SecsGemType; //0 -> N70-i72S, 1->N70-i124SH, 2->12Zone4Cool/Lamp added Samsung

        private Color HeatingGraphColor = Color.Blue;
        private Color FrontGraphColor = Color.Blue;
        private Color CoolGraphColor = Color.Blue;

        private Size ErrorDialogSize = new Size(593, 226);
        private Point ErrorDialogLoction = new Point(100, 100);
        private int ErrorDialogFontSize = 15;

        private Size SECSGEMMessageDialogSize = new Size(593, 226);
        private Point SECSGEMMessageDialogLoction = new Point(100, 100);
        private int SECSGEMMessageDialogFontSize = 15;

        private string zoneTopName = "ZT";
        private string zoneBotName = "ZB";

        private string zoneFrontName = "Front Zone";
        private string zoneCoolName = "Cool";

        private bool IsShowQuickCharge;
        private bool IsShowInnerPurity;
        private bool IsShowN2O2UpLow;
        private bool IsShowIOMonitor;
        private bool IsUseUPS;

        private bool IsInnerPurity;

        private string IOMonitorFileName;
        private bool ShowLegend;



        private bool IsUseSSMC;
        private int SSMCPort = 7682;

        private bool _usePSALog;

        private bool IsUseScanner = false;
        private bool IsUseYuraNetwork = false;
        private bool IsUseCheckPLC = false;
        private string _mYURAMakerNumber = "GW16";

        private string _mYURAServerIP = "172.23.12.122";
        private int _mYURAServerPort = 39822;

        private int _mYURASelectCrtd = 99996;
        private int _mYURAInserCrtd = 99998;

        private int _mYURAArrayCount = 1;

        //2015.02.05 Pop Error
        private bool[] _mPopAlarmErrors;

        //2015.01.14 SEVT Modify
        private bool _mNotRepaintMainDiaplay;

        private bool _productCountLogUse;
        private string _productCountLogDirectory;
        #endregion

        //[NonSerialized]
        private void InitializeLanguage()
        {
            var culture = GetCulture(Language);
            Langs.Culture = culture;
            //System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            //System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
        }

        //public const int N2_SUPPLY_NORMAL = 0;
        //public const int N2_SUPPLY_FLUX = 1;

        public const int CLEAN_AFTER_AUTO_STOP_MODE = 0;
        public const int CLEAN_AFTER_AUTO_MODE = 1;
        public const int CLEAN_AFTER_MANUL_MODE = 2;

        public const int BLOWER_HZ = 0;
        public const int BLOWER_RPM = 1;

        public const int CVS_CM = 0;
        public const int CVS_M = 1;
        public const int CVS_INCH = 2;
        public const int CVS_mm = 3;

        public const int LOGIN_NA = 0;
        public const int LOGIN_OPEN = 1;
        public const int LOGIN_VIEW_LIST = 2;

        public string SetSequencer
        {
            get
            {
                return Sequencer;
            }
            set
            {
                Sequencer = value;
            }
        }

        public string SetUPSSequencer
        {
            get
            {
                return UPSSequencer;
            }
            set
            {
                UPSSequencer = value;
            }
        }

        public string SetCompany
        {
            get
            {
                return Company;
            }
            set
            {
                Company = value;
            }
        }

        public string SetType
        {
            get
            {
                return Type;
            }
            set
            {
                Type = value;
            }
        }

        public bool SetDirectionLeftToRight
        {
            get
            {
                return DirectionLeftToRight;
            }
            set
            {
                DirectionLeftToRight = value;
            }
        }

        /// <summary>
        /// 존(히터) 넘버
        /// </summary>
        public int SetZoneNo
        {
            get
            {
                return ZoneNo;
            }
            set
            {
                ZoneNo = value;
            }
        }

        /// <summary>
        /// 존(쿨링) 넘버
        /// </summary>
        public int SetCoolNo
        {
            get
            {
                return CoolNo;
            }
            set
            {
                CoolNo = value;
            }
        }

        public string SetBlowerName
        {
            get
            {
                return BlowerName;
            }
            set
            {
                BlowerName = value;
            }
        }

        public string SetCvsName
        {
            get
            {
                return CvsName;
            }
            set
            {
                CvsName = value;
            }
        }

        public string SetCvwName
        {
            get
            {
                return CvwName;
            }
            set
            {
                CvwName = value;
            }
        }

        public bool SetAirMode
        {
            get { return AirMode; }
            set { AirMode = value; }
        }

        public bool SetN2ModeOnly
        {
            get
            {
                return N2ModeOnly;
            }
            set
            {
                N2ModeOnly = value;
            }
        }

        public bool UsePSA { get => _usePSA; set => _usePSA = value; }
        //public bool UsePSATuning { get => _usePSATuning; set => _usePSATuning = value; }
        //public bool UsePSALog { get => _usePSALog; set => _usePSALog = value; }
        public bool UsePSASettings { get => _UsePSASettings; set => _UsePSASettings = value; }


        public bool SetN2QuickCharge
        {
            get
            {
                return N2QuickCharge;
            }
            set
            {
                N2QuickCharge = value;
            }
        }

        /// <summary>
        /// 안정화 시간 사용 여부 플래그
        /// </summary>
        public bool UseStabilizationTime { get; set; } = false;

        /// <summary>
        /// 온도 안정화 시간
        /// </summary>
        public int StabilizationTime { get; set; } = 1;

        public bool SetPSAModeChange
        {
            get
            {
                return PSAModeChange;
            }
            set
            {
                PSAModeChange = value;
            }
        }

        public int SetCvwOrg
        {
            get
            {
                return CvwOrg;
            }
            set
            {
                CvwOrg = value;
            }
        }

        public int SetTempMax
        {
            get
            {
                return TempMax;
            }
            set
            {
                TempMax = value;
            }
        }

        public int SetPWBMonitor
        {
            get
            {
                return PWBMonitor;
            }
            set
            {
                PWBMonitor = value;
            }
        }

        public int SetASTime
        {
            get
            {
                return ASTime;
            }
            set
            {
                ASTime = value;
            }
        }

        public bool SetLubication
        {
            get
            {
                return Lubication;
            }
            set
            {
                Lubication = value;
            }
        }

        public bool SetNowLubication
        {
            get
            {
                return nowLubication;
            }
            set
            {
                nowLubication = value;
            }
        }

        public int SetCvsUnit
        {
            get
            {
                return CvsUnit;
            }
            set
            {
                CvsUnit = value;
            }
        }

        public int SetBlowerUnit
        {
            get
            {
                return BlowerUnit;
            }
            set
            {
                BlowerUnit = value;
            }
        }

        public bool SetShowQuickCharge
        {
            get
            {
                return IsShowQuickCharge;
            }
            set
            {
                IsShowQuickCharge = value;
            }
        }

        public bool SetTempOffsetSW
        {
            get
            {
                return TempOffsetSW;
            }
            set
            {
                TempOffsetSW = value;
            }
        }
        public int[] SetTempOffsetTop
        {
            get
            {
                return _tempOffsetTop;
            }
            set
            {
                _tempOffsetTop = value;
            }
        }

        public int[] SetTempOffsetBot
        {
            get
            {
                return _tempOffsetBot;
            }
            set
            {
                _tempOffsetBot = value;
            }
        }

        //public string[] SetMainTenanceMessage
        //{
        //    get { return MaintenanceMessage; }
        //    set { MaintenanceMessage = value; }
        //}

        //public string[] EnglishErrorMessages
        //{
        //    get
        //    {
        //        if (AlarmEnglishErrorMessages == null)
        //        {
        //            AlarmEnglishErrorMessages = new string[] {
        //                "Emergency Stop",
        //                "Conveyor speed error",
        //                "Conveyor1 width error",
        //                "Conveyor2 width error",
        //                "Thermal Inverter error",
        //                "PCB drop error",
        //                "PCB stop error",
        //                "Temperature upper limit error",
        //                "Temperature lower limit error",
        //                "CA sensor error",
        //                "Hightemp error",
        //                "blowerfan Overheat",
        //                "Cover open error",
        //                "PCB drop Time over",
        //                "Temperature upper limit time over",
        //                "conveyor width compare error",
        //                "N2 PRESURE ERROR",
        //                "AIR PURESURE ERROR",
        //                "%, PPM ERROR",
        //                "OXYGEN ERROR",
        //                "EXHAUST ERROR",
        //                "RPPM SPEC OUT ERROR",
        //                "CV WIDTH COMPARE ERROR",
        //                "RS 485 COMUNICATION ERROR",
        //                "INVERTER ERROR",
        //                "RTPM SPEC OUT ERROR",
        //                "44.10",
        //                "Temperature upper warning",
        //                "Temperature lower warning",
        //                "CHILLER ERROR",
        //                "44.14",
        //                "44.15",
        //                "Motor Stop Error",
        //                "Scanner Error",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //            };
        //        }
        //        return AlarmEnglishErrorMessages;
        //    }
        //    set
        //    {
        //        AlarmEnglishErrorMessages = value;
        //    }
        //}

        //public string[] SetOtherMaintenanceMessages
        //{
        //    get {
        //        if( OtherMaintenanceMessages == null ) {
        //            OtherMaintenanceMessages = new string[] {
        //                "T1 Message",
        //                "T2 Message",
        //                "T3 Message",
        //                "T4 Message",
        //                "T5 Message",
        //                "T6 Message",
        //                "T7 Message",
        //                "T8 Message",
        //                "T9 Message",
        //                "T10 Message"
        //              };
        //        }
        //        return OtherMaintenanceMessages;
        //    }
        //    set {
        //        OtherMaintenanceMessages = value;
        //    }
        //}

        //public string[] OtherErrorMessages
        //{
        //    get {
        //        if( AlarmOtherErrorMessages == null ) {
        //            AlarmOtherErrorMessages = new string[]
        //            {
        //                "Emergency Stop",
        //                "Conveyor speed error",
        //                "Conveyor1 width error",
        //                "Conveyor2 width error",
        //                "Thermal Inverter error",
        //                "PCB drop error",
        //                "PCB stop error",
        //                "Temperature upper limit error",
        //                "Temperature lower limit error",
        //                "CA sensor error",
        //                "Hightemp error",
        //                "blowerfan Overheat",
        //                "Cover open error",
        //                "PCB drop Time over",
        //                "Temperature upper limit time over",
        //                "conveyor width compare error",
        //                "N2 PRESURE ERROR",
        //                "AIR PURESURE ERROR",
        //                "%, PPM ERROR",
        //                "OXYGEN ERROR",
        //                "EXHAUST ERROR",
        //                "RPPM SPEC OUT ERROR",
        //                "CV WIDTH COMPARE ERROR",
        //                "RS 485 COMUNICATION ERROR",
        //                "INVERTER ERROR",
        //                "RTPM SPEC OUT ERROR",
        //                "44.10",
        //                "Temperature upper warning",
        //                "Temperature lower warning",
        //                "CHILLER ERROR",
        //                "44.14",
        //                "44.15",
        //                "Motor Stop Error",
        //                "Scanner Error",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //                "Not use",
        //            };
        //        }
        //        return AlarmOtherErrorMessages;
        //    }
        //    set {
        //        AlarmOtherErrorMessages = value;
        //    }
        //}

        public int[] SetTempLowerTopLimit
        {
            get
            {
                return TempLowerTopLimit;
            }
            set
            {
                TempLowerTopLimit = value;
            }
        }

        public int[] SetTempLowerBottomLimit
        {
            get
            {
                return TempLowerBottomLimit;
            }
            set
            {
                TempLowerBottomLimit = value;
            }
        }

        public int[] SetTempUpperTopLimit
        {
            get
            {
                return TempUpperTopLimit;
            }
            set
            {
                TempUpperTopLimit = value;
            }
        }

        public int[] SetTempUpperBottomLimit
        {
            get
            {
                return TempUpperBottomLimit;
            }
            set
            {
                TempUpperBottomLimit = value;
            }
        }

        public int[] SetFanLowerLimit
        {
            get
            {
                return FanLowerLimit;
            }
            set
            {
                FanLowerLimit = value;
            }
        }
        public int[] SetFanUpperLimit
        {
            get
            {
                return FanUpperLimit;
            }
            set
            {
                FanUpperLimit = value;
            }
        }

        public float[] SetCvsLowerLimit
        {
            get
            {
                return CvsLowerLimit;
            }
            set
            {
                CvsLowerLimit = value;
            }
        }
        public float[] SetCvsUpperLimit
        {
            get
            {
                return CvsUpperLimit;
            }
            set
            {
                CvsUpperLimit = value;
            }
        }

        public float[] SetCvwLowerLimit
        {
            get
            {
                return CvwLowerLimit;
            }
            set
            {
                CvwLowerLimit = value;
            }
        }
        public float[] SetCvwUpperLimit
        {
            get
            {
                return CvwUpperLimit;
            }
            set
            {
                CvwUpperLimit = value;
            }
        }

        public int SetPcbStopLowerLimit
        {
            get
            {
                return PcbStopLowerLimit;
            }
            set
            {
                PcbStopLowerLimit = value;
            }
        }
        public int SetPcbStopUpperLimit
        {
            get
            {
                return PcbStopUpperLimit;
            }
            set
            {
                PcbStopUpperLimit = value;
            }
        }

        public int SetPpmLowerLimit
        {
            get
            {
                return PpmLowerLimit;
            }
            set
            {
                PpmLowerLimit = value;
            }
        }
        public int SetPpmUpperLimit
        {
            get
            {
                return PpmUpperLimit;
            }
            set
            {
                PpmUpperLimit = value;
            }
        }

        public int SetPpmPercentLowerLimit
        {
            get
            {
                return PpmPercentLowerLimit;
            }
            set
            {
                PpmPercentLowerLimit = value;
            }
        }
        public int SetPpmPercentUpperLimit
        {
            get
            {
                return PpmPercentUpperLimit;
            }
            set
            {
                PpmPercentUpperLimit = value;
            }
        }

        public bool SetCleanMode
        {
            get
            {
                return CleanMode;
            }
            set
            {
                CleanMode = value;
            }
        }
        public int SetCleanTime
        {
            get
            {
                return CleanTime;
            }
            set
            {
                CleanTime = value;
            }
        }
        public int SetCleanFrontTemp
        {
            get
            {
                return CleanFrontTemp;
            }
            set
            {
                CleanFrontTemp = value;
            }
        }

        public int[] SetCleanCoolTemp
        {
            get
            {
                return CleanCoolTemp;
            }
            set
            {
                CleanCoolTemp = value;
            }
        }

        public int SetCleanBlowerHz
        {
            get
            {
                return CleanBlowerHz;
            }
            set
            {
                CleanBlowerHz = value;
            }
        }

        public int SetCleanAfterAction
        {
            get
            {
                return CleanAfterAction;
            }
            set
            {
                CleanAfterAction = value;
            }
        }

        /// <summary>
        /// Level, ID, PW.
        /// </summary>
        public Dictionary<string, Dictionary<string, string>> Users
        {
            get
            {
                return users;
            }
            set
            {
                users = value;
            }
        }

        public string AdminID
        {
            get
            {
                return adminID;
            }
            set
            {
                adminID = value;
            }
        }

        public string AdminPW
        {
            get
            {
                return adminPW;
            }
            set
            {
                adminPW = value;
            }
        }

        public int Language
        {
            get { return language; }
            set
            {
                language = value;
                Langs.Culture = GetCulture(value);
            }
        }

        public string LanguageName
        {
            get { return languageName; }
            set { languageName = value; }
        }

        public int[][][] SetHeaterSteps
        { // 9존 입구존, 3cooling
            get
            {
                if (HeaterSteps[0] == null || HeaterSteps[0].Length == 0)
                {
                    for (int i = 0; i < HeaterSteps.Length; i++)
                    {
                        HeaterSteps[i] = new int[3][];
                    }
                    HeaterSteps[0][0] = new int[13];
                    for (int i = 0; i < 9; i++)
                    {
                        HeaterSteps[0][0][i] = i * 2 + 1;
                    }
                    HeaterSteps[0][0][9] = 18;
                    HeaterSteps[0][0][10] = 19;
                    HeaterSteps[0][0][11] = 20;
                    HeaterSteps[0][0][12] = 21;

                    HeaterSteps[0][1] = new int[9];
                    for (int i = 0; i < HeaterSteps[0][1].Length; i++)
                    {
                        HeaterSteps[0][1][i] = i * 2;
                    }
                    HeaterSteps[0][2] = new int[0];

                    HeaterSteps[1][0] = new int[13];
                    for (int i = 0; i < 9; i++)
                    {
                        HeaterSteps[1][0][i] = i * 2 + 1;
                    }
                    HeaterSteps[1][0][9] = 18;
                    HeaterSteps[1][0][10] = 19;
                    HeaterSteps[1][0][11] = 20;
                    HeaterSteps[1][0][12] = 21;

                    HeaterSteps[1][1] = new int[5];
                    HeaterSteps[1][1][0] = 0;
                    HeaterSteps[1][1][1] = 2;
                    HeaterSteps[1][1][2] = 4;
                    HeaterSteps[1][1][3] = 6;
                    HeaterSteps[1][1][4] = 8;

                    HeaterSteps[1][2] = new int[4];
                    HeaterSteps[1][2][0] = 10;
                    HeaterSteps[1][2][1] = 12;
                    HeaterSteps[1][2][2] = 14;
                    HeaterSteps[1][2][3] = 16;
                }

                return HeaterSteps;
            }
            set
            {
                HeaterSteps = value;
            }
        }

        public int SetCurrentHeaterStep
        {
            get
            {
                if (currentHeaterStep == -1)
                {
                    currentHeaterStep = 0;
                }
                return currentHeaterStep;
            }
            set
            {
                currentHeaterStep = value;
            }
        }

        public string GetCvsUnitString()
        {
            if (CvsUnit == CVS_CM)
                return "Cm";
            if (CvsUnit == CVS_M)
                return "M";
            if (CvsUnit == CVS_INCH)
                return "Inch";
            if (CvsUnit == CVS_mm)
                return "mm";
            return "NA";
        }

        public string GetBlowerUnitString()
        {
            if (BlowerUnit == BLOWER_RPM)
                return "RPM";
            if (BlowerUnit == BLOWER_HZ)
                return "HZ";
            return "NA";
        }

        /// <summary>
        /// Job File Path(dir path + file name + ext, 확장자 포함 전체 경로)
        /// </summary>
        public string SetCurrentJobFileName
        {
            get
            {
                return currentJobFileName;
            }
            set
            {
                currentJobFileName = value;
                PV.Get.JobFilePath = value;

            }
        }

        public int SetLoginAfterAction
        {
            get
            {
                return LoginAfterAction;
            }
            set
            {
                LoginAfterAction = value;
            }
        }

        public bool SetLoginAfterAutoRunMode
        {
            get
            {
                return LoginAfterAutoRunMode;
            }
            set
            {
                LoginAfterAutoRunMode = value;
            }
        }

        public bool SetAutoStopAfterPcOff
        {
            get
            {
                return AutoStopAfterPcOff;
            }
            set
            {
                AutoStopAfterPcOff = value;
            }
        }

        public bool SetPcOFFByAutoStop
        {
            get
            {
                return PcOFFByAutoStop;
            }
            set
            {
                PcOFFByAutoStop = value;
            }
        }

        public string SetUserID
        {
            get
            {
                return UserID;
            }
            set
            {
                UserID = value;
            }
        }

        public string SetUserPassword
        {
            get
            {
                return UserPassword;
            }
            set
            {
                UserPassword = value;
            }
        }

        public int SetUserType
        {
            get
            {
                return UserType;
            }
            set
            {
                UserType = value;
            }
        }

        // present index of settings for built in PSA.
        public int PSASettingIndex
        {
            get
            {
                return _PresentNo_ValveControlSetting_BuiltInPSA;
            }
            set
            {
                _PresentNo_ValveControlSetting_BuiltInPSA = value;
            }
        }

        public FluxOptionProperties[] PSASettings
        {
            get
            {
                if (_ValveControlSettings_BuiltInPSA == null)
                {
                    _ValveControlSettings_BuiltInPSA = new FluxOptionProperties[10];
                    for (int i = 0; i < _ValveControlSettings_BuiltInPSA.Length; i++)
                    {
                        _ValveControlSettings_BuiltInPSA[i] = new FluxOptionProperties(65, 0, 0, 1, false);
                    }
                }
                return _ValveControlSettings_BuiltInPSA;
            }
            set
            {
                _ValveControlSettings_BuiltInPSA = value;
            }
        }

        public int SetPVLogSaveTime
        {
            get
            {
                return PVLogSaveTime;
            }
            set
            {
                PVLogSaveTime = value;
            }
        }

        public bool SetPVLogUse
        {
            get
            {
                return PVLogUse;
            }
            set
            {
                PVLogUse = value;
            }
        }

        public string SetPVSubLogDirectory
        {
            get
            {
                return PVSubLogDirectory;
            }
            set
            {
                PVSubLogDirectory = value;
            }
        }

        public bool SetPVSubLogUse
        {
            get
            {
                return PVSubLogUse;
            }
            set
            {
                PVSubLogUse = value;
            }
        }

        public string SetFDCLogDirectory
        {
            get
            {
                return FDCLogDirectory;
            }
            set
            {
                FDCLogDirectory = value;
            }
        }

        public bool SetFDCLogUse
        {
            get
            {
                return FDCLogUse;
            }
            set
            {
                FDCLogUse = value;
            }
        }

        public bool SetFrontZoneUse
        {
            get
            {
                return FrontZoneUse;
            }
            set
            {
                FrontZoneUse = value;
            }
        }

        public bool SetCoolZoneUse
        {
            get
            {
                return CoolZoneUse;
            }
            set
            {
                CoolZoneUse = value;
            }
        }

        public bool SetTopTempControlModel
        {
            get
            {
                return TopTempControlModel;
            }
            set
            {
                TopTempControlModel = value;
            }
        }

        public int SetImageType
        {
            get
            {
                return ImageType;
            }
            set
            {
                ImageType = value;
            }
        }

        public bool SetCoolMotorOnOff
        {
            get
            {
                return CoolMotorOnOff;
            }
            set
            {
                CoolMotorOnOff = value;
            }
        }
        public bool SetSmemaOnOff
        {
            get
            {
                return SmemaOnOff;
            }
            set
            {
                SmemaOnOff = value;
            }
        }

        public int SetBoardXSize
        {
            get
            {
                return BoardXSize;
            }
            set
            {
                BoardXSize = value;
            }
        }

        public int SetPSASwingTimeMin
        {
            get
            {
                return PSASwingTimeMin;
            }
            set
            {
                PSASwingTimeMin = value;
            }
        }

        public int SetPSASwingTimeMax
        {
            get
            {
                return PSASwingTimeMax;
            }
            set
            {
                PSASwingTimeMax = value;
            }
        }

        public string SetPSASwingTimeCommand
        {
            get
            {
                return PSASwingTimeCommand;
            }
            set
            {
                PSASwingTimeCommand = value;
            }
        }

        public string SetPSASwingTimeCommand1
        {
            get
            {
                return PSASwingTimeCommand1;
            }
            set
            {
                PSASwingTimeCommand1 = value;
            }
        }

        //public int SetN2SupplyType
        //{
        //    get
        //    {
        //        return N2SupplyType;
        //    }
        //    set
        //    {
        //        N2SupplyType = value;
        //    }
        //}

        public bool SetUseElectricEnergy
        {
            get
            {
                return UseElectricEnergy;
            }
            set
            {
                UseElectricEnergy = value;
            }
        }

        public bool SetUseFlowMeter
        {
            get
            {
                return UseFlowMeter;
            }
            set
            {
                UseFlowMeter = value;
            }
        }

        /*
        0->㎘/min
        1->㎥/h
        2->SCFH*/
        public int SetFlowMeterUnit
        {
            get
            {
                if (FlowMeterUnit < 0)
                {
                    FlowMeterUnit = 0;
                }
                return FlowMeterUnit;
            }
            set
            {
                FlowMeterUnit = value;
            }
        }

        public bool SetUseMotorSensor
        {
            get
            {
                return UseMotorSensor;
            }
            set
            {
                UseMotorSensor = value;
            }
        }


        public int SetTopMotorSensors
        {
            get
            {
                if (TopMotorSensors == -1)
                {
                    TopMotorSensors = 0x03ff;
                }
                return TopMotorSensors;
            }
            set
            {
                TopMotorSensors = value;
            }
        }

        public int SetBottomMotorSensors
        {
            get
            {
                if (BottomMotorSensors == -1)
                {
                    BottomMotorSensors = 0x03ff;
                }
                return BottomMotorSensors;
            }
            set
            {
                BottomMotorSensors = value;
            }
        }

        public int SetCoolMotorSensors
        {
            get
            {
                if (CoolMotorSensors == -1)
                {
                    CoolMotorSensors = 0x0003;
                }
                return CoolMotorSensors;
            }
            set
            {
                CoolMotorSensors = value;
            }
        }

        public int[] SetLubricationTimes
        {
            get
            {
                if (LubricationTimes == null)
                {
                    LubricationTimes = new int[] { 72, 240, 120 };
                }
                return LubricationTimes;
            }
            set
            {
                LubricationTimes = value;
            }
        }

        public int SetAutoLogoutTime
        {
            get
            {
                if (AutoLogoutTime < 0)
                {
                    AutoLogoutTime = 0;
                }
                return AutoLogoutTime;
            }
            set
            {
                AutoLogoutTime = value;
            }
        }

        public bool IsSetNavigatorMode
        {
            get
            {
                return IsNavigatorMode;
            }
            set
            {
                IsNavigatorMode = value;
            }
        }

        public int[] SetHardwareChannelAssigns { get; set; } = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31 };
        public int[] SetSVTempNotChannelAssigns { get; set; } = new int[] { 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21, 21 };
        //public ArrayList SetHardwareChannelAssigns
        //{
        //    get {
        //        if( hardwareChannelAssigns == null )
        //        {
        //            hardwareChannelAssigns = new ArrayList();
        //            for( int i = 0; i < 32; i++ )
        //            {
        //                hardwareChannelAssigns.Add( i );
        //            }
        //        }
        //        return hardwareChannelAssigns;
        //    }
        //    set {
        //        hardwareChannelAssigns = value;
        //    }
        //}

        //public ArrayList SetSVTempNotChannelAssigns
        //{
        //    get {
        //        if( SVTempNotChannelAssigns == null )
        //        {
        //            SVTempNotChannelAssigns = new ArrayList();
        //            for( int i = 0; i < 32; i++ )
        //            {
        //                SVTempNotChannelAssigns.Add( 21 );
        //            }
        //        }
        //        return SVTempNotChannelAssigns;
        //    }
        //    set {
        //        SVTempNotChannelAssigns = value;
        //    }
        //}

        public bool SetUseSECS_GEM
        {
            get
            {
                return IsUseSECS_GEM;
            }
            set
            {
                IsUseSECS_GEM = value;
            }
        }

        public const int TsmStandardSecsGemType = 3;
        private const int LegacyDktSecsGemType = 4;

        public bool UseLegacySecsGem
        {
            get
            {
                return CompanyIndex != (int)COMPANY.DKT &&
                       SetUseSECS_GEM && SetSecsGemType >= 0 && SetSecsGemType < TsmStandardSecsGemType;
            }
        }

        public bool UseTsmStandardSecsGem
        {
            get
            {
                return SetUseSECS_GEM && SetSecsGemType == TsmStandardSecsGemType;
            }
        }

        public bool SetInnerPurity
        {
            get
            {
                return IsInnerPurity;
            }
            set
            {
                IsInnerPurity = value;
            }
        }

        public bool SetShowInnerPurity
        {
            get
            {
                return IsShowInnerPurity;
            }
            set
            {
                IsShowInnerPurity = value;
            }
        }

        public bool SetShowN2O2UpLow
        {
            get
            {
                return IsShowN2O2UpLow;
            }
            set
            {
                IsShowN2O2UpLow = value;
            }
        }

        public bool SetShowIOMonitor
        {
            get
            {
                return IsShowIOMonitor;
            }
            set
            {
                IsShowIOMonitor = value;
            }
        }

        public bool SetUseUPS
        {
            get
            {
                return IsUseUPS;
            }
            set
            {
                IsUseUPS = value;
            }
        }

        public int SetSecsGemType
        {
            get
            {
                if (SecsGemType == -1)
                {
                    SecsGemType = 0;
                }
                return SecsGemType;
            }
            set
            {
                SecsGemType = value;
            }
        }

        public Color SetHeatingGraphColor
        {
            get
            {
                if (HeatingGraphColor == null || HeatingGraphColor.IsEmpty)
                {
                    HeatingGraphColor = Color.Blue;
                }
                return HeatingGraphColor;
            }
            set
            {
                HeatingGraphColor = value;
            }
        }

        public Color SetFrontGraphColor
        {
            get
            {
                if (FrontGraphColor == null || FrontGraphColor.IsEmpty)
                {
                    FrontGraphColor = Color.Blue;
                }
                return FrontGraphColor;
            }
            set
            {
                FrontGraphColor = value;
            }
        }

        public Color SetCoolGraphColor
        {
            get
            {
                if (CoolGraphColor == null || CoolGraphColor.IsEmpty)
                {
                    CoolGraphColor = Color.Blue;
                }
                return CoolGraphColor;
            }
            set
            {
                CoolGraphColor = value;
            }
        }

        public int SetErrorDialogFontSize
        {
            get
            {
                if (ErrorDialogFontSize <= 10)
                {
                    ErrorDialogFontSize = 10;
                }
                return ErrorDialogFontSize;
            }
            set
            {
                ErrorDialogFontSize = value;
            }
        }

        public Size SetErrorDialogSize
        {
            get
            {
                if (ErrorDialogSize == null || ErrorDialogSize.IsEmpty || ErrorDialogSize.Width < 50 || ErrorDialogSize.Height < 30)
                {
                    ErrorDialogSize = new Size(593, 226);
                }
                return ErrorDialogSize;
            }
            set
            {
                ErrorDialogSize = value;
            }
        }

        public Point SetErrorDialogLoction
        {
            get
            {
                if (ErrorDialogLoction == null || ErrorDialogLoction.IsEmpty)
                {
                    ErrorDialogLoction = new Point(100, 100);
                }
                return ErrorDialogLoction;
            }
            set
            {
                ErrorDialogLoction = value;
            }
        }

        public int SetSECSGEMMessageDialogFontSize
        {
            get
            {
                if (SECSGEMMessageDialogFontSize <= 10)
                {
                    SECSGEMMessageDialogFontSize = 10;
                }
                return SECSGEMMessageDialogFontSize;
            }
            set
            {
                SECSGEMMessageDialogFontSize = value;
            }
        }

        public Size SetSECSGEMMessageDialogSize
        {
            get
            {
                if (SECSGEMMessageDialogSize == null || SECSGEMMessageDialogSize.IsEmpty || SECSGEMMessageDialogSize.Width < 50 || SECSGEMMessageDialogSize.Height < 30)
                {
                    SECSGEMMessageDialogSize = new Size(593, 226);
                }
                return SECSGEMMessageDialogSize;
            }
            set
            {
                SECSGEMMessageDialogSize = value;
            }
        }

        public Point SetSECSGEMMessageDialogLoction
        {
            get
            {
                if (SECSGEMMessageDialogLoction == null || SECSGEMMessageDialogLoction.IsEmpty)
                {
                    SECSGEMMessageDialogLoction = new Point(100, 100);
                }
                return SECSGEMMessageDialogLoction;
            }
            set
            {
                SECSGEMMessageDialogLoction = value;
            }
        }

        public string SetZoneTopName
        {
            get
            {
                if (string.IsNullOrEmpty(zoneTopName))
                {
                    zoneTopName = "존";
                }
                return zoneTopName;
            }
            set
            {
                zoneTopName = value;
            }
        }

        public string SetZoneBotName
        {
            get
            {
                if (string.IsNullOrEmpty(zoneBotName))
                {
                    zoneBotName = "존";
                }
                return zoneBotName;
            }
            set
            {
                zoneBotName = value;
            }
        }

        public string SetZoneFrontName
        {
            get
            {
                if (string.IsNullOrEmpty(zoneFrontName))
                {
                    zoneFrontName = "입구존";
                }
                return zoneFrontName;
            }
            set
            {
                zoneFrontName = value;
            }
        }

        public string SetZoneCoolName
        {
            get
            {
                if (string.IsNullOrEmpty(zoneCoolName))
                {
                    zoneCoolName = "냉각존";
                }
                return zoneCoolName;
            }
            set
            {
                zoneCoolName = value;
            }
        }

        public string[] SetInputNames1
        {
            get
            {
                if (InputNames1 == null)
                {
                    InputNames1 = new string[]{"", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", ""};
                }
                return InputNames1;
            }
            set
            {
                InputNames1 = value;
            }
        }

        public string[] SetInputNames2
        {
            get
            {
                if (InputNames2 == null)
                {
                    InputNames2 = new string[]{"", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", ""};
                }
                return InputNames2;
            }
            set
            {
                InputNames2 = value;
            }
        }

        public string[] SetOutputNames1
        {
            get
            {
                if (OutputNames1 == null)
                {
                    OutputNames1 = new string[]{"", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", ""};
                }
                return OutputNames1;
            }
            set
            {
                OutputNames1 = value;
            }
        }

        public string[] SetOutputNames2
        {
            get
            {
                if (OutputNames2 == null)
                {
                    OutputNames2 = new string[]{"", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", "",
                                    "", "", "", "", "", "", "", ""};
                }
                return OutputNames2;
            }
            set
            {
                OutputNames2 = value;
            }
        }


        public string SetIOMonitorFileName
        {
            get
            {
                return IOMonitorFileName;
            }
            set
            {
                IOMonitorFileName = value;
            }
        }

        //public bool[] SetMessageChange
        //{
        //    get
        //    {
        //        if (messageChange == null)
        //        {
        //            messageChange = new bool[50];
        //        }
        //        return messageChange;
        //    }
        //    set
        //    {
        //        messageChange = value;
        //    }
        //}

        public bool SetShowLegend
        {
            get
            {
                return ShowLegend;
            }
            set
            {
                ShowLegend = value;
            }
        }

        public bool SetUseScanner
        {
            get
            {
                return IsUseScanner;
            }
            set
            {
                IsUseScanner = value;
            }
        }

        public bool UseYuraNetwork
        {
            get
            {
                return IsUseYuraNetwork;
            }
            set
            {
                IsUseYuraNetwork = value;
            }
        }

        public bool UseCheckPLC
        {
            get
            {
                return IsUseCheckPLC;
            }
            set
            {
                IsUseCheckPLC = value;
            }
        }

        public int SetSSMCPort
        {
            get
            {
                if (SSMCPort <= 0)
                {
                    SSMCPort = 7682;
                }
                return SSMCPort;
            }
            set
            {
                SSMCPort = value;
            }
        }

        public bool SetUseSSMC
        {
            get
            {
                return IsUseSSMC;
            }
            set
            {
                IsUseSSMC = value;
            }
        }

        public string SetStatusLogDirectory
        {
            get
            {
                if (string.IsNullOrEmpty(StatusLogDirectory))
                {
                    StatusLogDirectory = "C:\\TSM_Status";
                }
                return StatusLogDirectory;
            }
            set
            {
                StatusLogDirectory = value;
            }
        }

        public bool SetStatusLogUse
        {
            get
            {
                return StatusLogUse;
            }
            set
            {
                StatusLogUse = value;
            }
        }

        public bool ProductCountLogUse
        {
            get
            {
                return _productCountLogUse;
            }
            set
            {
                _productCountLogUse = value;
            }
        }

        public string ProductCountLogDirectory
        {
            get
            {
                return _productCountLogDirectory;
            }
            set
            {
                _productCountLogDirectory = value;
            }
        }

        public int SetLineNumber
        {
            get
            {
                if (LineNumber < 0)
                {
                    LineNumber = 1;
                }
                return LineNumber;
            }
            set
            {
                LineNumber = value;
            }
        }

        public string SetMachineLaneType
        {
            get
            {
                if (string.IsNullOrEmpty(MachineLaneType))
                {
                    MachineLaneType = "Single";
                }
                return MachineLaneType;
            }
            set
            {
                MachineLaneType = value;
            }
        }

        public string YURAMakerNumber
        {
            get
            {
                return _mYURAMakerNumber;
            }
            set
            {
                _mYURAMakerNumber = value;
            }
        }

        public string YRAServerIP
        {
            get
            {
                return _mYURAServerIP;
            }
            set
            {
                _mYURAServerIP = value;
            }
        }

        public int YURAServerPort
        {
            get
            {
                return _mYURAServerPort;
            }
            set
            {
                _mYURAServerPort = value;
            }
        }

        public int YURASelectCrtd
        {
            get
            {
                if (_mYURASelectCrtd <= 0)
                {
                    _mYURASelectCrtd = 99996;
                }
                return _mYURASelectCrtd;
            }
            set
            {
                _mYURASelectCrtd = value;
            }
        }

        public int YURAInserCrtd
        {
            get
            {
                if (_mYURAInserCrtd <= 0)
                {
                    _mYURAInserCrtd = 99998;
                }
                return _mYURAInserCrtd;
            }
            set
            {
                _mYURAInserCrtd = value;
            }
        }

        public int YURAArrayCount
        {
            get
            {
                if (_mYURAArrayCount <= 0)
                {
                    _mYURAArrayCount = 1;
                }
                return _mYURAArrayCount;
            }
            set
            {
                _mYURAArrayCount = value;
            }
        }

        public int YURA_Phase { get; set; } = 1;
        public bool YURA_UseCompress { get; set; } = false;
        public string YURA_ProcSelectCode { get; set; } = "90277";
        public string YURA_ProcInsertCode { get; set; } = "90278";
        public string YURA_ProcValidNum { get; set; } = "3";
        public bool YURA_UseProcCheck { get; set; } = true;
        public string YURA_EqId { get; set; } = "";
        public bool[] PopAlarmErrors
        {
            get
            {
                if (_mPopAlarmErrors == null)
                {
                    _mPopAlarmErrors = new bool[27];
                    for (int i = 0; i < _mPopAlarmErrors.Length; i++)
                    {
                        _mPopAlarmErrors[i] = false;
                    }
                }
                return _mPopAlarmErrors;
            }
        }
        public bool NotRepaintMainDiaplay
        {
            get
            {
                return _mNotRepaintMainDiaplay;
            }
            set
            {
                _mNotRepaintMainDiaplay = value;
            }
        }
        private Main.YURA_INSERT_TIME m_sendTime_qualityInfo = Main.YURA_INSERT_TIME.NONE;
        public Main.YURA_INSERT_TIME SendTime_qualityInfo
        {
            get { return m_sendTime_qualityInfo; }
            set { m_sendTime_qualityInfo = value; }
        }
        public int YURA_BarcodeDigit = 8;
        public bool YURA_IsCMCLine_Serbia { get; set; } = false;
        public bool YURA_IsBDLine { get; set; } = false;

        public enum COMPANY
        {
            NONE = 0,
            DAEWOO_ELEC,
            LG_ELEC,
            STF,
            INFAC,
            AMKOR,
            SEM,
            SSMD_FDC,
            SEOY_FC_STD_FDC1_N70B82SW,
            SEOY_FC_SCT_FDC1_N70F82SW,
            SSMD_HSMS,
            Hanwha,
            KyungSin,
            AKSC,
            SAMSUNG_MOBILE,
            YOUNGHWA,
            MOBIS,
            SKHynix,
            SEMThailand,
            LGE_LMS,
            HAENGSUNG,
            PJE,
            SE_FDC_V2,
            KS2,
            WINPAC,
            MOBASE,
            PUNGSAN,
            SamsungWaferTRN3A124S,
            SamsungGwangJu,
            SEOY_FC_SCT_FDC2_N70F82SW,
            SEOY_FC_STD_FDC2_N70B82SW,
            LGEP,
            Ajinextek,
            HanwhaPrecisionMachinery,
            JLTech,
            SLSeongSeo,
            EcocabMx,
            Bomare,
            SamsungMedison,
            HanYangSemiconductor,
            SamsungCheonanAVP,
            IsSkHynixIcheon,
            LgitGwangju,
            SKH_ICN_2F_N70E103M,
            IljinElectronicsIcheon,
            STD_TSM,
            TATA,
            DeokilDIA,
            SamHyun,
            DKT,
            Namuga_Vina,
            DongAElectricParts
        };

        private int _CompanyIndex = 0; // KMH_0514
        public int CompanyIndex
        {
            get { return _CompanyIndex; }
            set { _CompanyIndex = value; }
        }

        // 150818
        public string _IpSTF = "192.168.32.137";
        public int _PortSTF = 7301;

        public enum BARCODE_TYPE { NONE = 0, PLC, NETWORK };
        public int m_TypeOfBarcodeSystem = 0;
        public bool m_IsBarcodeSystemUse = false;

        // INFAC (2015-12-02)
        public bool INFAC_UseSendingLog = false;

        // Version 6.4.5.6
        public bool DisableBuzzer = false;

        // Version 6.4.5.7, LG이노텍
        public bool IsCoolSvInvisible = false;

        public bool DidNewPlcCheckUse = false;
        public bool IsPlcCheckUse = false;
        public bool IsSaveLogWhenInputPcb = false;

        public object Clone()
        {
            using (var ms = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(ms, this);
                ms.Position = 0;

                return formatter.Deserialize(ms);
            }
        }

        public bool useEachTmpAlarm = true;
        // ITRMS properties.
        public bool useTmpWithDecimalPoint = false;
        public bool useBmsWithDecimalPoint = false;
        public bool useTMS = false;
        public bool useRMS = false;

        public bool UseAntiFlex { get; set; }

        //// SSE FDC 2
        //private bool _UseSseFdc2 = false;
        //public bool UseSSEFDC2
        //{
        //    get { return _UseSseFdc2; }
        //    set { _UseSseFdc2 = value; }
        //}

        private string _SseFdc2Path = @"C:\TSM\TSM_Reflow\FDC2\";

        public string SSEFDC2Path
        {
            get { return _SseFdc2Path; }
            set { _SseFdc2Path = value; }
        }

        private string _SseFDC2OvenName = "RF-1";

        public string SSEFDC2OvenName
        {
            get { return _SseFDC2OvenName; }
            set { _SseFDC2OvenName = value; }
        }

        public bool SSEFDC2IsFront = true;

        public string RtpmJobName { get; set; }

        // >>> ASE Korea
        public int[] EntrySettingLimits
        {
            get
            {
                return _EntrySettingLimits;
            }

            set
            {
                _EntrySettingLimits = value;
            }
        }

        public int[] CoolingSettingLimits
        {
            get
            {
                return _CoolingSettingLimits;
            }

            set
            {
                _CoolingSettingLimits = value;
            }
        }

        int[] _EntrySettingLimits = new int[2] { 0, 350 };

        int[] _CoolingSettingLimits = new int[5 * 2] { 0, 350, 0, 350, 0, 350, 0, 350, 0, 350 };

        private string[] _AlarmMsgs;// = new List<string>(51);
        /// <summary>
        /// PLC 통신에러를 뺀 나머지 알람
        /// </summary>
        public string[] AlarmMsgs
        {
            set => _AlarmMsgs = value;
            get
            {
                // 261107 jdh 알람5 추가
                //if (_AlarmMsgs?.Length != 66)
                if (_AlarmMsgs?.Length != 82)
                {
                    return GetList_AlarmMessages();
                }
                return _AlarmMsgs ?? GetList_AlarmMessages();
            }
        }
        public string[] GetList_AlarmMessages()
        {
            // 261107 jdh 알람5 추가
            _AlarmMsgs = new string[82];
            //_AlarmMsgs = new string[66];

            // D43
            _AlarmMsgs[00] = Langs.AL0001; //LocalLanguage.ERROR_EMERGENCY_STOP;
            _AlarmMsgs[01] = Langs.AL0002; //LocalLanguage.ERROR_CONVEYOR_SPEED_ERROR;
            _AlarmMsgs[02] = Langs.AL0003; //LocalLanguage.ERROR_CONVEYOR1_WIDTH_ERROR;
            _AlarmMsgs[03] = Langs.AL0004; //LocalLanguage.ERROR_CONVEYOR2_WIDTH_ERROR;
            _AlarmMsgs[04] = Langs.AL0005; //LocalLanguage.ERROR_THERMAL_INVERTER_ERROR;
            _AlarmMsgs[05] = Langs.AL0006; //LocalLanguage.ERROR_PCB_DROP_ERROR;
            _AlarmMsgs[06] = Langs.AL0007; //LocalLanguage.ERROR_PCB_STOP_ERROR;
            _AlarmMsgs[07] = Langs.AL0008; //LocalLanguage.ERROR_TEMPERATURE_UPPER_LIMIT_ERROR;
            _AlarmMsgs[08] = Langs.AL0009; //LocalLanguage.ERROR_TEMPERATURE_LOWER_LIMIT_ERROR;
            _AlarmMsgs[09] = Langs.AL0010; //LocalLanguage.ERROR_TEMP_SENSOR_ERROR;
            _AlarmMsgs[10] = Langs.AL0011; //LocalLanguage.ERROR_HIGH_TEMP_ERROR;
            _AlarmMsgs[11] = Langs.AL0012; //LocalLanguage.ERROR_FAN_OVER_HEATING_ERROR;
            _AlarmMsgs[12] = Langs.AL0013; //LocalLanguage.ERROR_COVER_OPEN_ERROR;
            _AlarmMsgs[13] = Langs.AL0014; //LocalLanguage.ERROR_PCB_DROP_TIME_OVER;
            _AlarmMsgs[14] = Langs.AL0015; //LocalLanguage.ERROR_TEMPERATURE_UPPER_LIMIT_TIME_OVER;
            _AlarmMsgs[15] = Langs.AL0016; //LocalLanguage.ERROR_CONVEYOR_WIDTH_COMPARE_ERROR1;
            // D44
            _AlarmMsgs[16] = Langs.AL0017; //LocalLanguage.ERROR_N2_PRESURE_ERROR;
            _AlarmMsgs[17] = Langs.AL0018; //LocalLanguage.ERROR_AIR_PRESURE_ERROR;
            _AlarmMsgs[18] = Langs.AL0019; //LocalLanguage.ERROR_PERCENT_PPM_ERROR;
            _AlarmMsgs[19] = Langs.AL0020; //LocalLanguage.ERROR_OXYGEN_ERROR;
            _AlarmMsgs[20] = Langs.AL0021; //LocalLanguage.ERROR_EXHAUST_ERROR;
            _AlarmMsgs[21] = Langs.AL0022; //LocalLanguage.ERROR_RPPM_SPEC_OUT_ERROR;
            _AlarmMsgs[22] = Langs.AL0023; //LocalLanguage.ERROR_CONVEYOR_WIDTH_COMPARE_ERROR2;
            _AlarmMsgs[23] = Langs.AL0024; //LocalLanguage.ERROR_RS_485_COMMUNICATION_ERROR;
            _AlarmMsgs[24] = Langs.AL0025; //LocalLanguage.ERROR_INVERTER_ERROR;
            _AlarmMsgs[25] = Langs.AL0026; //LocalLanguage.ERROR_RTPM_SPEC_OUT_ERROR;
            _AlarmMsgs[26] = Langs.AL0027; //LocalLanguage.ERROR_FORTY_FOUR_DOT_ONE;
            _AlarmMsgs[27] = Langs.AL0028; //LocalLanguage.ERROR_TEMPERATURE_UPPER_WARNING;
            _AlarmMsgs[28] = Langs.AL0029; //LocalLanguage.ERROR_TEMPERATURE_LOWER_WARNING;
            _AlarmMsgs[29] = Langs.AL0030; //LocalLanguage.ERROR_CHILLER_ERROR;
            _AlarmMsgs[30] = Langs.AL0031; //LocalLanguage.ERROR_FORTY_FOUR_DOT_TEN_FOUR;
            _AlarmMsgs[31] = Langs.AL0032; //LocalLanguage.ERROR_FORTY_FOUR_DOT_TEM_FIVE;

            _AlarmMsgs[32] = Langs.AL0033; //LocalLanguage.ERROR_MOTOR_STOP_ERROR;
            _AlarmMsgs[33] = Langs.AL0034; //LocalLanguage.ERROR_SCANNER_ERROR;
            // D1205
            _AlarmMsgs[34] = Langs.AL0035; //LocalLanguage.ERROR_01;
            _AlarmMsgs[35] = Langs.AL0036; //LocalLanguage.ERROR_02;
            _AlarmMsgs[36] = Langs.AL0037; //LocalLanguage.ERROR_03;
            _AlarmMsgs[37] = Langs.AL0038; //LocalLanguage.ERROR_04;
            _AlarmMsgs[38] = Langs.AL0039; //LocalLanguage.ERROR_05;
            _AlarmMsgs[39] = Langs.AL0040; //LocalLanguage.ERROR_06;
            _AlarmMsgs[40] = Langs.AL0041; //LocalLanguage.ERROR_07;
            _AlarmMsgs[41] = Langs.AL0042; //LocalLanguage.ERROR_08;
            _AlarmMsgs[42] = Langs.AL0043; //LocalLanguage.ERROR_09;
            _AlarmMsgs[43] = Langs.AL0044; //LocalLanguage.ERROR_10;
            _AlarmMsgs[44] = Langs.AL0045; //LocalLanguage.ERROR_11;
            _AlarmMsgs[45] = Langs.AL0046; //LocalLanguage.ERROR_12;
            _AlarmMsgs[46] = Langs.AL0047; //LocalLanguage.ERROR_13;
            _AlarmMsgs[47] = Langs.AL0048; //LocalLanguage.ERROR_14;
            _AlarmMsgs[48] = Langs.AL0049; //LocalLanguage.ERROR_15;
            _AlarmMsgs[49] = Langs.AL0050; //LocalLanguage.ERROR_16;

            _AlarmMsgs[50] = Langs.AL51;
            _AlarmMsgs[51] = Langs.AL52;
            _AlarmMsgs[52] = Langs.AL53;
            _AlarmMsgs[53] = Langs.AL54;
            _AlarmMsgs[54] = Langs.AL55;
            _AlarmMsgs[55] = Langs.AL56;
            _AlarmMsgs[56] = Langs.AL57;
            _AlarmMsgs[57] = Langs.AL58;
            _AlarmMsgs[58] = Langs.AL59;
            _AlarmMsgs[59] = Langs.AL60;
            _AlarmMsgs[60] = Langs.AL61;
            _AlarmMsgs[61] = Langs.AL62;
            _AlarmMsgs[62] = Langs.AL63;
            _AlarmMsgs[63] = Langs.AL64;
            _AlarmMsgs[64] = Langs.AL65;
            _AlarmMsgs[65] = Langs.AL66;

            // 261107 jdh 알람5 추가
            _AlarmMsgs[66] = Langs.AL67;
            _AlarmMsgs[67] = Langs.AL68;
            _AlarmMsgs[68] = Langs.AL69;
            _AlarmMsgs[69] = Langs.AL70;
            _AlarmMsgs[70] = Langs.AL71;
            _AlarmMsgs[71] = Langs.AL72;
            _AlarmMsgs[72] = Langs.AL73;
            _AlarmMsgs[73] = Langs.AL74;
            _AlarmMsgs[74] = Langs.AL75;
            _AlarmMsgs[75] = Langs.AL76;
            _AlarmMsgs[76] = Langs.AL77;
            _AlarmMsgs[77] = Langs.AL78;
            _AlarmMsgs[78] = Langs.AL79;
            _AlarmMsgs[79] = Langs.AL80;
            _AlarmMsgs[80] = Langs.AL81;
            _AlarmMsgs[81] = Langs.AL82;

            return _AlarmMsgs;
        }

        public string[] GetDefaultAlarmMessages()
        {
            // 261107 jdh 알람5 추가
            var msgs = new string[82];
            //var msgs = new string[66];

            // D43
            msgs[00] = Langs.AL0001; //LocalLanguage.ERROR_EMERGENCY_STOP;
            msgs[01] = Langs.AL0002; //LocalLanguage.ERROR_CONVEYOR_SPEED_ERROR;
            msgs[02] = Langs.AL0003; //LocalLanguage.ERROR_CONVEYOR1_WIDTH_ERROR;
            msgs[03] = Langs.AL0004; //LocalLanguage.ERROR_CONVEYOR2_WIDTH_ERROR;
            msgs[04] = Langs.AL0005; //LocalLanguage.ERROR_THERMAL_INVERTER_ERROR;
            msgs[05] = Langs.AL0006; //LocalLanguage.ERROR_PCB_DROP_ERROR;
            msgs[06] = Langs.AL0007; //LocalLanguage.ERROR_PCB_STOP_ERROR;
            msgs[07] = Langs.AL0008; //LocalLanguage.ERROR_TEMPERATURE_UPPER_LIMIT_ERROR;
            msgs[08] = Langs.AL0009; //LocalLanguage.ERROR_TEMPERATURE_LOWER_LIMIT_ERROR;
            msgs[09] = Langs.AL0010; //LocalLanguage.ERROR_TEMP_SENSOR_ERROR;
            msgs[10] = Langs.AL0011; //LocalLanguage.ERROR_HIGH_TEMP_ERROR;
            msgs[11] = Langs.AL0012; //LocalLanguage.ERROR_FAN_OVER_HEATING_ERROR;
            msgs[12] = Langs.AL0013; //LocalLanguage.ERROR_COVER_OPEN_ERROR;
            msgs[13] = Langs.AL0014; //LocalLanguage.ERROR_PCB_DROP_TIME_OVER;
            msgs[14] = Langs.AL0015; //LocalLanguage.ERROR_TEMPERATURE_UPPER_LIMIT_TIME_OVER;
            msgs[15] = Langs.AL0016; //LocalLanguage.ERROR_CONVEYOR_WIDTH_COMPARE_ERROR1;
            // D44
            msgs[16] = Langs.AL0017; //LocalLanguage.ERROR_N2_PRESURE_ERROR;
            msgs[17] = Langs.AL0018; //LocalLanguage.ERROR_AIR_PRESURE_ERROR;
            msgs[18] = Langs.AL0019; //LocalLanguage.ERROR_PERCENT_PPM_ERROR;
            msgs[19] = Langs.AL0020; //LocalLanguage.ERROR_OXYGEN_ERROR;
            msgs[20] = Langs.AL0021; //LocalLanguage.ERROR_EXHAUST_ERROR;
            msgs[21] = Langs.AL0022; //LocalLanguage.ERROR_RPPM_SPEC_OUT_ERROR;
            msgs[22] = Langs.AL0023; //LocalLanguage.ERROR_CONVEYOR_WIDTH_COMPARE_ERROR2;
            msgs[23] = Langs.AL0024; //LocalLanguage.ERROR_RS_485_COMMUNICATION_ERROR;
            msgs[24] = Langs.AL0025; //LocalLanguage.ERROR_INVERTER_ERROR;
            msgs[25] = Langs.AL0026; //LocalLanguage.ERROR_RTPM_SPEC_OUT_ERROR;
            msgs[26] = Langs.AL0027; //LocalLanguage.ERROR_FORTY_FOUR_DOT_ONE;
            msgs[27] = Langs.AL0028; //LocalLanguage.ERROR_TEMPERATURE_UPPER_WARNING;
            msgs[28] = Langs.AL0029; //LocalLanguage.ERROR_TEMPERATURE_LOWER_WARNING;
            msgs[29] = Langs.AL0030; //LocalLanguage.ERROR_CHILLER_ERROR;
            msgs[30] = Langs.AL0031; //LocalLanguage.ERROR_FORTY_FOUR_DOT_TEN_FOUR;
            msgs[31] = Langs.AL0032; //LocalLanguage.ERROR_FORTY_FOUR_DOT_TEM_FIVE;

            msgs[32] = Langs.AL0033; //LocalLanguage.ERROR_MOTOR_STOP_ERROR;
            msgs[33] = Langs.AL0034; //LocalLanguage.ERROR_SCANNER_ERROR;
            // D1205
            msgs[34] = Langs.AL0035; //LocalLanguage.ERROR_01;
            msgs[35] = Langs.AL0036; //LocalLanguage.ERROR_02;
            msgs[36] = Langs.AL0037; //LocalLanguage.ERROR_03;
            msgs[37] = Langs.AL0038; //LocalLanguage.ERROR_04;
            msgs[38] = Langs.AL0039; //LocalLanguage.ERROR_05;
            msgs[39] = Langs.AL0040; //LocalLanguage.ERROR_06;
            msgs[40] = Langs.AL0041; //LocalLanguage.ERROR_07;
            msgs[41] = Langs.AL0042; //LocalLanguage.ERROR_08;
            msgs[42] = Langs.AL0043; //LocalLanguage.ERROR_09;
            msgs[43] = Langs.AL0044; //LocalLanguage.ERROR_10;
            msgs[44] = Langs.AL0045; //LocalLanguage.ERROR_11;
            msgs[45] = Langs.AL0046; //LocalLanguage.ERROR_12;
            msgs[46] = Langs.AL0047; //LocalLanguage.ERROR_13;
            msgs[47] = Langs.AL0048; //LocalLanguage.ERROR_14;
            msgs[48] = Langs.AL0049; //LocalLanguage.ERROR_15;
            msgs[49] = Langs.AL0050; //LocalLanguage.ERROR_16;

            msgs[50] = Langs.AL51;
            msgs[51] = Langs.AL52;
            msgs[52] = Langs.AL53;
            msgs[53] = Langs.AL54;
            msgs[54] = Langs.AL55;
            msgs[55] = Langs.AL56;
            msgs[56] = Langs.AL57;
            msgs[57] = Langs.AL58;
            msgs[58] = Langs.AL59;
            msgs[59] = Langs.AL60;
            msgs[60] = Langs.AL61;
            msgs[61] = Langs.AL62;
            msgs[62] = Langs.AL63;
            msgs[63] = Langs.AL64;
            msgs[64] = Langs.AL65;
            msgs[65] = Langs.AL66;

            // 261107 jdh 알람5 추가
            msgs[66] = Langs.AL67;
            msgs[67] = Langs.AL68;
            msgs[68] = Langs.AL69;
            msgs[69] = Langs.AL70;
            msgs[70] = Langs.AL71;
            msgs[71] = Langs.AL72;
            msgs[72] = Langs.AL73;
            msgs[73] = Langs.AL74;
            msgs[74] = Langs.AL75;
            msgs[75] = Langs.AL76;
            msgs[76] = Langs.AL77;
            msgs[77] = Langs.AL78;
            msgs[78] = Langs.AL79;
            msgs[79] = Langs.AL80;
            msgs[80] = Langs.AL81;
            msgs[81] = Langs.AL82;

            return msgs;
        }

        private string[] _MaintenanceMsgs;// = new List<string>(10);

        public string[] MaintenanceMsgs
        {
            get { return _MaintenanceMsgs ?? GetList_MaintenanceMessages(); }
            set { _MaintenanceMsgs = value; }
        }


        public string[] GetList_MaintenanceMessages()
        {
            _MaintenanceMsgs = new string[10];

            _MaintenanceMsgs[0] = Langs.MT0000; /*LocalLanguage.MAINTERNANCE_MESSAGE_T1;*/
            _MaintenanceMsgs[1] = Langs.MT0001; /*LocalLanguage.MAINTERNANCE_MESSAGE_T2;*/
            _MaintenanceMsgs[2] = Langs.MT0002; /*LocalLanguage.MAINTERNANCE_MESSAGE_T3;*/
            _MaintenanceMsgs[3] = Langs.MT0003; /*LocalLanguage.MAINTERNANCE_MESSAGE_T4;*/
            _MaintenanceMsgs[4] = Langs.MT0004; /*LocalLanguage.MAINTERNANCE_MESSAGE_T5;*/
            _MaintenanceMsgs[5] = Langs.MT0005; /*LocalLanguage.MAINTERNANCE_MESSAGE_T6;*/
            _MaintenanceMsgs[6] = Langs.MT0006; /*LocalLanguage.MAINTERNANCE_MESSAGE_T7;*/
            _MaintenanceMsgs[7] = Langs.MT0007; /*LocalLanguage.MAINTERNANCE_MESSAGE_T8;*/
            _MaintenanceMsgs[8] = Langs.MT0008; /*LocalLanguage.MAINTERNANCE_MESSAGE_T9;*/
            _MaintenanceMsgs[9] = Langs.MT0009; /*LocalLanguage.MAINTERNANCE_MESSAGE_T10;*/

            return _MaintenanceMsgs;
        }

        public int BmsNum
        {
            get { return BlowerName.IsNullOrEmpty() ? 0 : BlowerName.Split(',').Length; }
        }

        public int CvsNum
        {
            get { return CvsName.IsNullOrEmpty() ? 0 : CvsName.Split(',').Length; }
        }

        public int CvwNum
        {
            get { return CvwName.IsNullOrEmpty() ? 0 : CvwName.Split(',').Length; }
        }

        public static System.Globalization.CultureInfo GetCulture(int type)
        {
            switch (type)
            {
                case 1: // Korean
                    return new System.Globalization.CultureInfo("ko-KR");
                case 2: // Chinese
                    return new System.Globalization.CultureInfo("zh");
                case 3: // Vietnamese
                    return new System.Globalization.CultureInfo("vi");
                default:
                    return new System.Globalization.CultureInfo("en-US");
            }
        }

        public string INFAC_EQID { get; set; }

        public bool UseNewHanyoungController { get; set; }

        public bool UseSecondLogInterval { get; set; }

        public int IdxEntryZone
        {
            get { return NumHeatZone; }
        }

        public int IdxCoolZone
        {
            get { return IdxEntryZone + NumEntryZone; }
        }
        public int NumEntireZone
        {
            get { return NumHeatZone + NumEntryZone + NumCoolZone + PREF2.Get.CountExitZone; }
        }
        public int NumHeatZone
        {
            get { return SetTopTempControlModel ? SetZoneNo : SetZoneNo * 2; }
        }
        public int NumCoolZone
        {
            get { return SetCoolZoneUse ? SetCoolNo : 0; }
        }
        public int NumEntryZone
        {
            get { return SetFrontZoneUse ? 1 : 0; }
        }
        public int NumTopZone
        {
            get { return SetZoneNo + NumEntryZone + NumCoolZone; }
        }
        public int NumBotZone
        {
            get { return SetTopTempControlModel ? 0 : SetZoneNo; }
        }

        public bool SSMD_GEMUsed
        {
            get { return CompanyIndex == (int)COMPANY.SSMD_HSMS; }
        }
        private bool _SSMD_ADCUsed = false;
        public bool SSMD_ADCUsed
        {
            get
            {
                return _SSMD_ADCUsed;
            }

            set
            {
                _SSMD_ADCUsed = value;
            }
        }

        public bool UseSSMD_FDC
        {
            get { return CompanyIndex == (int)COMPANY.SSMD_FDC; }
        }

        public bool UseKSH
        {
            get
            {
                return DidNewPlcCheckUse && IsPlcCheckUse;
            }
        }

        public bool UseHanwhaTech
        {
            get
            {
                return CompanyIndex == (int)COMPANY.Hanwha;
            }
        }

        public string HelpDocPath { get; set; } = @"Manual\MMI.pdf";

        public bool UseN2Block
        {
            get
            {
                return _usen2Block;
            }

            set
            {
                _usen2Block = value;
            }
        }

        private bool _usen2Block = false;


        bool _testModeActivated = false;
        public bool TestModeActivated
        {
            get { return _testModeActivated; }
            set { _testModeActivated = value; }
        }
        public bool ILNBUsed { get; set; }

        public bool KyungSinOptionEnabled
        {
            get { return CompanyIndex == (int)COMPANY.KyungSin; }
        }

        public bool IsAkscUsed
        {
            get { return CompanyIndex == (int)COMPANY.AKSC; }
        }

        public bool AcwUsed { get; set; } = false;

        public bool IsSingleAcwEnabled => AcwUsed && 1 == AcwCnt;

        public bool IsDualAcwEnabled => AcwUsed && 2 == AcwCnt;

        public string AcwName { get; set; } = "Anti-C/V Width";
        public string[] AcwNames
        {
            get
            {
                return AcwName.GetSplitedString(',');
            }
            set
            {
                AcwName = value.GetCombinedString(',');
            }
        }
        public int AcwCnt
        {
            get
            {
                if (AcwNames == null || !AcwUsed)
                    return 0;

                return AcwNames.Length;
            }
        }
        public float[] AcwMin { get; set; } = new float[2] { 0, 0 };
        public float[] AcwMax { get; set; } = new float[2] { 450, 450 };
        public decimal AcwOrg { get; set; } = 0;

        public bool PSA_Used
        {
            get { return !SetAirMode && UsePSA; }
        }

        public enum EQ_TYPE { SINGLE = 0, DUAL }

        public string GetTmpOffsetHexString
        {
            get
            {
                var vals = new System.Text.StringBuilder();
                var i = 0;

                for (; i < SetZoneNo; i++)
                {
                    vals.Append(SetTempOffsetTop[i].ToHex());
                    vals.Append(SetTempOffsetBot[i].ToHex());
                }

                for (var j = 0; j < NumEntryZone; j++, i++)
                {
                    vals.Append(SetTempOffsetTop[i].ToHex());
                }

                if (Options_OnlyUse1stCoolZone)
                {
                    vals.Append(SetTempOffsetTop[i++].ToHex());
                }
                else
                {
                    for (var j = 0; j < NumCoolZone; j++, i++)
                    {
                        vals.Append(SetTempOffsetTop[i].ToHex());
                    }
                }

                for (var j = i; j < 32; j++)
                {
                    vals.Append("0000");
                }

                return vals.ToString();
            }
        }

        public DateTime[] MaintenanceDate { get; set; } = new DateTime[10];

        public bool[] MaintenanceEnables { get; set; } = new bool[10] { false, false, false, false, false, false, false, false, false, false };

        public bool RsmsEnabled { get; set; } = false;

        public bool IsYoungHwa { get => CompanyIndex == (int)COMPANY.YOUNGHWA; }
        public bool IsMOBIS { get => CompanyIndex == (int)COMPANY.MOBIS; }

        public bool Options_OnlyUse1stCoolZone { get; set; } = false;
        public int CountOfEntireHeaters { get { return Options_OnlyUse1stCoolZone ? IdxCoolZone + 1 : NumEntireZone; } }

        // --- Options

        public bool Options_HideEntranceZone { get; set; } = false;
        public bool Options_HideCoolZone { get; set; } = false;
        public bool UseRTSMLink { get; set; } = false;

        public bool IsSKHynix { get => CompanyIndex == (int)COMPANY.SKHynix; }

        public bool Options_UseAutoRemovePcbIcon { get; set; } = false;

        // 온양 삼성전자 흡입형 리플로우용 임시 FDC 항목 고정.
        public string FDC1_2ndIvtName { get; set; } = "Heat Bot";
        public string FDC1_2ndIvtPv { get; set; } = "1900";

        public bool IsSEMT { get => CompanyIndex == (int)COMPANY.SEMThailand; }

        public bool OPT_UseHandScannerSystem { get; set; } = false;
        public bool OPT_UseBarcodeSystem { get; set; } = false;
        public bool OPT_UseInputEventLog { get; set; } = false;
        public bool OPT_UseOutputEvnetLog { get; set; } = false;

        public bool OPT_UseFloatPointForN2 { get; set; } = false;

        public bool IsDWE { get => CompanyIndex == (int)COMPANY.DAEWOO_ELEC; }

        public string SMS_ServerIP { get; set; } = "0.0.0.0";
    }
}
