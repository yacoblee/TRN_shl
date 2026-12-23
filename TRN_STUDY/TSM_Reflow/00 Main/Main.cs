using EcoScience.Model;
using EcoScience.View;
using INFAC;
using NamkangControls;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.PeerToPeer.Collaboration;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using TSM_Reflow._05_UI.Forms;
using TSM_Reflow._09_Options;
using TSM_Reflow.Controls;
using TSM_Reflow.Data;
using TSM_Reflow.Environment;
using TSM_Reflow.File;
using TSM_Reflow.GEM;
using TSM_Reflow.Login;
using TSM_Reflow.Operate;
using TSM_Reflow.ProductionControl;
using TSM_Reflow.Setup;
using TSM_Reflow.SSMC;
using TSM_Reflow.SubPanel;
using TsmReference;
using TsmReference.Interfaces;

using static Microsoft.WindowsAPICodePack.Shell.PropertySystem.SystemProperties.System;

using Task = System.Threading.Tasks.Task;

namespace TSM_Reflow
{
    public partial class Main : Form, ISubject1, IReflowEvent, IRF
    {
        private delegate void ProcessRTPMData(string message, string name);
        
        public static int HEAT_NUMBER;
        public static int COOL_NUMBER;
        public static string[] BMS_NAMES;// max 5
        public static string[] CVS_NAMES;//max 2
        public static string[] CVW_NAMES;//max 2
        public static readonly int[] TEMPS_INDEX_VALUES =
        {
            REF.B00, REF.B01, REF.B02, REF.B03, //1존 상, 하, 2존 상, 하
            REF.B04, REF.B05, REF.B06, REF.B07,//3존, 4존
            REF.B08, REF.B09, REF.B10, REF.B11,//5존, 6존
            REF.B12, REF.B13, REF.B14, REF.B15,//7존, 8존,

            REF.B00, REF.B01, REF.B02, REF.B03, //9존 상, 하, 10존 상, 하
            REF.B04, REF.B05, REF.B06, REF.B07,//11존, 12존
            REF.B08, REF.B09, REF.B10, REF.B11,//13존, 14존
            REF.B12, REF.B13, REF.B14, REF.B15
        };
        private const int SC_CLOSE = 0xF060;
        private const int MF_ENABLED = 0x0;
        private const int MF_GRAYED = 0x1;
        private const int MF_DISABLED = 0x2;

        [DllImport("user32.dll")] private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);
        [DllImport("user32.dll")] private static extern int EnableMenuItem(IntPtr hMenu, int wIDEnableItem, int wEnable);

        public const int LANGUAGE_TYPE_KOREAN = 1;
        public const int LANGUAGE_TYPE_ENGLISH = 0;
        /// <summary>
        /// 운전 - NA
        /// </summary>
        public const int RUN_NA = 0;
        /// <summary>
        /// 운전 - 자동 운전 판단 플러그
        /// </summary>
        public const int RUN_AUTO = 1;
        /// <summary>
        /// 운전 - 자동 정지 판단 플러그
        /// </summary>
        public const int RUN_AUTOSTOP = 2;
        /// <summary>
        /// 운전 - 수동 판단 플로그
        /// </summary>
        public const int RUN_MANUAL = 4;
        /// <summary>
        /// 운전 - 정지 판단 플러그
        /// </summary>
        public const int RUN_STOP = 8;
        /// <summary>
        /// 운전 - 클린 판단 플러그
        /// </summary>
        public const int RUN_CLEAN = 16;
        public bool RUN_BYPASS;

        public const string LANGUAGE_INI_VERSION = "1.0.0.3";

        private static List<string> _logBuffer = new List<string>();

        private static Color AUTO_RUN_COLOR = Color.Green;

        private static Color AUTO_STOP_COLOR = Color.Gray;

        private static Color MANUAL_COLOR = Color.GreenYellow;

        private static Color CLEAN_COLOR = Color.HotPink;

        private const string stateFilePath = @"ReflowState.xml";

        private const string barcodeFilePath = @"PreCheck.xml";

        [DllImport("kernel32.dll")] static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_HIDE = 0;

        private const int SW_SHOW = 5;

        public static bool IsConsoleHide = true;

        public static DateTime LGE_PGM_START_TIME;

        private enum RT_MSG_TYPE { TMP, BMS, CVS, CVW, AIR, PWR, FLW };

        private bool isMatchLanguageINIVersion;

        private List<Thermometer> uiEntireGuages = new List<Thermometer>();
        private Thermometer uiLegendGauge;
        private Thermometer GaugeEntryZone;
        private Thermometer[] GaugeHeatZone;
        private Thermometer[] GaugeCoolZone;
        private Thermometer GaugeExitZone;

        private Label uiLegendTitle;
        private Label uiFrontTitle;
        private Label[] uiHeatTitles;
        private Label[] uiCoolTitles;
        private Label LblExitZoneGaugeName;


        private ModeDisplayControl UiMainMid_PnlModeAndTime;

        private bool[] _IsMessageNotifieds = { false, false, false, false, false, false, false };
        private bool IsAcw1Noticed;
        private bool IsAcw2Noticed;


        public PLCSerialPort _plcPort;

        public UpsSerialPort UpsSerialPort;

        public bool IsPlcComError;
        private PLC_COMMUNICATION_STATE _plcCommunicationState = PLC_COMMUNICATION_STATE.NORMAL;

        public int _runState = RUN_NA;

        public int _d35 = 0x0000;

        public int D36_Switch = 0x0000;

        public int D37_Switch = 0x0000;

        public int D38_Switch = 0x0000;

        //public int D39_Swirch = 0x0000; 

        public bool ShouldTcCalibrationStop;

        public bool ShouldNcCalibrationStop;

        public int D41_Switch = 0x0000;

        public int _d42 = 0x0000;

        private int _D43_AlarmOutput = 0x0000;
        private int _D44_AlarmOutput = 0x0000;

        private bool _temperatureLimitAlarmsSuppressed;
        private bool _temperatureStabilizationReleaseRequired;
        private bool _temperatureLimitAlarmResetPending;

        private bool _MotorStopError;

        private bool _ScannerErrorAll;

        private bool _ScannerError_01;

        private bool _ScannerError_02;

        private bool _ScannerError_03;

        public int _D48_MaintenanceSwitch = 0x0000;

        public int LubricationSettingTime = 0x0000;

        public int _conveyorLength = 0x0000;

        public int _heaterStopTimeAfterPcbDrop = 0x0000;

        public int _heaterStopTimeAfterTmpErr = 0x0000;

        //public int conveyorWidthOffset = 0x0000;

        public int weekDayOn = 0x0000;

        public int[] weekOnTimes = new int[7];

        public float[] AirLimits = new float[2];

        public int[] InvertLimits = new int[2];

        public float[] ConveyorSpeedLimits = new float[2];

        public int[] _tmpLimits = new int[2];

        public int[] _tmpWarnings = new int[2];

        public int[] _D234_PSASwingTimes { get; set; } = new int[5];

        public int SMEMA_Block1 = 0x0000;

        public int SMEMA_Block2 = 0x0000;

        public int D1005N2InnerPurity = 0x0000;

        public int D1006Value_QuickCharge = 0x0000;

        public bool IsHeaterRun;

        public bool IsN2PvSpecOut;

        public int[] SV_TMP = new int[32];

        private bool _IsSendCloseAction;

        public bool _shouldShutdownPC;

        private PCBMotionView[] uiPcbMotionView;

        private Label[] uiBarcodeMonitor;

        private Button[] uiBtn_HotKeys = new Button[9];

        private WorkingTimeMonitor uiWorkingTimeMonitor;

        private ConsumptionView uiConsumptionMonitor;

        private InverterMonitor uiInverterMonitor;

        private ConveyorMonitor CtrConveyorInfoView;

        private NitrogenMonitor CtrN2View;

        private AirLimitMonitor uiAirLimitMonitor;

        private PcbCountMonitor uiInCountDisplay;

        private PcbCountMonitor uiOutCountDisplay;

        private LampMonitor CtrLampView;

        private Panel uiLegendPanel;

        private int _AlarmTowerLampState = -1;

        private System.Timers.Timer _pvLogTimer;

        private ArrayList _Adrs_PreCleanMode = new ArrayList();

        private ArrayList _vals_PreCleanMode = new ArrayList();

        private int _coolBlowerHz_PreCleanMode;

        private Button ui_btn_CurrentMode;

        private bool _blink;

        private bool _isModeChanging = true;

        private bool _isManualRunChanging = false;

        private bool _isN2StopManualModeByPLC = false;

        private bool _isBypassChanging = false;

        /// <summary>
        /// 시작 시간
        /// </summary>
        private DateTime _startDateTime = new DateTime(0);

        /// <summary>
        /// 시작 시간으로 부터 경과 시간 간격
        /// </summary>
        private TimeSpan _startTimeSpan;

        private ToolTip uiMain_Tooptips = new ToolTip();

        private NamkangControls.NSocketServer broadcastSocket;

        public int topSensorValue = -1;

        public int bottomSensorValue = -1;

        public int _coolMotorsError = -1;

        public bool _shouldShowMotorsErrorViewer;

        private bool _isMotorsErrorChanged;

        private float _UpsValue;

        private MouseKeyboardLibrary.MouseHook _mouseHook = new MouseKeyboardLibrary.MouseHook();

        private bool _isUpsError = false;

        public PCB _LatestPCB = null;

        private bool _yuraClientConnected = false;

        public int MainWindowSizeWidth;

        public int MainWindowSizeHeight;

        public int SubWindowSizeWidth;

        public int SubWindowSizeHeight;

        private int bmsDecimalPoint = 0;

        private List<float> tmpDecimalPointList = new List<float>();

        private int _stepAutoRunPhase = -1;

        private List<int> StepRunPhaseZoneInfos = new List<int>();

        private List<int> PreStepRunPhaseZoneInfos = new List<int>();

        private string oldfilename;

        private int othercount = 0;

        private delegate void YuraResult(string message, bool error, bool select, string msg, int trcd);

        private bool _isInitialized = false; // Win + 방향키로 창 변경 시 제대로 사이즈 변경이 안되어 추가.

        private int noticeLineCount = 0;

        //private int _PSASwingCycleCount = 0;

        private bool _X612_D87_12_Valve1Opened_BuiltInPSA = false;

        private bool _X614_D87_14_Valve3Opened_BuiltInPSA = false;

        private bool _X612_D87_12_Valve1Closed_BuiltInPSA = false;

        private GEM.GEM gem;

        private STF.STF_Client _stfClient = null;

        public string _receivedDataFromSTF = ",,,,,,,,,,,,,";

        private string m_PathOfChangingModel;

        private List<float> temperatureList = new List<float>();

        private bool _isStateReady = false;

        private Dictionary<RT_MSG_TYPE, EventStack.IMessageStackable> _sndMsgStackHandle = new Dictionary<RT_MSG_TYPE, EventStack.IMessageStackable>();

        private opt.Kyungsin.KyungsinHoldings _kyungsin = null;

        private Dialog.BacodePopupDialog uiDlgBarcodePopup;

        private System.Timers.Timer _highTempAlarmTimer;

        private BcdSysType BcdSysType;

        public string WorkingTime
        {
            get;
            set;
        }

        public int HeatNo
        {
            get { return PREF.Get().SetZoneNo; }
        }
        public int CoolNo
        {
            get { return PREF.Get().SetCoolZoneUse ? PREF.Get().SetCoolNo : 0; }
        }
        public int EntryNo
        {
            get { return PREF.Get().SetFrontZoneUse ? 1 : 0; }
        }
        public string BlowNames
        {
            get
            {
                if (BMS_NAMES == null)
                    return null;

                StringBuilder sb = new StringBuilder();
                foreach (var item in BMS_NAMES)
                {
                    sb.Append(item);
                    sb.Append(",");
                }
                if (sb.Length > 0)
                {
                    sb.Remove(sb.Length - 1, 1);
                }

                return sb.ToString();
            }
        }
        public string CvwNo
        {
            get
            {
                if (CtrConveyorInfoView == null)
                    return "0";
                if (string.IsNullOrEmpty(PREF.Get().SetCvwName))
                    return "0";

                return CtrConveyorInfoView?.CvwCount.ToString();
            }
        }

        public string InverterUnit
        {
            get
            {
                if (uiInverterMonitor.IsNull())
                    return string.Empty;

                return uiInverterMonitor.Unit;
            }
        }
        public string ConveyorSpeedUnit
        {
            get
            {
                if (CtrConveyorInfoView.IsNull())
                    return string.Empty;

                return CtrConveyorInfoView.CVS_Unit;
            }
        }
        public string ConveyorWidthUnit
        {
            get
            {
                if (CtrConveyorInfoView.IsNull())
                    return string.Empty;

                return CtrConveyorInfoView?.CVW_Unit ?? "";
            }
        }
        public string NitrogenUnit
        {
            get
            {
                return IsPPM() ? "PPM" : "%";
            }
        }

        public double CurPower
        {
            get
            {
                if (uiConsumptionMonitor == null) return 0.0;
                return uiConsumptionMonitor.GetCurrentElectricEnergy();
            }
        }
        public double AccPower
        {
            get
            {
                if (uiConsumptionMonitor == null) return 0.0;
                return uiConsumptionMonitor.GetTotalElectricEnergy();
            }
        }
        public double CurFlow
        {
            get
            {
                if (uiConsumptionMonitor == null) return 0.0;
                return uiConsumptionMonitor.GetTotalFlux();
            }
        }
        public double AccFlow
        {
            get
            {
                if (uiConsumptionMonitor == null) return 0.0;
                return uiConsumptionMonitor.GetCurrentFlux();
            }
        }
        public string AirType
        {
            get
            {
                return IsN2() ? "N2" : "Air";
            }
        }
        public string AirMode
        {
            get
            {
                return PREF.Get().SetAirMode ? "Air" : "N2";
            }
        }

        public int PcbInCount
        {
            get
            {
                return uiInCountDisplay.GetAllValue();
            }
        }
        public int PcbOutCount
        {
            get
            {
                return uiOutCountDisplay.GetAllValue();
            }
        }

        public bool StabilizingAndReadyOn
        {
            get
            {
                return /*this.IsReadyOn*/PV.Get.IsReflowStandby && PV.Get.IsTempStabilized;
            }
        }
        public int LampStatus
        {
            get
            {
                if (CtrLampView.IsNull())
                    return 0x0000;

                int lamp = this.CtrLampView.LightColor;
                int resVal = 0x0000;

                if (REF.IsOn(lamp, LAMP_R))
                {
                    resVal |= 0x0F00;
                }

                if (REF.IsOn(lamp, LAMP_Y))
                {
                    resVal |= 0x00F0;
                }

                if (REF.IsOn(lamp, LAMP_G))
                {
                    resVal |= 0x000F;
                }

                return resVal;
            }
        }
        public string RunState
        {
            get
            {
                switch (_runState)
                {
                    case RUN_AUTO: return Langs.RUN_MODE_STATUS_AUTO;
                    case RUN_AUTOSTOP: return Langs.RUN_MODE_STATUS_AUTOSTOP;
                    case RUN_MANUAL: return Langs.RUN_MODE_STATUS_MANUAL;
                    case RUN_CLEAN: return Langs.RUN_MODE_STATUS_CLEAN;
                    default: return Langs.RUN_MODE_STATUS_STOP;
                }
            }
        }
        public string UserID
        {
            get
            {
                return LoginForm.Login ? PREF.Get().SetUserID : "";
            }
        }
        public string UserLv
        {
            get
            {
                if (LoginForm.Login)
                {
                    switch (PREF.Get().SetUserType)
                    {
                        case LoginForm.USERTYPE_MANAGER: return Langs.MANAGER;
                        case LoginForm.USERTYPE_OPERATOR: return Langs.OPERATOR;
                        default: return Langs.MENU_LOGOUT;
                    }
                }
                else
                {
                    return Langs.MENU_LOGOUT;
                }
            }
        }
        public string JobName
        {
            get
            {
                return GetCurrentFileName();
            }
        }

        public string ZoneSv
        {
            get
            {
                var temp = Data.Temperature1.Get();
                var svs = new StringBuilder();

                int zoneNo = PREF.Get().NumEntireZone;

                for (int i = 0; i < zoneNo; i++)
                {
                    svs.Append(temp.SVs[i].ToString("0"));
                    svs.Append(",");
                }

                if (svs.Length > 0)
                {
                    svs.Remove(svs.Length - 1, 1);
                }

                return svs.ToString();
            }
        }

        public string ZonePv
        {
            get
            {
                var temp = Data.Temperature1.Get();
                var ret = new StringBuilder();
                var zoneNo = PREF.Get().NumEntireZone;

                for (int i = 0; i < zoneNo; i++)
                {
                    ret.Append(PREF.Get().useTmpWithDecimalPoint ? temp.PVs[i].ToString("0.0") : temp.PVs[i].ToString("0"));
                    ret.Append(",");
                }

                if (ret.Length > 0)
                {
                    ret.Remove(ret.Length - 1, 1);
                }
                return ret.ToString();
            }
        }
        public string InverterSv
        {
            get
            {
                if (uiInverterMonitor.IsNull())
                    return null;

                return this.uiInverterMonitor.SettingValues;
            }
        }
        public string InverterPv
        {
            get
            {
                if (uiInverterMonitor == null)
                    return null;

                string bmsStr = uiInverterMonitor.PresentValues;
                string[] bmsStrs = bmsStr.Split(',');

                // If BMS is the decimal point number,
                if (PREF.Get().useBmsWithDecimalPoint)
                {
                    if (this.InverterUnit == "Hz")
                    {
                        bmsStrs[0] = ((float)bmsDecimalPoint * 0.01f).ToString("0.0");
                    }
                    else
                    { // PPM
                        bmsStrs[0] = ((float)bmsDecimalPoint * 0.01f * 60f).ToString("0.0");
                    }
                }

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bmsStrs.Length; i++)
                {
                    sb.Append(bmsStrs[i]);
                    sb.Append(",");
                }
                if (sb.Length > 0)
                {
                    sb.Remove(sb.Length - 1, 1);
                }

                return sb.ToString();
            }
        }
        public string ConveyorSpeedSv
        {
            get
            {
                if (CtrConveyorInfoView == null)
                    return null;

                return CtrConveyorInfoView.CVS_SvString;
            }
        }
        public string ConveyorSpeedPv
        {
            get
            {
                if (CtrConveyorInfoView == null)
                    return null;

                return CtrConveyorInfoView.CVS_PvString;
            }
        }
        public string ConveyorWidthSv
        {
            get
            {
                if (CtrConveyorInfoView.IsNull())
                    return "";
                if (string.IsNullOrEmpty(PREF.Get().SetCvwName))
                    return "";

                return CtrConveyorInfoView?.CVW_SvString ?? "";
            }
        }
        public string ConveyorWidthPv
        {
            get
            {
                if (CtrConveyorInfoView == null)
                    return "";
                if (string.IsNullOrEmpty(PREF.Get().SetCvwName))
                    return "";

                return CtrConveyorInfoView?.CVW_PvString ?? "";
            }
        }

        public string Blows
        {
            get
            {
                if (uiInverterMonitor == null) return null;
                return uiInverterMonitor.PVs;
            }
        }

        private void NotifyState_Buzzer(bool state)
        {
            try
            {
                uiMainBot_Btn_ResetBuzzer.Image = state ? Properties.Resources.buzzeroff : Properties.Resources.buzzeron;
                uiMainBot_Btn_ResetBuzzer.Text = state ? "OFF" : "ON";
                Debugs.Get.MMI.Info($"[MMI] Changed the Buzzer state --> {(state ? "OFF" : "ON")}");
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        public bool IsWeeklyTimerOn
        { // W41 주간타이머 사용
            get
            {
                return REF.IsOn(D41_Switch, REF.B00);
            }
        }

        public bool IsTempCalibrationOn
        { //온도 Calibration On
            get
            {
                return REF.IsOn(D41_Switch, REF.B04);
            }
        }

        public bool IsN2CalibrationOn
        { //N2 Calibration On
            get
            {
                return D41_Switch.IsBitOn(5);// REF.IsOn( Bits_EQState, REF.A05 );
            }
        }

        public bool IsLubricationOn
        { //오일주급시간 On
            get
            {
                return REF.IsOn(D41_Switch, REF.B07);
            }
        }

        private bool IsCvWidthChange
        {
            get
            {
                bool cvwidthChange1 = PV.Get.D39Readonly[4];// REF.IsOn( D39_Switch, REF.A04 );
                bool cvwidthChange2 = PV.Get.D39Readonly[6];// REF.IsOn( D39_Switch, REF.A06 );

                return cvwidthChange1 || cvwidthChange2;
            }
        }

        private bool IsCheckUser
        {
            get { return Alarms.Get()[AL_D43_05].Error || Alarms.Get()[AL_D43_06].Error; }
        }

        private bool IsAlarmOccured
        {
            get { return _isAlarmed; }
        }

        private bool IsPcbCntDiff
        {
            get
            {
                //Console.WriteLine( "In Count: {0}", PcbInCount );
                //Console.WriteLine( "Out Count: {0}", PcbOutCount );
                return Math.Abs(PcbInCount - PcbOutCount) == 0;
            }
        }

        private bool IsAutoRunMode
        {
            get
            {
                return _runState == Main.RUN_AUTO;
            }
        }

        private bool IsManualRunMode
        {
            get
            {
                return _runState == Main.RUN_MANUAL;
            }
        }

        private bool IsAutoStopMode
        {
            get { return _runState == Main.RUN_AUTOSTOP; }
        }

        private bool IsManualStopMode
        {
            get { return _runState == Main.RUN_AUTOSTOP; }
        }

        private bool IsPcbInReflow
        {
            get
            {
                return GetInnerPcbCount() > 0 || IsPcbInEquip;
            }
        }

        private bool UseStepMode
        {
            get
            {
                return _d42.IsBitOn(5);
            }
        }

        private int PixelConveyorLength => (int)((pnlPageDisplay1.Size.Width - 20) * 0.8 + (2 * uiInCountDisplay.Width));

        private int PixelSensorToEntryZone
        {
            get
            {
                if (PREF2.Get.ConveyorLength <= 0) return 0;
                var val = (PREF2.Get.DistanceSensorEntryZone_mm * PixelConveyorLength / PREF2.Get.ConveyorLength) - uiInCountDisplay.Width;
                if (val < 0) val = 0;
                return val;
            }
        }
        private int PixelSensorToExitZone
        {
            get
            {
                if (PREF2.Get.ConveyorLength <= 0) return 0;
                var val = (PREF2.Get.DistanceSensorExitZone_mm * PixelConveyorLength / PREF2.Get.ConveyorLength) - uiInCountDisplay.Width;
                if (val < 0) val = 0;
                return val;
            }
        }

        private bool IsAutoRunProcessing = false;
        private bool IsAutoStopProcessing = false;
        private bool IsManualRunProcessing = false;
        public bool IsTmpInRange
        {
            get
            {
                var tempInRange = true;
                for (int i = 0; i < uiEntireGuages?.Count; i++)
                {
                    tempInRange &= uiEntireGuages[i].IsTempOk();
                }
                return tempInRange;
            }
        }

        private UI_Forms.IODisplay IODisplay;
        private WaitingForm frmWaiting;
        private OilLubricationForm uiLubricationDialog;
        private AdvancedForm FrmAdvancedSettingDialog;
        private LoginForm FrmLogin;
        private AccountForm uiUserAccountDialog;
        private ReflowSettingForm FrmReflowSettingDialog;
        private ConfigurationDialog uiPreferenceDialog;
        private ManualOperationForm uiStepOperationDialog;
        private ToolStripLabel uiDisp_N2Stabilizing;
        private ToolStripLabel uiDisp_TCStabilizing;
        //private ToolStripButton uiEnergySaveMode; // 26.03.27 lkb 전시회
        private ElectricConsumptionViewer uiElectricConsumptionViewer;
        private IoMonitorForm uiIoMonitorDialog;
        private MaintenanceSettingDialog uiMaintenanceSettingDialog;
        private System.Windows.Forms.Timer _maintenanceTimer;
        private MotorSensorStatusViewer uiMotorsErrorViewer;
        private List<Label> uiFMSMotionStates;
        private TableLayoutPanel uiFMSMotionStatesPanel;
        private NavigatorViewer uiNavigatorViewer;
        private NitrogenConsumptionViewer uiNitrogenConsumptionViewer;
        private ToolStripLabel[] uiSMEMA;
        private EnerySleepModeDialog enerySaveModeDialog;

        private bool _isFormClosing { get; set; }

        public Main(string[] args)
        {
            try
            {
                Debugs.Get.MMI.Info($"\r\n<START>\r\nMMI V{Application.ProductVersion}");

                InitializeComponent();

                this.Text = "TSM Reflow Ver. " + Application.ProductVersion;
                this.uiMainMidBot.SplitterDistance = 380 - 17;

                SubscribeEvents();

                ShowConsoleWindow(IsConsoleHide);

                NotifyObserver(IsConsoleHide);

                CreateMessageStackHandler();

                InitializeVariables();

                SetDefaultJobName();

                InitializeGlobalLanguage();

                UpdateRunStateDisplay(_runState);

                UpdateMainWinSize();

                UpdateSubWinSize();

                ApplyNavigator();

                ActivateLoginMenu();

                InitializeLoginDialog();

                RPMS_Initial();

                InitializeProcess_AutoLogout();

                InitializeAll(); // 위치 변경 시 에러 발생. 위치 고정.

                StartNewMmiQuitCheckTimer();
            }
            catch (Exception ex)
            {
                StopWaitingForm();

                Debugs.Get.MMI.Error(ex);
                Logs.ShowErrorMessage(ex);
                Debugs.Get.MMI.ShowLog();

                Process.GetCurrentProcess().Kill();
            }
        }

        private void OnInitialized()
        {
            try
            {
                OmronSerialPort_Initialized();

                #region Option is hear!!!

                // 안정화 지연 알람&
                InitTemperatureStabilizationDelayCheckTimer();
                ApplySecsGemOptionsFromConfiguration();

                #endregion

                OnMmiInitialized();

                StopWaitingForm();
            }
            catch (Exception ex)
            {
                try
                {
                    var log =
                        $"[Exception Type] : {ex.GetType()}\r\n" +
                        $"[Message]        : {ex.Message}\r\n" +
                        $"[HResult]        : 0x{ex.HResult:X}\r\n" +
                        $"[InnerException] : {ex.InnerException?.Message}\r\n" +
                        $"[StackTrace]     : {ex.StackTrace}\r\n";

                    Debugs.Get.MMI.Error(log);
                }
                catch { }

                try
                {
                    System.Diagnostics.Process.Start("notepad.exe", Debugs.Get.MMI.GetFilePath());
                }
                catch { }
            }
        }

        // 260727 jdh
        private void RppmRtpmConnectAlarmTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            RppmRtpmConnectionCheck();
        }

        // 260805 jdh
        private void RppmRtpmConnectionCheck()
        {
            if (_isFormClosing) return;

            if (InvokeRequired)
            {
                Invoke(new Action(() => { RppmRtpmConnectionCheck(); }));
                return;
            }

            bool useRppmConnectAlarmTimer = PREF2.Get.UseRppmConnectAlarmTimer;
            bool useRtpmConnectAlarmTimer = PREF2.Get.UseRtpmConnectAlarmTimer;

            if (!useRppmConnectAlarmTimer && !useRtpmConnectAlarmTimer)
            {
                RppmRtpmConnectAlarmTimer.Enabled = false;
                return;
            }

            broadcastSocket.CheckConnection();
            List<string> list = broadcastSocket.GetClientName();
            bool rppmConnected = list.Contains("RPPM");
            bool rtpmConnected = list.Contains("RTPM");
            int d44 = _D44_AlarmOutput;

            if (useRppmConnectAlarmTimer)
            {
                if (!rppmConnected) { d44 = d44.SetBit(5); }
                RppmConnected = rppmConnected;
                if (TslRppmConnectedView != null)
                {
                    TslRppmConnectedView.BackColor = rppmConnected ? Color.LightGreen : Color.LightCoral;
                }
            }

            if (useRtpmConnectAlarmTimer)
            {
                if (!rtpmConnected) { d44 = d44.SetBit(9); }
                RtpmConnected = rtpmConnected;
                if (TslRtpmConnectedView != null)
                {
                    TslRtpmConnectedView.BackColor = rtpmConnected ? Color.LightGreen : Color.LightCoral;
                }
            }

            if (d44.IsBitOn(5) || d44.IsBitOn(9))
            {
                // 261117 jdh AutoStop과 Stop일때는 알람나지않게
                if (!(PV.Get.ReflowMode == REFLOW_MODE.STOP || PV.Get.ReflowMode == REFLOW_MODE.AUTOSTOP))
                {
                    if (_D44_AlarmOutput != d44)
                    {
                        _D44_AlarmOutput = d44;
                        _plcPort?.Write((int)DM.D44_PV_ALARM_OUTPUT, _D44_AlarmOutput.ToHex());
                    }
                }
            }
        }

        // 260727 jdh
        private void RtsmConnectAlarmTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            RtsmConnectionCheck();
        }
        private void RtsmConnectionCheck()
        {
            if (_isFormClosing) return;

            if (InvokeRequired)
            {
                Invoke(new Action(() => { RtsmConnectionCheck(); }));
                return;
            }
        }


        private void OnDisposing()
        {
            try
            {
                OnMmiDisposing();

                // 261020 lkb TRN N2 발란스 적용
                CloseN2AnalyzerConnectionStatus();

                #region Options is hear!!!

                UnsubscribeEvents();
                StopMessageStackHandler();

                DisposeMmiQuitCheckTimer();
                DisposeLogFileRemover();
                DisposeSmsLinker();
                DisposeMobileLinkerSendTimer();
                DisposeMobileLinker();
                DisposeOption_SSEM();
                DisposeUI_SMEMA();
                DisposeUI_TCStabilizing();
                DisposeUI_N2Stabilizing();

                FTD_Dispose();
                RPMS_Dispose();
                DisposeMovingPsa();
                // 안정화 지연 알람.
                DisposeTemperatureStabilizationDelayCheckTimer();

                #endregion

                PlcSerialPort_Dispose();

                DisposeAll();

                if (_topRunStateElapsedTimer != null)
                {
                    _topRunStateElapsedTimer.Dispose();
                    _topRunStateElapsedTimer = null;
                }

                DisposeLubricationDialog();

                DisposeFrmAdvancedSettingDialog();

                DisposeLoginDialog();

                DisposePreferenceDialog();

                DisposePvLogViewer();

                DisposeAlarmLogViewer();

                DisposeMotorSensorViewer();

                DisposeElectricConsumptionViewer();

                DisposeNitrogenConsumptionViewer();

                DisposeErrorDialog();

                CloseServerSocket();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                System.Diagnostics.Process.Start("notepad.exe", Debugs.Get.MMI.GetFilePath());
            }
        }


        private void SetDefaultJobName()
        {
            if (PREF.Get().SetCurrentJobFileName == null || !System.IO.File.Exists(PREF.Get().SetCurrentJobFileName))
            {
                PREF.Get().SetCurrentJobFileName = GetJobFilePath("temp" + REF.JOB_FILE_EXTENSION);
            }
        }

        private void InitializeProcess_AutoLogout()
        {
            _mouseHook.MouseMove += new MouseEventHandler(_mouseHook_MouseMove);
            _mouseHook.Start();
        }

        private void SetMenusEnabled()
        {
            var enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && (PV.Get.ReflowMode == REFLOW_MODE.MANUAL || PV.Get.ReflowMode == REFLOW_MODE.STOP);

            MnuChangeAuto.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode != REFLOW_MODE.AUTO;
            BtnChangeAuto.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode != REFLOW_MODE.AUTO;
            // 260602 jdh
            MnuSleepMode.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode != REFLOW_MODE.AUTO;
            MnuChangeAutoStop.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode != REFLOW_MODE.AUTOSTOP;
            BtnChangeAutoStop.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode != REFLOW_MODE.AUTOSTOP;
            MnuChangeManual.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode != REFLOW_MODE.MANUAL;
            BtnChangeManual.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode != REFLOW_MODE.MANUAL;
            MnuChangeStop.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode != REFLOW_MODE.STOP;
            MnuChangeBypass.Enabled = PV.Get.LoginLv == LOGIN_LV.MANAGER && (PV.Get.ReflowMode != REFLOW_MODE.BYPASS || PV.Get.ReflowMode == REFLOW_MODE.STOP);

            MnuShowReflowSetup.Enabled = enabled;
            BtnShowReflowSetup.Enabled = enabled;
            MnuShowOperation.Enabled = enabled;
            BtnShowOperation.Enabled = enabled;
            MnuEnvironment.Enabled = enabled;
            BtnShowAlarmLevel.Enabled = enabled;
            BtnShowAdvanced.Enabled = enabled;
            BtnShowMaintenaceMessage.Enabled = enabled;
            BtnShowLubrication.Enabled = enabled;
            BtnShowPSA.Enabled = enabled;
            BtnDeletePCBIcon.Enabled = enabled;
            BtnResetPCBCount.Enabled = enabled;

            BtnExitProgram.Enabled = PV.Get.ReflowMode == REFLOW_MODE.MANUAL || PV.Get.ReflowMode == REFLOW_MODE.STOP;
            MnuExitProgram.Enabled = PV.Get.ReflowMode == REFLOW_MODE.MANUAL || PV.Get.ReflowMode == REFLOW_MODE.STOP;

            RPMSPortSettingMenu_Enabled(enabled);

            // 261020 lkb TRN N2 발란스 적용
            O2AnalyzerMenu_Enabled(enabled && !PREF2.Get.UseN2BalanceMode);
            MovingPsaMenu_Enabled(enabled);

            SetAutoCleanBtnEnabled();

            var b = PV.Get.Login && PV.Get.ReflowMode == REFLOW_MODE.MANUAL;

            MnuFile.Enabled = b;
            BtnOpenRecipe.Enabled = b;
            MnuOpenRecipe.Enabled = b;
            MnuSaveAsRecipe.Enabled = b;
            MnuEditRecipe.Enabled = b;
            MnuDeleteRecipe.Enabled = b;

        }

        private void AddHotKeys()
        {
            uiMain_Tooptips.RemoveAll();

            uiMain_Tooptips.SetToolTip(BtnChangeAuto, Langs.TOOL_TIP_AUTO);
            uiMain_Tooptips.SetToolTip(BtnChangeAutoStop, Langs.TOOL_TIP_AUTO_STOP);
            uiMain_Tooptips.SetToolTip(BtnChangeManual, Langs.TOOL_TIP_MANUAL);
            uiMain_Tooptips.SetToolTip(uiMainBot_Btn_Clean, Langs.TOOL_TIP_CLEAN);
            uiMain_Tooptips.SetToolTip(uiMainBot_Btn_ResetAlarm, Langs.TOOL_TIP_ERROR_CLEAN);
            uiMain_Tooptips.SetToolTip(uiMainBot_Btn_ResetBuzzer, Langs.TOOL_TIP_BUZZER_OFF);
            uiMain_Tooptips.SetToolTip(BtnDeletePCBIcon, Langs.TOOL_TIP_PCB_REMOVE);
            uiMain_Tooptips.SetToolTip(BtnResetPCBCount, Langs.TOOL_TIP_BOARD_COUNT_RESET);
            uiMain_Tooptips.SetToolTip(BtnExitProgram, Langs.TOOL_TIP_EXIT);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            //1) Memorize a start time for LGE.
            LGE_PGM_START_TIME = DateTime.Now;

            //2) Load a stack handler of a send messages.
            //SMS_LoadStackHandlerOfSendMessages();
            //InitializeMobileOption();
            //InitializeSmsOption();

            //3) Memorize a start time for SSMD FDC.
            //SSMDFdc_MomorizeStartTime();

            //4) Start a timer for the maintenance messages.
            _maintenanceTimer_Close();
            _maintenanceTimer_Start();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            //if (!PREF.Get().IsSetNavigatorMode)
            //{
            //    WindowState = FormWindowState.Maximized;
            //}

            _isInitialized = true;
            ResizeTopPanel();

            // 261020 lkb TRN N2 발란스 적용
            UpdateN2AnalyzerConnectionStatus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _isFormClosing = true;

            try
            {
                if (!_IsSendCloseAction)
                {
                    e.Cancel = true;
                }

                OnDisposing();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }

            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Control | Keys.Alt | Keys.A))
                {
                    Debugs.Get.MMI.Info("Click Ctrl + Alt + A");

                    if (IsManagerLogined() && _runState != RUN_AUTO && _runState != RUN_CLEAN)
                    {
                        if (IsPlcComError || (!IsPlcComError && _plcPort.IsEmptyWriteCommands()))
                        {
                            ShowPreferenceDialog(ConfigurationDialog.VISIBLE_ALL);
                            return true;
                        }
                    }
                }
                else if (keyData == (Keys.Control | Keys.Alt | Keys.S))
                {
                    Debugs.Get.MMI.Info("Click Ctrl + Alt + S");
                    CloseWaitingDialogOfSsmc();
                }
                //else if(keyData == Keys.F1)
                //{
                //    uiMenu_AutoRun_Click(null, null);
                //}
                //else if(keyData == Keys.F2)
                //{
                //    uiMenu_AutoStop_Click(null, null);
                //}
                //else if(keyData == Keys.F3)
                //{
                //    uiMenu_ManualRun_Click(null, null);
                //}
                //else if(keyData == Keys.F4)
                //{
                //    uiMenu_CleanRun_Click(null, null);
                //}
                else if (keyData == Keys.F5)
                {
                    Debugs.Get.MMI.Info("Click F5");
                    ResetAlarm();
                }
                else if (keyData == Keys.F6)
                {
                    Debugs.Get.MMI.Info("Click F6");
                    TurnOffBuzzer();
                }
                else if (keyData == Keys.F7)
                {
                    Debugs.Get.MMI.Info("Click F7");
                    RemovePCB();
                }
                else if (keyData == Keys.F8)
                {
                    Debugs.Get.MMI.Info("Click F8");
                    ResetPCBCount();
                }
                else if (keyData == (Keys.Shift | Keys.F1))
                {
                    Debugs.Get.MMI.Info("Click Shift + F1");
                    IsConsoleHide = !IsConsoleHide;
                    ShowConsoleWindow(IsConsoleHide);
                    NotifyObserver(IsConsoleHide);
                }
                else if (keyData == (Keys.Shift | Keys.F2))
                {
                    Debugs.Get.MMI.Info("Click Shift + F2");
                    if (!IODisplay?.IsHandleCreated ?? true)
                    {
                        IODisplay = new UI_Forms.IODisplay();
                        IODisplay.Show();
                    }
                }
            }
            return ret;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (WindowState == FormWindowState.Minimized)
                return;

            //if (WindowState == FormWindowState.Maximized)
            //{
            //    ResizeTopPanel();
            //}
            //else if (WindowState == FormWindowState.Normal)
            //{
            if (_isInitialized)
            {
                ResizeTopPanel();
            }
            //}

        }

        private void _mouseHook_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.X > Location.X && e.X < Location.X + Width && e.Y > Location.Y && e.Y < Location.Y + Height)
            {
                if (PREF.Get().SetAutoLogoutTime > 0 && _autoLogOutTimer.Enabled)
                {
                    _autoLogOutTimer.Enabled = false;
                    _autoLogOutTimer.Enabled = true;
                }
            }
        }

        private void TxtRunState_TextChanged(object sender, EventArgs e)
        {
            if (uiNavigatorViewer != null)
            {
                uiNavigatorViewer.setRunMode(txtRunState.Text);
            }
        }

        private void CtrLampView_ValueChanged(object s, LampMonitor.ValueChangedEventArgs e)
        {
            // 삼성전자 VD SSMC
            bool g = REF.IsOn(e.lightStatus, LAMP_G);
            bool y = REF.IsOn(e.lightStatus, LAMP_Y);
            bool r = REF.IsOn(e.lightStatus, LAMP_R);

            SaveTowerLampLog(g, y, r);

            //PV.Get.DebugLog.Info($"[MMI] the lamp state changed: G={g} || Y={y} || R={r}");
        }

        private void MenuLogin_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("MenuLogin_Click");
            if (LoginForm.Login)
            {
                LoginForm.Login = false;
                PV.Get.Login = false;
            }
            else
            {
                if (FrmLogin.ShowDialog() == DialogResult.OK)
                {
                    PostLogin(PREF.Get().SetLoginAfterAction, true);
                }
            }

            if (LoginForm.Login)
            {
                if (FrmLogin.IsAutoMode())
                {
                    ChangeAutoRun(false, true);
                }
                else
                {
                    ChangeManualRun();
                }
            }

            NotifyLoginStatus();
        }

        private void MenuFile_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("uiMenu_File_Click");
            if (PV.Get.PcbExistsAll)
            {
                MnuFile.HideDropDown();
                MessageBox.Show(Langs.M1000);
                return;
            }
        }

        // 저장된 파일 열기
        private void MenuFile_Open_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("Click the menu of recipe open.");

            var dlg = new RecipeForm(this, RecipeForm.MODE_LOAD);
            uiPgmSettings = dlg;
            uiForm_recipeSettings_keyenceHandScanner = dlg;

            dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
            dlg.RcpChangedByUser += OnJobFileChangedByUser;
            dlg.RcpCreated += OnJobFileCreated;
            dlg.RcpDeleted += OnJobFileDeleted;
            dlg.RcpRevised += OnJobFileRevised;

            dlg.ShowDialog(this);
        }
        // 현재 설정된 값 저장하기
        private void MenuFile_SaveAs_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("[MMI] click the menu of the recipe save as.");
            var dlg = new RecipeForm(this, RecipeForm.MODE_CREATE);
            dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
            dlg.RcpChangedByUser += OnJobFileChangedByUser;
            dlg.RcpCreated += OnJobFileCreated;
            dlg.RcpDeleted += OnJobFileDeleted;
            dlg.RcpRevised += OnJobFileRevised;

            dlg.ShowDialog(this);
        }
        // Edit 수정 버튼 활성화 
        private void MenuEdit_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("[MMI] click the menu of the recipe edit.");
            var dlg = new RecipeForm(this, RecipeForm.MODE_MODIFY);

            dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
            dlg.RcpChangedByUser += OnJobFileChangedByUser;
            dlg.RcpCreated += OnJobFileCreated;
            dlg.RcpDeleted += OnJobFileDeleted;
            dlg.RcpRevised += OnJobFileRevised;

            dlg.ShowDialog(this);
        }

        private void MenuDelete_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("[MMI] click the menu of the recipe delete.");
            var dlg = new RecipeForm(this, File.RecipeForm.MODE_DELETE);
            dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
            dlg.RcpChangedByUser += OnJobFileChangedByUser;
            dlg.RcpCreated += OnJobFileCreated;
            dlg.RcpDeleted += OnJobFileDeleted;
            dlg.RcpRevised += OnJobFileRevised;

            dlg.ShowDialog(this);
        }

        // AUTO 버튼
        // 스메마 신호를 주고 받으며 자동으로 수행하는 모드
        private void MenuAutoRun_Click(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<object, EventArgs>(MenuAutoRun_Click), sender, e);
            }
            else
            {
                if (IsAutoRunProcessing)
                    return;

                BtnChangeAuto.Enabled = false;
                IsAutoRunProcessing = true;

                try
                {
                    //if(!IsPlcComError && !PlcSerialPort.IsEmptyWriteCommands())
                    //    return;
                    if (IsPlcComError)
                        return;
                    if (_plcPort?.IsEmptyWriteCommands() ?? false) // PLC 쓰기 명령어가 없으면
                    {
                        ChangeAutoRun();
                        OnAutoRunButtonClicked();
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
                finally
                {
                    IsAutoRunProcessing = false;
                    BtnChangeAuto.Enabled = !IsRunSSMC() ? LoginForm.Login && _runState != RUN_AUTO : false;
                }
            }
        }
        // AUTOSTOP
        private void MenuAutoStop_Click(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<object, EventArgs>(MenuAutoStop_Click), sender, e);
            }
            else
            {
                if (IsAutoStopProcessing)
                    return;
                BtnChangeAutoStop.Enabled = false;
                IsAutoStopProcessing = true;
                try
                {
                    //if(!IsPlcComError && !PlcSerialPort.IsEmptyWriteCommands())
                    //    return;
                    if (IsPlcComError)
                        return;
                    if (_plcPort?.IsEmptyWriteCommands() ?? false)
                    {
                        if (PREF2.Get.Opt_DisableAutoStopWhenPcbExists)
                        {
                            if (PV.Get.ReflowMode == REFLOW_MODE.AUTO && PV.Get.PcbExistsAll)
                            {
                                MessageBox.Show(Langs.AutoStopDisable, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                        ChangeAutoStop();
                        OnAutoStopButtonClicked();
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
                finally
                {
                    IsAutoStopProcessing = false;
                    BtnChangeAutoStop.Enabled = !IsRunSSMC() ? LoginForm.Login && _runState != RUN_AUTOSTOP : false;
                }
            }
        }

        // 수동 START 버튼
        private void MenuManualRun_Click(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<object, EventArgs>(MenuManualRun_Click), sender, e);
            }
            else
            {
                if (IsManualRunProcessing)
                    return;

                BtnChangeManual.Enabled = false;
                IsManualRunProcessing = true;
                try
                {
                    //if(!IsPlcComError && !PlcSerialPort.IsEmptyWriteCommands())
                    //    return;
                    if (IsPlcComError)
                        return;
                    if (_plcPort?.IsEmptyWriteCommands() ?? false)
                    {

                        ChangeManualRun(true);
                        // 로컬 TCP 소켓 통신
                        OnManualRunButtonClicked();
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
                finally
                {
                    IsManualRunProcessing = false;
                    BtnChangeManual.Enabled = !IsRunSSMC() ? LoginForm.Login && _runState != RUN_MANUAL && (FrmLogin.UserType == LoginForm.USERTYPE_MANAGER) : false;
                }
            }
        }
        //　수동 STOP 버튼
        private void MenuManualStop_Click(object sender, EventArgs e)
        {
            ChangeStop();
            OnManualStopButtonClicked();
        }
        // 세정 버튼
        private void MenuCleanRun_Click(object sender, EventArgs e)
        {
            if (!Show2Btn(Langs.MESSAGE_Q_CHANGE_CLEAN_MODE))
                return;
            OnCleanButtonClicked();
        }

        // BYPASS 버튼
        private void MenuBypass_Click(object sender, EventArgs e)
        {
            ChangeBypass();
            OnBypassButtonClicked(); // 엘지 이노텍 장비로 소켓 통신으로 보냄 (일반적으로 의미없는 코드)
        }

        private void MenuOperate_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("[MMI] click the menu of the manual control dialog.");
            if (PV.Get.PcbExistsAll)
            {
                MnuShowOperation.HideDropDown();
                MessageBox.Show(Langs.M1000);
                return;
            }
            ShowDialog_PartialOperation();
        }

        private void MenuSetup_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("[MMI] click the menu of the setup.");

            if (PV.Get.PcbExistsAll)
            {
                MnuShowReflowSetup.HideDropDown();
                MessageBox.Show(Langs.M1000);
                return;
            }

            ShowReflowSettingDialog();
        }

        private void MenuAdvanced_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("[MMI] click the menu of the advanced setting dialog.");
            if (PV.Get.PcbExistsAll)
            {
                MessageBox.Show(Langs.M1000);
                return;
            }
            ShowDialog_FrmAdvancedSettingDialog();
        }

        private void MenuVersion_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("uiMenu_Version_Click");
            Help.AboutDialog dlg = new Help.AboutDialog(this);
            dlg.ShowDialog(this);
        }

        private void MenuEnvironment_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("uiMenu_Environment_Click");
            if (PV.Get.PcbExistsAll)
            {
                MnuEnvironment.HideDropDown();
                MessageBox.Show(Langs.M1000);
                return;
            }
        }

        private void MenuHelp_ResetAlarm_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("[MMI] click the reset button of the alarms.");
            ResetAlarm();
        }

        private void MenuUserSettings_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("Click user settings menu.");
            ShowUserAccountDialog();
        }

        private void MenuLubrication_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("Click the button of the lubrication menu.");
            if (PV.Get.PcbExistsAll)
            {
                MessageBox.Show(Langs.M1000);
                return;
            }

            uiLubricationDialog_Show(false);
        }

        private void MenuPVCycleSetting_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("Click the button of the pv cycle settings menu");
            ShowSettingDialogOfPvLogCycle();
        }

        private void MenuAlarmLevelSetup_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("uiMenu_AlarmLevelSetup_Click");
            if (PV.Get.PcbExistsAll)
            {
                MessageBox.Show(Langs.M1000);
                return;
            }

            AlarmLevelForm alarmLevelSetupDialog = new AlarmLevelForm(this);
            alarmLevelSetupDialog.UseEntZone = PREF.Get().SetFrontZoneUse;
            alarmLevelSetupDialog.UseCoolZone = PREF.Get().SetCoolZoneUse;

            alarmLevelSetupDialog.Applied += UiFrm_AlarmLevelSetting_Applied;
            alarmLevelSetupDialog.AlarmSettingChanged += UiFrm_AlarmLevelSetup_AlarmSettingChanged;

            alarmLevelSetupDialog.ShowDialog(this);
        }

        private void MenuHelp_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("Click the menu button of the Help.");
            OpenHelpDocument();
        }

        private void MenuDisplayIO_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("Click the menu button of the IO display.");
            ShowIoMonitor();
        }

        private void MenuMaintenanceSchedule_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("Click the menu button of the maintenance schedule.");
            if (PV.Get.PcbExistsAll)
            {
                MessageBox.Show(Langs.M1000);
                return;
            }
            ShowMaintenanceSettingDialog();
        }

        private void MenuPVLog_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("Click pv log menu");
            ShowPvLogDialog();
        }

        private void MenuErrorLog_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("click error log menu");
            ShowAlarmLogViewer();
        }

        private void MenuMotorSensorStatus_Click(object sender, EventArgs e)
        {
            ShowMotorMonitorDialog();
        }

        private void MenuElectricEnergy_Click(object sender, EventArgs e)
        {
            ShowElectricConsumptionViewer();
        }

        private void MenuN2Flow_Click(object sender, EventArgs e)
        {
            ShowNitrogenConsumptionViewer();
        }

        private void MenuAutoPSA_Click(object sender, EventArgs e)
        {
            if (IsPSAEnabled() && PREF.Get().UsePSASettings)
            {
                if (!PSAVoltTimer.Enabled)
                {
                    //_PSASwingCycleCount = 0;
                    _X612_D87_12_Valve1Opened_BuiltInPSA = false;
                    _X614_D87_14_Valve3Opened_BuiltInPSA = false;
                    _X612_D87_12_Valve1Closed_BuiltInPSA = false;
                    PSAVoltTimer.Enabled = true;
                    TsbPSAAutoTuning.Text = Langs.USE_AUTO_PSA;
                    TsbPSAAutoTuning.ForeColor = Color.Red;
                }
                else
                {
                    PSAVoltTimer.Enabled = false;
                    TsbPSAAutoTuning.Text = Langs.NOT_USE_AUTO_PSA;
                    TsbPSAAutoTuning.ForeColor = Color.Black;
                }
            }
        }

        private void MenuMultiTasking_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("[MMI] To click the multi tasking button.");

            SetMultiTaskingEnabled(!PREF.Get().IsSetNavigatorMode);
        }

        /// <summary>저장된 선택을 유지하고 단일 모니터에서만 Navigator 배치를 적용한다.</summary>
        private bool UseNavigatorLayout
        {
            get { return PREF.Get().IsSetNavigatorMode && Screen.AllScreens.Length <= 1; }
        }

        private void SetMultiTaskingEnabled(bool enabled)
        {
            PREF.Get().IsSetNavigatorMode = enabled;
            if (!enabled)
                RefreshSecsGemStateViewLayout();
            if (UseNavigatorLayout)
            {
                WindowState = FormWindowState.Normal;
            }
            if (broadcastSocket != null)
            {
                broadcastSocket.NavigatorMode = UseNavigatorLayout;
            }

            uiMenu_MultiTasking.ForeColor = PREF.Get().IsSetNavigatorMode ? System.Drawing.Color.Green : System.Drawing.Color.Black;

            SetNavigatorMode();
            RefreshSecsGemStateViewLayout();
        }

        private void RefreshSecsGemStateViewLayout()
        {
            bool enabled = PREF.Get().IsSetNavigatorMode;
        }

        private void MenuSECSGEM_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("click menu secsgem");
            if (gem != null && !gem.Visible)
            {
                gem.Show(this);
            }
        }

        private void MenuSSMCLog_Click(object sender, EventArgs e)
        {
            Debugs.Get.MMI.Info("uiMenu_SSMCLog_Click");
            ShowLogDialogOfSSMC();
        }

        private void MenuProductionControl_BMLogViewer_Click(object sender, EventArgs e)
        {
            if (PREF2.Get.UseRPMS)
            {
                Debugs.Get.MMI.Info("uiMenu_ProductionControl_BMLogViewer_Click");
                RPMS_ShowLogViewer();
            }
        }

        private void MenuProductionControl_HOLogViewer_Click(object sender, EventArgs e)
        {
            if (PREF2.Get.HO_Enabled)
            {
                Debugs.Get.MMI.Info("uiMenu_ProductionControl_HOLogViewer_Click");
                HO_ShowLogViewer();
            }
        }

        private void BtnResetAlarm_Click(object sender, EventArgs e)
        {
            ResetAlarm();
            OnAlarmResetButtonClicked();
        }

        private void BtnResetBuzzer_Click(object sender, EventArgs e)
        {
            TurnOffBuzzer();
            OnBuzzerOffButtonClicked();
        }

        private void BtnDeletePCBIcon_Click(object sender, EventArgs e)
        {
            RemovePCB();
        }

        private void BtnResetPCBCount_Click(object sender, EventArgs e)
        {
            ResetPCBCount();
            OnPcbCountResetButtonClicked();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close(true);
            OnExitButtonClicked();
        }

        private void LblNotice_Click(object sender, EventArgs e)
        {
            uiMainMidTop_Tbx_Notice?.Clear();
        }

        private void BtnPSA_Click(object sender, EventArgs e)
        {
            if (/*IsPcbExists()*/PV.Get.PcbExistsAll)
            {
                MessageBox.Show(Langs.M1000);
                return;
            }
        }

        private void BtnHideInfo_Click(object sender, EventArgs e)
        {
            uiMainMidBot.Panel2Collapsed = !uiMainMidBot.Panel2Collapsed;
            uiBtn_HideInfo.Text = uiBtn_HideInfo.Text = uiMainMidBot.Panel2Collapsed ? Langs.SHOW_INFORMATION : Langs.HIDE_INFORMATION;
            ResizeMainForm(true);
        }

        private void SubscribeEvents()
        {
            PLC.Get.ValueChanged += PLC_DataChanged;

            SubscribeEvents_PV();

            JobFileSelected += (s, filePath) => RSMS_OnRecipeChanged(filePath);
            JobFileCreated += (s, filePath) => RSMS_OnRecipeSavedAs(filePath);
            JobFileDeleted += (s, filePath) => RSMS_OnRecipeRemoved(filePath);

            SubscribeEvents_RTPM();

            RPPM.Get().PPM_ValueChanged += (s, index, value) => RppmPvChanged?.Invoke(this, index, value);

            SCT.Get().RCP_ValueChanged += (s, name) => RtsmRecipeChanged?.Invoke(null, name);
            SCT.Get().SV_ValueChanged += (s, idx, val) => RtsmSvChanged?.Invoke(null, idx, val);
            SCT.Get().PV_ValueChanged += (s, idx, val) => RtsmPvChanged?.Invoke(null, idx, val);

            IO00Changed += value => { };
            IO01Changed += value => { };
            IO02Changed += value => { };
            IO03Changed += value =>
            {
                #region sleep mode
                if (PREF2.Get.SleepModeEnabled)
                {
                    var x315 = value.IsBitOn(15);
                    if (IsAutoRunMode)
                    {
                        if (x315)
                        {
                            SleepMode_StopSleepMode();
                            SleepMode_ExeWakeup();
                        }
                        else
                        {
                            SleepMode_StartSleepMode();
                        }
                    }
                    else
                    {
                        SleepMode_StopSleepMode();
                    }
                }
                #endregion

                if (value.IsBitOn(0)) ShowFrmCoverOpenWarning();
                else CloseFrmCoverOpenWarning();
            };
            IO04Changed += value =>
            {
                var lamp = 0x00;
                lamp = value.IsBitOn(2) ? lamp.SetBit(0) : lamp.ResetBit(0); //R
                lamp = value.IsBitOn(3) ? lamp.SetBit(1) : lamp.ResetBit(1); //Y
                lamp = value.IsBitOn(4) ? lamp.SetBit(2) : lamp.ResetBit(2); //G

                var postSmema = !value.IsBitOn(13);
                SmemaBwdMachineActivated?.Invoke(null, 1, postSmema);
            };
            IO05Changed += value => { };
            IO06Changed += value => { };
            IO07Changed += value => { };
            IO08Changed += value => { };
            IO09Changed += value => { };
            IO10Changed += value => { };
            IO11Changed += value =>
            {
                if (value.IsBitOn(8))
                    ShowFormLotoKeyWarning();
                else
                    CloseFormLotoKeyWarning();
            };
            IO12Changed += value => { };
            IO13Changed += value => { };
            IO14Changed += value => { };
            IO15Changed += value => { };

            Debugs.Get.MMI.Info("Events are subscribed.");
        }

        private void SubscribeEvents_RTPM()
        {
            #region RTPM
            RTPM.Get().RealSensor_ValueChanged += (s, i, v) => RtpmSensorChanged?.Invoke(this, i, v);

            RTPM.Get().SV_1stSoak_TMP_ValueChanged += (s, lcl, ucl) => RtpmRcp1stSoakTempValueChanged?.Invoke(this, lcl, ucl);
            RTPM.Get().SV_1stSoak_TIM_ValueChanged += (s, lcl, ucl) => RtpmRcp1stSoakTimeValueChanged?.Invoke(this, lcl, ucl);
            RTPM.Get().SV_1stSoak_SLP_ValueChanged += (s, lcl, ucl) => RtpmRcp1stSoakSlopeValueChanged?.Invoke(this, lcl, ucl);

            RTPM.Get().SV_2ndSoak_TMP_ValueChanged += (s, lcl, ucl) => RtpmRcp2ndSoakTempValueChanged?.Invoke(this, lcl, ucl);
            RTPM.Get().SV_2ndSoak_TIM_ValueChanged += (s, lcl, ucl) => RtpmRcp2ndSoakTimeValueChanged?.Invoke(this, lcl, ucl);
            RTPM.Get().SV_2ndSoak_SLP_ValueChanged += (s, lcl, ucl) => RtpmRcp2ndSoakSlopeValueChanged?.Invoke(this, lcl, ucl);

            RTPM.Get().SV_Cooling_TMP_ValueChanged += (s, lcl, ucl) => RtpmRcpCoolingTempValueChanged?.Invoke(this, lcl, ucl);
            RTPM.Get().SV_Cooling_TIM_ValueChanged += (s, lcl, ucl) => RtpmRcpCoolingTimeValueChanged?.Invoke(this, lcl, ucl);
            RTPM.Get().SV_Cooling_SLP_ValueChanged += (s, lcl, ucl) => RtpmRcpCoolingSlopeValueChanged?.Invoke(this, lcl, ucl);

            RTPM.Get().SV_Reflow1_TMP_ValueChanged += (s, lcl, ucl) => RtpmRcpPreHeatTempValueChanged?.Invoke(this, lcl, ucl);
            RTPM.Get().SV_Reflow1_TIM_ValueChanged += (s, lcl, ucl) => RtpmRcpPreHeatTimeValueChanged?.Invoke(this, lcl, ucl);

            RTPM.Get().SV_Reflow2_TMP_ValueChanged += (s, lcl, ucl) => RtpmRcpReflowTempValueChanged?.Invoke(this, lcl, ucl);
            RTPM.Get().SV_Reflow2_TIM_ValueChanged += (s, lcl, ucl) => RtpmRcpReflowTimeValueChanged?.Invoke(this, lcl, ucl);

            RTPM.Get().SV_PeakTmp_TMP_ValueChanged += (s, lcl, ucl) => RtpmRcpPeakTmpTempValueChanged?.Invoke(this, lcl, ucl);

            //

            RTPM.Get().CH_1stSoak_TIM_ValueChanged += (s, idx, val) => RtpmSvRising1TimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_1stSoak_PWI_ValueChanged += (s, idx, val) => RtpmSvRising1PwiValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_1stSoak_SLP_ValueChanged += (s, idx, val) => RtpmSvRising1SlopeValueChanged?.Invoke(this, idx, val);

            RTPM.Get().CH_2ndSoak_TIM_ValueChanged += (s, idx, val) => RtpmSvRising2TimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_2ndSoak_PWI_ValueChanged += (s, idx, val) => RtpmSvRising2PwiValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_2ndSoak_SLP_ValueChanged += (s, idx, val) => RtpmSvRising2SlopeValueChanged?.Invoke(this, idx, val);

            RTPM.Get().CH_Cooling_TIM_ValueChanged += (s, idx, val) => RtpmSvCoolingTimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_Cooling_PWI_ValueChanged += (s, idx, val) => RtpmSvCoolingPwiValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_Cooling_SLP_ValueChanged += (s, idx, val) => RtpmSvCoolingSlopeValueChanged?.Invoke(this, idx, val);

            RTPM.Get().CH_Reflow1_TIM_ValueChanged += (s, idx, val) => RtpmSvPreHeatTimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_Reflow1_PWI_ValueChanged += (s, idx, val) => RtpmSvPreHeatPwiValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_Reflow1_SLP_ValueChanged += (s, idx, val) => RtpmSvPreHeatSlopeValueChanged?.Invoke(this, idx, val);

            RTPM.Get().CH_Reflow2_TIM_ValueChanged += (s, idx, val) => RtpmSvReflowTimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_Reflow2_PWI_ValueChanged += (s, idx, val) => RtpmSvReflowPwiValueChanged?.Invoke(this, idx, val);

            RTPM.Get().CH_PeakTmp_TMP_ValueChanged += (s, idx, val) => RtpmSvPeakTmpTempValueChanged?.Invoke(this, idx, val);
            RTPM.Get().CH_PeakTmp_PWI_ValueChanged += (s, idx, val) => RtpmSvPeakTmpPwiValueChanged?.Invoke(this, idx, val);

            //

            RTPM.Get().TC_PreHeat_TIM_ValueChanged += (s, idx, val) => RtpmPvPreheat_TimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_PreHeat_PWI_ValueChanged += (s, idx, val) => RtpmPvPreheat_PwiValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_PreHeat_SLP_ValueChanged += (s, idx, val) => RtpmPvPreheat_SlopeValueChanged?.Invoke(this, idx, val);

            RTPM.Get().TC_RampUp_TIM_ValueChanged += (s, idx, val) => RtpmPvRampUp_TimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_RampUp_PWI_ValueChanged += (s, idx, val) => RtpmPvRampUp_PwiValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_RampUp_SLP_ValueChanged += (s, idx, val) => RtpmPvRampUp_SlopeValueChanged?.Invoke(this, idx, val);

            RTPM.Get().TC_Cooling_TIM_ValueChanged += (s, idx, val) => RtpmPvCooling_TimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_Cooling_PWI_ValueChanged += (s, idx, val) => RtpmPvCooling_PwiValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_Cooling_SLP_ValueChanged += (s, idx, val) => RtpmPvCooling_SlopeValueChanged?.Invoke(this, idx, val);

            RTPM.Get().TC_Soaking_TIM_ValueChanged += (s, idx, val) => RtpmPvSoaking_TimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_Soaking_PWI_ValueChanged += (s, idx, val) => RtpmPvSoaking_PwiValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_Soaking_SLP_ValueChanged += (s, idx, val) => RtpmPvSoaking_SlopeValueChanged?.Invoke(this, idx, val);

            RTPM.Get().TC_Reflow_TIM_ValueChanged += (s, idx, val) => RtpmPvReflow_TimeValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_Reflow_PWI_ValueChanged += (s, idx, val) => RtpmPvReflow_PwiValueChanged?.Invoke(this, idx, val);

            RTPM.Get().TC_PeakTmp_TMP_ValueChanged += (s, idx, val) => RtpmPvPeakTmp_TempValueChanged?.Invoke(this, idx, val);
            RTPM.Get().TC_PeakTmp_PWI_ValueChanged += (s, idx, val) => RtpmPvPeakTmp_PwiValueChanged?.Invoke(this, idx, val);
            #endregion
        }

        private void SubscribeEvents_PV()
        {
            PV.Get.StandbyChanged += (standby) =>
            {
                OnStandbyChanged(standby);
                if (PREF2.Get.EnabledFlashingUI && PV.Get.ReflowMode == TsmReference.REFLOW_MODE.AUTO && PV.Get.IsReflowStandby)
                {
                    _blink = true;
                }
            };

            PV.Get.ModeChanged += (mode) =>
            {
                OnRunModeChanged(mode);

                if (PREF2.Get.EnabledFlashingUI && PV.Get.ReflowMode == TsmReference.REFLOW_MODE.AUTO && PV.Get.IsReflowStandby)
                {
                    _blink = true;
                }
            };

            PV.Get.JobSelected += (jobFilePath) =>
            {
                OnJobFileSelected(jobFilePath);
                var fileName = Path.GetFileNameWithoutExtension(jobFilePath);
            };

            PV.Get.AlarmedChanged += (alarmed) => { OnEqAlarmedChanged(alarmed); };

            PV.Get.AirModeChanged += (e) => { AirModeChanged?.Invoke(this, e); };

            PV.Get.BmsUnitChanged += (unit) => { BmsUnitChanged?.Invoke(null, unit); };
            PV.Get.CvsUnitChanged += (unit) => { CvsUnitChanged?.Invoke(null, unit); };
            PV.Get.AirUnitChanged += (unit) => { AirUnitChanged?.Invoke(null, unit); };

            PV.Get.BmsNamesChanged += (id, name) => { BmsNameChanged?.Invoke(null, id, name); };
            PV.Get.CvsNamesChanged += (id, name) => { CvsNameChanged?.Invoke(null, id, name); };
            PV.Get.CvwNamesChanged += (id, name) => { CvwNameChanged?.Invoke(null, id, name); };

            PV.Get.HeatZoneCountChanged += (count) => { SV_HeatZoneCountChanged?.Invoke(this, count); };
            PV.Get.EntrZoneCountChanged += (count) => { SV_EntrZoneCountChanged?.Invoke(this, count); };
            PV.Get.CoolZoneCountChanged += (count) => { SV_CoolZoneCountChanged?.Invoke(this, count); };
            PV.Get.ExitZoneCountChanged += (count) => { SV_ExitZoneCountChanged?.Invoke(this, count); };

            PV.Get.SubFanTurnOffChanged += (e) => { SubCoolMotorOffChanged?.Invoke(null, e); };
            PV.Get.N2BlockingTimeChanged += (e) => { AirBlockingTimeChanged?.Invoke(null, e); };
            PV.Get.SmemaIntervalChanged += (e) => { SmemaDelayTimeChanged?.Invoke(null, e); };
            PV.Get.PcbStopCheckTimeChanged += (e) => { PcbStopCheckTimeChanged?.Invoke(null, e); };

            PV.Get.AirLowerLimitChanged += (v) => AirLclChanged?.Invoke(this, v);
            PV.Get.AirUpperLimitChanged += (v) => AirUclChanged?.Invoke(this, v);

            PV.Get.CvsLowerLimitChanged += (v) => CvsLclChanged?.Invoke(this, v);
            PV.Get.CvsUpperLimitChanged += (v) => CvsUclChanged?.Invoke(this, v);

            PV.Get.CvwLowerLimitChanged += (v) => CvwLclChanged?.Invoke(this, v);
            PV.Get.CvwUpperLimitChanged += (v) => CvwUclChanged?.Invoke(this, v);

            PV.Get.BmsLowerLimitChanged += (v) => BmsLclChanged?.Invoke(this, v);
            PV.Get.BmsUpperLimitChanged += (v) => BmsUclChanged?.Invoke(this, v);

            PV.Get.TmpSvChanged += (idx, pre, val) => TmpSvChanged?.Invoke(null, idx, pre, val);
            PV.Get.BmsSvChanged += (idx, pre, val) => BmsSvChanged?.Invoke(null, idx, pre, val);
            PV.Get.CvsSvChanged += (idx, pre, val) => CvsSvChanged?.Invoke(null, idx, pre, val);
            PV.Get.CvwSvChanged += (idx, pre, val) => CvwSvChanged?.Invoke(null, idx, pre, val);
            PV.Get.AirSvChanged += (pre, e) => AirSvChanged?.Invoke(null, pre, e);

            PV.Get.PsaFlowrateChanged += (v) =>
            {
                PsaFlowrateChanged?.Invoke(this, v);
            };
            PV.Get.TempErrorLowersChanged += (v) =>
            {
                TmpErrorLclChanged?.Invoke(this, v);
            };
            PV.Get.TempErrorUppersChanged += (v) =>
            {
                TmpErrorUclChanged?.Invoke(this, v);
            };
            PV.Get.TempWarningLowersChanged += (v) =>
            {
                TmpWarningLclChanged?.Invoke(this, v);
            };
            PV.Get.TempWarningUppersChanged += (v) =>
            {
                TmpWarningUclChanged?.Invoke(this, v);
            };

            PV.Get.Tmp_ValueChanged += (idx, pre, val) => TmpPvChanged?.Invoke(null, idx, pre, val);
            PV.Get.Bms_ValueChanged += (idx, pre, val) => BmsPvChanged?.Invoke(null, idx, pre, val);
            PV.Get.Cvs_ValueChanged += (idx, pre, val) => CvsPvChanged?.Invoke(null, idx, pre, val);
            PV.Get.Cvw_ValueChanged += (idx, pre, val) => CvwPvChanged?.Invoke(null, idx, pre, val);
            PV.Get.Air_ValueChanged += (pre, val) => AirPvChanged?.Invoke(null, pre, val);

            PV.Get.Lamp_StateChanged += (state) => { OnTowerLampChanged(state); };

            PV.Get.PcbIcntChanged += (cnt) =>
            {
                OnPcbIncountChanged(cnt);
                for (var i = 0; i < uiPcbMotionView?.Length; i++)
                {
                    OnPcbCntExistingInReflow(i, uiPcbMotionView[i].GetPcbCount());
                }
            };
            PV.Get.PcbOcntChanged += (cnt) =>
            {
                OnPcbOutcountChanged(cnt);
                for (var i = 0; i < uiPcbMotionView?.Length; i++)
                {
                    OnPcbCntExistingInReflow(i, uiPcbMotionView[i].GetPcbCount());
                }
            };

            PV.Get.AccFlowChanged += (pre, val) => { AccN2FluxChanged?.Invoke(null, pre, val); };
            PV.Get.CurFlowChanged += (pre, val) => { CurN2FluxChanged?.Invoke(null, pre, val); };
            PV.Get.AccPowerChanged += (pre, val) => { AccPowerChanged?.Invoke(null, pre, val); };
            PV.Get.CurPowerChanged += (pre, val) => { CurPowerChanged?.Invoke(null, pre, val); };

            PV.Get.SmemaBlockChanged += (lane, block) => OnSmemaBlockChanged(lane, block);

            PV.Get.HighTempAlarmChanged += (occurred) =>
            {
                if (_highTempAlarmTimer == null)
                {
                    _highTempAlarmTimer = new System.Timers.Timer(30000);
                    _highTempAlarmTimer.SynchronizingObject = this;
                    _highTempAlarmTimer.AutoReset = false;
                    _highTempAlarmTimer.Elapsed += (s1, e) =>
                    {
                        new NotifyHighTemp(this._plcPort, this._D43_AlarmOutput);
                    };
                }
                if (_plcPort?.IsInitialized == true && occurred)
                {
                    _highTempAlarmTimer.Enabled = true;
                }
                else
                {
                    _highTempAlarmTimer.Enabled = false;
                }
            };
            PV.Get.IsAirErrorChanged += (s, e) =>
            {
                if (ShouldApplyPsaSettingOnRunMode())
                {
                    WritePLC_PSASettings();
                }
            };

            PV.Get.N2PressureChanged += (val) =>
            {
                N2PressureChanged?.Invoke(null, val);
            };

            PV.Get.FlowRatePvChanged += (isFront, val) =>
            {
                FlowRatePvChanged?.Invoke(null, isFront, val);
            };
            PV.Get.O2AnalyzerSolValveStateChanged += (val) =>
            {
                O2AnalyzerSolValveStateChanged?.Invoke(null, val);
            };
        }

        private void UnsubscribeEvents()
        {
            TEVENT.Unsubscribe(ref GlobalLanguageChanged);

            TEVENT.Unsubscribe(ref RunModeChanged);
            TEVENT.Unsubscribe(ref LampStateChanged);
            TEVENT.Unsubscribe(ref OperationTimeChanged);
            TEVENT.Unsubscribe(ref AlarmedChanged);

            TEVENT.Unsubscribe(ref AlarmStateChanged);
            TEVENT.Unsubscribe(ref AlarmEnabledSettingChanged);
            TEVENT.Unsubscribe(ref AlarmBuzzerSwitched);
            TEVENT.Unsubscribe(ref AlarmLevelSettingChanged);
            TEVENT.Unsubscribe(ref AlarmTitleSettingChanged);
            TEVENT.Unsubscribe(ref AlarmLampSettingChanged);

            TEVENT.Unsubscribe(ref BmsUnitChanged);
            TEVENT.Unsubscribe(ref CvsUnitChanged);
            TEVENT.Unsubscribe(ref CvwUnitChanged);
            TEVENT.Unsubscribe(ref AirUnitChanged);

            TEVENT.Unsubscribe(ref BmsNameChanged);
            TEVENT.Unsubscribe(ref CvsNameChanged);
            TEVENT.Unsubscribe(ref CvwNameChanged);

            TEVENT.Unsubscribe(ref SV_EntrZoneCountChanged);
            TEVENT.Unsubscribe(ref SV_HeatZoneCountChanged);
            TEVENT.Unsubscribe(ref SV_CoolZoneCountChanged);
            TEVENT.Unsubscribe(ref SV_ExitZoneCountChanged);


            TEVENT.Unsubscribe(ref TmpSvChanged);
            TEVENT.Unsubscribe(ref BmsSvChanged);
            TEVENT.Unsubscribe(ref CvsSvChanged);
            TEVENT.Unsubscribe(ref CvwSvChanged);
            TEVENT.Unsubscribe(ref AirSvChanged);

            TEVENT.Unsubscribe(ref AirModeChanged);

            TEVENT.Unsubscribe(ref AirBlockingTimeChanged);
            TEVENT.Unsubscribe(ref SmemaDelayTimeChanged);
            TEVENT.Unsubscribe(ref PcbStopCheckTimeChanged);
            TEVENT.Unsubscribe(ref SubCoolMotorOffChanged);

            TEVENT.Unsubscribe(ref AirLclChanged);
            TEVENT.Unsubscribe(ref AirUclChanged);
            TEVENT.Unsubscribe(ref CvsLclChanged);
            TEVENT.Unsubscribe(ref CvsUclChanged);
            TEVENT.Unsubscribe(ref CvwLclChanged);
            TEVENT.Unsubscribe(ref CvwUclChanged);
            TEVENT.Unsubscribe(ref BmsLclChanged);
            TEVENT.Unsubscribe(ref BmsUclChanged);


            TEVENT.Unsubscribe(ref JobFileSelected);
            TEVENT.Unsubscribe(ref JobFileCreated);
            TEVENT.Unsubscribe(ref JobFileDeleted);
            TEVENT.Unsubscribe(ref JobFileRevised);
            TEVENT.Unsubscribe(ref JobFileChangedByComm);
            TEVENT.Unsubscribe(ref JobListChanged);

            TEVENT.Unsubscribe(ref PcbCntExistingInReflow);
            TEVENT.Unsubscribe(ref PcbIncountChanged);
            TEVENT.Unsubscribe(ref PcbOutcountChanged);
            TEVENT.Unsubscribe(ref PcbExists);
            TEVENT.Unsubscribe(ref PcbBarcodeRead);
            //TEVENT.Unsubscribe( ref PV_PCB_Input );
            //TEVENT.Unsubscribe( ref PV_PCB_Output );

            TEVENT.Unsubscribe(ref HanwhaTechwin_EqStateStateChanged);
            TEVENT.Unsubscribe(ref LoginStateChanged);
            TEVENT.Unsubscribe(ref TmpPvChanged);
            TEVENT.Unsubscribe(ref BmsPvChanged);
            TEVENT.Unsubscribe(ref CvsPvChanged);
            TEVENT.Unsubscribe(ref CvwPvChanged);
            TEVENT.Unsubscribe(ref AirPvChanged);
            TEVENT.Unsubscribe(ref AccN2FluxChanged);
            TEVENT.Unsubscribe(ref CurN2FluxChanged);
            TEVENT.Unsubscribe(ref AccPowerChanged);
            TEVENT.Unsubscribe(ref CurPowerChanged);

            TEVENT.Unsubscribe(ref RtpmSensorChanged);

            #region SV Events
            TEVENT.Unsubscribe(ref RtpmRcp1stSoakTempValueChanged);
            TEVENT.Unsubscribe(ref RtpmRcp1stSoakSlopeValueChanged);
            TEVENT.Unsubscribe(ref RtpmRcp1stSoakTimeValueChanged);

            TEVENT.Unsubscribe(ref RtpmRcp2ndSoakTempValueChanged);
            TEVENT.Unsubscribe(ref RtpmRcp2ndSoakSlopeValueChanged);
            TEVENT.Unsubscribe(ref RtpmRcp2ndSoakTimeValueChanged);

            TEVENT.Unsubscribe(ref RtpmRcpCoolingTempValueChanged);
            TEVENT.Unsubscribe(ref RtpmRcpCoolingSlopeValueChanged);
            TEVENT.Unsubscribe(ref RtpmRcpCoolingTimeValueChanged);

            TEVENT.Unsubscribe(ref RtpmRcpPreHeatTempValueChanged);
            TEVENT.Unsubscribe(ref RtpmRcpPreHeatTimeValueChanged);

            TEVENT.Unsubscribe(ref RtpmRcpReflowTempValueChanged);
            TEVENT.Unsubscribe(ref RtpmRcpReflowTimeValueChanged);

            TEVENT.Unsubscribe(ref RtpmRcpPeakTmpTempValueChanged);
            #endregion

            #region CH Events
            TEVENT.Unsubscribe(ref RtpmSvRising1TimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvRising1PwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvRising1SlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmSvRising2TimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvRising2PwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvRising2SlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmSvCoolingTimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvCoolingPwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvCoolingSlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmSvPreHeatTimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvPreHeatPwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvPreHeatSlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmSvReflowTimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvReflowPwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvReflowSlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmSvPeakTmpTempValueChanged);
            TEVENT.Unsubscribe(ref RtpmSvPeakTmpPwiValueChanged);
            #endregion

            #region TC Events
            TEVENT.Unsubscribe(ref RtpmPvPreheat_TimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvPreheat_PwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvPreheat_SlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmPvRampUp_TimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvRampUp_PwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvRampUp_SlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmPvCooling_TimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvCooling_PwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvCooling_SlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmPvSoaking_TimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvSoaking_PwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvSoaking_SlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmPvReflow_TimeValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvReflow_PwiValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvReflow_SlopeValueChanged);

            TEVENT.Unsubscribe(ref RtpmPvPeakTmp_TempValueChanged);
            TEVENT.Unsubscribe(ref RtpmPvPeakTmp_PwiValueChanged);
            #endregion

            TEVENT.Unsubscribe(ref RppmPvChanged);

            TEVENT.Unsubscribe(ref RtsmRecipeChanged);
            TEVENT.Unsubscribe(ref RtsmSvChanged);
            TEVENT.Unsubscribe(ref RtsmPvChanged);

            // NEW - 170915
            TEVENT.Unsubscribe(ref StandbyChanged);

            TEVENT.Unsubscribe(ref BarcodeTriggerChanged);

            TEVENT.Unsubscribe(ref SmemaBlockChanged);
            TEVENT.Unsubscribe(ref SmemaFwdMachineActivated);
            TEVENT.Unsubscribe(ref SmemaBwdMachineActivated);

            TEVENT.Unsubscribe(ref BarcodeSystemTypeChanged);

            TEVENT.Unsubscribe(ref PcbLoaded);
            TEVENT.Unsubscribe(ref PcbUnloaded);

            TEVENT.Unsubscribe(ref RtpmClosed);

            TEVENT.Unsubscribe(ref AutoRunButtonClicked);
            TEVENT.Unsubscribe(ref ManualRunButtonClicked);
            TEVENT.Unsubscribe(ref ManualStopButtonClicked);
            TEVENT.Unsubscribe(ref AutoStopButtonClicked);
            TEVENT.Unsubscribe(ref CleanButtonClicked);
            TEVENT.Unsubscribe(ref AlarmResetButtonClicked);
            TEVENT.Unsubscribe(ref BuzzerOffButtonClicked);
            TEVENT.Unsubscribe(ref PcbRemoveButtonClicked);

            TEVENT.Unsubscribe(ref PsaFlowrateChanged);

            TEVENT.Unsubscribe(ref TmpErrorUclChanged);
            TEVENT.Unsubscribe(ref TmpErrorLclChanged);
            TEVENT.Unsubscribe(ref TmpWarningUclChanged);
            TEVENT.Unsubscribe(ref TmpWarningLclChanged);

            TEVENT.Unsubscribe(ref MmiInitialized);
            TEVENT.Unsubscribe(ref MmiDisposing);
            TEVENT.Unsubscribe(ref ChangeJobCompleted);
            TEVENT.Unsubscribe(ref RpmsPvChanged);

            ACTION.Unsubscribe(ref IO00Changed);
            ACTION.Unsubscribe(ref IO01Changed);
            ACTION.Unsubscribe(ref IO02Changed);
            ACTION.Unsubscribe(ref IO03Changed);
            ACTION.Unsubscribe(ref IO04Changed);
            ACTION.Unsubscribe(ref IO05Changed);
            ACTION.Unsubscribe(ref IO06Changed);
            ACTION.Unsubscribe(ref IO07Changed);
            ACTION.Unsubscribe(ref IO08Changed);
            ACTION.Unsubscribe(ref IO09Changed);
            ACTION.Unsubscribe(ref IO10Changed);
            ACTION.Unsubscribe(ref IO11Changed);
            ACTION.Unsubscribe(ref IO12Changed);
            ACTION.Unsubscribe(ref IO13Changed);
            ACTION.Unsubscribe(ref IO14Changed);
            ACTION.Unsubscribe(ref IO15Changed);
        }

        public void SetGemLampColor()
        {
            if (gem != null && gem.m_bConnected && PREF.Get().SetSecsGemType == 2)
            {
                int color = 0;
                if (CtrLampView != null)
                {
                    color = CtrLampView.LightColor;
                }
                bool change = false;
                bool isBlink = false;
                if (!(PV.Get.IsTempStabilized && PV.Get.IsReflowStandby))
                {
                    if (_runState == RUN_AUTO || _runState == RUN_AUTOSTOP)
                    {
                        isBlink = true;
                    }
                }

                int ret = 0;
                if (REF.IsOn(color, LAMP_Y))
                {
                    ret++;
                    if (isBlink)
                    {
                        ret++;
                    }
                }
                change = change | gem.SetCurrentStatusValue((int)REF.GEM_SVID.Lamp_YELLOW, ret.ToString());
                ret = 0;
                if (REF.IsOn(color, LAMP_G))
                {
                    ret++;
                    if (isBlink)
                    {
                        ret++;
                    }
                }
                change = change | gem.SetCurrentStatusValue((int)REF.GEM_SVID.Lamp_GREEN, ret.ToString());

                ret = 0;
                if (REF.IsOn(color, LAMP_R))
                {
                    ret++;
                    if (isBlink)
                    {
                        ret++;
                    }
                }
                change = change | gem.SetCurrentStatusValue((int)REF.GEM_SVID.Lamp_RED, ret.ToString());
                if (change)
                {
                    gem.SendTowerLampStateChange();
                }
            }
        }

        public void SaveGemLogParameterChanged()
        {
            if (gem != null && gem.m_bConnected)
            {
                gem.saveLogParameterChanged = true;
            }
        }

        public void GEM_SendS6F11_ParamChanged(Hashtable ht, string recipename)
        {
            if (gem != null && gem.m_bConnected)
            {
                gem.SendS6F11_ParamChanged(ht, true, recipename);
            }
        }

        public static void ShowDialog_Help(int page)
        {
            string cmd = "mk:@MSITStore:" + Path.GetDirectoryName(Application.ExecutablePath) + "\\TSM_Reflow.chm::/로그인로그아웃.htm";
            if (page == 1)
            {//파일
                cmd = "mk:@MSITStore:" + Path.GetDirectoryName(Application.ExecutablePath) + "\\TSM_Reflow.chm::/파일.htm";
            }
            else if (page == 2)
            {//운전
                cmd = "mk:@MSITStore:" + Path.GetDirectoryName(Application.ExecutablePath) + "\\TSM_Reflow.chm::/운전.htm";
            }
            else if (page == 3)
            {//설정
                cmd = "mk:@MSITStore:" + Path.GetDirectoryName(Application.ExecutablePath) + "\\TSM_Reflow.chm::/설정.htm";
            }
            else if (page == 4)
            {//운전부분
                cmd = "mk:@MSITStore:" + Path.GetDirectoryName(Application.ExecutablePath) + "\\TSM_Reflow.chm::/운전부분.htm";
            }
            else if (page == 5)
            {//환경설정
                cmd = "mk:@MSITStore:" + Path.GetDirectoryName(Application.ExecutablePath) + "\\TSM_Reflow.chm::/환경설정.htm";
            }
            else if (page == 6)
            {//정보저장
                cmd = "mk:@MSITStore:" + Path.GetDirectoryName(Application.ExecutablePath) + "\\TSM_Reflow.chm::/정보저장.htm";
            }
            else if (page == 7)
            {//알람리스트
                cmd = "mk:@MSITStore:C:\\work\\subproject\\TSM\\Release\\TSM_Reflow.chm::/알람리스트.htm";
            }
            //string path = "mk:@MSITStore:" + Path.GetDirectoryName(Application.ExecutablePath) + "\\Release\\TSM_Reflow.chm::/" + p + ".htm";
            System.Diagnostics.Process.Start("hh.exe", cmd);
        }

        public void SSMC_WriteLog_Debug(string logs)
        {
            string filename = GetSSMCDebuggingFileName(DateTime.Today.ToString("yyyyMMdd") + "_Debug.txt");
            try
            {
                using (var st = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                {
                    using (var writer = new StreamWriter(st, Encoding.Default))
                    {
                        writer.Write(DateTime.Now.ToString("yyyy.MM.dd_HH:mm:ss") + "\t" + logs + "\r\n");
                    }
                }

            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        public void UpdateJobFilePath(string jobFilePath = null)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateJobFilePath(jobFilePath)));
            }
            else
            {
                if (!string.IsNullOrEmpty(jobFilePath))
                {
                    PREF.Get().SetCurrentJobFileName = jobFilePath;
                    PREF.Set();
                }

                SetDefaultJobName();

                uiMainMidTop_Tbx_FileName.Text = Path.GetFileName(PREF.Get().SetCurrentJobFileName);
                uiMainMidTop_Tbx_FilePath.Text = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
                uiMainTop_Btn_JobName.Text = Path.GetFileNameWithoutExtension(PREF.Get().SetCurrentJobFileName);

                SetJobNameInNavigator(uiMainTop_Btn_JobName.Text);
                SetJobNameInGem(uiMainTop_Btn_JobName.Text);
                SetJobNameInBarcodeSystem(uiMainTop_Btn_JobName.Text);
            }
        }

        private void SetJobNameInBarcodeSystem(string jobName)
        {
            if (string.IsNullOrEmpty(JobName))
                return;

            if (_plcPort == null)
                return;

            var hexName = string.Empty;

            hexName = GetHexaCurrentJobName();

            if (!string.IsNullOrEmpty(hexName))
                _plcPort?.Write(DM.D5500_SV_JOB_NAME, hexName);
        }

        private void SetJobNameInGem(string jobFileNameWithoutExtension)
        {
            if (gem?.m_bConnected ?? false)
            {
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.PPID, jobFileNameWithoutExtension);
            }
        }

        private void SetJobNameInNavigator(string jobFileNameWithoutExtension)
        {
            if (broadcastSocket != null)
            {
                broadcastSocket.SetCurrentJobName = jobFileNameWithoutExtension;
            }
        }

        public string ToHex(string asciiString)
        {
            if (asciiString.Length > 30)
            {
                asciiString = asciiString.Substring(0, 30);
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < asciiString.Length; i++)
            {
                sb.Append(((int)asciiString[i]).ToString("X2"));
            }
            for (int i = asciiString.Length; i < 30; i++)
            {
                sb.Append("00");
            }

            return sb.ToString();
        }

        public bool DeleteAllRecipe(string dir)
        {
            bool b = true;
            string[] fileArrays = Directory.GetFiles(dir, "*" + REF.JOB_FILE_EXTENSION);
            if (fileArrays != null && fileArrays.Length >= 0)
            {
                foreach (string name in fileArrays)
                {
                    //Console.WriteLine("DeleteFile : " + name);
                    if (System.IO.File.Exists(name))
                    {
                        try
                        {
                            System.IO.File.Delete(name);
                        }
                        catch (Exception ex)
                        {
                            Debugs.Get.MMI.Error(ex);
                            return false;
                        }
                    }
                    b = b & !System.IO.File.Exists(name);
                }
            }
            return b;
        }

        public bool AddHostPcbName(string barcode)
        {
            if (_LatestPCB != null && string.IsNullOrEmpty(_LatestPCB.PcbInfo.Barcode))
            {
                _LatestPCB.PcbInfo.Barcode = barcode;

                uiMain_Tooptips.SetToolTip(_LatestPCB, barcode);
                uiMain_Tooptips.ShowAlways = true;

                return true;
            }

            return false;
        }

        public static ImageType getImageType(int i)
        {
            if (i == 0)
                return ImageType.TYPE1;
            else if (i == 1)
                return ImageType.TYPE2;
            else if (i == 2)
                return ImageType.TYPE3;
            else if (i == 3)
                return ImageType.TYPE4;
            else if (i == 4)
                return ImageType.TYPE5;
            else if (i == 5)
                return ImageType.TYPE6;
            else if (i == 6)
                return ImageType.TYPE7;
            else if (i == 7)
                return ImageType.TYPE8;

            return ImageType.TYPE2;
        }

        public void AutoSaveSettings()
        {
            using (var dlg = new RecipeForm(this, RecipeForm.MODE_SETTING_CHANGE))
            {
                dlg.RcpRevised += OnJobFileRevised;
                dlg.EditRecipe(PREF.Get().SetCurrentJobFileName);
            }
        }

        protected void uiHeatGauges_ChangedSV(object s, int index, int value)
        {
            //if( index < 18 && _FDC2 != null )
            //{
            //    _FDC2.SVs[index] = value;
            //}
        }

        protected void uiHeatGauges_ChangedPV(object s, int index, int value)
        {
            //if( index < 18 && _FDC2 != null )
            //{
            //    _FDC2.PVs[index] = value;
            //}
        }

        protected void uiFrontGauge_ChangedSV(object s, int index, int value)
        {
            //if (index > 8) return;
            //_sbj_sse_fdc2.SVs[index] = value;
        }

        protected void uiFrontGauge_ChangedPV(object s, int index, int value)
        {
            //if (index > 8) return;
            //_sbj_sse_fdc2.PVs[index] = value;
        }

        protected void uiCoolGauges_ChangedSV(object s, int index, int value)
        {
            //if (index > 8) return;
            //_sbj_sse_fdc2.SVs[index] = value;
        }

        protected void uiCoolGauges_ChangedPV(object s, int index, int value)
        {
            //if (index > 8) return;
            //_sbj_sse_fdc2.PVs[index] = value;
        }

        private void uiHeatLabels_Init(bool isTop, int i)
        {
            uiHeatTitles[i] = new Label
            {
                Text = (i / 2 + 1) + (isTop ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName),
                ForeColor = Color.Black,
                Font = new Font("맑은 고딕", (GaugeHeatZone[i].Width + 10) * 0.11f, FontStyle.Bold, GraphicsUnit.Point, ((byte)(129))),
                TextAlign = ContentAlignment.MiddleCenter,
            };

            if (isTop)
            {
                uiTopHeaterMonitorPanel.Controls.Add(uiHeatTitles[i]);
            }
            else
            {
                uiBotHeaterMonitorPanel.Controls.Add(uiHeatTitles[i]);
            }

            AddHeatLblRPMS(i, isTop);
            AddHeatLblHoMonitors(i, isTop);
        }

        private void uiFrontLabel_Init()
        {
            uiFrontTitle = new Label
            {
                Visible = !PREF.Get().Options_HideEntranceZone,
                Text = PREF.Get().SetZoneFrontName,
                Name = "labelInputZone",
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            pnlPageDisplay1.Controls.Add(uiFrontTitle);

            AddEntryLblHoMonitors();
        }

        private void uiCoolLabels_Init(int i)
        {
            uiCoolTitles[i] = new Label
            {
                Text = (i + 1) + PREF.Get().SetZoneCoolName,
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            uiTopHeaterMonitorPanel.Controls.Add(uiCoolTitles[i]);

            AddCoolLblRPMS(i);
            AddCoolLblHoMonitors(i);
        }

        private void InitializeGauge_HeatZone(bool isTop, ImageType type, int i)
        {
            GaugeHeatZone[i] = new Thermometer(i);
            GaugeHeatZone[i].SV = SV_TMP[PREF.Get().SetTopTempControlModel ? i / 2 : i];
            GaugeHeatZone[i].Maximum = PREF.Get().SetTempMax;
            GaugeHeatZone[i].StartColor = PREF.Get().SetHeatingGraphColor;
            GaugeHeatZone[i].EndColor = PREF.Get().SetHeatingGraphColor;
            GaugeHeatZone[i].ImageType = type;
            GaugeHeatZone[i].SetDrawImage = type != ImageType.TYPE8;

            GaugeHeatZone[i].Above430Celsius += UICoolGauges_Above350Celsius;
            GaugeHeatZone[i].ChangedSV += uiHeatGauges_ChangedSV;
            GaugeHeatZone[i].ChangedPV += uiHeatGauges_ChangedPV;


            if (PREF.Get().useEachTmpAlarm)
            {
                GaugeHeatZone[i].SetErrorUpperLimit = RD2300_TmpErrUcl[i];
                GaugeHeatZone[i].SetErrorLowerLimit = RD2400_TmpErrLcl[i];
                GaugeHeatZone[i].SetAlarmUpperLimit = RD2350_TmpWrnUcl[i];
                GaugeHeatZone[i].SetAlarmLowerLimit = RD2450_TmpWrnLcl[i];
            }
            else
            {
                GaugeHeatZone[i].SetErrorLowerLimit = _tmpLimits[1];
                GaugeHeatZone[i].SetErrorUpperLimit = _tmpLimits[0];
                GaugeHeatZone[i].SetAlarmLowerLimit = _tmpWarnings[0];
                GaugeHeatZone[i].SetAlarmUpperLimit = _tmpWarnings[1];
            }

            if (isTop)
            {
                uiTopHeaterMonitorPanel.Controls.Add(GaugeHeatZone[i]);
            }
            else
            {
                uiBotHeaterMonitorPanel.Controls.Add(GaugeHeatZone[i]);
            }
        }

        private void InitializeGauge_EntryZone(ImageType type)
        {
            GaugeEntryZone = new Thermometer(PREF.Get().IdxEntryZone);

            GaugeEntryZone.Visible = !PREF.Get().Options_HideEntranceZone;
            GaugeEntryZone.SensorExists = PREF.Get().SetFrontZoneUse;
            GaugeEntryZone.SV = PREF.Get().SetFrontZoneUse ? SV_TMP[PREF.Get().IdxEntryZone] : 0;
            GaugeEntryZone.Maximum = PREF.Get().SetTempMax;

            GaugeEntryZone.Above430Celsius += UICoolGauges_Above350Celsius;
            GaugeEntryZone.ChangedSV += uiFrontGauge_ChangedSV;
            GaugeEntryZone.ChangedPV += uiFrontGauge_ChangedPV;

            if (PREF.Get().useEachTmpAlarm && PREF.Get().SetFrontZoneUse)
            {
                int frontIdx = PREF.Get().IdxEntryZone;
                GaugeEntryZone.SetErrorUpperLimit = RD2300_TmpErrUcl[frontIdx];
                GaugeEntryZone.SetErrorLowerLimit = RD2400_TmpErrLcl[frontIdx];
                GaugeEntryZone.SetAlarmUpperLimit = RD2350_TmpWrnUcl[frontIdx];
                GaugeEntryZone.SetAlarmLowerLimit = RD2450_TmpWrnLcl[frontIdx];
            }
            else
            {
                GaugeEntryZone.SetErrorLowerLimit = _tmpLimits[1];
                GaugeEntryZone.SetErrorUpperLimit = _tmpLimits[0];
                GaugeEntryZone.SetAlarmLowerLimit = _tmpWarnings[0];
                GaugeEntryZone.SetAlarmUpperLimit = _tmpWarnings[1];
            }

            GaugeEntryZone.StartColor = PREF.Get().SetFrontGraphColor;
            GaugeEntryZone.EndColor = PREF.Get().SetFrontGraphColor;

            GaugeEntryZone.ImageType = type;
            GaugeEntryZone.SetDrawImage = type != ImageType.TYPE8;

            pnlPageDisplay1.Controls.Add(GaugeEntryZone);
        }

        private void InitializeGauge_CoolZone(ImageType type, int i)
        {
            GaugeCoolZone[i] = new Thermometer(PREF.Get().IdxCoolZone + i);
            if (PREF.Get().Options_OnlyUse1stCoolZone)
            {
                if (i == 0)
                    GaugeCoolZone[i].SensorExists = true;
                else
                    GaugeCoolZone[i].SensorExists = false;
            }
            else
            {
                GaugeCoolZone[i].SensorExists = PREF.Get().SetCoolZoneUse;
            }
            GaugeCoolZone[i].HidePresentValue = PREF.Get().Options_HideCoolZone;
            GaugeCoolZone[i].SV = PREF.Get().SetCoolZoneUse ? SV_TMP[PREF.Get().IdxCoolZone + i] : 0;
            GaugeCoolZone[i].Maximum = PREF.Get().SetTempMax;
            GaugeCoolZone[i].StartColor = PREF.Get().SetCoolGraphColor;
            GaugeCoolZone[i].EndColor = PREF.Get().SetCoolGraphColor;
            GaugeCoolZone[i].ImageType = type;
            GaugeCoolZone[i].SetDrawImage = type != ImageType.TYPE8;

            GaugeCoolZone[i].Above430Celsius += UICoolGauges_Above350Celsius;
            GaugeCoolZone[i].ChangedSV += uiCoolGauges_ChangedSV;
            GaugeCoolZone[i].ChangedPV += uiCoolGauges_ChangedPV;

            //Ver.6.4.6.0
            if (PREF.Get().useEachTmpAlarm && PREF.Get().SetCoolZoneUse)
            {
                int idx = PREF.Get().IdxCoolZone;

                GaugeCoolZone[i].SetErrorUpperLimit = RD2300_TmpErrUcl[i + idx];
                GaugeCoolZone[i].SetErrorLowerLimit = RD2400_TmpErrLcl[i + idx];
                GaugeCoolZone[i].SetAlarmUpperLimit = RD2350_TmpWrnUcl[i + idx];
                GaugeCoolZone[i].SetAlarmLowerLimit = RD2450_TmpWrnLcl[i + idx];

            }
            else
            {
                GaugeCoolZone[i].SetErrorLowerLimit = _tmpLimits[1];
                GaugeCoolZone[i].SetErrorUpperLimit = _tmpLimits[0];
                GaugeCoolZone[i].SetAlarmLowerLimit = _tmpWarnings[0];
                GaugeCoolZone[i].SetAlarmUpperLimit = _tmpWarnings[1];
            }

            uiTopHeaterMonitorPanel.Controls.Add(GaugeCoolZone[i]);
        }

        private static void UICoolGauges_Above350Celsius(object s, int id, bool alarmOccurred)
        {
            PV.Get.SetHighTempAlarm(id, alarmOccurred);
        }

        private void UpdateSubWinSize()
        {
            Size screen = Screen.PrimaryScreen.WorkingArea.Size;
            SubWindowSizeWidth = screen.Width - MainWindowSizeWidth;
            SubWindowSizeHeight = screen.Height / 2;
        }

        private void UpdateMainWinSize()
        {
            Size screen = Screen.PrimaryScreen.WorkingArea.Size;
            MainWindowSizeWidth = (int)(0.75m * screen.Width + 0.5m);
            MainWindowSizeHeight = screen.Height;
            if (MainWindowSizeWidth < 1024)
            {
                MainWindowSizeWidth = 1024;
            }
        }

        private void ShowConsoleWindow(bool isHide)
        {
            var handle = GetConsoleWindow();
            if (isHide)
            {
                ShowWindow(handle, SW_HIDE);
            }
            else
            {
                ShowWindow(handle, SW_SHOW);
            }
        }

        private void InvisibleCoolSv(bool isCoolSvInvisible)
        {
            for (int idx = 0; idx < GaugeCoolZone?.Length; idx++)
            {
                GaugeCoolZone[idx].HideSettingValue = isCoolSvInvisible;
            }
        }

        private void InitializeShortcutKey()
        {
            uiBtn_HotKeys[0] = BtnChangeAuto;
            uiBtn_HotKeys[1] = BtnChangeAutoStop;
            uiBtn_HotKeys[2] = BtnChangeManual;
            uiBtn_HotKeys[3] = uiMainBot_Btn_Clean;
            uiBtn_HotKeys[4] = uiMainBot_Btn_ResetAlarm;
            uiBtn_HotKeys[5] = uiMainBot_Btn_ResetBuzzer;
            uiBtn_HotKeys[6] = BtnDeletePCBIcon;
            uiBtn_HotKeys[7] = BtnResetPCBCount;
            uiBtn_HotKeys[8] = BtnExitProgram;

            for (int i = 0; i < uiBtn_HotKeys.Length; i++)
            {
                uiBtn_HotKeys[i].Enabled = false;
            }
        }

        private void InitializeLampPanel()
        {
            CtrLampView = new LampMonitor();

            CtrLampView.ValueChanged += CtrLampView_ValueChanged;
            CtrLampView.LampChanged += CtrLampView_LampChanged;

            pnlPageDisplay1.Controls.Add(CtrLampView);
        }

        private void CtrLampView_LampChanged(object s, LampMonitor.LAMP lampState)
        {
            PV.Get.Lamp = (TOWER_LAMP)lampState;
        }

        private void InitializeVariables()
        {
            plcReadingBarcode = new string[] { "", "", "", "" };
            _LatestBarcodeInfos = new string[] { "", "", "", "" };
            _productLogCount = null;

            ShouldTcCalibrationStop = false;
            ShouldNcCalibrationStop = false;

            _runState = RUN_NA;

            _d35 = 0x0000;
            D36_Switch = 0x0000;
            D37_Switch = 0x0000; // 1zone ~ 8zone
            D38_Switch = 0x0000; // 9zone ~ 16zone
            //D39_Switch = 0x0000; // setup dialog
            D41_Switch = 0x0000;
            _d42 = 0x0000; //machine setting(check)
            _D43_AlarmOutput = 0x0000;
            _D44_AlarmOutput = 0x0000;
            _temperatureLimitAlarmsSuppressed = false;
            _temperatureStabilizationReleaseRequired = false;
            _temperatureLimitAlarmResetPending = false;
            _MotorStopError = false;
            _ScannerErrorAll = false;
            _ScannerError_01 = false;
            _ScannerError_02 = false;
            _ScannerError_03 = false;
            _D48_MaintenanceSwitch = 0x0000;

            LubricationSettingTime = 0x0000;

            _conveyorLength = 0x0000;

            _heaterStopTimeAfterPcbDrop = 0x0000;

            _heaterStopTimeAfterTmpErr = 0x0000;

            //conveyorWidthOffset = 0x0000;

            weekDayOn = 0x0000;

            weekOnTimes = new int[] { 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000 };

            AirLimits = new float[] { 0x0000, 0x0000 };

            InvertLimits = new int[] { 0x0000, 0x0000 };

            ConveyorSpeedLimits = new float[] { 0f, 0f };

            _D234_PSASwingTimes = new int[] { 0, 0, 0, 0, 0 };

            //_D239PSAValveVoltage = 0;

            Maintenance.Get.RemainingTimes = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

            Maintenance.Get.SettingTimes = new int[] { 15, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

            PV.Get.D260SmemaInterval = 0;

            PV.Get.D261N2BlockingTime = 0;

            //_PSAppmVoltageOld = 0; // 1600 -> 4V, 40 -> 1V, 4 -> 0.1V

            //_D263_PSAO2LevelAverage = 0;

            //_last6Data_O2Ppm_PSA.Clear();

            PV.Get.D286PcbStopErrorCheckTime = 0;

            PV.Get.D1300PcbDropErrorDelayTime = 0;

            IsHeaterRun = false;

            SV_TMP = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

            //BMS_SV = new int[] { 0, 0, 0, 0, 0 };

            //CVS_SV = new float[] { 0f, 0f };

            //CVW_SV = new float[] { 0f, 0f };

            _AlarmTowerLampState = -1;

            uiEntireGuages?.Clear();

            uiMainToolStrip.Enabled = false;

            uiMainMenuStrip.Enabled = false;

            InitializeShortcutKey();

            InitializeCleanValues();

            uiProgressBar.Value = 0;
            uiProgressBar.Visible = true;

            uiMainBot_SecsGemStatusBar.Visible = false;

            _LatestPCB = null;

            BtnShowPSA.Visible = false;

            uiMainMenuStrip.CanOverflow = true;

            uiMainToolStrip.CanOverflow = true;

            _isModeChanging = true;

            _isBypassChanging = true;

            D1006Value_QuickCharge = 0;
            IsN2PvSpecOut = true;
        }

        private void InitializeCleanValues()
        {
            _Adrs_PreCleanMode.Clear();
            _vals_PreCleanMode.Clear();
            _coolBlowerHz_PreCleanMode = -1;
        }

        private void UpdateUI_SerialPortIntialized()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(UpdateUI_SerialPortIntialized));
                return;
            }

            if (!uiMainToolStrip.Enabled)
            {
                uiMainToolStrip.Enabled = true;
                uiMainMenuStrip.Enabled = true;

                #region v6.4.5.1 - Jungnam Electronics.
                if (PREF.Get().DisableBuzzer)
                {
                    DisableUiBtn_ClearBuzzer();
                }
                else
                {
                    EnableUiBtn_ClearBuzzer();
                }
                #endregion

                //buzzerClearButton.Enabled = true;
                uiMainBot_Btn_ResetAlarm.Enabled = true;

                uiProgressBar.Visible = false;

                uiMainBot_SecsGemStatusBar.Visible = PREF.Get().UseLegacySecsGem;
            }
        }

        private void UpdateTempStateDisplay()
        {
            if (_runState == RUN_MANUAL || _runState == RUN_AUTO)
            {
                btnTempState.Visible = true;

                if (PV.Get.IsTempStabilized)
                {
                    //온도안정화
                    btnTempState.Image = global::TSM_Reflow.Properties.Resources.tempphase;
                    btnTempState.ToolTipText = Langs.TEMPERATURE_STABILIZATION;
                    if (!_IsMessageNotifieds[1])
                    {
                        Notice(Langs.MESSAGE_TEMPERATURE_STABILIZATION_HAS_BEEN_COMPLETED);
                        _IsMessageNotifieds[1] = true;
                    }
                    _IsMessageNotifieds[0] = false;
                }
                else
                {
                    // 온도 안정화 진행중 알림(버튼 깜빡임)
                    btnTempState.Image = global::TSM_Reflow.Properties.Resources.tempadjust;
                    btnTempState.ToolTipText = Langs.TEMPERATURE_CALIBRATION;
                    if (!_IsMessageNotifieds[0])
                    {
                        _IsMessageNotifieds[0] = true;
                    }
                    _IsMessageNotifieds[1] = false;
                }
            }
            else
            {
                btnTempState.Visible = false;
            }
        }

        // 타워램프 색상 표기
        private void ShowTowerLamp(bool on) 
        {
            int lampColor = _AlarmTowerLampState;
            if (lampColor == -1)
            {
                // 리플로우 가 대기중으로 오토 모드일때 true
                lampColor = IsAutoRunTowerLampGreen() ? LAMP_G : LAMP_Y;
            }
            if (ShouldForceYellowByInputWaitingForTowerLamp())
            {
                lampColor = LAMP_Y;
            }
            if (CtrLampView != null)
            {
                CtrLampView.SetColor(lampColor, on);
                SetGemLampColor();
            }
        }

        private bool ShouldForceYellowByInputWaitingForTowerLamp()
        {
            return PREF2.Get.SamsungTowerLamp && PV.Get.IsPcbInputWaitingForSamsungTowerLamp;
        }

        private bool IsAutoRunTowerLampGreen()
        {
            if (!PV.Get.IsAutoRun)
                return false;

            return PV.Get.IsReflowStandby;
        }

        private void ResizeTopPanel()
        {
            ResizeMainForm(false);
        }

        private void ResizeMainForm(bool first)
        {
            EnableMenuItem(GetSystemMenu(this.Handle, false), SC_CLOSE, MF_GRAYED);

            pnlPageDisplay1.BackgroundImage = !PREF.Get().SetDirectionLeftToRight ? Properties.Resources.background_image_big_mirror : Properties.Resources.background_image_big;

            int pcbMoveAllHeight = 0;
            if (uiPcbMotionView != null && uiPcbMotionView.Length > 0)
            {
                if (PREF2.Get.ShowBigPcbIcon)
                {
                    pcbMoveAllHeight = 60;
                    uiPcbMotionView[0].Height = 58;
                }
                else
                {
                    pcbMoveAllHeight = ((uiPcbMotionView[0].Height + 2) * PREF.Get().SetPWBMonitor);
                }
            }

            int w = (int)((pnlPageDisplay1.Size.Width - 20) * 0.8) - (PixelSensorToEntryZone + PixelSensorToExitZone);
            int h = (int)(pnlPageDisplay1.Size.Height * 0.87) / 2 - pcbMoveAllHeight / 2;
            uiTopHeaterMonitorPanel.Width = w;
            uiTopHeaterMonitorPanel.Height = h;
            uiBotHeaterMonitorPanel.Width = w;
            uiBotHeaterMonitorPanel.Height = h;

            uiMainMidTop.SplitterDistance = uiMainMidTop_Notice1.Width;

            uiMainToolStrip.Width = this.Size.Width;

            int h1 = uiMainMid.Height + uiMainMid.Location.Y + 10;


            uiBtn_HideInfo.Location = new Point(pnlPageDisplay1.Width - uiBtn_HideInfo.Width - 5, h1 - 10);

            uiProgressBar.Location = new Point(0, h1 - 10);
            uiProgressBar.Width = pnlPageDisplay1.Width - uiBtn_HideInfo.Width - 10;

            uiMainBot.Location = new Point(uiMainMid.Location.X, uiProgressBar.Height + uiProgressBar.Location.Y + 10);
            uiMainBot.Width = pnlPageDisplay1.Width;

            uiMainBot_SecsGemStatusBar.Location = new Point(0, h1 - 10);
            uiMainBot_SecsGemStatusBar.Width = uiBtn_HideInfo.Location.X - 5;
            uiMainBot_SecsGemStatusBar.Height = uiMainBot.Location.Y - uiMainBot_SecsGemStatusBar.Location.Y - 4;

            uiBtn_HideInfo.Height = uiMainBot.Location.Y - uiMainBot_SecsGemStatusBar.Location.Y - 4;

            uiMainBot_Panel.Size = uiMainBot.Size;

            uiExtendableMonitorPanel.Width = pnlPageDisplay1.Width;

            uiMainBot_Panel.Location = new Point(0, 0);

            //-- 하단 버튼 크기를 리사이즈할때에 사이즈 조절
            /// Buttons alignment.
            int buttonOffset = 4;
            int buttonWidth = (uiMainBot_Panel.Width - (4 * (uiBtn_HotKeys.Length + 1))) / uiBtn_HotKeys.Length;

            // Resize & Locate bottom function buttons.
            for (int i = 0; i < uiBtn_HotKeys.Length; i++)
            {
                uiBtn_HotKeys[i].Width = buttonWidth;
                uiBtn_HotKeys[i].Location = new Point(buttonOffset, 2);

                buttonOffset += buttonWidth + 4;
            }

            int errorWidth = uiMainMidTop_Notice2.Width / 3 - 10;

            uiMainMidTop_Tbx_AlarmStatus.Width = errorWidth - 45;
            uiMainMidTop_Tbx_Maintanence.Width = errorWidth - 45;
            uiMainMidTop_Tbx_Notice.Width = errorWidth + 85;

            uiMainMidTop_Lbl_AlarmStatus.Width = errorWidth - 45;
            uiMainMidTop_Lbl_Maintenance.Width = errorWidth - 45;
            uiMainMidTop_Lbl_Notice.Width = errorWidth + 85;

            uiMainMidTop_Lbl_AlarmStatus.Location = new Point(uiMainMidTop_Notice2.Location.X + 10, uiMainMidTop_Notice2.Location.Y + 2);
            uiMainMidTop_Tbx_AlarmStatus.Location = new Point(uiMainMidTop_Notice2.Location.X + 10, uiMainMidTop_Lbl_AlarmStatus.Location.Y + uiMainMidTop_Lbl_AlarmStatus.Height);
            uiMainMidTop_Lbl_Maintenance.Location = new Point(uiMainMidTop_Tbx_AlarmStatus.Location.X + uiMainMidTop_Tbx_AlarmStatus.Width + 10, uiMainMidTop_Notice2.Location.Y + 2);
            uiMainMidTop_Tbx_Maintanence.Location = new Point(uiMainMidTop_Tbx_AlarmStatus.Location.X + uiMainMidTop_Tbx_AlarmStatus.Width + 10, uiMainMidTop_Lbl_Maintenance.Location.Y + uiMainMidTop_Lbl_Maintenance.Height);
            uiMainMidTop_Lbl_Notice.Location = new Point(uiMainMidTop_Tbx_Maintanence.Location.X + uiMainMidTop_Tbx_Maintanence.Width + 10, uiMainMidTop_Notice2.Location.Y + 2);
            uiMainMidTop_Tbx_Notice.Location = new Point(uiMainMidTop_Tbx_Maintanence.Location.X + uiMainMidTop_Tbx_Maintanence.Width + 10, uiMainMidTop_Lbl_Notice.Location.Y + uiMainMidTop_Lbl_Maintenance.Height);

            int x = (int)Math.Round(w * 0.12) + (PREF.Get().SetDirectionLeftToRight ? 20 : 10) + PixelSensorToEntryZone;
            int y = (int)(pnlPageDisplay1.Height * 0.060);
            uiTopHeaterMonitorPanel.Location = new Point(x, y);
            uiBotHeaterMonitorPanel.Location = new Point(x, y + uiTopHeaterMonitorPanel.Height + pcbMoveAllHeight);

            CtrLampView.Width = (int)(w * 0.0291f);
            CtrLampView.Height = (int)(pnlPageDisplay1.Height * 0.16f);
            int pointx = (int)(pnlPageDisplay1.Width * (PREF.Get().SetDirectionLeftToRight ? 0.01325f : 0.96403f));
            int pointy = (int)(pnlPageDisplay1.Height * 0.025f);
            CtrLampView.Location = new Point(pointx, pointy);

            int legendx = (int)(pnlPageDisplay1.Width * (PREF.Get().SetDirectionLeftToRight ? 0.9f : 0.034753f));
            if (uiLegendPanel != null)
            {
                uiLegendPanel.Location = new Point(legendx, y);
            }

            LocateHeatZones();
            LocateEntryZone();
            LocateCoolZones();
            LocateExitZone();

            ReSizeInformationPanel();

            int leftX = uiTopHeaterMonitorPanel.Left - uiInCountDisplay.Width - PixelSensorToEntryZone;

            var pLeft = new Point(leftX, uiBotHeaterMonitorPanel.Top);
            var pRight = new Point(uiTopHeaterMonitorPanel.Right + PixelSensorToExitZone, uiBotHeaterMonitorPanel.Top);
            var pLoc = new Point(leftX, uiTopHeaterMonitorPanel.Bottom + 1);

            if (uiPcbMotionView != null)
            {
                for (int i = uiPcbMotionView.Length - 1; i >= 0; i--)
                {
                    if (uiBarcodeMonitor != null && uiBarcodeMonitor.Length > i)
                    {
                        uiBarcodeMonitor[i].Width = 100;
                        uiBarcodeMonitor[i].Height = uiPcbMotionView[i].Height;
                        uiBarcodeMonitor[i].BorderStyle = BorderStyle.Fixed3D;
                        uiBarcodeMonitor[i].Location = new Point(PREF.Get().SetDirectionLeftToRight ? (pLoc.X - 100) : (pLoc.X + pRight.X - pLeft.X + uiInCountDisplay.Width), pLoc.Y);
                        uiBarcodeMonitor[i].TextAlign = PREF.Get().SetDirectionLeftToRight ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                    }

                    uiPcbMotionView[i].SetWidth(pRight.X - pLeft.X + uiInCountDisplay.Width);
                    uiPcbMotionView[i].Location = pLoc;
                    pLoc.Y += uiPcbMotionView[i].Height + 1;
                }
            }

            if (uiInCountDisplay != null)
            {
                uiInCountDisplay.Location = PREF.Get().SetDirectionLeftToRight ? pLeft : pRight;
            }

            if (uiOutCountDisplay != null)
            {
                uiOutCountDisplay.Location = PREF.Get().SetDirectionLeftToRight ? pRight : pLeft;
            }

            if (UiMainMid_PnlModeAndTime != null)
            {
                if (PREF.Get().SetDirectionLeftToRight)
                {
                    int cleanPanelWidth = uiOutCountDisplay.Location.X - (uiBotHeaterMonitorPanel.Location.X + uiBotHeaterMonitorPanel.Width) + uiOutCountDisplay.Width - 3;
                    UiMainMid_PnlModeAndTime.Size = new Size(cleanPanelWidth, GaugeCoolZone[0].Height + 5);
                    UiMainMid_PnlModeAndTime.Location = new Point(uiOutCountDisplay.Location.X - cleanPanelWidth + uiOutCountDisplay.Width, uiOutCountDisplay.Location.Y);
                }
                else
                {
                    int cleanPanelWidth = uiBotHeaterMonitorPanel.Location.X - uiOutCountDisplay.Location.X - 3;
                    UiMainMid_PnlModeAndTime.Size = new Size(cleanPanelWidth, GaugeCoolZone[0].Height + 5);
                    UiMainMid_PnlModeAndTime.Location = new Point(uiOutCountDisplay.Location.X, uiOutCountDisplay.Location.Y);
                }
            }
        }

        private void LocateHeatZones()
        {
            var isTop = false;
            var zoneW = uiTopHeaterMonitorPanel.Width / (HEAT_NUMBER + COOL_NUMBER + PREF2.Get.CountExitZone) - 10;
            var zoneH = uiTopHeaterMonitorPanel.Height - 30;

            var titleW = zoneW;
            var titleH = 20;

            if (PREF2.Get.UseRPMS)
            {
                zoneH -= titleH;
            }
            if (PREF2.Get.HO_Enabled)
            {
                zoneH -= titleH;
            }
            if (PREF2.Get.UseEcMonitorHeaters)
            {
                zoneH -= titleH;
            }

            if (GaugeHeatZone != null)
            {

                for (int i = 0; i < GaugeHeatZone.Length; i++)
                {
                    isTop = i % 2 == 0;

                    var zoneX = (zoneW + 10) * ((PREF.Get().SetDirectionLeftToRight ? i : (HEAT_NUMBER + COOL_NUMBER + PREF2.Get.CountExitZone) * 2 - 1 - i) / 2) + 5;
                    var zoneY = 25;

                    var titleX = zoneX;
                    var titleY = 5;

                    var bmX = zoneX;
                    var bmY = 5;

                    var hoX = zoneX;
                    var hoY = 5;

                    var ecX = zoneX;
                    var ecY = 5;

                    if (PREF2.Get.UseRPMS)
                    {
                        zoneY += titleH;
                        titleY += titleH;
                        bmY = 5;
                    }
                    if (PREF2.Get.HO_Enabled)
                    {
                        zoneY += titleH;
                        titleY += titleH;
                        bmY += titleH;
                        hoY = 5;
                    }
                    if (PREF2.Get.UseEcMonitorHeaters)
                    {
                        zoneY += titleH;
                        titleY += titleH;
                        bmY += titleH;
                        hoY += titleH;
                        ecY = 5;
                    }

                    if (!isTop)
                    {
                        zoneY = 5;
                        titleY = uiTopHeaterMonitorPanel.Height - 25;
                        bmY = titleY;
                        hoY = titleY;
                        ecY = titleY;

                        if (PREF2.Get.UseRPMS)
                        {
                            titleY -= titleH;
                        }
                        if (PREF2.Get.HO_Enabled)
                        {
                            titleY -= titleH;
                            bmY -= titleH;
                        }
                        if (PREF2.Get.UseEcMonitorHeaters)
                        {
                            titleY -= titleH;
                            bmY -= titleH;
                            hoY -= titleH;
                        }
                    }

                    GaugeHeatZone[i].Size = new Size(zoneW, zoneH);
                    GaugeHeatZone[i].Location = new Point(zoneX, zoneY);

                    // Locate Gauge Title.
                    uiHeatTitles[i].Font = new Font("맑은 고딕", GetFontSize(GaugeHeatZone[i].Width), FontStyle.Bold, GraphicsUnit.Point, 129);
                    uiHeatTitles[i].Size = new Size(titleW, titleH);
                    uiHeatTitles[i].Location = new Point(titleX, titleY);

                    LblRPMS_LocateHeatZone(i, new Size(titleW, titleH), new Point(bmX, bmY));
                    LblHoMonitors_LocateHeat(i, new Size(titleW, titleH), new Point(hoX, hoY));
                }
            }

            if (uiLegendGauge != null)
            {
                var legendSize = new Size(zoneW + 10, uiTopHeaterMonitorPanel.Height);

                uiLegendPanel.Size = legendSize;

                uiLegendGauge.Size = new Size(legendSize.Width - 2, legendSize.Height - 25);

                uiLegendTitle.Size = new Size(legendSize.Width - 2, uiLegendTitle.Height);
                uiLegendTitle.Font = new Font("맑은 고딕", GetFontSize(uiLegendTitle.Width), FontStyle.Bold, GraphicsUnit.Point, 129);
            }

            if (PREF.Get().SetDirectionLeftToRight)
            {
                uiBotHeaterMonitorPanel.Width = GaugeHeatZone[GaugeHeatZone.Length - 1].Location.X - GaugeHeatZone[0].Location.X + GaugeHeatZone[0].Width + 10;
            }
            else
            {
                int w11 = uiBotHeaterMonitorPanel.Width;

                uiBotHeaterMonitorPanel.Width = GaugeHeatZone[0].Location.X - GaugeHeatZone[GaugeHeatZone.Length - 2].Location.X + GaugeHeatZone[0].Width + 25;

                w11 = w11 - uiBotHeaterMonitorPanel.Width;

                for (int i = 0; i < GaugeHeatZone.Length; i++)
                {
                    isTop = i % 2 == 0;
                    if (!isTop)
                    {
                        GaugeHeatZone[i].Location = new Point(GaugeHeatZone[i].Location.X - w11, GaugeHeatZone[i].Location.Y);
                        uiHeatTitles[i].Location = new Point(uiHeatTitles[i].Location.X - w11, uiHeatTitles[i].Location.Y);
                        LocateLblRPMS(w11, i);
                        LocateLblHoMonitors(w11, i);
                    }
                }
                uiBotHeaterMonitorPanel.Location = new Point(uiTopHeaterMonitorPanel.Location.X + uiTopHeaterMonitorPanel.Width - uiBotHeaterMonitorPanel.Width, uiBotHeaterMonitorPanel.Location.Y);
            }
        }

        private void LocateEntryZone()
        {
            // 입구존 설정.
            if (GaugeEntryZone != null)
            {
                var zoneW = (int)(GaugeHeatZone[0].Width * 0.7f);
                var zoneH = (int)(GaugeHeatZone[0].Height * 0.7f);

                var titleW = zoneW + 10;
                var titleH = 20;

                var zoneX = PREF.Get().SetDirectionLeftToRight ? uiTopHeaterMonitorPanel.Left - zoneW : uiTopHeaterMonitorPanel.Right;
                var zoneY = uiTopHeaterMonitorPanel.Bottom - zoneH;

                var titleX = zoneX;
                var titleY = zoneY - 20;

                var hoX = zoneX;
                var hoY = zoneY - 20;

                var ecX = zoneX;
                var ecY = zoneY - 20;

                if (PREF2.Get.HO_Enabled)
                {
                    zoneH -= titleH;
                    zoneY += titleH;
                    titleY += titleH;
                }
                if (PREF2.Get.UseEcMonitorHeaters)
                {
                    zoneH -= titleH;
                    zoneY += titleH;
                    titleY += titleH;
                    hoY += titleH;
                }

                GaugeEntryZone.Size = new Size(zoneW, zoneH);
                GaugeEntryZone.Location = new Point(zoneX, zoneY);

                uiFrontTitle.Font = new Font("맑은 고딕", GetFontSize(GaugeEntryZone.Width - 10), FontStyle.Bold, GraphicsUnit.Point, 129);
                uiFrontTitle.Size = new Size(titleW, titleH);
                uiFrontTitle.Location = new Point(titleX, titleY);

                LblHoMonitors_LocateEntry(new Size(titleW, titleH), new Point(hoX, hoY));
            }
        }

        private void LocateCoolZones()
        {
            var zoneW = uiTopHeaterMonitorPanel.Width / (HEAT_NUMBER + COOL_NUMBER + PREF2.Get.CountExitZone) - 10;
            int zoneH = uiTopHeaterMonitorPanel.Height - 30;

            var titleW = zoneW;
            var titleH = 20;

            if (PREF2.Get.UseRPMS)
            {
                zoneH -= titleH;
            }
            if (PREF2.Get.HO_Enabled)
            {
                zoneH -= titleH;
            }
            if (PREF2.Get.UseEcMonitorHeaters)
            {
                zoneH -= titleH;
            }

            // 쿨링존 설정.
            if (GaugeCoolZone != null)
            {
                for (int i = 0; i < GaugeCoolZone.Length; i++)
                {
                    var zoneX = (zoneW + 10) * (PREF.Get().SetDirectionLeftToRight ? i + HEAT_NUMBER : COOL_NUMBER + PREF2.Get.CountExitZone - 1 - i) + 5;
                    var zoneY = 25;

                    var titleX = zoneX;
                    var titleY = 5;

                    var bmX = zoneX;
                    var bmY = 5;

                    var hoX = zoneX;
                    var hoY = 5;

                    var ecX = zoneX;
                    var ecY = 5;

                    if (PREF2.Get.UseRPMS)
                    {
                        zoneY += titleH;
                        titleY += titleH;
                    }
                    if (PREF2.Get.HO_Enabled)
                    {
                        zoneY += titleH;
                        titleY += titleH;
                        bmY += titleH;
                    }
                    if (PREF2.Get.UseEcMonitorHeaters)
                    {
                        zoneY += titleH;
                        titleY += titleH;
                        bmY += titleH;
                        hoY += titleH;
                    }

                    GaugeCoolZone[i].Size = new Size(zoneW, zoneH);
                    GaugeCoolZone[i].Location = new Point(zoneX, zoneY);

                    uiCoolTitles[i].Font = new Font("맑은 고딕", GetFontSize(GaugeCoolZone[i].Width), FontStyle.Bold, GraphicsUnit.Point, 129);
                    uiCoolTitles[i].Size = new Size(titleW, titleH);
                    uiCoolTitles[i].Location = new Point(titleX, titleY);

                    LblRPMS_LocateCoolZone(i, new Size(titleW, titleH), new Point(bmX, bmY));
                    LblHoMonitors_LocateCool(i, new Size(titleW, titleH), new Point(hoX, hoY));
                }
            }
        }

        private void ReSizeInformationPanel()
        {
            int panelDefaultWidth = 15;
            int cc = 0;
            if (uiWorkingTimeMonitor != null)
            {
                panelDefaultWidth += uiWorkingTimeMonitor.Width;
            }
            else if (uiConsumptionMonitor != null)
            {
                panelDefaultWidth += uiConsumptionMonitor.Width;
            }

            if (uiAirLimitMonitor != null && PREF.Get().SetShowN2O2UpLow)
            {
                panelDefaultWidth += uiAirLimitMonitor.Width;
            }

            if (uiInverterMonitor != null)
            {
                cc += uiInverterMonitor.GetValueCount();
                panelDefaultWidth += uiInverterMonitor.GetDefaultWidth();
            }
            if (CtrConveyorInfoView != null)
            {
                cc += CtrConveyorInfoView.GetControlCount();
                panelDefaultWidth += CtrConveyorInfoView.GetDefaultWidth();
            }
            if (CtrN2View != null)
            {
                cc += CtrN2View.GetValueCount();
                panelDefaultWidth += CtrN2View.GetDefaultWidth();
            }

            int oneLabelWidth = (int)((uiExtendableMonitorPanel.Width - panelDefaultWidth) / (float)cc);

            int ww = 0;
            if (uiWorkingTimeMonitor != null)
            {
                uiWorkingTimeMonitor.Location = new Point(0, 0);
                ww += uiWorkingTimeMonitor.Width;
            }
            else if (uiConsumptionMonitor != null)
            {
                uiConsumptionMonitor.Location = new Point(0, 0);
                ww += uiConsumptionMonitor.Width;
            }
            if (uiInverterMonitor != null)
            {
                uiInverterMonitor.Resize_Panel(uiInverterMonitor.GetValueCount() * oneLabelWidth + 120);
                uiInverterMonitor.Location = new Point(ww, 0);
                ww += uiInverterMonitor.Width;
            }
            if (CtrConveyorInfoView != null)
            {
                CtrConveyorInfoView.Resize_Panel(CtrConveyorInfoView.GetControlCount() * oneLabelWidth + 120);
                CtrConveyorInfoView.Location = new Point(uiInverterMonitor.Location.X + uiInverterMonitor.Width, 0);
                ww += CtrConveyorInfoView.Width;
            }
            if (CtrN2View != null)
            {
                CtrN2View.panel2_Resize(CtrN2View.GetValueCount() * oneLabelWidth + 110);
                CtrN2View.Location = new Point(CtrConveyorInfoView.Location.X + CtrConveyorInfoView.Width, 0);
                ww += CtrN2View.Width;
            }

            if (uiAirLimitMonitor != null)
            {
                //oxyn2Panel.Width = oneLabelWidth;
                uiAirLimitMonitor.Location = new Point(CtrN2View != null ? CtrN2View.Location.X + CtrN2View.Width : CtrConveyorInfoView.Location.X + CtrConveyorInfoView.Width, 0);
            }
        }

        /// <summary>
        /// 운전 모드 화면 전환 기능
        /// 0 : NA, 1 : 자동, 2 : 자동정지, 4 : 수동, 8 : 정지, 16 : 클린
        /// </summary>
        /// <param name="newMode">전환할 모드 값</param>
        private void UpdateRunStateDisplay(int newMode)
        {
            if (_isBypassChanging || (_isModeChanging && newMode != _runState))
            {
                _runState = newMode;

                _topRunStateElapsedTimer.Stop();

                _midRunStateElapsedTimer.Enabled = false;

                if (UiMainMid_PnlModeAndTime != null)
                {
                    UiMainMid_PnlModeAndTime.SetTimeForeColor(Color.Black);
                }

                //if (_runState != RUN_AUTO)
                //{
                //    _PSALogTimer.Enabled = false;
                //}

                switch (_runState)
                {
                    case RUN_AUTO:
                        ApplyUI_AutoRunMode();
                        break;
                    case RUN_AUTOSTOP:
                        ApplyUI_AutoStopMode();
                        break;
                    case RUN_MANUAL:
                        ApplyUI_ManualMode();
                        break;
                    case RUN_STOP:
                        ApplyUI_StopOrBypassMode();
                        break;
                    case RUN_CLEAN:
                        ApplyUI_CleanMode();
                        break;
                    default:
                        txtRunState.Text = "";
                        PV.Get.ReflowMode = REFLOW_MODE.NONE;
                        break;
                }

                if (UiMainMid_PnlModeAndTime != null)
                {
                    UiMainMid_PnlModeAndTime.SetTimeBackColor(GetButtonColor());
                }

                SetMenusEnabled();

                UpdateBlinkDisplay();

                UpdateTempStateDisplay();

                int mode = 0;
                switch (_runState)
                {
                    case RUN_AUTO:
                    case RUN_MANUAL:
                    case RUN_CLEAN:
                        mode = _runState;
                        break;
                    default:
                        mode = 0;
                        break;
                }

                #region Change the run mode of the gauges.
                if (GaugeHeatZone != null && GaugeHeatZone.Length > 0)
                {
                    foreach (var item in GaugeHeatZone)
                    {
                        item.SetRunMode = mode;
                    }
                }
                if (GaugeEntryZone != null)
                {
                    GaugeEntryZone.SetRunMode = mode;
                }
                if (GaugeCoolZone != null && GaugeCoolZone.Length > 0)
                {
                    foreach (var item in GaugeCoolZone)
                    {
                        item.SetRunMode = mode;
                    }
                }
                if (GaugeExitZone != null && PREF2.Get.UseExitZone)
                {
                    GaugeExitZone.SetRunMode = mode;
                }
                #endregion

                RUN_BYPASS = false;
                _isBypassChanging = false;
                _isModeChanging = false;
                _isManualRunChanging = false;

                SECSGEM_SetState();
            }
        }

        private void ApplyUI_CleanMode()
        {
            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.SetTimeText("");
                UiMainMid_PnlModeAndTime.SetImage(global::TSM_Reflow.Properties.Resources.cleanbtn);
            }
            txtRunState.Text = Langs.RUN_MODE_STATUS_CLEAN;
            _topRunStateElapsedTimer.Maximum = PREF.Get().SetCleanTime * 60;
            _topRunStateElapsedTimer.SetStopTimer = true;
            _midRunStateElapsedTimer.Enabled = true;
            _startDateTime = DateTime.Now;
            _startTimeSpan = new TimeSpan(0, 0, PREF.Get().SetCleanTime * 60);

            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.SetTimeForeColor(Color.Red);
            }

            if (IsPlcComError || _plcPort.SettingOK)
            {
                Notice(Langs.MESSAGE_CHANGE_CLEAN_MODE);
            }

            PV.Get.ReflowMode = REFLOW_MODE.CLEAN;
        }

        private void ApplyUI_StopOrBypassMode()
        {
            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.SetTimeText("");
                UiMainMid_PnlModeAndTime.SetImage(null, RUN_BYPASS ? Langs.MENU_RUN_BYPASS : Langs.RUN_MODE_STATUS_STOP);
            }

            if (txtRunState != null)
            {
                txtRunState.Text = RUN_BYPASS ? "BY PASS" : Langs.RUN_MODE_STATUS_STOP;
            }

            if (_topRunStateElapsedTimer != null)
            {
                _topRunStateElapsedTimer.SetStopTimer = false;
            }

            if (_midRunStateElapsedTimer != null)
            {
                _midRunStateElapsedTimer.Enabled = true;
            }

            _startDateTime = DateTime.Now;

            if (IsPlcComError || _plcPort.SettingOK)
            {
                Notice(RUN_BYPASS ? Langs.MESSAGE_CHANGE_BYPASS_MODE : Langs.MESSAGE_CHANGE_STOP_MODE);
            }

            PV.Get.ReflowMode = RUN_BYPASS ? REFLOW_MODE.BYPASS : REFLOW_MODE.STOP;
        }

        private void ApplyUI_ManualMode()
        {
            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.SetTimeText("");
                UiMainMid_PnlModeAndTime.SetImage(global::TSM_Reflow.Properties.Resources.manual);
            }

            txtRunState.Text = Langs.MENU_RUN_MANUNAL;
            _topRunStateElapsedTimer.SetStopTimer = false;

            _midRunStateElapsedTimer.Enabled = true;

            _startDateTime = DateTime.Now;

            if (_plcPort != null)
            {
                if (IsPlcComError || _plcPort.SettingOK)
                {
                    Notice(Langs.MESSAGE_CHANGE_MANUAL_MODE);
                }
            }

            PV.Get.ReflowMode = REFLOW_MODE.MANUAL;
        }

        private void ApplyUI_AutoStopMode()
        {
            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.SetTimeText("");
                UiMainMid_PnlModeAndTime.SetImage(global::TSM_Reflow.Properties.Resources.autostop);
            }
            txtRunState.Text = Langs.RUN_MODE_STATUS_AUTOSTOP;

            _topRunStateElapsedTimer.Maximum = PREF.Get().SetASTime * 60;
            _topRunStateElapsedTimer.SetStopTimer = true;

            _midRunStateElapsedTimer.Enabled = true;

            _startDateTime = DateTime.Now;

            _startTimeSpan = new TimeSpan(0, 0, PREF.Get().SetASTime * 60);

            UiMainMid_PnlModeAndTime?.SetTimeForeColor(Color.Red);

            if (IsPlcComError || _plcPort.SettingOK)
            {
                Notice(Langs.MESSAGE_CHANGE_AUTOSTOP_MODE);
            }

            PV.Get.ReflowMode = REFLOW_MODE.AUTOSTOP;
        }

        private void UpdateBlinkDisplay()
        {
            ShowTowerLamp(true);

            _buttonStatusTimer.Enabled = false;

            if (ui_btn_CurrentMode != null)
            {
                ui_btn_CurrentMode.BackColor = SystemColors.Control;
                ui_btn_CurrentMode.UseVisualStyleBackColor = true;
                ui_btn_CurrentMode = null;
            }

            if (LoginForm.Login && _runState != RUN_NA)
            {
                if (_runState == RUN_AUTO)
                {
                    ui_btn_CurrentMode = BtnChangeAuto;
                }
                else if (_runState == RUN_AUTOSTOP)
                {
                    ui_btn_CurrentMode = BtnChangeAutoStop;
                }
                else if (_runState == RUN_MANUAL)
                {
                    ui_btn_CurrentMode = BtnChangeManual;
                }
                else if (_runState == RUN_CLEAN)
                {
                    ui_btn_CurrentMode = uiMainBot_Btn_Clean;
                }

                if (_runState != RUN_STOP && ui_btn_CurrentMode != null)
                {
                    _blink = false;
                    _buttonStatusTimer.Enabled = true;
                }
            }
        }

        private void ShowDialog_PartialOperation()
        {
            ShowStepOperationDialog();
        }

        private void ShowPvLogDialog()
        {
            string dir = Path.GetDirectoryName(Application.ExecutablePath) + "\\PV";
            string filename = dir + "\\" + String.Format("{0:MM-dd-yy}", DateTime.Now) + ".Log";

            ShowPvLogViewer(filename);
        }

        private void SystemSettingsDialog_Applied(object s, params object[] e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SystemSettingsDialog_Applied(s, e)));
                return;
            }

            InitializeAll();

            Debugs.Get.MMI.Info("Accepted | Set System Setting");
        }

        private void UiFrm_AlarmLevelSetting_Applied(object s, params object[] e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UiFrm_AlarmLevelSetting_Applied(s, e)));
                return;
            }

            //if (PREF.Get().useEachTmpAlarm)
            //{
            //    UploadTmpWrns();
            //}

            Debugs.Get.MMI.Info("Accepted | Set Alarm Level");
        }

        private void UiFrm_AlarmLevelSetup_AlarmSettingChanged(object s, params object[] e)
        {

        }

        public static string GetJobDirectory()
        {
            return GetJobFilePath("");
        }

        public static string GetJobFilePath(string name)
        {
            string setupdir = Path.GetDirectoryName(Application.ExecutablePath) + "\\Job";
            if (!Directory.Exists(setupdir))
            {
                Directory.CreateDirectory(setupdir);
            }
            return setupdir + "\\" + name;
        }

        public static string GetSSMCDebuggingFileName(string name)
        {
            string setupdir = Path.GetDirectoryName(Application.ExecutablePath) + "\\SSMCLog";
            if (!Directory.Exists(setupdir))
            {
                Directory.CreateDirectory(setupdir);
            }
            return setupdir + "\\" + name;
        }

        public static string GetYURALogFileName(string name)
        {
            string datedir = DateTime.Today.ToString("yyyyMM");
            string setupdir = Path.GetDirectoryName(Application.ExecutablePath) + "\\POPLog\\" + datedir;
            if (!Directory.Exists(setupdir))
            {
                Directory.CreateDirectory(setupdir);
            }
            return setupdir + "\\" + name;
        }

        public NModelChangeServer GetModelChangeServer()
        {
            return ssmcSock;
        }

        public bool IsN2()
        {
            return PV.Get.D39Readonly[9];// REF.IsOn(D39_Switch, REF.A09); //n2
        }

        public bool IsPPM()
        {
            return PV.Get.D39Readonly[11];//REF.IsOn(D39_Switch, REF.A11);
        }

        public bool IsPSAUsed()
        {
            return !PREF.Get().SetAirMode && IsN2() && PREF.Get().UsePSA;
        }

        private bool IsSingleLane()
        {
            return uiPcbMotionView != null && uiPcbMotionView.Length == 1;
        }

        private bool IsPSAEnabled()
        {
            return !PREF.Get().SetAirMode &&
                   PREF.Get().UsePSA &&
                   PV.Get.D39Readonly[9] &&
                   REF.IsOn(_d42, REF.B04) &&
                   REF.IsOn(_d35, REF.B11);
        }

        public float CalcN2ValueForUnit(float ppmValue)
        {
            // 10000ppm -> 1%
            // 260307 jdh ppm <-> % 변경시 MMI 표시 오류 수정
            return PREF2.Get.PpmUnitOption ? ppmValue : (ppmValue * 0.0001f);
            //return PV.Get.D39Readonly[11] ? ppmValue : (ppmValue * 0.0001f);
        }

        public double ConvertCvsFromMilimeter(double mmPerMin)
        {
            double convCvs = 0;
            switch (PREF.Get().SetCvsUnit)
            {
                case (int)PREF.CVS_M: // mm/min -> m/min
                    convCvs = Math.Round(mmPerMin * 0.001f, 3);
                    break;

                case (int)PREF.CVS_INCH: // mm/min -> inch/min
                    convCvs = Math.Round(mmPerMin * 0.0393701f, 1);
                    break;

                case (int)PREF.CVS_CM: // mm/min -> cm/min
                    convCvs = Math.Round(mmPerMin * 0.1f, 1);
                    break;

                case (int)PREF.CVS_mm:
                    convCvs = mmPerMin;
                    break;
            }
            return convCvs;
        }

        public double ConvertCvsToMilimeter(double dispVal)
        {
            double mmPerMin = 0;
            switch (PREF.Get().SetCvsUnit)
            {
                case (int)PREF.CVS_M:
                    mmPerMin = Math.Round(dispVal * 1000f, 2);
                    break;

                case (int)PREF.CVS_INCH:
                    mmPerMin = Math.Round(dispVal * 25.4f, 1);
                    break;

                case (int)PREF.CVS_CM:
                    mmPerMin = Math.Round(dispVal * 10, 1);
                    break;

                case (int)PREF.CVS_mm:
                    mmPerMin = dispVal;
                    break;
            }
            return mmPerMin;
        }

        public int ConvertBmsUnit(int v)
        {
            int ret = v;
            if (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM)
            {
                ret = (v * 60) / 100;
            }
            else if (PREF.Get().SetBlowerUnit == PREF.BLOWER_HZ)
            {
                ret = v / 100;
            }
            return ret;
        }

        public int ApplyBlowerValue(int v)
        {
            int ret = v;
            if (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM)
            {
                ret = (v * 100) / 60 + ((v * 100) % 60 != 0 ? 1 : 0);
            }
            else if (PREF.Get().SetBlowerUnit == PREF.BLOWER_HZ)
            {
                ret = (v * 100);
            }
            return ret;
        }

        public string GetN2QuickChargeValue(bool on)
        {
            if (on)
            {
                int v = D1006Value_QuickCharge;
                v = REF.SetOn(v, REF.B01);
                return v.ToHex();
            }
            return "0000";
        }

        private float GetFontSize(int width)
        {
            float maxSize = 11f;
            float minSize = 9f;

            int maxWidth = 39;
            if (width > maxWidth)
            {
                return maxSize;
            }
            else
            {
                return minSize;
            }
        }

        public string GetD35_PSA(bool isOn)
        {
            var d35 = _d35;

            if (PREF.Get().PSA_Used && IsN2() && isOn)
                d35 = d35.SetBit(REF.D35.B11_PSA_POWER_SWITCH);
            else
                d35 = d35.ResetBit(REF.D35.B11_PSA_POWER_SWITCH);

            return d35.ToHex();
        }

        private Color GetButtonColor()
        {
            if (!_blink)
            {
                return SystemColors.Control;
            }
            if (_runState == RUN_AUTO)
            {
                return AUTO_RUN_COLOR;
            }
            if (_runState == RUN_AUTOSTOP)
            {
                return AUTO_STOP_COLOR;
            }
            if (_runState == RUN_MANUAL)
            {
                return MANUAL_COLOR;
            }
            if (_runState == RUN_CLEAN)
            {
                return CLEAN_COLOR;
            }
            return Color.Gainsboro;
        }

        public static string GetPostfixInteger(string str, ref string prefix)
        {
            if (!string.IsNullOrEmpty(str))
            {
                int end = str.Length - 1;
                if (char.IsDigit(str[end]))
                {
                    for (int i = end; i >= 0; i--)
                    {
                        if (!char.IsDigit(str[i]))
                        {
                            prefix = str.Substring(0, i + 1);
                            return str.Substring(i + 1);
                        }
                    }
                    return str;
                }
            }
            return null;
        }

        public int getAddressZone(int address)
        {
            //int ret = PREF.Get().SetHardwareChannelAssigns.IndexOf(address);
            int ret = Array.IndexOf(PREF.Get().SetHardwareChannelAssigns, address);
            return ret;
        }

        public int GetIdx_ZoneAdr(int index)
        {
            try
            {
                int ret = (int)PREF.Get().SetHardwareChannelAssigns[index];
                return ret;
            }
            catch
            {
                return index;
            }
        }

        private void GemSendAction()
        {
            if (gem != null && gem.m_bConnected)
            {
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.N2AIR_SV, IsN2()); //n2/air
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.N2BlockTimeSV, PV.Get.D261N2BlockingTime.ToString());
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.SmemaTimeSV, PV.Get.D260SmemaInterval.ToString());
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.AutoStopTimeSV, PREF.Get().SetASTime.ToString());

                gem.SetCurrentStatusValue((int)REF.GEM_SVID.PartialSV, REF.IsOn(_d42, REF.B05));
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.PcbDropTimeUseSV, !REF.IsOn(_d42, REF.B00));
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.PcbDropTimeSV, _heaterStopTimeAfterPcbDrop.ToString());

                gem.SetCurrentStatusValue((int)REF.GEM_SVID.TempLimitTimeUseSV, !REF.IsOn(_d42, REF.B01));
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.TempLimitTimeSV, _heaterStopTimeAfterTmpErr.ToString());

                gem.SetCurrentStatusValue((int)REF.GEM_SVID.SensorPeriodSV, _conveyorLength.ToString());
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.ConveyorWidthOffsetSV, PV.Get.CvwOffset.ToString());
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.ConveyorWidthClearanceSV, PV.Get.D159CvwTolerance.ToString());

                gem.SetCurrentStatusValue((int)REF.GEM_SVID.ConveyorBuzzerUseSV, !REF.IsOn(_d42, REF.B02));
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.CoverBuzzerUseSV, !REF.IsOn(_d42, REF.B03));

                gem.SetCurrentStatusValue((int)REF.GEM_SVID.AutoLogoutTime, PREF.Get().SetAutoLogoutTime.ToString());
                gem.SetCurrentStatusValue((int)REF.GEM_SVID.LubricationTime, LubricationSettingTime.ToString());

                gem.SendChangeParameterValues();
                //Console.WriteLine("check eeee : " + (int)Utils.GEM_SVID.LubricationTime);
            }
        }

        public string GetHexaCurrentJobName()
        {
            if (!string.IsNullOrEmpty(PREF.Get().SetCurrentJobFileName))
            {
                try
                {
                    string filename = Path.GetFileName(PREF.Get().SetCurrentJobFileName);
                    filename = filename.Substring(0, filename.IndexOf(REF.JOB_FILE_EXTENSION));

                    if (filename != null)
                    {
                        string ret = "";
                        int count = 0;
                        for (int i = 0; i < filename.Length; i++)
                        {
                            ret += ((byte)filename[i]).ToHex();
                            count++;
                            if (count >= 30) //2015-09-11
                            {
                                break;
                            }
                        }
                        for (int i = count; i < 30; i++) //2015-09-11
                        {
                            ret += "00";
                        }
                        Console.WriteLine(filename + " " + ret);
                        return ret;
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
            return null;
        }

        private Panel GetLegendPanel()
        {
            Panel ret = new Panel();
            ret.Size = new Size(50, 200);
            ret.Location = new Point(50, 10);
            ret.BringToFront();

            return ret;
        }

        private Thermometer GetLegendThermometer()
        {
            Thermometer ret = new Thermometer();
            ret.SV = 202;
            ret.PV = 200;
            ret.Maximum = 430;
            ret.SetErrorUpperLimit = 0;
            ret.SetErrorLowerLimit = 0;
            ret.SetAlarmUpperLimit = 100;
            ret.SetAlarmLowerLimit = 100;
            ret.StartColor = PREF.Get().SetHeatingGraphColor;
            ret.EndColor = PREF.Get().SetHeatingGraphColor;
            ret.ImageType = getImageType(PREF.Get().SetImageType);
            ret.SetDrawImage = getImageType(PREF.Get().SetImageType) != ImageType.TYPE8;
            ret.Location = new Point(0, 25);
            ret.Size = new Size(50, PREF2.Get.UseRPMS ? 150 : 170);
            ret.SetLegend = true;
            ret.BringToFront();

            return ret;
        }

        private Label GetLegendLabel()
        {
            Label ret = new Label();
            ret.Text = Langs.LEGEND;
            ret.TextAlign = ContentAlignment.MiddleCenter;
            ret.BackColor = Color.Transparent;
            ret.Location = new Point(0, PREF2.Get.UseRPMS ? 25 : 5);
            ret.SendToBack();
            return ret;
        }

        public string GetCurrentFileName()
        {
            if (uiMainMidTop_Tbx_FileName != null && uiMainMidTop_Tbx_FileName.Text.Length > 0)
            {
                return uiMainMidTop_Tbx_FileName.Text.Substring(0, uiMainMidTop_Tbx_FileName.Text.IndexOf(REF.JOB_FILE_EXTENSION));
            }
            return "";
        }

        public bool IsSameCurrentFileName(string s)
        {
            if (uiMainMidTop_Tbx_FileName != null && uiMainMidTop_Tbx_FileName.Text.Length > 0)
            {
                return uiMainMidTop_Tbx_FileName.Text.Trim().ToUpper().Equals(s.ToUpper());
            }
            return false;
        }

        public bool IsCvwPvSvDiff()
        {
            return CtrConveyorInfoView?.IsNotCvwSvEqualPv() ?? false;
        }

        public bool IsAcwSvNotEqualsPv()
        {
            return CtrConveyorInfoView?.ACW_IsNotStandby() ?? false;
        }

        public void GetServerRead(string s, string name)
        {
            this?.Invoke(new ProcessRTPMData(GetData), new object[] { s, name });
        }



        private void StartWaitingForm()
        {
            frmWaiting = new WaitingForm(this);
        }

        private void StopWaitingForm()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => StopWaitingForm()));
                return;
            }

            frmWaiting?.Close();
            frmWaiting?.Dispose();
            frmWaiting = null;
        }

        private void OnDM2_900_StepMotorComError(int value)
        {
            if (value.IsBitOn(0))
            {
                WriteAlarm4(10);
            }
        }

        private void DisposeLubricationDialog()
        {
            uiLubricationDialog?.Dispose();
            uiLubricationDialog = null;
        }

        private void uiLubricationDialog_Show(bool byTimer)
        {
            if (PREF.Get().SetLubication && (!byTimer || (byTimer && LubricationSettingTime > 0)))
            {
                this.Invoke(new MethodInvoker(delegate ()
                {
                    if (uiLubricationDialog == null) uiLubricationDialog = new OilLubricationForm(this);

                    if (!uiLubricationDialog.Visible)
                    {
                        uiLubricationDialog.notifyToView(byTimer);
                        uiLubricationDialog.ShowDialog(this);
                    }
                }));
            }
        }

        // 261111 lkb 오일 자동급유 적용
        // 설정된 급유 주기가 도달하면 기존 PLC 급유 시작 명령을 전송한다.
        // 컨베이어 정지 및 PLC 통신 이상 시 자동 급유를 실행하지 않는다.
        private bool StartAutoOilLubrication()
        {
            // PLC 통신 상태 확인
            if (IsPlcComError || _plcPort == null)
                return false;

            // 오일 급유 기능 및 주기 설정 확인
            if (!PREF.Get().SetLubication || LubricationSettingTime <= 0)
                return false;

            // 기존 수동 급유 로직과 동일하게 컨베이어 운전 상태 확인
            if (!REF.IsOn(D36_Switch, REF.B12))
                return false;

            // 261111 lkb 오일 자동급유 적용
            // 수동 급유 폼의 체크박스 ON + 확인과 동일한 START 명령을 사용한다.
            // 자동 급유이므로 기존 체크박스 상태와 PREF 설정값은 변경하지 않는다.
            var bitNo = REF.D40.B04_LUBRIC_AUTO_TOGGLE_SWITCH;

            _plcPort.Write(DM.D40_SWITCH, PV.Get.D40_Switch.SetBit(bitNo));

            _plcPort.Write(DM.D40_SWITCH, PV.Get.D40_Switch.ResetBit(bitNo));

            Debugs.Get.MMI.Info("[OIL] Auto lubrication START command queued.");

            return true;
        }

        public void PostLogin(int mode, bool EmptyShow)
        {
            if (mode == PREF.LOGIN_OPEN)
            {
                var dlg = new RecipeForm(this, RecipeForm.MODE_AUTO_READ);

                dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
                dlg.RcpChangedByUser += OnJobFileChangedByUser;
                dlg.RcpCreated += OnJobFileCreated;
                dlg.RcpDeleted += OnJobFileDeleted;
                dlg.RcpRevised += OnJobFileRevised;

                if (System.IO.File.Exists(PREF.Get().SetCurrentJobFileName))
                {
                    dlg.SetAutoFileName(PREF.Get().SetCurrentJobFileName);
                    dlg.ShowDialog(this);
                }
                else
                {
                    if (EmptyShow)
                    {
                        dlg.ShowDialog(this);
                    }
                }
            }
            else if (mode == PREF.LOGIN_VIEW_LIST)
            {
                var dlg = new RecipeForm(this, RecipeForm.MODE_LOAD);
                dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
                dlg.RcpChangedByUser += OnJobFileChangedByUser;
                dlg.RcpCreated += OnJobFileCreated;
                dlg.RcpDeleted += OnJobFileDeleted;
                dlg.RcpRevised += OnJobFileRevised;
                dlg.ShowDialog(this);
            }
        }

        private void NotifyLoginStatus()
        {
            if (LoginForm.Login)
            {
                uiMainTop_Btn_Login.Image = FrmLogin.UserType == LoginForm.USERTYPE_OPERATOR ?
                    global::TSM_Reflow.Properties.Resources.logoutO :
                    global::TSM_Reflow.Properties.Resources.logoutM;

                if (FrmLogin.UserType == LoginForm.USERTYPE_MANAGER)
                {
                    Notice(Langs.MESSAGE_ADMINISTRATOR_LOGIN + "[" + PREF.Get().SetUserID + "]");
                }
                else
                {
                    Notice(Langs.MESSAGE_OPERATOR_LOGIN + "[" + PREF.Get().SetUserID + "]");
                }

                uiMainTop_Btn_Login.ToolTipText = uiMenu_LogIn.Text = Langs.MENU_LOGOUT;
            }
            else
            {
                uiMainTop_Btn_Login.Image = global::TSM_Reflow.Properties.Resources.login;
                uiMainTop_Btn_Login.ToolTipText = uiMenu_LogIn.Text = Langs.MENU_LOGIN;
            }

            ActivateLoginMenu();

            if (LoginForm.Login)
            {
                AutoLogoutTimer_Start();
            }


            OnPV_LoginChanged(LoginForm.Login, PREF.Get().SetUserID, (LOGIN_LV)FrmLogin.UserType);


            SMS_UserChanged();
        }

        private void ActivateLoginMenu()
        {
            ActivateMainMenu(IsRunSSMC());

            UpdateBlinkDisplay();
        }

        private void ShowUserAccountDialog()
        {
            Debugs.Get.MMI.Info("[MMI] click the menu of the account setting.");
            if (uiUserAccountDialog != null)
            {
                uiUserAccountDialog.Close();
                uiUserAccountDialog.Dispose();
                uiUserAccountDialog = null;
            }
            if (uiUserAccountDialog == null)
            {
                uiUserAccountDialog = new AccountForm(this, FrmLogin.UserType);
                uiUserAccountDialog.ShowDialog(this);
            }
        }

        private void DisposeLoginDialog()
        {
            if (FrmLogin != null)
            {
                FrmLogin.Dispose();
                FrmLogin = null;
            }
        }

        public bool IsManagerLogined()
        {
            return LoginForm.Login && FrmLogin.UserType == LoginForm.USERTYPE_MANAGER;
        }

        private void LoginAutomatically()
        {
            LoginForm.Login = true;
            FrmLogin.UserType = PREF.Get().SetUserType;
            PV.Get.Login = true;
            PV.Get.LoginLv = (TsmReference.LOGIN_LV)PREF.Get().SetUserType;
        }

        private void InitializeLoginDialog()
        {
            FrmLogin = new LoginForm(this, PREF.Get());
        }

        private void DisposeReflowSettingDialog()
        {
            if (FrmReflowSettingDialog != null)
            {
                FrmReflowSettingDialog.Applied -= ReflowSettingDialog_Applied;
                FrmReflowSettingDialog.Dispose();
                FrmReflowSettingDialog = null;
            }
        }

        private void ShowReflowSettingDialog()
        {
            Debugs.Get.MMI.Info("[MMI] click the menu of the oven setting.");

            DisposeReflowSettingDialog();

            FrmReflowSettingDialog = new ReflowSettingForm(this);
            FrmReflowSettingDialog.Applied += ReflowSettingDialog_Applied;
            FrmReflowSettingDialog.ShowDialog(this);
        }

        private void ReflowSettingDialog_Applied(object s, object e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ReflowSettingDialog_Applied(s, e)));
                return;
            }
            UpdateUI_HeaterNameChange();

            Debugs.Get.MMI.Info("Accepted | Set Reflow Settings");
        }

        private void UpdateUI_HeaterNameChange()
        {
            var isTop = false;
            for (int i = 0; i < uiHeatTitles?.Length; i++)
            {
                isTop = i % 2 == 0;
                uiHeatTitles[i].Text = (i / 2 + 1) + (isTop ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName);
            }
            if (PREF.Get().SetFrontZoneUse)
            {
                uiFrontTitle.Text = PREF.Get().SetZoneFrontName;
            }
            for (int i = 0; i < uiCoolTitles?.Length; i++)
            {
                uiCoolTitles[i].Text = (i + 1) + PREF.Get().SetZoneCoolName;
            }
            // 출구존
            if (!string.IsNullOrEmpty(PREF2.Get.ExitZoneName))
            {
                if (LblExitZoneGaugeName != null) LblExitZoneGaugeName.Text = PREF2.Get.ExitZoneName;
                //if (ExitZoneGauge != null) ExitZoneGauge.SetName = PREF2.Get.ExitZoneName;
            }
        }

        private void NotifyPSAValveState(int value)
        {
            if (FrmReflowSettingDialog != null && FrmReflowSettingDialog.Visible)
            {
                FrmReflowSettingDialog.SetPSATankValve(value);
            }
        }

        private void NotifyPSASwingCycleCount(int swingCycleCount)
        {
            if (FrmReflowSettingDialog != null && FrmReflowSettingDialog.Visible)
            {
                FrmReflowSettingDialog.SetPSATankSwingTime(swingCycleCount);
            }
        }

        private void DisposePreferenceDialog()
        {
            if (uiPreferenceDialog != null)
            {
                uiPreferenceDialog.Dispose();
                uiPreferenceDialog = null;
            }
        }

        public void ShowPreferenceDialog(int visibleStep)
        {
            if (uiPreferenceDialog == null)
            {
                uiPreferenceDialog = new ConfigurationDialog(this);
                uiPreferenceDialog.Applied += SystemSettingsDialog_Applied;
            }
            if (!uiPreferenceDialog.Visible)
            {
                uiPreferenceDialog.ShowDialog_VisibleStep(visibleStep);
                uiPreferenceDialog.Applied -= SystemSettingsDialog_Applied;
                uiPreferenceDialog.Dispose();
                uiPreferenceDialog = null;
            }
        }

        private void InitializeAll()
        {
            try
            {
                StartWaitingForm();

                _isInitialized = false;

                DisposeAll();
                SuspendMainLayout();
                ClearMainLayout();
                InitializeVariables();
                UpdateSvContainer();
                ActivateMenuItems();
                InitializeMainMonitorPanel();
                InitializeExtendableMonitorPanel();
                ResizeMainForm(true);
                ResumeMainLayout();
                InitializeMainDialogs();
                SetAutoCleanBtnEnabled();
                SystemSettings_Applied_AlarmMessages();
                InitializeGem1();
                PlcSerialPort_Initial(); // PLC 연결 및 내부 Begin() 함수를 통해 SV,PV polling 시작
                InitializeGlobalLanguage(); // this has to be bellow  the RS232C COM creation.
                UpdateRunStateDisplay(_runState);
                UpdateJobFilePath(); // this has to be bellow the GEM creation.
                InitializeCommunicationOfNavigator();
                InitializeCommunicationOfUps();
                UpdateStatusOfOmronSerialPort();
                InitializeRefreshTimer();
                PLC_ReloadData();
                InitializeUI_SMEMA();
                InitUI_TCStabilizing();
                InitUI_N2Stabilizing();
                InitializePvLogTimer();

                SEVT_InitializeProductCountLog();
                InitializeSSMC();
                InitializeAntiWarp();
                InitializeJungNamElectrics();
                InitializeLGI();
                InitializeKSH();
                InitializeTemperatureOffset();
                InitializeProcess_SSMC();
                InitializeProcess_MessageStack();
                InitializeProcess_SMS();
                InitializeProcess_MOBILE();
                InitializeProcess_RSMS();
                InitializeKeyenceHandScanner();
                SleepMode_Apply();

                RPMS_Apply();

                // 260321 jdh 전시회 (O2 Analyzer)
                ApplyO2Analyzer();

                // 261020 lkb TRN N2 발란스 적용
                // N2 Balance 모드에서는 기존 O2 Analyzer 메뉴 숨김
                if (PREF2.Get.UseN2BalanceMode)
                {
                    var items = new Stack<ToolStripItem>();

                    foreach (ToolStripItem item in uiMainMenuStrip.Items)
                        items.Push(item);

                    while (items.Count > 0)
                    {
                        ToolStripItem item = items.Pop();

                        string name = (item.Name ?? "").Replace(" ", "");
                        string text = (item.Text ?? "").Replace("&", "").Replace(" ", "");

                        if (name.IndexOf("O2Analyzer",
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                            text.IndexOf("O2Analyzer",
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                            text.IndexOf("O₂Analyzer",
                                StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            item.Visible = false;
                            continue;
                        }

                        ToolStripDropDownItem dropDownItem = item as ToolStripDropDownItem;

                        if (dropDownItem != null)
                        {
                            foreach (ToolStripItem child in dropDownItem.DropDownItems)
                                items.Push(child);
                        }
                    }
                }
                // 261020 lkb TRN N2 발란스 적용
                // 신규 N2 Balance 옵션 사용 시 메인 메뉴 생성
                InitializeN2BalanceMenu();
                // 261020 lkb TRN N2 발란스 적용
                StartN2BalanceRealtimeLog();
                // 261020 lkb TRN N2 발란스 적용
                InitializeN2AnalyzerConnectionStatus();

                // 260519 Moving PSA 옵션
                ApplyMovingPsa();

                //ACM_Apply();
                FTD_Apply();
                ApplyAutoClean();

                _plcPort?.WriteD1530_MotorOverheatSensorEnables();
                _plcPort?.WriteD1541_FMSOperatioinEnables();
                // 260326 jdh 전시회(SMC Flow Rate Controler)
                _plcPort?.WriteD3620_UseSmcFlowRate();

                // 260425 jdh 컨베이어 갯수 추가
                InitializeWritePlcConveyorCount();

                ApplyUseTurningOffTowerLampInManualMode();

                Focus();

                ApplyN70_F92SW();

                RestartLogFileRemover();
                RestartAdditionalLogFileRemovers(); //260819 lkb 로그파일 보관기간

                Debugs.Get.MMI.Enabled = PREF2.Get.DebugLogEnabled;

                // 7.22.19
                ApplyVerifyCvs();

                //ChangeRecipe(PREF.Get().SetCurrentJobFileName.GetFileNameNoExt());

                _isInitialized = true;
                ResizeTopPanel();

                OnGlobalLanguageChanged(Langs.Culture);

                //26.03.28 lkb 전시회
                InitializeEnergySleepOverlay();
                this.Resize += Form1_Resize;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                System.Diagnostics.Process.Start("bartail.exe", Debugs.Get.MMI.GetFilePath());
            }
        }

        // 260425 jdh 컨베이어, 안티컨베이어 갯수 추가
        private void InitializeWritePlcConveyorCount()
        {
            if (_plcPort.IsOpen)
            {
                var conveyorCount = PREF.Get().SetCvwName.Split(',').Length.ToString("X4");
                int antiConveyorCount = 0;
                if (PREF.Get().AcwUsed)
                {
                    antiConveyorCount = PREF.Get().AcwName.Split(',').Length;
                }
                string antiConveyorCountStr = antiConveyorCount.ToString("X4");
                var plc = new Dictionary<DM, string>();
                plc.Add(DM.D3600_ConveyorCount, conveyorCount);
                plc.Add(DM.D3601_AntiConveyorCount, antiConveyorCountStr);
                _plcPort.Write(plc, true);
            }
        }

        private void InitializeProcess_SSMC()
        {
            uiMenu_SSMC.Visible = PREF.Get().SetUseSSMC;
        }

        private void InitializeCommunicationOfUps()
        {
            if (PREF.Get().SetUseUPS && UpsSerialPort == null)
            {
                UpsSerialPort = new UpsSerialPort(this, PREF.Get().SetUPSSequencer);
                UpsSerialPort.BeginCommunication();
            }
        }

        private void InitializeMainDialogs()
        {
            InitializeIoMonitorDialog();

            InitializeElectricConsumptionViewer();

            if (PREF.Get().SetUseFlowMeter)
                InitializeNitrogenConsumptionViewer();
        }

        private void InitializeExtendableMonitorPanel()
        {
            InitializeMonitorPanelOfOperationTimeOrPowerAndFlowmeter();

            InitializeMonitorPanelOfInverter();

            InitializeMonitorPanelOfConveyor();

            if (!PREF.Get().SetAirMode)
                InitializeMonitorPanelOfAir();

            if (PREF.Get().SetShowN2O2UpLow)
                InitializeMonitorPanelOfAirLimit();
        }

        private void InitializeMainMonitorPanel()
        {
            InitializeHeaterLegend();

            InitializeHeaterControls();

            InitializeConveyorControl();

            InitializeScannerControl();

            InitializeInCountPanel();

            InitializeOutCountPanel();

            InitializeLampPanel();
        }

        private void ClearMainLayout()
        {
            uiTopHeaterMonitorPanel.Controls.Clear();
            uiBotHeaterMonitorPanel.Controls.Clear();
            uiExtendableMonitorPanel.Controls.Clear();
            pnlPageDisplay1.Controls.Clear();

            pnlPageDisplay1.Controls.Add(uiTopHeaterMonitorPanel);
            pnlPageDisplay1.Controls.Add(uiBotHeaterMonitorPanel);
        }

        private void InitializeGem1()
        {
            if (!PREF.Get().UseLegacySecsGem)
                return;
            try
            {
                gem = new TSM_Reflow.GEM.GEM(this);
                gem.SetMainButtonClickEventInit(uiMainBot_SECSGEM_Btn_Start, uiMainBot_SECSGEM_Btn_Stop, uiMainBot_SECSGEM_Btn_Local, uiMainBot_SECSGEM_Btn_Offline, uiMainBot_SECSGEM_Btn_Remote);
                gem.gemStart();
            }
            catch
            {
            }
        }

        private void InitializeMonitorPanelOfOperationTimeOrPowerAndFlowmeter()
        {
            if (PREF.Get().SetUseElectricEnergy || PREF.Get().SetUseFlowMeter)
            {
                if (uiWorkingTimeMonitor != null)
                {
                    uiWorkingTimeMonitor.Dispose();
                    uiWorkingTimeMonitor = null;
                }

                uiConsumptionMonitor = new ConsumptionView(PREF.Get().SetUseElectricEnergy, PREF.Get().SetUseFlowMeter, PREF.Get().SetFlowMeterUnit);
                uiConsumptionMonitor.PowerChanged += SMS_ConsumptionPowerChanged;
                uiConsumptionMonitor.FlowChanged += SMS_ConsumptionFlowrateChanged;

                uiExtendableMonitorPanel.Controls.Add(uiConsumptionMonitor);
            }
            else
            {
                if (uiConsumptionMonitor != null)
                {
                    uiConsumptionMonitor.Dispose();
                    uiConsumptionMonitor = null;
                }

                uiWorkingTimeMonitor = new WorkingTimeMonitor();

                uiExtendableMonitorPanel.Controls.Add(uiWorkingTimeMonitor);
            }
        }

        private void InitializeRefreshTimer()
        {
            _refreshTimer.Enabled = !PREF.Get().NotRepaintMainDiaplay;
        }

        private void UpdateStatusOfOmronSerialPort()
        {
            var state = _plcPort?.CommunicationState ?? PLC_COMMUNICATION_STATE.PORT_CLOSED;

            if (_plcPort == null || !_plcPort.IsOpen)
            {
                UpdateUI_SerialPortIntialized();

                if (state == PLC_COMMUNICATION_STATE.NORMAL)
                {
                    state = PLC_COMMUNICATION_STATE.PORT_CLOSED;
                }
            }

            ApplyPlcCommunicationState(state);
        }

        private static void UpdateSvContainer()
        {
            PV.Get.ClearName();

            BMS_NAMES = PREF.Get().SetBlowerName.Split(',')?.Select(x => x.Trim()).ToArray();

            for (int i = 0; i < BMS_NAMES?.Length; i++)
            {
                PV.Get.SetBmsName(i, BMS_NAMES[i]);
            }

            CVS_NAMES = PREF.Get().SetCvsName.Split(',')?.Select(x => x.Trim()).ToArray();

            for (int i = 0; i < CVS_NAMES?.Length; i++)
            {
                PV.Get.SetCvsName(i, CVS_NAMES[i]);
            }

            CVW_NAMES = PREF.Get().SetCvwName.Split(',')?.Select(x => x.Trim()).ToArray();
            if (CVW_NAMES?.All(x => string.IsNullOrEmpty(x)) ?? true)
            {
                CVW_NAMES = null;
            }
            
            for (int i = 0; i < CVW_NAMES?.Length; i++)
            {
                PV.Get.SetCvwName(i, CVW_NAMES[i]);
            }

            PV.Get.HeatZoneCount = PREF.Get().SetZoneNo;
            PV.Get.EntrZoneCount = PREF.Get().SetFrontZoneUse ? 1 : 0;
            PV.Get.CoolZoneCount = PREF.Get().SetCoolNo;
            PV.Get.ExitZoneCount = PREF2.Get.UseExitZone ? 1 : 0;
            PV.Get.UseHZTopOnly = PREF.Get().SetTopTempControlModel;
            PV.Get.UseEZ = PREF.Get().SetFrontZoneUse;
            PV.Get.UseCZ = PREF.Get().SetCoolZoneUse;

            if (PREF.Get().SetBlowerUnit == PREF.BLOWER_HZ)
            {
                PV.Get.BmsUnit = "Hz";
            }
            else if (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM)
            {
                PV.Get.BmsUnit = "rpm";
            }

            if (PREF.Get().SetCvsUnit == PREF.CVS_CM)
            {
                PV.Get.CvsUnit = "cm/min";
            }
            else if (PREF.Get().SetCvsUnit == PREF.CVS_INCH)
            {
                PV.Get.CvsUnit = "inch/min";
            }
            else if (PREF.Get().SetCvsUnit == PREF.CVS_M)
            {
                PV.Get.CvsUnit = "m/min";
            }
            else if (PREF.Get().SetCvsUnit == PREF.CVS_mm)
            {
                PV.Get.CvsUnit = "mm/min";
            }
        }

        private void InitializeAntiWarp()
        {
        }

        private void InitializeOutCountPanel()
        {
            uiOutCountDisplay = new PcbCountMonitor(this, PREF.Get().SetPWBMonitor);
            uiOutCountDisplay.ValueChanged += new Action(SMS_PCBChanged);

            pnlPageDisplay1.Controls.Add(uiOutCountDisplay);
        }

        private void InitializeInCountPanel()
        {
            uiInCountDisplay = new PcbCountMonitor(this, PREF.Get().SetPWBMonitor);
            uiInCountDisplay.ValueChanged += new Action(SMS_PCBChanged);

            pnlPageDisplay1.Controls.Add(uiInCountDisplay);
        }

        private void InitializeMonitorPanelOfAirLimit()
        {
            if (uiAirLimitMonitor != null)
            {
                uiAirLimitMonitor.Dispose();
                uiAirLimitMonitor = null;
            }
            uiAirLimitMonitor = new AirLimitMonitor(this);

            uiExtendableMonitorPanel.Controls.Add(uiAirLimitMonitor);
        }

        private void InitializeMonitorPanelOfAir()
        {
            CtrN2View = new NitrogenMonitor(this, IsN2(), IsPPM());
            //uiNitrogenMonitor.ValueChanged += new Action(SMS_AIRChanged);
            CtrN2View.ModeChanged += new EventHandler(nitrogenPanel_ModeChanged);
            CtrN2View.ChangedAirPV += uiOvenPanel_ChangedAirPV;

            uiExtendableMonitorPanel.Controls.Add(CtrN2View);
        }

        private void InitializeMonitorPanelOfConveyor()
        {
            CtrConveyorInfoView = new ConveyorMonitor(this);
            //uiConveyorMonitor.ValueChanged_CVS += new Action(SMS_CVSChanged);
            //uiConveyorMonitor.ValueChanged_CVW += new Action(SMS_CVWChanged);
            CtrConveyorInfoView.ChangedCvSpeedPV += uiConveyerPanel_ChangedCvSpeedPV;
            CtrConveyorInfoView.ChangedCvSpeedSV += uiConveyerPanel_ChangedCvSpeedSV;
            CtrConveyorInfoView.ChangedCvWidthPV += uiConveyerPanel_ChangedCvWidthPV;
            CtrConveyorInfoView.ChangedCvWidthSV += uiConveyerPanel_ChangedCvWidthSV;

            uiExtendableMonitorPanel.Controls.Add(CtrConveyorInfoView);
        }

        private void InitializeMonitorPanelOfInverter()
        {
            uiInverterMonitor = new InverterMonitor(this);
            //uiInverterMonitor.ValueChanged += new Action(SMS_BMSChanged);

            uiExtendableMonitorPanel.Controls.Add(uiInverterMonitor);
        }

        private void ActivateMenuItems()
        {
            uiMenu_ProductionControl_MotorSensorStatus.Visible = PREF.Get().SetUseMotorSensor;
            uiMenu_ProductionControl_Power.Visible = PREF.Get().SetUseElectricEnergy;
            uiMenu_ProductionControl_Flowrate.Visible = PREF.Get().SetUseFlowMeter;
            uiMenu_ProductionControl_HOLogViewer.Visible = PREF2.Get.HO_Enabled;
            uiMenu_ProductionControl_BMLogViewer.Visible = PREF2.Get.UseRPMS;

            MnuShowSecsGem.Visible = PREF.Get().UseLegacySecsGem;
            uiMenu_ProductionControl_IODisplay.Visible = PREF.Get().SetShowIOMonitor;
            uiMainTop_Btn_UPS.Visible = PREF.Get().SetUseUPS;

            uiMenu_Environment_Lubrication.Visible = PREF.Get().SetLubication;

            BtnShowLubrication.Visible = PREF.Get().SetLubication;

            uiMenu_MultiTasking.ForeColor = PREF.Get().IsSetNavigatorMode ? System.Drawing.Color.Green : System.Drawing.Color.Black;

            uiMainTop_Tbx_Type.Text = PREF.Get().SetType;

            //TsbAutoPSA_BuiltInPSA.Visible = PREF.Get().UsePSATuning;
            if (TslPSAO2Purity != null) TslPSAO2Purity.Visible = PREF.Get().UsePSA;//PREF.Get().UsePSATuning;
            if (TslPSASwingTime != null) TslPSASwingTime.Visible = PREF.Get().UsePSA;//PREF.Get().UsePSATuning;
            if (TslMovingPSAO2Purity != null) TslMovingPSAO2Purity.Visible = false;
            if (TslMovingPSASwingTime != null) TslMovingPSASwingTime.Visible = PREF2.Get.UseMovingPSA;
        }

        private void InitializeHeaterControllerChannels()
        {
            if (PREF.Get().SetHardwareChannelAssigns.Length != uiEntireGuages.Count)
            {
                var vv = new int[uiEntireGuages.Count];
                for (int i = 0; i < vv.Length; i++)
                {
                    vv[i] = i;
                }
                PREF.Get().SetHardwareChannelAssigns = vv;
                PREF.Set();
            }
        }

        private void InitializeHeaterLegend()
        {
            if (PREF.Get().SetShowLegend)
            {
                uiLegendPanel = GetLegendPanel();
                uiLegendGauge = GetLegendThermometer();
                uiLegendTitle = GetLegendLabel();

                uiLegendPanel.Controls.Add(uiLegendTitle);
                uiLegendPanel.Controls.Add(uiLegendGauge);

                pnlPageDisplay1.Controls.Add(uiLegendPanel);
            }
        }

        private void InitializeTemperatureOffset()
        {
            uiMainTop_Btn_TmpOffset.Visible = PREF.Get().SetTempOffsetSW;

            if (PREF.Get().SetTempOffsetSW)
            {
                _plcPort?.Upload_TmpOffset();
                Debugs.Get.MMI.Info("It has been completed to apply the temperature offset of the preference.");
            }
        }

        private void InitializeJungNamElectrics()
        {
            if (PREF.Get().DisableBuzzer)
                DisableUiBtn_ClearBuzzer();
            else
                EnableUiBtn_ClearBuzzer();
        }

        private void InitializeLGI()
        {
            InvisibleCoolSv(PREF.Get().IsCoolSvInvisible);
        }

        private void InitializeKSH()
        {
            uiMenu_PLCCheck.Visible = PREF.Get().DidNewPlcCheckUse;

            if (PREF.Get().UseKSH)
            {
                _kyungsin = new opt.Kyungsin.KyungsinHoldings(opt.Kyungsin.KyungsinHoldings.Mode.DEFAULT, 0, 2);
            }
        }

        private void uiConveyerPanel_ChangedCvWidthSV(object arg1, int t1, float t2)
        {
            //SV_CVW_Changed?.Invoke( arg1, t1, t2 );
        }

        private void uiConveyerPanel_ChangedCvWidthPV(object arg1, int t1, float t2)
        {
            //PV_CVW_Changed?.Invoke( arg1, t1, t2 );
        }

        private void uiConveyerPanel_ChangedCvSpeedSV(object arg1, int t1, float t2)
        {
            //if(_FDC2 == null)
            //    return;

            //if(t1 == 0)
            //    _FDC2.SvCvs1 = t2;
            //else
            //    _FDC2.SvCvs2 = t2;

            //_sbj_sse_fdc2.Notify();

            //SV_CVS_Changed?.Invoke( arg1, t1, t2 );
        }

        private void uiConveyerPanel_ChangedCvSpeedPV(object arg1, int t1, float t2)
        {
            //if(_FDC2 == null)
            //    return;

            //if(t1 == 0)
            //    _FDC2.PvCvs1 = t2;
            //else
            //    _FDC2.PvCvs2 = t2;

            //_sbj_sse_fdc2.Notify();

            //PV_CVS_Changed?.Invoke( arg1, t1, t2 );
        }

        private void uiOvenPanel_ChangedAirPV(object arg1, int t1)
        {
            //if(_FDC2.IsNotNull())
            //{
            //    _FDC2.PvO2 = (float)t1;
            //}
        }

        private void ResumeMainLayout()
        {
            this.uiMainMenuStrip.ResumeLayout(false);
            this.uiMainMenuStrip.PerformLayout();
            this.uiMainMid.Panel1.ResumeLayout(false);
            this.uiMainMid.Panel2.ResumeLayout(false);
            this.uiMainMid.ResumeLayout(false);
            this.uiMainMidTop.Panel1.ResumeLayout(false);
            this.uiMainMidTop.Panel2.ResumeLayout(false);
            this.uiMainMidTop.ResumeLayout(false);
            this.uiMainMidTop_Notice1.ResumeLayout(false);
            this.uiMainMidTop_Notice1.PerformLayout();
            this.uiMainMidTop_Panel_Lamp.ResumeLayout(false);
            this.uiMainMidTop_Notice2.ResumeLayout(false);
            this.uiMainMidTop_Notice2.PerformLayout();
            this.uiMainMidBot.Panel1.ResumeLayout(false);
            this.uiMainMidBot.Panel2.ResumeLayout(false);
            this.uiMainMidBot.ResumeLayout(false);
            this.pnlPageDisplay1.ResumeLayout(false);
            this.uiMainToolStrip.ResumeLayout(false);
            this.uiMainToolStrip.PerformLayout();
            this.uiMainBot_Panel.ResumeLayout(false);
            this.uiMainBot.ResumeLayout(false);
            this.uiMainBot_SecsGemStatusBar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void SuspendMainLayout()
        {
            this.uiMainMenuStrip.SuspendLayout();
            this.uiMainMid.Panel1.SuspendLayout();
            this.uiMainMid.Panel2.SuspendLayout();
            this.uiMainMid.SuspendLayout();
            this.uiMainMidTop.Panel1.SuspendLayout();
            this.uiMainMidTop.Panel2.SuspendLayout();
            this.uiMainMidTop.SuspendLayout();
            this.uiMainMidTop_Notice1.SuspendLayout();
            this.uiMainMidTop_Panel_Lamp.SuspendLayout();
            this.uiMainMidTop_Notice2.SuspendLayout();
            this.uiMainMidBot.Panel1.SuspendLayout();
            this.uiMainMidBot.Panel2.SuspendLayout();
            this.uiMainMidBot.SuspendLayout();
            this.pnlPageDisplay1.SuspendLayout();
            this.uiMainToolStrip.SuspendLayout();
            this.uiMainBot_Panel.SuspendLayout();
            this.uiMainBot.SuspendLayout();
            this.uiMainBot_SecsGemStatusBar.SuspendLayout();
            this.SuspendLayout();
        }

        private void InitializeScannerControl()
        {
            if (PREF.Get().SetUseScanner)
            {
                int scannercount = PREF.Get().SetPWBMonitor > 1 ? 2 : PREF.Get().SetPWBMonitor;

                if (scannercount > 0)
                {
                    uiBarcodeMonitor = new Label[scannercount];

                    for (int i = 0; i < uiBarcodeMonitor?.Length; i++)
                    {
                        pnlPageDisplay1.Controls.Add(uiBarcodeMonitor[i] = new Label());
                    }
                }
            }
        }

        private void InitializeConveyorControl()
        {
            // 261130 lkb
            // 시스템 설정 적용 시 PCB 모니터링 객체는 재생성되지만
            // 기존 PV의 PCB 존재 상태 및 수량이 남아있는 문제 수정
            Array.Clear(PV.Get.PcbExists, 0, PV.Get.PcbExists.Length);
            Array.Clear(PV.Get.PcbExistingCounts, 0, PV.Get.PcbExistingCounts.Length);

            if (PREF.Get().SetPWBMonitor < 1)
                return;

            uiPcbMotionView = new PCBMotionView[PREF.Get().SetPWBMonitor];

            for (int i = 0; i < uiPcbMotionView?.Length; i++)
            {
                uiPcbMotionView[i] = new PCBMotionView(i, PREF.Get().SetDirectionLeftToRight);
                uiPcbMotionView[i].ConveyorLength = _conveyorLength;

                if (i == 0 || i == 1)
                    uiPcbMotionView[i].ConveyorLength = 0;
                else
                    uiPcbMotionView[i].ConveyorLength = 0;

                uiPcbMotionView[i].PcbLoaded += uiConveyor_PcbLoaded;
                uiPcbMotionView[i].PcbUnloaded += uiConveyor_PcbUnloaded;
                uiPcbMotionView[i].PcbExists += ConveyorControl_PcbExits;

                pnlPageDisplay1.Controls.Add(uiPcbMotionView[i]);
            }
        }

        private void ConveyorControl_PcbExits(object s, int laneIdx, bool pcbExists)
        {
            PV.Get.PcbExists[laneIdx] = pcbExists;
            PV.Get.PcbExistingCounts[laneIdx] = uiPcbMotionView[laneIdx]?.GetPcbCount() ?? 0;
            var pcbExistsAllLane = uiPcbMotionView?.Any(x => x.IsPcbExists()) ?? false;
            OnPcbExists(pcbExistsAllLane);

            //if( PREF2.Get().Opt_DisableAutoStopWhenPcbExists )
            //{
            //    uiMainBot_Btn_RunAutoStop.Enabled = !PV.Get.PcbExistsAll;
            //    uiMenu_Run_AutoStop.Enabled = !pcbExistsAllLane;
            //}
        }

        private void InitializeHeaterControls()
        {
            HEAT_NUMBER = PREF.Get().SetZoneNo; // 설
            COOL_NUMBER = PREF.Get().SetCoolNo;

            GaugeHeatZone = new Thermometer[HEAT_NUMBER * 2];
            uiHeatTitles = new Label[HEAT_NUMBER * 2];

            LblRPMS_Initial();
            InitializeLblHoMonitors();

            if (COOL_NUMBER > 0)
            {
                GaugeCoolZone = new Thermometer[COOL_NUMBER];
                uiCoolTitles = new Label[COOL_NUMBER];

                UiMainMid_PnlModeAndTime = new ModeDisplayControl();
                UiMainMid_PnlModeAndTime.SetForwardDirection(PREF.Get().SetDirectionLeftToRight);
                UiMainMid_PnlModeAndTime.BorderStyle = BorderStyle.Fixed3D;
                UiMainMid_PnlModeAndTime.FmsTmpMntAlarmed += UiView_ModelPanel_FmsTmpMntAlarmed;
                pnlPageDisplay1.Controls.Add(UiMainMid_PnlModeAndTime);
            }

            for (int i = 0; i < PREF2.Get.CountExitZone; i++)
            {
                LblExitZoneGaugeName = new Label();
                GaugeExitZone = new Thermometer();
            }

            // UI는 전부 다 생성시켜야 한다.
            #region Initialize uiEntireGuages.
            if (uiEntireGuages == null)
            {
                uiEntireGuages = new List<Thermometer>();
            }
            else
            {
                uiEntireGuages.Clear();
            }
            #endregion

            RPMS_LblEntireTitles_Initial();

            ImageType type = getImageType(PREF.Get().SetImageType);

            #region Heating zones.
            bool isTop = false;

            for (int i = 0; i < GaugeHeatZone?.Length; i++)
            {
                isTop = i % 2 == 0;

                InitializeGauge_HeatZone(isTop, type, i);
                uiHeatLabels_Init(isTop, i);

                if (PREF.Get().SetTopTempControlModel)
                {
                    if (isTop)
                    {
                        uiEntireGuages.Add(GaugeHeatZone[i]);
                        RPMS_LblEntireTiles_Add(uiHeatTitles[i]);
                    }
                }
                else
                {
                    uiEntireGuages.Add(GaugeHeatZone[i]);
                    RPMS_LblEntireTiles_Add(uiHeatTitles[i]);
                }
            }
            #endregion
            #region An entry zone.
            if (PREF.Get().SetFrontZoneUse)
            {
                InitializeGauge_EntryZone(type);
                uiFrontLabel_Init();
                if (PREF.Get().SetFrontZoneUse)
                {
                    uiEntireGuages.Add(GaugeEntryZone);
                    RPMS_LblEntireTiles_Add(uiFrontTitle);
                }
            }
            #endregion
            #region Cooling zones.
            for (int i = 0; i < GaugeCoolZone?.Length; i++)
            {
                InitializeGauge_CoolZone(type, i);
                uiCoolLabels_Init(i);
                if (PREF.Get().SetCoolZoneUse)
                {
                    uiEntireGuages.Add(GaugeCoolZone[i]);
                }
                RPMS_LblEntireTiles_Add(uiCoolTitles[i]);
            }
            #endregion
            if (PREF2.Get.UseExitZone)
            {
                LblExitZoneName_Init();
                InitializeGauge_ExitZone(type);
                uiEntireGuages.Add(GaugeExitZone);

            }

            tmpDecimalPointList = Enumerable.Repeat(0f, uiEntireGuages.Count).ToList();

            Data.DecimalPointable.Get().USE = PREF.Get().useTmpWithDecimalPoint;

            Data.Temperature1 t1 = Data.Temperature1.Get();
            t1.SVs = new int[32];
            t1.PVs = new float[32];
            t1.LoWarning = _tmpWarnings[0];
            t1.UpWarning = _tmpWarnings[1];
            t1.LoError = _tmpLimits[1];
            t1.UpError = _tmpLimits[0];

            InitializeHeaterControllerChannels();
        }

        private void DisposeFrmAdvancedSettingDialog()
        {
            if (FrmAdvancedSettingDialog != null)
            {
                FrmAdvancedSettingDialog?.Close();
                FrmAdvancedSettingDialog.Applied -= FrmAdvancedSettingDialog_Applied;
                FrmAdvancedSettingDialog.BtnEditSleep1Clicked -= SleepMode_ShowEditSleep1File;
                FrmAdvancedSettingDialog.BtnEditSleep2Clicked -= SleepMode_ShowEditSleep2File;
                FrmAdvancedSettingDialog?.Dispose();
                FrmAdvancedSettingDialog = null;
            }
        }

        private void ShowDialog_FrmAdvancedSettingDialog()
        {
            DisposeFrmAdvancedSettingDialog();

            if (FrmAdvancedSettingDialog == null)
            {
                FrmAdvancedSettingDialog = new AdvancedForm(this);
                FrmAdvancedSettingDialog.Applied += FrmAdvancedSettingDialog_Applied;
                FrmAdvancedSettingDialog.BtnEditSleep1Clicked += SleepMode_ShowEditSleep1File;
                FrmAdvancedSettingDialog.BtnEditSleep2Clicked += SleepMode_ShowEditSleep2File;
                FrmAdvancedSettingDialog.ShowDialog(this);
            }
        }

        private void FrmAdvancedSettingDialog_Applied(object s, params object[] e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new TDelegate<object, object[]>(FrmAdvancedSettingDialog_Applied), s, e);
            }
            else
            {
                LblRPMS_SettingChanged();
                HideLblHoMonitors();

                SleepMode_OnSleepModeSettingChanged();

                //ACM_OnSettingChanged();
            }
        }

        private void FrmAdvancedSettingDialog_UpdateUI()
        {
            FrmAdvancedSettingDialog?.SetEnabledCalibrationButtons();
        }

        private void DisposeStepOperationDialog()
        {
            if (uiStepOperationDialog != null)
            {
                uiStepOperationDialog.Dispose();
                uiStepOperationDialog = null;
            }
        }

        private void ShowStepOperationDialog()
        {
            if (uiStepOperationDialog != null)
            {
                uiStepOperationDialog.Dispose();
                uiStepOperationDialog = null;
            }
            if (uiStepOperationDialog == null)
            {
                uiStepOperationDialog = new ManualOperationForm(this, _o2Analyzer);
                uiStepOperationDialog.D37HeaterPowerOn = D37_Switch;
                uiStepOperationDialog.D38HeaterPowerOn = D38_Switch;
                uiStepOperationDialog.OperateValue = D36_Switch;
                uiStepOperationDialog.N2InnerPurity = D1005N2InnerPurity;
                uiStepOperationDialog.InitializeManualOperationForm();
                uiStepOperationDialog.ShowDialog(this);
            }
        }

        private void ShowNitrogenConsumptionViewer()
        {
            if (uiNitrogenConsumptionViewer == null)
            {
                uiNitrogenConsumptionViewer = new NitrogenConsumptionViewer(this);
            }
            if (!uiNitrogenConsumptionViewer.Visible)
            {
                uiNitrogenConsumptionViewer.Initialize();
                uiNitrogenConsumptionViewer.ShowDialog(this);
            }
        }

        private void DisposeNitrogenConsumptionViewer()
        {
            if (uiNitrogenConsumptionViewer != null)
            {
                uiNitrogenConsumptionViewer.Dispose();
                uiNitrogenConsumptionViewer = null;
            }
        }

        private void InitializeNitrogenConsumptionViewer()
        {
            if (uiNitrogenConsumptionViewer == null)
            {
                uiNitrogenConsumptionViewer = new NitrogenConsumptionViewer(this);
            }
        }

        private void D4600_161CH_D4900_61CH_NitrogenConsumption(int address, string message)
        {
            if (uiNitrogenConsumptionViewer != null &&
                address != (int)DM.D4170_ResetAccumulatedPower &&
                address != (int)DM.D4171_ResetAccumulatedFlow)
            {
                int addIncrease = address >= (int)DM.D4900_AccumulatedFlow_Day01 ? 2 : 4; //월데이터 부터 4word
                int ad1 = 0;
                for (int i = 0; i < message.Length; i += (addIncrease * 4))
                {
                    try
                    {
                        int add = address + ad1;
                        ad1 += addIncrease;
                        uiNitrogenConsumptionViewer.UpdateData(add, SwapmemoryToULong(message.Substring(i, (addIncrease * 4))));
                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.MMI.Error(ex);
                    }
                }
            }
        }

        private void InitializeIoMonitorDialog()
        {
            if (uiIoMonitorDialog == null)
            {
                uiIoMonitorDialog = new IoMonitorForm(this);
            }
        }

        private void ShowIoMonitor()
        {
            if (uiIoMonitorDialog != null)
            {
                uiIoMonitorDialog.Close();
                uiIoMonitorDialog.Dispose();
                uiIoMonitorDialog = null;
            }
            uiIoMonitorDialog = new IoMonitorForm(this);
            uiIoMonitorDialog.ShowDialog(this);
        }

        private void InitUI_TCStabilizing()
        {
            if (uiDisp_TCStabilizing == null)
            {
                uiDisp_TCStabilizing = new ToolStripLabel()
                {
                    Visible = false,
                    Text = "TC",
                    Font = new Font("Malgun Gothic", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.Black,
                    BackColor = Color.DarkRed,
                    ToolTipText = $"TC Stabilizing",
                    AutoSize = false,
                    Size = new Size(40, 35),
                    Margin = new Padding(2),
                };
                if (!uiMainToolStrip.Items.Contains(uiDisp_TCStabilizing))
                {
                    uiMainToolStrip.Items.Add(uiDisp_TCStabilizing);
                }
            }

            uiDisp_TCStabilizing.Visible = PREF2.Get.EnableDisplay_TC;
        }

        private void DisposeUI_TCStabilizing()
        {
            if (uiDisp_TCStabilizing != null)
            {
                if (uiMainToolStrip.Items.Contains(uiDisp_TCStabilizing))
                {
                    uiMainToolStrip.Items.Remove(uiDisp_TCStabilizing);
                }
                uiDisp_TCStabilizing.Dispose();
                uiDisp_TCStabilizing = null;
            }
        }

        private void UpdateUI_TCStabilizing()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(UpdateUI_TCStabilizing));
            }
            else
            {
                if (uiDisp_TCStabilizing != null)
                {
                    var on = PV.Get.IsTempStabilized;

                    uiDisp_TCStabilizing.BackColor = on ? Color.ForestGreen : Color.DarkRed;
                    uiDisp_TCStabilizing.ForeColor = on ? Color.White : Color.Black;
                    //uiDisp_TCStabilizing.Text = on ? "O" : "X";
                }
            }
        }

        private void InitUI_N2Stabilizing()
        {
            if (uiDisp_N2Stabilizing == null)
            {
                uiDisp_N2Stabilizing = new ToolStripLabel()
                {
                    Visible = false,
                    Text = "N2",
                    Font = new Font("Malgun Gothic", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.Black,
                    BackColor = Color.DarkRed,
                    ToolTipText = $"N2 Stabilizing",
                    AutoSize = false,
                    Size = new Size(40, 35),
                    Margin = new Padding(2),
                };
                if (!uiMainToolStrip.Items.Contains(uiDisp_N2Stabilizing))
                {
                    uiMainToolStrip.Items.Add(uiDisp_N2Stabilizing);
                }
            }

            uiDisp_N2Stabilizing.Visible = PREF2.Get.EnableDisplay_N2;
        }

        private void DisposeUI_N2Stabilizing()
        {
            if (uiDisp_N2Stabilizing != null)
            {
                if (uiMainToolStrip.Items.Contains(uiDisp_N2Stabilizing))
                {
                    uiMainToolStrip.Items.Remove(uiDisp_N2Stabilizing);
                }
                uiDisp_N2Stabilizing.Dispose();
                uiDisp_N2Stabilizing = null;
            }
        }


        private void UpdateUI_N2Stabilizing()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(UpdateUI_N2Stabilizing));
            }
            else
            {
                if (uiDisp_N2Stabilizing != null)
                {
                    var on = PV.Get.IsN2Stabilized;

                    uiDisp_N2Stabilizing.BackColor = on ? Color.ForestGreen : Color.DarkRed;
                    uiDisp_N2Stabilizing.ForeColor = on ? Color.White : Color.Black;
                    //uiDisp_N2Stabilizing.Text = on ? "O" : "X";
                }
            }
        }

        private void InitializeElectricConsumptionViewer()
        {
            if (PREF.Get().SetUseElectricEnergy)
            {
                if (uiElectricConsumptionViewer == null)
                {
                    uiElectricConsumptionViewer = new ElectricConsumptionViewer(this);
                }
            }
        }

        private void DisposeElectricConsumptionViewer()
        {
            if (uiElectricConsumptionViewer != null)
            {
                uiElectricConsumptionViewer.Dispose();
                uiElectricConsumptionViewer = null;
            }
        }

        private void ShowElectricConsumptionViewer()
        {
            if (uiElectricConsumptionViewer == null)
            {
                uiElectricConsumptionViewer = new ElectricConsumptionViewer(this);
            }
            if (!uiElectricConsumptionViewer.Visible)
            {
                uiElectricConsumptionViewer.Intialize();
                uiElectricConsumptionViewer.ShowDialog(this);
            }
        }

        private void D4300_201CH_D4800_61CH_ElectricConsumption(int address, string message)
        {
            if (uiElectricConsumptionViewer != null &&
                address != (int)DM.D4170_ResetAccumulatedPower &&
                address != (int)DM.D4171_ResetAccumulatedFlow)
            {
                int addIncrease = address >= 4800 ? 2 : 4; //월데이터 부터 4word
                int ad1 = 0;
                for (int i = 0; i < message.Length; i += (addIncrease * 4))
                {
                    try
                    {
                        int add = address + ad1;
                        ad1 += addIncrease;
                        uiElectricConsumptionViewer.UpdateData(add, SwapmemoryToULong(message.Substring(i, (addIncrease * 4))));
                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.MMI.Error(ex);
                    }
                }
            }
        }

        private System.Timers.Timer _TemperatureStabilizationDelayCheckTimer;
        // 260601 jdh
        private REFLOW_MODE CurrentMode;

        private void InitTemperatureStabilizationDelayCheckTimer()
        {
            if (PREF2.Get.TemperatureStabilizationDelayCheckTimeMinutes <= 0)
            {
                return;
            }

            if (_TemperatureStabilizationDelayCheckTimer == null)
            {
                _TemperatureStabilizationDelayCheckTimer = new System.Timers.Timer();
                _TemperatureStabilizationDelayCheckTimer.AutoReset = false;
                _TemperatureStabilizationDelayCheckTimer.Interval = PREF2.Get.TemperatureStabilizationDelayCheckTimeMinutes * 60000;
                _TemperatureStabilizationDelayCheckTimer.Elapsed += TemperatureStabilizationDelayCheckTimer_Elapsed;
            }
        }

        private void DisposeTemperatureStabilizationDelayCheckTimer()
        {
            if (_TemperatureStabilizationDelayCheckTimer != null)
            {
                _TemperatureStabilizationDelayCheckTimer.Stop();
                _TemperatureStabilizationDelayCheckTimer.Elapsed -= TemperatureStabilizationDelayCheckTimer_Elapsed;
                _TemperatureStabilizationDelayCheckTimer.Dispose();
                _TemperatureStabilizationDelayCheckTimer = null;
            }
        }

        private void TemperatureStabilizationDelayCheckTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            // 260601 jdh 일정 시간이 흐른후, Auto에 안정화가 안되어있을 경우 알람 발생
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    TemperatureStabilizationDelayCheckTimer_Elapsed(sender, e);
                }));
                return;
            }

            if (CurrentMode == REFLOW_MODE.AUTO && !PV.Get.DMemory[(int)DM.D41_SWITCH].IsBitOn(13))
            {
                WriteAlarm4(02);
            }
        }

        private void StartTemperatureStabilizationDelayCheckTimer()
        {
            if (PREF2.Get.TemperatureStabilizationDelayCheckTimeMinutes <= 0)
            {
                return;
            }

            InitTemperatureStabilizationDelayCheckTimer();

            _TemperatureStabilizationDelayCheckTimer.Stop();
            _TemperatureStabilizationDelayCheckTimer.Interval = PREF2.Get.TemperatureStabilizationDelayCheckTimeMinutes * 60000;
            _TemperatureStabilizationDelayCheckTimer.Start();
        }

        private void StopTemperatureStabilizationDelayCheckTimer()
        {
            _TemperatureStabilizationDelayCheckTimer?.Stop();
        }

        private void menuShowMainLogs_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Debugs.Get.MMI.GetFilePath());
            }
            catch (Exception ex)
            {
                Logs.Get.SKHIC.Error(ex);
            }
        }

        private void menuShowPlcLogs_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Debugs.Get.OmronPLC1.GetFilePath());
            }
            catch (Exception ex)
            {
                Logs.Get.SKHIC.Error(ex);
            }
        }

        private void MnuShowNoticeLog_Click(object sender, EventArgs e)
        {
            try
            {
                Debugs.Get.MMINotice.ShowLog();
            }
            catch (Exception ex)
            {
                Logs.Get.SKHIC.Error(ex);
            }
        }
        public Alarm[] AlarmLevels { get; set; }
        private bool _isPopAlarmed;
        private bool _isAlarmed = false;

        private const int AL_D43_00 = 0; // Level Address 180
        private const int AL_D43_01 = 1; // 181
        private const int AL_D43_02 = 2; //182
        private const int AL_D43_04 = 4; //184
        private const int AL_D43_05 = 5;
        private const int AL_D43_06 = 6;
        private const int AL_D43_07 = 7;
        private const int AL_D43_08 = 8;
        private const int AL_D43_09 = 9;
        private const int AL_D43_11 = 11;
        private const int AL_D43_12 = 12;
        private const int AL_D44_00 = 16;
        private const int AL_D44_02 = 18;
        private const int AL_D44_05 = 21;
        private const int AL_D44_08 = 24;
        private const int AL_D44_09 = 25;
        private const int AL_D44_10 = 26;
        private const int AL_D44_11 = 27;
        private const int AL_D44_12 = 28;
        private const int AL_D44_13 = 29;
        private const int AL_D1201 = 32;
        private const int AL_D1204 = 33;

        private static readonly int RS232_COMMUNICATION_ERROR = 50;

        public static readonly int RPPM_ERROR = 19;
        public static readonly int MOTOR_STOP_ERROR = 20;
        public static readonly int SCANNER_ERROR = 21;

        public static int NEW_NOTIFY = REF.B11;
        public static int NEW_WARNING = REF.B12;
        public static int NEW_CIRTICAL = REF.B13;
        public static int NEW_CIRTICAL_A = REF.B14;

        public static int NEW_LAMP_R = REF.B11;
        public static int NEW_LAMP_Y = REF.B12;
        public static int NEW_LAMP_G = REF.B13;

        public static int DISABLED = REF.B00; // 2015-06-24, Revised by KMH.
        public static int NOTIFY = REF.B01;
        public static int WARNING = REF.B02;
        public static int CIRTICAL = REF.B03;
        public static int CIRTICAL_A = REF.B05;

        public static int LAMP_Y = REF.B08;
        public static int LAMP_G = REF.B09;
        public static int LAMP_R = REF.B10;

        public enum ALLV
        {
            B00_DISABLED = 0,
            B01_NOTIFY,
            B02_WARNING,
            B03_CIRITICAL,
            B04_,
            B05_CIRITICAL_A,
            B06_,
            B07_,
            B08_Y,
            B09_G,
            B10_R,
            B11_NEW_R,
            B12_NEW_Y,
            B13_NEW_G,
            B14_,
            B15_,
        }

        public enum NEW_ALLV
        {
            NEW_NOTIFY = 11,
            NEW_WARNING,
            NEW_CIRTICAL,
            NEW_CIRTICAL_A,
        }

        private AlarmMessageDialog uiErrorDialog;

        /// <summary>
        /// 알람 상태 업데이트
        /// </summary>
        public void UpdateAlarmState()
        {
            _isPopAlarmed = false;
            _AlarmTowerLampState = -1;
            _isAlarmed = false;

            var message = "";

            var oldAlarmState = Subject.GetInstance().IsAlarmOccur;

            CheckAlarms1(ref message);
            CheckAlarms2(ref message);

            Alarm_CheckMotorError(ref message);
            Alarm_CheckScannerError(ref message);
            AL_CheckCommunicationError(ref message);

            CheckAlarms3(ref message);
            CheckAlarms4(ref message);

            // 261107 jdh 알람5 추가
            CheckAlarms5(ref message);

            PV.Get.IsAlarmed = _isAlarmed;

            SMS_SendAlarm(message);

            LGE_NotifyAlarmReset();

            ShowTowerLamp(true);

            DisplayAlarmMessage(BuildPlcCommunicationAlarmMessage(message));
        }

        private void CheckAlarms1(ref string message)
        {
            for (int i = 0; i < 16; i++)
            {
                switch (i)
                {
                    case 0:
                        if (AlarmLevels[0].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 1:
                        if (AlarmLevels[1].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 2:
                        if (AlarmLevels[2].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 4:
                        if (AlarmLevels[3].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 5:
                        if (AlarmLevels[4].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 6:
                        if (AlarmLevels[5].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 7:
                        if (AlarmLevels[6].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], ShouldReportTemperatureLimitAlarm(_D43_AlarmOutput, i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 8:
                        if (AlarmLevels[8].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], ShouldReportTemperatureLimitAlarm(_D43_AlarmOutput, i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 9:
                        if (AlarmLevels[10].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 11:
                        if (AlarmLevels[11].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 12:
                        if (AlarmLevels[12].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        }
                        break;
                    default:
                        _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i], _D43_AlarmOutput.IsBitOn(i), i, ref message, false, ref _isAlarmed);
                        break;
                }
            }
        }

        private void CheckAlarms2(ref string message)
        {
            for (int i = 0; i < 16; i++)
            {
                switch (i)
                {
                    case 11:
                        if (AlarmLevels[7].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], ShouldReportTemperatureLimitAlarm(_D44_AlarmOutput, i), i + 16, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 12:
                        if (AlarmLevels[9].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], ShouldReportTemperatureLimitAlarm(_D44_AlarmOutput, i), i + 16, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 0:
                        if (AlarmLevels[13].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], _D44_AlarmOutput.IsBitOn(i), i + 16, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 2:
                        if (AlarmLevels[14].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], _D44_AlarmOutput.IsBitOn(i), i + 16, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 13:
                        if (AlarmLevels[15].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], _D44_AlarmOutput.IsBitOn(i), i + 16, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 8:
                        if (AlarmLevels[16].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], _D44_AlarmOutput.IsBitOn(i), i + 16, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 9:
                        if (AlarmLevels[17].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], _D44_AlarmOutput.IsBitOn(i), i + 16, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 10:
                        if (AlarmLevels[18].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], _D44_AlarmOutput.IsBitOn(i), i + 16, ref message, false, ref _isAlarmed);
                        }
                        break;
                    case 5:
                        if (AlarmLevels[19].Enabled)
                        {
                            _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], _D44_AlarmOutput.IsBitOn(i), i + 16, ref message, true, ref _isAlarmed);
                        }
                        break;
                    default:
                        _isPopAlarmed |= GetErrorMessage(Alarms.Get()[i + 16], _D44_AlarmOutput.IsBitOn(i), i + 16, ref message, false, ref _isAlarmed);
                        break;
                }
            }
        }

        private bool ShouldReportTemperatureLimitAlarm(int alarmOutput, int bit)
        {
            return !_temperatureLimitAlarmsSuppressed && alarmOutput.IsBitOn(bit);
        }

        private bool HasTemperatureLimitAlarm()
        {
            return _D43_AlarmOutput.IsBitOn(7)
                || _D43_AlarmOutput.IsBitOn(8)
                || _D44_AlarmOutput.IsBitOn(11)
                || _D44_AlarmOutput.IsBitOn(12);
        }

        private void SuppressTemperatureLimitAlarmsUntilRestabilized(string reason, bool waitForAlarmReset = false)
        {
            _temperatureLimitAlarmsSuppressed = true;
            _temperatureLimitAlarmResetPending = waitForAlarmReset;
            _temperatureStabilizationReleaseRequired = !waitForAlarmReset && PV.Get.IsTempStabilized;

            Debugs.Get.MMI?.Info($"온도 재안정화 전 상/하한 알람 감시 보류 ({reason})");
        }

        private void UpdateTemperatureLimitAlarmSuppression(bool isTemperatureStabilized)
        {
            if (!_temperatureLimitAlarmsSuppressed)
            {
                return;
            }

            if (_temperatureLimitAlarmResetPending)
            {
                if (HasTemperatureLimitAlarm())
                {
                    return;
                }

                _temperatureLimitAlarmResetPending = false;
                Debugs.Get.MMI?.Info("온도 상/하한 알람 리셋 확인");
            }

            if (_temperatureStabilizationReleaseRequired)
            {
                if (!isTemperatureStabilized)
                {
                    _temperatureStabilizationReleaseRequired = false;
                    Debugs.Get.MMI?.Info("온도 안정화 해제 확인");
                }

                return;
            }

            if (isTemperatureStabilized)
            {
                _temperatureLimitAlarmsSuppressed = false;
                _temperatureStabilizationReleaseRequired = false;
                _temperatureLimitAlarmResetPending = false;
                Debugs.Get.MMI?.Info("온도 재안정화 완료, 상/하한 알람 감시 재개");
            }
        }

        private void Alarm_CheckMotorError(ref string message)
        {
            if (AlarmLevels[20].Enabled)
            {
                _isPopAlarmed |= GetErrorMessage(Alarms.Get()[AL_D1201], _MotorStopError, AL_D1201, ref message, true, ref _isAlarmed);
            }
        }

        private void Alarm_CheckScannerError(ref string message)
        {
            var err = _ScannerError_01 | _ScannerError_02 | _ScannerError_03 | _ScannerErrorAll;

            if (AlarmLevels[21].Enabled)
            {
                _isPopAlarmed |= GetErrorMessage(Alarms.Get()[AL_D1204], err, AL_D1204, ref message, true, ref _isAlarmed);
            }
        }

        private void AL_CheckCommunicationError(ref string message)
        {
            if (Alarms.Get()[RS232_COMMUNICATION_ERROR].Error != IsPlcComError)
            {
                Alarms.Get()[RS232_COMMUNICATION_ERROR].Error = IsPlcComError;
                SaveAlarmLog(DateTime.Now, Langs.MESSAGE_COMMUNICATION_ERROR, IsPlcComError);

                OnAlarmInfoChanged(Alarms.Get()[RS232_COMMUNICATION_ERROR]);
            }

            if (Alarms.Get()[RS232_COMMUNICATION_ERROR].Error)
            {
                _isAlarmed |= true;
                message = Langs.MESSAGE_COMMUNICATION_ERROR + (message.Length == 0 ? "" : "\r\n" + message);
            }
        }

        private string BuildPlcCommunicationAlarmMessage(string message)
        {
            if (!IsPlcComError || string.IsNullOrEmpty(message))
            {
                return message;
            }

            var communicationError = Langs.MESSAGE_COMMUNICATION_ERROR;
            if (string.IsNullOrEmpty(communicationError) ||
                !message.StartsWith(communicationError, StringComparison.Ordinal))
            {
                return message;
            }

            var detail = GetPlcCommunicationStateText();
            if (string.IsNullOrEmpty(detail))
            {
                return message;
            }

            //return communicationError + "\r\n" + detail + message.Substring(communicationError.Length);
            // 통신에러(시리얼 포트 오류)
            // 260929 jdh 원인 뜨는것 한줄로 수정
            return $"{communicationError}({detail})" + message.Substring(communicationError.Length);
        }

        private string GetPlcCommunicationStateText()
        {
            switch (_plcCommunicationState)
            {
                case PLC_COMMUNICATION_STATE.PORT_OPEN_FAILED:
                    return Langs.MESSAGE_COMMUNICATION_PORT_OPEN_FAILED;
                case PLC_COMMUNICATION_STATE.PORT_CLOSED:
                    return Langs.MESSAGE_COMMUNICATION_PORT_CLOSED;
                case PLC_COMMUNICATION_STATE.RESPONSE_TIMEOUT:
                    return Langs.MESSAGE_COMMUNICATION_NO_RESPONSE;
                case PLC_COMMUNICATION_STATE.INVALID_RESPONSE:
                    return Langs.MESSAGE_COMMUNICATION_INVALID_RESPONSE;
                case PLC_COMMUNICATION_STATE.PLC_RESPONSE_ERROR:
                    return Langs.MESSAGE_COMMUNICATION_PLC_RESPONSE_ERROR;
                case PLC_COMMUNICATION_STATE.SERIAL_PORT_ERROR:
                    return Langs.MESSAGE_COMMUNICATION_SERIAL_PORT_ERROR;
                default:
                    return "";
            }
        }

        private void LGE_NotifyAlarmReset()
        {
            if (_isAlarmed != Subject.GetInstance().IsAlarmOccur)
            {
                Subject.GetInstance().SetAlarm(false, "");
            }
        }

        private void DisposeErrorDialog()
        {
            if (uiErrorDialog != null)
            {
                uiErrorDialog.Dispose();
                uiErrorDialog = null;
            }
        }

        /// <summary>
        /// 완전히 닫힐때 에러 문구 삭제하는 기능 추가
        /// --> 에러 메세지가 남아있으면 이전 에러 출력
        /// </summary>
        /// <param name="errormessage"></param>
        private void DisplayAlarmMessage(string errormessage)
        {
            uiNavigatorViewer?.setAnnotation(errormessage);

            uiMainMidTop_Tbx_AlarmStatus.Text = errormessage;

            if (uiErrorDialog == null || uiErrorDialog.IsDisposed)
            {
                uiErrorDialog = new AlarmMessageDialog(this);
            }

            bool showDialog = uiErrorDialog.NeedShow(errormessage);

            if (!uiErrorDialog.Visible && showDialog)
            {
                uiErrorDialog.Show(this);
            }
            else if (uiErrorDialog.Visible && errormessage.Trim().Length == 0)
            {
                uiErrorDialog.Close();
                uiErrorDialog.Dispose();
                uiErrorDialog = null;
            }
        }

        public static int GetAlarmLevelIndex(int index)
        {
            if (index == 14) return 07;
            if (index == 07) return 08;
            if (index == 15) return 09;
            if (index == 08) return 10;
            if (index == 09) return 11;
            if (index == 10) return 12;
            if (index == 11) return 13;
            if (index == 12) return 14;
            if (index == 13) return 15;
            return index;
        }

        private void SetAlarmLevel(int index, int value)
        {
            var newIdx = GetAlarmLevelIndex(index);

            if (newIdx != RPPM_ERROR && newIdx != SCANNER_ERROR && newIdx != MOTOR_STOP_ERROR)
            {
                AlarmLevels[newIdx].Level = value;
                AlarmLevels[newIdx].Lamp = value;
            }

            if (index == 13) AlarmLevels[SCANNER_ERROR].Level = value;
            else if (index == 14) AlarmLevels[SCANNER_ERROR].Lamp = value;
            else if (index == 15) AlarmLevels[RPPM_ERROR].Lamp = value;
            else if (index == 16) AlarmLevels[MOTOR_STOP_ERROR].Lamp = value;
            else if (index == 17) AlarmLevels[RPPM_ERROR].Level = value;
            else if (index == 18) AlarmLevels[MOTOR_STOP_ERROR].Level = value;

        }

        private void UpdateD5401_22CH_AlarmSmemaSettings(int index, int value)
        {
            var converted = value == 1;

            if (AlarmLevels[index].SMEMA != converted)
                AlarmLevels[index].SMEMA = converted;
        }

        public void SetPopEnabledOfAlarmLevelSettings(int index, bool b)
        {
            AlarmLevels[index].POP = b;

            if (PREF.Get().PopAlarmErrors.Length > index)
            {
                PREF.Get().PopAlarmErrors[index] = b;
            }
            PREF.Set();
        }

        private bool GetErrorMessage(Alarm alarm, bool error, int index, ref string message, bool isNewAlarm, ref bool err)
        {
            var popError = false;
            var now = DateTime.Now;
            // 26.10.14 ssy DKT 공통 비상정지의 화면·이력 문구를 개별 입력 위치와 일치시킨다.
            string alarmMessage = alarm.Title;

            // Did the alarm value be changed?
            if (alarm.Error != error)
            {
                alarm.Error = error;

                OnAlarmInfoChanged(alarm);
                // 26.10.14 ssy 복수 위치도 기존 탭 구분 이력의 한 행에 저장한다.
                string logMessage = alarmMessage;
                SaveAlarmLog(now, logMessage, error);
                HandleGemError(index, error);

                if (error)
                {
                    string occurredAlarmCode = opt.LGE.TProtocol.GetAlarmCode(index);
                    Subject.GetInstance().SetAlarm(error, occurredAlarmCode);
                    Debugs.Get.MMI.Info("ALARM : Notify an alarm.");
                }
            }

            // Check the alarm level.
            if (alarm.Error)
            {
                err |= true;
                if (!(isNewAlarm ? false : alarm.Disable) && !string.IsNullOrEmpty(alarmMessage))
                {
                    message += message.Length == 0 ? alarmMessage : "\r\n" + alarmMessage;

                    if (alarm.POP)
                        popError = true;

                    // Set the lamp state.
                    if (_AlarmTowerLampState == -1)
                    {
                        _AlarmTowerLampState = 0;
                    }

                    if (index == AL_D44_05 ||
                        index == AL_D1201 ||
                        index == AL_D1204)
                    {
                        _AlarmTowerLampState = _AlarmTowerLampState.SetBit(ALLV.B08_Y, alarm.Lamp.IsBitOn(ALLV.B12_NEW_Y)); //REF.SetOn( alarm.Lamp, NEW_LAMP_Y, _errorLampColor, LAMP_Y );
                        _AlarmTowerLampState = _AlarmTowerLampState.SetBit(ALLV.B09_G, alarm.Lamp.IsBitOn(ALLV.B13_NEW_G)); //REF.SetOn( alarm.Lamp, NEW_LAMP_G, _errorLampColor, LAMP_G );
                        _AlarmTowerLampState = _AlarmTowerLampState.SetBit(ALLV.B10_R, alarm.Lamp.IsBitOn(ALLV.B11_NEW_R)); //REF.SetOn( alarm.Lamp, NEW_LAMP_R, _errorLampColor, LAMP_R );
                    }
                    else
                    {
                        _AlarmTowerLampState = _AlarmTowerLampState.SetBit(ALLV.B08_Y, alarm.Lamp.IsBitOn(ALLV.B08_Y)); //REF.SetOn( alarm.Lamp, _errorLampColor, LAMP_Y );
                        _AlarmTowerLampState = _AlarmTowerLampState.SetBit(ALLV.B09_G, alarm.Lamp.IsBitOn(ALLV.B09_G)); //REF.SetOn( alarm.Lamp, _errorLampColor, LAMP_G );
                        _AlarmTowerLampState = _AlarmTowerLampState.SetBit(ALLV.B10_R, alarm.Lamp.IsBitOn(ALLV.B10_R)); //REF.SetOn( alarm.Lamp, _errorLampColor, LAMP_R );
                    }
                }
            }
            return popError;
        }

        private void HandleGemError(int index, bool error)
        {
            if (gem != null && gem.m_bConnected)
            {
                int alid = REF.GetALID(index);

                if (alid > 0)
                {
                    if (error)
                    {
                        gem.AlarmOccur(alid);
                        if ((int)REF.ALID.EmergencyStop == alid)
                        {
                            SECSGEM_SetState();
                        }
                    }
                    else
                    {
                        gem.AlarmReset(alid);
                        if ((int)REF.ALID.EmergencyStop == alid)
                        {
                            SECSGEM_SetState();
                        }
                    }
                }
            }
        }

        private void OnAlarmInfoChanged(Alarm alarm)
        {
            if (alarm == null) return;

            OnAlStateChanged(alarm);
        }

        #region alarm 2
        private void UpdateD1220_12CH_AlarmLevels2(int addr, int value)
        {
            if (PREF2.Get.UseAlarmLevels2)
            {
                Debugs.Get.MMI.Info("[PLC] [ALARM_LEVEL_SV] : " + value.ToString());
                UpdateAlarmLevels2(addr - (int)DM.D1220_12CH_AlarmLevels2, value);
            }
        }

        private void InitializeAlarmLevels2()
        {
            if (PREF2.Get.UseAlarmLevels2)
            {
                Alarms.Get()[03].Title = PREF.Get().AlarmMsgs[03];
                Alarms.Get()[10].Title = PREF.Get().AlarmMsgs[10];
                Alarms.Get()[13].Title = PREF.Get().AlarmMsgs[13];
                Alarms.Get()[14].Title = PREF.Get().AlarmMsgs[14];
                Alarms.Get()[15].Title = PREF.Get().AlarmMsgs[15];
                Alarms.Get()[17].Title = PREF.Get().AlarmMsgs[17];
                Alarms.Get()[19].Title = PREF.Get().AlarmMsgs[19];
                Alarms.Get()[20].Title = PREF.Get().AlarmMsgs[20];
                Alarms.Get()[22].Title = PREF.Get().AlarmMsgs[22];
                Alarms.Get()[23].Title = PREF.Get().AlarmMsgs[23];
                Alarms.Get()[30].Title = PREF.Get().AlarmMsgs[30];
                Alarms.Get()[31].Title = PREF.Get().AlarmMsgs[31];

                AlarmLevels[22] = Alarms.Get()[03];
                AlarmLevels[23] = Alarms.Get()[10];
                AlarmLevels[24] = Alarms.Get()[13];
                AlarmLevels[25] = Alarms.Get()[14];
                AlarmLevels[26] = Alarms.Get()[15];
                AlarmLevels[27] = Alarms.Get()[17];
                AlarmLevels[28] = Alarms.Get()[19];
                AlarmLevels[29] = Alarms.Get()[20];
                AlarmLevels[30] = Alarms.Get()[22];
                AlarmLevels[31] = Alarms.Get()[23];
                AlarmLevels[32] = Alarms.Get()[30];
                AlarmLevels[33] = Alarms.Get()[31];
            }
        }

        private void UpdateAlarmLevels2(int index, int value)
        {
            if (PREF2.Get.UseAlarmLevels2)
            {
                var i = PV.Get.IndexAlarmLevels2 + index;

                AlarmLevels[i].Level = value;
                AlarmLevels[i].Lamp = value;
                AlarmLevels[i].POP = value.IsBitOn(14);
                AlarmLevels[i].SMEMA = value.IsBitOn(15);
            }
        }
        #endregion

        #region alarm 3
        private void UpdateD1303_16CH_AlarmLevels3(int addr, int value)
        {
            Debugs.Get.MMI.Info("[PLC] [ALARM_LEVEL_SV] : " + value.ToString());
            UpdateLevelOfAlarms3(addr - (int)DM.D1303_16CH_AlarmLevels3, value);
        }

        private void InitializeAlarms3()
        {
            for (int i = 0; i < 16; i++)
            {
                var index = PV.Get.IndexAlarms3 + i;
                Alarms.Get()[index].Title = PREF.Get().AlarmMsgs[index];

                var levelIndex = PV.Get.IndexLevelsOfAlarms3 + i;
                AlarmLevels[levelIndex] = Alarms.Get()[index];
            }
        }

        private void UpdateLevelOfAlarms3(int index, int value)
        {
            var i = PV.Get.IndexLevelsOfAlarms3 + index;

            AlarmLevels[i].Level = value;
            AlarmLevels[i].Lamp = value;
            AlarmLevels[i].POP = value.IsBitOn(14);
            AlarmLevels[i].SMEMA = value.IsBitOn(15);
        }

        private void CheckAlarms3(ref string message)
        {
            for (int i = 0; i < 16; i++)
            {
                var levelIndex = PV.Get.IndexLevelsOfAlarms3 + i;
                if (AlarmLevels[levelIndex].Enabled)
                {
                    var index = PV.Get.IndexAlarms3 + i;
                    _isPopAlarmed |= GetErrorMessage(Alarms.Get()[index], PLC.Get[1205].IsBitOn(i), index, ref message, false, ref _isAlarmed);
                }
            }
        }
        #endregion

        #region alarm 4
        private void UpdateD1259_16CH_AlarmLevels4(int addr, int value)
        {
            Debugs.Get.MMI.Info("[PLC] [ALARM_LEVEL_SV] : " + value.ToString());
            UpdateLevelOfAlarms4(addr - (int)DM.D1259_16CH_AlarmLevels4, value);
        }

        private void InitializeAlarms4()
        {
            // Alarms 4
            for (int i = 0; i < 16; i++)
            {
                var index = PV.Get.IndexAlarms4 + i;

                Alarms.Get()[index].Title = PREF.Get().AlarmMsgs[index - 1]; // 통신 타임 아웃 때문에 1를 뺀다.

                var levelIndex = PV.Get.IndexLevelsOfAlarms4 + i;

                // 온도 안정화 지연 에러
                if (levelIndex == 40)
                    AlarmLevels[levelIndex] = Alarms.Get()[index];
                else
                    AlarmLevels[levelIndex] = Alarms.Get()[index];

            }
        }

        private void UpdateLevelOfAlarms4(int index, int value)
        {
            var i = PV.Get.IndexLevelsOfAlarms4 + index;

            // 온도 안정화 지연 에러
            if (i == 40)
            {
                AlarmLevels[i].Level = value;
                AlarmLevels[i].Lamp = value;
                AlarmLevels[i].POP = value.IsBitOn(14);
                AlarmLevels[i].SMEMA = value.IsBitOn(15);
            }
            else
            {
                AlarmLevels[i].Level = value;
                AlarmLevels[i].Lamp = value;
                AlarmLevels[i].POP = value.IsBitOn(14);
                AlarmLevels[i].SMEMA = value.IsBitOn(15);
            }
        }

        private void CheckAlarms4(ref string message)
        {
            for (int i = 0; i < 16; i++)
            {
                var levelIndex = PV.Get.IndexLevelsOfAlarms4 + i;
                if (AlarmLevels[levelIndex].Enabled)
                {
                    var index = PV.Get.IndexAlarms4 + i;

                    var test = Alarms.Get()[index];

                    // 온도 안정화 지연 에러
                    if (levelIndex == 40)
                        _isPopAlarmed |= GetErrorMessage(Alarms.Get()[index], PLC.Get[1258].IsBitOn(i), index, ref message, false, ref _isAlarmed);
                    else
                        _isPopAlarmed |= GetErrorMessage(Alarms.Get()[index], PLC.Get[1258].IsBitOn(i), index, ref message, false, ref _isAlarmed);

                }
            }
        }

        private void SystemSettings_Applied_AlarmMessages()
        {
            Alarms.Get().Title_SettingChanged += (s, alarm) =>
            {
                OnAlarmTitleSettingChanged(alarm);
            };
            Alarms.Get().Level_SettingChanged += (s, alarm) =>
            {
                OnAlarmEnabledSettingChanged(alarm);
                OnAlarmLevelSettingChanged(alarm);
                Debugs.Get.MMI.Info($"ALARM : Level Changed > {alarm.Title} = {alarm.LevelType}");
            };
            Alarms.Get().Lamp_SettingChanged += (s, alarm) =>
            {
                OnAlarmLampSettingChanged(alarm);
                Debugs.Get.MMI.Info($"ALARM : Lamp Changed > {alarm.Title} = {alarm.LampState}");
            };
            Alarms.Get().Error_StateChanged += (s, alarm) =>
            {
                Debugs.Get.MMI.Info($"ALARM : Alarm state changed > {alarm.Title}, {alarm.Error}");
            };

            // 261107 jdh 알람5 추가
            AlarmLevels = new Alarm[20 + 2 + (PREF2.Get.UseAlarmLevels2 ? 12 : 0) + 16 + 16 + 16];
            //AlarmLevels = new Alarm[20 + 2 + (PREF2.Get.UseAlarmLevels2 ? 12 : 0) + 16 + 16];

            AlarmLevels[00] = Alarms.Get()[AL_D43_00]; // 0 비상정지
            AlarmLevels[01] = Alarms.Get()[AL_D43_01]; // 1 컨베이어 속도
            AlarmLevels[02] = Alarms.Get()[AL_D43_02]; //2 컨베이어 폭
            AlarmLevels[03] = Alarms.Get()[AL_D43_04]; //3 
            AlarmLevels[04] = Alarms.Get()[AL_D43_05]; //4
            AlarmLevels[05] = Alarms.Get()[AL_D43_06]; //5 
            AlarmLevels[06] = Alarms.Get()[AL_D43_07]; //6
            AlarmLevels[07] = Alarms.Get()[AL_D44_11]; //7, 14
            AlarmLevels[08] = Alarms.Get()[AL_D43_08]; //8, 7 
            AlarmLevels[09] = Alarms.Get()[AL_D44_12]; //9, 15
            AlarmLevels[10] = Alarms.Get()[AL_D43_09]; // 10, 8
            AlarmLevels[11] = Alarms.Get()[AL_D43_11]; //11, 9
            AlarmLevels[12] = Alarms.Get()[AL_D43_12]; //12, 10
            AlarmLevels[13] = Alarms.Get()[AL_D44_00]; //13, 11
            AlarmLevels[14] = Alarms.Get()[AL_D44_02]; //14, 12
            AlarmLevels[15] = Alarms.Get()[AL_D44_13]; //15, 13
            AlarmLevels[16] = Alarms.Get()[AL_D44_08]; //16, 16
            AlarmLevels[17] = Alarms.Get()[AL_D44_09]; //17, 17
            AlarmLevels[18] = Alarms.Get()[AL_D44_10]; //18, 18 
            AlarmLevels[19] = Alarms.Get()[AL_D44_05]; // 19

            AlarmLevels[20] = Alarms.Get()[AL_D1201];  // 20
            AlarmLevels[21] = Alarms.Get()[AL_D1204];  //21

            for (int i = 0; i < 22; i++)
            {
                AlarmLevels[i].POP = PREF.Get().PopAlarmErrors.Length > i ? PREF.Get().PopAlarmErrors[i] : false;
            }

            for (int i = 0; i < 50; i++)
            {
                Alarms.Get()[i].Title = PREF.Get().AlarmMsgs[i];
            }
            Alarms.Get()[RS232_COMMUNICATION_ERROR].Title = Langs.MESSAGE_COMMUNICATION_ERROR;

            InitializeAlarmLevels2();
            InitializeAlarms3();
            InitializeAlarms4();
            // 261107 jdh 알람5 추가
            InitializeAlarms5();
        }
        #endregion


        #region alarm 5

        private void UpdateD1283_16CH_AlarmLevels5(int addr, int value)
        {
            Debugs.Get.MMI.Info("[PLC] [ALARM_LEVEL_SV] : " + value.ToString());
            UpdateLevelOfAlarms5(addr - (int)DM.D1283_16CH_AlarmLevels5, value);
        }

        private void InitializeAlarms5()
        {
            // Alarms 4
            for (int i = 0; i < 16; i++)
            {
                var index = PV.Get.IndexAlarms5 + i;

                Alarms.Get()[index].Title = PREF.Get().AlarmMsgs[index - 1]; // 통신 타임 아웃 때문에 1를 뺀다.

                var levelIndex = PV.Get.IndexLevelsOfAlarms5 + i;

                AlarmLevels[levelIndex] = Alarms.Get()[index];
            }
        }

        private void UpdateLevelOfAlarms5(int index, int value)
        {
            var i = PV.Get.IndexLevelsOfAlarms5 + index;

            AlarmLevels[i].Level = value;
            AlarmLevels[i].Lamp = value;
            AlarmLevels[i].POP = value.IsBitOn(14);
            AlarmLevels[i].SMEMA = value.IsBitOn(15);
        }

        private void CheckAlarms5(ref string message)
        {
            for (int i = 0; i < 16; i++)
            {
                var levelIndex = PV.Get.IndexLevelsOfAlarms5 + i;
                if (AlarmLevels[levelIndex].Enabled)
                {
                    var index = PV.Get.IndexAlarms5 + i;

                    var test = Alarms.Get()[index];

                    var v = PLC.Get[1280];

                    _isPopAlarmed |= GetErrorMessage(Alarms.Get()[index], PLC.Get[1280].IsBitOn(i), index, ref message, false, ref _isAlarmed);
                }
            }
        }

        #endregion

        public bool IsPcbInEquip
        {
            get
            {
                bool isPcbInEquip = false;
                foreach (PCBMotionView cv in uiPcbMotionView)
                {
                    if (cv.GetPcbCount() > 0)
                        isPcbInEquip |= true;
                }
                return isPcbInEquip;
            }
        }

        public bool IsReadyToChangeModel
        {
            get { return PV.Get.IsTempStabilized && PV.Get.IsReflowStandby; }
        }

        public bool KSH_IsInputLogUsed
        {
            get { return PREF.Get().DidNewPlcCheckUse && PREF.Get().IsSaveLogWhenInputPcb; }
        }

        public bool UseAntiFlex
        {
            get { return PREF.Get().UseAntiFlex; }
        }

        private void D0032_PcbIn(int pcbrail, int value)
        {
            PcbInOut(true, pcbrail, value);
            PV.Get.SetICnt(pcbrail, value);
        }

        private void D0033_PcbOut(int pcbrail, int value)
        {
            PcbInOut(false, pcbrail, value);
            PV.Get.SetOCnt(pcbrail, value);
        }

        private void PcbInOut(bool pcbIn, int lane, int inputCount)
        {
            var pnlPcbInOutCountMonitor = pcbIn ? uiInCountDisplay : uiOutCountDisplay;
            if (pnlPcbInOutCountMonitor.IsNull())
                return;

            var isPcbLoaded = false;
            var countDelta = inputCount - pnlPcbInOutCountMonitor.GetValue(lane);
            if (countDelta == 1)
            {
                if (uiPcbMotionView != null && uiPcbMotionView.Length > lane)
                {
                    if (pcbIn)
                    {
                        #region PCB IN

                        var laneNo = lane + 1;
                        var alarmOccurred = _isPopAlarmed && PREF.Get().SetUseScanner;


                        _LatestPCB = uiPcbMotionView[lane].AddPcb(laneNo, inputCount, alarmOccurred, _LatestBarcodeInfos[lane], _LatestBoardInfos[lane]);

                        isPcbLoaded = _LatestPCB != null;


                        broadcastSocket?.WritePCBIN(lane);

                        if (_isN2StopManualModeByPLC && _runState == RUN_MANUAL)
                        {
                            Notice(Langs.MESSAGE_PCB_WAS_DETECTED_N2_SUPPLY_TO_START);
                            ChangeReflowMode(REFLOW_MODE.AUTO);
                        }

                        KSH_PcbIn();

                        #endregion
                    }
                    else
                    {
                        #region PCB OUT
                        if (PREF.Get().Options_UseAutoRemovePcbIcon)
                        {
                            uiPcbMotionView[lane].RemoveLastPcb();
                        }
                        broadcastSocket?.WritePCBOUT(lane);
                        #endregion
                    }
                }
            }

            #region Update the loading PCB count.
            var countChanged = pnlPcbInOutCountMonitor.SetValue(lane, inputCount);
            if (countChanged)
            {
                if (gem != null && gem.m_bConnected)
                {
                    var svid = pcbIn ? (int)REF.GEM_SVID.PcbInCount : (int)REF.GEM_SVID.PcbOutCount;
                    var sval = pnlPcbInOutCountMonitor.GetAllValue().ToString();

                    var change = gem.SetCurrentStatusValue(svid, sval);

                    SECSGEM_SetState();

                    if (isPcbLoaded && change && PREF.Get().SetSecsGemType == 2)
                    {
                        gem?.SendMaterialReceived(IsSingleLane() ? 0 : lane + 1);
                    }
                }
            }
            #endregion
        }

        private void uiConveyor_PcbLoaded(object s, PCBInfo pcb)
        {
            OnPcbLoaded(pcb);

            if (PREF.Get().OPT_UseInputEventLog)
            {
                DateTime now = DateTime.Now;
                SaveLog_PV(PREF.Get().Language, now, GetPvLogValues(now, false, pcb.Barcode));
            }
        }

        private void uiConveyor_PcbUnloaded(object s, PCBInfo pcb)
        {
            SEVT_SaveProductCountLogs();

            //---

            OnPcbUnloaded(pcb);


            if (PREF.Get().OPT_UseOutputEvnetLog)
            {
                DateTime now = DateTime.Now;
                SaveLog_PV(PREF.Get().Language, now, GetPvLogValues(now, false, pcb.Barcode));
            }
        }

        private void SECSGEM_SetState()
        {
            if (gem.IsNull() || !gem.m_bConnected)
                return;

            if (Alarms.Get()[AL_D43_00].Error)
            {
                gem.SetProcessState(REF.STATE_DOWN);
            }
            else
            {
                if (_runState == RUN_AUTO && PV.Get.IsReflowStandby)
                {
                    if (!_isStateReady && !gem.IsProcessStateReady())
                    {
                        _isStateReady = true;

                        gem.SetProcessState(REF.STATE_READY);

                        System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                        t.Interval = 3000;
                        t.Tick += delegate
                        {
                            t.Enabled = false;
                            SECSGEM_SetState();
                        };
                        t.Enabled = true;
                    }
                    else
                    {
                        gem.SetProcessState(PV.Get.PcbExistsAll ? REF.STATE_RUN : REF.STATE_IDLE);
                    }
                }
                else
                {
                    _isStateReady = false;
                    gem.SetProcessState(REF.STATE_IDLE);
                }
            }
        }

        // Amkor?
        private void SendCurrentBarcode()
        {
            if (string.IsNullOrEmpty(_LatestBarcodeInfos[0]))
                return;

            var now = DateTime.Now;
            PVLogTimer_Tick(null, null);

            broadcastSocket?.SendBarcode(_LatestBarcodeInfos[0]);

            //_keepingBarcode = "";
        }

        private void D5520_16CH_BarcodeData1(string message)
        {
            if (BcdSysType == BcdSysType.NONE)
                return;

            var barcode = CvtHexToBarcode_Max32(message);

            if (PREF.Get().SetUseScanner)
            {
                uiBarcodeMonitor[0].Text = string.IsNullOrEmpty(barcode) ? "" : barcode;
            }

            if (!barcode.IsNullOrEmpty())
            {
                ///260914 lkb 풍산 산소농도 제품인터락 알람
                bool isN2Mode = PREF.Get().SetN2ModeOnly ? true : (!PREF.Get().SetAirMode && PV.Get.D39Readonly[9]);

                //PV.Get.DebugLog.Info($"[MMI][PLC] D5520 (Barcode Data) ---> {barcode}");

                KSH_ResetBarcode(barcode);

                if (plcReadingBarcode[0] != barcode)
                {
                    _LatestBarcodeInfos[0] = plcReadingBarcode[0] = barcode;

                    OnBarcodeRead(0, barcode);
                }
            }
            else
            {
                plcReadingBarcode[0] = "";

                if (LblBarcodeDisplay != null && !LblBarcodeDisplay.IsDisposed)
                {
                    LblBarcodeDisplay.Text = "NONE";
                }
            }
        }
        private void D5570_16CH_BarcodeData2(string message)
        {
            var barcode = CvtHexToBarcode_Max32(message);

            if (PREF.Get().SetUseScanner)
            {
                uiBarcodeMonitor[1].Text = string.IsNullOrEmpty(barcode) ? "" : barcode;
            }

            if (!string.IsNullOrEmpty(barcode))
            {
                if (plcReadingBarcode[1] != barcode)
                {
                    //PV.Get.DebugLog.Info($"[MMI][PLC] D5520 (Barcode Data) ---> {barcode}");
                    plcReadingBarcode[1] = barcode;
                    _LatestBarcodeInfos[1] = plcReadingBarcode[1];
                    OnBarcodeRead(1, _LatestBarcodeInfos[1]);
                }
            }
            else
            {
                plcReadingBarcode[1] = "";
            }
        }
        private void D5620_16CH_BarcodeData3(string message)
        {
            var barcode = CvtHexToBarcode_Max32(message);

            if (PREF.Get().SetUseScanner)
            {
                uiBarcodeMonitor[2].Text = string.IsNullOrEmpty(barcode) ? "" : barcode;
            }

            if (!string.IsNullOrEmpty(barcode))
            {
                if (plcReadingBarcode[2] != barcode)
                {
                    //PV.Get.DebugLog.Info($"[MMI][PLC] D5520 (Barcode Data) ---> {barcode}");
                    plcReadingBarcode[2] = barcode;
                    _LatestBarcodeInfos[2] = plcReadingBarcode[2];
                    OnBarcodeRead(2, _LatestBarcodeInfos[2]);
                }
            }
            else
            {
                plcReadingBarcode[2] = "";
            }
        }
        private void D5670_16CH_BarcodeData4(string message)
        {
            var barcode = CvtHexToBarcode_Max32(message);

            if (PREF.Get().SetUseScanner)
            {
                uiBarcodeMonitor[3].Text = string.IsNullOrEmpty(barcode) ? "" : barcode;
            }

            if (!string.IsNullOrEmpty(barcode))
            {
                if (plcReadingBarcode[3] != barcode)
                {
                    //PV.Get.DebugLog.Info($"[MMI][PLC] 5670 (Barcode Data) ---> {barcode}");
                    plcReadingBarcode[3] = barcode;
                    _LatestBarcodeInfos[3] = plcReadingBarcode[3];
                    OnBarcodeRead(3, _LatestBarcodeInfos[3]);
                }
            }
            else
            {
                plcReadingBarcode[3] = "";
            }
        }

        private void ChangeJobAutomaticallyWithPath(string recipapath, bool isSleepMode = false)
        {
            var dlg = new RecipeForm(this, RecipeForm.MODE_LOAD);
            dlg.SetSleepMode(isSleepMode);

            dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
            dlg.RcpChangedByUser += OnJobFileChangedByUser;
            dlg.RcpChangedByComm += OnJobFileChangedByComm;
            dlg.RcpCreated += OnJobFileCreated;
            dlg.RcpDeleted += OnJobFileDeleted;
            dlg.RcpRevised += OnJobFileRevised;

            dlg.LoadRecipe_Auto(recipapath);

            UpdateJobFilePath(recipapath);
        }

        private void ChangeJobForSeg(JOB preJob1, JOB preJob2, JOB job1, JOB job2)
        {
            var dlg = new RecipeForm(this, RecipeForm.MODE_LOAD);
            dlg.SetSleepMode(false);

            dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
            dlg.RcpChangedByUser += OnJobFileChangedByUser;
            dlg.RcpCreated += OnJobFileCreated;
            dlg.RcpDeleted += OnJobFileDeleted;
            dlg.RcpRevised += OnJobFileRevised;
            dlg.RcpChangedByComm += OnJobFileChangedByComm;

            dlg.LoadRecipe_Auto(preJob1, preJob2, job1, job2);

            UpdateJobFilePath(job1 != null ? job1.FilePath : job2.FilePath);
        }

        public bool DeleteSettingFileBySECSGEM(string filename)
        {
            string fullfilename = GetJobFilePath(filename);

            if (System.IO.File.Exists(fullfilename))
            {
                try
                {
                    System.IO.File.Delete(fullfilename);
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                    return false;
                }
            }
            return !System.IO.File.Exists(fullfilename);
        }

        public bool ChangeSettingFileBySECSGEM(string jobFileName)
        {
            var dlg = new RecipeForm(this, RecipeForm.MODE_AUTO_READ);

            // ================================================== For SMS
            dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
            dlg.RcpChangedByUser += OnJobFileChangedByUser;

            // ================================================== For Options
            dlg.RcpCreated += OnJobFileCreated;
            dlg.RcpDeleted += OnJobFileDeleted;
            dlg.RcpRevised += OnJobFileRevised;

            var jobFilePath = GetJobFilePath(jobFileName);

            if (System.IO.File.Exists(jobFilePath))
            {
                dlg.SetAutoFileName(jobFilePath);
                dlg.ShowDialog(this);

                UpdateJobFilePath(jobFilePath);

                return true;
            }

            return false;
        }

        private void DisposeAll()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(DisposeAll));
            }
            else
            {
                DisposeOmronSerialPort();

                DisposeUpsSerialPort();

                StopGem1();

                DisposeFronThermometer();

                DisposeHeatThermometer();

                DisposeCoolthermometer();

                DisposeExitZoneThermometer();

                DisposeInverterMonitor();

                DisposeConveyorMonitor();

                DisposeNitrogenMonitor();

                DisposePcbCountMonitor();

                DisposePcbPositionMonitor();

                DisposeBarcodeMonitor();

                DisposeCtrLampView();

                DisposePvLogTimer();

                DisposeWorkingTimePanel();

                DisposeStepOperationDialog();

                DisposeReflowSettingDialog();
            }
        }

        public void Close(bool ShowMessage)
        {
            string message = "";

            /* 확인 메시지 출력 */
            if (ShowMessage && IsWeeklyTimerOn)
            {
                //주간타이머 사용
                message = Langs.MESSAGE_WEEKLY_TIMER_IS_IN_OPERATION_CAN_NOT_BE_SHUT_DOWN;
                MessageBox.Show(message, "TSM Reflow", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            message = Langs.MESSAGE_MACHINE_IS_WORKING_DO_YOU_WANT_TO_END_WORK;
            if (!ShowMessage || DialogResult.OK == MessageBox.Show(message, "TSM Reflow", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
            {
                if (!ShowMessage)
                {
                    PREF.Get().SetPcOFFByAutoStop = IsWeeklyTimerOn;
                    PREF.Set();
                }

                /* 닫기 수행 */
                _maintenanceTimer_Close();

                _plcPort.UpdatePLC_EXIT();

                if (ssmcSock != null)
                {
                    ssmcSock.Close();
                }

                if (_stfClient != null)
                {
                    _stfClient.Close();
                    _stfClient = null;
                }

                _IsSendCloseAction = true;

                /********** PC 종료 타이머 시작 ************/
                StartShutdownTimer(ShowMessage);
            }
        }

        private void StartShutdownTimer(bool ShowMessage)
        {
            _shouldShutdownPC = !ShowMessage;

            System.Windows.Forms.Timer shutdownTimer = new System.Windows.Forms.Timer();
            shutdownTimer.Interval = 5000;
            shutdownTimer.Tick += (s, e) =>
            {
                var timer = s as System.Windows.Forms.Timer;
                timer.Stop();
                if (_shouldShutdownPC)
                {
                    ShutdownPC();
                }
                Close();
            };

            shutdownTimer.Start();
        }

        private void DisposeOption_SSEM()
        {
            //if( _SSMD != null )
            //{
            //    _SSMD.EndProcess();
            //    _SSMD.Dispose();
            //    _SSMD = null;
            //}
        }

        private void CloseServerSocket()
        {
            if (broadcastSocket != null)
            {
                broadcastSocket.Close();
                broadcastSocket = null;
            }
        }

        private void DisposeWorkingTimePanel()
        {
            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.Dispose();
                UiMainMid_PnlModeAndTime = null;
            }
        }

        private void DisposePvLogTimer()
        {
            if (_pvLogTimer != null)
            {
                _pvLogTimer.Stop();
                _pvLogTimer.Elapsed -= PVLogTimer_Tick;
                _pvLogTimer.Dispose();
                _pvLogTimer = null;
            }
        }

        private void DisposeCtrLampView()
        {
            if (CtrLampView != null)
            {
                CtrLampView.ValueChanged -= CtrLampView_ValueChanged;
                CtrLampView.LampChanged -= CtrLampView_LampChanged;
                CtrLampView.Dispose();
                CtrLampView = null;
            }
        }

        private void DisposeBarcodeMonitor()
        {
            if (uiBarcodeMonitor != null)
            {
                for (var i = 0; i < uiBarcodeMonitor?.Length; i++)
                {
                    uiBarcodeMonitor[i]?.Dispose();
                }
                uiBarcodeMonitor = null;
            }
        }

        private void DisposePcbPositionMonitor()
        {
            if (uiPcbMotionView != null)
            {
                for (var i = 0; i < uiPcbMotionView?.Length; i++)
                {
                    uiPcbMotionView[i].PcbLoaded -= uiConveyor_PcbLoaded;
                    uiPcbMotionView[i].PcbUnloaded -= uiConveyor_PcbUnloaded;
                    uiPcbMotionView[i].PcbExists -= ConveyorControl_PcbExits;
                    uiPcbMotionView[i].Dispose();
                    uiPcbMotionView[i] = null;
                }
                uiPcbMotionView = null;
            }
        }

        private void DisposePcbCountMonitor()
        {
            if (uiInCountDisplay.CanDispose())
            {
                uiInCountDisplay.ValueChanged -= SMS_PCBChanged;
                uiInCountDisplay.Dispose();
                uiInCountDisplay = null;
            }

            if (uiOutCountDisplay != null)
            {
                uiOutCountDisplay.ValueChanged -= SMS_PCBChanged;
                uiOutCountDisplay.Dispose();
                uiOutCountDisplay = null;
            }
        }

        private void DisposeNitrogenMonitor()
        {
            if (CtrN2View != null)
            {
                CtrN2View.ModeChanged -= nitrogenPanel_ModeChanged;
                CtrN2View.ChangedAirPV -= uiOvenPanel_ChangedAirPV;
                CtrN2View.Dispose();
                CtrN2View = null;
            }
        }

        private void DisposeConveyorMonitor()
        {
            if (CtrConveyorInfoView != null)
            {
                CtrConveyorInfoView.ChangedCvSpeedPV -= uiConveyerPanel_ChangedCvSpeedPV;
                CtrConveyorInfoView.ChangedCvSpeedSV -= uiConveyerPanel_ChangedCvSpeedSV;
                CtrConveyorInfoView.ChangedCvWidthPV -= uiConveyerPanel_ChangedCvWidthPV;
                CtrConveyorInfoView.ChangedCvWidthSV -= uiConveyerPanel_ChangedCvWidthSV;
                CtrConveyorInfoView.Dispose();
                CtrConveyorInfoView = null;
            }
        }

        private void DisposeInverterMonitor()
        {
            if (uiInverterMonitor != null)
            {
                uiInverterMonitor.Dispose();
                uiInverterMonitor = null;
            }
        }

        private void DisposeCoolthermometer()
        {
            if (GaugeCoolZone != null)
            {
                for (int i = 0; i < GaugeCoolZone?.Length; i++)
                {
                    GaugeCoolZone[i].Above430Celsius -= UICoolGauges_Above350Celsius;
                    GaugeCoolZone[i].ChangedSV -= uiCoolGauges_ChangedSV;
                    GaugeCoolZone[i].ChangedPV -= uiCoolGauges_ChangedPV;
                    GaugeCoolZone[i].Dispose();
                    GaugeCoolZone[i] = null;
                }
                GaugeCoolZone = null;
            }

            if (uiCoolTitles != null)
            {
                for (int i = 0; i < uiCoolTitles?.Length; i++)
                {
                    uiCoolTitles[i].Dispose();
                    uiCoolTitles[i] = null;
                }
                uiCoolTitles = null;
            }
        }

        private void DisposeHeatThermometer()
        {
            if (GaugeHeatZone != null)
            {
                for (int i = 0; i < GaugeHeatZone?.Length; i++)
                {
                    GaugeHeatZone[i].Above430Celsius -= UICoolGauges_Above350Celsius;
                    GaugeHeatZone[i].ChangedSV -= uiHeatGauges_ChangedSV;
                    GaugeHeatZone[i].ChangedPV -= uiHeatGauges_ChangedPV;
                    GaugeHeatZone[i].Dispose();
                    GaugeHeatZone[i] = null;
                }
                GaugeHeatZone = null;
            }

            if (uiHeatTitles != null)
            {
                for (int i = 0; i < uiHeatTitles?.Length; i++)
                {
                    if (uiHeatTitles[i] != null)
                    {
                        uiHeatTitles[i].Dispose();
                        uiHeatTitles[i] = null;
                    }
                }
                uiHeatTitles = null;
            }

            LblRPMS_Dispose();
            DisposeLblHoMonitors();
        }

        private void DisposeFronThermometer()
        {
            if (GaugeEntryZone != null)
            {
                GaugeEntryZone.Above430Celsius -= UICoolGauges_Above350Celsius;
                GaugeEntryZone.ChangedSV -= uiFrontGauge_ChangedSV;
                GaugeEntryZone.ChangedPV -= uiFrontGauge_ChangedPV;
                GaugeEntryZone.Dispose();
                GaugeEntryZone = null;
            }

            if (uiFrontTitle != null)
            {
                uiFrontTitle.Dispose();
                uiFrontTitle = null;
            }
        }

        private void StopGem1()
        {
            if (gem != null)
            {
                gem.GemStop();
                gem = null;
            }
        }

        private void DisposeUpsSerialPort()
        {
            if (UpsSerialPort != null)
            {
                UpsSerialPort.EndCommunication();
                UpsSerialPort.Dispose();
                UpsSerialPort = null;
            }
        }

        private void DisposeOmronSerialPort()
        {
            if (_plcPort != null)
            {
                var plcPort = _plcPort;
                _plcPort = null;

                //UnsubscribeDktEmergencyStopMonitor(plcPort);
                plcPort.MessageReceived -= PlcSerialPort_DataReceived;
                plcPort.CommunicationStateChanged -= PlcSerialPort_CommunicationStateChanged;
                plcPort.Initialized -= PlcSerialPort_Initialized;
                plcPort.ShowMessage -= PlcSerialPort_ShowMessage;

                plcPort.End();

                plcPort.Dispose();
            }
        }

        private void OnGlobalLanguageChanged(System.Globalization.CultureInfo cultureInfo)
        {
            Debugs.Get.MMI?.Info($"OnGlobalLanguageChanged({cultureInfo.DisplayName})");
            GlobalLanguageChanged?.Invoke(this, cultureInfo);
            TsmLangs.Culture = cultureInfo;
        }

        protected virtual void OnRunModeChanged(REFLOW_MODE mode)
        {
            Debugs.Get.MMI?.Info($"OnEqModeChanged({mode})");
            RunModeChanged?.Invoke(this, mode);

            ChangeBtnTurnOffTowerLampInManualModeEnabled();

            // 260601 jdh
            CurrentMode = mode;
            if (CurrentMode == REFLOW_MODE.AUTO && !PV.Get.DMemory[(int)DM.D41_SWITCH].IsBitOn(13))
            {
                StartTemperatureStabilizationDelayCheckTimer();
            }
            else
            {
                StopTemperatureStabilizationDelayCheckTimer();
            }
        }

        protected virtual void OnEqOperationTimeChanged(string time)
        {
            Debugs.Get.MMI?.Info($"OnEqOperationTimeChanged({time})");
            OperationTimeChanged?.Invoke(this, time);
        }

        protected virtual void OnEqAlarmedChanged(bool alarmed)
        {
            Debugs.Get.MMI?.Info($"OnEqAlarmedChanged({alarmed})");
            AlarmedChanged?.Invoke(this, alarmed);
        }

        private void OnTowerLampChanged(TOWER_LAMP state)
        {
            LampStateChanged?.Invoke(null, state);
        }

        private bool _standby;
        private void OnStandbyChanged(bool standby)
        {
            if (_standby != standby)
            {
                _standby = standby;
                Debugs.Get.MMI?.Info($"OnStandbyChanged({standby})");
                StandbyChanged?.Invoke(this, standby);
            }
        }

        private void OnAlStateChanged(Alarm alarm)
        {
            Debugs.Get.MMI?.Info($"OnAlStateChanged({alarm.ID}, {alarm.Error}, {alarm.Title})");
            AlarmStateChanged?.Invoke(null, alarm.ID, alarm.Error, alarm.Title);
        }

        private void OnAlarmLevelSettingChanged(Alarm alarm)
        {
            Debugs.Get.MMI?.Info($"OnAlarmLevelChanged({alarm.ID}, {alarm.LevelType})");
            AlarmLevelSettingChanged?.Invoke(this, alarm.ID, alarm.LevelType);
        }

        public int[] GetActiveAlarmIds()
        {
            var activeAlarmIds = new List<int>();
            var alarms = Alarms.Get();

            for (int i = 0; i < alarms.Count; i++)
            {
                if (alarms[i].Error)
                {
                    activeAlarmIds.Add(alarms[i].ID);
                }
            }

            return activeAlarmIds.ToArray();
        }

        public ALARM_LEVEL GetAlarmLevel(int alarmId)
        {
            var alarms = Alarms.Get();
            for (int i = 0; i < alarms.Count; i++)
            {
                if (alarms[i].ID == alarmId)
                {
                    return alarms[i].LevelType;
                }
            }

            return ALARM_LEVEL.DISABLE;
        }

        public AlarmSnapshot[] GetAlarmSnapshots()
        {
            var alarms = Alarms.Get();
            var snapshots = new AlarmSnapshot[alarms.Count];

            for (int i = 0; i < alarms.Count; i++)
            {
                var alarm = alarms[i];
                snapshots[i] = new AlarmSnapshot
                {
                    ID = alarm.ID,
                    Title = alarm.Title,
                    Level = alarm.LevelType,
                    IsActive = alarm.Error,
                };
            }

            return snapshots;
        }

        private void OnAlarmTitleSettingChanged(Alarm alarm)
        {
            Debugs.Get.MMI?.Info($"OnAlarmTitleChanged({alarm.ID}, {alarm.Title})");
            AlarmTitleSettingChanged?.Invoke(this, alarm.ID, alarm.Title);
        }

        private void OnAlarmLampSettingChanged(Alarm alarm)
        {
            Debugs.Get.MMI?.Info($"OnAlarmLampSettingChanged({alarm.ID}, {alarm.LampState})");
            AlarmLampSettingChanged?.Invoke(this, alarm.ID, alarm.LampState);
        }

        private void OnAlarmEnabledSettingChanged(Alarm alarm)
        {
            Debugs.Get.MMI?.Info($"OnAlarmEnabledChanged({alarm.ID}, {alarm.Enabled})");
            AlarmEnabledSettingChanged?.Invoke(this, alarm.ID, alarm.Enabled);
        }

        private void OnBuzzerSwitched(bool switched)
        {
            Debugs.Get.MMI?.Info($"OnBuzzerSwitched({switched})");
            AlarmBuzzerSwitched?.Invoke(this, switched);
        }

        private void OnJobFileSelected(string filePath)
        {
            PV.Get.SetSetting_PSA();

            Debugs.Get.MMI?.Info($"OnJobFileSelected({filePath})");
            JobFileSelected?.Invoke(this, filePath);
        }

        private void OnJobFileChangedByUser(object s, string filePath)
        {
            JobFileChangedByUser?.Invoke(this, filePath);
        }

        private void OnJobFileCreated(object s, string filePath)
        {
            SMS_SendModelList();

            Debugs.Get.MMI?.Info($"OnJobFileCreated({filePath})");
            JobFileCreated?.Invoke(this, filePath);

            OnJobListChanged(PV.Get.JobNames);
        }

        private void OnJobFileDeleted(object s, string filePath)
        {
            SMS_SendModelList();

            Debugs.Get.MMI?.Info($"OnJobFileDeleted({filePath})");
            JobFileDeleted?.Invoke(this, filePath);

            OnJobListChanged(PV.Get.JobNames);
        }

        private void OnJobFileRevised(object s, string jobFilePath)
        {
            PV.Get.SetSetting_PSA();

            Debugs.Get.MMI?.Info($"OnJobFileRevised({jobFilePath})");
            JobFileRevised?.Invoke(this, jobFilePath);
        }

        private void OnJobFileChangedByComm(object s, string filePath)
        {
            Debugs.Get.MMI?.Info($"OnJobFileAutoChangingCompleted({filePath})");
            JobFileChangedByComm?.Invoke(this, filePath);
        }

        private void OnJobListChanged(string[] jobList)
        {
            JobListChanged?.Invoke(this, jobList);
        }

        private void OnPcbCntExistingInReflow(int laneIndex, int count)
        {
            Debugs.Get.MMI?.Info($"OnPcbCntExistingInReflow({laneIndex}, {count})");
            PcbCntExistingInReflow?.Invoke(this, laneIndex, count);
        }

        private void OnPcbIncountChanged(int incount)
        {
            Debugs.Get.MMI?.Info($"OnPcbIncountChanged({incount})");
            PcbIncountChanged?.Invoke(this, incount);

            DisplayInTime_VerifyCvs(DateTime.Now);
        }

        private void OnPcbOutcountChanged(int outcount)
        {
            Debugs.Get.MMI?.Info($"OnPcbOutcountChanged({outcount})");
            PcbOutcountChanged?.Invoke(this, outcount);

            DisplayOutTime_VerifyCvs(DateTime.Now);
        }

        private void OnPcbExists(bool pcbExistsAllLane)
        {
            Debugs.Get.MMI?.Info($"OnPcbExists({pcbExistsAllLane})");
            PcbExists?.Invoke(this, pcbExistsAllLane);
        }

        private void OnBarcodeRead(int laneIdx, string barcode)
        {
            Debugs.Get.MMI?.Info($"OnBarcodeRead({laneIdx}, {barcode})");
            PcbBarcodeRead?.Invoke(this, laneIdx, barcode);

            try
            {
                new AutoClosingPopupForm1(barcode, 3000, this);

                if (LblBarcodeDisplay != null && !LblBarcodeDisplay.IsDisposed)
                {
                    LblBarcodeDisplay.Text = barcode;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI?.Error(ex);
                //TError.Error( ex );
            }
        }

        private void OnPcbLoaded(PCBInfo pcb)
        {
            Debugs.Get.MMI?.Info($"PCB IN  | Lane = {pcb.LaneNo} | BARCODE = {pcb.Barcode} | ERROR = {pcb.Error}");
            PcbLoaded?.Invoke(this, pcb);
        }

        private void OnPcbUnloaded(PCBInfo pcb)
        {
            Debugs.Get.MMI?.Info($"PCB OUT | Lane = {pcb.LaneNo} | BARCODE = {pcb.Barcode} | ERROR = {pcb.Error}");
            PcbUnloaded?.Invoke(this, pcb);
        }

        private void OnScannerTriggerChanged(int laneIndex)
        {
            Debugs.Get.MMI?.Info($"OnScannerTriggerChanged({laneIndex}, {PV.Get.BCD_TriggerState[laneIndex]})");
            BarcodeTriggerChanged?.Invoke(this, laneIndex, PV.Get.BCD_TriggerState[laneIndex]);
        }

        private void OnSmemaBlockChanged(int laneIndex, bool blocked)
        {
            Debugs.Get.MMI?.Info($"OnSmemaBlockChanged({laneIndex}, {blocked})");
            SmemaBlockChanged?.Invoke(this, laneIndex, blocked);
        }

        private void UpdateD5549_OnBcdSysTypeChanged(BcdSysType type)
        {
            if (BcdSysType == type)
                return;
            BcdSysType = type;

            if (type == BcdSysType.NONE)
            {
                if (LblBcdSysType != null && !LblBcdSysType.IsDisposed)
                {
                    LblBcdSysType.Visible = false;
                    LblBcdSysType.Text = "NONE";
                }
                if (LblBarcodeDisplay != null && !LblBarcodeDisplay.IsDisposed)
                {
                    LblBarcodeDisplay.Visible = false;
                    LblBarcodeDisplay.Text = "NONE";
                }
            }
            else if (type == BcdSysType.MES)
            {
                if (LblBcdSysType != null && !LblBcdSysType.IsDisposed)
                {
                    LblBcdSysType.Visible = true;
                    LblBcdSysType.Text = "MES";
                }
                if (LblBarcodeDisplay != null && !LblBarcodeDisplay.IsDisposed)
                {
                    LblBarcodeDisplay.Visible = true;
                }
            }
            else if (type == BcdSysType.PLC)
            {
                if (LblBcdSysType != null && !LblBcdSysType.IsDisposed)
                {
                    LblBcdSysType.Visible = true;
                    LblBcdSysType.Text = "PLC";
                }
                if (LblBarcodeDisplay != null && !LblBarcodeDisplay.IsDisposed)
                {
                    LblBarcodeDisplay.Visible = true;

                }
            }

            BarcodeSystemTypeChanged?.Invoke(this, type);
        }

        private void OnAutoRunButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnAutoRunButtonClicked");
            AutoRunButtonClicked?.Invoke(this);
        }
        private void OnManualRunButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnManualRunButtonClicked");
            ManualRunButtonClicked?.Invoke(this);
        }
        private void OnManualStopButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnManualStopButtonClicked");
            ManualStopButtonClicked?.Invoke(this);
        }
        private void OnAutoStopButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnAutoStopButtonClicked");
            AutoStopButtonClicked?.Invoke(this);
        }
        private void OnCleanButtonClicked()
        {
            _isModeChanging = true;

            StartAutoClean();
            UpdateAutoCleanDisplay(RUN_CLEAN);

            _isModeChanging = false;

            Debugs.Get.MMI?.Info($"OnCleanButtonClicked");
            CleanButtonClicked?.Invoke(this);
        }
        private void OnBypassButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnBypassButtonClicked");
            BypassButtonClicked?.Invoke(this);
        }
        private void OnAlarmResetButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnAlarmResetButtonClicked");
            AlarmResetButtonClicked?.Invoke(this);
        }
        private void OnBuzzerOffButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnBuzzerOffButtonClicked");
            BuzzerOffButtonClicked?.Invoke(this);
        }
        private void OnPcbRemoveButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnPcbRemoveButtonClicked");
            PcbRemoveButtonClicked?.Invoke(this);
        }
        private void OnPcbCountResetButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnPcbCountResetButtonClicked");
            PcbCountResetButtonClicked?.Invoke(this);
        }
        private void OnExitButtonClicked()
        {
            Debugs.Get.MMI?.Info($"OnExitButtonClicked");
            ExitButtonClicked?.Invoke(this);
        }

        protected virtual void OnPV_LoginChanged(bool isLogin, string loginId, LOGIN_LV loginType)
        {
            LoginStateChanged?.Invoke(this, isLogin, loginId, loginType);

            ChangeBtnTurnOffTowerLampInManualModeEnabled();
        }


        private void OnMmiInitialized()
        {
            // 260130 jdh
            // Use Barcode System 설정시 BeginInvoke 에러 수정
            MmiInitialized?.Invoke(this, null);
            //MmiInitialized?.BeginInvoke(this, null, new AsyncCallback(ar =>
            //{
            //    try
            //    {
            //        var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
            //        var caller = result.AsyncDelegate as TEvent;
            //        caller.EndInvoke(ar);
            //    }
            //    catch (Exception ex)
            //    {
            //        Debugs.Get.MMI.Error(ex);
            //    }
            //}), null);
        }
        protected virtual void OnMmiDisposing()
        {
            MmiDisposing?.BeginInvoke(this, null, new AsyncCallback(ar =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }), null);
        }
        protected virtual void OnChangeJobCompletedForBomareOption(string jobNameNoExt)
        {
            ChangeJobCompleted?.BeginInvoke(this, jobNameNoExt, new AsyncCallback(ar =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<string>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }), null);
        }

        protected virtual void OnRpmsPvChanged(int id, decimal value)
        {
            RpmsPvChanged?.Invoke(this, id, value);
        }

        private void ExecuteRecipeChangeForcely(string jobFileNameWitoutExt)
        {
            var dirPath = PREF2.Get.JobDirPath;
            var filePath = Path.Combine(dirPath, $"{jobFileNameWitoutExt}.tsm");
            ChangeJobAutomaticallyWithPath(filePath);
        }

        public bool ChangeReflowMode(REFLOW_MODE mode)
        {
            if (InvokeRequired)
            {
                return (bool)Invoke(new Func<REFLOW_MODE, bool>(ChangeReflowMode), mode);
            }

            var previousMode = PV.Get.ReflowMode;
            Debugs.Get.MMI.Info($"ChangeReflowMode requested. Previous={previousMode}, Target={mode}");

            if (IsPlcComError)
            {
                Debugs.Get.MMI.Error($"ChangeReflowMode rejected. PLC communication error. Target={mode}");
                return false;
            }

            if (previousMode == mode)
            {
                Debugs.Get.MMI.Info($"ChangeReflowMode skipped. Already in target mode. Target={mode}");
                return true;
            }

            switch (mode)
            {
                case REFLOW_MODE.AUTO:
                    ChangeAutoRun(false);
                    break;

                case REFLOW_MODE.MANUAL:
                    ChangeManualRun(false);
                    break;

                case REFLOW_MODE.AUTOSTOP:
                    if (PREF2.Get.Opt_DisableAutoStopWhenPcbExists && previousMode == REFLOW_MODE.AUTO && PV.Get.PcbExistsAll)
                    {
                        Debugs.Get.MMI.Error("ChangeReflowMode rejected. AutoStop is disabled while PCB exists.");
                        return false;
                    }
                    ChangeAutoStop(false);
                    break;

                case REFLOW_MODE.STOP:
                    ChangeStop(false);
                    break;

                case REFLOW_MODE.CLEAN:
                    ChangeAutoClean();
                    break;

                case REFLOW_MODE.BYPASS:
                    ChangeBypass(false);
                    break;

                default:
                    Debugs.Get.MMI.Error($"ChangeReflowMode rejected. Unsupported target mode. Target={mode}");
                    return false;
            }

            var changed = PV.Get.ReflowMode == mode;
            if (!changed)
            {
                Debugs.Get.MMI.Error($"ChangeReflowMode failed. Previous={previousMode}, Target={mode}, Current={PV.Get.ReflowMode}");
            }

            return changed;
        }

        private void ExecuteAlarmResetForcely()
        {
            ResetAlarm();
        }

        private void ResetAlarm()
        {
            if (uiMainBot_Btn_ResetAlarm.Enabled)
            {
                if (_plcPort.IsEmptyWriteCommands())
                {
                    _isModeChanging = _runState != RUN_CLEAN;

                    if (HasTemperatureLimitAlarm())
                    {
                        SuppressTemperatureLimitAlarmsUntilRestabilized("알람 리셋", true);
                    }

                    _plcPort.Update_ResetAlarm();
                    _plcPort?.Write(DM.D1205_AlarmOccurred3, 0);
                }

                OnAlarmResetButtonClicked();

                //2026-01-22 ssy
                //자동모드에서만 발생하는 알람일때 모드 전환 요청
                //수동모드 전환후 사용자가 확인해야할 필요가 존재
                //알람 메세지 창을 존재하게 유지하면서 재갱신할 필요성 존재.
                UpdateAlarmState();
            }
        }

        private void RemovePCB()
        {
            if (BtnDeletePCBIcon.Enabled)
            {
                string message = Langs.MESSAGE_DO_YOU_WANT_TO_REMOVE_PCB;
                if (DialogResult.OK == System.Windows.Forms.MessageBox.Show(message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                {
                    if (_plcPort.SettingOK)
                    {
                        _plcPort.Update_ResetPCB();

                        if (uiPcbMotionView != null)
                        {
                            for (int i = 0; i < uiPcbMotionView.Length; i++)
                            {
                                uiPcbMotionView[i].ClearPcb();
                            }
                        }

                        OnPcbRemoveButtonClicked();
                    }
                }
            }
        }

        private void TurnOffBuzzer()
        {
            if (uiMainBot_Btn_ResetBuzzer.Enabled)
            {
                if (_plcPort.IsEmptyWriteCommands())
                {
                    _isModeChanging = _runState != RUN_CLEAN;
                    _plcPort.Update_BuzzerOff();
                }
            }
        }

        private void ResetPCBCount()
        {
            if (BtnResetPCBCount.Enabled)
            {
                string message = Langs.MESSAGE_DO_YOU_WANT_TO_INITIALIZE_THE_QUANTITY_PCB_PRODUCTION;
                if (DialogResult.OK == System.Windows.Forms.MessageBox.Show(message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                {
                    if (_plcPort.SettingOK)
                    {
                        _plcPort.Update_ResetPcbCount();
                    }
                }
            }
        }

        enum AutoRunType { STEP, BATCH, CANCEL }

        private AutoRunType AskExeStepRun()
        {
            //var dlg = new MsgBox2("TSM Reflow", Langs.MESSAGE_Q_CHANGE_AUTO_MODE, Langs.BUTTON_PARTIAL,Langs.BUTTON_BATCH_RUN,Langs.BUTTON_CANCEL);
            var dlg = new MsgBox2("TSM Reflow", Langs.MESSAGE_Q_CHANGE_AUTO_MODE, Langs.BUTTON_OK, Langs.BUTTON_CANCEL);
            var result = dlg.ShowDialog2(this);
            //var type = result == Langs.BUTTON_PARTIAL ? AutoRunType.STEP:
            //    result == Langs.BUTTON_BATCH_RUN ? AutoRunType.BATCH:
            //    AutoRunType.CANCEL;

            if (result == Langs.BUTTON_OK)
            {
                return AutoRunType.STEP;
            }
            else
            {
                return AutoRunType.CANCEL;
            }
        }

        private bool AskWillAdjustCvw()
        {
            // The conveyor width of SV was different from PV. Do you want to change CVW?
            DialogResult dr = System.Windows.Forms.MessageBox.Show(
                Langs.MESSAGE_CONVEYOR_WIDTH_ADJUST_WHEN_DIFFERENCE_SV_WITH_PV,
                "TSM Reflow",
                System.Windows.Forms.MessageBoxButtons.OKCancel,
                MessageBoxIcon.Asterisk);
            return dr == DialogResult.OK;
        }

        private bool AskExeAutoRun()
        {
            // Do you want to change the auto mode?
            DialogResult dr = System.Windows.Forms.MessageBox.Show(
                Langs.MESSAGE_Q_CHANGE_AUTO_MODE,
                "TSM Reflow",
                System.Windows.Forms.MessageBoxButtons.OKCancel,
                MessageBoxIcon.Asterisk);
            return dr == DialogResult.OK;
        }

        private void OpenHelpDocument()
        {
            //ShowDialog_Help( 0 );
            var filePath = "";
            if (Langs.Culture.Name == "ko-KR")
            {
                filePath = @"Manual\MMI_KO.pdf";
            }
            else
            {
                filePath = @"Manual\MMI_EN.pdf";
            }
            //var filePath = PREF.Get().HelpDocPath;//@"Manual\MMI.pdf";
            if (System.IO.File.Exists(filePath))
            {
                System.Diagnostics.Process.Start(filePath);
            }
            else
            {
                System.Windows.Forms.MessageBox.Show(@"The help document did not exist. Copy the help document to the '" + System.IO.Path.GetDirectoryName(filePath) + "' directory MMI installed.");
                if (!System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(filePath)))
                {
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(filePath));
                }
            }
        }

        private void EnableUiBtn_ClearBuzzer()
        {
            uiMainBot_Btn_ResetBuzzer.Enabled = true;
        }

        private void DisableUiBtn_ClearBuzzer()
        {
            uiMainBot_Btn_ResetBuzzer.Enabled = false;
        }

        private LotoKeyWarningForm FormLotoKeyWarning;

        private async void ShowFormLotoKeyWarning()
        {
            await Task.Run(() =>
            {
                Invoke(new Action(() =>
                {
                    if (FormLotoKeyWarning == null)
                    {
                        FormLotoKeyWarning = new LotoKeyWarningForm();
                        FormLotoKeyWarning.ShowDialog(this);
                    }
                }));
            });
        }

        private void CloseFormLotoKeyWarning()
        {
            Invoke(new Action(() =>
            {
                if (FormLotoKeyWarning != null)
                {
                    FormLotoKeyWarning.Close();
                    FormLotoKeyWarning.Dispose();
                    FormLotoKeyWarning = null;
                }
            }));
        }

        private EmergencyStopForm FormEmergencyStop1;
        private EmergencyStopForm FormEmergencyStop2;
        private EmergencyStopForm FormEmergencyStop3;
        private EmergencyStopForm FormEmergencyStop4;

        // 261105 jdh 과열알람1,2 추가
        private EmergencyStopForm FormOverHeatInterlock1;
        private EmergencyStopForm FormOverHeatInterlock2;

        private async void ShowFormEmergencyStop1()
        {
            await Task.Run(() =>
            {
                Invoke(new Action(() =>
                {
                    // 261105 jdh 인터락 메세지박스 흡입형 체크가 되어있을 경우에 처리
                    // 261119 jdh DKT -> D영역으로 처리하도록 수정
                    if (PREF2.Get.UseInterlockMessageBoxSuctionType)
                    {
                        if (FormEmergencyStop1 == null)
                        {
                            FormEmergencyStop1 = new EmergencyStopForm(1);
                            FormEmergencyStop1.ShowDialog(this);
                        }
                    }
                }));
            });
        }

        private void CloseFormEmergencyStop1()
        {
            Invoke(new Action(() =>
            {
                if (FormEmergencyStop1 != null)
                {
                    FormEmergencyStop1.Close();
                    FormEmergencyStop1.Dispose();
                    FormEmergencyStop1 = null;
                }
            }));
        }

        private async void ShowFormEmergencyStop2()
        {
            await Task.Run(() =>
            {
                Invoke(new Action(() =>
                {
                    // 261105 jdh 인터락 메세지박스 흡입형 체크가 되어있을 경우에 처리
                    // 261119 jdh DKT -> D영역으로 처리하도록 수정
                    if (PREF2.Get.UseInterlockMessageBoxSuctionType)
                    {
                        if (FormEmergencyStop2 == null)
                        {
                            FormEmergencyStop2 = new EmergencyStopForm(2);
                            FormEmergencyStop2.ShowDialog(this);
                        }
                    }
                }));
            });
        }

        private void CloseFormEmergencyStop2()
        {
            Invoke(new Action(() =>
            {
                if (FormEmergencyStop2 != null)
                {
                    FormEmergencyStop2.Close();
                    FormEmergencyStop2.Dispose();
                    FormEmergencyStop2 = null;
                }
            }));
        }

        private async void ShowFormEmergencyStop3()
        {
            await Task.Run(() =>
            {
                Invoke(new Action(() =>
                {
                    // 261105 jdh 인터락 메세지박스 흡입형 체크가 되어있을 경우에 처리
                    // 261119 jdh DKT -> D영역으로 처리하도록 수정
                    if (PREF2.Get.UseInterlockMessageBoxSuctionType)
                    {
                        if (FormEmergencyStop3 == null)
                        {
                            FormEmergencyStop3 = new EmergencyStopForm(3);
                            FormEmergencyStop3.ShowDialog(this);
                        }
                    }
                }));
            });
        }

        private void CloseFormEmergencyStop3()
        {
            Invoke(new Action(() =>
            {
                if (FormEmergencyStop3 != null)
                {
                    FormEmergencyStop3.Close();
                    FormEmergencyStop3.Dispose();
                    FormEmergencyStop3 = null;
                }
            }));
        }

        private async void ShowFormEmergencyStop4()
        {
            await Task.Run(() =>
            {
                Invoke(new Action(() =>
                {
                    // 261105 jdh 인터락 메세지박스 흡입형 체크가 되어있을 경우에 처리
                    // 261119 jdh DKT -> D영역으로 처리하도록 수정
                    if (PREF2.Get.UseInterlockMessageBoxSuctionType)
                    {
                        if (FormEmergencyStop4 == null)
                        {
                            FormEmergencyStop4 = new EmergencyStopForm(4);
                            FormEmergencyStop4.ShowDialog(this);
                        }
                    }
                }));
            });
        }

        private void CloseFormEmergencyStop4()
        {
            Invoke(new Action(() =>
            {
                if (FormEmergencyStop4 != null)
                {
                    FormEmergencyStop4.Close();
                    FormEmergencyStop4.Dispose();
                    FormEmergencyStop4 = null;
                }
            }));
        }

        // 261105 jdh 인터락 메세지박스 흡입형 체크가 되어있을 경우에 처리
        private async void ShowFormOverHeatInterlock1()
        {
            await Task.Run(() =>
            {
                Invoke(new Action(() =>
                {
                    if (PREF2.Get.UseInterlockMessageBoxSuctionType)
                    {
                        if (FormOverHeatInterlock1 == null)
                        {
                            FormOverHeatInterlock1 = new EmergencyStopForm(1, $"{Langs.HeaterOverHeatAlarm} #1");
                            FormOverHeatInterlock1.ShowDialog(this);
                        }
                    }
                }));
            });
        }

        private void CloseFormOverHeatInterlock1()
        {
            Invoke(new Action(() =>
            {
                if (FormOverHeatInterlock1 != null)
                {
                    FormOverHeatInterlock1.Close();
                    FormOverHeatInterlock1.Dispose();
                    FormOverHeatInterlock1 = null;
                }
            }));
        }

        // 261105 jdh 인터락 메세지박스 흡입형 체크가 되어있을 경우에 처리
        private async void ShowFormOverHeatInterlock2()
        {
            await Task.Run(() =>
            {
                Invoke(new Action(() =>
                {
                    if (PREF2.Get.UseInterlockMessageBoxSuctionType)
                    {
                        if (FormOverHeatInterlock2 == null)
                        {
                            FormOverHeatInterlock2 = new EmergencyStopForm(2, $"{Langs.HeaterOverHeatAlarm} #2");
                            FormOverHeatInterlock2.ShowDialog(this);
                        }
                    }
                }));
            });
        }

        private void CloseFormOverHeatInterlock2()
        {
            Invoke(new Action(() =>
            {
                if (FormOverHeatInterlock2 != null)
                {
                    FormOverHeatInterlock2.Close();
                    FormOverHeatInterlock2.Dispose();
                    FormOverHeatInterlock2 = null;
                }
            }));
        }

        private CoverOpenWarningForm frmCoverOpenWarning;

        private async void ShowFrmCoverOpenWarning()
        {
            await Task.Run(() =>
            {
                Invoke(new Action(() =>
                {
                    if (frmCoverOpenWarning == null)
                    {
                        frmCoverOpenWarning = new CoverOpenWarningForm();
                        frmCoverOpenWarning.ShowDialog(this);
                    }
                }));
            });
        }

        private void CloseFrmCoverOpenWarning()
        {
            Invoke(new Action(() =>
            {
                if (frmCoverOpenWarning != null)
                {
                    frmCoverOpenWarning.Close();
                    frmCoverOpenWarning.Dispose();
                    frmCoverOpenWarning = null;
                }
            }));
        }

        public IReflowEvent Ev => this;

        // IO16
        public event Action<bool> IO1600Changed;
        public event Action<bool> IO1601Changed;
        public event Action<bool> IO1602Changed;
        public event Action<bool> IO1603Changed;
        public event Action<bool> IO1604Changed;
        public event Action<bool> IO1605Changed;
        public event Action<bool> IO1606Changed;
        public event Action<bool> IO1607Changed;
        public event Action<bool> IO1608Changed;
        public event Action<bool> IO1609Changed;
        public event Action<bool> IO1610Changed;
        public event Action<bool> IO1611Changed;
        public event Action<bool> IO1612Changed;
        public event Action<bool> IO1613Changed;
        public event Action<bool> IO1614Changed;
        public event Action<bool> IO1615Changed;

        public void WritePvLog(string barcode)
        {
            var now = DateTime.Now;

            SaveLog_PV(PREF.Get().Language, now, GetPvLogValues(now, false, barcode), !barcode.IsNullOrEmpty());
        }

        // duct control
        public void AddExhaustDuctControl(UserControl view)
        {
            if (!PnlExhaustDuctControlMonitor?.Controls?.Contains(view) ?? false)
            {
                TabExhaustDuctControlMonitor.SuspendLayout();
                PnlExhaustDuctControlMonitor.Controls.Add(view);
                TabExhaustDuctControlMonitor.ResumeLayout(false);
            }
        }

        public void RemoveExhaustDuctControl(UserControl view)
        {
            if (PnlExhaustDuctControlMonitor?.Controls?.Contains(view) ?? false)
            {
                TabExhaustDuctControlMonitor.SuspendLayout();
                PnlExhaustDuctControlMonitor.Controls.Remove(view);
                TabExhaustDuctControlMonitor.ResumeLayout(false);

            }
        }

        // regulator monitor
        public void AddRegulatorPressureMonitor(UserControl view)
        {
            if (!PnlRegulatorPressureMonitor?.Controls?.Contains(view) ?? false)
            {
                TabRegulatorPressureMonitor.SuspendLayout();
                PnlRegulatorPressureMonitor.Controls.Add(view);
                TabRegulatorPressureMonitor.ResumeLayout(false);
            }
        }

        public void RemoveRegulatorPressureMonitor(UserControl view)
        {
            if (PnlRegulatorPressureMonitor?.Controls?.Contains(view) ?? false)
            {
                TabRegulatorPressureMonitor.SuspendLayout();
                PnlRegulatorPressureMonitor.Controls.Remove(view);
                TabRegulatorPressureMonitor.ResumeLayout(false);
            }
        }

        // n2 flux control
        public void AddN2FluxControlView(UserControl view)
        {
            if (!PnlN2FlowrateControlMonitor?.Controls?.Contains(view) ?? false)
            {
                TabN2FlowrateControlMonitor.SuspendLayout();
                PnlN2FlowrateControlMonitor.Controls.Add(view);
                TabN2FlowrateControlMonitor.ResumeLayout(false);
            }
        }

        public void RemoveN2FluxControlView(UserControl view)
        {
            if (PnlN2FlowrateControlMonitor?.Controls?.Contains(view) ?? false)
            {
                TabN2FlowrateControlMonitor.SuspendLayout();
                PnlN2FlowrateControlMonitor.Controls.Remove(view);
                TabN2FlowrateControlMonitor.ResumeLayout(false);
            }
        }

        // EC monitor
        public void AddEcMotorMonitor(Control control)
        {
            if (!pnlEcMotorMonitor.Controls.Contains(control))
            {
                pnlEcMotorMonitor.Controls.Add(control);
            }
        }

        public void RemoveEcMotorMonitor(Control control)
        {
            if (pnlEcMotorMonitor.Controls.Contains(control))
            {
                pnlEcMotorMonitor.Controls.Remove(control);
            }
        }

        // basic
        public bool IsJobFileExists(string jobName)
        {
            if (jobName.IsNullOrEmpty())
                return false;

            var jobFilePath = PREF2.Get.GetJobFilePath(jobName);
            if (jobFilePath.IsNullOrEmpty())
                return false;

            return System.IO.File.Exists(jobFilePath);
        }

        public void SetLatestBarcodeInfo(int laneIdx, string barcode)
        {
            _LatestBarcodeInfos?.TrySet(laneIdx, barcode);
        }

        public void SetLatestBoardInfo(int laneIdx, dynamic boardInfo)
        {
            _LatestBoardInfos[laneIdx] = boardInfo;
        }

        private AlarmMessageBox _alarmMessageBox = new AlarmMessageBox();

        public void ShowAlarmMessageBox(params string[] messages)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowAlarmMessageBox(messages)));
                return;
            }

            _alarmMessageBox?.Close();
            _alarmMessageBox?.Dispose();

            _alarmMessageBox = new AlarmMessageBox()
            {
                MessageFont = new Font("맑은 고딕", 20, FontStyle.Bold),
                MessageColor = Color.LightCoral,
                StartPosition = FormStartPosition.CenterParent,
            };

            for (int i = 0; i < messages?.Length; i++)
            {
                _alarmMessageBox.AppendLine(messages[i]);
            }

            _alarmMessageBox.Show(this);
        }

        public void TriggerAlarm(params string[] alarms)
        {
            Invoke(new Action(() =>
            {
                var mbox = new AlarmMessageBox();
                mbox.StartPosition = FormStartPosition.WindowsDefaultLocation;
                for (int i = 0; i < alarms?.Length; i++)
                {
                    mbox.AppendLine(alarms[i]);
                }
                mbox.Show(this);

                _plcPort?.WirteD1247_00_TriggerAlarm(true);
            }));
        }

        private WaitingForm _FrmJobChanging;

        public async void ChangeJob(string jobNameNoExt)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ChangeJob(jobNameNoExt)));
                return;
            }

            // 260124 jdh SK하이닉스 이천 레시피 변경시 WaitingForm 무한 루프 의심가는 부분 수정
            //while (_FrmJobChanging != null)
            if (_FrmJobChanging != null)
            {
                _FrmJobChanging?.Close();
                _FrmJobChanging?.Dispose();
                _FrmJobChanging = null;
                await Task.Delay(3000);
            }

            using (_FrmJobChanging = new WaitingForm(this))
            {
                ChangeReflowMode(REFLOW_MODE.MANUAL);
                await Task.Delay(1000);

                while (Pv.PcbExistsAll)
                {
                    await Task.Delay(3000);
                }
                await Task.Delay(5000);

                var filePath = PREF2.Get.GetJobFilePath(jobNameNoExt);
                ChangeJobAutomaticallyWithPath(filePath);
                await Task.Delay(5000);

                ChangeReflowMode(REFLOW_MODE.AUTO);
            }
            _FrmJobChanging = null;

            OnChangeJobCompletedForBomareOption(jobNameNoExt);
        }

        public void DeleteJob(string jobNameNoExt)
        {
            if (PV.Get.JobNameNoExt == jobNameNoExt)
            {
                return;
            }
            var filePath = PREF2.Get.GetJobFilePath(jobNameNoExt);
            if (filePath.FileExists())
            {
                System.IO.File.Delete(filePath);
            }
        }

        /// <summary>
        /// 상단 알림 패널에 작성되는 문구
        /// </summary>
        /// <param name="notice"></param>
        public void Notice(string notice)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string>(Notice), notice);
            }
            else
            {
                if (++noticeLineCount >= 200)
                {
                    uiMainMidTop_Tbx_Notice.Clear();
                    noticeLineCount = 0;
                }
                uiMainMidTop_Tbx_Notice.AppendText((uiMainMidTop_Tbx_Notice.TextLength != 0 ? "\r\n" : "") + DateTime.Now.ToString("yyy.MM.dd_HH:mm:ss") + "  " + notice);
                Debugs.Get.MMINotice?.Info(notice);
            }
        }

        // plc
        public void WriteDM(DM plc, int value)
        {
            _plcPort?.Write(plc, value);
        }

        public void WriteAlarm3(int bit)
        {
            if (0 <= bit && bit <= 15)
                WriteDM(DM.D1207_AlarmButtons3, 0.SetBit(bit));
        }

        public void WriteAlarm4(int bit)
        {
            if (0 <= bit && bit <= 15)
                WriteDM(DM.D1257_AlarmButtons4, 0.SetBit(bit));
        }

        // 261107 jdh 알람5 추가
        public void WriteAlarm5(int bit)
        {
            if (0 <= bit && bit <= 15)
                WriteDM(DM.D1279_AlarmButtons5, 0.SetBit(bit));
        }
        public void WriteD1206_04_SmemaBlock(Lane lane, bool block)
        {
            _plcPort?.WriteD1206_04_SmemaBlock(lane, block);
        }

        public void WriteD1206_SmemaScanPending(Lane lane)
        {
            _plcPort?.WriteD1206_SmemaScanPending(lane);
        }

        public void WriteD1206_12_SmemaPulse(Lane lane)
        {
            _plcPort?.WriteD1206_12_SmemaPulse(lane);
        }

        public void WriteD1246_00_Buzzer(bool on)
        {
            _plcPort?.WirteD1246_00_BuzzerOn(on);
        }

        public void WriteD1207_12_ScannerError(Lane lane)
        {
            _plcPort?.WriteD1207_12_ScannerError(lane);
        }

        public void WriteD1207_08_BarcodeError(Lane lane)
        {
            _plcPort?.WriteD1207_08_BarcodeError(lane);
        }

        // 동아전기 부품 바코드 알람
        public void SetScannerAlarm()
        {
            _plcPort?.SetScannerAlarm();
        }

        /// <summary>
        /// lkb 260722 은일 장비 폭 정보 송수신 에러
        /// </summary>
        /// <param name="IsOn"></param>
        public void WriteD1258_04_Error(bool IsOn)
        {
            _plcPort?.WriteD1258_04_Error(IsOn);
        }

        public void WriteD3602_00_STD_TSM_READY(bool isREADY)
        {
            _plcPort?.WriteD3602_00_STD_TSM_READY(isREADY);
        }

        public void WriteD3602_02_1LSCANNEROK()
        {
            //Console.WriteLine("스캐너오케이 TO plc start");
            _plcPort?.WriteD3602_02_1LSCANNEROK();
        }

        public void WriteD3602_06_2LSCANNEROK()
        {
            _plcPort?.WriteD3602_06_2LSCANNEROK();
        }


        public void WriteD3603_ProductExitTimeout(int value)
        {
            _plcPort?.WriteD3603_ProductExitTimeout(value);
        }

        // menu
        public void AddMenu(ToolStripMenuItem menu)
        {
            if (!uiMainMenuStrip.Items.Contains(menu))
            {
                uiMainMenuStrip.Items.Add(menu);
            }
        }

        public void RemoveMenu(ToolStripMenuItem menu)
        {
            if (uiMainMenuStrip.Items.Contains(menu))
            {
                uiMainMenuStrip.Items.Remove(menu);
            }
        }

        // tool strip
        public void AddToolStripButton(ToolStripButton button)
        {
            if (!uiMainToolStrip.Items.Contains(button))
            {
                uiMainToolStrip.Items.Add(button);
            }
        }

        public void RemoveToolStripButton(ToolStripButton button)
        {
            if (uiMainToolStrip.Items.Contains(button))
            {
                uiMainToolStrip.Items.Remove(button);
            }
        }

        public void AddToolStripLabel(ToolStripLabel label)
        {
            if (!uiMainToolStrip.Items.Contains(label))
            {
                uiMainToolStrip.Items.Add(label);
            }
        }

        public void RemoveToolStripLabel(ToolStripLabel label)
        {
            if (uiMainToolStrip.Items.Contains(label))
            {
                uiMainToolStrip.Items.Remove(label);
            }
        }

        // main form change
        public void ChangeMainFormWidth(int width)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ChangeMainFormWidth(width)));
                return;
            }

            this.WindowState = FormWindowState.Normal;
            this.Width = width;

            ResizeMainForm(false);
        }

        public void ChangeMainFormHeight(int height)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ChangeMainFormHeight(height)));
                return;
            }

            this.Height = height;

            ResizeMainForm(false);
        }

        public void ChangeMainFormLocation(Point point)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ChangeMainFormLocation(point)));
                return;
            }

            Location = point;
        }

        public void ShowMsgBox2(string msg, params string[] btnTexts)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowMsgBox2(msg, btnTexts)));
                return;
            }

            MsgBox2.Show(this, "TSM", msg, btnTexts);
        }

        public List<PCBInfo> GetLoadedPCBList(Lane lane)
        {
            if (uiPcbMotionView == null) return null;
            if (uiPcbMotionView.Length == 0) return null;

            var loadedPCBInfoList = new List<PCBInfo>();

            switch (lane)
            {
                case Lane.Lane1:
                    {
                        if (uiPcbMotionView.Length < 1 || uiPcbMotionView[0] == null) return null;
                        loadedPCBInfoList = uiPcbMotionView[0].GetPCBInfoList();
                    }
                    break;
                case Lane.Lane2:
                    {
                        if (uiPcbMotionView.Length < 2 || uiPcbMotionView[1] == null) return null;
                        loadedPCBInfoList = uiPcbMotionView[1].GetPCBInfoList();
                    }
                    break;
                case Lane.Lane3:
                    {
                        if (uiPcbMotionView.Length < 3 || uiPcbMotionView[2] == null) return null;
                        loadedPCBInfoList = uiPcbMotionView[2].GetPCBInfoList();
                    }
                    break;
                case Lane.Lane4:
                    {
                        if (uiPcbMotionView.Length < 4 || uiPcbMotionView[3] == null) return null;
                        loadedPCBInfoList = uiPcbMotionView[3].GetPCBInfoList();
                    }
                    break;
                case Lane.All:
                    {
                        loadedPCBInfoList = uiPcbMotionView.Select(x => x.GetPCBInfoList()).Aggregate((x, y) => x.Concat(y).ToList());
                    }
                    break;
                default:
                    break;
            }

            return loadedPCBInfoList;
        }

        public Panel PnlMidBackgroundPanel => pnlPageDisplay1;
        public Panel PnlTopHeaterMonitorPanel => uiTopHeaterMonitorPanel;
        public Panel PnlBotHeaterMonitorPanel => uiBotHeaterMonitorPanel;

        public NLogger5 DebugLog => Debugs.Get.MMI;
        public Form MainForm => this;
        public IPV Pv => PV.Get;
        public int[] DMemory => PV.Get.DMemory;

        public int CountTmp => PREF.Get().NumEntireZone;
        public int CountBms => PREF.Get().BmsNum;
        public int CountCvs => PREF.Get().CvsNum;
        public int CountCvw => PREF.Get().CvwNum;

        public System.Globalization.CultureInfo Culture => Langs.Culture;

        public event TEvent<System.Globalization.CultureInfo> GlobalLanguageChanged;

        public event TEvent<REFLOW_MODE> RunModeChanged;
        public event TEvent<string> OperationTimeChanged;
        public event TEvent<TOWER_LAMP> LampStateChanged;
        public event TEvent<bool> StandbyChanged;

        public event TEvent<bool> AlarmedChanged;
        public event TEvent<int, bool, string> AlarmStateChanged;
        public event TEvent<int, ALARM_LEVEL> AlarmLevelSettingChanged;
        public event TEvent<int, string> AlarmTitleSettingChanged;
        public event TEvent<int, TOWER_LAMP> AlarmLampSettingChanged;
        public event TEvent<int, bool> AlarmEnabledSettingChanged;
        public event TEvent<bool> AlarmBuzzerSwitched;

        public event TEvent<string> JobFileChangedByUser;
        public event TEvent<string> JobFileSelected;
        public event TEvent<string> JobFileCreated;
        public event TEvent<string> JobFileDeleted;
        public event TEvent<string> JobFileRevised;
        public event TEvent<string> JobFileChangedByComm;
        public event TEvent<string[]> JobListChanged;

        public event TEvent<bool> PcbExists;
        public event TEvent<int, int> PcbCntExistingInReflow;
        public event TEvent<int> PcbIncountChanged;
        public event TEvent<int> PcbOutcountChanged;
        public event TEvent<int, string> PcbBarcodeRead;
        public event TEvent<PCBInfo> PcbLoaded;
        public event TEvent<PCBInfo> PcbUnloaded;
        public event TEvent<int> PcbStopCheckTimeChanged;

        public event TEvent<int, bool> BarcodeTriggerChanged;
        public event TEvent<BcdSysType> BarcodeSystemTypeChanged;

        public event TEvent<int, bool> SmemaBlockChanged;
        public event TEvent<int, bool> SmemaFwdMachineActivated;
        public event TEvent<int, bool> SmemaBwdMachineActivated;
        public event TEvent<decimal> SmemaDelayTimeChanged;

        public event TEvent AutoRunButtonClicked;
        public event TEvent AutoStopButtonClicked;
        public event TEvent ManualRunButtonClicked;
        public event TEvent ManualStopButtonClicked;
        public event TEvent CleanButtonClicked;
        public event TEvent BypassButtonClicked;
        public event TEvent AlarmResetButtonClicked;
        public event TEvent BuzzerOffButtonClicked;
        public event TEvent PcbRemoveButtonClicked;
        public event TEvent PcbCountResetButtonClicked;
        public event TEvent ExitButtonClicked;

        public event TEvent<int> SV_EntrZoneCountChanged;
        public event TEvent<int> SV_HeatZoneCountChanged;
        public event TEvent<int> SV_CoolZoneCountChanged;
        public event TEvent<int> SV_ExitZoneCountChanged;

        public event TEvent<int, float, float> TmpSvChanged;
        public event TEvent<int, float, float> TmpPvChanged;
        public event TEvent<float[]> TmpErrorLclChanged;
        public event TEvent<float[]> TmpErrorUclChanged;
        public event TEvent<float[]> TmpWarningLclChanged;
        public event TEvent<float[]> TmpWarningUclChanged;

        public event TEvent<float, float> AirSvChanged;
        public event TEvent<float, float> AirPvChanged;
        public event TEvent<string> AirUnitChanged;
        public event TEvent<string> AirModeChanged;
        public event TEvent<decimal> AirLclChanged;
        public event TEvent<decimal> AirUclChanged;
        public event TEvent<int> AirBlockingTimeChanged;

        public event TEvent<int, float, float> CvsSvChanged;
        public event TEvent<int, float, float> CvsPvChanged;
        public event TEvent<string> CvsUnitChanged;
        public event TEvent<int, string> CvsNameChanged;
        public event TEvent<decimal> CvsLclChanged;
        public event TEvent<decimal> CvsUclChanged;

        public event TEvent<int, decimal, decimal> CvwSvChanged;
        public event TEvent<int, decimal, decimal> CvwPvChanged;
        public event TEvent<int, string> CvwNameChanged;
        public event TEvent<string> CvwUnitChanged;
        public event TEvent<decimal> CvwLclChanged;
        public event TEvent<decimal> CvwUclChanged;

        public event TEvent<int, float, float> BmsSvChanged;
        public event TEvent<int, float, float> BmsPvChanged;
        public event TEvent<string> BmsUnitChanged;
        public event TEvent<int, string> BmsNameChanged;
        public event TEvent<decimal> BmsLclChanged;
        public event TEvent<decimal> BmsUclChanged;

        public event TEvent<bool> SubCoolMotorOffChanged;

        public event TEvent<float[]> PsaFlowrateChanged;

        public event TEvent<int> HanwhaTechwin_EqStateStateChanged;

        public event TEvent<bool, string, LOGIN_LV> LoginStateChanged;

        public event TEvent<float, float> AccN2FluxChanged;
        public event TEvent<float, float> CurN2FluxChanged;
        public event TEvent<float, float> AccPowerChanged;
        public event TEvent<float, float> CurPowerChanged;

        public event TEvent<bool> RtpmClosed;
        public event TEvent<int, float> RtpmSensorChanged;

        // 260307 jdh 전시회
        public event TEvent<int> N2PressureChanged;
        public event TEvent<bool, int> FlowRatePvChanged;
        public event TEvent<int> O2AnalyzerSolValveStateChanged;

        #region SV Events
        public event TEvent<float, float> RtpmRcp1stSoakTempValueChanged;
        public event TEvent<float, float> RtpmRcp1stSoakSlopeValueChanged;
        public event TEvent<float, float> RtpmRcp1stSoakTimeValueChanged;

        public event TEvent<float, float> RtpmRcp2ndSoakTempValueChanged;
        public event TEvent<float, float> RtpmRcp2ndSoakSlopeValueChanged;
        public event TEvent<float, float> RtpmRcp2ndSoakTimeValueChanged;

        public event TEvent<float, float> RtpmRcpCoolingTempValueChanged;
        public event TEvent<float, float> RtpmRcpCoolingSlopeValueChanged;
        public event TEvent<float, float> RtpmRcpCoolingTimeValueChanged;

        public event TEvent<float, float> RtpmRcpPreHeatTempValueChanged;
        public event TEvent<float, float> RtpmRcpPreHeatTimeValueChanged;

        public event TEvent<float, float> RtpmRcpReflowTempValueChanged;
        public event TEvent<float, float> RtpmRcpReflowTimeValueChanged;

        public event TEvent<float, float> RtpmRcpPeakTmpTempValueChanged;
        #endregion

        #region CH Events
        public event TEvent<int, float> RtpmSvRising1TimeValueChanged;
        public event TEvent<int, float> RtpmSvRising1PwiValueChanged;
        public event TEvent<int, float> RtpmSvRising1SlopeValueChanged;

        public event TEvent<int, float> RtpmSvRising2TimeValueChanged;
        public event TEvent<int, float> RtpmSvRising2PwiValueChanged;
        public event TEvent<int, float> RtpmSvRising2SlopeValueChanged;

        public event TEvent<int, float> RtpmSvCoolingTimeValueChanged;
        public event TEvent<int, float> RtpmSvCoolingPwiValueChanged;
        public event TEvent<int, float> RtpmSvCoolingSlopeValueChanged;

        public event TEvent<int, float> RtpmSvPreHeatTimeValueChanged;
        public event TEvent<int, float> RtpmSvPreHeatPwiValueChanged;

        public event TEvent<int, float> RtpmSvPreHeatSlopeValueChanged;

        public event TEvent<int, float> RtpmSvReflowTimeValueChanged;
        public event TEvent<int, float> RtpmSvReflowPwiValueChanged;
        public event TEvent<int, float> RtpmSvReflowSlopeValueChanged;

        public event TEvent<int, float> RtpmSvPeakTmpTempValueChanged;
        public event TEvent<int, float> RtpmSvPeakTmpPwiValueChanged;
        #endregion

        #region TC Events
        public event TEvent<int, float> RtpmPvPreheat_TimeValueChanged;
        public event TEvent<int, float> RtpmPvPreheat_PwiValueChanged;
        public event TEvent<int, float> RtpmPvPreheat_SlopeValueChanged;

        public event TEvent<int, float> RtpmPvRampUp_TimeValueChanged;
        public event TEvent<int, float> RtpmPvRampUp_PwiValueChanged;
        public event TEvent<int, float> RtpmPvRampUp_SlopeValueChanged;

        public event TEvent<int, float> RtpmPvCooling_TimeValueChanged;
        public event TEvent<int, float> RtpmPvCooling_PwiValueChanged;
        public event TEvent<int, float> RtpmPvCooling_SlopeValueChanged;

        public event TEvent<int, float> RtpmPvSoaking_TimeValueChanged;
        public event TEvent<int, float> RtpmPvSoaking_PwiValueChanged;
        public event TEvent<int, float> RtpmPvSoaking_SlopeValueChanged;

        public event TEvent<int, float> RtpmPvReflow_TimeValueChanged;
        public event TEvent<int, float> RtpmPvReflow_PwiValueChanged;
        public event TEvent<int, float> RtpmPvReflow_SlopeValueChanged;

        public event TEvent<int, float> RtpmPvPeakTmp_TempValueChanged;
        public event TEvent<int, float> RtpmPvPeakTmp_PwiValueChanged;

        #endregion

        public event TEvent<int, float> RppmPvChanged;
        public event TEvent<string> RtsmRecipeChanged;
        public event TEvent<int, float> RtsmSvChanged;
        public event TEvent<int, float> RtsmPvChanged;
        public event TEvent MmiInitialized;
        public event TEvent MmiDisposing;
        public event TEvent<string> ChangeJobCompleted;
        public event TEvent<int, decimal> RpmsPvChanged;

        public event Action<int> IO00Changed;
        public event Action<int> IO01Changed;
        public event Action<int> IO02Changed;
        public event Action<int> IO03Changed;
        public event Action<int> IO04Changed;
        public event Action<int> IO05Changed;
        public event Action<int> IO06Changed;
        public event Action<int> IO07Changed;
        public event Action<int> IO08Changed;
        public event Action<int> IO09Changed;
        public event Action<int> IO10Changed;
        public event Action<int> IO11Changed;
        public event Action<int> IO12Changed;
        public event Action<int> IO13Changed;
        public event Action<int> IO14Changed;
        public event Action<int> IO15Changed;

        private void InitializeGlobalLanguage()
        {
            uiMenu_LogIn.Text = LoginForm.Login ? Langs.MENU_LOGOUT : Langs.MENU_LOGIN;
            MnuFile.Text = Langs.MENU_FILE;
            MnuOpenRecipe.Text = Langs.MENU_FILE_OPEN;
            MnuSaveAsRecipe.Text = Langs.MENU_FILE_SAVE_AS;
            MnuEditRecipe.Text = Langs.MENU_FILE_EDIT;
            MnuDeleteRecipe.Text = Langs.MENU_FILE_DELETE;
            MnuExitProgram.Text = Langs.MENU_FILE_EXIT;
            Menu_Run.Text = Langs.MENU_RUN;
            MnuChangeAuto.Text = Langs.MENU_RUN_AUTO;
            MnuChangeAutoStop.Text = Langs.MENU_RUN_AUTO_STOP;
            MnuChangeManual.Text = Langs.MENU_RUN_MANUNAL;
            MnuChangeStop.Text = Langs.MENU_RUN_STOP;
            uiMenu_Run_Clean.Text = Langs.MENU_RUN_CLEAN;
            MnuShowReflowSetup.Text = Langs.MENU_SETUP;
            MnuShowOperation.Text = Langs.MENU_OPERATE;
            MnuEnvironment.Text = Langs.MENU_ENVIRONMENT;
            uiMenu_Environment_Lubrication.Text = Langs.MENU_ENVIRONMENT_LUBRICATION;
            uiMenu_Environment_AlarmLevelSetup.Text = Langs.MENU_ENVIRONMENT_ALARM_LEVEL_SETUP;
            uiMenu_Environment_Advance.Text = Langs.MENU_ENVIRONMENT_ADVANCE;
            uiMenu_Environment_MaintenanceSchedule.Text = Langs.MENU_ENVIRONMENT_MAINTENANCE_SCHEDULE;
            uiMenu_Enviroment_AlarmGuide.Visible = PREF2.Get.UseAlarmGuide;
            uiMenu_Enviroment_AlarmGuide.Text = Langs.ALARM_GUIDE_LIBRARY_TITLE;
            Menu_ProductionControl.Text = Langs.MENU_PRODUCTION_CONTROL;
            uiMenu_ProductionControl_UserSettings.Text = Langs.MENU_PRODUCTION_CONTROL_USER_SETTINGS;
            uiMenu_ProductionControl_IODisplay.Text = Langs.MENU_PRODUCTION_CONTROL_IO_MONITOR;
            uiMenu_ProductionControl_PVCycle.Text = Langs.MENU_PRODUCTION_CONTROL_PVCYCLE;
            uiMenu_ProductionControl_ErrorLog.Text = Langs.MENU_PRODUCTION_CONTROL_ERROR_LOG;
            uiMenu_ProductionControl_PVLog.Text = Langs.MENU_PRODUCTION_CONTROL_PV_LOG;
            uiMenu_ProductionControl_MotorSensorStatus.Text = Langs.BlowMotorStopInfo;
            uiMenu_ProductionControl_Power.Text = Langs.ELECTRIC_ENERGY_STATUS;
            uiMenu_ProductionControl_Flowrate.Text = Langs.FLOW_RATE_STATUS;
            uiMenu_Help.Text = Langs.MENU_HELP;
            uiMenu_Help_Help.Text = Langs.MENU_HELP;
            uiMenu_Help_Version.Text = Langs.MENU_VERSION;
            uiMenu_MultiTasking.Text = Langs.MULTI_TASKING;

            uiMainMiddleTop_Lbl_BuzzerAlarm.Text = Langs.INFORMATION_BUZZER_ALARM;
            uiMainMiddleTop_Lbl_BuzzerWarning.Text = Langs.INFORMATION_BUZZER_WARNING;
            uiMainMiddleTop_Lbl_BuzzerRun.Text = Langs.INFORMATION_BUZZER_RUN;
            uiMainMidTop_Lbl_RunStatus.Text = Langs.INFORMATION_MODE_STATUS;
            uiMainMidTop_Lbl_FileName.Text = Langs.INFORMATION_FILENAME;
            uiMainMidTop_Lbl_FilePath.Text = Langs.INFORMATION_FILEPATH;
            uiMainMidTop_Lbl_AlarmStatus.Text = Langs.MESSAGE_STATUS_ERROR;
            uiMainMidTop_Lbl_Maintenance.Text = Langs.MESSAGE_STATUS_MAINTENANCE;
            uiMainMidTop_Lbl_Notice.Text = Langs.MESSAGE_STATUS_NOTICE;

            BtnOpenRecipe.ToolTipText = Langs.OPEN;
            BtnShowReflowSetup.ToolTipText = Langs.SETUP;
            BtnShowOperation.ToolTipText = Langs.OPERATE;
            BtnShowAdvanced.ToolTipText = Langs.MENU_ENVIRONMENT_ADVANCE;
            BtnShowAlarmLevel.ToolTipText = Langs.MENU_ENVIRONMENT_ALARM_LEVEL_SETUP;
            BtnShowMaintenaceMessage.ToolTipText = Langs.MENU_ENVIRONMENT_MAINTENANCE_SCHEDULE;
            BtnShowLubrication.ToolTipText = Langs.MENU_ENVIRONMENT_LUBRICATION;
            BtnShowPSA.ToolTipText = Langs.OVEN_SETTING_DIALOG_TAB_PSA;
            Btn_PVLog.ToolTipText = Langs.MENU_PRODUCTION_CONTROL_PV_LOG;
            Btn_AlarmLog.ToolTipText = Langs.MENU_PRODUCTION_CONTROL_ERROR_LOG;
            uiMainTop_Btn_Help.ToolTipText = Langs.HELP;
            uiMainTop_Btn_TmpOffset.ToolTipText = Langs.USE_TEMP_CALB;
            uiMainTop_Btn_O2Control.ToolTipText = Langs.USE_O2_CONTROL_AUTO;
            uiMainTop_Btn_WeeklyTimer.Text = Langs.USE_WEEK_TIMER;

            uiBtn_HideInfo.Text = uiMainMidBot.Panel2Collapsed ? Langs.SHOW_INFORMATION : Langs.HIDE_INFORMATION;

            /****************************************/

            uiInverterMonitor?.SetLabelText(Langs.SECTION, Langs.PV, Langs.SV);

            CtrConveyorInfoView?.SetLabelText(Langs.SECTION, Langs.PV, Langs.SV);

            uiInCountDisplay?.ChangeName(Langs.PCB_INPUT_COUNT);

            uiOutCountDisplay?.ChangeName(Langs.PCB_OUTPUT_COUNT);

            if (uiWorkingTimeMonitor != null)
            {
                uiWorkingTimeMonitor.LabelText = Langs.ACCUMULATED_RUNTIME;
            }

            if (uiConsumptionMonitor != null)
            {
                uiConsumptionMonitor.LabelText = Langs.ACCUMULATED_RUNTIME;
                uiConsumptionMonitor.SetLabelTotal(Langs.TOTAL_AMOUNT);
                uiConsumptionMonitor.SetLabelCurrent(Langs.INSTANTANEOUS_AMOUNT);
                uiConsumptionMonitor.SetLabelEnergyFlow(Langs.ENERYGY, Langs.FLOWRATE);
            }

            if (CtrN2View != null)
            {
                CtrN2View.SetLabelText(Langs.SECTION, Langs.PV, Langs.SV);
            }

            if (uiFrontTitle != null)
            {
                uiFrontTitle.Text = PREF.Get().SetZoneFrontName;
                //uiFrontGauge.SetName = uiFrontTitle.Text;
            }

            if (uiHeatTitles != null && uiHeatTitles.Length > 0)
            {
                bool isTop = false;
                for (int i = 0; i < uiHeatTitles.Length; i++)
                {
                    isTop = i % 2 == 0;
                    uiHeatTitles[i].Text = (i / 2 + 1) + (isTop ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName);
                    //uiHeatGauges[i].SetName = uiHeatTitles[i].Text;
                }
            }

            if (uiCoolTitles != null && uiCoolTitles.Length > 0)
            {
                for (int i = 0; i < uiCoolTitles.Length; i++)
                {
                    uiCoolTitles[i].Text = (i + 1) + PREF.Get().SetZoneCoolName;
                    //uiCoolGauges[i].SetName = uiCoolTitles[i].Text;
                }
            }

            if (LblExitZoneGaugeName != null)
            {
                //ExitZoneGauge.SetName = 
                LblExitZoneGaugeName.Text = PREF2.Get.ExitZoneName;
            }

            AddHotKeys();
        }

        [DllImport("kernel32.dll")]
        private static extern int GetPrivateProfileString(String section, String key, String def, StringBuilder retVal, int size, String filePath);

        bool IsLogin { get => LoginForm.Login; }
        bool IsManager { get => PREF.Get().SetUserType == LoginForm.USERTYPE_MANAGER; }

        private PvLogSettingDialog uiPvCycleSettingDialog;
        private PvLogViewer uiPvLogDialog;
        private AlarmLogViewer uiAlarmLogViewer;

        private int[] _productLogCount;

        private void PVLogTimer_Tick(object s, System.Timers.ElapsedEventArgs e)
        {
            var time = DateTime.Now;
            if (PREF.Get().SetPVLogUse)
            {
                if (!KSH_IsInputLogUsed)
                {
                    SaveLog_PV(PREF.Get().Language, time, GetPvLogValues(time, false));
                }

                // SMS
                SMS_SendReflowData(time);
            }

            if (PREF.Get().SetPVSubLogUse && !string.IsNullOrEmpty(PREF.Get().SetPVSubLogDirectory))
            {
                SaveSubLog(PREF.Get().SetPVSubLogDirectory, PREF.Get().Language, time, GetPvLogValues(time, true));
            }

            if (PREF.Get().SetUseElectricEnergy)
            {
                SaveElectricPower(PREF.Get().Language, time);
            }
            if (PREF2.Get.UseRPMS)
            {
                RPMS_SaveLog();
            }

            if (PREF2.Get.HO_Enabled)
            {
                HO_SaveLog();
            }

        }
        public void SavePvLogFile(string dirPath, string barcode)
        {
            try
            {
                var now = DateTime.Now;
                var filePath = $@"{dirPath}\{now:yyyy-MM-dd}.log";

                ToFile(filePath, GetPvLogNames(filePath), GetPvLogValues(now, false, barcode));
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private string GetPvLogNames(string filePath)
        {
            if (System.IO.File.Exists(filePath))
                return null;

            var language = PREF.Get().Language;
            var names = new StringBuilder();

            if (language == Main.LANGUAGE_TYPE_KOREAN)
            {
                names.Append("날 짜\t사용자 레벨\t사용자 ID\t파일 이름");
                if (PREF.Get().SetUseScanner || PREF.Get().UseKSH)
                    names.Append("\t바코드");
                else if (BcdSysType != BcdSysType.NONE)
                    names.Append("\t바코드");
                names.Append("\t가동 상태\t누적 전력(kWh)\t순시 전력(kW)\t누적 유량\t순시 유량\t단 위\t에어\t질소/에어\t투입 수량\t생산 수량\t기판 정지\t");
            }
            else
            {
                names.Append("Date\tUser Level\tUser ID\tFileName");
                if (PREF.Get().SetUseScanner || PREF.Get().UseKSH)
                    names.Append("\tBarcode");
                else if (BcdSysType != BcdSysType.NONE)
                    names.Append("\tBarcode");
                names.Append("\tMode\tTotal Elec.Power(kWh)\tInstantaneous Power(kW)\tTotal FlowRate\tInstantaneous FlowRate\tUnit\tO2\tN2 / Air\tPWB IN\tPWB OUT\tPWB STOP\t");
            }

            if (BMS_NAMES != null)
            {
                for (int i = 0; i < BMS_NAMES.Length; i++)
                {
                    names.Append(BMS_NAMES[i] + "\t");
                }
            }

            if (CVS_NAMES != null)
            {

                for (int i = 0; i < CVS_NAMES.Length; i++)
                {
                    names.Append(CVS_NAMES[i] + "\t");
                }
            }

            if (CVW_NAMES != null)
            {
                for (int i = 0; i < CVW_NAMES.Length; i++)
                {
                    names.Append(CVW_NAMES[i] + "\t");
                }
            }

            if (PREF.Get().AcwUsed)
            {
                for (var i = 0; i < PREF.Get().AcwCnt; i++)
                {
                    names.Append($"{PREF.Get().AcwNames[i]}\t");
                }
            }

            int tempCount = GaugeHeatZone != null ? GaugeHeatZone.Length : 0;
            if (tempCount > 0)
            {
                bool top = false;
                for (int i = 0; i < tempCount; i++)
                {
                    top = i % 2 == 0;
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        names.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " 설정값" + (i / 2 + 1) + "\t");
                        names.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " 현재값" + (i / 2 + 1) + "\t");
                    }
                    else
                    {
                        names.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " SV" + (i / 2 + 1) + "\t");
                        names.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " PV" + (i / 2 + 1) + "\t");
                    }
                }
            }

            if (GaugeEntryZone != null)
            {
                if (language == Main.LANGUAGE_TYPE_KOREAN)
                {
                    names.Append(PREF.Get().SetZoneFrontName + " 설정값\t");
                    names.Append(PREF.Get().SetZoneFrontName + " 현재값\t");
                }
                else
                {
                    names.Append(PREF.Get().SetZoneFrontName + " SV\t");
                    names.Append(PREF.Get().SetZoneFrontName + " PV\t");
                }
            }

            int coolCount = GaugeCoolZone != null ? GaugeCoolZone.Length : 0;
            if (coolCount > 0)
            {
                for (int i = 0; i < coolCount; i++)
                {
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        names.Append(PREF.Get().SetZoneCoolName + " 설정값" + (i + 1) + "\t");
                        names.Append(PREF.Get().SetZoneCoolName + " 현재값" + (i + 1) + "\t");
                    }
                    else
                    {
                        names.Append(PREF.Get().SetZoneCoolName + " SV" + (i + 1) + "\t");
                        names.Append(PREF.Get().SetZoneCoolName + " PV" + (i + 1) + "\t");
                    }
                }
            }

            if (PREF2.Get.UseExitZone)
            {
                if (GaugeExitZone != null)
                {
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        names.Append(PREF2.Get.ExitZoneName + " 설정값\t");
                        names.Append(PREF2.Get.ExitZoneName + " 현재값\t");
                    }
                    else
                    {
                        names.Append(PREF2.Get.ExitZoneName + " SV\t");
                        names.Append(PREF2.Get.ExitZoneName + " PV\t");
                    }
                }
            }

            if (names[names.Length - 1] == '\t')
            {
                names.Remove(names.Length - 1, 1);
            }

            names.Append(FTD_GetLogItem());

            return names.ToString();
        }
        private static readonly object PvLogFileSync = new object();

        private bool SaveLog_PV(int language, DateTime time, string writevalue, bool isBarcode = false)
        {
            try
            {
                lock (PvLogFileSync)
                {
                    string filename = GetPVFileName(time);

                    ToFile(filename, System.IO.File.Exists(filename) ? "" : GetPvLogHeader(language, isBarcode), writevalue);
                }
                return true;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                return false;
            }
        }

        private string GetPvLogHeader(int language, bool isBarcode = false)
        {
            var value = new StringBuilder();

            if (language == Main.LANGUAGE_TYPE_KOREAN)
            {
                value.Append("날 짜\t사용자 레벨\t사용자 ID\t파일 이름");
                if (PREF.Get().SetUseScanner || PREF.Get().UseKSH)
                {
                    value.Append("\t바코드");
                }
                else if (BcdSysType != BcdSysType.NONE)
                {
                    value.Append("\t바코드");
                }
                else if (isBarcode)
                {
                    value.Append("\t바코드");
                }
                value.Append("\t가동 상태\t누적 전력(kWh)\t순시 전력(kW)\t누적 유량\t순시 유량\t단 위\t에어\t질소/에어\t투입 수량\t생산 수량\t기판 정지\t");
            }
            else
            {
                value.Append("Date\tUser Level\tUser ID\tFileName");
                if (PREF.Get().SetUseScanner || PREF.Get().UseKSH)
                    value.Append("\tBarcode");
                else if (BcdSysType != BcdSysType.NONE)
                    value.Append("\tBarcode");
                else if (isBarcode)
                {
                    value.Append("\tBarcode");
                }
                value.Append("\tMode\tTotal Elec.Power(kWh)\tInstantaneous Power(kW)\tTotal FlowRate\tInstantaneous FlowRate\tUnit\tO2\tN2 / Air\tPWB IN\tPWB OUT\tPWB STOP\t");
            }

            if (BMS_NAMES != null)
            {
                for (int i = 0; i < BMS_NAMES.Length; i++)
                {
                    value.Append(BMS_NAMES[i] + "\t");
                }
            }

            if (CVS_NAMES != null)
            {
                for (int i = 0; i < CVS_NAMES.Length; i++)
                {
                    value.Append(CVS_NAMES[i] + "\t");
                }
            }

            if (CVW_NAMES != null)
            {
                for (int i = 0; i < CVW_NAMES.Length; i++)
                {
                    value.Append(CVW_NAMES[i] + "\t");
                }
            }

            if (PREF.Get().AcwUsed)
            {
                for (var i = 0; i < PREF.Get().AcwCnt; i++)
                {
                    value.Append($"{PREF.Get().AcwNames[i]}\t");
                }
            }

            int tempCount = GaugeHeatZone != null ? GaugeHeatZone.Length : 0;
            if (tempCount > 0)
            {
                bool top = false;
                for (int i = 0; i < tempCount; i++)
                {
                    top = i % 2 == 0;
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        value.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " 설정값" + (i / 2 + 1) + "\t");
                        value.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " 현재값" + (i / 2 + 1) + "\t");
                    }
                    else
                    {
                        value.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " SV" + (i / 2 + 1) + "\t");
                        value.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " PV" + (i / 2 + 1) + "\t");
                    }
                }
            }

            if (GaugeEntryZone != null)
            {
                if (language == Main.LANGUAGE_TYPE_KOREAN)
                {
                    value.Append(PREF.Get().SetZoneFrontName + " 설정값\t");
                    value.Append(PREF.Get().SetZoneFrontName + " 현재값\t");
                }
                else
                {
                    value.Append(PREF.Get().SetZoneFrontName + " SV\t");
                    value.Append(PREF.Get().SetZoneFrontName + " PV\t");
                }
            }

            int coolCount = GaugeCoolZone != null ? GaugeCoolZone.Length : 0;
            if (coolCount > 0)
            {
                for (int i = 0; i < coolCount; i++)
                {
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        value.Append(PREF.Get().SetZoneCoolName + " 설정값" + (i + 1) + "\t");
                        value.Append(PREF.Get().SetZoneCoolName + " 현재값" + (i + 1) + "\t");
                    }
                    else
                    {
                        value.Append(PREF.Get().SetZoneCoolName + " SV" + (i + 1) + "\t");
                        value.Append(PREF.Get().SetZoneCoolName + " PV" + (i + 1) + "\t");
                    }
                }
            }

            if (PREF2.Get.UseExitZone)
            {
                if (GaugeExitZone != null)
                {
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        value.Append(PREF2.Get.ExitZoneName + " 설정값\t");
                        value.Append(PREF2.Get.ExitZoneName + " 현재값\t");
                    }
                    else
                    {
                        value.Append(PREF2.Get.ExitZoneName + " SV\t");
                        value.Append(PREF2.Get.ExitZoneName + " PV\t");
                    }
                }
            }


            if (value[value.Length - 1] == '\t')
            {
                value.Remove(value.Length - 1, 1);
            }

            value.Append(FTD_GetLogItem());
            return value.ToString();
        }
        private void DAEWOO_SaveLog2(string dir, int language, DateTime time, string writevalue)
        {
            try
            {
                string filename = GetFileName(dir, string.Format("{0:MM-dd-yy}", time) + ".Log");
                string value = "";

                value = CreateColumnLabel(language);

                using (var fs = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                {
                    using (var sw = new StreamWriter(fs, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine(value);
                        sw.WriteLine(writevalue);
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void SaveSubLog(string dir, int language, DateTime time, string writevalue)
        {
            try
            {
                string filename = GetFileName(dir, string.Format("{0:MM-dd-yy}", time) + ".Log");
                string value = "";
                if (!System.IO.File.Exists(filename))
                {
                    value = CreateColumnLabel(language);
                }
                using (var fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                {
                    using (var sw = new StreamWriter(fs, Encoding.UTF8)) // ANSI -> UTF8
                    {
                        if (!value.Equals(string.Empty))
                        {
                            sw.WriteLine(value);
                        }
                        sw.WriteLine(writevalue);
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void SaveElectricPower(int language, DateTime time)
        {
            /*
            float total = electricPanel != null ? electricPanel.GetTotalElectricEnergy() : 0f;
            total = (float)Math.Round(total, 1);
            if (total > 0f) {
              try {
                String dir = Path.GetDirectoryName(Application.ExecutablePath);
                dir += "\\EP";
                if (!Directory.Exists(dir)) {
                  Directory.CreateDirectory(dir);
                }

                float oldTotal = 0f;
                float useTotal = 0f;
                string filename = dir + "\\" + String.Format("{0:MM-yy}", time) + ".Log";
                string header = language == Main.LANGUAGE_TYPE_KOREAN ? "날짜\t누적전력(kWh)\t월사용전력(kWh)" : "Date\tTotal Electric Power(kWh)\tMonth Use Electric Power(kWh)";
                if (System.IO.File.Exists(filename)) {
                  FileStream fs = new FileStream(filename, FileMode.Open);
                  System.IO.StreamReader sr = new System.IO.StreamReader(fs, Encoding.Default);
                  int linecount = 0;
                  while (sr.Peek() > -1) {
                    string line = sr.ReadLine().Trim();
                    if (linecount == 1) {
                      string[] stringArray = line.Split('\t');

                      for (int i = 0; i < stringArray.Length; i++) {
                        try {
                          if (i == 1) {
                            oldTotal = (float)Math.Round(Convert.ToDouble(stringArray[i]), 1);
                          }
                          else if (i == 2) {
                            useTotal = (float)Math.Round(Convert.ToDouble(stringArray[i]), 1);
                          }
                        } catch (Exception ee) {
                          Console.WriteLine(ee.ToString());
                        }
                      }
                      break;
                    }
                    linecount++;
                  }
                  sr.Close();
                  fs.Close();
                }


                float use = oldTotal == 0 ? 0 : total - oldTotal + useTotal;
                use = (float)Math.Round(use, 1);

                if (total != oldTotal) {
                  using(FileStream fs1 = new FileStream(filename, FileMode.Create)){
                  using(StreamWriter sw = new StreamWriter(fs1, Encoding.Default)){

                  sw.WriteLine(header);
                  sw.WriteLine(time.ToString() + "\t" + total.ToString() + "\t" + use.ToString());
                  }
                  }
                }
              } catch (Exception e) {
                MessageBox.Show(e.ToString());
              }
            }
             * */
        }
        private void SaveTowerLampLog(bool green, bool yellow, bool red)
        {
            string fileName = string.Format("{0:yyyyMMdd}.txt", DateTime.Now);
            string folderName = @".\TowerLampLog\";
            string pathName = folderName + fileName;
            string log = string.Format("{0:yyyyMMdd HH:mm:ss} {1}{2}{3}", DateTime.Now, green ? 1 : 0, yellow ? 1 : 0, red ? 1 : 0);

            // Check directory
            if (!System.IO.Directory.Exists(folderName))
            {
                System.IO.Directory.CreateDirectory(folderName);
            }

            // Save log
            using (var fs = new FileStream(pathName, FileMode.Append | FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                using (var sw = new StreamWriter(fs, Encoding.UTF8))
                {
                    sw.WriteLine(log);
                }
            }
        }
        private string GetYURADatas()
        {
            var tops = new StringBuilder();
            var bots = new StringBuilder();
            var ret = new StringBuilder($"{PV.Get.AirPv}");

            if (GaugeHeatZone != null)
            {
                bool top = false;
                for (int i = 0; i < 13 * 2; i++)
                {
                    top = i % 2 == 0;
                    if (top)
                    {
                        tops.Append(";" + ((GaugeHeatZone.Length > i) ? GaugeHeatZone[i].PV : 0));
                    }
                    else
                    {
                        bots.Append(";" + ((GaugeHeatZone.Length > i) ? GaugeHeatZone[i].PV : 0));
                    }
                }
            }
            ret.Append(tops);
            ret.Append(bots);
            ret.Append(";");
            ret.Append(CtrConveyorInfoView != null ? CtrConveyorInfoView.CVS_GetString(0) : "0");
            ret.Append(";");
            string jobname = GetCurrentFileName();
            if (jobname.Length > 25)
            {
                jobname = jobname.Substring(0, 25);
            }
            ret.Append(jobname);
            ret.Append(";");
            ret.Append(LoginForm.Login ? PREF.Get().SetUserID : "Unkown");

            return ret.ToString();
        }
        private string GetPvLogValues(DateTime time, bool IsSubLog)
        {
            var ret = new StringBuilder(IsSubLog ? time.ToString("yyyy-MM-dd HH:mm") : time.ToString("yyyy-MM-dd tt hh:mm:ss"));
            if (!IsSubLog)
            {
                ret.Append("\t");
                ret.Append(IsLogin ? IsManager ? Langs.MANAGER : Langs.OPERATOR : Langs.MENU_LOGOUT);
                ret.Append("\t");
                ret.Append(IsLogin ? PREF.Get().SetUserID : "");
                ret.Append("\t");
                ret.Append(PREF.Get().SetCurrentJobFileName);
            }
            else
            {
                ret.Append("\t");
                ret.Append(GetCurrentFileName());
            }

            if (PREF.Get().UseKSH)
            { // for KSH
                ret.Append("\t");
                ret.Append(_LatestBarcodeInfos[0]);
                //Console.WriteLine("[LOG] Barcode ---> {0}", _keeped_barcode);
            }
            else if (PREF.Get().SetUseScanner)
            {
                ret.Append("\t");
                ret.Append(plcReadingBarcode[0]);
            }
            else if (BcdSysType != BcdSysType.NONE)
            {
                ret.Append($"\t{plcReadingBarcode[0]}");
            }

            ret.Append("\t");
            ret.Append(_runState == RUN_AUTO ? Langs.RUN_MODE_STATUS_AUTO :
                _runState == RUN_AUTOSTOP ? Langs.RUN_MODE_STATUS_AUTOSTOP :
                _runState == RUN_MANUAL ? Langs.RUN_MODE_STATUS_MANUAL :
                _runState == RUN_CLEAN ? Langs.RUN_MODE_STATUS_CLEAN :
                Langs.RUN_MODE_STATUS_STOP);
            ret.Append("\t");
            ret.Append(uiConsumptionMonitor != null ? uiConsumptionMonitor.GetTotalElectricEnergy().ToString() : "0");
            ret.Append("\t");
            ret.Append(uiConsumptionMonitor != null ? uiConsumptionMonitor.GetCurrentElectricEnergy().ToString() : "0");
            ret.Append("\t");
            ret.Append(uiConsumptionMonitor != null ? uiConsumptionMonitor.GetTotalFlux().ToString() : "0");
            ret.Append("\t");
            ret.Append(uiConsumptionMonitor != null ? uiConsumptionMonitor.GetCurrentFlux().ToString() : "0");
            ret.Append("\t");
            ret.Append(IsPPM() ? "PPM" : "%");
            ret.Append("\t");

            ret.Append($"{PV.Get.AirPv}");
            ret.Append("\t");
            ret.Append(IsN2() ? "N2" : "Air");
            ret.Append("\t");
            ret.Append(uiInCountDisplay != null ? uiInCountDisplay.GetAllValue().ToString() : "0");
            ret.Append("\t");
            ret.Append(uiOutCountDisplay != null ? uiOutCountDisplay.GetAllValue().ToString() : "0");
            ret.Append("\t");
            ret.Append(PV.Get.D286PcbStopErrorCheckTime.ToString());
            ret.Append("\t");
            ret.Append(uiInverterMonitor != null ? uiInverterMonitor.GetPvString("\t") : "");
            ret.Append("\t");

            ret.Append(CtrConveyorInfoView != null ? CtrConveyorInfoView.CVS_GetPvString("\t") : "");
            ret.Append("\t");

            if (CtrConveyorInfoView != null && CtrConveyorInfoView.CVW_GetPvString("\t") != null)
            {
                ret.Append(CtrConveyorInfoView != null ? CtrConveyorInfoView.CVW_GetPvString("\t") : "");
                ret.Append("\t");
            }
            if (PREF.Get().AcwUsed)
            {
                for (var i = 0; i < PREF.Get().AcwCnt; i++)
                {
                    ret.Append($"{PV.Get.AcwPvs[i]}\t");
                }
            }
            if (GaugeHeatZone != null)
            {
                bool top = false;
                for (int i = 0; i < GaugeHeatZone.Length; i++)
                {
                    top = i % 2 == 0;
                    ret.Append(GaugeHeatZone[i].SV + "\t");
                    ret.Append(GaugeHeatZone[i].PV + "\t");
                }
            }
            if (GaugeEntryZone != null)
            {
                ret.Append(GaugeEntryZone.SV + "\t");
                ret.Append(GaugeEntryZone.PV + "\t");
            }
            if (GaugeCoolZone != null)
            {
                for (int i = 0; i < GaugeCoolZone.Length; i++)
                {
                    ret.Append(GaugeCoolZone[i].SV + "\t");
                    ret.Append(GaugeCoolZone[i].PV + "\t");
                }
            }
            if (GaugeExitZone != null && PREF2.Get.UseExitZone)
            {
                ret.Append(GaugeExitZone.SV + "\t");
                ret.Append(GaugeExitZone.PV + "\t");
            }

            if (ret[ret.Length - 1] == '\t')
            {
                ret.Remove(ret.Length - 1, 1);
            }

            return ret.ToString() + FTD_GetLogData();
        }
        private string GetPvLogValues(DateTime time, bool IsSubLog, string barcode)
        {
            var ret = new StringBuilder(IsSubLog ? time.ToString("yyyy-MM-dd HH:mm") : time.ToString("yyyy-MM-dd tt hh:mm:ss"));

            if (!IsSubLog)
            {
                ret.Append("\t");
                ret.Append(IsLogin ? IsManager ? Langs.MANAGER : Langs.OPERATOR : Langs.MENU_LOGOUT);
                ret.Append("\t");
                ret.Append(IsLogin ? PREF.Get().SetUserID : "");
                ret.Append("\t");
                ret.Append(PREF.Get().SetCurrentJobFileName);
            }
            else
            {
                ret.Append("\t");
                ret.Append(GetCurrentFileName());
            }
            if (PREF.Get().UseKSH)
            {
                // for KSH
                ret.Append("\t");
                ret.Append(_LatestBarcodeInfos[0]);
            }
            else if (PREF.Get().SetUseScanner || PREF.Get().OPT_UseBarcodeSystem)
            {
                ret.Append($"\t{barcode}");
            }
            else if (BcdSysType != BcdSysType.NONE)
            {
                ret.Append($"\t{barcode}");
            }
            else if (!barcode.IsNullOrEmpty())
            {
                ret.Append($"\t{barcode}");
            }

            ret.Append("\t");
            ret.Append(_runState == RUN_AUTO ? Langs.RUN_MODE_STATUS_AUTO :
                _runState == RUN_AUTOSTOP ? Langs.RUN_MODE_STATUS_AUTOSTOP :
                _runState == RUN_MANUAL ? Langs.RUN_MODE_STATUS_MANUAL :
                _runState == RUN_CLEAN ? Langs.RUN_MODE_STATUS_CLEAN :
                Langs.RUN_MODE_STATUS_STOP);
            ret.Append("\t");
            ret.Append(uiConsumptionMonitor != null ? uiConsumptionMonitor.GetTotalElectricEnergy().ToString() : "0");
            ret.Append("\t");
            ret.Append(uiConsumptionMonitor != null ? uiConsumptionMonitor.GetCurrentElectricEnergy().ToString() : "0");
            ret.Append("\t");
            ret.Append(uiConsumptionMonitor != null ? uiConsumptionMonitor.GetTotalFlux().ToString() : "0");
            ret.Append("\t");
            ret.Append(uiConsumptionMonitor != null ? uiConsumptionMonitor.GetCurrentFlux().ToString() : "0");
            ret.Append("\t");
            ret.Append(IsPPM() ? "PPM" : "%");
            ret.Append("\t");
            ret.Append($"{PV.Get.AirPv}");
            ret.Append("\t");
            ret.Append(IsN2() ? "N2" : "Air");
            ret.Append("\t");
            ret.Append(uiInCountDisplay != null ? uiInCountDisplay.GetAllValue().ToString() : "0");
            ret.Append("\t");
            ret.Append(uiOutCountDisplay != null ? uiOutCountDisplay.GetAllValue().ToString() : "0");
            ret.Append("\t");
            ret.Append(PV.Get.D286PcbStopErrorCheckTime.ToString());
            ret.Append("\t");
            ret.Append(uiInverterMonitor != null ? uiInverterMonitor.GetPvString("\t") : "");
            ret.Append("\t");

            ret.Append(CtrConveyorInfoView != null ? CtrConveyorInfoView.CVS_GetPvString("\t") : "");
            ret.Append("\t");

            if (CtrConveyorInfoView != null && CtrConveyorInfoView.CVW_GetPvString("\t") != null)
            {
                ret.Append(CtrConveyorInfoView != null ? CtrConveyorInfoView.CVW_GetPvString("\t") : "");
                ret.Append("\t");
            }
            if (PREF.Get().AcwUsed)
            {
                for (var i = 0; i < PREF.Get().AcwCnt; i++)
                {
                    ret.Append($"{PV.Get.AcwPvs[i]}\t");
                }
            }
            if (GaugeHeatZone != null)
            {
                bool top = false;
                for (int i = 0; i < GaugeHeatZone.Length; i++)
                {
                    top = i % 2 == 0;
                    ret.Append(GaugeHeatZone[i].SV + "\t");
                    ret.Append(GaugeHeatZone[i].PV + "\t");
                }
            }
            if (GaugeEntryZone != null)
            {
                ret.Append(GaugeEntryZone.SV + "\t");
                ret.Append(GaugeEntryZone.PV + "\t");
            }
            if (GaugeCoolZone != null)
            {
                for (int i = 0; i < GaugeCoolZone.Length; i++)
                {
                    ret.Append(GaugeCoolZone[i].SV + "\t");
                    ret.Append(GaugeCoolZone[i].PV + "\t");
                }
            }
            if (GaugeExitZone != null && PREF2.Get.UseExitZone)
            {
                ret.Append(GaugeExitZone.SV + "\t");
                ret.Append(GaugeExitZone.PV + "\t");
            }

            if (ret[ret.Length - 1] == '\t')
            {
                ret.Remove(ret.Length - 1, 1);
            }

            return ret.ToString() + FTD_GetLogData();
        }
        private string CreateColumnLabel(int language)
        {
            StringBuilder value;
            if (language == Main.LANGUAGE_TYPE_KOREAN)
            {
                value = new StringBuilder("날 짜\t파일 이름" + (PREF.Get().SetUseScanner ? "\t바코드" : "") + "\t가동 상태\t누적 전력(kWh)\t순시 전력(kW)\t누적 유량\t순시 유량\t단 위\t에어\t질소/에어\t투입 수량\t생산 수량\t기판 정지\t");
            }
            else
            {
                value = new StringBuilder("Date\tFileName" + (PREF.Get().SetUseScanner ? "\tBarcode" : "") + "\tMode\tTotal Elec.Power(kWh)\tInstantaneous Power(kW)\tTotal FlowRate\tInstantaneous FlowRate\tUnit\tO2\tN2 / Air\tPWB IN\tPWB OUT\tPWB STOP\t");
            }
            if (BMS_NAMES != null)
            {
                for (int i = 0; i < BMS_NAMES.Length; i++)
                {
                    value.Append(BMS_NAMES[i] + "\t");
                }
            }
            if (CVS_NAMES != null)
            {
                for (int i = 0; i < CVS_NAMES.Length; i++)
                {
                    value.Append(CVS_NAMES[i] + "\t");
                }
            }
            if (CVW_NAMES != null)
            {
                for (int i = 0; i < CVW_NAMES.Length; i++)
                {
                    value.Append(CVW_NAMES[i] + "\t");
                }
            }
            int tempCount = GaugeHeatZone != null ? GaugeHeatZone.Length : 0;
            if (tempCount > 0)
            {
                bool top = false;
                for (int i = 0; i < tempCount; i++)
                {
                    top = i % 2 == 0;
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        value.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " 설정값" + (i / 2 + 1) + "\t");
                        value.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " 현재값" + (i / 2 + 1) + "\t");
                    }
                    else
                    {
                        value.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " SV" + (i / 2 + 1) + "\t");
                        value.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " PV" + (i / 2 + 1) + "\t");
                    }
                }
            }
            if (GaugeEntryZone != null)
            {
                if (language == Main.LANGUAGE_TYPE_KOREAN)
                {
                    value.Append(PREF.Get().SetZoneFrontName + " 설정값\t");
                    value.Append(PREF.Get().SetZoneFrontName + " 현재값\t");
                }
                else
                {
                    value.Append(PREF.Get().SetZoneFrontName + " SV\t");
                    value.Append(PREF.Get().SetZoneFrontName + " PV\t");
                }
            }
            int coolCount = GaugeCoolZone != null ? GaugeCoolZone.Length : 0;
            if (coolCount > 0)
            {
                for (int i = 0; i < coolCount; i++)
                {
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        value.Append(PREF.Get().SetZoneCoolName + " 설정값" + (i + 1) + "\t");
                        value.Append(PREF.Get().SetZoneCoolName + " 현재값" + (i + 1) + "\t");
                    }
                    else
                    {
                        value.Append(PREF.Get().SetZoneCoolName + " SV" + (i + 1) + "\t");
                        value.Append(PREF.Get().SetZoneCoolName + " PV" + (i + 1) + "\t");
                    }
                }
            }
            if (PREF2.Get.UseExitZone)
            {
                if (GaugeExitZone != null)
                {
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        value.Append($"{PREF2.Get.ExitZoneName} 설정값\t");
                        value.Append($"{PREF2.Get.ExitZoneName} 현재값\t");
                    }
                    else
                    {
                        value.Append($"{PREF2.Get.ExitZoneName} SV\t");
                        value.Append($"{PREF2.Get.ExitZoneName} PV\t");
                    }
                }
            }

            if (value[value.Length - 1] == '\t')
            {
                value.Remove(value.Length - 1, 1);
            }

            return value.ToString();
        }
        private void ShowSettingDialogOfPvLogCycle()
        {
            CloseSettingDialogOfPvLogCycle();

            uiPvCycleSettingDialog = new PvLogSettingDialog(this);
            uiPvCycleSettingDialog.ShowDialog(this);
        }
        private void CloseSettingDialogOfPvLogCycle()
        {
            if (uiPvCycleSettingDialog != null)
            {
                uiPvCycleSettingDialog.Close();
                uiPvCycleSettingDialog = null;
            }
        }
        private void DisposePvLogViewer()
        {
            if (uiPvLogDialog != null)
            {
                uiPvLogDialog.Dispose();
                uiPvLogDialog = null;
            }
        }
        public void ShowPvLogViewer(string filename)
        {
            try
            {
                if (uiPvLogDialog == null)
                {
                    uiPvLogDialog = new PvLogViewer(this);
                }
                uiPvLogDialog.UpdatePath(filename);
                uiPvLogDialog.ShowDialog(this);
            }
            catch (InvalidOperationException ex1)
            {
                Debugs.Get.MMI.Error(ex1);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void ShowAlarmLogViewer()
        {
            String dir = Path.GetDirectoryName(Application.ExecutablePath) + "\\Error";
            string filename = dir + "\\" + String.Format("{0:MM-dd-yy}", DateTime.Now) + ".Err";
            if (uiAlarmLogViewer == null)
            {
                uiAlarmLogViewer = new AlarmLogViewer(this);
            }
            uiAlarmLogViewer.notifyToView(filename);
            uiAlarmLogViewer.ShowDialog(this);
        }
        private void DisposeAlarmLogViewer()
        {
            if (uiAlarmLogViewer != null)
            {
                uiAlarmLogViewer.Dispose();
                uiAlarmLogViewer = null;
            }
        }
        private string GetPVFileName(DateTime time)
        {
            string directoryName = Path.GetDirectoryName(Application.ExecutablePath) + "\\PV";
            string fileName = string.Format("{0:MM-dd-yy}", time) + ".Log";

            return GetFileName(directoryName, fileName);
        }

        private string Get_Samhyun_PCBINPUT_FileName(DateTime time)
        {
            string directoryName = Path.GetDirectoryName(Application.ExecutablePath) + "\\SamHyun";
            string fileName = string.Format("{0:MM-dd-yy}", time) + ".Log";

            return GetFileName(directoryName, fileName);
        }
        private string GetErrorFileName(DateTime time)
        {
            string directoryName = Path.GetDirectoryName(Application.ExecutablePath) + "\\Error";
            string fileName = string.Format("{0:MM-dd-yy}", time) + ".Err";
            return GetFileName(directoryName, fileName);
        }

        private string GetFileName(string directoryName, string fileName)
        {
            try
            {
                if (!Directory.Exists(directoryName))
                {
                    Directory.CreateDirectory(directoryName);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
            return directoryName + "\\" + fileName;
        }

        public int GetIniValue(String Section, String Key, String iniPath)
        {
            var temp = new StringBuilder(100);
            int i = GetPrivateProfileString(Section, Key, "", temp, 100, iniPath);
            try
            {
                return Convert.ToInt32(temp.ToString().Trim());
            }
            catch
            {
            }
            return 0;
        }
        private bool IsDualProgram()
        {
            return CVS_NAMES != null && CVS_NAMES.Length == 2;
        }
        private void RemoveRemindEventLog(string directoryName, int logDeleteDay)
        {
            if (string.IsNullOrEmpty(directoryName) || logDeleteDay < 1)
            {
                return;
            }
            DateTime now = DateTime.Now;
            int year = now.Year;
            int month = now.Month;
            int day = now.Day;

            if (logDeleteDay > 0)
            {
                while ((day - logDeleteDay) <= 0)
                {
                    month -= 1;
                    if (month == 0)
                    {
                        year -= 1;
                        month = 12;
                    }
                    day += GetMonthDay(year, month);
                }
                day -= logDeleteDay - 1;

                try
                {
                    ulong remindDate = Convert.ToUInt64(string.Format("{0:D4}{1:D2}{2:D2}", year, month, day));
                    DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
                    FileInfo[] fileInfoArray = directoryInfo.GetFiles("*_ProductCount.txt");
                    if (fileInfoArray != null && fileInfoArray.Length > 0)
                    {
                        for (int i = 0; i < fileInfoArray.Length; i++)
                        {
                            FileInfo fileinfo = fileInfoArray[i];
                            if (fileinfo.Name.Length > 8)
                            {
                                try
                                {
                                    ulong logFileDate = Convert.ToUInt64(fileinfo.Name.Substring(0, 8));
                                    if (remindDate > logFileDate)
                                    {
                                        Console.WriteLine("delete :  " + "[" + fileinfo.Name + "]");
                                        fileinfo.Delete();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Debugs.Get.MMI.Error(ex);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex1)
                {
                    Debugs.Get.MMI.Error(ex1);
                }
            }
        }
        private int GetMonthDay(int year, int month)
        {
            int[] mdays = { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            int days = mdays[month];

            if (month == 2)
            {
                /* year가 윤년이면 1을 더해준다 */
                if (year % 400 == 0 || ((year % 100 == 0) && ((year / 4) == 0)))
                    days++;
            }
            return days;
        }
        private void ToFile(string fileName, string itemNames, string itemVals, bool preserveOnError = false)
        {
            if (preserveOnError)
            {
                using (var fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read))
                {
                    long originalLength = fs.Length;
                    fs.Position = originalLength;
                    try
                    {
                        using (var sw = new StreamWriter(fs, Encoding.UTF8, 1024, true))
                        {
                            if (!itemNames.IsNullOrEmpty()) { sw.WriteLine(itemNames); }
                            sw.WriteLine(itemVals);
                            sw.Flush();
                            fs.Flush(true);
                        }
                    }
                    catch
                    {
                        // 실패한 행의 일부가 남아 재시도를 막거나 중복되지 않게 이전 길이로 되돌린다.
                        fs.SetLength(originalLength);
                        fs.Flush(true);
                        throw;
                    }
                }
                return;
            }
            using (var fs = new FileStream(fileName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (var sw = new StreamWriter(fs, Encoding.UTF8))
                {
                    if (!itemNames.IsNullOrEmpty())
                    {
                        sw.WriteLine(itemNames);
                    }
                    sw.WriteLine(itemVals);
                }
            }
        }
        private void SaveAlarmLog(DateTime time, string errorvalue, bool error)
        {
            var ret = new StringBuilder(time.ToString());
            ret.Append("\t");
            ret.Append(errorvalue);
            ret.Append("\t");
            ret.Append(error ? "1" : "0");
            ret.Append("\t");
            ret.Append(PREF.Get().SetCurrentJobFileName);

            string filename = GetErrorFileName(time);
            try
            {
                ToFile(ret.ToString(), filename);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void ToFile(string ret, string filename)
        {
            using (var fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (var sw = new StreamWriter(fs, Encoding.UTF8))
                {
                    sw.WriteLine(ret);
                }
            }
        }
        private string CreateColumnLabel2(int language, string value)
        {
            var col = new StringBuilder(value);
            if (language == Main.LANGUAGE_TYPE_KOREAN)
            {
                col.Append(",날 짜,사용자,ID,파일 이름" + (PREF.Get().SetUseScanner ? ",바코드" : "") + ",가동 상태,누적 전력(kWh),순시 전력(kW),누적 유량,순시 유량,단 위,에어,질소/에어,투입 수량,생산 수량,기판 정지,");
            }
            else
            {
                col.Append(",Date,User,ID,FileName" + (PREF.Get().SetUseScanner ? ",Barcode" : "") + ",Mode,Total Elec.Power(kWh),Instantaneous Power(kW),Total FlowRate,Instantaneous FlowRate,Unit,O2,N2 / Air,PWB IN,PWB OUT,PWB STOP,");
            }
            if (BMS_NAMES != null)
            {
                for (int i = 0; i < BMS_NAMES.Length; i++)
                {
                    col.Append(BMS_NAMES[i] + ",");
                }
            }
            if (CVS_NAMES != null)
            {
                for (int i = 0; i < CVS_NAMES.Length; i++)
                {
                    col.Append(CVS_NAMES[i] + ",");
                }
            }
            if (CVW_NAMES != null)
            {
                for (int i = 0; i < CVW_NAMES.Length; i++)
                {
                    col.Append(CVW_NAMES[i] + ",");
                }
            }
            int tempCount = GaugeHeatZone != null ? GaugeHeatZone.Length : 0;
            if (tempCount > 0)
            {
                bool top = false;
                for (int i = 0; i < tempCount; i++)
                {
                    top = i % 2 == 0;
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        col.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " 설정값" + (i / 2 + 1) + ",");
                        col.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " 현재값" + (i / 2 + 1) + ",");
                    }
                    else
                    {
                        col.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " SV" + (i / 2 + 1) + ",");
                        col.Append((top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + " PV" + (i / 2 + 1) + ",");
                    }
                }
            }
            if (GaugeEntryZone != null)
            {
                if (language == Main.LANGUAGE_TYPE_KOREAN)
                {
                    col.Append(PREF.Get().SetZoneFrontName + " 설정값,");
                    col.Append(PREF.Get().SetZoneFrontName + " 현재값,");
                }
                else
                {
                    col.Append(PREF.Get().SetZoneFrontName + " SV,");
                    col.Append(PREF.Get().SetZoneFrontName + " PV,");
                }
            }
            int coolCount = GaugeCoolZone != null ? GaugeCoolZone.Length : 0;
            if (coolCount > 0)
            {
                for (int i = 0; i < coolCount; i++)
                {
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        col.Append(PREF.Get().SetZoneCoolName + " 설정값" + (i + 1) + ",");
                        col.Append(PREF.Get().SetZoneCoolName + " 현재값" + (i + 1) + ",");
                    }
                    else
                    {
                        col.Append(PREF.Get().SetZoneCoolName + " SV" + (i + 1) + ",");
                        col.Append(PREF.Get().SetZoneCoolName + " PV" + (i + 1) + ",");
                    }
                }
            }
            if (PREF2.Get.UseExitZone)
            {
                if (GaugeExitZone != null)
                {
                    if (language == Main.LANGUAGE_TYPE_KOREAN)
                    {
                        value += PREF2.Get.ExitZoneName + " 설정값\t";
                        value += PREF2.Get.ExitZoneName + " 현재값\t";
                    }
                    else
                    {
                        value += PREF2.Get.ExitZoneName + " SV\t";
                        value += PREF2.Get.ExitZoneName + " PV\t";
                    }
                }
            }
            if (col[col.Length - 1] == '\t')
            {
                col.Remove(col.Length - 1, 1);
            }
            return col.ToString();
        }
        private string CombineValues_CSV(List<string> values)
        {
            if (values == null || values.Count <= 0)
                return string.Empty;

            string combinedValues = string.Empty;
            int i = 0;
            for (i = 0; i < values.Count - 1; i++)
            {
                combinedValues += values[i];
                combinedValues += ',';
            }
            combinedValues += values[i];

            return combinedValues;
        }

        private LogFileRemover logFileRemover;
        /// <summary>
        /// 260819 lkb 로그파일 보관기간
        /// </summary>
        private List<LogFileRemover> additionalLogFileRemovers = new List<LogFileRemover>();
        private void StartNewLogFileRemover()
        {
            logFileRemover = new LogFileRemover(@"C:\TSM\TsmLog", PREF2.Get.LogRetentionDays);
        }

        /// <summary>
        /// 260819 lkb 로그파일 보관기간
        /// </summary>
        private void StartAdditionalLogFileRemovers()
        {
            int retentionDays = PREF2.Get.NewLogRetentionDays;

            // 실행파일이 있는 폴더
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            additionalLogFileRemovers = new List<LogFileRemover>();

            additionalLogFileRemovers.Add(new LogFileRemover(Path.Combine(basePath, "Error"), retentionDays));

            additionalLogFileRemovers.Add(new LogFileRemover(Path.Combine(basePath, "Logs", "Debugs"), retentionDays));

            additionalLogFileRemovers.Add(new LogFileRemover(Path.Combine(basePath, "Logs", "HanYangSC"), retentionDays));

            additionalLogFileRemovers.Add(new LogFileRemover(Path.Combine(basePath, "PV"), retentionDays));

            additionalLogFileRemovers.Add(new LogFileRemover(Path.Combine(basePath, "TowerLampLog"), retentionDays));
        }

        private void DisposeLogFileRemover()
        {
            if (logFileRemover != null)
            {
                logFileRemover.Dispose();
                logFileRemover = null;
            }
        }
        /// <summary>
        /// 260819 lkb 로그파일 보관기간
        /// </summary>
        private void DisposeAdditionalLogFileRemovers()
        {
            if (additionalLogFileRemovers != null)
            {
                foreach (LogFileRemover logFileRemover in additionalLogFileRemovers)
                {
                    if (logFileRemover != null)
                    {
                        logFileRemover.Dispose();
                    }
                }

                additionalLogFileRemovers.Clear();
                additionalLogFileRemovers = null;
            }
        }

        private void RestartLogFileRemover()
        {
            DisposeLogFileRemover();
            if (PREF2.Get.LogRetentionDays > 0)
                StartNewLogFileRemover();
        }
        /// <summary>
        /// 260819 lkb 로그파일 보관기간
        /// </summary>
        private void RestartAdditionalLogFileRemovers()
        {
            DisposeAdditionalLogFileRemovers();

            if (PREF2.Get.useNewLogRetentionDays && PREF2.Get.NewLogRetentionDays > 0)
            {
                StartAdditionalLogFileRemovers();
            }
        }

        private void _maintenanceTimer_Start()
        {
            if (_maintenanceTimer == null)
            {
                _maintenanceTimer = new System.Windows.Forms.Timer();
                _maintenanceTimer.Interval = 60000;
                _maintenanceTimer.Tick += _maintenanceTimer_Tick;
                _maintenanceTimer.Enabled = true;
            }
        }

        private void _maintenanceTimer_Close()
        {
            if (_maintenanceTimer != null)
            {
                _maintenanceTimer.Enabled = false;
                _maintenanceTimer.Dispose();
                _maintenanceTimer = null;
            }
        }

        private void _maintenanceTimer_Tick(object s, EventArgs ea)
        {
            Maintenance_DownloadData();
        }

        public void Maintenance_DownloadData()
        {
            var now = DateTime.Now;
            var d250 = new StringBuilder();
            var d409 = 0;

            for (var i = 0; i < PREF.Get().MaintenanceDate.Length; i++)
            {
                if (PREF.Get().MaintenanceEnables[i])
                {
                    var diff = PREF.Get().MaintenanceDate[i].Subtract(now);

                    d250.Append(diff.TotalHours <= 0 ? "0000" : "FFFF");
                    d409 = d409.SetBit(true, i);
                }
                else
                {
                    d250.Append("FFFF");
                    d409 = d409.SetBit(true, i);
                }
            }

            _plcPort?.Write(DM.D250_10CH_SV_MAINTENANCE_SETTING_TIME, d250.ToString());
            _plcPort?.Write(DM.D409_MAINTENANCE_RESET_SWITCH, d409);

            Debugs.Get.MMI.Info($"[PLC:UP][Maintenance Messages] {DM.D250_10CH_SV_MAINTENANCE_SETTING_TIME} : {d250.ToString()}");
            Debugs.Get.MMI.Info($"[PLC:UP][Maintenance Messages] {DM.D409_MAINTENANCE_RESET_SWITCH} : {d409.ToBin(16)}");
        }

        private string GetMaintenanceMessage(string message, int index)
        {
            if (_D48_MaintenanceSwitch.IsBitOn(index) /*&& Maintenance.Get.SettingTimes[index] > 0*/ )
            {
                message += message.Length == 0 ? PREF.Get().MaintenanceMsgs[index] : "\r\n" + PREF.Get().MaintenanceMsgs[index];
            }

            return message;
        }

        private void ShowMaintenanceSettingDialog()
        {
            if (uiMaintenanceSettingDialog != null)
            {
                uiMaintenanceSettingDialog.Close();
                uiMaintenanceSettingDialog.Dispose();
                uiMaintenanceSettingDialog = null;
            }
            if (uiMaintenanceSettingDialog == null)
            {
                uiMaintenanceSettingDialog = new MaintenanceSettingDialog(this);
                uiMaintenanceSettingDialog.Applied += delegate { Maintenance_DownloadData(); };
                //uiDlgMaintenanceSetting.Apply += ( s, setTimes ) => { SerialPortPlc?.Update( REF.PLC.SV_MAINTENANCE_SETTING_TIME, setTimes ); };
                //uiDlgMaintenanceSetting.SetTime += ( s, idx, setTime ) => { SerialPortPlc?.Update( REF.PLC.SV_MAINTENANCE_SETTING_TIME + idx, setTime.ToHex() ); };
                //uiDlgMaintenanceSetting.Reset += ( s, reset ) => { SerialPortPlc?.Update( REF.PLC.SV_MAINTENANCE_EVENT_TIME_RESET, reset ); };
                uiMaintenanceSettingDialog.ShowDialog(this);
                uiMaintenanceSettingDialog.Dispose();
                uiMaintenanceSettingDialog = null;
            }
        }

        private bool Show2Btn(string msg)
        {
            var dr = MessageBox.Show(msg, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            return dr == DialogResult.OK ? true : false;
        }

        private void CreateMessageStackHandler()
        {
            // >>>>> Add at June 6, 2016. Ver. 6.4.9.4
            _sndMsgStackHandle.Add(RT_MSG_TYPE.TMP, new EventStack.MsgQueHandler());
            _sndMsgStackHandle.Add(RT_MSG_TYPE.BMS, new EventStack.MsgQueHandler());
            _sndMsgStackHandle.Add(RT_MSG_TYPE.CVS, new EventStack.MsgQueHandler());
            _sndMsgStackHandle.Add(RT_MSG_TYPE.CVW, new EventStack.MsgQueHandler());
            _sndMsgStackHandle.Add(RT_MSG_TYPE.AIR, new EventStack.MsgQueHandler());
            _sndMsgStackHandle.Add(RT_MSG_TYPE.PWR, new EventStack.MsgQueHandler());
            _sndMsgStackHandle.Add(RT_MSG_TYPE.FLW, new EventStack.MsgQueHandler());
            // Register the event.
            _sndMsgStackHandle[RT_MSG_TYPE.TMP].MessageDequeued += _tmpStack_Unstacked;
            _sndMsgStackHandle[RT_MSG_TYPE.BMS].MessageDequeued += _bmsStack_Unstacked;
            _sndMsgStackHandle[RT_MSG_TYPE.CVS].MessageDequeued += _cvsStack_Unstacked;
            _sndMsgStackHandle[RT_MSG_TYPE.CVW].MessageDequeued += _cvwStack_Unstacked;
            _sndMsgStackHandle[RT_MSG_TYPE.AIR].MessageDequeued += _airStack_Unstacked;
            _sndMsgStackHandle[RT_MSG_TYPE.PWR].MessageDequeued += _pwrStack_Unstacked;
            _sndMsgStackHandle[RT_MSG_TYPE.FLW].MessageDequeued += _flwStack_Unstacked;
            // <<<<<
        }

        private void InitializeProcess_MessageStack()
        {
            if (PREF.Get().useRMS || PREF.Get().useTMS)
            {
                StartMessageStackHandler();
            }
            else
            {
                StopMessageStackHandler();
            }
        }

        private void StartMessageStackHandler()
        {
            foreach (var item in _sndMsgStackHandle)
            {
                item.Value.Start();
            }
        }

        private void StopMessageStackHandler()
        {
            foreach (var item in _sndMsgStackHandle)
            {
                item.Value.Stop();
            }
        }

        //

        private void _flwStack_Unstacked(object arg1, object t1)
        {
            var data = t1 as TsmReference.TMsg_Flow;
            if (data == null)
                return;

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(data);
            }
        }

        private void _pwrStack_Unstacked(object arg1, object t1)
        {
            var data = t1 as TsmReference.TMsg_Power;
            if (data == null)
                return;

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(data);
            }
        }

        private void _airStack_Unstacked(object arg1, object t1)
        {
            var data = t1 as TsmReference.TMsg_Air;
            if (data == null)
                return;

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(data);
            }
        }

        private void _cvwStack_Unstacked(object arg1, object t1)
        {
            var data = t1 as TsmReference.TMsg_CVW;
            if (data == null)
                return;

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(data);
            }
        }

        private void _cvsStack_Unstacked(object arg1, object t1)
        {
            var data = t1 as TsmReference.TMsg_CVS;
            if (data == null)
                return;

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(data);
            }
        }

        private void _bmsStack_Unstacked(object arg1, object t1)
        {
            var data = t1 as TsmReference.TMsg_BMS;
            if (data == null)
                return;

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(data);
            }
        }

        private void _tmpStack_Unstacked(object arg1, object t1)
        {
            var data = t1 as TsmReference.TMsg_HEAT;
            if (data == null)
                return;

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(data);
            }
        }

        private System.Timers.Timer mmiQuitCheckTimer;

        private void StartNewMmiQuitCheckTimer()
        {
            if (mmiQuitCheckTimer == null)
            {
                mmiQuitCheckTimer = new System.Timers.Timer();
                mmiQuitCheckTimer.Interval = 30000;
                mmiQuitCheckTimer.Elapsed += MmiQuitCheckTimer_Tick;
                mmiQuitCheckTimer.Enabled = true;
            }
        }

        private void MmiQuitCheckTimer_Tick(object s, System.Timers.ElapsedEventArgs e)
        {
            if (_plcPort?.IsDisconnected == false)
            {
                _plcPort?.Write(DM.D1320_MMIQuitCheckFlag, 0);
            }
        }

        private void DisposeMmiQuitCheckTimer()
        {
            if (mmiQuitCheckTimer != null)
            {
                mmiQuitCheckTimer.Enabled = false;
                mmiQuitCheckTimer.Elapsed -= MmiQuitCheckTimer_Tick;
                mmiQuitCheckTimer.Dispose();
                mmiQuitCheckTimer = null;
            }
        }

        private void DisposeMotorSensorViewer()
        {
            if (uiMotorsErrorViewer != null)
            {
                uiMotorsErrorViewer.Dispose();
                uiMotorsErrorViewer = null;
            }
        }

        private void ShowMotorMonitorDialog()
        {
            if (uiMotorsErrorViewer == null)
            {
                uiMotorsErrorViewer = new MotorSensorStatusViewer(this);
            }
            if (!uiMotorsErrorViewer.Visible)
            {
                uiMotorsErrorViewer.UpdateUi();
                uiMotorsErrorViewer.ShowDialog(this);
            }
        }

        private void UpdateValueOfTopMotorSensors(int value)
        {
            if (topSensorValue != value)
            {
                _isMotorsErrorChanged = true;
                bool isShowMotorSensorStatusDialog = uiMotorsErrorViewer != null && uiMotorsErrorViewer.Visible;
                if (isShowMotorSensorStatusDialog)
                {
                    topSensorValue = value;
                    uiMotorsErrorViewer.UpdateUiHeatTopOverheatStates();
                }
                else
                {
                    if (topSensorValue != -1)
                    {
                        if (!_shouldShowMotorsErrorViewer)
                        {
                            int hexvalue = 0;
                            for (int i = 0; i < 16; i++)
                            {
                                hexvalue = hexvalue == 0 ? 1 : hexvalue * 2;
                                if (REF.IsOn(PREF.Get().SetTopMotorSensors, hexvalue))
                                {
                                    if (!REF.IsOn(topSensorValue, hexvalue) && REF.IsOn(value, hexvalue))
                                    {
                                        _shouldShowMotorsErrorViewer = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    topSensorValue = value;
                }
            }
        }

        private void UpdateValueOfBotMotorSensors(int value)
        {
            if (bottomSensorValue != value)
            {
                _isMotorsErrorChanged = true;
                bool isShowMotorSensorStatusDialog = uiMotorsErrorViewer != null && uiMotorsErrorViewer.Visible;
                if (isShowMotorSensorStatusDialog)
                {
                    bottomSensorValue = value;
                    uiMotorsErrorViewer.UpdateUiHeatBotOverheatStates();
                }
                else
                {
                    if (bottomSensorValue != -1)
                    {
                        if (!_shouldShowMotorsErrorViewer)
                        {
                            int hexvalue = 0;
                            for (int i = 0; i < 16; i++)
                            {
                                hexvalue = hexvalue == 0 ? 1 : hexvalue * 2;
                                if (REF.IsOn(PREF.Get().SetBottomMotorSensors, hexvalue))
                                {
                                    if (!REF.IsOn(bottomSensorValue, hexvalue) && REF.IsOn(value, hexvalue))
                                    {
                                        _shouldShowMotorsErrorViewer = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    bottomSensorValue = value;
                }
            }
        }

        private void D1527_UpdateValueOfCoolMotorSensors(int value)
        {
            if (_coolMotorsError != value)
            {
                _isMotorsErrorChanged = true;
                bool isShowMotorSensorStatusDialog = uiMotorsErrorViewer != null && uiMotorsErrorViewer.Visible;
                if (isShowMotorSensorStatusDialog)
                {
                    _coolMotorsError = value;
                    uiMotorsErrorViewer.UpdateUiCoolOverheatStates();
                }
                else
                {
                    if (_coolMotorsError != -1)
                    {
                        if (!_shouldShowMotorsErrorViewer)
                        {
                            int hexvalue = 0;
                            for (int i = 0; i < 10; i++)
                            {
                                hexvalue = hexvalue == 0 ? 1 : hexvalue * 2;
                                if (REF.IsOn(PREF.Get().SetCoolMotorSensors, hexvalue))
                                {
                                    if (!REF.IsOn(_coolMotorsError, hexvalue) && REF.IsOn(value, hexvalue))
                                    {
                                        _shouldShowMotorsErrorViewer = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    _coolMotorsError = value;
                }
            }

            if (_shouldShowMotorsErrorViewer)
            {
                ShowMotorMonitorDialog();
            }

            if (_isMotorsErrorChanged)
            {
                _isMotorsErrorChanged = false;
            }
        }

        private void D1527_UpdateUI_FmsCirculatingMotorsError(int value)
        {
            _isMotorsErrorChanged = true;

            bool isShowMotorSensorStatusDialog = uiMotorsErrorViewer != null && uiMotorsErrorViewer.Visible;
            if (isShowMotorSensorStatusDialog)
            {
                for (int i = 0, j = 10; i < 3; i++, j++)
                {
                    PV.Get.FmsCirculatingMotorErrors[i] = value.IsBitOn(j);
                }
                uiMotorsErrorViewer.UpdateUiFmsCirculatingMotors();
            }
            else
            {
                for (int i = 0, j = 10; i < 3; i++, j++)
                {
                    var state = value.IsBitOn(j);
                    if (PV.Get.FmsCirculatingMotorErrors[i] != state)
                    {
                        if (!_shouldShowMotorsErrorViewer)
                        {
                            if (PREF2.Get.FMSOverheat_EnableMotors[i] && !PV.Get.FmsCirculatingMotorErrors[i] && state)
                            {
                                _shouldShowMotorsErrorViewer = true;
                            }
                        }
                        PV.Get.FmsCirculatingMotorErrors[i] = state;
                    }
                }
            }

            if (_shouldShowMotorsErrorViewer)
            {
                ShowMotorMonitorDialog();
            }
        }

        private void D1527_UpdateUiAutoCleaningMotorsError(int value)
        {
            _isMotorsErrorChanged = true;

            bool isShowMotorSensorStatusDialog = uiMotorsErrorViewer != null && uiMotorsErrorViewer.Visible;
            if (isShowMotorSensorStatusDialog)
            {
                for (int i = 0, j = 14; i < 2; i++, j++)
                {
                    PV.Get.AutoCleaningMotorErrors[i] = value.IsBitOn(j);
                }
                uiMotorsErrorViewer.UpdateUiAutoCleaningMotors();
            }
            else
            {
                for (int i = 0, j = 14; i < 2; i++, j++)
                {
                    var state = value.IsBitOn(j);
                    if (PV.Get.AutoCleaningMotorErrors[i] != state)
                    {
                        if (!_shouldShowMotorsErrorViewer)
                        {
                            if (PREF2.Get.UseAutoCleaningMotors[i] && !PV.Get.AutoCleaningMotorErrors[i] && state)
                            {
                                _shouldShowMotorsErrorViewer = true;
                            }
                        }
                        PV.Get.AutoCleaningMotorErrors[i] = state;
                    }
                }
            }

            if (_shouldShowMotorsErrorViewer)
            {
                ShowMotorMonitorDialog();
            }
        }

        private void D1529_UpdateUI_FMSMotionStates(int value)
        {
            _isMotorsErrorChanged = true;

            bool isShowMotorSensorStatusDialog = uiMotorsErrorViewer != null && uiMotorsErrorViewer.Visible;
            if (isShowMotorSensorStatusDialog)
            {
                for (int i = 0; i < 6; i++)
                {
                    PV.Get.FmsCoolingMotorErrors[i] = value.IsBitOn(i);
                }
                uiMotorsErrorViewer?.UpdateUiFmsCoolingMotors();
            }
            else
            {
                for (int i = 0; i < 6; i++)
                {
                    var state = value.IsBitOn(i);
                    if (PV.Get.FmsCoolingMotorErrors[i] != state)
                    {
                        if (!_shouldShowMotorsErrorViewer)
                        {
                            if (PREF2.Get.FMSMotion_EnableMotors[i] && !PV.Get.FmsCoolingMotorErrors[i] && state)
                            {
                                _shouldShowMotorsErrorViewer = true;
                            }
                        }
                        PV.Get.FmsCoolingMotorErrors[i] = state;
                    }
                }
            }

            if (_shouldShowMotorsErrorViewer)
            {
                ShowMotorMonitorDialog();
            }
        }

        // 260727 jdh
        private ToolStripLabel TslRppmConnectedView;
        private ToolStripLabel TslRtpmConnectedView;
        private System.Timers.Timer RppmRtpmConnectAlarmTimer;
        public bool RppmConnected { get; set; } = false;
        public bool RtpmConnected { get; set; } = false;

        private void InitializeCommunicationOfNavigator()
        {

            // 260727 jdh
            if (PREF2.Get.UseRppmConnectAlarmTimer)
            {
                if (TslRppmConnectedView == null)
                {
                    TslRppmConnectedView = new ToolStripLabel()
                    {
                        Text = "RPPM",
                        AutoToolTip = true,
                        ToolTipText = "PORT: 6000",
                        Alignment = ToolStripItemAlignment.Right,
                        AutoSize = false,
                        Margin = new Padding(1, 0, 1, 0),
                        Size = new Size(100, uiMainToolStrip.Size.Height),
                        Font = new Font("Arial", 15, FontStyle.Bold),
                        ForeColor = Color.Black,
                        BackColor = Color.LightCoral,
                    };
                    AddToolStripLabel(TslRppmConnectedView);
                }

            }
            else
            {
                if (TslRppmConnectedView != null)
                {
                    RemoveToolStripLabel(TslRppmConnectedView);
                }
            }


            // 260727 jdh
            if (PREF2.Get.UseRtpmConnectAlarmTimer)
            {
                if (TslRtpmConnectedView == null)
                {
                    TslRtpmConnectedView = new ToolStripLabel()
                    {
                        Text = "RTPM",
                        AutoToolTip = true,
                        ToolTipText = "PORT: 6000",
                        Alignment = ToolStripItemAlignment.Right,
                        AutoSize = false,
                        Margin = new Padding(1, 0, 1, 0),
                        Size = new Size(100, uiMainToolStrip.Size.Height),
                        Font = new Font("Arial", 15, FontStyle.Bold),
                        ForeColor = Color.Black,
                        BackColor = Color.LightCoral,
                    };
                    AddToolStripLabel(TslRtpmConnectedView);
                }
            }
            else
            {
                if (TslRtpmConnectedView != null)
                {
                    RemoveToolStripLabel(TslRtpmConnectedView);
                }
            }

            if (broadcastSocket == null)
            {
                bool showRTPMs = System.Diagnostics.Process.GetProcessesByName(NSocketUtils.TSM_RTPMS_NAME).Length > 0;
                bool showRPPMs = System.Diagnostics.Process.GetProcessesByName(NSocketUtils.TSM_RPPMS_NAME).Length > 0;

                broadcastSocket = new NamkangControls.NSocketServer(showRTPMs, showRPPMs, UseNavigatorLayout);
                broadcastSocket.SetCurrentJobName = uiMainMidTop_Tbx_FileName.Text.Substring(0, uiMainMidTop_Tbx_FileName.Text.IndexOf('.'));
                //_nsocketServer.ReflowStandby = EQ.Get.Standby;
                //ns.ServerConnection += new NSocketServer.ServerConnectionHandler(ServerConnection);
                broadcastSocket.ServerRead += new NSocketServer.ServerReadHandler(GetServerRead);

                othercount = 0;
                if (showRTPMs)
                {
                    othercount++;
                }
                if (showRPPMs)
                {
                    othercount++;
                }
                broadcastSocket.Start();//NSocketUtils.SOCKET_PORT);

                if (uiNavigatorViewer == null)
                {
                    uiNavigatorViewer = new NavigatorViewer(this);
                }
            }

            if (broadcastSocket != null)
            {
                broadcastSocket.SetUseSECSGEM = PREF.Get().UseLegacySecsGem;
            }

            // 260805 jdh
            if (PREF2.Get.UseRppmConnectAlarmTimer || PREF2.Get.UseRtpmConnectAlarmTimer)
            {
                if (RppmRtpmConnectAlarmTimer != null && RppmRtpmConnectAlarmTimer.Enabled) { RppmRtpmConnectAlarmTimer.Stop(); }

                RppmRtpmConnectAlarmTimer = new System.Timers.Timer();
                RppmRtpmConnectAlarmTimer.Interval = 10000;
                RppmRtpmConnectAlarmTimer.Elapsed += RppmRtpmConnectAlarmTimer_Elapsed;
                RppmRtpmConnectAlarmTimer.Start();
            }
            else
            {
                if (RppmRtpmConnectAlarmTimer != null && RppmRtpmConnectAlarmTimer.Enabled) { RppmRtpmConnectAlarmTimer.Stop(); }
            }
        }



        private void ApplyNavigator()
        {
            if (Screen.AllScreens.Length > 1)
            {
                this.Bounds = Screen.PrimaryScreen.WorkingArea;
                SetNavigatorMode(true);
            }
            else if (UseNavigatorLayout)
            {
                SetNavigatorMode(true);
            }
            else
            {
                this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            }
        }

        private void KSH_PcbIn()
        {
            if (KSH_IsInputLogUsed)
            {
                DateTime now = DateTime.Now;
                SaveLog_PV(PREF.Get().Language, now, GetPvLogValues(now, false));
            }
        }

        private void SetNavigatorMode()
        {
            SetNavigatorMode(false);
        }

        private void SetNavigatorMode(bool isFirst)
        {
            if (broadcastSocket != null)
            {
                broadcastSocket.HasClient();
            }

            // 260202 jdh
            //this.MinimizeBox = !PREF.Get().IsSetNavigatorMode;
            this.MinimizeBox = true;
            this.ShowInTaskbar = true;
            this.MaximizeBox = !UseNavigatorLayout;

            if (Screen.AllScreens.Length > 1)
            {
                this.MinimumSize = new Size(Math.Min(1024, this.MinimumSize.Width),
                    Math.Min(736, this.MinimumSize.Height));
                this.MaximumSize = Size.Empty;
                if (uiNavigatorViewer != null && uiNavigatorViewer.Visible)
                    uiNavigatorViewer.DialogResult = DialogResult.Cancel;
                if (broadcastSocket != null)
                {
                    broadcastSocket.NavigatorMode = false;
                    broadcastSocket.SendMain();
                }
                return;
            }

            if (this.WindowState == FormWindowState.Minimized)
                return;

            if (UseNavigatorLayout)
            {
                if (MainWindowSizeWidth != this.Width || MainWindowSizeHeight != this.Height)
                {
                    this.WindowState = FormWindowState.Normal;
                    this.Size = new Size(MainWindowSizeWidth, MainWindowSizeHeight);

                    this.MinimumSize = this.Size;
                    this.MaximumSize = this.Size;

                    if (!isFirst)
                    {
                        ResizeTopPanel();
                    }
                }

                this.Location = new Point(0, 0);

                if (broadcastSocket != null)
                {
                    broadcastSocket.SendNavigator();
                }
            }
            else
            {
                this.Location = new Point(0, 0);
                this.MinimumSize = new Size(1024, 768);
                this.MaximumSize = Screen.PrimaryScreen.WorkingArea.Size;

                bool resize = Size.Width != MaximumSize.Width || Size.Height != MaximumSize.Height;
                this.Size = this.MaximumSize;

                if (resize)
                {
                    ResizeTopPanel();
                }

                if (broadcastSocket != null)
                {
                    broadcastSocket.SendMain();
                }
            }
        }

        private List<IObserver1> observers = new List<IObserver1>();

        public void RegisterObserver(IObserver1 o)
        {
            if (!observers.Contains(o))
                observers.Add(o);
        }

        public void RemoveObserver(IObserver1 o)
        {
            observers.Remove(o);
        }

        public void NotifyObserver(bool hide)
        {
            foreach (var o in observers)
            {
                o.Update(hide);
            }
        }

        public int[] RD2300_TmpErrUcl = new int[32];
        public int[] RD2400_TmpErrLcl = new int[32];
        public int[] RD2350_TmpWrnUcl = new int[32];
        public int[] RD2450_TmpWrnLcl = new int[32];

        private int d39changed = 0;

        private void PlcSerialPort_Initial()
        {
            if (_plcPort == null)
            {
                _plcPort = new PLCSerialPort(this, PREF.Get().SetSequencer);
                // 26.10.14 ssy 기존 데이터 파서를 유지하며 DKT의 검증된 입력 응답을 함께 처리한다.
                //SubscribeDktEmergencyStopMonitor(_plcPort);
                _plcPort.MessageReceived += PlcSerialPort_DataReceived;
                _plcPort.CommunicationStateChanged += PlcSerialPort_CommunicationStateChanged;
                _plcPort.Initialized += PlcSerialPort_Initialized;
                _plcPort.ShowMessage += PlcSerialPort_ShowMessage;
                _plcPort.Begin();
            }
        }

        private void PlcSerialPort_Dispose()
        {
            if (_plcPort != null)
            {
                var plcPort = _plcPort;
                _plcPort = null;

                //UnsubscribeDktEmergencyStopMonitor(plcPort);
                plcPort.MessageReceived -= PlcSerialPort_DataReceived;
                plcPort.CommunicationStateChanged -= PlcSerialPort_CommunicationStateChanged;
                plcPort.Initialized -= PlcSerialPort_Initialized;
                plcPort.ShowMessage -= PlcSerialPort_ShowMessage;

                plcPort.End();
                plcPort.Dispose();


            }
        }

        private void PlcSerialPort_Disconnected(bool error)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<bool>(PlcSerialPort_Disconnected), error);
            }
            else
            {
                if (error)
                {
                    UpdateUI_SerialPortIntialized();

                    if (!_IsMessageNotifieds[2])
                    {
                        Notice(Langs.MESSAGE_LOGIN_REQUIRED);
                        _IsMessageNotifieds[2] = true;

                        SSMC_Initialize();
                    }

                    StopWaitingForm();
                }

                IsPlcComError = error;

                UpdateAlarmState();
            }
        }

        private void PlcSerialPort_CommunicationStateChanged(PLC_COMMUNICATION_STATE state, string detail)
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            if (InvokeRequired)
            {
                if (!IsHandleCreated)
                {
                    return;
                }

                try
                {
                    BeginInvoke(
                        new Action<PLC_COMMUNICATION_STATE, string>(PlcSerialPort_CommunicationStateChanged),
                        state,
                        detail);
                }
                catch (InvalidOperationException ex)
                {
                    Debugs.Get.MMI?.Error(ex);
                }

                return;
            }

            if (_plcPort == null)
            {
                return;
            }

            ApplyPlcCommunicationState(_plcPort.CommunicationState);
        }

        private void ApplyPlcCommunicationState(PLC_COMMUNICATION_STATE state)
        {
            _plcCommunicationState = state;
            PlcSerialPort_Disconnected(state != PLC_COMMUNICATION_STATE.NORMAL);
        }

        private void PlcSerialPort_Initialized(object s, params object[] e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<object, object[]>(PlcSerialPort_Initialized), s, e);
            }
            else
            {
                OnInitialized();
            }
        }

        private void PlcSerialPort_DataReceived(int address, string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<int, string>(PlcSerialPort_DataReceived), address, message);
            }
            else
            {
                try
                {
                    if (address == -1)
                        return;
                    if (message == null)
                        return;
                    if (message.Length <= 0)
                        return;
                    if (message.Length % 4 != 0)
                        return;
                    PLC_UpdateData(address, message);
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        private void PlcSerialPort_ShowMessage(object s, string message)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<object, string>(PlcSerialPort_ShowMessage), s, message);
            }
            else
            {
                MessageBox.Show(message, "TSM_Reflow", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OmronSerialPort_Initialized()
        {
            Debugs.Get.MMI.Info("[MMI First Setting Finish]");

            if (PREF.Get().SetPcOFFByAutoStop)
            {
                WeeklyTimerSequence();
            }
            else
            {
                UpdateUI_SerialPortIntialized();
            }

            if (!_IsMessageNotifieds[2])
            {
                Notice(Langs.MESSAGE_LOGIN_REQUIRED);
                _IsMessageNotifieds[2] = true;
            }

            SSMC_Setup();

            PLC_ReloadData();

            OnGlobalLanguageChanged(Langs.Culture);
        }

        private void PLC_UpdateData(int ch, string hex)
        {
            if (ch.Equal(DM.D1730_2CH_N2_FLOW_TOTAL) || ch.Equal(DM.D1870_2CH_N2_FLOW_NOW))
            {
                try
                {
                    if (hex.IsHex()) HandleN2Flow(ch, SwapmemoryToULong(hex));
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
            else if (ch.Equal(DM.D1504_2CH_PV_POWER_TOTAL) || ch.Equal(DM.D1512_2CH_PV_POWER_NOW))
            {
                try
                {
                    if (hex.IsHex()) SetPower(ch, SwapmemoryToULong(hex));
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
            // 적산 유량
            else if (ch.Inside((int)DM.D4600_AccumulatedFlow_Jan, 161) ||
                ch.Inside((int)DM.D4900_AccumulatedFlow_Day01, 61))
            {
                if (hex.IsHex()) D4600_161CH_D4900_61CH_NitrogenConsumption(ch, hex);
            }
            // 적산 전력
            else if (ch.Inside((int)DM.D4300_AccumulatedPower_Jan, 201) ||
                ch.Inside((int)DM.D4800_AccumulatedPowerDay01, 61))
            {
                if (hex.IsHex()) D4300_201CH_D4800_61CH_ElectricConsumption(ch, hex);
            }
            else if (ch.Equal(DM.D5520_16CH_PV_BRCD_DATA1))
            {
                if (hex.IsHex()) D5520_16CH_BarcodeData1(hex);
            }
            else if (ch.Equal(DM.D5570_16CH_PV_BRCD_DATA2))
            {
                if (hex.IsHex()) D5570_16CH_BarcodeData2(hex);
            }
            else if (ch.Equal(DM.D5620_16CH_PV_BRCD_DATA3))
            {
                if (hex.IsHex()) D5620_16CH_BarcodeData3(hex);
            }
            else if (ch.Equal(DM.D5670_16CH_PV_BRCD_DATA4))
            {
                if (hex.IsHex()) D5670_16CH_BarcodeData4(hex);
            }
            //else if( PREF.Get().SetTempOffsetSW && ch.Inside( REF.PLC.D7550_32CH_TmpOffset_RD, 32 ) )
            //{
            //    D7550_32CH_TmpOffset( ch, hex );
            //}
            else
            {
                for (int i = 0, c = 0; i < hex.Length; i += 4, c++)
                {
                    try
                    {
                        var word = hex.Substring(i, 4); // 4의 배수 로 D000 채널 이동
                        if (word.IsHex())
                        {
                            PLC.Get[ch + c] = word.HexToInt();
                            if (PLC.Get[ch + c] < 0)
                            {
                                Debugs.Get.MMI.Error($"D{ch + c} == {PLC.Get[ch + c]}");
                            }
                        }
                        else
                        {
                            Debugs.Get.MMI.Error($"D{ch + c} == Is NOT Hex");
                        }
                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.MMI.Error(ex);
                    }
                }

                if (_runState == RUN_AUTO)
                {
                    if (ch.Inside((int)DM.D00_16CH_PV_TMP01, 32))
                    {
                        StartStepRun2(false, false);
                    }
                }

                if (ch.Equal(DM.D16_16CH_PV_TMP17))
                {
                    CurrentTempRecieveAfterAction();
                }
                else if (ch.Equal(DM.D240_10CH_PV_MAINTENANCE_TARGET_TIME))
                {
                    GemSendAction();
                }
            }
        }

        private void PLC_ReloadData()
        {
            Invoke(new Action(() =>
            {
                try
                {
                    for (int i = 0; i < PLC.Get.Count; i++)
                    {
                        var key = PLC.Get.GetKey(i);

                        UpdateTEMP(key, PLC.Get[key]);
                        UpdateData_BMS(key, PLC.Get[key]);
                        UpdateData_CV(key, PLC.Get[key]);
                        UpdateData_AIR(key, PLC.Get[key]);
                        UpdateMODE(key, PLC.Get[key]);
                        UpdateALARM(key, PLC.Get[key]);
                        HandleD234_D87_D263(key, PLC.Get[key]);
                        HandleInOutCount(key, PLC.Get[key]);
                        HandleMaintenance(key, PLC.Get[key]);
                        UpdateData_ETC(key, PLC.Get[key]);
                        UpdateD3610_N2FlowRate(key, PLC.Get[key]);
                        UpdateD3620_O2AnalyzerSolValveState(key, PLC.Get[key]);
                        UpdateTempUslLsl(key, PLC.Get[key]);
                        UpdateD6000(key, PLC.Get[key]);

                        //if( key.Inside( REF.PLC.D6100_4CH_PV_IOMonitor_I1, 16 ) )
                        //{
                        //    D6100_4CH_IOMonitor( key, PLC.Get[key] );
                        //}
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }));
        }

        private void PLC_DataChanged(object s, int ch, int val)
        {
            Invoke(new Action(() =>
            {
                try
                {
                    UpdateTEMP(ch, val);
                    UpdateData_BMS(ch, val);
                    UpdateData_CV(ch, val);
                    UpdateData_AIR(ch, val);
                    UpdateMODE(ch, val);
                    UpdateALARM(ch, val);
                    HandleD234_D87_D263(ch, val);
                    HandleInOutCount(ch, val);
                    HandleMaintenance(ch, val);
                    UpdateData_ETC(ch, val);
                    UpdateD3610_N2FlowRate(ch, val);
                    UpdateD3620_O2AnalyzerSolValveState(ch, val);
                    UpdateTempUslLsl(ch, val);
                    UpdateD6000(ch, val);
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }));
        }

        private void UpdateTempUslLsl(int ch, int val)
        {
            if (PREF.Get().useEachTmpAlarm)
            {
                if (ch.Inside((int)DM.D2300_16CH_SV_TMP_UPPER_ERROR_EX, 32))
                {
                    HandleD2300_32CH_UpTmpErr(ch, val);
                }
                else if (ch.Inside((int)DM.D2400_16CH_SV_TMP_LOWER_ERROR_EX, 32))
                {
                    HandleD2400_32CH_LoTmpErr(ch, val);
                }
                else if (ch.Inside((int)DM.D2350_16CH_SV_TMP_UPPER_WARNING_EX, 32))
                {
                    HandleD2350_32CH_UpTmpWrn(ch, val);
                }
                else if (ch.Inside((int)DM.D2450_16CH_SV_TMP_LOWER_WARNING_EX, 32))
                {
                    HandleD2450_32CH_LoTmpWrn(ch, val);
                }
            }
        }

        private void UpdateTEMP(int mem, int val)
        {
            if (mem.Inside((int)DM.D00_16CH_PV_TMP01, 32))
            {
                HandleD0000_CH32(mem, val);
            }
            else if (mem.Inside((int)DM.D200_16CH_SV_TMP01, 32))
            {
                HandleD200_CH32(mem, val);
            }
            else if (mem.Inside(DM.D7250_32CH_HeaterOutput, 32))
            {
                if (PREF2.Get.HO_Enabled)
                {
                    HandleD7250_32CH_HeaterOutput(mem, val);
                }
            }
            OnD9100_4W_FMSTemperature(mem, val);

            switch ((DM)mem)
            {
                case DM.D37_HEATER_SWITCH1: HandleD37_HEATER_RUN_FLAG1(val); break;
                case DM.D38_HEATER_SWITCH2: HandleD38_HEATER_RUN_FLAG2(val); break;
                case DM.D170_SV_AL_TMP_UPPER_WARNING: HandleD170_TempWarningUcl(val); break;
                case DM.D171_SV_AL_TMP_LOWER_WARNING: HandleD171_TempWarningLcl(val); break;
                case DM.D232_SV_AL_TMP_UPPER_ERROR: HandleD0232_TempErrorUcl(val); break;
                case DM.D233_SV_AL_TMP_LOWER_ERROR: HandleD0233_TempErrorLcl(val); break;
                case DM.D156_SV_HEATER_STOP_TIME_PCB_DROP: HandleD156(val); break;
                case DM.D157_SV_HEATER_STOP_TIME_HIGH_TMP: HandleD157(val); break;
            }
        }

        private void UpdateData_BMS(int mem, int val)
        {
            if (mem.Inside((int)DM.D100_5CH_BMS_PV, 5))
            {
                HandleD100_BmsPv(mem - (int)DM.D100_5CH_BMS_PV, val);
            }

            switch ((DM)mem)
            {
                case DM.D36PowerSwitches: HandleD36(val); break;
                case DM.D264_SV_BMS1: HandleD264_BmsSv1(val); break;
                case DM.D266_SV_BMS2: HandleD266_BmsSv2(val); break;
                case DM.D268_SV_BMS3: HandleD268_BmsSv3(val); break;
                case DM.D270_SV_BMS4: HandleD270_BmsSv4(val); break;
                case DM.D272_SV_BMS5: HandleD272_BmsSv5(val); break;
                case DM.D166_SV_AL_BMS_UPPER_LIMIT: HandleD166_BMS_UCL(val); break;
                case DM.D167_SV_AL_BMS_LOWER_LIMIT: HandleD167_BMS_LCL(val); break;
                case DM.D1525_PV_BOT_MOTOR_SEN_VAL: HandleD1525_BotMotorSenVal(val); break;
                case DM.D1526_PV_TOP_MOTOR_SEN_VAL: HandleD1526_TopMotorSenVal(val); break;
                case DM.D1527_PV_COOLING_MOTOR_SEN_VAL: HandleD1527_CoolingMotorSenVal(val); break;
                case DM.D1529_FMS_MOTION_STATES: HandleD1529_FMSMotionStates(val); break;
                case DM.D9500_PV_BMS_DECIMAL_POINT_VALUE: HandleD9500_BmsDecimalPointValue(val); break;
            }
        }

        private void UpdateData_CV(int mem, int val)
        {
            if (mem.Equal(DM.D5001_ConveyorSpeedPulse))
            {
                PV.Get.D5001ConveyorSpeedPulse = val.ToHex().ToInt();
                CtrConveyorInfoView?.UpdateConveyorSpeedPulse(PV.Get.D5001ConveyorSpeedPulse);
            }
            else if (mem.Equal(DM.D106_CVW_PV1))
            {
                HandleD106_CvwPv1(val);
            }
            else if (mem.Equal(DM.D282_SV_CVW1))
            {
                HandleD282_CvwSV1(val);
            }
            else if (mem.Equal(DM.D45_PV_CVW2))
            {
                if (PREF.Get().IsSingleAcwEnabled)
                {
                    CtrConveyorInfoView?.ACW_UpdatePV(0, PV.Get.AcwPvs[0] = val * 0.1m);

                    if (PREF2.Get.EnabledDisplayOutOfRange)
                    {
                        CtrConveyorInfoView?.SetOutOfRange_ACW(0, PV.Get.ACW_IsOutOfRange(0));
                    }
                }
                else
                {
                    HandleD45_CvwPv2(val);
                }
            }
            else if (mem.Equal(DM.D283_SV_CVW2))
            {
                if (PREF.Get().IsSingleAcwEnabled)
                {
                    CtrConveyorInfoView?.ACW_UpdateSV(0, PV.Get.AcwSvs[0] = val * 0.1m);

                    if (PREF2.Get.EnabledDisplayOutOfRange)
                    {
                        CtrConveyorInfoView?.SetOutOfRange_ACW(0, PV.Get.ACW_IsOutOfRange(0));
                    }
                }
                else
                {
                    HandleD283_CvwSv2(val);
                }
            }
            else if (mem.Equal(DM.D8212_ACW_PV1))
            {
                if (PREF.Get().IsDualAcwEnabled)
                {
                    CtrConveyorInfoView?.ACW_UpdatePV(0, PV.Get.AcwPvs[0] = val * 0.1m);

                    if (PREF2.Get.EnabledDisplayOutOfRange)
                    {
                        CtrConveyorInfoView?.SetOutOfRange_ACW(0, PV.Get.ACW_IsOutOfRange(0));
                    }
                }
            }
            else if (mem.Equal(DM.D8308_ACW_PV2))
            {
                if (PREF.Get().IsDualAcwEnabled)
                {
                    CtrConveyorInfoView?.ACW_UpdatePV(1, PV.Get.AcwPvs[1] = val * 0.1m);

                    if (PREF2.Get.EnabledDisplayOutOfRange)
                    {
                        CtrConveyorInfoView?.SetOutOfRange_ACW(1, PV.Get.ACW_IsOutOfRange(1));
                    }
                }
            }
            else if (mem.Equal(DM.D8200_ACW_SV1))
            {
                if (PREF.Get().IsDualAcwEnabled)
                {
                    var converted = val * 0.1m;

                    if (PV.Get.AcwSvs[0] != converted)
                    {
                        //SvLog?.Info($"D8200 - AcwSv1 = {SV.Get.ACWs[0]} => {converted}");
                    }

                    CtrConveyorInfoView?.ACW_UpdateSV(0, PV.Get.AcwSvs[0] = converted);

                    if (PREF2.Get.EnabledDisplayOutOfRange)
                    {
                        CtrConveyorInfoView?.SetOutOfRange_ACW(0, PV.Get.ACW_IsOutOfRange(0));
                    }
                }
            }
            else if (mem.Equal(DM.D8300_ACW_SV2))
            {
                if (PREF.Get().IsDualAcwEnabled)
                {
                    var converted = val * 0.1m;

                    if (PV.Get.AcwSvs[1] != converted)
                    {
                        //SvLog?.Info($"D8300 - AcwSv2 = {SV.Get.ACWs[1]} => {converted}");
                    }

                    CtrConveyorInfoView?.ACW_UpdateSV(1, PV.Get.AcwSvs[1] = converted);

                    if (PREF2.Get.EnabledDisplayOutOfRange)
                    {
                        CtrConveyorInfoView?.SetOutOfRange_ACW(1, PV.Get.ACW_IsOutOfRange(1));
                    }
                }
            }
            else if (mem.Equal(DM.D8206_ACW_OFFSET))
            {
                if (PREF.Get().IsDualAcwEnabled)
                {
                    var converted = val * 0.1m;
                    if (PV.Get.AcwOffset != converted)
                    {
                        //SvLog?.Info($"D8206 - AcwOffset = {SV.Get.AcwOffset} => {converted}");
                    }
                    PV.Get.AcwOffset = converted;
                }
            }
            else if (mem.Equal(DM.D8290_ACW_TOLERANCE))
            {
                if (PREF.Get().IsDualAcwEnabled)
                {
                    var converted = val * 0.1m;
                    if (PV.Get.AcwTolerance != converted)
                    {
                        //SvLog?.Info($"D8290 - AcwTolerance = {SV.Get.AcwTolerance} => {converted}");
                    }
                    PV.Get.AcwTolerance = converted;

                    if (PREF2.Get.EnabledDisplayOutOfRange)
                    {
                        for (int i = 0; i < PREF.Get().AcwCnt; i++)
                        {
                            CtrConveyorInfoView?.SetOutOfRange_ACW(i, PV.Get.ACW_IsOutOfRange(i));
                        }
                    }
                }
            }
            else if (mem.Equal(DM.D107_CVS_PV1))
            {
                HandleD107_CvsPv(0, val);
            }
            else if (mem.Equal(DM.D46_PV_CVS2))
            {
                HandleD107_CvsPv(1, val);
            }
            else if (mem.Equal(DM.D284_SV_CVS1))
            {
                HandleD284_CvsSv1(val);
            }
            else if (mem.Equal(DM.D285_SV_CVS2))
            {
                HandleD285_CvsSv2(val);
            }
            else if (mem.Equal(DM.D158_SV_CVW_OFFSET))
            {
                HandleD158_CvwOffset(val);
            }
            else if (mem.Equal(DM.D159_SV_CvwTolerance))
            {
                HandleD159_CVW_UL_LL(val);
            }
            else if (mem.Equal(DM.D168_SV_AL_CVS_UPPER_LIMIT))
            {
                HandleD168_CVS_UL(val);
            }
            else if (mem.Equal(DM.D169_SV_AL_CVS_LOWER_LIMIT))
            {
                HandleD169_CVS_LL(val);
            }
        }

        private void UpdateData_AIR(int mem, int val)
        {
            switch ((DM)mem)
            {
                case DM.D34_PV_AIR: HandleD34_AIR_PV(val); break;
                case DM.D1005_PV_N2InnerPurity: HandleD1005_N2InnerPurity(val); break;

                case DM.D287_SV_AIR: HandleD287_AIR_SV(val); break;
                case DM.D149_SV_AL_N2_UPPER_LIMIT: HandleD149_AIR_UL(val); break;
                case DM.D150_SV_AL_N2_LOWER_LIMIT: HandleD150_AIR_LL(val); break;
                //case DM.D239_SV_PSAFlowValveVoltage: HandleD239_SV_PSAValveVoltage(val); break;
                case DM.D261_SV_N2_BLOCK_TIME: HandleD261_N2BlockTime(val); break;
                case DM.D1006_SV_N2_QUICK_CHARGE: HandleD1006_N2QuickCharge(val); break;
            }
        }

        private void UpdateMODE(int mem, int val)
        {
            switch ((DM)mem)
            {
                case DM.D35_SWITCH: HandleD35(val); break;
                case DM.D39_SettingChanged: HandleD39(val); break;
                case DM.D40_SWITCH: HandleD40(val); break;
                case DM.D41_SWITCH: HandleD41(val); break;
                case DM.D42_SWITCH: HandleD42(val); break;
                case DM.D49_PV_TOTAL_RUNNING_TIME: HandleD49(val); break;
            }
        }

        private void UpdateALARM(int address, int value)
        {
            if (address.Inside((int)DM.D5401_22CH_SV_SMEMA_SETTING, 22))
            {
                UpdateD5401_22CH_AlarmSmemaSettings(address - (int)DM.D5401_22CH_SV_SMEMA_SETTING, value);
            }
            else if (address.Inside((int)DM.D180_19CH_SV_ALARM_LV, 19))
            {
                UpdateD180_19CH_AlarmLevels1(address, value);
            }
            else if (address.Inside((int)DM.D1220_12CH_AlarmLevels2, 12))
            {
                UpdateD1220_12CH_AlarmLevels2(address, value);
            }
            else if (address.Inside((int)DM.D1303_16CH_AlarmLevels3, 16))
            {
                UpdateD1303_16CH_AlarmLevels3(address, value);
            }
            else if (address.Inside((int)DM.D1259_16CH_AlarmLevels4, 16))
            {
                UpdateD1259_16CH_AlarmLevels4(address, value);
            }
            else if (address.Inside((int)DM.D1283_16CH_AlarmLevels5, 16))
            {
                // 261107 jdh 알람5 추가
                UpdateD1283_16CH_AlarmLevels5(address, value);
            }

            switch ((DM)address)
            {
                case DM.D43_PV_ALARM_OUTPUT: HandleD43_Alarm1(value); break;
                case DM.D44_PV_ALARM_OUTPUT: HandleD44_Alarm2(value); break;
                case DM.D1205_AlarmOccurred3: HandleD1205_Alarm3(value); break;
                case DM.D1258_AlarmOccurred4: HandleD1258_Alarm4(value); break;
                // 261107 jdh 알람5 추가
                case DM.D1280_AlarmOccurred5: HandleD1280_Alarm5(value); break;

                case DM.D1201_PV_AL_ERROR_MOTOR: HandleD1201_Alarm_MotorError(value); break;
                case DM.D1155_Alarm_ScannerErrorAll: D1155_Alarm_ScannerErrorAll(value); break;
                case DM.D1202_PV_AL_ERROR_SCANNER1: HandleD1202_Alarm_ScannerError1(value); break;
                case DM.D1203_PV_AL_ERROR_SCANNER2: HandleD1203_Alarm_ScannerError2(value); break;
                case DM.D1204_PV_AL_ERROR_SCANNER3: HandleD1204_Alarm_ScannerError3(value); break;
                case DM.D291_SV_SSMC_SMEMA_BLOCK1: HandleD291_Smema1(value); break;
                case DM.D292_SV_SSMC_SMEMA_BLOCK2: HandleD292_Smema2(value); break;
                case DM.D260_SV_SMEMA_INTERVAL: HandleD260_SmemaDelayTime(value); break;
                case DM.D153_SV_CONVEYOR_LENGTH: HandleD153_ConveyorLength(value); break;
                case DM.D286_SV_DELAY_TIME_PCB_STOP: HandleD286_PcbStopCheckTime(value); break;
                case DM.D1300_SV_DELAY_TIME_PCB_DROP: HandleD1300_PcbDropCheckTime(value); break;

                case DM.D1242_PcbInputWaitTime: HandleD1242_PcbInputWaitTime(value); break;
                case DM.D1255_PcbInputWaitState: HandleD1255_PcbInputWaitState(value); break;
            }
        }
        private void D1155_Alarm_ScannerErrorAll(int value)
        {
            PV.Get.D1155 = value;
            _ScannerErrorAll = value.IsBitOn(0);
        }

        private void UpdateData_ETC(int channel, int val)
        {
            if (channel.Inside((int)DM.D173_7CH_SV_WEEKLY_TIMER_SETTING_TIME, 7))
            {
                UpdateD0173_7CH_SV_WEEKLY_TIMER_SETTING_TIME(channel, val);
            }
            else if (channel.Inside(DM.D6100_IO_00, 16))
            {
                UpdateD6100_16CH_IOMonitor(channel, val);
            }
            else if (channel.Inside(DM.D6116_6131_DebugLog, 16))
            {
                UpdateD6116_DebugLog(channel, val);
            }

            switch ((DM)channel)
            {
                case DM.D172_SV_WEEKLY_TIMER_SWITCH_FLAG:
                    HandleD172_SV_WEEKLY_TIMER_SWITCH_FLAG(val);
                    break;

                case DM.D152_SV_OIL_SUPPLY_TIME:
                    HandleD152_SV_OIL_SUPPLY_TIME(val);
                    break;

                case DM.D1205_AlarmOccurred3:
                    IODisplay?.SetValue(UI_Forms.IODisplay.ID.D1205, val);
                    break;

                case DM.D1206_BarcodeSystemSwitch:
                    HandleD1206(val);
                    break;

                case DM.D1207_AlarmButtons3:
                    HandleD1207(val);
                    break;

                case DM.D1209_ScannerTriggerSensorState:
                    HandleD1209(val);
                    break;

                case DM.D1258_AlarmOccurred4:
                    HandelD1258(val);
                    break;

                case DM.D1280_AlarmOccurred5:
                    HandelD1280(val);
                    break;

                case DM.D3602_STD_TSM_BARCODE:
                    HandleD3602(val);
                    break;

                case DM.D3603_ProductExitTimeout:
                    HandelD3603(val);
                    break;

                case DM.D5549_SV_BRCD_USE:
                    UpdateD5549_OnBcdSysTypeChanged((BcdSysType)val);
                    break;

                case DM.D6132_IO_16:
                    UpdateD6132_IO_16(val);
                    break;

            }
        }
        // 260307 jdh 전시회
        private void UpdateD3610_N2FlowRate(int address, int value)
        {
            switch ((DM)address)
            {
                case DM.D3605_N2Pressure:
                    HandleD3605_N2Pressure(value);
                    break;
                case DM.D3610_FrontZoneFlowRateSv:
                    HandleD3610_FrontZoneFlowRateSv(value);
                    break;
                case DM.D3611_ExitZoneFlowRateSv:
                    HandleD3611_ExitZoneFlowRateSv(value);
                    break;
                case DM.D3615_FrontZoneFlowRatePv:
                    HandleD3615_FrontZoneFlowRatePv(value);
                    break;
                case DM.D3616_ExitZoneFlowRatePv:
                    HandleD3616_ExitZoneFlowRatePv(value);
                    break;
                // 261023 jdh
                case DM.D3635_N2PressureLowerLimit:
                    HandleD3635_N2PressureLowerLimit(value);
                    break;
                // 261023 jdh
                case DM.D3636_N2PressureUpperLimit:
                    HandleD3636_N2PressureUpperLimit(value);
                    break;
            }
        }

        /// <summary>
        /// lkb 캘리브레이션
        /// </summary>
        /// <param name="value"></param>
        private void HandleD3605_N2Pressure(int value)
        {
            // 261020 lkb TRN N2 발란스 적용
            if (!PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                return;
            }

            // Underflow 처리
            if (value > 60000)
            {
                value = 0;
            }
            /*if (PV.Get.N2Pressure != value)
            {
                PV.Get.N2Pressure = value;
                O2Analyzer.UpdateRealTimeLogRow(n2Pressure: Math.Round(PV.Get.N2Pressure / 10.0f).ToString());
                Debugs.Get.MMI.Info($"[N2 Pressure Pv] {value}kPa");
            }*/

            float pressureKpa = value * 2.48f;
            int pressureDisplay = (int)Math.Round(pressureKpa);
            pressureDisplay = pressureDisplay / 10;

            if (PV.Get.N2Pressure != pressureDisplay)
            {
                PV.Get.N2Pressure = pressureDisplay;

                O2Analyzer.UpdateRealTimeLogRow(
                    n2Pressure: PV.Get.N2Pressure.ToString()
                );

                Debugs.Get.MMI.Info($"[N2 Pressure Pv] Raw={value}, Pressure={pressureDisplay}kPa");
            }
        }



        private void HandleD3610_FrontZoneFlowRateSv(int value)
        {
            // 261020 lkb TRN N2 발란스 적용
            if (!PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                return;
            }

            if (PV.Get.FrontZoneFlowRateSv != value)
            {
                PV.Get.FrontZoneFlowRateSv = value;
                O2Analyzer.UpdateRealTimeLogRow(frotZSv: Math.Round(PV.Get.FrontZoneFlowRateSv / 40.0m).ToString());
                Debugs.Get.MMI.Info($"[Front Zone Flow Rate Sv] {value / 40}L/min");
            }
        }
        private void HandleD3611_ExitZoneFlowRateSv(int value)
        {
            // 261020 lkb TRN N2 발란스 적용
            if (!PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                return;
            }

            if (PV.Get.ExitZoneFlowRateSv != value)
            {
                PV.Get.ExitZoneFlowRateSv = value;
                O2Analyzer.UpdateRealTimeLogRow(exitZSv: Math.Round(PV.Get.ExitZoneFlowRateSv / 40.0m).ToString());
                Debugs.Get.MMI.Info($"[Exit Zone Flow Rate Sv] {value / 40}L/min");
            }
        }
        private void HandleD3615_FrontZoneFlowRatePv(int value)
        {
            // 261020 lkb TRN N2 발란스 적용
            if (!PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                return;
            }

            // Underflow 처리
            if (value > 60000)
            {
                value = 0;
            }
            if (PV.Get.FrontZoneFlowRatePv != value)
            {
                PV.Get.FrontZoneFlowRatePv = value;
                O2Analyzer.UpdateRealTimeLogRow(frotZPv: Math.Round(PV.Get.FrontZoneFlowRatePv / 40.0f).ToString());
                if (_o2Analyzer != null) { _o2Analyzer.FrontZoneFlowRatePv = value; }

                Debugs.Get.MMI.Info($"[Front Zone Flow Rate Pv] {value / 40}L/min");
            }
        }
        private void HandleD3616_ExitZoneFlowRatePv(int value)
        {
            // 261020 lkb TRN N2 발란스 적용
            if (!PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                return;
            }

            // Underflow 처리
            if (value > 60000)
            {
                value = 0;
            }
            if (PV.Get.ExitZoneFlowRatePv != value)
            {
                PV.Get.ExitZoneFlowRatePv = value;
                O2Analyzer.UpdateRealTimeLogRow(exitZPv: Math.Round(PV.Get.ExitZoneFlowRatePv / 40.0f).ToString());
                if (_o2Analyzer != null) { _o2Analyzer.ExitZoneFlowRatePv = value; }

                Debugs.Get.MMI.Info($"[Exit Zone Flow Rate Pv] {value / 40}L/min");
            }
        }

        // 261023 jdh
        private void HandleD3635_N2PressureLowerLimit(int value)
        {
            if (!PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                return;
            }

            // Underflow 처리
            if (value > 60000)
            {
                value = 0;
            }

            if (PLC.Get[(int)DM.D3635_N2PressureLowerLimit] != value)
            {
                PLC.Get[(int)DM.D3635_N2PressureLowerLimit] = value;
                //O2Analyzer.UpdateRealTimeLogRow(exitZPv: Math.Round(PV.Get.ExitZoneFlowRatePv / 40.0f).ToString());
                //if (_o2Analyzer != null) { _o2Analyzer.ExitZoneFlowRatePv = value; }
                Debugs.Get.MMI.Info($"[N2 Pressure Lower Limit] {value}");
            }
        }

        // 261023 jdh
        private void HandleD3636_N2PressureUpperLimit(int value)
        {
            if (!PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                return;
            }

            // Underflow 처리
            if (value > 60000)
            {
                value = 0;
            }

            if (PLC.Get[(int)DM.D3636_N2PressureUpperLimit] != value)
            {
                PLC.Get[(int)DM.D3636_N2PressureUpperLimit] = value;
                //O2Analyzer.UpdateRealTimeLogRow(exitZPv: Math.Round(PV.Get.ExitZoneFlowRatePv / 40.0f).ToString());
                //if (_o2Analyzer != null) { _o2Analyzer.ExitZoneFlowRatePv = value; }
                Debugs.Get.MMI.Info($"[N2 Pressure Upper Limit] {value}");
            }
        }


        private void UpdateD3620_O2AnalyzerSolValveState(int address, int value)
        {
            switch ((DM)address)
            {
                case DM.D3620_O2AnalyzerSolValveState:
                    HandleD3620_O2AnalyzerSolValveState(value);
                    break;
            }
        }
        private void HandleD3620_O2AnalyzerSolValveState(int value)
        {
            if (PV.Get.O2AnalyzerSolValveState != value)
            {
                PV.Get.O2AnalyzerSolValveState = value;
                //O2Analyzer.UpdateRealTimeLogRow(o2mV: Math.Round(PV.Get.O2AnalyzerSolValveState / 40.0f).ToString());

                if (_o2Analyzer != null)
                {
                    _o2Analyzer.O2AnalyzerSolValveState = PV.Get.O2AnalyzerSolValveState;
                }

                Debugs.Get.MMI.Info($"[O2 Analyzer SolValve State] {value}");
            }
        }

        private void UpdateD6000(int address, int value)
        {
            switch ((DM)address)
            {
                case DM.D6001_X1:
                    HandleD6001_X1(value);
                    break;

                case DM.D6002:
                    break;

                case DM.D6003:
                    break;

                // 261111 lkb 오일 자동급유 적용
                // 기존 읽기 요청에 포함된 D6004에서 솔밸브 출력 상태를 확인한다.
                case DM.D6004:
                    HandleD6004_OilLubrication(value);
                    break;

                case DM.D6005:
                    break;

                case DM.D6006:
                    break;

                case DM.D6007_ASE_FwdEquipReady:
                    HandleD6007_ASE_FwdEquipReady(value);
                    break;
            }
        }

        private void HandleD6001_X1(int value)
        {
            var pre = PV.Get.DMemory[6001].IntToBitArray();
            var bit = value.IntToBitArray();

            if (pre[6] != bit[6] && !bit[6])
            {
                MsgBox2.Show(this, "ERROR", "1레인과 2레인의 이동 축의 충돌 방지 센서가 감지되었습니다.\n" +
                    "1) 수동 핸들을 사용하여 감지를 해제해주십시요.\n" +
                    "2) 폭을 재설정하거나 수동 스위치를 이용하여 폭 변경을 재진행해주시기 바랍니다.", TsmLangs.OK);
            }

            PV.Get.DMemory[6001] = value;
        }

        // 261111 lkb 오일 자동급유 적용
        // D6004 최초 수신 여부 확인
        private bool _isD6004Initialized = false;

        // 261111 lkb 오일 자동급유 적용
        // PLC Y45_ChainOilStart → W502.05 → D6004.05
        // 자동/수동 급유 구분 없이 출력 상태 변경 시 Notice 및 로그 기록
        private void HandleD6004_OilLubrication(int value)
        {
            // D6004.05 (Bit 05) 오일 급유 출력 상태 확인
            bool pre = (PV.Get.DMemory[6004] & 0x0020) != 0;
            bool current = (value & 0x0020) != 0;

            // 최초 수신 시 현재 상태만 저장하고 Notice는 발생시키지 않는다.
            if (!_isD6004Initialized)
            {
                _isD6004Initialized = true;
                PV.Get.DMemory[6004] = value;

                Debugs.Get.MMI.Info($"[OIL] Lubrication output initial state: {(current ? "ON" : "OFF")}");

                return;
            }

            // 출력 상태가 변경된 경우에만 처리한다.
            if (pre != current)
            {
                if (current)
                {
                    // 오일 급유 출력 OFF → ON
                    Debugs.Get.MMI.Info("[OIL] Lubrication output ON (Started).");
                    Notice(Langs.OIL_LUBRICATION_STARTED);
                }
                else
                {
                    // 오일 급유 출력 ON → OFF
                    Debugs.Get.MMI.Info("[OIL] Lubrication output OFF (Stopped).");
                    Notice(Langs.OIL_LUBRICATION_ENDED);
                }
            }

            // 다음 수신 시 비교할 수 있도록 최신 데이터 저장
            PV.Get.DMemory[6004] = value;
        }

        private void UpdateD6116_DebugLog(int channel, int value)
        {
            var address = channel;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                var io = channel - 6116;
                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 00, 0]} | {(curBit[00] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 00, 1]}");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 01, 0]} | {(curBit[01] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 01, 1]}");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 02, 0]} | {(curBit[02] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 02, 1]}");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 03, 0]} | {(curBit[03] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 03, 1]}");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 04, 0]} | {(curBit[04] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 04, 1]}");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 05, 0]} | {(curBit[05] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 05, 1]}");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 06, 0]} | {(curBit[06] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 06, 1]}");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 07, 0]} | {(curBit[07] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 07, 1]}");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 08, 0]} | {(curBit[08] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 08, 1]}");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 09, 0]} | {(curBit[09] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 09, 1]}");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 10, 0]} | {(curBit[10] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 10, 1]}");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 11, 0]} | {(curBit[11] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 11, 1]}");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 12, 0]} | {(curBit[12] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 12, 1]}");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 13, 0]} | {(curBit[13] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 13, 1]}");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 14, 0]} | {(curBit[14] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 14, 1]}");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"{D6116NAME.Get.D6116[io, 15, 0]} | {(curBit[15] ? "O" : "X")} | {D6116NAME.Get.D6116[io, 15, 1]}");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD1209(int value)
        {
            for (int laneIdx = 0, j = 4; laneIdx < 4; laneIdx++, j++)
            {
                if (PV.Get.BCD_TriggerState[laneIdx] != value.IsBitOn(j))
                {
                    PV.Get.BCD_TriggerState[laneIdx] = value.IsBitOn(j);

                    OnScannerTriggerChanged(laneIdx);
                }
            }
            var address = 1209;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD1207(int value)
        {
            PV.Get.D1207 = value;
            IODisplay?.SetValue(UI_Forms.IODisplay.ID.D1207, value);

            var address = 1207;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | ");

                PV.Get.DMemory[address] = value;
            }
        }
        /// <summary>
        /// lkb 260722 D1258 알람플래그 추적용
        /// </summary>
        /// <param name="value"></param>
        private void HandelD1258(int value)
        {
            if (PV.Get.D1258 != value)
            {
                PV.Get.D1258 = value;

                /* Console.WriteLine("====================================");
                 Console.WriteLine("D1258 : " + value);
                 Console.WriteLine(
                     "Binary : " +
                     Convert.ToString(value, 2).PadLeft(16, '0'));

                 for (int bit = 0; bit < 16; bit++)
                 {
                     bool isOn = (value & (1 << bit)) != 0;

                     Console.WriteLine(
                         $"D1258.{bit:00} = {(isOn ? "ON" : "OFF")}");
                 }

                 Console.WriteLine("====================================");*/
            }
        }

        // 261107 jdh 알람5 구현
        private void HandelD1280(int value)
        {
            if (PV.Get.D1280 != value)
            {
                PV.Get.D1280 = value;
            }
        }

        private readonly bool[] _isSKHFrontSmemaOn = new bool[2];

        private void HandleD1206(int value)
        {
            PV.Get.D1206 = value;
            IODisplay?.SetValue(UI_Forms.IODisplay.ID.D1206, value);
            HandleD1206_SMEMA(value);
            UpdateUI_SMEMA(value);

            var address = 1206;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | ");

                PV.Get.DMemory[address] = value;
            }
        }

        /// <summary>
        /// SK하이닉스 이천 옵션의 앞장비 SMEMA 상승을 레인별 한 번의 Request05 시작 이벤트로 변환한다.
        /// PLC의 앞장비 신호와 투입 허가가 모두 해제된 뒤에만 같은 레인의 다음 상승을 받을 수 있다.
        /// </summary>
        /// <param name="value">PLC W476과 교환하는 D1206 현재값.</param>
        /// <param name="frontSmemaBit">앞장비 SMEMA 입력 비트.</param>
        /// <param name="reflowSmemaBit">Reflow 투입 허가 SET 비트.</param>
        /// <param name="laneNo">Edge PC Request05 채널 번호.</param>
        /// <param name="stateIndex">레인별 중복 방지 상태 배열 인덱스.</param>
        private void HandleSKHFrontSmema(int value, int frontSmemaBit, int reflowSmemaBit, int laneNo, int stateIndex)
        {
            if (value.IsBitOn(frontSmemaBit) && !value.IsBitOn(reflowSmemaBit) && !_isSKHFrontSmemaOn[stateIndex])
            {
                // 앞장비 신호가 ON이고 Reflow 허가 출력이 OFF인 첫 순간에만 Request05 흐름을 시작한다.
                // 같은 레인의 투입 처리가 진행 중인 동안 PLC 스캔이 반복되어도 중복 바코드 요청은 보내지 않는다.
                _isSKHFrontSmemaOn[stateIndex] = true;
                FrontSmemaOnOccurred?.Invoke(this, laneNo);
            }
            else if (!value.IsBitOn(frontSmemaBit) && !value.IsBitOn(reflowSmemaBit))
            {
                // PLC가 앞장비/Reflow 신호를 모두 OFF로 내린 뒤에만 다음 PCB 트리거를 받을 준비 상태로 되돌린다.
                _isSKHFrontSmemaOn[stateIndex] = false;
            }
        }

        private void HandleD234_D87_D263(int mem, int val)
        {
            if (mem.Inside((int)DM.D234_5CH_SV_PSASwingTime, 5))
            {
                HandleD234_5CH_SV_SwingTime_BuiltInPSA(mem, val);
            }
            else if (mem.Equal(DM.D87_PV_PSA_VALVE_STATE_FLAG))
            {
                HandleD87_PSAValveState(val);
            }
            else if (mem.Equal(DM.D263_PV_PSAO2Level))
            {
                HandleD263_PSAO2Purity(val);
            }
        }

        private void HandleInOutCount(int mem, int val)
        {
            switch ((DM)mem)
            {
                case DM.D32_PV_PCB_IN_CNT1: D0032_PcbIn(0, val); break;
                case DM.D90_PV_PCB_IN_CNT2: D0032_PcbIn(1, val); break;
                case DM.D446_PV_PCB_IN_CNT_3: D0032_PcbIn(2, val); break;
                case DM.D448_PV_PCB_IN_CNT_4: D0032_PcbIn(3, val); break;

                case DM.D33_PV_PCB_OUT_CNT1: D0033_PcbOut(0, val); break;
                case DM.D91_PV_PCB_OUT_CNT2: D0033_PcbOut(1, val); break;
                case DM.D447_PV_PCB_OUT_CNT_3: D0033_PcbOut(2, val); break;
                case DM.D449_PV_PCB_OUT_CNT_4: D0033_PcbOut(3, val); break;
            }
        }

        private void HandleMaintenance(int mem, int val)
        {
            if (mem.Equal(DM.D48_PV_MAINTENANCE_FLAG))
            {
                HandleD48(val);
            }
            else if (mem.Inside((int)DM.D240_10CH_PV_MAINTENANCE_TARGET_TIME, 10))
            {
                HandleD240_CH10_MaintenanceTargetTime(mem, val);
            }
            else if (mem.Inside((int)DM.D250_10CH_SV_MAINTENANCE_SETTING_TIME, 10))
            {
                HandleD259_CH10_MaintenanceSettingTime(mem, val);
            }
        }

        private void HandleD6007_ASE_FwdEquipReady(int val)
        {
            if (PREF.Get().SetN2QuickCharge)
            {
                var isOn = val.IsBitOn(12);
                if (PV.Get.ASE_ForwardEquipReady != isOn)
                {
                    PV.Get.ASE_ForwardEquipReady = isOn;
                    if (isOn)
                    {
                        Notice("The forward equipment has been ready. Auto Run Start.");
                        ChangeReflowMode(REFLOW_MODE.AUTO);
                    }
                }
            }
        }

        private void HandleD0000_CH32(int address, int value) //PV 
        {
            var tmp = Data.Temperature1.Get();
            var idx = getAddressZone(address);

            if (0 <= idx && idx < uiEntireGuages.Count) // 게이지가 있는 존만 반영 (실제로 사용하는 zone)
            {
                var val1 = (int)Data.DecimalPointable.Get().DivideTen(value);
                var val2 = (int)TempOffset.Get.ConvertValueRealToDisplay(idx, val1);

                if (val2 < 0)
                    return;

                if (tmp.PVs[idx] != val2)
                {
                    tmp.PVs[idx] = val2;
                    PV.Get.SetTmp(idx, val2);
                    uiEntireGuages[idx].PV = val2;

                    if (PREF.Get().SetTopTempControlModel && idx < HEAT_NUMBER)
                    {
                        GaugeHeatZone[idx * 2 + 1].PV = val2;
                    }

                    Debugs.Get.MMI.Info($"[TMP_PV {idx:00}] {val2}");
                }
            }
        }

        private void HandleD200_CH32(int address, int value)
        {
            var tmp = Data.Temperature1.Get();
            var add = address - (int)DM.D200_16CH_SV_TMP01;
            var idx = getAddressZone(add);
            if (idx >= 0)
            {
                var val1 = (int)Data.DecimalPointable.Get().DivideTen(value);
                var val2 = (int)TempOffset.Get.ConvertValueRealToDisplay(idx, val1);

                if (SV_TMP[idx] != val2)
                {
                    SV_TMP[idx] = val2;
                    tmp.SVs[idx] = val2;
                    PV.Get.SetTmpSv(idx, val2);
                    uiEntireGuages[idx].SV = val2;

                    if (PREF.Get().SetTopTempControlModel && idx < HEAT_NUMBER)
                    {
                        GaugeHeatZone[idx * 2 + 1].SV = val2;
                    }

                    Debugs.Get.MMI.Info($"[TMP_SV {idx:00}] {val2}");
                }
            }
        }

        private void HandleD234_5CH_SV_SwingTime_BuiltInPSA(int address, int value)
        {
            // 234 ~ 238
            int index = address - (int)DM.D234_5CH_SV_PSASwingTime;

            _D234_PSASwingTimes[index] = value;

            TslPSASwingTime.Text = $"Built-in PSA Swing Time(s): {_D234_PSASwingTimes[0] * 0.1}";
        }

        private void HandleD259_CH10_MaintenanceSettingTime(int address, int value)
        {
            int i = address - (int)DM.D250_10CH_SV_MAINTENANCE_SETTING_TIME;
            if (Maintenance.Get.SettingTimes[i] != value)
            {
                //SvLog?.Info($"D{259 + i} - MaintenanceSettingTime = {Maintenance.Get.SettingTimes[i]} => {value}");
                Maintenance.Get.SettingTimes[i] = value;
            }
        }

        private void HandleD240_CH10_MaintenanceTargetTime(int address, int value)
        {
            int i = address - (int)DM.D240_10CH_PV_MAINTENANCE_TARGET_TIME;
            if (Maintenance.Get.RemainingTimes[i] != value)
            {
                Maintenance.Get.RemainingTimes[i] = value;
            }
        }

        private void UpdateD180_19CH_AlarmLevels1(int address, int value)
        {
            // 180 ~ 198
            var idx = address - (int)DM.D180_19CH_SV_ALARM_LV;
            if (PV.Get.AlarmLevels[idx] != value)
            {
                //SvLog?.Info($"D{180 + idx} - AlarmLevelSetting[{idx}] = {SV.Get.AlarmLevels[idx]} => {value}");
                PV.Get.AlarmLevels[idx] = value;
            }

            Debugs.Get.MMI.Info("[PLC] ReadOnPLC [ALARM_LEVEL_SV] : " + value.ToString());
            SetAlarmLevel(idx, value);
        }

        /// <summary>
        /// lkb 26-09-22
        /// NAMUGA / STD TSM Barcode Control
        ///
        /// D3602 주요 Bit
        /// .00 : STD TSM READY
        /// .01 : Lane1 PWB OK
        /// .02 : Lane1 SCANNER OK
        /// .05 : Lane2 PWB OK
        /// .06 : Lane2 SCANNER OK
        ///
        /// D3602는 PLC와 MMI가 함께 사용하는 Word이므로
        /// PLC Read 값을 PV에 반영하여 상태를 동기화한다.
        /// 이전 Scanner OK Bit가 PV에 남은 상태로
        /// 다른 Lane의 Bit가 함께 Write되는 것을 방지한다.
        /// </summary>
        private void HandleD3602(int value)
        {
            // NAMUGA_TEST_260922
            /*Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss.fff}]" +
                $"[NAMUGA_TEST][MMI][D3602 READ] " +
                $"Value=0x{value:X4}, " +
                $"L1_PWB={value.IsBitOn(1)}, " +
                $"L1_SCAN_OK={value.IsBitOn(2)}, " +
                $"L2_PWB={value.IsBitOn(5)}, " +
                $"L2_SCAN_OK={value.IsBitOn(6)}");*/


            //
            // 현재 PLC의 D3602 실제 값을
            // NAMUGA Barcode 제어용 PV 값에 반영
            //
            PV.Get.D3602 = value;

            //
            // 공통 D Memory에도 동일한 값을 반영하여
            // 프로그램 내부 D Memory 상태와 PLC 상태를 동기화
            //
            PV.Get.DMemory[3602] = value;
        }


        /// <summary>
        /// 261125 lkb 제품배출 허용시간 갱신
        /// </summary>
        private void HandelD3603(int value)
        {
            PV.Get.DMemory[3603] = value;

            if (value < 10 || value > 65530 || value % 10 != 0)
                return;

            int timeout = value / 10;

            PV.Get.D3603 = timeout;
        }

        private void UpdateD0173_7CH_SV_WEEKLY_TIMER_SETTING_TIME(int address, int value)
        {
            var idx = address - (int)DM.D173_7CH_SV_WEEKLY_TIMER_SETTING_TIME;

            if (weekOnTimes[idx] != value)
            {
                //SvLog?.Info($"D{173 + idx} - WeeklyTimerSettingTime = {weekOnTimes[idx]} => {value}");
            }
            weekOnTimes[idx] = value;
        }

        private void HandleD9500_BmsDecimalPointValue(int value)
        {
            bmsDecimalPoint = value;
        }

        private void HandleD1525_BotMotorSenVal(int value)
        {
            UpdateValueOfTopMotorSensors(value);
        }

        private void HandleD1526_TopMotorSenVal(int value)
        {
            UpdateValueOfBotMotorSensors(value);
        }

        private void HandleD1527_CoolingMotorSenVal(int value)
        {
            D1527_UpdateValueOfCoolMotorSensors(value);
            D1527_UpdateUI_FmsCirculatingMotorsError(value);
            D1527_UpdateUiAutoCleaningMotorsError(value);
        }

        private void HandleD1529_FMSMotionStates(int value)
        {
            D1529_UpdateUI_FMSMotionStates(value);
        }

        private void HandleD1006_N2QuickCharge(int value)
        {
            if (D1006Value_QuickCharge != value)
            {
                D1006Value_QuickCharge = value;
                Notice("Quick Charge " + (REF.IsOn(value, REF.B01) ? "Start" : "End"));
            }
        }

        private void HandleD1005_N2InnerPurity(int value)
        {
            //1005 내부순환 2013.07.01 added
            if (D1005N2InnerPurity != value)
            {
                D1005N2InnerPurity = value;
            }
        }

        private void HandleD1300_PcbDropCheckTime(int value)
        {
            if (PV.Get.D1300PcbDropErrorDelayTime != value)
            {
                PV.Get.D1300PcbDropErrorDelayTime = value;
            }
        }

        //private void HandleD239_SV_PSAValveVoltage(int value)
        //{
        //    _D239PSAValveVoltage = value;
        //}

        private void HandleD263_PSAO2Purity(int d263PSAO2Purity)
        {
            // d263 = BCD. 0-1000. 10ppm 단위로 측정.
            var psaO2Purity = d263PSAO2Purity.ToHex().ToInt() * 10;

            if (TslPSAO2Purity != null && TslPSAO2Purity.Visible)
            {
                TslPSAO2Purity.Text = $"Built-in PSA O2 Purity: {psaO2Purity}";
            }

            //_last6Data_O2Ppm_PSA.Add(psaO2Level);

            //if (_last6Data_O2Ppm_PSA.Count == 6)
            //{
            //    _last6Data_O2Ppm_PSA.RemoveAt(0);
            //}

            //_D263_PSAO2LevelAverage = (int)_last6Data_O2Ppm_PSA.Average().Round(2);
        }

        private void HandleD0233_TempErrorLcl(int value)
        {
            if (!PREF.Get().useEachTmpAlarm)
            {
                value = (int)Data.DecimalPointable.Get().DivideTen(value);

                if (_tmpLimits[1] != value)
                {
                    Data.Temperature1.Get().LoError = _tmpLimits[1] = value;

                    int loopEnd = PREF.Get().NumEntireZone;
                    for (int i = 0; i < loopEnd; i++)
                    {
                        uiEntireGuages[i].SetErrorLowerLimit = _tmpLimits[1];

                        if (PREF.Get().SetTopTempControlModel && i < HEAT_NUMBER)
                        {
                            GaugeHeatZone[i * 2 + 1].SetErrorLowerLimit = _tmpLimits[1];
                        }
                    }
                }
            }
        }

        private void HandleD0232_TempErrorUcl(int value)
        {
            if (!PREF.Get().useEachTmpAlarm)
            {
                value = (int)Data.DecimalPointable.Get().DivideTen(value);

                if (_tmpLimits[0] != value)
                {
                    //SvLog?.Info($"D232 - TmpErrUcl = {_tmpLimits[0]} => {value}");

                    Data.Temperature1.Get().UpError = _tmpLimits[0] = value;

                    int loopEnd = PREF.Get().NumEntireZone;
                    for (int i = 0; i < loopEnd; i++)
                    {
                        uiEntireGuages[i].SetErrorUpperLimit = _tmpLimits[0];

                        if (PREF.Get().SetTopTempControlModel && i < HEAT_NUMBER)
                        {
                            GaugeHeatZone[i * 2 + 1].SetErrorUpperLimit = _tmpLimits[0];
                        }
                    }
                }
            }
        }

        private void HandleD171_TempWarningLcl(int value)
        {
            if (!PREF.Get().useEachTmpAlarm)
            {
                value = (int)Data.DecimalPointable.Get().DivideTen(value);

                if (_tmpWarnings[0] != value)
                {
                    //SvLog?.Info($"D171 - TmpWrnLcl = {_tmpWarnings[0]} => {value}");
                }

                Data.Temperature1.Get().LoWarning = this._tmpWarnings[0] = value;

                int loopEnd = PREF.Get().NumEntireZone;

                for (int i = 0; i < loopEnd; i++)
                {
                    uiEntireGuages[i].SetAlarmLowerLimit = this._tmpWarnings[0];
                }

                if (PREF.Get().SetTopTempControlModel)
                {
                    for (int i = 0; i < PREF.Get().SetZoneNo; i++)
                    {
                        GaugeHeatZone[2 * i + 1].SetAlarmLowerLimit = this._tmpWarnings[0];
                    }
                }
            }
        }

        private void HandleD170_TempWarningUcl(int value)
        {
            if (!PREF.Get().useEachTmpAlarm)
            {
                value = (int)Data.DecimalPointable.Get().DivideTen(value);

                if (_tmpWarnings[1] != value)
                {
                    //SvLog?.Info($"D170 - TmpWrnUcl = {_tmpWarnings[1]} => {value}");
                }

                Data.Temperature1.Get().UpWarning = this._tmpWarnings[1] = value;

                int loopEnd = PREF.Get().NumEntireZone;

                for (int i = 0; i < loopEnd; i++)
                {
                    uiEntireGuages[i].SetAlarmUpperLimit = this._tmpWarnings[1];
                }

                if (PREF.Get().SetTopTempControlModel)
                {
                    for (int i = 0; i < PREF.Get().SetZoneNo; i++)
                    {
                        GaugeHeatZone[2 * i + 1].SetAlarmUpperLimit = this._tmpWarnings[1];
                    }
                }
            }
        }

        private void HandleD169_CVS_LL(int value)
        {
            var converted = (float)value / 10f;
            if (PV.Get.CvsLowerLimit != converted)
            {
                //SvLog?.Info($"D169 - CvsLcl = {SV.Get.CVS_LL} => {converted}");
            }
            PV.Get.CvsLowerLimit = ConveyorSpeedLimits[1] = converted;

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                HandleCVS_CheckOutOfRangeAll();
            }
        }

        private void HandleD168_CVS_UL(int value)
        {
            var converted = (float)value / 10f;

            if (PV.Get.CvsUpperLimit != converted)
            {
                //SvLog?.Info($"D168 - CvsUl = {SV.Get.CVS_UL} => {converted}");
            }
            PV.Get.CvsUpperLimit = ConveyorSpeedLimits[0] = converted;

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                HandleCVS_CheckOutOfRangeAll();
            }
        }

        private void HandleCVS_CheckOutOfRangeAll()
        {
            for (int i = 0; i < Main.CVS_NAMES.Length; i++)
            {
                CtrConveyorInfoView?.SetOutOfRange_CVS(i, PV.Get.CVS_IsOutOfRange(i));
            }
        }

        private void HandleD167_BMS_LCL(int value)
        {
            if (PV.Get.BmsLowerLimit != value)
            {
                //SvLog?.Info($"D167 - BmsLcl : {SV.Get.BMS_LL} => {value}");
            }

            PV.Get.BmsLowerLimit = InvertLimits[1] = value;

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                HandleBMS_CheckOutOfRangeAll();
            }
        }

        private void HandleD166_BMS_UCL(int value)
        {
            //166
            if (PV.Get.BmsUpperLimit != value)
            {
                //SvLog?.Info($"D166 - BmsUcl : {SV.Get.BMS_UL} => {value}");
            }

            PV.Get.BmsUpperLimit = InvertLimits[0] = value;

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                HandleBMS_CheckOutOfRangeAll();
            }
        }

        private void HandleBMS_CheckOutOfRangeAll()
        {
            for (int i = 0; i < Main.BMS_NAMES.Length; i++)
            {
                uiInverterMonitor?.SetOutOfRange(i, PV.Get.BMS_IsOutOfRange(i));
            }
        }

        private void HandleD150_AIR_LL(int value)
        {
            AirLimits[1] = PREF.Get().OPT_UseFloatPointForN2 ? PREF2.Get.OPT_UseYokokawaN2Controller ? value : value * 0.1f : value;

            if (PV.Get.AirLowerLimit != AirLimits[1])
            {
                //SvLog?.Info($"D150 - AirLcl = {SV.Get.AIR_LL} => {_n2FluxLimits[1]}");
            }

            PV.Get.AirLowerLimit = AirLimits[1];

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                CtrN2View?.SetOutOfRange(PV.Get.AIR_IsOutOfRange());
            }

            if (uiAirLimitMonitor != null)
            {
                uiAirLimitMonitor.SetLowValue(AirLimits[1].ToString());
            }
        }

        private void HandleD149_AIR_UL(int value)
        {
            AirLimits[0] = PREF.Get().OPT_UseFloatPointForN2 ? PREF2.Get.OPT_UseYokokawaN2Controller ? value : value * 0.1f : value;

            PV.Get.AirUpperLimit = AirLimits[0];

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                CtrN2View?.SetOutOfRange(PV.Get.AIR_IsOutOfRange());
            }

            if (uiAirLimitMonitor != null)
            {
                uiAirLimitMonitor.SetUpperValue(AirLimits[0].ToString());
            }
        }

        private void HandleD172_SV_WEEKLY_TIMER_SWITCH_FLAG(int value)
        {
            // 172
            if (weekDayOn != value)
            {
                //SvLog?.Info($"D172 - WeeklyTimerSwitchFlag = {weekDayOn} => {value}");
                weekDayOn = value;
            }
        }

        private void HandleD292_Smema2(int value)
        {
            if (SMEMA_Block2 != value)
            {
                //SvLog?.Info($"D292 - Smema2 = {SMEMA_Block2} => {value}");
                SMEMA_Block2 = value;
            }
        }

        private void HandleD291_Smema1(int value)
        {
            if (SMEMA_Block1 != value)
            {
                //SvLog?.Info($"D291 - Smema1 = {SMEMA_Block1} => {value}");
                SMEMA_Block1 = value;
            }
        }

        private void HandleD287_AIR_SV(float value)
        {
            if (PREF.Get().OPT_UseFloatPointForN2)
            {
                PV.Get.AirSv = CalcN2ValueForUnit(value * 0.1f);
            }
            else
            {
                PV.Get.AirSv = CalcN2ValueForUnit(value);
            }

            CtrN2View?.SetSettingValue($"{PV.Get.AirSv:0.#}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                CtrN2View?.SetOutOfRange(PV.Get.AIR_IsOutOfRange());
            }

            if (_o2Analyzer != null)
            {
                //26.03.22 lkb log에는 PPM 단위로 통일
                if (PREF.Get().OPT_UseFloatPointForN2)
                {
                    _o2Analyzer.PpmSv = value * 0.1f;
                }
                else
                {
                    _o2Analyzer.PpmSv = value;
                }
            }
        }

        private void HandleD286_PcbStopCheckTime(int value)
        {
            // 286 PCB 정지시간
            if (PV.Get.D286PcbStopErrorCheckTime != value)
            {
                PV.Get.D286PcbStopErrorCheckTime = value;
            }
        }

        private void HandleD261_N2BlockTime(int value)
        {
            var converted = value / 600;
            if (PV.Get.D261N2BlockingTime != converted)
            {
                PV.Get.D261N2BlockingTime = converted;
            }
        }

        private void HandleD260_SmemaDelayTime(int value)
        {
            var converted = value * 0.1m;
            if (PV.Get.D260SmemaInterval != converted)
            {
                //SvLog?.Info($"D260 - SmemaDelayTime = {SV.Get.SmemaInterval} => {converted}");
                PV.Get.D260SmemaInterval = converted;
            }
        }

        private void HandleD159_CVW_UL_LL(int value)
        {
            //159 컨베이어오차허용범위설정
            var mm = value * 0.1m;
            if (PV.Get.D159CvwTolerance != mm)
            {
                //SvLog?.Info($"D159 - CvwTolerance = {SV.Get.CvwTolerance} => {mm}");
                PV.Get.D159CvwTolerance = mm;

                if (PREF2.Get.EnabledDisplayOutOfRange)
                {
                    for (int i = 0; i < Main.CVW_NAMES?.Length; i++)
                    {
                        CtrConveyorInfoView?.SetOutOfRange_CVW(i, PV.Get.CVW_IsOutOfRange(i));
                    }
                }
            }
            if (PREF.Get().IsSingleAcwEnabled && PV.Get.AcwTolerance != (decimal)mm)
            {
                //SvLog?.Info($"D159 - AcwTolerance = {SV.Get.AcwTolerance} => {mm}");
                PV.Get.AcwTolerance = (decimal)mm;

                if (PREF2.Get.EnabledDisplayOutOfRange)
                {
                    for (int i = 0; i < PREF.Get().AcwCnt; i++)
                    {
                        CtrConveyorInfoView?.SetOutOfRange_ACW(i, PV.Get.ACW_IsOutOfRange(i));
                    }
                }
            }
        }

        private void HandleD158_CvwOffset(int value)
        {
            var hex = value.ToHex();
            var val = hex.HexToInt16();

            var mm = val * 0.1f;

            if (PV.Get.CvwOffset != (decimal)mm)
            {
                PV.Get.CvwOffset = (decimal)mm;
            }
            if (PREF.Get().IsSingleAcwEnabled && PV.Get.AcwOffset != (decimal)mm)
            {
                PV.Get.AcwOffset = (decimal)mm;
            }
        }

        private void HandleD157(int value)
        {
            if (_heaterStopTimeAfterTmpErr != value)
            {
                _heaterStopTimeAfterTmpErr = value;
            }
        }

        private void HandleD156(int value)
        {
            if (_heaterStopTimeAfterPcbDrop != value)
            {
                //SvLog?.Info($"D156 - HeaterStopTimeAfterPcbDrop = {_heaterStopTimeAfterPcbDrop} => {value}");
            }
            if (_heaterStopTimeAfterPcbDrop != value)
            {
                _heaterStopTimeAfterPcbDrop = value;
                PV.Get.HeaterStopTimeWhenPcbDrop = value;
            }
        }

        private void HandleD153_ConveyorLength(int value)
        {
            if (_conveyorLength != value)
            {
                //SvLog?.Info($"D153 - ConveyorLength = {_conveyorLength} => {value}");
            }

            if (_conveyorLength != value)
            {
                _conveyorLength = value;
                for (int i = 0; i < uiPcbMotionView?.Length; i++)
                {
                    uiPcbMotionView[i].ConveyorLength = value;
                }
                PREF2.Get.ConveyorLength = value;
                PREF2.Set();
                ResizeMainForm(false);
            }
        }

        private void HandleD152_SV_OIL_SUPPLY_TIME(int value)
        {
            // 152 오일 주입시간
            if (LubricationSettingTime != value)
            {
                //SvLog?.Info($"D152 - LubricationSettingTime = {LubricationSettingTime} => {value}");
                LubricationSettingTime = value;
            }
        }

        private void HandleD272_BmsSv5(int value)
        {
            var converted = ConvertBmsUnit(value);
            if (PV.Get.BmsSv[4] != converted)
            {
                //SvLog?.Info($"BMS[4] = {SV.Get.BMS[4]} => {converted}");
            }

            PV.Get.SetBmsSv(4, converted);
            uiInverterMonitor?.SetSV(4, $"{PV.Get.BmsSv[4]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                uiInverterMonitor?.SetOutOfRange(4, PV.Get.BMS_IsOutOfRange(4));
            }
        }

        private void HandleD270_BmsSv4(int value)
        {
            var converted = ConvertBmsUnit(value);
            if (PV.Get.BmsSv[3] != converted)
            {
                //SvLog?.Info($"BMS[3] = {SV.Get.BMS[3]} => {converted}");
            }

            PV.Get.SetBmsSv(3, converted);
            uiInverterMonitor?.SetSV(3, $"{PV.Get.BmsSv[3]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                uiInverterMonitor?.SetOutOfRange(3, PV.Get.BMS_IsOutOfRange(3));
            }
        }

        private void HandleD268_BmsSv3(int value)
        {
            var converted = ConvertBmsUnit(value);
            if (PV.Get.BmsSv[2] != converted)
            {
                //SvLog?.Info($"BMS[2] = {SV.Get.BMS[2]} => {converted}");
            }

            PV.Get.SetBmsSv(2, converted);
            uiInverterMonitor?.SetSV(2, $"{PV.Get.BmsSv[2]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                uiInverterMonitor?.SetOutOfRange(2, PV.Get.BMS_IsOutOfRange(2));
            }
        }

        private void HandleD266_BmsSv2(int value)
        {
            var converted = ConvertBmsUnit(value);
            if (PV.Get.BmsSv[1] != converted)
            {
                //SvLog?.Info($"BMS[1] = {SV.Get.BMS[1]} => {converted}");
            }

            PV.Get.SetBmsSv(1, converted);

            uiInverterMonitor?.SetSV(1, $"{PV.Get.BmsSv[1]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                uiInverterMonitor?.SetOutOfRange(1, PV.Get.BMS_IsOutOfRange(1));
            }
        }

        private void HandleD264_BmsSv1(int value)
        {
            var converted = ConvertBmsUnit(value);
            if (PV.Get.BmsSv[0] != converted)
            {
                //SvLog?.Info($"BMS[0] = {SV.Get.BMS[0]} => {converted}");
            }

            PV.Get.SetBmsSv(0, converted);

            uiInverterMonitor?.SetSV(0, $"{PV.Get.BmsSv[0]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                uiInverterMonitor?.SetOutOfRange(0, PV.Get.BMS_IsOutOfRange(0));
            }
        }

        private void HandleD284_CvsSv1(int value)
        {
            PV.Get.CvsSvMmPerMin[0] = value;

            var converted = (float)ConvertCvsFromMilimeter(value);

            if (PV.Get.CvsSvConverted[0] != converted)
            {
                //SvLog?.Info($"D284 - CvsSv1 = {SV.Get.CVW[0]} => {converted}");
            }

            PV.Get.SetCvsSv(0, converted);

            CtrConveyorInfoView?.CVS_UpdateSV(0, $"{PV.Get.CvsSvConverted[0]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                CtrConveyorInfoView?.SetOutOfRange_CVS(0, PV.Get.CVS_IsOutOfRange(0));
            }
        }

        private void HandleD285_CvsSv2(int value)
        {
            PV.Get.CvsSvMmPerMin[1] = value;

            var converted = (float)ConvertCvsFromMilimeter(value);

            if (PV.Get.CvsSvConverted[1] != converted)
            {
                //SvLog?.Info($"D285 - CvsSv2 = {SV.Get.CVS[1]} => {converted}");
            }

            PV.Get.SetCvsSv(1, converted);
            CtrConveyorInfoView?.CVS_UpdateSV(1, $"{PV.Get.CvsSvConverted[1]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                CtrConveyorInfoView?.SetOutOfRange_CVS(1, PV.Get.CVS_IsOutOfRange(1));
            }
        }

        private void HandleD282_CvwSV1(int value)
        {
            var converted = value * 0.1m;

            /* bool tempIsDifferent = false;
             if (PV.Get.CvwSvs[0] != converted)
             {
                 tempIsDifferent = true;
             }*/

            PV.Get.SetCvwSv(0, converted);
            CtrConveyorInfoView?.CVW_UpdateSV(0, $"{PV.Get.CvwSvs[0]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                CtrConveyorInfoView?.SetOutOfRange_CVW(0, PV.Get.CVW_IsOutOfRange(0));
            }
            //if (PREF2.Get.UseEunilInterface && tempIsDifferent)
            if (PREF2.Get.UseEunilInterface)
            {
                WriteD1258_04_Error(false);
            }
        }

        private void HandleD283_CvwSv2(int value)
        {
            var converted = value * 0.1m;

            if (PV.Get.CvwSvs[1] != converted)
            {
                //SvLog?.Info($"D283 - Cvw[1] = {SV.Get.CVW[1]} => {converted}");
            }

            PV.Get.SetCvwSv(1, converted);
            CtrConveyorInfoView?.CVW_UpdateSV(1, $"{PV.Get.CvwSvs[1]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                CtrConveyorInfoView?.SetOutOfRange_CVW(1, PV.Get.CVW_IsOutOfRange(1));
            }
        }

        private void HandleD87_PSAValveState(int d87)
        {
            NotifyPSAValveState(d87);

            TslPSASwingTime.Text = $"Built-in PSA Swing Time(s): {_D234_PSASwingTimes[0] * 0.1}";

            #region PSA Auto Tuning.
            //if (IsPSAEnabled() &&
            //    PREF.Get().UsePSASettings &&
            //    TsbPSAAutoTuning.Text == Langs.USE_AUTO_PSA)
            //{
            //    #region PSA Auto Tuning.
            //    var i = PREF.Get().PSASettingIndex;
            //    var settings = PREF.Get().PSASettings;

            //    if (0 <= i && i < settings.Length)
            //    {
            //        if (_X612_D87_12_Valve1Opened_BuiltInPSA != d87.IsBitOn(12))
            //        {
            //            _X612_D87_12_Valve1Opened_BuiltInPSA = d87.IsBitOn(12); // Valve 1,2

            //            if (!_X612_D87_12_Valve1Opened_BuiltInPSA)
            //            {
            //                _X612_D87_12_Valve1Closed_BuiltInPSA = true;
            //                _PSASwingCycleCount++;
            //            }
            //        }

            //        if (_X614_D87_14_Valve3Opened_BuiltInPSA != d87.IsBitOn(14))
            //        {
            //            _X614_D87_14_Valve3Opened_BuiltInPSA = d87.IsBitOn(14); // Valve 3,4

            //            if (!_X614_D87_14_Valve3Opened_BuiltInPSA && _X612_D87_12_Valve1Closed_BuiltInPSA)
            //            {
            //                _X612_D87_12_Valve1Closed_BuiltInPSA = false;

            //                if (_PSASwingCycleCount > 0)
            //                {
            //                    _PSASwingCycleCount++;

            //                    if ((_PSASwingCycleCount * 0.5) % settings[i].CycleTime == 0)
            //                    {
            //                        var swingTime = _d234_5Ch_PSASwingTimes[0] * 0.1;
            //                        var isSwingTimeChanged = false;

            //                        if (settings[i].O2Level < _D263_PSAO2LevelAverage)
            //                        {
            //                            swingTime--;
            //                            isSwingTimeChanged = true;
            //                        }
            //                        else
            //                        {
            //                            swingTime++;
            //                            isSwingTimeChanged = true;
            //                        }

            //                        if (isSwingTimeChanged &&
            //                            65 <= swingTime && swingTime <= 240)
            //                        {
            //                            if (_d234_5Ch_PSASwingTimes[0] * 0.1 != swingTime)
            //                            {
            //                                var ventTime = swingTime
            //                                             - _d234_5Ch_PSASwingTimes[2] * 0.1
            //                                             - _d234_5Ch_PSASwingTimes[3] * 0.1
            //                                             - _d234_5Ch_PSASwingTimes[4] * 0.1;

            //                                if (ventTime < 0) ventTime = 0;

            //                                var d234_5Ch = "";

            //                                d234_5Ch += (swingTime * 10).ToHex();
            //                                d234_5Ch += (ventTime * 10).ToHex();
            //                                d234_5Ch += _d234_5Ch_PSASwingTimes[2].ToHex();
            //                                d234_5Ch += _d234_5Ch_PSASwingTimes[3].ToHex();
            //                                d234_5Ch += _d234_5Ch_PSASwingTimes[4].ToHex();

            //                                _plcPort.Write((int)DM.D234_5CH_SV_PSA_SWING_TIME, d234_5Ch);
            //                            }
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //    #endregion

            //    TslPSASwingTime.Text = $"{_D234_PSASwingTimes[0] * 0.1} ({_PSASwingCycleCount * 0.5})";

            //    NotifyPSASwingCycleCount(0);
            //} 
            #endregion
        }

        private void HandleD49(int value)
        {
            if (uiWorkingTimeMonitor != null)
            {
                uiWorkingTimeMonitor.SetTotalTime(value.ToString());
            }
            else if (uiConsumptionMonitor != null)
            {
                uiConsumptionMonitor.SetTotalTime(value.ToString());
            }
        }

        private void HandleD48(int value)
        {
            if (_D48_MaintenanceSwitch != value)
            {
                //SvLog?.Info($"D48 - MaintenanceSwitch = {_D48_MaintenanceSwitch} => {value}");
            }
            if (value != _D48_MaintenanceSwitch)
            {
                _D48_MaintenanceSwitch = value;
                HandleD48_MaintenanceSwitch();
            }
        }

        private void HandleD43_Alarm1(int value)
        {
            _D43_AlarmOutput = value;
            //UpdateAlarmState();

            var address = 43;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | 비상정지 에러");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | CV 속도 제한 초과");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | CV 폭 제한 초과");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | 안티 폭 제한 초과");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | 장비 과부하");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | PCB 낙하");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | PCB 정지");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | 온도 상한 에러");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | 온도 하한 에러");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | 온도 센서 에러");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | 고온 에러");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | 인버터 과부하 에러 (X011)");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | 커버 열림");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | 기판 낙하 타임 오버");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | 온도 상한 타임 오버");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD44_Alarm2(int value)
        {
            _D44_AlarmOutput = value;
            //UpdateAlarmState();

            var address = 44;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | N2 Pressure Error, 질소 압력 에러");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | Air Pressure Error, 에어 압력 에러");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | PPM Error");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | Safty Controller Error (CHANGED)");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | Exhaust Error");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | RPPM spec out");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | conveyor width Tolerance Over");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | rs485c error");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | Inverter Operation Error (Upper and Lower Limit)");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | rtpm spec out");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | n2 flowrate error");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | temperature upper warning");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | temperature lower warning");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | Chain Oil Lower Limit Error");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | black out");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | Chiller Error");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD1205_Alarm3(int value)
        {
            //UpdateAlarmState();

            var address = 1205;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | [SSMD] No PGM exists ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | [SSMD] ADC Host Error ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | Anti-conveyor Width Tolerance Error ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | Anti-conveyor Width Error ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | Suction SV & PV Error ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | [RPMS] COM Error");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | [RPMS] RPM Error");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | MES 미응답 에러 플래그, [SSMD] MES 통신 두절");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | [SK] 1L Barcode Error ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | [SK] 2L Barcode Error ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | [SK] 3L Barcode Error ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | [SK] 4L Barcode Error ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | [SK] 1L Scanner Error ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | [SK] 2L Scanner Error ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | [SK] 3L Scanner Error ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | [SK] 4L Scanner Error ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD1258_Alarm4(int value)
        {
            UpdateAlarmState();

            var address = 1258;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();
                //    "",
                //    "",
                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | 도어 쿨링 팬 오류 (X312) ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | 도어 오픈 에러 (X313)    ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | 온도 안정화 타임아웃 (MMI)");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | [X1106_X1107 (TRN3A124S)] 입출구 배기 모터 동작 에러");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | [X1006(삼성전자 무선/삼성전자VD)] HEATER 과전류 (OCR) 알람");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | [X100] 변압기 과열 에러");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | [X315 (삼성전자 무선)] UISYS Error");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | [X1200] 핸드 벨브 압력 에러");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | 파멕스 쿨링 버퍼 통신 에러");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | 통신 에러 : PLC 2");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | 통신 에러 : 배기 덕트 제어 용 스텝 모터");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | MES Alarm Occurred");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | SMC Flow Rate Error");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | 질소 유량계 에러");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | 레귤레이터 압력 에러");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | 배기 덕트 압력 에러");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD1280_Alarm5(int value)
        {
            UpdateAlarmState();

            var address = 1280;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | 과열 알람(X800, X801)");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD42(int value)
        {
            if (_d42 != value)
            {
                var d42 = Enumerable.Range(0, 16).Select((x) => value.IsBitOn(x)).ToArray();
                if (PV.Get.D42Readonly[0] != d42[0])
                {
                    //PVLog?.Info($"D42.00 - HeaterStopWhenPcbDrop = {PV.Get.D42[0]} => {d42[0]}");
                    PV.Get.D42Readonly[0] = d42[0];
                }
                if (PV.Get.D42Readonly[1] != d42[1])
                {
                    //PVLog?.Info($"D42.01 - HeaterStopWhenHighTemp = {PV.Get.D42[1]} => {d42[1]}");
                    PV.Get.D42Readonly[1] = d42[1];
                }
                if (PV.Get.D42Readonly[2] != d42[2])
                {
                    //PVLog?.Info($"D42.02 - CvwBuzzerUsed = {PV.Get.D42[2]} => {d42[2]}");
                    PV.Get.D42Readonly[2] = d42[2];
                }
                if (PV.Get.D42Readonly[3] != d42[3])
                {
                    //PVLog?.Info($"D42.03 - CoverBuzzerUsed = {PV.Get.D42[3]} => {d42[3]}");
                    PV.Get.D42Readonly[3] = d42[3];
                }
                if (PV.Get.D42Readonly[4] != d42[4])
                {
                    //PVLog?.Info($"D42.04 - EmbededPsaUsed = {PV.Get.D42[4]} => {d42[4]}");
                    PV.Get.D42Readonly[4] = d42[4];
                }
                if (PV.Get.D42Readonly[5] != d42[5])
                {
                    //PVLog?.Info($"D42.05 - StepRunUsed = {PV.Get.D42[5]} => {d42[5]}");
                    PV.Get.D42Readonly[5] = d42[5];
                }

                _d42 = value;
                //SetAutoPSA();
            }
            var address = 42;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | Pcb Drop Time Heater Stop Enabled (기판낙하 히터정지 시간 사용 0:Enabled, 1:Disabled)  ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | Temp Limit Time Header Stop Enabled (온도에러 히터정지 시간 사용 0:Enabled, 1:Disabled)");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | Cvw Buzzer Enabled                                                                ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | Cover Buzzer Enabled                                                              ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | Embeded PSA Enabled                                                               ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | Partial Run Enabled                                                               ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD41(int value)
        {
            UpdateTemperatureLimitAlarmSuppression(value.IsBitOn(13));

            if (D41_Switch != value)
            {
                D41_Switch = value;

                //PV.Get.IsGreen = IsReadyOn;
                PV.Get.IsReflowStandby = value.IsBitOn(8);// REF.IsOn(D41_Switch, REF.B08); //IsReadyOn;

                uiMainTop_Btn_WeeklyTimer.Visible = IsWeeklyTimerOn;

                HandleTempStandby();
                HandleState_TCCalibrating();
                HandleState_N2Calibrating();
                HandleState_OilSupply();
                SECSGEM_SetState();
                HandleD41_08_ReflowStandby();

                UpdateUI_TCStabilizing();
                UpdateUI_N2Stabilizing();

                HanwhaTechwin_EqStateStateChanged?.Invoke(null, PV.Get.IsReflowStandby ? (int)EQSTATUS.RUN : (int)EQSTATUS.STOP);
            }

            var address = 41;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | 위크 타임 스위치");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | 위클리 타이머");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | PLC 인사이드");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | 안티 컨베이어 자동 조절 원점 센서 상태");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | 현재 온도 오토 튜닝");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | 현재 산소 제어 오토 튜닝");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | 산소 범위");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | 급유");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | 장비 안정화 상태");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | 상부 온도 알람 발생");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | 하부 온도 알람 발생");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | 질소 안정화 상태 FLAG (사용 계획중)");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | 라디에이터 세정 시작 FLAG (현재 미사용)");
                if (preBit[13] != curBit[13])
                {
                    if (curBit[13])
                    {
                        StopTemperatureStabilizationDelayCheckTimer();
                    }
                    Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | 온도 안정화 FLAG");
                }
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | 유지보수 메시지1");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | 유지보수 메시지2");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD41_08_ReflowStandby()
        {
            if (!_isAlarmed)
            {
                Debugs.Get.MMI.Info("[PLC] get the alarm state.");
                bool newStandby = REF.IsOn(D41_Switch, REF.B08);
                Subject.GetInstance().SetState(newStandby);
            }
        }

        private void HandleTempStandby()
        {
            bool tempOK = PV.Get.IsTempStabilized;
            if (uiEntireGuages != null)
            {
                for (int i = 0; i < uiEntireGuages.Count; i++)
                {
                    uiEntireGuages[i].SetTempOK = tempOK;
                    if (PREF.Get().SetTopTempControlModel && i < HEAT_NUMBER)
                    {
                        GaugeHeatZone[i * 2 + 1].SetTempOK = tempOK;
                    }
                    if (tempOK && (_runState == RUN_CLEAN || _runState == RUN_AUTO))
                    {
                        uiEntireGuages[i].ChangeColor(true);
                        if (PREF.Get().SetTopTempControlModel && i < HEAT_NUMBER)
                        {
                            GaugeHeatZone[i * 2 + 1].ChangeColor(true);
                        }
                    }
                }
            }
            UpdateTempStateDisplay();
        }

        private void HandleState_TCCalibrating()
        {
            if (PV.Get.IsTCCalibrating != IsTempCalibrationOn)
            {
                PV.Get.IsTCCalibrating = IsTempCalibrationOn;

                FrmAdvancedSettingDialog_UpdateUI();

                if (PV.Get.IsTCCalibrating)
                {
                    ShouldTcCalibrationStop = false;
                    Notice(Langs.MESSAGE_START_TEMPERATURE_CALIBRATION);
                }
                else
                {
                    Notice(ShouldTcCalibrationStop ? Langs.MESSAGE_STOP_TEMPERATURE_CALIBRATION : Langs.MESSAGE_COMPLETE_TEMPERATURE_CALIBRATION);
                }
            }
        }

        private void HandleState_N2Calibrating()
        {
            if (PV.Get.IsN2Calibrating != IsN2CalibrationOn)
            {
                PV.Get.IsN2Calibrating = IsN2CalibrationOn;
                uiMainTop_Btn_O2Control.Visible = IsN2CalibrationOn;

                FrmAdvancedSettingDialog_UpdateUI();

                if (PV.Get.IsN2Calibrating)
                {
                    ShouldNcCalibrationStop = false;
                    Notice(Langs.MESSAGE_START_N2_CALIBRATION);
                }
                else
                {
                    Notice(ShouldNcCalibrationStop ? Langs.MESSAGE_STOP_N2_CALIBRATION : Langs.MESSAGE_COMPLETE_N2_CALIBRATION);
                }
            }
        }

        // 261111 lkb 오일 자동급유 적용
        // 급유 주기 도달 시 자동 급유 옵션에 따라 기존 안내 팝업 또는 자동 급유를 실행한다.
        private void HandleState_OilSupply()
        {
            if (!IsLubricationOn)
                return;

            bool isConveyorRunning = REF.IsOn(D36_Switch, REF.B12); // 컨베이어 운전 상태 확인

            if (PREF2.Get.UseAutoOilLubricattion && isConveyorRunning)
            {
                // 자동 급유 옵션 ON: 작업자 확인 팝업 없이 급유 시작
                StartAutoOilLubrication();
            }
            else
            {
                // 자동 급유 옵션 OFF: 기존 작업자 확인 팝업 유지
                uiLubricationDialog_Show(true);
            }
        }

        private void HandleD40(int value)
        {
            if (PV.Get.D40_Switch != value)
            {
                PV.Get.D40_Switch = value; //D40_Switch = value;

                PV.Get.IsTCCalibStart = value.IsBitOn(0);
                PV.Get.IsTCCalibStop = value.IsBitOn(1);
                PV.Get.IsN2CalibStart = value.IsBitOn(2);
                PV.Get.IsN2CalibStop = value.IsBitOn(3);

                FrmAdvancedSettingDialog_UpdateUI();

                if (PREF.Get().IsDualAcwEnabled)
                {
                    var acwActivated1 = value.IsBitOn(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                    var acwActivated2 = value.IsBitOn(REF.D40.B09_ACW2_ACTIVATE_SWITCH);

                    CtrConveyorInfoView?.ACW_UpdateState(0, acwActivated1);
                    CtrConveyorInfoView?.ACW_UpdateState(1, acwActivated2);

                    if (acwActivated1.IsDiff(ref IsAcw1Noticed))
                    {
                        if (acwActivated1) Notice(Langs.MESSAGE_ANTI_CONVEYOR_1_WIDTH_CHANGE);
                        else Notice(Langs.MESSAGE_ANTI_CONVEYOR_1_WIDTH_WAS_A_COMPLETE_CHANGE);
                    }
                    if (acwActivated2.IsDiff(ref IsAcw2Noticed))
                    {
                        if (acwActivated2) Notice(Langs.MESSAGE_ANTI_CONVEYOR_2_WIDTH_CHANGE);
                        else Notice(Langs.MESSAGE_ANTI_CONVEYOR_2_WIDTH_WAS_A_COMPLETE_CHANGE);
                    }
                }
            }
            var address = 40;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | TC CALIBRATION AUTO RUN  ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | TC CALIBRATION AUTO STOP ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | O2 CALIBRATION AUTO RUN  ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | O2 CALIBRATION AUTO STOP ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | (TOGGLE) LUBRICATION RUN ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | (TOGGLE) LUBRICATION STOP");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | ACW 1 ACTIVATE SWITCH");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | ACW 2 ACTIVATE SWITCH");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD39(int value)
        {
            if (!d39changed.IsBitOn(0) && value.IsBitOn(0))
            {
                SuppressTemperatureLimitAlarmsUntilRestabilized("온도 설정 변경");
            }

            if (d39changed != value)
            {
                d39changed = value;

                var d39 = value.IntToBitArray();

                bool oldn2 = IsN2();
                bool currentn2 = d39[9];
                bool oldppm = IsPPM();
                bool currentppm = d39[11];

                PV.Get.D39Readonly = d39;

                PV.Get.AirMode = PV.Get.D39Readonly[9] ? "N2" : "O2";
                PV.Get.AirUnit = PV.Get.D39Readonly[11] ? "PPM" : "%";
                PV.Get.SubFanTurnOff = PV.Get.D39Readonly[12];

                bool isCvw1Operating = PV.Get.D39Readonly[4];
                bool isCvw2Operating = PV.Get.D39Readonly[6];

                if (PREF2.Get.IsCvw1Enabled && _IsMessageNotifieds[5] != isCvw1Operating)
                {
                    if (isCvw1Operating)
                        Notice(Langs.MESSAGE_CONVEYOR_1_WIDTH_CHANGE);
                    else
                        Notice(Langs.MESSAGE_CONVEYOR_1_WIDTH_WAS_A_COMPLETE_CHANGE);

                    CtrConveyorInfoView?.CVW_UpdateState(0, isCvw1Operating);
                    _IsMessageNotifieds[5] = isCvw1Operating;
                }

                if (PREF2.Get.IsCvw2Enabled && _IsMessageNotifieds[6] != isCvw2Operating)
                {
                    if (isCvw2Operating)
                        Notice(Langs.MESSAGE_CONVEYOR_2_WIDTH_CHANGE);
                    else
                        Notice(Langs.MESSAGE_CONVEYOR_2_WIDTH_WAS_A_COMPLETE_CHANGE);

                    CtrConveyorInfoView?.CVW_UpdateState(1, isCvw2Operating);
                    _IsMessageNotifieds[6] = isCvw2Operating;
                }

                if (PREF2.Get.IsCvw1Enabled && PREF.Get().IsSingleAcwEnabled)
                {
                    var isAcw1Operating = PV.Get.D39Readonly[6];

                    CtrConveyorInfoView?.ACW_UpdateState(0, isAcw1Operating);

                    if (isAcw1Operating.IsDiff(ref IsAcw1Noticed))
                    {
                        if (isAcw1Operating)
                            Notice(Langs.MESSAGE_ANTI_CONVEYOR_1_WIDTH_CHANGE);
                        else
                            Notice(Langs.MESSAGE_ANTI_CONVEYOR_1_WIDTH_WAS_A_COMPLETE_CHANGE);
                    }
                }


                SetOvenFlag(oldppm != currentppm);

                //SetAutoPSA();
            }

            var address = 39;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | 온도 설정값 변경             ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | 알람 변경                   ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | 인버터 설정값 변경            ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | 산소 설정값 변경             ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | 컨베이어1 폭 설정값 변경       ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | 안티 위치 설정값 변경         ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | 컨베이어2 폭 설정값 변경       ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | NA                         ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | 질소 퀵 차지 변경 시작        ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | 질소 에어 모드               ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | 질소 % 단위 표시             ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | 질소 PPM 단위 표시           ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | 1st Cool Motor Turn Off.   ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | 모니터 PCB 영상 리셋         ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | NA, 프로파일 알람            ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | NA, 프로파일 에러            ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD37_HEATER_RUN_FLAG1(int value)
        {
            if (D37_Switch != value)
            {
                D37_Switch = value;

                if ((D37_Switch > 0) != IsHeaterRun)
                {
                    IsHeaterRun = D37_Switch > 0;
                    btnTempState.Visible = IsHeaterRun;
                }

                for (int i = 0; i < uiEntireGuages.Count; i++)
                {
                    int vv = GetIdx_ZoneAdr(i);
                    if (vv < 16)
                    {
                        //int v = TEMPS_INDEX_VALUES[vv];
                        var willRun = value.IsBitOn(vv);
                        if (uiEntireGuages[i].SensorExists)
                        {
                            uiEntireGuages[i].SetHeating = willRun; //( value & v ) == v;
                            if (PREF.Get().SetTopTempControlModel && i < HEAT_NUMBER)
                            {
                                GaugeHeatZone[i * 2 + 1].SetHeating = willRun; //( value & v ) == v;
                            }
                        }
                    }
                }
            }
            var address = 37;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | HEATER 01");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | HEATER 02");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | HEATER 03");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | HEATER 04");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | HEATER 05");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | HEATER 06");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | HEATER 07");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | HEATER 08");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | HEATER 09");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | HEATER 10");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | HEATER 11");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | HEATER 12");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | HEATER 13");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | HEATER 14");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | HEATER 15");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | HEATER 16");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD38_HEATER_RUN_FLAG2(int value)
        {
            if (D38_Switch != value)
            {
                D38_Switch = value;
                if ((D38_Switch > 0) != IsHeaterRun)
                {
                    IsHeaterRun = D38_Switch > 0;
                    btnTempState.Visible = IsHeaterRun;
                }
                for (int i = 0; i < uiEntireGuages.Count; i++)
                {
                    int vv = GetIdx_ZoneAdr(i);
                    if (vv >= 16)
                    {
                        //int v = TEMPS_INDEX_VALUES[vv];
                        var willRun = value.IsBitOn(vv - 16);
                        if (uiEntireGuages[i].SensorExists)
                        {
                            uiEntireGuages[i].SetHeating = willRun; // ( value & v ) == v;
                            if (PREF.Get().SetTopTempControlModel && i < HEAT_NUMBER)
                            {
                                GaugeHeatZone[i * 2 + 1].SetHeating = willRun;//( value & v ) == v;
                            }
                        }
                    }
                }
            }
            var address = 38;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | HEATER 17");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | HEATER 18");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | HEATER 19");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | HEATER 20");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | HEATER 21");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | HEATER 22");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | HEATER 23");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | HEATER 24");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | HEATER 25");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | HEATER 26");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | HEATER 27");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | HEATER 28");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | HEATER 29");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | HEATER 30");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | HEATER 31");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | HEATER 32");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD36(int value)
        {
            if (D36_Switch != value)
            {
                D36_Switch = value;
                if (CtrConveyorInfoView != null)
                {
                    CtrConveyorInfoView.CVS_UpdateState(0, REF.IsOn(D36_Switch, REF.B12));
                    CtrConveyorInfoView.CVS_UpdateState(1, REF.IsOn(D36_Switch, REF.B14));
                }
                if (uiInverterMonitor != null)
                {
                    uiInverterMonitor.SetRun(0, REF.IsOn(D36_Switch, REF.B00));
                    uiInverterMonitor.SetRun(1, REF.IsOn(D36_Switch, REF.B01));
                    uiInverterMonitor.SetRun(2, REF.IsOn(D36_Switch, REF.B02));
                    uiInverterMonitor.SetRun(3, REF.IsOn(D36_Switch, REF.B03));
                    uiInverterMonitor.SetRun(4, REF.IsOn(D36_Switch, REF.B04));

                    RPMS_D36();
                }
                if (CtrN2View != null)
                {
                    CtrN2View.SetRun(REF.IsOn(D36_Switch, REF.B13));
                }
            }
            var address = 36;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | BMS 1 POWER SWITCH");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | BMS 2 POWER SWITCH");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | BMS 3 POWER SWITCH");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | BMS 4 POWER SWITCH");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | BMS 5 POWER SWITCH");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} |                   ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} |                   ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} |                   ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} |                   ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} |                   ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} |                   ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} |                   ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | CVS 1 POWER SWITCH");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | AIR   POWER SWITCH");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | CVS 2 POWER SWITCH");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} |                   ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD35(int value)
        {
            //RunFlag -> 35 (자동, 수동, 정지, 자동정지, PSA 등)
            if (_isBypassChanging || _d35 != value)
            {
                _isN2StopManualModeByPLC = false;

                if (PV.Get.D261N2BlockingTime > 0 && !_isManualRunChanging && _runState == RUN_AUTO && (value & 0x000f) == RUN_MANUAL && PV.Get.IsTempStabilized)
                {
                    _isModeChanging = true;
                    _isN2StopManualModeByPLC = true;

                    Notice(Langs.MESSAGE_PCB_WAS_NOT_DETECTED_N2_IS_BLOCKED);
                }
                else
                {
                    _isModeChanging = _runState != RUN_CLEAN;
                }

                UpdateRunStateDisplay(value & 0x000f);

                var errorClearText = REF.IsOn(value, REF.B08) ? "R" : "";

                if (!uiMainBot_Btn_ResetAlarm.Text.Equals(errorClearText))
                {
                    Debugs.Get.MMI.Info("**************RESET : " + (errorClearText.Equals("R") ? "ON" : "OFF"));
                    uiMainBot_Btn_ResetAlarm.Text = errorClearText;
                }

                if (_IsSendCloseAction && _plcPort.SettingOK && !REF.IsOn(value, REF.B10))
                {
                    // Power가 Off 되었을 때
                    if (_shouldShutdownPC)
                    {
                        ShutdownPC();
                    }
                    //PREF.Set(); // remove. 190326. kmh.
                    this.Close();
                }

                _d35 = value;

                //SetAutoPSA();

                NotifyState_Buzzer(REF.IsOn(value, REF.B09));
            }

            var address = 35;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"W{address}.00 | {(curBit[00] ? "O" : "X")} | 자동 운전");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"W{address}.01 | {(curBit[01] ? "O" : "X")} | 자동 정지");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"W{address}.02 | {(curBit[02] ? "O" : "X")} | 수동");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"W{address}.03 | {(curBit[03] ? "O" : "X")} | 정지");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"W{address}.04 | {(curBit[04] ? "O" : "X")} | 바이패스");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"W{address}.05 | {(curBit[05] ? "O" : "X")} | ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"W{address}.06 | {(curBit[06] ? "O" : "X")} | ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"W{address}.07 | {(curBit[07] ? "O" : "X")} | ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"W{address}.08 | {(curBit[08] ? "O" : "X")} | 알람 리셋");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"W{address}.09 | {(curBit[09] ? "O" : "X")} | 부저 ON/OFF");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"W{address}.10 | {(curBit[10] ? "O" : "X")} | PSA ON/OFF");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"W{address}.11 | {(curBit[11] ? "O" : "X")} | PSA VALVE TEST");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"W{address}.12 | {(curBit[12] ? "O" : "X")} | ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"W{address}.13 | {(curBit[13] ? "O" : "X")} | ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"W{address}.14 | {(curBit[14] ? "O" : "X")} | ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"W{address}.15 | {(curBit[15] ? "O" : "X")} | ");

                PV.Get.DMemory[address] = value;
            }
        }

        private void HandleD34_AIR_PV(float value)
        {
            if (CtrN2View == null)
                return;

            if (PREF.Get().OPT_UseFloatPointForN2)
            {
                PV.Get.AirPv = (float)Math.Round(CalcN2ValueForUnit(value * 0.1f), 1);

                ///26.03.22 lkb 산소분석기 로그/ 발란싱모드가 아닐때 reflowPV 값 저장
                if (uiStepOperationDialog == null)
                    O2Analyzer.UpdateRealTimeLogRow(reflowPpmPv: (value * 0.1f).ToString());
            }
            else
            {
                PV.Get.AirPv = (float)Math.Round(CalcN2ValueForUnit(value), 1);

                ///26.03.22 lkb 산소분석기 로그/ 발란싱모드가 아닐때 reflowPV 값 저장
                if (uiStepOperationDialog == null)
                    O2Analyzer.UpdateRealTimeLogRow(reflowPpmPv: value.ToString());
            }

            broadcastSocket?.BroadcastN2PV(PV.Get.AirPv);
            CtrN2View?.SetValue($"{PV.Get.AirPv:0.#}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                var outOfRange = PV.Get.AIR_IsOutOfRange();
                CtrN2View?.SetOutOfRange(outOfRange);
            }

            // Operate N2 quick charge
            OperateQuickCharge();

            if (gem?.m_bConnected ?? false)
            {
                gem?.SetCurrentStatusValue((int)REF.GEM_SVID.N2PPM_PV, PV.Get.AirPv.ToString());
                gem?.SetCurrentStatusValue((int)REF.GEM_SVID.N2PPM_SV, PV.Get.AirSv.ToString());
            }
        }

        //public void WritePLC_PSASettings()
        //{
        //    try
        //    {
        //        var swingTime = 0;

        //        if (!PREF.Get().SetAirMode &&                // MMI가 질소 모드 설정?
        //            PREF.Get().UsePSA &&                     // MMI에서 PSA 사용 설정?
        //            PREF.Get().UsePSASettings &&             // 설정 창에서 N2 컨트롤 설정을 사용?
        //            PV.Get.D39Readonly[9] &&                 // PLC가 질소 모드?
        //            _d42.IsBitOn(4))                         // PSA 사용 중?
        //        {
        //            var i = PREF.Get().PSASettingIndex;
        //            var settings = PREF.Get().PSASettings;

        //            if (0 <= i && i < settings.Length)
        //            {
        //                if (PV.Get.IsAirError)
        //                {
        //                    swingTime = settings[9].SwingTimeD234;
        //                }
        //                else
        //                {
        //                    swingTime = settings[i].SwingTimeD234;
        //                }

        //                var ventTime = swingTime
        //                             - (_D234_PSASwingTimes[2] * 0.1)
        //                             - (_D234_PSASwingTimes[3] * 0.1)
        //                             - (_D234_PSASwingTimes[4] * 0.1);

        //                if (ventTime < 0) ventTime = 0;

        //                var d234_5Ch = "";

        //                d234_5Ch += (swingTime * 10).ToHex();       // Swing Time.
        //                d234_5Ch += (ventTime * 10).ToHex();        // Vent Time.
        //                d234_5Ch += _D234_PSASwingTimes[2].ToHex(); // Vent Delay Time.
        //                d234_5Ch += _D234_PSASwingTimes[3].ToHex(); // EQ Time.
        //                d234_5Ch += _D234_PSASwingTimes[4].ToHex(); // Swing Delay Time.

        //                _plcPort.Write(DM.D234_5CH_SV_PSASwingTime, d234_5Ch);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debugs.Get.MMI.Error(ex);
        //    }
        //}

        public void WritePLC_PSASettings()
        {
            // 내장 PSA와 Moving PSA를 별도 옵션으로 분기하는 실제 로직은
            // Main.ExternalPsa.cs의 WritePLC_PSASettings_Core()에서 처리합니다.
            WritePLC_PSASettings_Core();
        }

        private void HandleD45_CvwPv2(int value)
        {
            if (CtrConveyorInfoView != null && PREF.Get().CvwNum == 2)
            {
                PV.Get.SetCvw(1, value * 0.1m);

                CtrConveyorInfoView?.CVW_UpdatePV(1, $"{PV.Get.CvwPvs[1]}");

                if (PREF2.Get.EnabledDisplayOutOfRange)
                {
                    var outOfRange = PV.Get.CVW_IsOutOfRange(1);
                    CtrConveyorInfoView?.SetOutOfRange_CVW(1, outOfRange);
                }

                if (_plcPort.SettingOK)
                {
                    if (!_IsMessageNotifieds[4])
                    {
                        if (PV.Get.CvwSvs[1] != PV.Get.CvwPvs[1])
                        {
                            Notice(Langs.MESSAGE_CONVEYOR_2_DIEFFERS_FROM_THE_SET_VALUE);
                        }
                        _IsMessageNotifieds[4] = true;
                    }
                }
            }
        }

        private void HandleD106_CvwPv1(int value)
        {
            if (CtrConveyorInfoView != null)
            {
                PV.Get.SetCvw(0, value * 0.1m);

                CtrConveyorInfoView?.CVW_UpdatePV(0, $"{PV.Get.CvwPvs[0]}");

                if (PREF2.Get.EnabledDisplayOutOfRange)
                {
                    var outOfRange = PV.Get.CVW_IsOutOfRange(0);
                    CtrConveyorInfoView?.SetOutOfRange_CVW(0, outOfRange);
                }

                if (_plcPort.SettingOK)
                {
                    if (!_IsMessageNotifieds[3])
                    {
                        if (PV.Get.CvwSvs[0] != PV.Get.CvwPvs[0])
                        {
                            Notice(Langs.MESSAGE_CONVEYOR_1_DIEFFERS_FROM_THE_SET_VALUE);
                        }
                        _IsMessageNotifieds[3] = true;
                    }
                }
            }
        }

        private void HandleD1204_Alarm_ScannerError3(int value)
        {
            bool errorOn = REF.IsOn(value, REF.B00);
            _ScannerError_03 = errorOn;
        }

        private void HandleD1203_Alarm_ScannerError2(int value)
        {
            bool errorOn = REF.IsOn(value, REF.B00);
            _ScannerError_02 = errorOn;
        }

        private void HandleD1202_Alarm_ScannerError1(int value)
        {
            bool errorOn = REF.IsOn(value, REF.B00);
            _ScannerError_01 = errorOn;
        }

        private void HandleD1201_Alarm_MotorError(int value)
        {
            bool errorOn = REF.IsOn(value, REF.B01);
            _MotorStopError = errorOn;
        }

        private void HandleD1242_PcbInputWaitTime(int value)
        {
            if (PV.Get.PcbInputWaitTime_Sec != value)
            {
                //SvLog?.Info($"D1242 - PcbInputWaitTime = {SV.Get.PcbInputWaitTime_Sec} => {value}");
            }
            PV.Get.PcbInputWaitTime_Sec = value;
        }

        private void HandleD1255_PcbInputWaitState(int value)
        {
            if (PV.Get.IsPcbInputWaitingForSamsungTowerLamp != value.IsBitOn(0))
            {
                //SvLog?.Info($"D1255 - PcbInputWaitState = {PV.Get.IsPcbInputWaiting} => {value.IsBitOn(0)}");
            }
            PV.Get.IsPcbInputWaitingForSamsungTowerLamp = value.IsBitOn(0);
        }

        private void HandleD2400_32CH_LoTmpErr(int address, int value)
        {
            var idx = address - (int)DM.D2400_16CH_SV_TMP_LOWER_ERROR_EX;

            if (PREF.Get().UseNewHanyoungController)
            {
                var value2 = PREF.Get().useTmpWithDecimalPoint ? value * 0.1f : value;

                if (RD2400_TmpErrLcl[idx] != value2)
                {
                    RD2400_TmpErrLcl[idx] = (int)value2;

                    if (idx < uiEntireGuages.Count)
                    {
                        uiEntireGuages[idx].SetErrorLowerLimit = RD2400_TmpErrLcl[idx];
                    }

                    Debugs.Get.MMI.Info($"Temp Error Lower Limit | index = {idx} | value = {RD2400_TmpErrLcl[idx]} => {value2}");
                }
            }
            else
            {
                int loLimit = Math.Abs(value.ToHex().HexToInt16());
                var value2 = PREF.Get().useTmpWithDecimalPoint ? loLimit * 0.1f : loLimit;

                if (RD2400_TmpErrLcl[idx] != value2)
                {
                    RD2400_TmpErrLcl[idx] = (int)value2;

                    if (idx < uiEntireGuages.Count)
                    {
                        uiEntireGuages[idx].SetErrorLowerLimit = RD2400_TmpErrLcl[idx];
                    }

                    Debugs.Get.MMI.Info($"Temp Error Lower Limit | index = {idx} | value = {RD2400_TmpErrLcl[idx]} => {value2}");
                }
            }
            if (idx == 31)
            {
                PV.Get.TempErrorLowers = RD2400_TmpErrLcl.Select((x) => (float)x).ToArray();
            }
        }

        private void HandleD2300_32CH_UpTmpErr(int address, int value)
        {
            var idx = address - (int)DM.D2300_16CH_SV_TMP_UPPER_ERROR_EX;
            var value2 = PREF.Get().useTmpWithDecimalPoint ? value * 0.1f : value;

            if (RD2300_TmpErrUcl[idx] != value2)
            {
                RD2300_TmpErrUcl[idx] = (int)value2;

                if (idx < uiEntireGuages.Count)
                {
                    uiEntireGuages[idx].SetErrorUpperLimit = RD2300_TmpErrUcl[idx];
                }

                Debugs.Get.MMI.Info($"Temp Error Upper Limit | index = {idx} | value = {RD2300_TmpErrUcl[idx]} => {value2}");
            }
            if (idx == 31)
            {
                PV.Get.TempErrorUppers = RD2300_TmpErrUcl.Select((x) => (float)x).ToArray();
            }
        }

        private void HandleD2350_32CH_UpTmpWrn(int address, int value)
        {
            var idx = address - (int)DM.D2350_16CH_SV_TMP_UPPER_WARNING_EX;

            var val1 = PREF.Get().useTmpWithDecimalPoint ? value * 0.1f : value;
            //var val2 = val1 - PV.Get.TmpSv[idx] + 1;
            var val2 = val1 - WD.Get.Tmps[idx] + 1;

            if (RD2350_TmpWrnUcl[idx] != val2)
            {
                RD2350_TmpWrnUcl[idx] = (int)val2;
                if (idx < uiEntireGuages.Count)
                {
                    uiEntireGuages[idx].SetAlarmUpperLimit = RD2350_TmpWrnUcl[idx];
                }
                Debugs.Get.MMI.Info($"Temp Warning UCL | SV[{idx}] = {PV.Get.TmpSv[idx]} | index = {idx} | value = {RD2350_TmpWrnUcl[idx]} => {val2}");
            }
            if (idx == 31)
            {
                PV.Get.TempWarningUppers = RD2350_TmpWrnUcl.Select((x) => (float)x).ToArray();
            }
        }

        private void HandleD2450_32CH_LoTmpWrn(int address, int value)
        {
            var idx = address - (int)DM.D2450_16CH_SV_TMP_LOWER_WARNING_EX;

            var val1 = PREF.Get().useTmpWithDecimalPoint ? value * 0.1f : value;
            //var val2 = (int)(PV.Get.TmpSv[idx] - val1 + 1);
            var val2 = (int)(WD.Get.Tmps[idx] - val1 + 1);

            if (RD2450_TmpWrnLcl[idx] != val2)
            {
                RD2450_TmpWrnLcl[idx] = val2;
                if (idx < uiEntireGuages.Count)
                {
                    uiEntireGuages[idx].SetAlarmLowerLimit = val2;
                }
                Debugs.Get.MMI.Info($"Temp Warning LCL | SV[{idx}] = {PV.Get.TmpSv[idx]} | index = {idx} | value = {RD2450_TmpWrnLcl[idx]} => {val2}");
            }
            if (idx == 31)
            {
                PV.Get.TempWarningLowers = RD2450_TmpWrnLcl.Select((x) => (float)x).ToArray();
            }
        }

        // Convert a hexadecimal number to a 30-digit barcode string.
        private string CvtHexToBarcode_Max32(string message)
        {
            var barcode = "";

            for (int i = 0; i < message?.Length; i += 2)
            {
                int v = Convert.ToInt32(message.Substring(i, 2), 16);

                // 바코드 정보가 없는 경우,
                if (i == 0 && v == 0)
                {
                    break;
                }

                // NULL이거나 바코드 분리자(")가 아니면,
                if (v != 0x00 && v != 0x22)
                {
                    // 0x22 == "
                    // 0x00 == NULL
                    barcode += (char)v;
                }
            }

            if (barcode.IsNullOrEmpty())
            {
                return null;
            }
            else
            {
                return Barcode_CheckAndSubLength(barcode, 32);
            }
        }

        // Check the barcode number.
        private string Barcode_CheckAndSubLength(string bcd, int digit)
        {
            if (string.IsNullOrEmpty(bcd))
                return null;
            return bcd.Length > digit ? bcd.Substring(0, digit) : bcd;
        }

        private void SetPower(int address, ulong value)
        {
            if (address.Equal(DM.D1504_2CH_PV_POWER_TOTAL))
            { //1504 2012.11.18 added
                if (uiConsumptionMonitor != null)
                {
                    uiConsumptionMonitor.SetTotalElectricEnergy(value);
                }
            }
            else if (address.Equal(DM.D1512_2CH_PV_POWER_NOW))
            { //1512 2012.11.18 added
                if (uiConsumptionMonitor != null)
                {
                    uiConsumptionMonitor.SetCurrentElectricEnergy(value);
                }
            }
        }

        private void HandleN2Flow(int address, ulong value)
        {
            if (address.Equal(DM.D1730_2CH_N2_FLOW_TOTAL))
            {
                HandleAccumulatedN2Flow(value);
            }
            else if (address.Equal(DM.D1870_2CH_N2_FLOW_NOW))
            {
                HandleInstantaneousN2Flow(value);
            }
        }

        private void HandleInstantaneousN2Flow(ulong value)
        {
            if (uiConsumptionMonitor != null)
            {
                string currentfluxstring = uiConsumptionMonitor.SetCurrentFlux(value);
                broadcastSocket.WriteCurrentPPM(currentfluxstring);
            }
        }

        private void HandleAccumulatedN2Flow(ulong value)
        {
            if (uiConsumptionMonitor != null)
            {
                string totalfluxstring = uiConsumptionMonitor.SetTotalFlux(value);
                broadcastSocket.WriteTotalPPM(totalfluxstring);
            }
        }

        private ulong SwapmemoryToULong(string message)
        {
            string ret = "";
            for (int i = 0; i < message.Length; i += 4)
            {
                ret = message.Substring(i, 4) + ret;
            }
            if (ret.Length > 0)
            {
                return (ulong)Convert.ToInt64(ret, 16);
            }
            return 0;
        }

        private void CurrentTempRecieveAfterAction()
        {
            var navigatorIndex = 0;
            var temp = "";
            var bottom_temp = "";
            var svtemp = "";

            if (PREF.Get().SetFrontZoneUse && GaugeEntryZone != null)
            {
                temp += GaugeEntryZone.PV.ToHex();
                svtemp += GaugeEntryZone.SV.ToHex();
                bottom_temp += 0.ToHex();
                if (uiNavigatorViewer != null)
                {
                    uiNavigatorViewer.AddTopZoneDataPoints(navigatorIndex, "F", GaugeEntryZone.SvBackColor, GaugeEntryZone.PV, GaugeEntryZone.SV);
                    uiNavigatorViewer.AddBottomZoneDataPoints(navigatorIndex, "F", GaugeEntryZone.SvBackColor, 0, 0);
                    navigatorIndex++;
                }

                if (gem != null && gem.m_bConnected)
                {
                    gem.SetCurrentStatusValue((int)REF.GEM_SVID.FrontZonePV, GaugeEntryZone.PV.ToString());
                    gem.SetCurrentStatusValue((int)REF.GEM_SVID.FrontZoneSV, GaugeEntryZone.SV.ToString());
                }
            }

            var isTop = false;
            int gemTopIndex = 0;
            int gemBottomIndex = 0;

            if (GaugeHeatZone != null)
            {
                int topTemp = 0;
                int svTopTemp = 0;

                for (int i = 0; i < GaugeHeatZone.Length; i++)
                {
                    isTop = i % 2 == 0;
                    if (isTop)
                    {
                        topTemp = GaugeHeatZone[i].PV;
                        svTopTemp = GaugeHeatZone[i].SV;
                        //temp += String.Format("{0:X4}", thers[i].Value);
                        if (uiNavigatorViewer != null)
                        {
                            uiNavigatorViewer.AddTopZoneDataPoints(navigatorIndex, "Z" + (i / 2 + 1), GaugeHeatZone[i].SvBackColor, GaugeHeatZone[i].PV, GaugeHeatZone[i].SV);
                        }

                        if (gem != null && gem.m_bConnected)
                        {
                            if ((int)REF.GEM_SVID.Zone_1_TopPV + gemTopIndex <= (int)REF.GEM_SVID.Zone_12_TopPV)
                            {
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.Zone_1_TopPV + gemTopIndex, GaugeHeatZone[i].PV.ToString());
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.Zone_1_TopSV + gemTopIndex, GaugeHeatZone[i].SV.ToString());
                            }
                        }

                        gemTopIndex += 2;
                    }
                    else
                    {
                        temp += ((topTemp + GaugeHeatZone[i].PV) / 2).ToHex();
                        svtemp += ((svTopTemp + GaugeHeatZone[i].SV) / 2).ToHex();
                        bottom_temp += GaugeHeatZone[i].PV.ToHex();

                        if (uiNavigatorViewer != null)
                        {
                            uiNavigatorViewer.AddBottomZoneDataPoints(navigatorIndex, "Z" + (i / 2 + 1), GaugeHeatZone[i].SvBackColor, GaugeHeatZone[i].PV, GaugeHeatZone[i].SV);
                            navigatorIndex++;
                        }

                        if (gem != null && gem.m_bConnected)
                        {
                            if ((int)REF.GEM_SVID.Zone_1_BottomPV + gemBottomIndex <= (int)REF.GEM_SVID.Zone_12_BottomPV)
                            {
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.Zone_1_BottomPV + gemBottomIndex, GaugeHeatZone[i].PV.ToString());
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.Zone_1_BottomSV + gemBottomIndex, GaugeHeatZone[i].SV.ToString());
                            }
                        }

                        gemBottomIndex += 2;
                    }
                }
            }

            if (PREF.Get().SetCoolZoneUse && GaugeCoolZone != null)
            {
                if (PREF.Get().Options_OnlyUse1stCoolZone)
                {
                    temp += GaugeCoolZone[0].PV.ToHex();
                    svtemp += GaugeCoolZone[0].SV.ToHex();
                    bottom_temp += 0.ToHex();
                    if (uiNavigatorViewer != null)
                    {
                        uiNavigatorViewer.AddTopZoneDataPoints(navigatorIndex, "C" + 1, GaugeCoolZone[0].SvBackColor, GaugeCoolZone[0].PV, GaugeCoolZone[0].SV);
                        uiNavigatorViewer.AddBottomZoneDataPoints(navigatorIndex, "C" + 1, GaugeCoolZone[0].SvBackColor, 0, 0);
                        navigatorIndex++;
                    }
                    if (gem != null && gem.m_bConnected)
                    {
                        if ((int)REF.GEM_SVID.CoolZone_1_PV <= (int)REF.GEM_SVID.CoolZone_4_PV)
                        {
                            gem.SetCurrentStatusValue((int)REF.GEM_SVID.CoolZone_1_PV + 0, GaugeCoolZone[0].PV.ToString());
                            gem.SetCurrentStatusValue((int)REF.GEM_SVID.CoolZone_1_SV + 0, GaugeCoolZone[0].SV.ToString());
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < GaugeCoolZone.Length; i++)
                    {
                        temp += GaugeCoolZone[i].PV.ToHex();
                        svtemp += GaugeCoolZone[i].SV.ToHex();
                        bottom_temp += 0.ToHex();
                        if (uiNavigatorViewer != null)
                        {
                            uiNavigatorViewer.AddTopZoneDataPoints(navigatorIndex, "C" + (i + 1), GaugeCoolZone[i].SvBackColor, GaugeCoolZone[i].PV, GaugeCoolZone[i].SV);
                            uiNavigatorViewer.AddBottomZoneDataPoints(navigatorIndex, "C" + (i + 1), GaugeCoolZone[i].SvBackColor, 0, 0);
                            navigatorIndex++;
                        }
                        if (gem != null && gem.m_bConnected)
                        {
                            if ((int)REF.GEM_SVID.CoolZone_1_PV + i <= (int)REF.GEM_SVID.CoolZone_4_PV)
                            {
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.CoolZone_1_PV + i, GaugeCoolZone[i].PV.ToString());
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.CoolZone_1_SV + i, GaugeCoolZone[i].SV.ToString());
                            }
                        }
                    }
                }
            }

            if (PREF2.Get.UseExitZone && GaugeExitZone != null)
            {
                temp += GaugeExitZone.PV.ToHex();
                svtemp += GaugeExitZone.SV.ToHex();
                bottom_temp += 0.ToHex();
                if (uiNavigatorViewer != null)
                {
                    uiNavigatorViewer.AddTopZoneDataPoints(navigatorIndex, "E", GaugeExitZone.SvBackColor, GaugeExitZone.PV, GaugeExitZone.SV);
                    uiNavigatorViewer.AddBottomZoneDataPoints(navigatorIndex, "E", GaugeExitZone.SvBackColor, 0, 0);
                    navigatorIndex++;
                }
            }

            if (broadcastSocket != null)
            {
                broadcastSocket.WriteSVTemps(svtemp);
                broadcastSocket.WriteTemps(temp);
                broadcastSocket.WriteBottomTemps(bottom_temp);
            }

            if (uiNavigatorViewer != null)
            {
                uiNavigatorViewer.SetZoneSeriseColor();
            }
        }

        private void HandleD1206_SMEMA(int value)
        {
            PV.Get.SetSmemaBlock(0, value.IsBitOn(4));
            PV.Get.SetSmemaBlock(1, value.IsBitOn(5));
            PV.Get.SetSmemaBlock(2, value.IsBitOn(6));
            PV.Get.SetSmemaBlock(3, value.IsBitOn(7));
        }

        public void SetGemStatus(string desc, bool connect)
        {
            uiMainBot_SECSGEM_Lbl_Status.Text = desc;
            uiMainBot_SECSGEM_Lbl_Status.BackColor = connect ? Color.LightBlue : Color.PaleVioletRed;
        }

        public void SetEnabledGemStartButton(bool b)
        {
            uiMainBot_SECSGEM_Btn_Start.Enabled = b;
        }

        public void SetEnabledGemStopButton(bool b)
        {
            uiMainBot_SECSGEM_Btn_Stop.Enabled = b;
        }

        public void SetEnabledGemLocalButton(bool b)
        {
            uiMainBot_SECSGEM_Btn_Local.Enabled = b;
        }

        public void SetEnabledGemOffLineButton(bool b)
        {
            uiMainBot_SECSGEM_Btn_Offline.Enabled = b;
        }

        public void SetEnabledGemRemoteButton(bool b)
        {
            uiMainBot_SECSGEM_Btn_Remote.Enabled = b;
        }

        public float SetUPSValue
        {
            get
            {
                return _UpsValue;
            }
            set
            {
                if (_UpsValue != value)
                {
                    _UpsValue = value;
                    SetUPSImage();
                }
            }
        }

        public bool SetUPSError
        {
            get
            {
                return _isUpsError;
            }
            set
            {
                if (value)
                {
                    uiMainTop_Btn_UPS.Image = global::TSM_Reflow.Properties.Resources.UPS_X;
                    uiMainTop_Btn_UPS.Text = "Not Connected UPS";
                }
                else
                {
                    SetUPSImage();
                }
                _isUpsError = value;
            }
        }

        public void SetUPSImage()
        {
            float v = (_UpsValue - 22f) * 100f / 5f;
            if (v > 100)
            {
                v = 100f;
            }
            else if (v < 0)
            {
                v = 0f;
            }

            PV.Get.UpsValue = (int)v;

            string value = "UPS " + ((int)v).ToString() + "%";
            if (uiMainTop_Btn_UPS != null && !uiMainTop_Btn_UPS.Text.Equals(value))
            {
                uiMainTop_Btn_UPS.Text = value;
                uiMainTop_Btn_UPS.ToolTipText = value;
                if (v > 80)
                {
                    uiMainTop_Btn_UPS.Image = TSM_Reflow.Properties.Resources.UPS_100;
                }
                else if (v <= 80 && v > 60)
                {
                    uiMainTop_Btn_UPS.Image = TSM_Reflow.Properties.Resources.UPS_80;
                }
                else if (v <= 60 && v > 40)
                {
                    uiMainTop_Btn_UPS.Image = TSM_Reflow.Properties.Resources.UPS_60;
                }
                else if (v <= 40 && v > 20)
                {
                    uiMainTop_Btn_UPS.Image = TSM_Reflow.Properties.Resources.UPS_40;
                }
                else if (v <= 20)
                {
                    uiMainTop_Btn_UPS.Image = TSM_Reflow.Properties.Resources.UPS_20;
                }
            }
        }

        public void SetCleanAfterAction()
        {
            Notice(Langs.MESSAGE_CLEAN_IS_COMPLETE);

            int i = PREF.Get().SetCleanAfterAction;

            if (i == PREF.CLEAN_AFTER_AUTO_STOP_MODE)
                ChangeAutoStop(false);
            else if (i == PREF.CLEAN_AFTER_AUTO_MODE)
                ChangeReflowMode(REFLOW_MODE.AUTO);
            else if (i == PREF.CLEAN_AFTER_MANUL_MODE)
                ChangeManualRun();

        }

        public void ActivateMainMenu(bool ssmc)
        {
            bool b = !ssmc ? LoginForm.Login : false;

            Menu_Run.Enabled = b;
            Menu_ProductionControl.Enabled = b;
            Btn_PVLog.Enabled = b;
            Btn_AlarmLog.Enabled = b;

            SetMenusEnabled();
        }

        public void SetPVLogTime(int mintime, bool use)
        {
            PREF.Get().SetPVLogUse = use;
            PREF.Get().SetPVLogSaveTime = mintime;
            _pvLogTimer.Stop();
            _pvLogTimer.Interval = PREF.Get().SetPVLogSaveTime * 60 * 1000;
            _pvLogTimer.Start();
        }

        private void HandleD100_BmsPv(int index, int value)
        {
            if (uiInverterMonitor != null)
            {
                PV.Get.SetBms(index, ConvertBmsUnit(value));

                if (uiInverterMonitor.SetPV(index, $"{PV.Get.BmsPv[index]}"))
                {
                    if (PREF2.Get.EnabledDisplayOutOfRange)
                    {
                        var outOfRange = PV.Get.BMS_IsOutOfRange(index);
                        uiInverterMonitor?.SetOutOfRange(index, outOfRange);
                    }

                    if (gem?.m_bConnected ?? false)
                    {
                        gem.SetCurrentStatusValue((int)REF.GEM_SVID.BlowerFan_1_PV + index, $"{PV.Get.BmsPv[index]}");
                        gem.SetCurrentStatusValue((int)REF.GEM_SVID.BlowerFan_1_SV + index, $"{PV.Get.BmsSv[index]}");
                    }
                }
            }
        }

        private void HandleD107_CvsPv(int idx, int value_100um)
        {
            if (CtrConveyorInfoView == null)
                return;
            if (CtrConveyorInfoView.CVS_GetCount() <= idx)
                return;

            if (PREF.Get().CvsNum == 1)
            {
                for (int i = 0; i < uiPcbMotionView?.Length; i++)
                {
                    uiPcbMotionView[i].ConveyorSpeed = value_100um;
                }
            }
            else
            {
                uiPcbMotionView[idx].ConveyorSpeed = value_100um;
            }

            var convertedValue = (float)ConvertCvsFromMilimeter(value_100um);

            // 260130 jdh 버그 수정
            //var cvsTolerance = Math.Round(PV.Get.CvsSvConverted[idx] * (PREF2.Get.CvsTolerancePercent * 0.01f));
            double cvsTolerance = Math.Round(PV.Get.CvsSvConverted[idx] * (PREF2.Get.CvsTolerancePercent * 0.01f), 3);
            if ((PV.Get.CvsSvConverted[idx] - cvsTolerance < convertedValue) && (convertedValue < PV.Get.CvsSvConverted[idx] + cvsTolerance))
            {
                PV.Get.SetCvsPv(idx, PV.Get.CvsSvConverted[idx]);
            }
            else
            {
                PV.Get.SetCvsPv(idx, convertedValue);
            }

            CtrConveyorInfoView?.CVS_UpdatePV(idx, $"{PV.Get.CvsPvConverted[idx]}");

            if (PREF2.Get.EnabledDisplayOutOfRange)
            {
                CtrConveyorInfoView?.SetOutOfRange_CVS(idx, PV.Get.CVS_IsOutOfRange(idx));
            }

            #region RTPM_RPPM_Link
            if (idx == 0)
            {
                broadcastSocket?.WriteCVS(value_100um * 0.1f);
                if (CtrConveyorInfoView.CVS_GetCount() == 1)
                {
                    broadcastSocket?.WriteRearCVS(value_100um * 0.1f);
                }
            }
            else
            {
                broadcastSocket?.WriteRearCVS(value_100um * 0.1f);
            }
            #endregion

            #region SECS/GEM
            if (gem?.m_bConnected ?? false)
            {
                gem?.SetCurrentStatusValue((int)REF.GEM_SVID.ConveyorSpeed_1_PV, $"{PV.Get.CvsPvConverted[0]}");
                gem?.SetCurrentStatusValue((int)REF.GEM_SVID.ConveyorSpeed_1_SV, $"{PV.Get.CvsSvConverted[0]}");

                gem?.SetCurrentStatusValue((int)REF.GEM_SVID.ConveyorWidth_1_PV, $"{PV.Get.CvwPvs[0]}");
                gem?.SetCurrentStatusValue((int)REF.GEM_SVID.ConveyorWidth_1_SV, $"{PV.Get.CvwSvs[0]}");
            }
            #endregion
        }

        private void SetOvenFlag(bool ppmchange)
        {
            if (CtrN2View != null)
            {
                if (CtrN2View.ChangeN2Mode(IsN2(), IsPPM()))
                {
                    CtrN2View.SetRun(REF.IsOn(D36_Switch, REF.B13));
                    ReSizeInformationPanel();
                }
            }

            if (CtrN2View != null && ppmchange)
            {
                CtrN2View.SetUnit(IsPPM());
                CtrN2View.SetValue($"{PV.Get.AirPv}");
                CtrN2View.SetSettingValue($"{PV.Get.AirSv}");
            }
        }

        private void OperateQuickCharge()
        {
            IsN2PvSpecOut = PV.Get.AirUcl < PV.Get.AirPv;

            var address = (int)DM.D1006_SV_N2_QUICK_CHARGE;
            var d1006 = GetN2QuickChargeValue(PREF.Get().SetN2QuickCharge && _runState == RUN_AUTO && IsN2PvSpecOut);
            _plcPort.Write(address, d1006);
        }

        private void HandleD48_MaintenanceSwitch()
        {
            string message = "";

            for (int i = 0; i < Maintenance.Get.SettingTimes.Length; i++)
            {
                message = GetMaintenanceMessage(message, i);
            }

            uiMainMidTop_Tbx_Maintanence.Text = message;

            // 161109 - Popup a maintenance message
            if (!string.IsNullOrEmpty(message))
            {
                var uiDlg = new UiMaintenanceMessageDialog(this);
                uiDlg.SetText(message);
                uiDlg.ShowDialog();
            }
        }

        private void HandleD7250_32CH_HeaterOutput(int address, int value)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new TDelegate<int, int>(HandleD7250_32CH_HeaterOutput), address, value);
            }
            else
            {
                var idx = address - (int)DM.D7250_32CH_HeaterOutput;
                if (!idx.Inside(32))
                    return;

                UpdateData_HoMonitors(idx, value);
            }
        }

        private void UpdateD6100_16CH_IOMonitor(int ch, int value)
        {
            var address = ch;
            if (PV.Get.DMemory[address] != value)
            {
                var preBit = PV.Get.DMemory[address].IntToBitArray();
                var curBit = value.IntToBitArray();
                PV.Get.DMemory[address] = value;

                uiIoMonitorDialog?.SetData(address - (int)DM.D6100_IO_00, value);

                switch (address)
                {
                    case (int)DM.D6100_IO_00:
                        IO00Changed?.Invoke(value);
                        // 261105 jdh 삼성전자 흡입형 인터락 메세지 박스
                        if (PREF2.Get.UseInterlockMessageBoxSuctionType)
                        {
                            // 0.08 이머전시2
                            if (value.IsBitOn(8)) { ShowFormEmergencyStop1(); }
                            else { CloseFormEmergencyStop1(); }
                        }
                        break;
                    case (int)DM.D6101_IO_01: IO01Changed?.Invoke(value); break;
                    case (int)DM.D6102_IO_02: IO02Changed?.Invoke(value); break;
                    case (int)DM.D6103_IO_03: IO03Changed?.Invoke(value); break;
                    case (int)DM.D6104_IO_04: IO04Changed?.Invoke(value); break;
                    case (int)DM.D6105_IO_05: IO05Changed?.Invoke(value); break;
                    case (int)DM.D6106_IO_06: IO06Changed?.Invoke(value); break;
                    case (int)DM.D6107_IO_07: IO07Changed?.Invoke(value); break;
                    case (int)DM.D6108_IO_08:
                        IO08Changed?.Invoke(value);
                        // 261105 jdh 삼성전자 흡입형 인터락 메세지 박스
                        if (PREF2.Get.UseInterlockMessageBoxSuctionType)
                        {
                            // 8.00 이머전시2
                            if (value.IsBitOn(0)) { ShowFormEmergencyStop2(); }
                            else { CloseFormEmergencyStop2(); }

                            // 8.01 이머전시3
                            if (value.IsBitOn(1)) { ShowFormEmergencyStop3(); }
                            else { CloseFormEmergencyStop3(); }

                            // 8.02 이머전시4
                            if (value.IsBitOn(2)) { ShowFormEmergencyStop4(); }
                            else { CloseFormEmergencyStop4(); }

                            // 8.03 이머전시5 (스페어. 현재 사용하지않음)
                            //if (value.IsBitOn(3)) { ShowFormEmergencyStop5(); }
                            //else { CloseFormEmergencyStop5(); }

                            // 8.04 이머전시6 (스페어. 현재 사용하지않음)
                            //if (value.IsBitOn(4)) { ShowFormEmergencyStop5(); }
                            //else { CloseFormEmergencyStop5(); }

                            // 8.05 과열 알람1
                            if (value.IsBitOn(5)) { ShowFormOverHeatInterlock1(); }
                            else { CloseFormOverHeatInterlock1(); }

                            // 8.06 과열 알람2
                            if (value.IsBitOn(6)) { ShowFormOverHeatInterlock2(); }
                            else { CloseFormOverHeatInterlock2(); }
                        }
                        break;
                    case (int)DM.D6109_IO_09: IO09Changed?.Invoke(value); break;
                    case (int)DM.D6110_IO_10: IO10Changed?.Invoke(value); break;
                    case (int)DM.D6111_IO_11:
                        IO11Changed?.Invoke(value);
                        break;
                    case (int)DM.D6112_IO_12: IO12Changed?.Invoke(value); break;
                    case (int)DM.D6113_IO_13: IO13Changed?.Invoke(value); break;
                    case (int)DM.D6114_IO_14: IO14Changed?.Invoke(value); break;
                    case (int)DM.D6115_IO_15: IO15Changed?.Invoke(value); break;
                    default: break;
                }

                if (preBit[00] != curBit[00]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.00 | {(curBit[00] ? "O" : "X")} | ");
                if (preBit[01] != curBit[01]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.01 | {(curBit[01] ? "O" : "X")} | ");
                if (preBit[02] != curBit[02]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.02 | {(curBit[02] ? "O" : "X")} | ");
                if (preBit[03] != curBit[03]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.03 | {(curBit[03] ? "O" : "X")} | ");
                if (preBit[04] != curBit[04]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.04 | {(curBit[04] ? "O" : "X")} | ");
                if (preBit[05] != curBit[05]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.05 | {(curBit[05] ? "O" : "X")} | ");
                if (preBit[06] != curBit[06]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.06 | {(curBit[06] ? "O" : "X")} | ");
                if (preBit[07] != curBit[07]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.07 | {(curBit[07] ? "O" : "X")} | ");
                if (preBit[08] != curBit[08]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.08 | {(curBit[08] ? "O" : "X")} | ");
                if (preBit[09] != curBit[09]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.09 | {(curBit[09] ? "O" : "X")} | ");
                if (preBit[10] != curBit[10]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.10 | {(curBit[10] ? "O" : "X")} | ");
                if (preBit[11] != curBit[11]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.11 | {(curBit[11] ? "O" : "X")} | ");
                if (preBit[12] != curBit[12]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.12 | {(curBit[12] ? "O" : "X")} | ");
                if (preBit[13] != curBit[13]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.13 | {(curBit[13] ? "O" : "X")} | ");
                if (preBit[14] != curBit[14]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.14 | {(curBit[14] ? "O" : "X")} | ");
                if (preBit[15] != curBit[15]) Debugs.Get.MMI?.Info($"IO{address - 6100:00}.15 | {(curBit[15] ? "O" : "X")} | ");

            }
        }

        private void UpdateD6132_IO_16(int value)
        {
            var addr = (int)DM.D6132_IO_16;
            if (PV.Get.DMemory[addr] != value)
            {
                var preBit = PV.Get.DMemory[addr].IntToBitArray();
                var curBit = value.IntToBitArray();
                PV.Get.DMemory[addr] = value;

                if (preBit[00] != curBit[00]) { Debugs.Get.MMI?.Info($"IO16.00 | 핸드 밸브 압력 에러 (압력 센서 신호) | {(curBit[00] ? "O" : "X")} | "); IO1600Changed?.Invoke(curBit[00]); }
                if (preBit[01] != curBit[01]) { Debugs.Get.MMI?.Info($"IO16.01 | 핸드 밸브 압력 에러 (리밋 센서 신호) | {(curBit[01] ? "O" : "X")} | "); IO1600Changed?.Invoke(curBit[01]); }
                if (preBit[02] != curBit[02]) { Debugs.Get.MMI?.Info($"IO16.02 | 스캔 위치 감지 포토 센서 #1 또는 앞단 IO 신호(제품이 도착했는데 60초 동안 읽지 못하면 알람을 띄울 목적으로 사용) | {(curBit[02] ? "O" : "X")} | "); IO1600Changed?.Invoke(curBit[02]); }
                if (preBit[03] != curBit[03]) { Debugs.Get.MMI?.Info($"IO16.03 | 스캔 위치 감지 포토 센서 #2 또는 앞단 IO 신호(제품이 도착했는데 60초 동안 읽지 못하면 알람을 띄울 목적으로 사용) | {(curBit[03] ? "O" : "X")} | "); IO1600Changed?.Invoke(curBit[03]); }
                if (preBit[04] != curBit[04]) { Debugs.Get.MMI?.Info($"IO16.04 | 앞 장비의 스메마 신호 (SKH) | {(curBit[04] ? "O" : "X")} | "); IO1604Changed?.Invoke(curBit[04]); }
                if (preBit[05] != curBit[05]) { Debugs.Get.MMI?.Info($"IO16.05 |  | {(curBit[05] ? "O" : "X")} | "); IO1605Changed?.Invoke(curBit[05]); }
                if (preBit[06] != curBit[06]) { Debugs.Get.MMI?.Info($"IO16.06 |  | {(curBit[06] ? "O" : "X")} | "); IO1606Changed?.Invoke(curBit[06]); }
                if (preBit[07] != curBit[07]) { Debugs.Get.MMI?.Info($"IO16.07 |  | {(curBit[07] ? "O" : "X")} | "); IO1607Changed?.Invoke(curBit[07]); }
                if (preBit[08] != curBit[08]) { Debugs.Get.MMI?.Info($"IO16.08 |  | {(curBit[08] ? "O" : "X")} | "); IO1608Changed?.Invoke(curBit[08]); }
                if (preBit[09] != curBit[09]) { Debugs.Get.MMI?.Info($"IO16.09 |  | {(curBit[09] ? "O" : "X")} | "); IO1609Changed?.Invoke(curBit[09]); }
                if (preBit[10] != curBit[10]) { Debugs.Get.MMI?.Info($"IO16.10 |  | {(curBit[10] ? "O" : "X")} | "); IO1610Changed?.Invoke(curBit[10]); }
                if (preBit[11] != curBit[11]) { Debugs.Get.MMI?.Info($"IO16.11 |  | {(curBit[11] ? "O" : "X")} | "); IO1611Changed?.Invoke(curBit[11]); }
                if (preBit[12] != curBit[12]) { Debugs.Get.MMI?.Info($"IO16.12 |  | {(curBit[12] ? "O" : "X")} | "); IO1612Changed?.Invoke(curBit[12]); }
                if (preBit[13] != curBit[13]) { Debugs.Get.MMI?.Info($"IO16.13 |  | {(curBit[13] ? "O" : "X")} | "); IO1613Changed?.Invoke(curBit[13]); }
                if (preBit[14] != curBit[14]) { Debugs.Get.MMI?.Info($"IO16.14 |  | {(curBit[14] ? "O" : "X")} | "); IO1614Changed?.Invoke(curBit[14]); }
                // 261130 jdh X1615 쿨링팬 과열 인디게이터 에러 -> X900 커버 쿨링팬 과열 에러로 이동
                if (preBit[15] != curBit[15]) { Debugs.Get.MMI?.Info($"IO16.15 |  | {(curBit[15] ? "O" : "X")} | "); IO1615Changed?.Invoke(curBit[15]); }
                //if (preBit[15] != curBit[15]) { Debugs.Get.MMI?.Info($"IO16.15 | 배기팬 & 쿨링팬 과열 알람 (경동에서 만든 인디케이터) | {(curBit[15] ? "O" : "X")} | "); IO1615Changed?.Invoke(curBit[15]); }
            }
        }

        public void UiProgressBar_SetMax(int v)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<int>(UiProgressBar_SetMax), v);
            }
            else
            {
                uiProgressBar.Maximum = v;
                uiProgressBar.Value = 0;
                UiProgressBar_SetVisible(true);
            }
        }

        public void UiProgressBar_AddValue(int v)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<int>(UiProgressBar_AddValue), v);
            }
            else
            {
                v += 1;
                if (v > uiProgressBar.Maximum)
                    return;
                uiProgressBar.Value = v;
            }
        }

        public void UiProgressBar_SetVisible(bool b)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<bool>(UiProgressBar_SetVisible), b);
            }
            else
            {
                uiProgressBar.Visible = b;
            }
        }

        private async void GetData(string msg, string name)
        {
            await Task.Factory.StartNew(() =>
            {
                ParseReceivedData_rtpm_rppm(msg, name);
            });
        }

        private void ParseReceivedData_rtpm_rppm(string msg, string name)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string, string>(ParseReceivedData_rtpm_rppm), msg, name);
            }
            else
            {
                try
                {
                    if (msg.StartsWith(NSocketUtils.RTPM_SPEC_ERROR))
                    {
                        SetRTPM_SpecError(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RPPM_SPEC_ERROR))
                    {
                        SetRPPM_SpecError(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.SHOW_NAVIGATOR))
                    {
                        if (!SetSHOW_NAVIGATOR(msg, name)) return;
                    }
                    else if (msg.StartsWith(NSocketUtils.SHOW_MAIN) || msg.StartsWith(NSocketUtils.CLIENT_BYE))
                    {
                        if (!SetSHOW_MAIN(msg, name)) return;
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_PROFILER))
                    {
                        SetRTPM_FDC1_UpdateGEM_Profile(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RPPM_SensorData))
                    {
                        SetRPPM_FDC1_UpdateGEM_Profile(msg);
                        SetRPPM_SensorData(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_FDC_RECIPE))
                    {
                        SetRTPM_FDC1_UpdateFDC1_RST(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_FDC_RECIPE_SoakDwell))
                    {
                        SetRTPM_FDC1_UpdateFDC1_SoakDwell(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_FDC_RECIPE_SSEFLIP))
                    {
                        SetRTPM_FDC1_UpdateFDC1_RST_4Line(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_FDC_SENSOR))
                    {
                        SetRTPM_FDC1_UpdateFDC1_SEN(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_SEN))
                    {
                        SetRTPM_SEN(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_SVs))
                    {
                        SetRTPM_SVs(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_CHs))
                    {
                        SetRTPM_CHs(msg);
                    }
                    else if (msg.StartsWith(NSocketUtils.RTPM_TCs))
                    {
                        SetRTPM_TCs(msg);
                    }
                    //else if( msg.StartsWith( NSocketUtils.RTPM_FDC2_RCP ) )
                    //{
                    //    RTPM_UpdateFDC2_RCP( msg );
                    //}
                    //else if( msg.StartsWith( NSocketUtils.RTPM_FDC2_RST ) )
                    //{
                    //    RTPM_UpdateFDC2_RST( msg );
                    //}
                    //else if( msg.StartsWith( NSocketUtils.RTPM_FDC2_SEN ) )
                    //{
                    //    RTPM_UpdateFDC2_SEN( msg );
                    //}
                    //else if( msg.StartsWith( NSocketUtils.RTPM_FDC2_CH_PWI ) )
                    //{
                    //    RTPM_UpdateFDC2_PWI( msg );
                    //}
                    //else if( msg.StartsWith( NSocketUtils.RTPM_JOB_NAME ) )
                    //{
                    //    RTPM_UpdateFDC2_JOB( msg );
                    //}
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI?.Error(ex);
                }
            }
        }

        private bool SetSHOW_NAVIGATOR(string msg, string name)
        {
            if (!UseNavigatorLayout)
            {
                if (Screen.AllScreens.Length > 1)
                {
                    if (broadcastSocket != null)
                        broadcastSocket.NavigatorMode = false;
                    if (uiNavigatorViewer != null && uiNavigatorViewer.Visible)
                        uiNavigatorViewer.DialogResult = DialogResult.Cancel;
                }
                return false;
            }
            if (msg.Equals(NSocketUtils.SHOW_NAVIGATOR + "1"))
            {
                if (othercount > 0)
                {
                    othercount--;
                    return false;
                }
            }
            if (uiNavigatorViewer == null)
            {
                uiNavigatorViewer = new NavigatorViewer(this);
            }

            uiNavigatorViewer.SetPosition(name.Equals(NSocketUtils.TSM_RTPMS_NAME));
            if (!uiNavigatorViewer.Visible)
            {

                uiNavigatorViewer.ShowDialog(this);
                if (uiNavigatorViewer.DialogResult == DialogResult.OK && UseNavigatorLayout)
                {
                    if (broadcastSocket != null)
                    {
                        broadcastSocket.SendNavigator();
                    }
                }
            }

            return true;
        }

        private bool SetSHOW_MAIN(string msg, string name)
        {
            if (!PREF.Get().IsSetNavigatorMode)
            {
                return false;
            }

            if (uiNavigatorViewer != null && uiNavigatorViewer.Visible)
            {
                uiNavigatorViewer.DialogResult = DialogResult.Cancel;
            }

            if (msg.StartsWith(NSocketUtils.CLIENT_BYE) && name.Equals(NSocketUtils.TSM_RTPMS_NAME))
            {
                int errors = REF.SetOff(_D44_AlarmOutput, REF.B14);
                _plcPort.Write((int)DM.D44_PV_ALARM_OUTPUT, String.Format("{0:X4}", errors));

                RtpmClosed?.Invoke(this, true);
            }

            return true;
        }

        private void SetRTPM_SEN(string msg)
        {
            var msg2 = msg.Replace(NSocketUtils.RTPM_SEN, "");

            if (string.IsNullOrEmpty(msg2))
                return;

            var data = msg2.Split(',');
            var logMsg = "";

            for (int i = 0; i < data.Length; i++)
            {
                var val = data[i].ToFloat();
                RTPM.Get().SetRealSensor(i, val);

                logMsg += $"| {val} ";
            }

            //MmiRtpmLogger.Info( "SENSOR |" + logMsg );
        }

        private void SetRTPM_SVs(string msg)
        {
            var msg2 = msg.Replace(NSocketUtils.RTPM_SVs, "");
            if (string.IsNullOrEmpty(msg2))
                return;

            var data = msg2.Split(',');
            var data2 = new float[14][];

            for (int i = 0, j = 0; i < data.Length && j < data2.Length; i += 2, j++)
            {
                data2[j] = new float[]
                {
                    data[i + 0].ToFloat(),
                    data[i + 1].ToFloat()
                };
            }

            SetRTPM_SV_1stSoak(data2[0], data2[1], data2[2]);
            SetRTPM_SV_PreHeat(data2[3], data2[4]);
            SetRTPM_SV_2ndSoak(data2[5], data2[6], data2[7]);
            SetRTPM_SV_Reflow_(data2[8], data2[9]);
            SetRTPM_SV_PeakTmp(data2[10]);
            SetRTPM_SV_Cooling(data2[11], data2[12], data2[13]);
        }
        private void SetRTPM_SV_1stSoak(float[] tmp, float[] tim, float[] slp)
        {
            RTPM.Get().SetSV_1stSoak_TMP(tmp[0], tmp[1]);
            RTPM.Get().SetSV_1stSoak_TIM(tim[0], tim[1]);
            RTPM.Get().SetSV_1stSoak_SLP(slp[0], slp[1]);

            //MmiRtpmLogger.Info( $"SV || 1stSoak || TMP || LCL = {tmp[0]} | UCL = {tmp[1]}" );
            //MmiRtpmLogger.Info( $"SV || 1stSoak || TIM || LCL = {tim[0]} | UCL = {tim[1]}" );
            //MmiRtpmLogger.Info( $"SV || 1stSoak || SLP || LCL = {slp[0]} | UCL = {slp[1]}" );
        }
        private void SetRTPM_SV_2ndSoak(float[] tmp, float[] tim, float[] slp)
        {
            RTPM.Get().SetSV_2ndSoak_TMP(tmp[0], tmp[1]);
            RTPM.Get().SetSV_2ndSoak_TIM(tim[0], tim[1]);
            RTPM.Get().SetSV_2ndSoak_SLP(slp[0], slp[1]);

            //MmiRtpmLogger.Info( $"SV || 2ndSoak || TMP || LCL = {tmp[0]} | UCL = {tmp[1]}" );
            //MmiRtpmLogger.Info( $"SV || 2ndSoak || TIM || LCL = {tim[0]} | UCL = {tim[1]}" );
            //MmiRtpmLogger.Info( $"SV || 2ndSoak || SLP || LCL = {slp[0]} | UCL = {slp[1]}" );
        }
        private void SetRTPM_SV_Cooling(float[] tmp, float[] tim, float[] slp)
        {
            RTPM.Get().SetSV_Cooling_TMP(tmp[0], tmp[1]);
            RTPM.Get().SetSV_Cooling_TIM(tim[0], tim[1]);
            RTPM.Get().SetSV_Cooling_SLP(slp[0], slp[1]);

            //MmiRtpmLogger.Info( $"SV || Cooling || TMP || LCL = {tmp[0]} | UCL = {tmp[1]}" );
            //MmiRtpmLogger.Info( $"SV || Cooling || TIM || LCL = {tim[0]} | UCL = {tim[1]}" );
            //MmiRtpmLogger.Info( $"SV || Cooling || SLP || LCL = {slp[0]} | UCL = {slp[1]}" );
        }
        private void SetRTPM_SV_PreHeat(float[] tmp, float[] tim)
        {
            RTPM.Get().SetSV_Reflow1_TMP(tmp[0], tmp[1]);
            RTPM.Get().SetSV_Reflow1_TIM(tim[0], tim[1]);

            //MmiRtpmLogger.Info( $"SV || PreHeat || TMP || LCL = {tmp[0]} | UCL = {tmp[1]}" );
            //MmiRtpmLogger.Info( $"SV || PreHeat || TIM || LCL = {tim[0]} | UCL = {tim[1]}" );
        }
        private void SetRTPM_SV_Reflow_(float[] tmp, float[] tim)
        {
            RTPM.Get().SetSV_Reflow2_TMP(tmp[0], tmp[1]);
            RTPM.Get().SetSV_Reflow2_TIM(tim[0], tim[1]);

            //MmiRtpmLogger.Info( $"SV || Reflow_ || TMP || LCL = {tmp[0]} | UCL = {tmp[1]}" );
            //MmiRtpmLogger.Info( $"SV || Reflow_ || TIM || LCL = {tim[0]} | UCL = {tim[1]}" );
        }
        private void SetRTPM_SV_PeakTmp(float[] tmp)
        {
            RTPM.Get().SetSV_PeakTmp_TMP(tmp[0], tmp[1]);

            //MmiRtpmLogger.Info( $"SV || PeakTmp || TMP || LCL = {tmp[0]} | UCL = {tmp[1]}" );
        }

        private void SetRTPM_CHs(string msg)
        {
            var msg2 = msg.Replace(NSocketUtils.RTPM_CHs, "");
            if (string.IsNullOrEmpty(msg2))
                return;

            var data = msg2.Split(',');

            float ch1stSoakTIM;
            float ch1stSoakPWI;
            float ch1stSoakSLP;
            float chPreHeatTIM;
            float chPreHeatPWI;
            float chPreHeatSLP;
            float ch2ndSoakTIM;
            float ch2ndSoakPWI;
            float ch2ndSoakSLP;
            float chReflow_TIM;
            float chReflow_PWI;
            float chPeakTmpTMP;
            float chPeakTmpPWI;
            float chCoolingTIM;
            float chCoolingPWI;
            float chCoolingSLP;

            for (int i = 0, j = 0; i < data.Length; i += 16, j++)
            {
                ch1stSoakTIM = data[0 + i].ToFloat();
                ch1stSoakPWI = data[1 + i].ToFloat();
                ch1stSoakSLP = data[2 + i].ToFloat();
                chPreHeatTIM = data[3 + i].ToFloat();
                chPreHeatPWI = data[4 + i].ToFloat();
                chPreHeatSLP = data[5 + i].ToFloat();
                ch2ndSoakTIM = data[6 + i].ToFloat();
                ch2ndSoakPWI = data[7 + i].ToFloat();
                ch2ndSoakSLP = data[8 + i].ToFloat();
                chReflow_TIM = data[9 + i].ToFloat();
                chReflow_PWI = data[10 + i].ToFloat();
                chPeakTmpTMP = data[11 + i].ToFloat();
                chPeakTmpPWI = data[12 + i].ToFloat();
                chCoolingTIM = data[13 + i].ToFloat();
                chCoolingPWI = data[14 + i].ToFloat();
                chCoolingSLP = data[15 + i].ToFloat();

                SetRTPM_CH_1stSoak(j, ch1stSoakTIM, ch1stSoakPWI, ch1stSoakSLP);
                SetRTPM_CH_PreHeat(j, chPreHeatTIM, chPreHeatPWI, chPreHeatSLP);
                SetRTPM_CH_2ndSoak(j, ch2ndSoakTIM, ch2ndSoakPWI, ch2ndSoakSLP);
                SetRTPM_CH_Cooling(j, chCoolingTIM, chCoolingPWI, chCoolingSLP);
                SetRTPM_CH_Reflow_(j, chReflow_TIM, chReflow_PWI);
                SetRTPM_CH_PeakTmp(j, chPeakTmpTMP, chPeakTmpPWI);
            }
        }
        private void SetRTPM_CH_1stSoak(int idx, float tim, float pwi, float slp)
        {
            RTPM.Get().SetCH_1stSoak_TIM(idx, tim);
            RTPM.Get().SetCH_1stSoak_PWI(idx, pwi);
            RTPM.Get().SetCH_1stSoak_SLP(idx, slp);
        }
        private void SetRTPM_CH_2ndSoak(int idx, float tim, float pwi, float slp)
        {
            RTPM.Get().SetCH_2ndSoak_TIM(idx, tim);
            RTPM.Get().SetCH_2ndSoak_PWI(idx, pwi);
            RTPM.Get().SetCH_2ndSoak_SLP(idx, slp);
        }
        private void SetRTPM_CH_Cooling(int idx, float tim, float pwi, float slp)
        {
            RTPM.Get().SetCH_Cooling_TIM(idx, tim);
            RTPM.Get().SetCH_Cooling_PWI(idx, pwi);
            RTPM.Get().SetCH_Cooling_SLP(idx, slp);
        }
        private void SetRTPM_CH_PreHeat(int idx, float tim, float pwi, float slp)
        {
            RTPM.Get().SetCH_Reflow1_TIM(idx, tim);
            RTPM.Get().SetCH_Reflow1_PWI(idx, pwi);
            RTPM.Get().SetCH_Reflow1_SLP(idx, slp);
        }
        private void SetRTPM_CH_Reflow_(int idx, float tim, float pwi)
        {
            RTPM.Get().SetCH_Reflow2_TIM(idx, tim);
            RTPM.Get().SetCH_Reflow2_PWI(idx, pwi);
        }
        private void SetRTPM_CH_PeakTmp(int idx, float tmp, float pwi)
        {
            RTPM.Get().SetCH_PeakTmp_TMP(idx, tmp);
            RTPM.Get().SetCH_PeakTmp_PWI(idx, pwi);
        }

        private void SetRTPM_TCs(string msg)
        {
            var msg2 = msg.Replace(NSocketUtils.RTPM_TCs, "");
            if (string.IsNullOrEmpty(msg2))
                return;

            var data = msg2.Split(',');

            float tc1stSoakTIM;
            float tc1stSoakPWI;
            float tc1stSoakSLP;
            float tcPreHeatTIM;
            float tcPreHeatPWI;
            float tcPreHeatSLP;
            float tc2ndSoakTIM;
            float tc2ndSoakPWI;
            float tc2ndSoakSLP;
            float tcReflow_TIM;
            float tcReflow_PWI;
            float tcPeakTmpTMP;
            float tcPeakTmpPWI;
            float tcCoolingTIM;
            float tcCoolingPWI;
            float tcCoolingSLP;

            for (int i = 0, j = 0; i < data.Length; i += 16, j++)
            {
                tc1stSoakTIM = data[0 + i].ToFloat();
                tc1stSoakPWI = data[1 + i].ToFloat();
                tc1stSoakSLP = data[2 + i].ToFloat();
                tcPreHeatTIM = data[3 + i].ToFloat();
                tcPreHeatPWI = data[4 + i].ToFloat();
                tcPreHeatSLP = data[5 + i].ToFloat();
                tc2ndSoakTIM = data[6 + i].ToFloat();
                tc2ndSoakPWI = data[7 + i].ToFloat();
                tc2ndSoakSLP = data[8 + i].ToFloat();
                tcReflow_TIM = data[9 + i].ToFloat();
                tcReflow_PWI = data[10 + i].ToFloat();
                tcPeakTmpTMP = data[11 + i].ToFloat();
                tcPeakTmpPWI = data[12 + i].ToFloat();
                tcCoolingTIM = data[13 + i].ToFloat();
                tcCoolingPWI = data[14 + i].ToFloat();
                tcCoolingSLP = data[15 + i].ToFloat();

                SetRTPM_TC_1stSoak(j, tc1stSoakTIM, tc1stSoakPWI, tc1stSoakSLP);
                SetRTPM_TC_PreHeat(j, tcPreHeatTIM, tcPreHeatPWI, tcPreHeatSLP);
                SetRTPM_TC_2ndSoak(j, tc2ndSoakTIM, tc2ndSoakPWI, tc2ndSoakSLP);
                SetRTPM_TC_Reflow_(j, tcReflow_TIM, tcReflow_PWI);
                SetRTPM_TC_PeakTmp(j, tcPeakTmpTMP, tcPeakTmpPWI);
                SetRTPM_TC_Cooling(j, tcCoolingTIM, tcCoolingPWI, tcCoolingSLP);
            }
        }

        private void SetRTPM_TC_1stSoak(int idx, float tim, float pwi, float slp)
        {
            RTPM.Get().SetTC_1stSoak_TIM(idx, tim);
            RTPM.Get().SetTC_1stSoak_PWI(idx, pwi);
            RTPM.Get().SetTC_1stSoak_SLP(idx, slp);
        }
        private void SetRTPM_TC_2ndSoak(int idx, float tim, float pwi, float slp)
        {
            RTPM.Get().SetTC_2ndSoak_TIM(idx, tim);
            RTPM.Get().SetTC_2ndSoak_PWI(idx, pwi);
            RTPM.Get().SetTC_2ndSoak_SLP(idx, slp);
        }
        private void SetRTPM_TC_Cooling(int idx, float tim, float pwi, float slp)
        {
            RTPM.Get().SetTC_Cooling_TIM(idx, tim);
            RTPM.Get().SetTC_Cooling_PWI(idx, pwi);
            RTPM.Get().SetTC_Cooling_SLP(idx, slp);
        }
        private void SetRTPM_TC_PreHeat(int idx, float tim, float pwi, float slp)
        {
            RTPM.Get().SetTC_Reflow1_TIM(idx, tim);
            RTPM.Get().SetTC_Reflow1_PWI(idx, pwi);
            RTPM.Get().SetTC_Reflow1_SLP(idx, slp);
        }
        private void SetRTPM_TC_Reflow_(int idx, float tim, float pwi)
        {
            RTPM.Get().SetTC_Reflow2_TIM(idx, tim);
            RTPM.Get().SetTC_Reflow2_PWI(idx, pwi);
        }
        private void SetRTPM_TC_PeakTmp(int idx, float tmp, float pwi)
        {
            RTPM.Get().SetTC_PeakTmp_TMP(idx, tmp);
            RTPM.Get().SetTC_PeakTmp_PWI(idx, pwi);
        }

        private void SetRTPM_SpecError(string msg)
        {
            try
            {
                if (Alarms.Get() != null)
                {
                    if ((AlarmLevels[17].Level & "00FF".HexToInt()) > 1)
                    {
                        var error = msg.Replace(NSocketUtils.RTPM_SPEC_ERROR, "");
                        bool rtpmAlarm = (error.ToInt() == 1) ? true : false;
                        if (rtpmAlarm != REF.IsOn(_D44_AlarmOutput, REF.B09))
                        {
                            int alarm = rtpmAlarm ? REF.SetOn(_D44_AlarmOutput, REF.B09) : REF.SetOff(_D44_AlarmOutput, REF.B09);
                            _plcPort.Write((int)DM.D44_PV_ALARM_OUTPUT, alarm.ToHex(4));
                        }
                        Debugs.Get.MMI?.Info($"RTPM : SpecOut > {rtpmAlarm}");
                    }
                }
            }
            catch (Exception e)
            {
                Debugs.Get.MMI?.Error(e);
            }
        }
        private void SetRTPM_FDC1_UpdateFDC1_SEN(string msg)
        {
            PV.Get.RTPM_FDC1_SEN = msg.Replace(NSocketUtils.RTPM_FDC_SENSOR, "");
        }
        private void SetRTPM_FDC1_UpdateFDC1_RST(string msg)
        {
            PV.Get.RTPM_FDC1_RST = msg.Replace(NSocketUtils.RTPM_FDC_RECIPE, "");
        }
        private void SetRTPM_FDC1_UpdateFDC1_SoakDwell(string msg)
        {
            PV.Get.RTPM_FDC1_SoakDwell = msg.Replace(NSocketUtils.RTPM_FDC_RECIPE_SoakDwell, "");
        }
        private void SetRTPM_FDC1_UpdateFDC1_RST_4Line(string msg)
        {
            PV.Get.RTPM_FDC1_RST_4Line = msg.Replace(NSocketUtils.RTPM_FDC_RECIPE_SSEFLIP, "");
        }
        private void SetRTPM_FDC1_UpdateGEM_Profile(string msg)
        {
            if (gem != null && gem.m_bConnected)
            {
                msg = msg.Replace(NSocketUtils.RTPM_PROFILER, "");
                string[] stringArray = msg.Split(',');
                for (int i = 0; i < stringArray.Length; i++)
                {
                    if (i < 11)
                    {
                        switch (i)
                        {
                            case 0:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.RampToSoakTempPv, stringArray[i]);
                                break;
                            case 1:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.RampToSoakSlopePv, stringArray[i]);
                                break;
                            case 2:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.SoakTempPv, stringArray[i]);
                                break;
                            case 3:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.RampToPeakTempPv, stringArray[i]);
                                break;
                            case 4:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.RampToPeakSlopePv, stringArray[i]);
                                break;
                            case 5:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.CoolingTempPv, stringArray[i]);
                                break;
                            case 6:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.CoolingSlope, stringArray[i]);
                                break;
                            case 7:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.OutSensorTempPV, stringArray[i]);
                                break;
                            case 8:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.ReflowTimePV, stringArray[i]);
                                break;
                            case 9:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.PeakTempPV, stringArray[i]);
                                break;
                            case 10:
                                gem.SetCurrentStatusValue((int)REF.GEM_SVID.SoakTimePV, stringArray[i]);
                                break;
                        }
                    }
                    else
                    {
                        int svid = (int)REF.GEM_SVID.Profiler_1_Sensor + i - 11; // 4 -> 11, revision by KMH, 2015-06-08
                        if (svid <= (int)REF.GEM_SVID.Profiler_17_Sensor)
                        {
                            gem.SetCurrentStatusValue(svid, stringArray[i]);
                        }
                    }
                }
            }
        }

        private void SetRPPM_SensorData(string msg)
        {
            if (string.IsNullOrEmpty(msg))
                return;

            msg = msg.Replace(NSocketUtils.RPPM_SensorData, "");
            var split = msg.Split(',');
            var logMsg = "";

            for (int i = 0; i < split.Length; i++)
            {
                var val = split[i].ToFloat();
                RPPM.Get().SetPPM(i, val);
                logMsg += $"| {val} ";
            }
        }

        private void SetRPPM_SpecError(string msg)
        {
            try
            {
                if (Alarms.Get() != null)
                {
                    if ((AlarmLevels[19].Level & "F800".HexToInt()) > 1)
                    {
                        int error = (int)Convert.ToInt32(msg.Replace(NSocketUtils.RPPM_SPEC_ERROR, ""));
                        bool err = error == 1 ? true : false;
                        if (REF.IsOn(_D44_AlarmOutput, REF.B05) != err)
                        {
                            int alarm = err ? REF.SetOn(_D44_AlarmOutput, REF.B05) : REF.SetOff(_D44_AlarmOutput, REF.B05);
                            _plcPort.Write((int)DM.D44_PV_ALARM_OUTPUT, alarm.ToHex(4));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI?.Error(ex);
            }
        }

        private void SetRPPM_FDC1_UpdateGEM_Profile(string msg)
        {
            msg = msg.Replace(NSocketUtils.RPPM_SensorData, "");
            var stringArray = msg.Split(',');

            var sb = new StringBuilder();
            for (var ch = 0; ch < stringArray.Length; ch++)
            {
                sb.AppendLine($"Zppm{ch + 1}={stringArray[ch]}");

                if (gem != null && gem.m_bConnected)
                {
                    var svid = ch + (int)REF.GEM_SVID.N2Puriry_1_Monitory;
                    if (svid <= (int)REF.GEM_SVID.N2Puriry_9_Monitory)
                    {
                        gem.SetCurrentStatusValue(svid, stringArray[ch]);
                    }
                }

                var value = stringArray[ch].ToFloat();
                RPPM.Get().SetPPM(ch, value);
            }

            PV.Get.RPPM_FDC1_PRF = sb.ToString();
        }

        private TsmTCP.TLocalSocket _rtpmSocket;

        private void InitializeRtpmSocket()
        {
            if (_rtpmSocket == null)
            {
                _rtpmSocket = new TsmTCP.TLocalSocket(TsmTCP.TLocalSocket.MODE.Client);
                _rtpmSocket.MessageReceived += _rtpmSocket_MessageReceived;
                _rtpmSocket.Begin();
            }
        }
        private void DisposeRtpmSocket()
        {
            if (_rtpmSocket != null)
            {
                _rtpmSocket.Dispose();
                _rtpmSocket.MessageReceived -= _rtpmSocket_MessageReceived;
                _rtpmSocket = null;
            }
        }
        private void _rtpmSocket_MessageReceived(object s, string msg)
        {
            try
            {
                var dat = msg.FrJson<TsmReference.RTPM.RtpmDat>();
                TsmReference.RTPM.RtpmDat.Get = dat;

                //FDC2Pv.Get().SectionEnableds = dat.SectionEnableds;
                //FDC2Pv.Get().ChEnableds = dat.ChEnableds;
                //FDC2Pv.Get().TcEnableds = dat.TcEnableds;
                //RTPM_UpdateFDC2_JOB(dat.RecipeName);
                //RTPM_UpdateFDC2_SEN(dat.Sensors);
                //RTPM_UpdateFDC2_RCP(dat.Recipes);
                //RTPM_UpdateFDC2_RST(dat.Results);
                //RTPM_UpdateFDC2_PWI(dat.ChPwis);
            }
            catch (Exception ex)
            {
                //Logs.Get.MmiError.Error(ex);
            }
        }

        /// <summary>
        /// 수정전환 기능
        /// </summary>
        /// <param name="showMessage">전환하면서 메세지 출력여부 판단</param>
        public void ChangeManualRun(bool showMessage = false)
        {
            var result = DialogResult.OK;
            if (showMessage)
            {
                result = System.Windows.Forms.MessageBox.Show(Langs.MESSAGE_Q_CHANGE_MANUAL_MODE, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            }
            if (result != DialogResult.OK)
                return;

            Debugs.Get.MMI.Info("[수동모드 By MMI]");

            _isModeChanging = true;
            _isManualRunChanging = true;

            if (!_plcPort.SettingOK)
            {
                UpdateRunStateDisplay(RUN_MANUAL);
                return;
            }
            _plcPort.ChangeManualRun();
            if (_runState == RUN_CLEAN)
            {
                StopAutoClean();
            }

            UpdateRunStateDisplay(RUN_MANUAL);
        }

        private bool ChangeStop(bool showMessage = true)
        {
            if (!IsPlcComError && !_plcPort.IsEmptyWriteCommands())
                return false;

            //Console.WriteLine( "정지모드" );
            bool change2Stop = false;

            if (showMessage)
            {
                string message = null;
                if (_runState == RUN_AUTO)
                {
                    message = Langs.MESSAGE_STOP_OF_OPERATION_CAN_STRESS_THE_EQUIPMENT_REALLY_SURE_YOU_WANT_TO_STOP;
                }
                else
                {
                    message = Langs.MESSAGE_Q_CHANGE_STOP_MODE;
                }
                DialogResult dr = System.Windows.Forms.MessageBox.Show(message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, _runState == RUN_AUTO ? MessageBoxIcon.Warning : MessageBoxIcon.Asterisk);
                if (dr == DialogResult.OK)
                {
                    change2Stop = true;
                }
            }
            else
            {
                change2Stop = true;
            }

            if (change2Stop)
            {
                _isModeChanging = true;
                _isBypassChanging = true;
                RUN_BYPASS = false;

                if (_plcPort.SettingOK)
                {
                    Debugs.Get.MMI.Info("[정지 모드 By MMI]");

                    _plcPort.ChangeStop();
                    if (_runState == RUN_CLEAN)
                    {
                        StopAutoClean();
                    }
                    UpdateRunStateDisplay(RUN_STOP);
                }
                else
                {
                    UpdateRunStateDisplay(RUN_STOP);

                }
            }
            Debugs.Get.MMI.Info("[MMI] Changed to the manual stop mode.");

            //EQ_ModeChanged?.Invoke( this, EQ_MODE.STOP.ToInt() );
            return true;
        }

        private bool ChangeBypass(bool showMessage = true)
        {
            Debugs.Get.MMI.Info("The bypass mode change.");

            if (!IsPlcComError && !_plcPort.IsEmptyWriteCommands())
            {
                Debugs.Get.MMI.Info($"The bypass mode was not changed because 'RS232C: {IsPlcComError}' or 'Command of RS232C was empty: {_plcPort.IsEmptyWriteCommands()}'.");
                return false;
            }

            var change2Bypass = false;

            if (showMessage) // BYPASS 최종 진행여부 확인
            {
                var message = Langs.MESSAGE_Q_CHANGE_BYPASS_MODE;
                var drst = System.Windows.Forms.MessageBox.Show(message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                if (drst == DialogResult.OK)
                {
                    change2Bypass = true;
                }
            }
            else
            {
                change2Bypass = true;
            }

            if (change2Bypass)
            {
                _isModeChanging = true;
                _isBypassChanging = true;
                RUN_BYPASS = true;

                if (_plcPort.SettingOK)
                {
                    Debugs.Get.MMI.Info("[RS232C] The bypass mode set to PLC.");
                    _plcPort.ChangeBypass();
                }
                else
                {
                    UpdateRunStateDisplay(RUN_STOP);
                }
            }

            return true;
        }

        private void ChangeAutoClean()
        {
            if (!IsPlcComError && !_plcPort.IsEmptyWriteCommands())
                return;

            if (!Show2Btn(Langs.MESSAGE_Q_CHANGE_CLEAN_MODE))
                return;

            _isModeChanging = true;

            if (!_plcPort.SettingOK)
                return;

            BackupStandardMode();

            UpdatePLC_CleanMode();

            UpdateRunStateDisplay(RUN_CLEAN);
        }

        private void UpdatePLC_CleanMode()
        {
            var adrs = new List<int>();
            var vals = new List<string>();

            if (PREF.Get().SetPSAModeChange)
            {
                adrs.Add((int)DM.D35_SWITCH);
                vals.Add(GetD35_PSA(true));
            }

            var tmpSVs = GetCleanModeTmpSV();
            for (int i = 0; i < _Adrs_PreCleanMode?.Count && i < tmpSVs?.Count; i++)
            {
                adrs.Add((int)_Adrs_PreCleanMode[i]);
                vals.Add((string)tmpSVs[i]);
            }

            adrs.Add((int)DM.D264_SV_BMS1 + ((BMS_NAMES.Length - 1) * 2));
            vals.Add(PREF.Get().SetCleanBlowerHz.ToHex() + PREF.Get().SetCleanBlowerHz.ToHex());

            adrs.Add((int)DM.D36PowerSwitches);
            vals.Add(_plcPort.GetCleanModeString(uiEntireGuages.Count));

            adrs.Add((int)DM.D39_SettingChanged);
            //vals.Add(PV.Get.D39Writeonly.SetBit(REF.D39.B00_TMP_ACTIVATE_SWITCH).SetBit(REF.D39.B02_BMS_ACTIVATE_SWITCH).ToHex());
            vals.Add(PLC.Get[DM.D39_SettingChanged].SetBit(REF.D39.B00_TMP_ACTIVATE_SWITCH, REF.D39.B02_BMS_ACTIVATE_SWITCH).ToHex());

            _plcPort.Write(adrs, vals);
        }

        /// <summary>
        /// 클린 모드 변경을 위한 현재 상태 백업.
        /// </summary>
        private void BackupStandardMode()
        {
            _coolBlowerHz_PreCleanMode = (int)PV.Get.BmsSv[BMS_NAMES.Length - 1];

            _Adrs_PreCleanMode.Clear();
            _vals_PreCleanMode.Clear();

            if (PREF.Get().SetFrontZoneUse)
            {
                _Adrs_PreCleanMode.Add((int)DM.D200_16CH_SV_TMP01 + GetIdx_ZoneAdr(PREF.Get().IdxEntryZone));
                var val1 = SV_TMP[PREF.Get().IdxEntryZone];
                var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF.Get().IdxEntryZone, val1);
                _vals_PreCleanMode.Add(val2.ToHex());
            }

            if (PREF.Get().SetCoolZoneUse)
            {
                for (int i = 0, icool = PREF.Get().IdxCoolZone; i < COOL_NUMBER; i++, icool++)
                {
                    var index = GetIdx_ZoneAdr(icool);

                    if (_Adrs_PreCleanMode.Count > 0)
                    {
                        int prevIndex = _Adrs_PreCleanMode.Count - 1;

                        if ((int)_Adrs_PreCleanMode[prevIndex] == ((int)DM.D200_16CH_SV_TMP01 + index - 1))
                        {
                            var val1 = SV_TMP[icool];
                            var val2 = TempOffset.Get.ConvertValueDisplayToReal(icool, val1);
                            _vals_PreCleanMode[prevIndex] += val2.ToHex();
                        }
                        else
                        {
                            _Adrs_PreCleanMode.Add((int)DM.D200_16CH_SV_TMP01 + index);

                            var val1 = SV_TMP[icool];
                            var val2 = TempOffset.Get.ConvertValueDisplayToReal(icool, val1);
                            _vals_PreCleanMode.Add(val2.ToHex());
                        }
                    }
                    else
                    {
                        _Adrs_PreCleanMode.Add((int)DM.D200_16CH_SV_TMP01 + index);

                        var val1 = SV_TMP[icool];
                        var val2 = TempOffset.Get.ConvertValueDisplayToReal(icool, val1);
                        _vals_PreCleanMode.Add(val2.ToHex());
                    }
                }
            }
        }

        private ArrayList GetCleanModeTmpSV()
        {
            var tmpSVs = new ArrayList();

            if (PREF.Get().SetFrontZoneUse)
            {
                var val1 = PREF.Get().SetCleanFrontTemp;
                var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF2.Get.IndexEntryZone, val1);
                tmpSVs.Add(val2.ToHex());
            }

            if (PREF.Get().SetCoolZoneUse)
            {
                for (int i = 0; i < PREF.Get().NumCoolZone; i++)
                {
                    var index = GetIdx_ZoneAdr(PREF.Get().IdxCoolZone + i);

                    if (_Adrs_PreCleanMode.Count > 0)
                    {
                        int lastIdx = _Adrs_PreCleanMode.Count - 1;

                        if ((int)_Adrs_PreCleanMode[lastIdx] == ((int)DM.D200_16CH_SV_TMP01 + index - 1))
                        {
                            var val1 = PREF.Get().SetCleanCoolTemp[i];
                            var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF2.Get.IndexCoolZone + i, val1);
                            tmpSVs[lastIdx] += val2.ToHex();
                        }
                        else
                        {
                            var val1 = PREF.Get().SetCleanCoolTemp[i];
                            var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF2.Get.IndexCoolZone + i, val1);
                            tmpSVs.Add(val2.ToHex());
                        }
                    }
                    else
                    {
                        var val1 = PREF.Get().SetCleanCoolTemp[i];
                        var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF2.Get.IndexCoolZone + i, val1);
                        tmpSVs.Add(val2.ToHex());
                    }
                }
            }
            return tmpSVs;
        }

        public void ChangeAutoRun(bool willAsk = true, bool isLoginProcessing = false)
        {
            Debugs.Get.MMI.Info("<AUTO RUN>");

            var willCvwAdjust = IsCvwPvSvDiff(); // 컨베이어 이동시 하드웨어 유효범위 체크 (true = 범위초과)
            var willAcwAdjust = IsAcwSvNotEqualsPv(); // 보조 컨베이어 옵션 사용시 하드웨어 유효범위 체크 (true = 범위초과)
            var willMultiStageRun = UseStepMode && !IsTmpInRange; // PLC 에서 _d42 영역에 값이 있고 온도가 정상범위면 true
            var exeStepRun = false;

            if (!willAsk)
            {
                if (isLoginProcessing && willCvwAdjust) // 로그인을 자동모드로 시작했는데 폭이 다르면 진입.
                {
                    var dlg = new MsgBox2("TSM Reflow", Langs.MESSAGE_Q_CHANGE_AUTO_MODE_WITH_CONVEYOR_WIDTH_ADJUST, Langs.B0001, Langs.BUTTON_AUTO_RUN, Langs.BUTTON_CANCEL);
                    var result = dlg.ShowDialog2(this);

                    if (result == Langs.B0001)
                        willCvwAdjust = true;
                    else if (result == Langs.BUTTON_AUTO_RUN)
                        willCvwAdjust = false;
                    else
                        return;
                }

                if (isLoginProcessing && willAcwAdjust)
                {
                    var dlg = new MsgBox2("TSM Reflow", Langs.M0001 + Langs.M0003, Langs.B0001, Langs.BUTTON_AUTO_RUN, Langs.BUTTON_CANCEL);
                    var result = dlg.ShowDialog2(this);

                    if (result == Langs.B0001)
                        willAcwAdjust = true;
                    else if (result == Langs.BUTTON_AUTO_RUN)
                        willAcwAdjust = false;
                    else
                        return;
                }

                if (!ConfirmMovingPsaSetupBeforeAutoRunIfNeeded())  // 범위 초과가 아니면 바로 수행
                    return;

                StartAutoRun(willCvwAdjust, willAcwAdjust, willMultiStageRun);
                return;
            }

            if (willMultiStageRun)
            {
                var type = AskExeStepRun();
                switch (type)
                {
                    case AutoRunType.STEP: exeStepRun = true; break;
                    case AutoRunType.BATCH: exeStepRun = false; break;
                    default: return;
                }

                if (willCvwAdjust)
                {
                    willCvwAdjust = AskWillAdjustCvw();
                }
                if (willAcwAdjust)
                {
                    willAcwAdjust = Show2Btn(Langs.M0001 + Langs.M0002);
                }
            }
            else if (willCvwAdjust || willAcwAdjust)
            {
                if (willCvwAdjust)
                {
                    var dlg = new MsgBox2("TSM Reflow", Langs.MESSAGE_Q_CHANGE_AUTO_MODE_WITH_CONVEYOR_WIDTH_ADJUST, Langs.B0001, Langs.BUTTON_AUTO_RUN, Langs.BUTTON_CANCEL);
                    var result = dlg.ShowDialog2(this);
                    if (result == Langs.B0001) willCvwAdjust = true;
                    else if (result == Langs.BUTTON_AUTO_RUN) willCvwAdjust = false;
                    else return;
                }
                if (willAcwAdjust)
                {
                    var dlg = new MsgBox2("TSM Reflow", Langs.M0001 + Langs.M0003, Langs.B0001, Langs.BUTTON_AUTO_RUN, Langs.BUTTON_CANCEL);
                    var result = dlg.ShowDialog2(this);
                    if (result == Langs.B0001) willAcwAdjust = true;
                    else if (result == Langs.BUTTON_AUTO_RUN) willAcwAdjust = false;
                    else return;
                }
            }
            else
            {
                if (!AskExeAutoRun())
                    return;
            }

            if (!ConfirmMovingPsaSetupBeforeAutoRunIfNeeded())
                return;

            // 실제 autoRun 동작 수행 구간 -> PLC 로 동작 수행
            StartAutoRun(willCvwAdjust, willAcwAdjust, exeStepRun);
        }

        private void StartAutoRun(bool willAdjustCvw, bool willAdjustAcw, bool willStepRun)
        {
            _isModeChanging = true;

            if (!_plcPort.SettingOK)
            {
                UpdateRunStateDisplay(RUN_AUTO);
                return;
            }
            if (willStepRun)
            {
                // 존 그룹별로 나누어서 켬
                StartStepRun1(willAdjustCvw, willAdjustAcw);
            }
            else
            {
                // 전체 히터를 한번에 킴
                StartAutoRun1(willAdjustCvw, willAdjustAcw);
            }
            if (_runState == RUN_CLEAN)
            {
                StopAutoClean(); // d39 때문에 순서가 바뀌면 안된다.
            }


            UpdateRunStateDisplay(RUN_AUTO);
            // 260116 대현

        }

        private void StartAutoRun1(bool willAdjustCvw, bool willAdjustAcw/*, bool restoreAutoClean = false*/)
        {
            _stepAutoRunPhase = -1;

            var numberOfEntireHeaters = PREF.Get().Options_OnlyUse1stCoolZone ?
                PREF.Get().IdxCoolZone + 1 :
                uiEntireGuages.Count;

            //var d39 = GetD39HEX(PV.Get.D39Writeonly, willAdjustCvw);
            var d39 = GetD39HEX(PLC.Get[DM.D39_SettingChanged], willAdjustCvw);
            var d40 = GetD40HEX(PLC.Get[DM.D40_SWITCH], willAdjustAcw || willAdjustCvw);
            //var d239 = GetD239_PsaFlowValveVoltage(true);
            var d1006 = GetN2QuickChargeValue(PREF.Get().SetN2QuickCharge && IsN2PvSpecOut);

            _plcPort?.ChangeAutoRun(numberOfEntireHeaters, d39, d40, /*d239,*/ d1006);
        }

        private string GetD40HEX(int d40, bool willAdjustAcw, bool is1stAutoRunStage = true)
        {
            if (willAdjustAcw && PREF.Get().IsDualAcwEnabled && is1stAutoRunStage)
            {
                if (CtrConveyorInfoView?.ACW_IsNotStandby(0) ?? false) d40 = d40.SetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                if (CtrConveyorInfoView?.ACW_IsNotStandby(1) ?? false) d40 = d40.SetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);

                return d40.ToHex();
            }

            return d40.ToHex();
        }

        private string GetD39HEX(int d39, bool willAdjustCvw, bool is1stAutoRunStage = true)
        {
            if (willAdjustCvw && CVW_NAMES?.Length > 0 && is1stAutoRunStage)
            {
                if (CtrConveyorInfoView?.IsNotCvwSvEqualPv(0) ?? false)
                    d39 = d39.SetBit(REF.D39.B04_CVW1_ACTIVATE_SWITCH);

                if (CtrConveyorInfoView?.IsNotCvwSvEqualPv(1) ?? false)
                    d39 = d39.SetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);

                return d39.ToHex();
            }

            return d39.ToHex();
        }

        private void ApplyUI_AutoRunMode()
        {
            if (ShouldApplyPsaSettingOnRunMode())
            {
                // 내장 PSA를 쓰는 경우에는 기존 AirError 계산 유지.
                // 외장 PSA만 쓰는 경우에는 PREF.Get().UsePSA가 false일 수 있으므로
                // Eco PSA 체크에 의존하지 않는다.
                if (PREF.Get().UsePSA)
                {
                    PV.Get.IsAirError = PV.Get.AirSv <= PV.Get.AirPv;
                }

                WritePLC_PSASettings();
            }

            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.SetTimeText("");
                UiMainMid_PnlModeAndTime.SetImage(Properties.Resources.auto);
            }

            txtRunState.Text = Langs.RUN_MODE_STATUS_AUTO;

            _topRunStateElapsedTimer.SetStopTimer = false;

            _midRunStateElapsedTimer.Enabled = true;

            _startDateTime = DateTime.Now;

            if (IsPlcComError || _plcPort.SettingOK)
            {
                Notice(Langs.MESSAGE_CHANGE_AUTO_MODE);
            }

            PV.Get.ReflowMode = REFLOW_MODE.AUTO;
        }

        private void ChangeAutoStop(bool showMessage = true)
        {
            var result = DialogResult.OK;
            if (showMessage)
            {
                var message = Langs.MESSAGE_Q_CHANGE_AUTOSTOP_MODE;
                result = System.Windows.Forms.MessageBox.Show(message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            }
            if (result != DialogResult.OK)
                return;

            _isModeChanging = true;

            if (_plcPort?.SettingOK == false)
            {
                UpdateRunStateDisplay(RUN_AUTOSTOP);
                return;
            }
            _plcPort?.ChangeAutoStop();
            if (_runState == RUN_CLEAN)
            {
                StopAutoClean();
            }
            UpdateRunStateDisplay(RUN_AUTOSTOP);
        }

        private void AutoStopCleanTimer_Tick(object sender, EventArgs e)
        {
            var isStopProcess = (_runState == RUN_AUTOSTOP || _runState == RUN_CLEAN);
            var now = DateTime.Now;
            var timeDiff = now - _startDateTime;
            var timeString = "";

            if (isStopProcess)
            {
                if (PREF.Get().TestModeActivated)
                {
                    timeDiff = TimeSpan.Zero;
                    _topRunStateElapsedTimer.Value = 0;
                }
                else
                {
                    timeDiff = _startTimeSpan - timeDiff;
                    _topRunStateElapsedTimer.Value = _topRunStateElapsedTimer.Maximum - (timeDiff.Seconds + timeDiff.Minutes * 60 + timeDiff.Hours * 3600);
                }
            }

            if (isStopProcess && timeDiff.TotalSeconds <= 0)
            {
                _midRunStateElapsedTimer.Enabled = false;

                if (_runState == RUN_AUTOSTOP)
                {
                    broadcastSocket?.SendCloseRPPM();
                    broadcastSocket?.SendCloseRTPM();
                    Close(false);
                }
                else if (_runState == RUN_CLEAN)
                {
                    //SetCleanAfterAction();
                }
            }

            timeString = string.Format("{0:00}:{1:00}:{2:00}", timeDiff.Hours, timeDiff.Minutes, timeDiff.Seconds);
            if (_topRunStateElapsedTimer != null) { _topRunStateElapsedTimer.Text = timeString; }
            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.SetTimeText(timeString);
                SMS_RealTimeData(timeString);
                this.WorkingTime = timeString;
            }
        }

        private void ShutdownPC()
        {
            try
            {
                if (PREF.Get().SetAutoStopAfterPcOff)
                {
                    System.Diagnostics.Process.Start("shutdown", "/s /t 3");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void StartStepRun1(bool willAdjustCvw, bool willAdjustAcw)
        {
            _stepAutoRunPhase = 0;

            // 앞단계 존이 설정 온도에 도달하면 다음 단계 히터 켬 -> 단계별 수행
            StartStepRun2(willAdjustCvw, willAdjustAcw);

            if (_d35.IsBitOn(REF.D35.B00_AUTO_RUN_SWITCH))
            {
                UpdateRunStateDisplay(RUN_AUTO);
            }
        }

        private void StartStepRun2(bool willAdjustCvw, bool willAdjustAcw)
        {
            if (_stepAutoRunPhase > -1 && !PV.Get.IsTempStabilized && REF.IsOn(_d42, REF.B05))
            {
                try
                {
                    int[][][] stepRunSettings = PREF.Get().SetHeaterSteps;
                    int stepRunType = PREF.Get().SetCurrentHeaterStep;

                    if (stepRunType >= 0 && GaugeHeatZone != null &&
                        stepRunSettings.Length > stepRunType && stepRunSettings[stepRunType].Length > _stepAutoRunPhase)
                    {
                        if (stepRunSettings != null)
                        {
                            StepRunPhaseZoneInfos.Clear();
                            PreStepRunPhaseZoneInfos.Clear();

                            bool isHeatingOff = false;
                            bool nextHeating = true;
                            for (int phase = 0; phase < _stepAutoRunPhase + 1; phase++)
                            {
                                if (stepRunSettings[stepRunType].Length > phase && stepRunSettings[stepRunType][phase] != null)
                                {
                                    for (int zone = 0; zone < stepRunSettings[stepRunType][phase].Length; zone++)
                                    {
                                        StepRunPhaseZoneInfos.Add(stepRunSettings[stepRunType][phase][zone]);
                                        if (phase < _stepAutoRunPhase)
                                        {
                                            PreStepRunPhaseZoneInfos.Add(stepRunSettings[stepRunType][phase][zone]);
                                            if (!isHeatingOff && !uiEntireGuages[stepRunSettings[stepRunType][phase][zone]].SetHeating)
                                            {
                                                isHeatingOff = true;
                                            }
                                            if (nextHeating && !uiEntireGuages[stepRunSettings[stepRunType][phase][zone]].IsTempOk())
                                            {
                                                nextHeating = false;
                                            }
                                        }
                                    }
                                }
                            }
                            if (isHeatingOff && PreStepRunPhaseZoneInfos.Count > 0)
                            {
                                //var d239_ = GetD239_PsaFlowValveVoltage(true);
                                var d1006_ = GetN2QuickChargeValue(PREF.Get().SetN2QuickCharge && IsN2PvSpecOut);
                                // 꺼진 히터에 대해 다시 heater를 on
                                _plcPort.ChangeStepRun(PreStepRunPhaseZoneInfos, null, null, /*d239_,*/ d1006_);
                                return;
                            }

                            if (!nextHeating)
                            {
                                return;
                            }

                            var is1stAutoRunStage = _stepAutoRunPhase == 0;
                            //var d39 = GetD39HEX(PV.Get.D39Writeonly, willAdjustCvw, is1stAutoRunStage);
                            var d39 = GetD39HEX(PLC.Get[DM.D39_SettingChanged], willAdjustCvw, is1stAutoRunStage);
                            var d40 = GetD40HEX(PLC.Get[DM.D40_SWITCH], willAdjustAcw || willAdjustCvw, is1stAutoRunStage);
                            //var d239 = GetD239_PsaFlowValveVoltage(true);
                            var d1006 = GetN2QuickChargeValue(PREF.Get().SetN2QuickCharge && IsN2PvSpecOut);

                            _plcPort.ChangeStepRun(StepRunPhaseZoneInfos, d39, d40, /*d239,*/ d1006);

                            bool IsComplete = _stepAutoRunPhase == stepRunSettings[stepRunType].Length - 1;

                            if (!IsComplete)
                            {
                                for (int ii = 0; ii < stepRunSettings[stepRunType].Length; ii++)
                                {
                                    if (_stepAutoRunPhase < ii)
                                    {
                                        bool b = stepRunSettings[stepRunType][ii] == null;
                                        if (!b)
                                        {
                                            IsComplete = false;
                                            break;
                                        }
                                        IsComplete = true;
                                    }
                                }
                            }
                            if (IsComplete)
                            {
                                _stepAutoRunPhase = -1;
                            }
                            else
                            {
                                _stepAutoRunPhase++;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
            else
            {
                // Auto Run
                for (int i = 0; i < uiEntireGuages.Count; i++)
                {
                    if (!uiEntireGuages[i].SetHeating)
                    {
                        var numberOfEntireHeaters = PREF.Get().Options_OnlyUse1stCoolZone ?
                            PREF.Get().IdxCoolZone + 1 :
                            uiEntireGuages.Count;
                        //var d239 = GetD239_PsaFlowValveVoltage(true);
                        var d1006 = GetN2QuickChargeValue(PREF.Get().SetN2QuickCharge && IsN2PvSpecOut);

                        _plcPort.ChangeAutoRun(numberOfEntireHeaters, null, null, /*d239,*/ d1006);

                        return;
                    }
                }
            }
        }


        private TsmReference.UserDialogs.SmemaView uiSmemaView;

        private void InitializeUI_SMEMA()
        {
            if (uiSMEMA == null)
            {
                uiSMEMA = new ToolStripLabel[4];
                for (int i = 0; i < uiSMEMA.Length; i++)
                {
                    if (uiSMEMA[i] == null)
                    {
                        uiSMEMA[i] = new ToolStripLabel()
                        {
                            Visible = false,
                            Text = "X",
                            Font = new Font("Malgun Gothic", 16, FontStyle.Bold),
                            TextAlign = ContentAlignment.MiddleCenter,
                            ForeColor = Color.Black,
                            BackColor = Color.Red,
                            ToolTipText = $"SMEMA Lane {1 + i}",
                            AutoSize = false,
                            Size = new Size(40, 35),
                            Margin = new Padding(2),
                        };
                        if (!uiMainToolStrip.Items.Contains(uiSMEMA[i]))
                        {
                            uiMainToolStrip.Items.Add(uiSMEMA[i]);
                        }
                    }
                }
            }

            for (int i = 0; i < uiSMEMA?.Length; i++)
            {
                if (uiSMEMA[i] == null) continue;
                uiSMEMA[i].Visible = i < PREF.Get().SetPWBMonitor ? PREF2.Get.EnableDisplay_SMEMA : false;
            }

            if (PREF2.Get.EnableDisplay_SMEMA)
            {
                if (uiSmemaView == null)
                {
                    uiSmemaView = new TsmReference.UserDialogs.SmemaView(PREF2.Get.CountLane, true);
                    uiSmemaView.Show(this);
                }
            }
        }

        private void DisposeUI_SMEMA()
        {
            if (uiSMEMA != null)
            {
                for (int i = 0; i < uiSMEMA?.Length; i++)
                {
                    if (uiSMEMA[i] != null)
                    {
                        if (uiMainToolStrip.Items.Contains(uiSMEMA[i]))
                        {
                            uiMainToolStrip.Items.Remove(uiSMEMA[i]);
                        }
                        uiSMEMA[i].Dispose();
                        uiSMEMA[i] = null;
                    }
                }
                uiSMEMA = null;
            }

            if (uiSmemaView != null)
            {
                uiSmemaView.Close();
                uiSmemaView.Dispose();
                uiSmemaView = null;
            }
        }

        private void UpdateUI_SMEMA(int d1206)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new TDelegate<int>(UpdateUI_SMEMA), d1206);
            }
            else
            {
                var smemaLane1 = d1206.IsBitOn(08);
                var smemaLane2 = d1206.IsBitOn(09);
                var smemaLane3 = d1206.IsBitOn(10);
                var smemaLane4 = d1206.IsBitOn(11);

                for (int i = 0; i < uiSMEMA?.Length; i++)
                {
                    if (uiSMEMA[i] == null)
                        continue;
                    var on = d1206.IsBitOn(8 + i);
                    uiSMEMA[i].BackColor = on ? Color.ForestGreen : Color.Red;
                    uiSMEMA[i].ForeColor = on ? Color.White : Color.Black;
                    uiSMEMA[i].Text = on ? "O" : "X";

                    if (PREF2.Get.EnableDisplay_SMEMA) uiSmemaView?.SetOn(i, on);
                }

            }
        }

        private readonly Font _defaultFont = new Font("맑은 고딕", 9, FontStyle.Bold);
        private string workingTime = "";
        private System.Windows.Forms.Timer _smsSendTimer;
        private opt.RMS.SmsLinker smsLinker;
        private ToolStripButton uiSmsComBtn;
        private string _oldAlarmMsg;

        private void InitializeProcess_SMS()
        {
            if (PREF.Get().useRMS)
            {
                InitializeUiSmsSettingButton();
                InitializeSmsLinker();
                InitializeSmsSendTimer();
            }
            else
            {
                DisposeSmsSendTimer();
                DisposeSmsLinker();
                DisposeUiSmsSettingButton();
            }
        }
        private void InitializeUiSmsSettingButton()
        {
            if (uiSmsComBtn == null)
            {
                uiSmsComBtn = new ToolStripButton()
                {
                    Alignment = ToolStripItemAlignment.Right,
                    AutoSize = false,
                    Size = new Size(uiMainToolStrip.Height, uiMainToolStrip.Height),
                    BackgroundImage = Properties.Resources.sms_off,
                    BackgroundImageLayout = ImageLayout.Stretch,
                    ToolTipText = "Click to show the connection settings dialog of SMS(Smart Management System)."
                };
                uiSmsComBtn.Click += uiSmsComBtn_Click;
                uiMainToolStrip.Items.Add(uiSmsComBtn);
            }
        }
        private void InitializeSmsLinker()
        {
            if (smsLinker == null)
            {
                smsLinker = new opt.RMS.SmsLinker(this);
                smsLinker.Connected += smsLinker_Connected;
                smsLinker.Received += smsLinker_Received;
                smsLinker.Sent += smsLinker_Sent;
                smsLinker.Start();
            }
        }
        private void InitializeSmsSendTimer()
        {
            if (_smsSendTimer == null)
            {
                _smsSendTimer = new System.Windows.Forms.Timer();
                _smsSendTimer.Interval = 2000;
                _smsSendTimer.Tick += delegate { SMS_SendReflowData(DateTime.Now); };
                //_smsSendTimer.Tick += delegate { SMS_TMPChanged(); };
                _smsSendTimer.Start();
            }
        }

        private void DisposeUiSmsSettingButton()
        {
            if (uiSmsComBtn == null)
                return;

            uiMainToolStrip.Items.Remove(uiSmsComBtn);
            uiSmsComBtn.Dispose();
            uiSmsComBtn = null;
        }
        private void DisposeSmsLinker()
        {
            if (smsLinker != null)
            {
                smsLinker.Stop();
                smsLinker.Dispose();
                smsLinker = null;
            }
        }
        private void DisposeSmsSendTimer()
        {
            if (_smsSendTimer != null)
            {
                _smsSendTimer.Stop();
                _smsSendTimer.Dispose();
                _smsSendTimer = null;
            }
        }

        private void smsLinker_Sent(object s, params object[] e)
        {

        }
        private void smsLinker_Received(object s, params object[] e)
        {
            if ((e[0] is THeader.Mode head) && (e[1] is string message))
            {
                switch (head)
                {
                    case THeader.Mode.Alarm:
                        break;

                    case THeader.Mode.Command:
                        {
                            var cmd = TPacket<TCommand>.Parse(message);
                            SmsLinker_CommandReceived(cmd.Command, cmd.ModelName);
                        }
                        break;

                    case THeader.Mode.ReflowData:
                        break;

                    case THeader.Mode.RtpmData:
                        break;

                    case THeader.Mode.RppmData:
                        break;

                    case THeader.Mode.TProfilerData:
                        break;

                    case THeader.Mode.CreatingRecipeFile:
                        {
                            var recipeCreate = TPacket<TMsgRecipeCreate>.Parse(message);
                            ExeCreatingRecipeFile(recipeCreate.GetJobData(), recipeCreate.FileName);
                        }
                        break;

                    case THeader.Mode.ModifyingRecipeFile:
                        {
                            var recipeModify = TPacket<TMsgRecipeModify>.Parse(message);
                            ExeModifyingRecipeFile(recipeModify.GetJobData(), recipeModify.FileName);
                        }
                        break;

                    case THeader.Mode.ReflowSetting:
                        {
                            var reflowSetting = TPacket<TMsgReflowSetting>.Parse(message);
                            ExeReflowSetting(reflowSetting.GetJobData(), reflowSetting.FileName);
                        }
                        break;

                    default:
                        break;
                }
            }
        }
        private void smsLinker_Connected(object arg1, params object[] args2)
        {
            bool connected = (bool)args2[0];
            if (connected)
            {
                uiSmsComBtn_ChangeStatus(true);
                smsLinker?.Send(GetReflowState(DateTime.Now));
            }
            else
            {
                uiSmsComBtn_ChangeStatus(false);
            }
        }

        private void SmsLinker_CommandReceived(TCommand.CmdMode cmd, string recipeList)
        {
            switch (cmd)
            {
                case TCommand.CmdMode.AutoStart:
                    ExecuteAutoRunForSmsLinker();
                    //mmiLogger.Info( "[SMS] Auto Run => by RMS." );
                    break;

                case TCommand.CmdMode.AutoStop:
                    ExecuteAutoStop();
                    //mmiLogger.Info( "[SMS] Auto Stop => by RMS." );
                    break;

                case TCommand.CmdMode.Manual:
                    ExecuteManualRunForSmsLinker();
                    //mmiLogger.Info( "[SMS] Manual Run => by RMS." );
                    break;

                case TCommand.CmdMode.Stop:
                    ExecuteManualStop();
                    //mmiLogger.Info( "[SMS] Manual Stop => by RMS." );
                    break;

                case TCommand.CmdMode.Bypass:
                    ChangeBypass(false);
                    //mmiLogger.Info( "[SMS] Bypass => by RMS." );
                    break;

                case TCommand.CmdMode.ModelChange:
                    RecipeChange(Path.Combine(Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName), recipeList));
                    //mmiLogger.Info( "[SMS] Change Job => by RMS." );
                    break;

                case TCommand.CmdMode.DeleteRecipe:
                    ExeDeletingRecipeFile(recipeList);
                    //mmiLogger.Info( "[SMS] Delete Job => by RMS." );
                    break;

                case TCommand.CmdMode.RequestModels:
                    SMS_SendModelList();
                    //mmiLogger.Info( "[SMS] Request Jobs => by RMS." );
                    break;

                case TCommand.CmdMode.RequestRecipeCreatingInfo:
                    ExeSendingRecipeCreatingInfo();
                    //mmiLogger.Info( "[SMS] Request Recipe Creating Info. => by RMS." );
                    break;

                case TCommand.CmdMode.RequestRecipeFileData:
                    ExeSendingRecipeData(recipeList);
                    //mmiLogger.Info( "[SMS] Request Recipe File Data. => by RMS." );
                    break;
            }
        }


        private void uiSmsComBtn_ChangeStatus(bool conn)
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    if (uiSmsComBtn == null)
                        return;

                    if (conn)
                    {
                        //uiSmsComBtn.Text = "SMS [ON] ";
                        //uiSmsComBtn.BackColor = Color.LightGreen;
                        //uiSmsComBtn.ForeColor = Color.Black;
                        uiSmsComBtn.BackgroundImage = Properties.Resources.sms_on;
                    }
                    else
                    {
                        //uiSmsComBtn.Text = "SMS [OFF]";
                        //uiSmsComBtn.BackColor = Color.LightCoral;
                        //uiSmsComBtn.ForeColor = Color.White;
                        uiSmsComBtn.BackgroundImage = Properties.Resources.sms_off;
                    }
                }));
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void uiSmsComBtn_Click(object sender, EventArgs e)
        {
            if (!Login.LoginForm.Login || PREF.Get().SetUserType != Login.LoginForm.USERTYPE_MANAGER)
                return;

            opt.RMS.SmsLinkerSettingDialog form = new opt.RMS.SmsLinkerSettingDialog(smsLinker == null ? 0 : smsLinker.Port);
            form.Restart += delegate { smsLinker.Restart(); };
            form.Apply += new TEvent((s, port) => { smsLinker?.Restart((int)port[0]); });
            form.ShowDialog();
        }

        private void nitrogenPanel_ModeChanged(object s, EventArgs e)
        {
            SMS_AIRChanged();
        }

        private TReflowData GetReflowState(DateTime time)
        {
            return new TReflowData
            {
                EndIP = PREF.Get().SMS_ServerIP,
                Date = time,
                WorkTime = this.WorkingTime,
                UserID = this.UserID,
                UserLV = this.UserLv,
                JobName = this.JobName,
                Barcode = this.plcReadingBarcode[0],
                RunState = this.RunState,

                PcbInCount = this.PcbInCount,
                PcbOutCount = this.PcbOutCount,
                PcbStopTime = PV.Get.D286PcbStopErrorCheckTime/*this.PcbStopCheckTime*/,

                CurPower = this.CurPower,
                AccPower = this.AccPower,

                CurFlow = this.CurFlow,
                AccFlow = this.AccFlow,

                AirType = this.AirMode,
                AirUnit = this.NitrogenUnit,
                AirPv = PV.Get.AirPv,
                AirSv = PV.Get.AirSv,

                CvsPv = CVS_NAMES.Length == 1 && CVW_NAMES.Length == 2 ? $"{this.ConveyorSpeedPv},{this.ConveyorSpeedPv}" : this.ConveyorSpeedPv,
                CvsSv = CVS_NAMES.Length == 1 && CVW_NAMES.Length == 2 ? $"{this.ConveyorSpeedSv},{this.ConveyorSpeedSv}" : this.ConveyorSpeedSv,
                CvsUnit = this.ConveyorSpeedUnit,

                CvwNo = this.CvwNo,
                CvwPv = this.ConveyorWidthPv,
                CvwSv = this.ConveyorWidthSv,
                CvwUnit = this.ConveyorWidthUnit,

                BlowPv = this.InverterPv,
                BlowSv = this.InverterSv,
                BlowUnit = this.InverterUnit,
                BlowNames = this.BlowNames,

                HeatNo = this.HeatNo,
                CoolNo = this.CoolNo,
                Sv = this.ZoneSv,
                Pv = this.ZonePv,

                Stabilizing = this.StabilizingAndReadyOn,
                Lamp = this.LampStatus,
            };
        }

        private string[] GetModelListWithExt()
        {
            string directory = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
            string[] files = Directory.GetFiles(directory, "*" + REF.JOB_FILE_EXTENSION);

            if (files.IsNull())
                return null;
            if (files.Length < 1)
                return null;

            string[] fileList = new string[files.Length];

            for (int i = 0; i < files.Length; ++i)
            {
                fileList[i] = Path.GetFileName(files[i]);
            }

            return fileList;
        }

        /*****************************************************************************/

        private void ExeReflowSetting(JOB jobData, string fileNameWithoutExt)
        {
            //mmiLogger.Info( $"[SMS] Changing the reflow setting. [{fileNameWithoutExt}] \r\n {jobData.ToJson()}" );
            try
            {
                var recipeDirPath = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
                var recipeFilePath = Path.Combine(recipeDirPath, fileNameWithoutExt) + REF.JOB_FILE_EXTENSION;

                // Recipe Change.
                JOB.Load(recipeFilePath);

                JOB.Buf.Heaters = jobData.Heaters;
                JOB.Buf.UpperTmpErrs = jobData.UpperTmpErrs;
                JOB.Buf.LowerTmpErrs = jobData.LowerTmpErrs;
                JOB.Buf.Inverters = jobData.Inverters;
                JOB.Buf.CvSpeeds = jobData.CvSpeeds;
                JOB.Buf.CvWidths = jobData.CvWidths;
                JOB.Buf.AirType = jobData.AirType;
                JOB.Buf.AirUnit = jobData.AirUnit;
                JOB.Buf.AirValue = jobData.AirValue;
                JOB.Buf.SmemaInterval = jobData.SmemaInterval;

                JOB.Save(recipeFilePath);


                // Change
                RecipeChange(recipeFilePath);

                // Sending reply.
                var message = new TMSgReflowSettingReply()
                {
                    EndIP = PREF.Get().SMS_ServerIP,
                    ACK = true,
                };
                smsLinker?.Send(message);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                var message = new TMSgReflowSettingReply()
                {
                    EndIP = PREF.Get().SMS_ServerIP,
                    ACK = false,
                };
                smsLinker?.Send(message);
            }
        }

        /*****************************************************************************/

        private void ExeSendingRecipeCreatingInfo()
        {
            //mmiLogger.Info( $"[SMS] Sending Recipe Creating Info." );

            var ivtUnit = PREF.Get().GetBlowerUnitString() == "HZ" ? BMS_UNIT.HZ : BMS_UNIT.RPM;

            var cvsUnit = PREF.Get().GetCvsUnitString() == "mm" ? CVS_UNIT.MM :
                    PREF.Get().GetCvsUnitString() == "Cm" ? CVS_UNIT.CM :
                    PREF.Get().GetCvsUnitString() == "M" ? CVS_UNIT.M :
                    CVS_UNIT.INCH;

            var message = new TMsgRecipeCreatingInfo()
            {
                EndIP = PREF.Get().SMS_ServerIP,
                NumHeatZones = PREF.Get().SetZoneNo,
                NumCoolZones = PREF.Get().SetCoolNo,
                EntryZoneEnabled = PREF.Get().SetFrontZoneUse,
                CoolZonesEnabled = PREF.Get().SetCoolZoneUse,
                IvtUnit = ivtUnit,
                CvsUnit = cvsUnit
            };
            smsLinker?.Send(message);
        }

        private void ExeCreatingRecipeFile(JOB jobData, string fileNameWithoutExt)
        {
            //mmiLogger.Info( $"[SMS] Creating Recipe File. [{fileNameWithoutExt}] \r\n {jobData.ToJson()}" );
            try
            {
                // Saving the recipe data.
                var recipeDirPath = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
                var recipeFilePath = Path.Combine(recipeDirPath, fileNameWithoutExt) + REF.JOB_FILE_EXTENSION;
                JOB.SetRecipeData(jobData);
                JOB.Save(recipeFilePath);


                // Sending reply.
                var message = new TMsgRecipeCreateReply()
                {
                    EndIP = PREF.Get().SMS_ServerIP,
                    ACK = true
                };
                smsLinker?.Send(message);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                var message = new TMsgRecipeCreateReply()
                {
                    EndIP = PREF.Get().SMS_ServerIP,
                    ACK = false
                };
                smsLinker?.Send(message);
            }
        }

        private void ExeSendingRecipeData(string fileNameWithoutExt)
        {
            //mmiLogger.Info( $"[SMS] Sending Recipe Data. [{fileNameWithoutExt}]" );
            try
            {
                // Loading the recipe data.
                var recipeDirPath = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
                var recipeFilePath = Path.Combine(recipeDirPath, fileNameWithoutExt) + REF.JOB_FILE_EXTENSION;
                JOB.Load(recipeFilePath);

                // Sending the recipe data.
                var cvsUnit = PREF.Get().GetCvsUnitString() == "mm" ? CVS_UNIT.MM :
                    PREF.Get().GetCvsUnitString() == "Cm" ? CVS_UNIT.CM :
                    PREF.Get().GetCvsUnitString() == "M" ? CVS_UNIT.M :
                    CVS_UNIT.INCH;
                var message = new TMsgRecipeData()
                {
                    EndIP = PREF.Get().SMS_ServerIP,
                    FileName = fileNameWithoutExt,
                    NumHeatZones = PREF.Get().SetZoneNo,
                    NumCoolZones = PREF.Get().SetCoolNo,
                    EntryZoneEnabled = PREF.Get().SetFrontZoneUse,
                    CoolZonesEnabled = PREF.Get().SetCoolZoneUse,
                    IvtUnit = PREF.Get().GetBlowerUnitString() == "HZ" ? BMS_UNIT.HZ : BMS_UNIT.RPM,
                    CvsUnit = cvsUnit
                };
                message.SetJobData(JOB.Buf);

                smsLinker?.Send(message);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void ExeModifyingRecipeFile(JOB jobData, string fileNameWithoutExt)
        {
            //mmiLogger.Info( $"[SMS] Modifying Recipe File. [{fileNameWithoutExt}] \r\n {jobData.ToJson()}" );
            try
            {
                // Overwriting the recipe data.
                var recipeDirPath = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
                var recipeFilePath = Path.Combine(recipeDirPath, fileNameWithoutExt) + REF.JOB_FILE_EXTENSION;
                JOB.SetRecipeData(jobData);
                JOB.Save(recipeFilePath);


                // Sending reply.
                var message = new TMSgRecipeModifyReply()
                {
                    EndIP = PREF.Get().SMS_ServerIP,
                    ACK = true,
                };
                smsLinker?.Send(message);
            }
            catch (Exception ex)
            {
                //mmiLogger.Error( ex );
                var message = new TMSgRecipeModifyReply()
                {
                    EndIP = PREF.Get().SMS_ServerIP,
                    ACK = false,
                };
                smsLinker?.Send(message);
            }
        }

        private void ExeDeletingRecipeFile(string recipeNameWithExt)
        {
            string filePath = Path.GetDirectoryName(Application.ExecutablePath) + "\\Job\\" + recipeNameWithExt; // "recipeName" included the extention of '.tsm'. 

            if (!System.IO.File.Exists(filePath))
                return;

            System.IO.File.Delete(filePath);

            //OutputLog( "Delete the recipe what file path is {0}.", filePath );
            //mmiLogger.Info( $"[SMS] Delete the recipe what file path is {filePath}." );
        }

        /*****************************************************************************/

        private void ExecuteAutoRunForSmsLinker()
        {
            if (IsPlcComError == false && _plcPort.IsEmptyWriteCommands() == false)
                return;

            ChangeReflowMode(REFLOW_MODE.AUTO);
        }

        private void ExecuteManualRunForSmsLinker()
        {
            if (IsPlcComError == false && _plcPort.IsEmptyWriteCommands() == false)
            {
                return;
            }

            ChangeManualRun();
        }

        private void ExecuteBypass()
        {
            //if (!this.rs232CommunicationError && !nserial.IsEmptyWriteCommands())
            //    return;

            //this._bChangeMode = true;
            //this.RUN_BYPASS = true;
            //this._bChangeByPass = true;

            //if (nserial.SettingOK) {
            //    WriteLog_Debug( "[BY PASS 모드 By MMI]" );

            //    nserial.ByPassAction();
            //} else {
            //    ChangeRunMode( RUN_STOP );
            //}
            ChangeBypass(false);
        }

        private void ExecuteManualStop()
        {
            if (!IsPlcComError && !_plcPort.IsEmptyWriteCommands())
                return;

            ChangeStop(false);
        }

        private void ExecuteAutoStop()
        {
            //Console.WriteLine( "자동정지모드" );
            //mmiLogger.Info( "[SMS] Auto stop mode changed." );

            if (!IsPlcComError && !_plcPort.IsEmptyWriteCommands()) return;

            bool showMessage = false;
            ChangeAutoStop(showMessage);
        }

        /*****************************************************************************/

        private void SMS_SendReflowData(DateTime currentTime)
        {
            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(GetReflowState(currentTime));
            }
        }

        private void SMS_RealTimeData(string time)
        {
            Task.Factory.StartNew(delegate
            {
                if (workingTime.Equals(time))
                    return;

                workingTime = time;

                var realTime = new TMsg_RealTime
                {
                    EndIP = PREF.Get().SMS_ServerIP,
                    RunState = this.RunState,
                    WorkTime = workingTime,
                    Lamp = this.LampStatus
                };

                smsLinker?.Send(realTime);

                if (_mobileMode != MobileMode.Background)
                {
                    _mobileLinker?.Send(realTime);
                }
            });
        }

        private void SMS_SendAlarm(string message)
        {
            //Logger.Info($"[SMS] SEND ALARM.");

            if (message.IsNullOrEmpty())
            {
                message = "ALARM CLEAR";
            }
            message = message.Replace("\r\n", ",");

            if (_oldAlarmMsg != message)
            {
                _oldAlarmMsg = message;

                var alarm = new TAlarm
                {
                    Date = DateTime.Now,
                    EndIP = PREF.Get().SMS_ServerIP,
                    Lamp = this.LampStatus,
                    Msg = message
                };

                if (smsLinker != null && smsLinker.IsConnected)
                {
                    smsLinker.Send(alarm);
                }

                if (_mobileLinker != null && _mobileLinker.Connected)
                {
                    _mobileLinker.Send(alarm);
                }

                //mmiLogger.Info( $"{alarm.ToJson()}" );
            }
        }

        private void SMS_SendModelList()
        {
            //Logger.Info("[SMS] SEND INFO - MODEL LIST.");

            var models = new TModelList();
            models.EndIP = PREF.Get().SMS_ServerIP;
            models.SetModelList(this.GetModelListWithExt());

            if (smsLinker != null)
            {
                smsLinker.Send(models);
            }

            //mmiLogger.Info( $"{models.ToJson()}" );
        }

        private void SMS_UserChanged()
        {
            //Logger.Info("[SMS] SEND USER.");

            TMsg_User changedUser = new TMsg_User(PREF.Get().SMS_ServerIP)
            {
                UserID = this.UserID,
                UserLv = this.UserLv
            };

            if (_mobileLinker != null && _mobileMode != MobileMode.Background && _mobileLinker.Connected)
            {
                _mobileLinker.Send(changedUser);
            }

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(changedUser);
            }

            //mmiLogger.Info( $"{changedUser.ToJson()}" );
        }

        private void SMS_RecipeChanged()
        {
            //Logger.Info("[SMS] SEND JOB.");

            //if(_FDC2 != null)
            //{
            //    _FDC2.Job = this.JobName;
            //}

            TMsg_JobName changedRecipeName = new TMsg_JobName(PREF.Get().SMS_ServerIP)
            {
                JobName = this.JobName
            };

            if (_mobileLinker != null && _mobileLinker.Connected && _mobileMode != MobileMode.Background)
            {
                _mobileLinker.Send(changedRecipeName);
            }

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(changedRecipeName);
            }

            //mmiLogger.Info( $"{changedRecipeName.ToJson()}" );
        }

        private void SMS_BarcodeChanged()
        {
            //Logger.Info("[SMS] SEND BARCODE.");

            TMsg_Barcode changedBarcode = new TMsg_Barcode(PREF.Get().SMS_ServerIP)
            {
                Barcode = this.plcReadingBarcode[0]
            };

            if (_mobileLinker != null && _mobileLinker.Connected && _mobileMode != MobileMode.Background)
            {

                _mobileLinker.Send(changedBarcode);
            }

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(changedBarcode);
            }

            //mmiLogger.Info( $"{changedBarcode.ToJson()}" );
        }

        private void SMS_PCBChanged()
        {
            //Logger.Info("[SMS] SEND INFO - PCB COUNT.");

            TMsg_PCB changedPcbCnt = new TMsg_PCB(PREF.Get().SMS_ServerIP)
            {
                PcbInCount = this.PcbInCount,
                PcbOutCount = this.PcbOutCount,
                PcbStopTime = PV.Get.D286PcbStopErrorCheckTime/*this.PcbStopCheckTime*/,
            };

            if (_mobileLinker != null && _mobileLinker.Connected && _mobileMode != MobileMode.Background)
            {
                _mobileLinker.Send(changedPcbCnt);
            }

            if (smsLinker != null && smsLinker.IsConnected)
            {
                smsLinker.Send(changedPcbCnt);
            }

            //mmiLogger.Info( $"{changedPcbCnt.ToJson()}" );
        }

        private void SMS_ConsumptionPowerChanged()
        {
            //Logger.Info("[SMS] SEND POWER.");

            TMsg_Power data = new TMsg_Power(PREF.Get().SMS_ServerIP)
            {
                CurPower = this.CurPower,
                AccPower = this.AccPower
            };

            //_sndMsgStackHandle[RT_MSG_TYPE.PWR].Enqueueing(data);
            smsLinker?.Send(data);

            //mmiLogger.Info( $"{data.ToJson()}" );
        }

        private void SMS_ConsumptionFlowrateChanged()
        {
            //Logger.Info("[SMS] SEND INFO - FLOW.");

            TMsg_Flow data = new TMsg_Flow(PREF.Get().SMS_ServerIP)
            {
                CurFlow = this.CurFlow,
                AccFlow = this.AccFlow
            };

            //_sndMsgStackHandle[RT_MSG_TYPE.FLW].Enqueueing(data);
            smsLinker?.Send(data);

            //mmiLogger.Info( $"{data.ToJson()}" );
        }

        private void SMS_TMPChanged()
        {
            //Logger.Info("[SMS] SEND INFO - TEMP.");

            var data = new TMsg_HEAT(PREF.Get().SMS_ServerIP)
            {
                HeatNo = this.HeatNo,
                CoolNo = this.CoolNo,
                Sv = this.ZoneSv,
                Pv = this.ZonePv,
            };

            //_sndMsgStackHandle[RT_MSG_TYPE.TMP].Enqueueing(data);
            smsLinker?.Send(data);

            //mmiLogger.Info( $"{data.ToJson()}" );
        }

        private void SMS_BMSChanged()
        {
            //Logger.Info("[SMS] SEND INFO - BMS");

            TMsg_BMS data = new TMsg_BMS(PREF.Get().SMS_ServerIP)
            {
                BlowPv = this.InverterPv,
                BlowSv = this.InverterSv,
                BlowUnit = this.InverterUnit,
                BlowNames = this.BlowNames,
            };

            //_sndMsgStackHandle[RT_MSG_TYPE.BMS].Enqueueing(data);
            smsLinker?.Send(data);

            //mmiLogger.Info( $"{data.ToJson()}" );
        }

        private void SMS_CVSChanged()
        {
            //Logger.Info("[SMS] SEND INFO - CVS.");
            var data = new TMsg_CVS(PREF.Get().SMS_ServerIP);

            data.CvsPv = CVS_NAMES.Length == 1 && CVW_NAMES.Length == 2 ? $"{this.ConveyorSpeedPv},{this.ConveyorSpeedPv}" : this.ConveyorSpeedPv;
            data.CvsSv = CVS_NAMES.Length == 1 && CVW_NAMES.Length == 2 ? $"{this.ConveyorSpeedSv},{this.ConveyorSpeedSv}" : this.ConveyorSpeedSv;
            data.CvsUnit = this.ConveyorSpeedUnit;

            //_sndMsgStackHandle[RT_MSG_TYPE.CVS].Enqueueing(data);
            smsLinker?.Send(data);

            //mmiLogger.Info( $"{data.ToJson()}" );
        }

        private void SMS_CVWChanged()
        {
            //Logger.Info("[SMS] SEND INFO - CVW.");

            TMsg_CVW data = new TMsg_CVW(PREF.Get().SMS_ServerIP)
            {
                CvwNo = this.CvwNo,
                CvwPv = this.ConveyorWidthPv,
                CvwSv = this.ConveyorWidthSv,
                CvwUnit = this.ConveyorWidthUnit,
            };

            //_sndMsgStackHandle[RT_MSG_TYPE.CVW].Enqueueing(data);
            smsLinker?.Send(data);

            //mmiLogger.Info( $"{data.ToJson()}" );
        }

        private void SMS_AIRChanged()
        {
            //Logger.Info("[SMS] SEND INFO - AIR.");

            TMsg_Air data = new TMsg_Air(PREF.Get().SMS_ServerIP)
            {
                AirType = this.AirMode,
                AirUnit = this.NitrogenUnit,
                AirPv = PV.Get.AirPv,
                AirSv = PV.Get.AirSv,
            };

            //_sndMsgStackHandle[RT_MSG_TYPE.AIR].Enqueueing(data);
            smsLinker?.Send(data);

            //mmiLogger.Info( $"{data.ToJson()}" );
        }

        public enum MobileMode { Foreground, Background }
        private MobileMode _mobileMode = MobileMode.Background;
        private ToolStripButton uiMobileLinkStateButton;
        private opt.TMS.MobileLinker _mobileLinker;
        private System.Windows.Forms.Timer _mobileLinkerSendTimer;
        private bool _mobileLinked = false;

        private void InitializeProcess_MOBILE()
        {
            if (PREF.Get().useTMS)
            {
                InitializeMobileLinkerStateButton();
                InitializeMobileLinker();
                InitializeMobileLinkerSendTimer();
            }
            else
            {
                DisposeMobileLinkerSendTimer();
                DisposeMobileLinker();
                DisposeMobileLinkerStateButton();
            }
        }

        private void InitializeMobileLinker()
        {
            _mobileMode = MobileMode.Background;

            if (_mobileLinker == null)
            {
                _mobileLinker = new opt.TMS.MobileLinker(this);
                _mobileLinker.Linked += MobileLinker_Linked;
                _mobileLinker.Received += MobileLinker_DataReceived;
                _mobileLinker.ModeChanged += MobileLinker_ModeChanged;
                _mobileLinker.Listen();
            }
        }
        private void DisposeMobileLinker()
        {
            if (_mobileLinker != null)
            {
                _mobileLinker.Close();
                _mobileLinker.Dispose();
                _mobileLinker = null;
            }
        }

        private void InitializeMobileLinkerSendTimer()
        {
            if (_mobileLinkerSendTimer == null)
            {
                _mobileLinkerSendTimer = new System.Windows.Forms.Timer();
                _mobileLinkerSendTimer.Interval = 3000;
                _mobileLinkerSendTimer.Tick += MobileLinkerSendTimer_Tick;
                _mobileLinkerSendTimer.Enabled = true;
            }
        }
        private void DisposeMobileLinkerSendTimer()
        {
            if (_mobileLinkerSendTimer != null)
            {
                _mobileLinkerSendTimer.Enabled = false;
                _mobileLinkerSendTimer.Tick -= MobileLinkerSendTimer_Tick;
                _mobileLinkerSendTimer = null;
            }
        }

        private void InitializeMobileLinkerStateButton()
        {
            if (uiMobileLinkStateButton == null)
            {
                uiMobileLinkStateButton = new ToolStripButton()
                {
                    AutoSize = false,
                    Size = new Size(uiMainToolStrip.Height, uiMainToolStrip.Height),
                    Font = _defaultFont,
                    BackgroundImageLayout = ImageLayout.Stretch,
                    BackgroundImage = Properties.Resources.mobile_off,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    BackColor = Color.LightBlue,
                    Alignment = ToolStripItemAlignment.Right,
                    ToolTipText = "Click to show the connection settings dialog of SMS Mobile."
                };
                uiMobileLinkStateButton.Click += UiMobileLinkStateButton_Click;
                uiMainToolStrip.Items.Add(uiMobileLinkStateButton);
            }
        }
        private void DisposeMobileLinkerStateButton()
        {
            if (uiMobileLinkStateButton != null)
            {
                if (uiMainToolStrip.Items.Contains(uiMobileLinkStateButton))
                    uiMainToolStrip.Items.Remove(uiMobileLinkStateButton);
                uiMobileLinkStateButton.Dispose();
                uiMobileLinkStateButton = null;
            }
        }

        private void MobileLinker_Linked(object s, bool connected)
        {
            if (connected)
            {
                NotifyMobileLinkState(true);
            }
            else
            {
                NotifyMobileLinkState(false);
            }
        }
        private void MobileLinker_ModeChanged(object s, bool isForeground)
        {
            if (isForeground)
            {
                _mobileMode = MobileMode.Foreground;
                _mobileLinker?.Send(GetReflowState(DateTime.Now));
            }
            else
            {
                _mobileMode = MobileMode.Background;
            }
        }
        private void MobileLinker_DataReceived(object s, TCommand.CmdMode command, string modelList)
        {
            switch (command)
            {
                case TCommand.CmdMode.AutoStart:
                    ExecuteAutoRunForSmsLinker();
                    //mmiLogger.Info("[SMS] Auto Run => by RMS.");
                    break;

                case TCommand.CmdMode.AutoStop:
                    ExecuteAutoStop();
                    //mmiLogger.Info("[SMS] Auto Stop => by RMS.");
                    break;
            }
        }

        private void MobileLinkerSendTimer_Tick(object s, EventArgs ea)
        {
            if (_mobileLinker != null && _mobileLinker.Connected && _mobileMode == MobileMode.Foreground)
            {
                _mobileLinker.Send(GetReflowState(DateTime.Now));
            }
        }

        private void UiMobileLinkStateButton_Click(object sender, EventArgs e)
        {
            if (!Login.LoginForm.Login || PREF.Get().SetUserType != Login.LoginForm.USERTYPE_MANAGER)
                return;

            var form = new opt.TMS.MobileSettingDialog(_mobileLinker == null ? 0 : _mobileLinker.Port);
            form.Apply += MobileSetupDialog_Apply;
            form.Restart += MobileSetupDialog_Restart;
            form.ShowDialog();
            form.Dispose();
        }

        private void MobileSetupDialog_Apply(object s, int port)
        {
            if (_mobileLinker != null)
            {
                NotifyMobileLinkState(false);

                DisposeMobileLinkerSendTimer();

                _mobileLinker.Close();
                _mobileLinker.Port = port;
                _mobileLinker.Listen();

                InitializeMobileLinkerSendTimer();
            }
        }
        private void MobileSetupDialog_Restart(object arg1, params object[] args2)
        {
            NotifyMobileLinkState(false);

            DisposeMobileLinkerSendTimer();
            DisposeMobileLinker();

            InitializeMobileLinker();
            InitializeMobileLinkerSendTimer();
        }

        private void NotifyMobileLinkState(bool conn)
        {
            this?.Invoke(new Action(() =>
            {
                if (conn)
                {
                    _mobileLinked = true;
                    _mobileMode = MobileMode.Background;
                    uiMobileLinkStateButton.ForeColor = Color.Black;
                    uiMobileLinkStateButton.BackColor = Color.LightBlue;
                    uiMobileLinkStateButton.BackgroundImage = Properties.Resources.mobile_on;
                }
                else
                {
                    _mobileLinked = false;
                    _mobileMode = MobileMode.Background;
                    uiMobileLinkStateButton.ForeColor = Color.White;
                    uiMobileLinkStateButton.BackColor = Color.LightBlue;
                    uiMobileLinkStateButton.BackgroundImage = Properties.Resources.mobile_off;
                }
            }));
        }

        public void AutoLogoutTimer_Start()
        {
            _autoLogOutTimer.Enabled = false;
            if (PREF.Get().SetAutoLogoutTime > 0)
            {
                _autoLogOutTimer.Interval = PREF.Get().SetAutoLogoutTime * 60000;
                _autoLogOutTimer.Enabled = true;
            }
        }

        private void InitializePvLogTimer()
        {
            //_pvLogTimer = new NTimer( true, PREF.Get().UseSecondLogInterval ? PREF.Get().SetPVLogSaveTime : (PREF.Get().SetPVLogSaveTime * 60) );
            //_pvLogTimer.CompletedProgress += new NamkangControls.NTimer.CompletedProgressHandler( PVLogTimer_Tick );
            _pvLogTimer = new System.Timers.Timer();
            _pvLogTimer.Interval = PREF.Get().UseSecondLogInterval ?
                PREF.Get().SetPVLogSaveTime * 1000 :
                (PREF.Get().SetPVLogSaveTime * 60) * 1000;
            _pvLogTimer.AutoReset = true;
            _pvLogTimer.Elapsed += PVLogTimer_Tick;
            _pvLogTimer.Start();
        }



        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (_runState == RUN_AUTO || _runState == RUN_MANUAL)
            {
                this.Refresh();
            }
        }

        private void buttonStatusTimer_Tick(object sender, EventArgs e)
        {
            if (PREF2.Get.EnabledFlashingUI && PV.Get.ReflowMode == TsmReference.REFLOW_MODE.AUTO && PV.Get.IsReflowStandby)
            {
                _blink = true;
            }
            else
            {
                _blink = !_blink;
            }


            Color color = GetButtonColor();
            /*
            // Flashing Button according to the run status.
            switch ( Preference.Get().SetSecsGemType )
            {
                case 0: // 섹젬 Normal 옵션
                case 1: // 섹젬 엠코 옵션
                    ui_btn_CurrentMode.BackColor = GetButtonColor( _nRunStatus );
                    if ( modelPanel != null )
                    {
                        modelPanel.SetBackColor( GetButtonColor( _nRunStatus ) );
                    }
                    break;
                case 2: // 섹젬 삼성전기 옵션
                    ui_btn_CurrentMode.BackColor = color;
                    if ( modelPanel != null )
                    {
                        modelPanel.SetBackColor( color );
                    }
                    break;
                default:
                    ui_btn_CurrentMode.BackColor = SystemColors.Control;
                    if ( modelPanel != null )
                    {
                        modelPanel.SetBackColor( SystemColors.Control );
                    }
                    break;
            }
             * */
            ui_btn_CurrentMode.BackColor = color;

            if (UiMainMid_PnlModeAndTime != null)
            {
                UiMainMid_PnlModeAndTime.SetTimeBackColor(color);
            }

            if (!(PV.Get.IsTempStabilized && PV.Get.IsReflowStandby))
            {
                if (_runState == RUN_AUTO || _runState == RUN_AUTOSTOP)
                {
                    if (PREF2.Get.SamsungTowerLamp)
                    {
                        ShowTowerLamp(true);
                    }
                    else
                    {
                        ShowTowerLamp(_blink);
                    }
                }
            }
            else
            {
                ShowTowerLamp(true);
            }

            if (btnTempState.Visible)
            {
                if (!PV.Get.IsTempStabilized)
                {//교정중일때만
                    btnTempState.Enabled = !btnTempState.Enabled;
                }
                else if (!btnTempState.Enabled)
                {
                    btnTempState.Enabled = true;
                }
            }

            if (uiMainTop_Btn_WeeklyTimer.Visible)
            {
                if (!PV.Get.IsTempStabilized)
                {//교정중일때만
                    uiMainTop_Btn_WeeklyTimer.Enabled = !uiMainTop_Btn_WeeklyTimer.Enabled;
                }
                else if (!uiMainTop_Btn_WeeklyTimer.Enabled)
                {
                    uiMainTop_Btn_WeeklyTimer.Enabled = true;
                }
            }

            if (uiMainTop_Btn_O2Control.Visible)
            {
                if (!PV.Get.IsTempStabilized)
                {//교정중일때만
                    uiMainTop_Btn_O2Control.Enabled = !uiMainTop_Btn_O2Control.Enabled;
                }
                else if (!uiMainTop_Btn_O2Control.Enabled)
                {
                    uiMainTop_Btn_O2Control.Enabled = true;
                }
            }

            if (!PV.Get.IsTempStabilized)
            {
                if (_runState == RUN_CLEAN || _runState == RUN_AUTO)
                {
                    if (uiEntireGuages != null)
                    {
                        for (int i = 0; i < uiEntireGuages.Count; i++)
                        {
                            uiEntireGuages[i].ChangeColor(_blink);
                            if (PREF.Get().SetTopTempControlModel && i < HEAT_NUMBER)
                            {
                                GaugeHeatZone[i * 2 + 1].ChangeColor(_blink);
                            }
                        }
                    }
                }
            }
        }

        private void PPAVoltTimer_Tick(object sender, EventArgs e)
        {
            /*
            int SetSwingTime = PSATime[0] / 10;
            bool change = false;
            if (PSAppmVoltageCurrent > Preference.Get().SetPSASwingTimeMax) {
              SetSwingTime = SetSwingTime - Preference.Get().SetPSASwingTimeMin;
              change = true;
            }
            else {//if (PSAppmVoltageCurrent < Preference.Get().SetPSASwingTimeMin) {
              SetSwingTime = SetSwingTime + Preference.Get().SetPSASwingTimeMin;
              change = true;
            }
            if (change && SetSwingTime >= 65 && SetSwingTime <= 240) {
              if (PSATime[0] / 10 != SetSwingTime) {
                int v = SetSwingTime - PSATime[2] / 10 - PSATime[3] / 10 - PSATime[4] / 10;
                if (v < 0) {
                  v = 0;
                }

                string v1 = String.Format("{0:X4}", SetSwingTime * 10);
                v1 += String.Format("{0:X4}", v * 10);
                v1 += String.Format("{0:X4}", PSATime[2]);
                v1 += String.Format("{0:X4}", PSATime[3]);
                v1 += String.Format("{0:X4}", PSATime[4]);

                nserial.OtherWriteAction((int)Utils.COMM_VALUE.gwPSATime1, v1);
              }
            }
            PSAppmVoltageOld = PSAppmVoltageCurrent;
             * */
        }

        private void AutoLogOutTimer_Tick(object sender, EventArgs e)
        {
            _autoLogOutTimer.Enabled = false;
            if (LoginForm.Login)
            {
                LoginForm.Login = false;
                PV.Get.Login = false;
                NotifyLoginStatus();
            }
        }

        private int _weeklyProcedureIndex;

        private System.Timers.Timer _weeklyProcedureTimer;

        private void WeeklyTimerSequence()
        {
            Notice(Langs.WeeklyTimer01);

            PREF.Get().SetPcOFFByAutoStop = false;

            LoginAutomatically();

            NotifyLoginStatus();

            WeeklyTimerSequencer_Start();
        }

        private void WeeklyTimerSequencer_Start()
        {
            _weeklyProcedureIndex = 0;

            _weeklyProcedureTimer = new System.Timers.Timer(5000);
            _weeklyProcedureTimer.AutoReset = false;
            _weeklyProcedureTimer.Elapsed += WeeklyProcedureTimer_Elapsed;
            _weeklyProcedureTimer.Enabled = true;
        }

        private void WeeklyProcedureTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => WeeklyProcedureTimer_Elapsed(sender, e)));
                return;
            }

            if (_weeklyProcedureIndex == 0)
            {
                ChangeManualRun();
                Notice(Langs.WeeklyTimer02);

                _weeklyProcedureIndex++;
                _weeklyProcedureTimer.Enabled = true;

            }
            else if (_weeklyProcedureIndex == 1)
            {
                // Load Recipe.
                PostLogin(PREF.LOGIN_OPEN, false);
                Notice($"{Langs.WeeklyTimer03} [{PREF.Get().SetCurrentJobFileName}]");

                _weeklyProcedureIndex++;
                _weeklyProcedureTimer.Enabled = true;
            }
            else
            {
                // Change Auto Mode.
                ChangeReflowMode(TsmReference.REFLOW_MODE.AUTO);

                UpdateUI_SerialPortIntialized();

                _IsMessageNotifieds[2] = true; // 로그인 필요합니다. 상태 해제.

                Notice(Langs.WeeklyTimer04);
            }
        }

        private void uiTsmi_PlcCheck_Click(object sender, EventArgs e)
        {
            var dlg = new Dialog.uiDlg_DevSetup_PlcCheck(PREF.Get().IsPlcCheckUse, PREF.Get().IsSaveLogWhenInputPcb);
            dlg.Apply += UiDlg_DevSetup_PlcCheck_Apply;

            if (IsManagerLogined() && PREF.Get().DidNewPlcCheckUse)
            {
                dlg.ShowDialog();
            }
        }

        private void UiDlg_DevSetup_PlcCheck_Apply(object sender, Dialog.uiDlg_DevSetup_PlcCheck.ApplyEventArgs e1)
        {
            PREF.Get().IsPlcCheckUse = e1.usePlcCheck;
            PREF.Get().IsSaveLogWhenInputPcb = e1.useLogSaveWhenInputPCB;
            PREF.Set();

            _plcPort?.ChangeD5549BcdSysType(PREF.Get().IsPlcCheckUse ? BcdSysType.MES : BcdSysType.NONE);
        }

        public void KSH_UseScanner(ref string value)
        {
            if (PREF.Get().DidNewPlcCheckUse && PREF.Get().IsPlcCheckUse)
            {
                //mmiLogger.Info("[KSH] Type of bar-code system: NETWORK (0x0001).");
                value = "0001";
            }
        }

        private void KSH_ResetBarcode(string barcode)
        {
            if (PREF.Get().UseKSH && _kyungsin != null)
            {
                _LatestBarcodeInfos[0] = plcReadingBarcode[0] = barcode;

                _kyungsin.RegisterOkBarcode(GetCurrentFileName()); // "AA_BB_CC"

                string CuttingBarcodeOff = barcode.Substring(0, 2).Trim().ToUpper();
                //mmiLogger.Info($"[KSH] Cutting Barcode off --> {CuttingBarcodeOff}");

                bool isOK = _kyungsin.CheckBarcode(CuttingBarcodeOff);
                if (isOK)
                {
                    //mmiLogger.Info($"[KSH] Write at D5548 --> 0001");
                    _plcPort.Write((int)DM.D5548_SV_BRCD_RESET_1, "0001");
                }
                else
                {
                    //mmiLogger.Info("[KSH] Write at D5548 --> 0002");
                    _plcPort.Write((int)DM.D5548_SV_BRCD_RESET_1, "0002");
                }

                if (uiDlgBarcodePopup?.IsDisposed ?? true)
                {
                    uiDlgBarcodePopup = new Dialog.BacodePopupDialog();
                }
                uiDlgBarcodePopup.Barcode = plcReadingBarcode[0];
            }
        }

        // 260120 jdh SK하이닉스 이천
        // 앞장비 스메마 ON 이벤트
        public event EventHandler<int> FrontSmemaOnOccurred;

        internal void ApplySecsGemOptionsFromConfiguration()
        {
            if (Screen.AllScreens.Length <= 1)
            {
                bool multiTaskingChanged = !PREF.Get().IsSetNavigatorMode;
                SetMultiTaskingEnabled(true);

                if (multiTaskingChanged)
                {
                    PREF.Set();
                }
            }

            if (PREF.Get().UseLegacySecsGem && gem == null)
                InitializeGem1();
        }

        private void ReceiveChangeRecipe(string[] contents)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ReceiveChangeRecipe(contents)));
                return;
            }

            var jobName = contents[1];
            var jobFilePath = PREF2.Get.GetJobFilePath(jobName);
            Debugs.Get.MMI?.Info(EX.Join(jobName));

            if (PV.Get.JobFilePath == jobFilePath)
            {
                if (_plcPort.SettingOK)
                {
                    _plcPort.Update_ResetPCB();
                    if (uiPcbMotionView != null)
                    {
                        for (int i = 0; i < uiPcbMotionView.Length; i++)
                        {
                            uiPcbMotionView[i].ClearPcb();
                        }
                    }
                }
                if (_plcPort.SettingOK)
                {
                    _plcPort.Update_ResetPcbCount();
                }
                return;
            }
            ChangeJobAutomaticallyWithPath(PREF2.Get.GetJobFilePath(jobName));
        }

        private void ReceiveTurnOnBuzzer(string[] contents)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string[]>(ReceiveTurnOnBuzzer), new object[] { contents });
            }
            else
            {
                var on = contents[1].ToBool();
                Debugs.Get.MMI?.Info(EX.Join(on));
                _plcPort?.WirteD1246_00_BuzzerOn(on);
            }
        }

        private void ReceiveTurnOnTowerLamp(string[] contents)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string[]>(ReceiveTurnOnTowerLamp), new object[] { contents });
            }
            else
            {
                var on = contents[1].ToBool();
                TurnOnTowerLampForSEG(on);
            }
        }

        private void ReceiveBlockSmema(string[] contents)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string[]>(ReceiveBlockSmema), new object[] { contents });
            }
            else
            {
                var lane = contents[1].ToInt();
                var block = contents[2].ToBool();
                Debugs.Get.MMI?.Info(EX.Join(block));
                _plcPort?.WriteD1206_04_SmemaBlock((Lane)lane, block);
            }
        }

        private void ReceiveChangeRunMode(string[] contents)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string[]>(ReceiveChangeRunMode), new object[] { contents });
            }
            else
            {
                var mode = contents[1].ToEnum<REFLOW_MODE>();
                Debugs.Get.MMI?.Info(EX.Join(mode));
                ChangeReflowMode(mode);
            }
        }

        private TSM_Reflow._09_Options._30_VerifyCvs.VerifyCvsViewer _verifyCvsViewer;

        private void ApplyVerifyCvs()
        {
            if (PREF2.Get.UseVerifyCvs)
            {
                InitializeVerifyCvs();
            }
            else
            {
                DisposeVerifyCvs();
            }
        }

        private void InitializeVerifyCvs()
        {
            if (_verifyCvsViewer == null)
            {
                _verifyCvsViewer = new TSM_Reflow._09_Options._30_VerifyCvs.VerifyCvsViewer();
                _verifyCvsViewer.Show(this);
            }
        }

        private void DisposeVerifyCvs()
        {
            if (_verifyCvsViewer != null)
            {
                _verifyCvsViewer.Close();
                _verifyCvsViewer.Dispose();
                _verifyCvsViewer = null;
            }
        }

        private void DisplayInTime_VerifyCvs(DateTime inTime)
        {
            _verifyCvsViewer?.SetInTime(inTime);
        }

        private void DisplayOutTime_VerifyCvs(DateTime outTime)
        {
            _verifyCvsViewer?.SetOutTime(outTime);
        }

        public class ToolStripLabel1 : ToolStripLabel
        {
            public int ID { get; set; }

            public ToolStripLabel1(int id) : base()
            {
                ID = id;
            }
        }
        private bool flagDummyMode_BtnChecked = false;

        private void HpmMain_JobChangeReceived(object s, string jobName)
        {
            if (InvokeRequired)
            {
                Invoke(new TEvent<string>(HpmMain_JobChangeReceived), s, jobName);
            }
            else
            {
                Task.Factory.StartNew(() =>
                {
                    _plcPort?.WriteD1206_04_SmemaBlock(Lane.All, true);

                    while (true)
                    {
                        if (!PV.Get.PcbExistsAll)
                        {
                            ChangeJobAutomaticallyWithPath(PREF2.Get.GetJobFilePath(jobName));
                            break;
                        }
                        System.Threading.Thread.Sleep(5000);
                    }
                });
            }
        }

        private ToolStripButton btnTurnOffTowerLampInManualMode;
        private bool isTurnOffTowerLamp;
        private SEGClientSocket _segClientSocket;
        private ToolStripLabel uiJob1;
        private ToolStripLabel uiJob2;

        private void ApplyUseTurningOffTowerLampInManualMode()
        {
            if (PREF2.Get.UseTurningOffTowerLampInManualMode)
            {
                if (btnTurnOffTowerLampInManualMode == null)
                {
                    btnTurnOffTowerLampInManualMode = new ToolStripButton();
                    btnTurnOffTowerLampInManualMode.Click += BtnTurnOffTowerLampInManualMode_Click;

                    btnTurnOffTowerLampInManualMode.Text = Langs.btnTurnOffTowerLampInManualMode2;
                    btnTurnOffTowerLampInManualMode.ForeColor = System.Drawing.Color.Black;
                    btnTurnOffTowerLampInManualMode.BackColor = System.Drawing.Color.Yellow;
                    btnTurnOffTowerLampInManualMode.AutoSize = false;
                    btnTurnOffTowerLampInManualMode.Alignment = ToolStripItemAlignment.Left;
                    btnTurnOffTowerLampInManualMode.Font = new System.Drawing.Font("Malgun Gothic", 12, System.Drawing.FontStyle.Bold);
                    btnTurnOffTowerLampInManualMode.Size = new System.Drawing.Size(100, uiMainToolStrip.Height);
                    btnTurnOffTowerLampInManualMode.Margin = new Padding(1);
                    btnTurnOffTowerLampInManualMode.ToolTipText = "Turn off tower lamp in manual mode.";

                    if (!uiMainToolStrip.Items.Contains(btnTurnOffTowerLampInManualMode))
                    {
                        uiMainToolStrip.Items.Add(btnTurnOffTowerLampInManualMode);
                    }
                }
            }
            else
            {
                if (btnTurnOffTowerLampInManualMode != null)
                {
                    if (uiMainToolStrip.Items.Contains(btnTurnOffTowerLampInManualMode))
                    {
                        uiMainToolStrip.Items.Remove(btnTurnOffTowerLampInManualMode);
                    }

                    btnTurnOffTowerLampInManualMode.Click -= BtnTurnOffTowerLampInManualMode_Click;
                    btnTurnOffTowerLampInManualMode.Dispose();
                    btnTurnOffTowerLampInManualMode = null;
                }
            }
        }

        private void BtnTurnOffTowerLampInManualMode_Click(object sender, EventArgs e)
        {
            if (isTurnOffTowerLamp)
            {
                if (DialogResult.OK == MessageBox.Show(Langs.btnTurnOffTowerLampInManualModeClickMessage1, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                {
                    TurnOnTowerLampForSEG(false);
                }
            }
            else
            {
                if (DialogResult.OK == MessageBox.Show(Langs.btnTurnOffTowerLampInManualModeClickMessage2, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                {
                    TurnOnTowerLampForSEG(true);
                }
            }
        }

        private void TurnOnTowerLampForSEG(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(TurnOnTowerLampForSEG), on);
            }
            else
            {
                if (on)
                {
                    isTurnOffTowerLamp = true;
                    _plcPort?.Write(DM.D1214_TurnOffTowerLampToggle, 0);

                    if (btnTurnOffTowerLampInManualMode != null)
                    {
                        btnTurnOffTowerLampInManualMode.Text = Langs.btnTurnOffTowerLampInManualMode2;
                        btnTurnOffTowerLampInManualMode.ForeColor = System.Drawing.Color.Black;
                        btnTurnOffTowerLampInManualMode.BackColor = System.Drawing.Color.Yellow;
                    }
                }
                else
                {
                    isTurnOffTowerLamp = false;
                    _plcPort?.Write(DM.D1214_TurnOffTowerLampToggle, 1);

                    if (btnTurnOffTowerLampInManualMode != null)
                    {
                        btnTurnOffTowerLampInManualMode.Text = Langs.btnTurnOffTowerLampInManualMode1;
                        btnTurnOffTowerLampInManualMode.ForeColor = System.Drawing.Color.White;
                        btnTurnOffTowerLampInManualMode.BackColor = System.Drawing.Color.Gray;
                    }
                }
            }
        }

        private void ChangeBtnTurnOffTowerLampInManualModeEnabled()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(ChangeBtnTurnOffTowerLampInManualModeEnabled));
            }
            else
            {
                if (PREF2.Get.UseTurningOffTowerLampInManualMode)
                {
                    if (PV.Get.ReflowMode == REFLOW_MODE.AUTO)
                    {
                        isTurnOffTowerLamp = true;
                        _plcPort?.Write(DM.D1214_TurnOffTowerLampToggle, 0);

                        if (btnTurnOffTowerLampInManualMode != null)
                        {
                            btnTurnOffTowerLampInManualMode.Text = Langs.btnTurnOffTowerLampInManualMode2;
                            btnTurnOffTowerLampInManualMode.ForeColor = System.Drawing.Color.Black;
                            btnTurnOffTowerLampInManualMode.BackColor = System.Drawing.Color.Yellow;
                        }
                    }
                    if (btnTurnOffTowerLampInManualMode != null)
                    {
                        btnTurnOffTowerLampInManualMode.Enabled = PV.Get.Login && PV.Get.ReflowMode == REFLOW_MODE.MANUAL ? true : false;
                    }
                }
            }
        }

        private ToolStripMenuItem uiMenuN70F82SWSettingDialog;
        private N70F82SWFdcSettingDialog uiN70F82SWFdcSettingDialog;

        private void ApplyN70_F92SW()
        {
            if (uiMainMenuStrip.Items.Contains(uiMenuN70F82SWSettingDialog))
            {
                uiMainMenuStrip.Items.Remove(uiMenuN70F82SWSettingDialog);
            }

            if (uiMenuN70F82SWSettingDialog != null)
            {
                uiMenuN70F82SWSettingDialog.Dispose();
                uiMenuN70F82SWSettingDialog = null;
            }
        }

        private AmessInfo LoadAmessLotInfoFile(string filepath)
        {
            if (System.IO.File.Exists(filepath) == false)
                return null;

            TFile.Read(Encoding.Unicode, filepath, out string data);

            return new AmessInfo(data.SplitLine());
        }

        public class AmessInfo
        {
            public string LOT_ID { get; set; } = "";
            public string PARTNUMBER { get; set; } = "";
            public string LOT_TYPE { get; set; } = "";
            public string RECIPE_ID { get; set; } = "";

            public AmessInfo(string[] splitLine)
            {
                for (int i = 0; i < splitLine?.Length; i++)
                {
                    if (splitLine[i].StartsWith("LOT_ID="))
                    {
                        LOT_ID = splitLine[i].Remove("LOT_ID=");
                    }
                    else if (splitLine[i].StartsWith("PARTNUMBER="))
                    {
                        PARTNUMBER = splitLine[i].Remove("PARTNUMBER=");
                    }
                    else if (splitLine[i].StartsWith("LOT_TYPE="))
                    {
                        LOT_TYPE = splitLine[i].Remove("LOT_TYPE=");
                    }
                    else if (splitLine[i].StartsWith("RECIPE_ID="))
                    {
                        RECIPE_ID = splitLine[i].Remove("RECIPE_ID=");
                    }
                }
            }
        }

        // 260805 jdh
        private string FdcDataSetZero(string str)
        {
            string ret = "";

            if (str == null || str == "" || !str.Contains("\r\n") || !str.Contains("=")) { return ret; }

            string[] data = str.Split('\n');
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == "") { continue; }
                if (data[i].Contains("="))
                {
                    int equalIndex = data[i].IndexOf('=');

                    string title = data[i].Substring(0, equalIndex);
                    ret += $"{title}=0\r\n";
                }
            }

            return ret;
        }

        private BarcodViewForm uiPop;
        private RecipeForm uiPgmSettings;

        private bool PgmExists(string pgmPath, ref string pgmName)
        {
            var pgmDirPath = Path.GetDirectoryName(pgmPath);
            if (System.IO.Directory.Exists(pgmDirPath))
            {
                var pgmNames = System.IO.Directory.GetFiles(pgmDirPath);

                for (var i = 0; i < pgmNames?.Length; i++)
                {
                    pgmName = Path.GetFileNameWithoutExtension(pgmNames[i]);
                    if (pgmPath == GetJobFilePath(pgmName.ToUpper() + REF.JOB_FILE_EXTENSION))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private ToolStripMenuItem _menuShowAutoCleanForm;
        private bool _autoCleanDisposed = true;
        private bool _useAutoClean = false;
        private System.Timers.Timer _autoCleanUptimeCheckTimer;

        private void ApplyAutoClean()
        {
            if (AutoCleanSettings.Get.IsUsed)
            {
                InitializeAutoClean();
            }
            else
            {
                DisposeAutoClean();
            }
        }

        private void InitializeAutoClean()
        {
            if (!_autoCleanDisposed)
                return;

            _autoCleanDisposed = false;
            _useAutoClean = false;

            CreateRecipeFileForAutoClean();

            InitializeAutoCleanUptimeCheckTimer();

            if (_menuShowAutoCleanForm == null)
            {
                _menuShowAutoCleanForm = new ToolStripMenuItem(Langs.AutoClean);
                _menuShowAutoCleanForm.Click += MenuShowAutoCleanForm_Click;

                if (!MnuEnvironment.DropDownItems.Contains(_menuShowAutoCleanForm))
                    MnuEnvironment.DropDownItems.Add(_menuShowAutoCleanForm);
            }
        }

        private void DisposeAutoClean()
        {
            if (_autoCleanDisposed)
                return;

            _autoCleanDisposed = true;

            DisposeAutoCleanUptimeCheckTimer();

            if (_menuShowAutoCleanForm != null)
            {
                if (MnuEnvironment.DropDownItems.Contains(_menuShowAutoCleanForm))
                    MnuEnvironment.DropDownItems.Remove(_menuShowAutoCleanForm);

                _menuShowAutoCleanForm.Click -= MenuShowAutoCleanForm_Click;
                _menuShowAutoCleanForm.Dispose();
                _menuShowAutoCleanForm = null;
            }
        }

        private void MenuShowAutoCleanForm_Click(object sender, EventArgs e)
        {
            var dlg = new AutoCleanForm();
            dlg.ShowAcmEditRecipeDialog += ShowRecipeEditorForAutoClean;
            var result = dlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                RestartAutoClean();
            }
        }

        private void CreateRecipeFileForAutoClean()
        {
            var filepath = AutoCleanSettings.Get.Clean_FilePath;
            if (!System.IO.File.Exists(filepath))
            {
                JOB.SetRecipeData(new JOB());
                JOB.Save(filepath);
                System.IO.File.SetAttributes(filepath, System.IO.FileAttributes.Hidden);
            }
        }

        private void ShowRecipeEditorForAutoClean()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(ShowRecipeEditorForAutoClean));
            }
            else
            {
                CreateRecipeFileForAutoClean();

                var filepath = AutoCleanSettings.Get.Clean_FilePath;
                System.IO.File.SetAttributes(filepath, System.IO.FileAttributes.Normal);

                var dlg = new RecipeForm(this, RecipeForm.MODE_MODIFY);

                dlg.SetSleepMode(true);
                dlg.SetOneFileEditing(filepath);
                dlg.ShowDialog(this);

                System.IO.File.SetAttributes(filepath, System.IO.FileAttributes.Hidden);

                Notice("Edited File of Auto Cleaning File.");
            }
        }

        private void RestartAutoClean()
        {
            if (_autoCleanUptimeCheckTimer != null && _autoCleanUptimeCheckTimer.Interval != AutoCleanSettings.Get.WakeupTime_sec * 1000)
            {
                var restart = _autoCleanUptimeCheckTimer.Enabled;

                DisposeAutoCleanUptimeCheckTimer();
                InitializeAutoCleanUptimeCheckTimer();

                if (restart)
                {
                    _autoCleanUptimeCheckTimer?.Start();
                }
            }
        }

        private void InitializeAutoCleanUptimeCheckTimer()
        {
            if (_autoCleanUptimeCheckTimer == null)
            {
                _autoCleanUptimeCheckTimer = new System.Timers.Timer(AutoCleanSettings.Get.WakeupTime_sec * 1000);
                _autoCleanUptimeCheckTimer.AutoReset = false;
                _autoCleanUptimeCheckTimer.Elapsed += AutoCleanUptimeCheckTimer_Elapsed;
            }
        }

        private void DisposeAutoCleanUptimeCheckTimer()
        {
            if (_autoCleanUptimeCheckTimer != null)
            {
                _autoCleanUptimeCheckTimer.Stop();
                _autoCleanUptimeCheckTimer.Elapsed -= AutoCleanUptimeCheckTimer_Elapsed;
                _autoCleanUptimeCheckTimer.Dispose();
                _autoCleanUptimeCheckTimer = null;
            }
        }

        private void AutoCleanUptimeCheckTimer_Elapsed(object s, System.Timers.ElapsedEventArgs e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new System.Timers.ElapsedEventHandler(AutoCleanUptimeCheckTimer_Elapsed), s, e);
            }
            else
            {
                //StopAutoClean();

                // 클리닝 완료 후 모드 변경.
                switch (AutoCleanSettings.Get.ModeAfterCleaning)
                {
                    case AutoCleanSettings.ModeAfterCleanOption.AutoStop:
                        ChangeAutoStop(false);
                        break;

                    case AutoCleanSettings.ModeAfterCleanOption.AutoRun:
                        ChangeReflowMode(REFLOW_MODE.AUTO);
                        break;

                    case AutoCleanSettings.ModeAfterCleanOption.ManualRun:
                        ChangeManualRun();
                        break;
                }
            }
        }

        private void StartAutoClean()
        {
            if (_useAutoClean)
                return;
            _useAutoClean = true;

            // 원래 레시피 저장.
            AutoCleanSettings.Get.Wakeup_FileNameWithExt = Path.GetFileName(PREF.Get().SetCurrentJobFileName);
            AutoCleanSettings.Set();

            // 클리닝 레시피로 변경
            ChangeJobAutomaticallyWithPath(AutoCleanSettings.Get.Clean_FilePath, true);

            // 자동 모드가 아니면 히터랑 인버터 컨베이어 질소를 레시피에 맞게 ON한다.
            _plcPort?.GetHexForCleanMode();

            // 입출구 배기팬 전원을 켠다.
            _plcPort?.Write(DM.D1210_AutoCleanExhaustFanPower, 1);

            // 화면에 표시.
            Notice($"Cleaning start. [{AutoCleanSettings.Get.Wakeup_FileNameWithExt}] ▶ [{AutoCleanSettings.Get.Clean_FileNameWithExt}]");

            // 클리닝 타이머 시작.
            _autoCleanUptimeCheckTimer?.Start();
        }

        private void StopAutoClean()
        {
            if (!_useAutoClean)
                return;
            _useAutoClean = false;

            // 클리닝 타이머 종료.
            _autoCleanUptimeCheckTimer?.Stop();

            // 원래 레시피로 변경.
            ChangeJobAutomaticallyWithPath(AutoCleanSettings.Get.Wakeup_FilePath, true);

            // 입출구 배기팬 전원을 끈다.
            _plcPort?.Write(DM.D1210_AutoCleanExhaustFanPower, 0);

            // 화면에 표시
            Notice($"Cleaning end. [{AutoCleanSettings.Get.Clean_FileNameWithExt}] ▶ [{AutoCleanSettings.Get.Wakeup_FileNameWithExt}]");
        }

        public void SetAutoCleanBtnEnabled()
        {
            var hardwareCondition = PREF.Get().SetFrontZoneUse || PREF.Get().SetCoolZoneUse;
            var canCleanMode = AutoCleanSettings.Get.IsUsed && hardwareCondition;

            uiMenu_Run_Clean.Visible = canCleanMode;
            uiMenu_Run_Clean.Enabled = canCleanMode && PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode == REFLOW_MODE.MANUAL;
            uiMainBot_Btn_Clean.Enabled = canCleanMode && PV.Get.LoginLv == LOGIN_LV.MANAGER && PV.Get.ReflowMode == REFLOW_MODE.MANUAL;
        }

        private void UpdateAutoCleanDisplay(int runState)
        {
            if (_isBypassChanging || (_isModeChanging && runState != _runState))
            {
                _runState = runState;

                // 모드 진행 시간 타이머 정지
                _topRunStateElapsedTimer?.Stop();
                _midRunStateElapsedTimer?.Stop();

                UiMainMid_PnlModeAndTime?.SetTimeForeColor(Color.Black);
                UiMainMid_PnlModeAndTime?.SetTimeText("");
                UiMainMid_PnlModeAndTime?.SetImage(Properties.Resources.cleanbtn);
                UiMainMid_PnlModeAndTime?.SetTimeForeColor(Color.Red);
                UiMainMid_PnlModeAndTime?.SetTimeBackColor(GetButtonColor());

                txtRunState.Text = Langs.RUN_MODE_STATUS_CLEAN;

                // 시간 초기화 및 시작
                _topRunStateElapsedTimer.Maximum = AutoCleanSettings.Get.WakeupTime_sec;

                // 자동 정지 모드 타이머 시간 초기화
                _startDateTime = DateTime.Now;
                _startTimeSpan = new TimeSpan(0, 0, AutoCleanSettings.Get.WakeupTime_sec);

                _topRunStateElapsedTimer.SetStopTimer = true;
                _midRunStateElapsedTimer?.Start();

                // 모드 변경 상태 업데이트; MES 이벤트와 연결되어 있음.
                PV.Get.ReflowMode = REFLOW_MODE.CLEAN;

                SetMenusEnabled();
                UpdateBlinkDisplay();
                UpdateTempStateDisplay();

                Notice(Langs.MESSAGE_CHANGE_CLEAN_MODE);
            }
        }

        private void InitializeGauge_ExitZone(ImageType type)
        {
            if (!PREF2.Get.UseExitZone)
            {
                return;
            }
            try
            {
                GaugeExitZone = new Thermometer(PREF2.Get.IndexExitZone);
                //ExitZoneGauge.SetName = PREF2.Get.ExitZoneName;
                GaugeExitZone.HidePresentValue = !PREF2.Get.UseExitZone;
                GaugeExitZone.SV = PREF.Get().SetCoolZoneUse ? SV_TMP[PREF2.Get.IndexExitZone] : 0;
                GaugeExitZone.Maximum = PREF.Get().SetTempMax;
                GaugeExitZone.StartColor = PREF.Get().SetCoolGraphColor;
                GaugeExitZone.EndColor = PREF.Get().SetCoolGraphColor;
                GaugeExitZone.ImageType = type;
                GaugeExitZone.SetDrawImage = type != ImageType.TYPE8;

                GaugeExitZone.Above430Celsius += UICoolGauges_Above350Celsius;

                if (PREF.Get().useEachTmpAlarm && PREF2.Get.UseExitZone)
                {
                    int index = PREF2.Get.IndexExitZone;

                    GaugeExitZone.SetErrorLowerLimit = RD2400_TmpErrLcl[index];
                    GaugeExitZone.SetErrorUpperLimit = RD2300_TmpErrUcl[index];

                    GaugeExitZone.SetAlarmLowerLimit = RD2450_TmpWrnLcl[index];
                    GaugeExitZone.SetAlarmUpperLimit = RD2350_TmpWrnUcl[index];
                }
                else
                {
                    GaugeExitZone.SetErrorLowerLimit = _tmpLimits[1];
                    GaugeExitZone.SetErrorUpperLimit = _tmpLimits[0];

                    GaugeExitZone.SetAlarmLowerLimit = _tmpWarnings[0];
                    GaugeExitZone.SetAlarmUpperLimit = _tmpWarnings[1];
                }

                uiTopHeaterMonitorPanel.Controls.Add(GaugeExitZone);
            }
            catch (Exception)
            {
                //TError.WriteErrorLog(ex);
            }
        }

        private void LblExitZoneName_Init()
        {
            try
            {
                LblExitZoneGaugeName = new Label();
                LblExitZoneGaugeName.Text = PREF2.Get.ExitZoneName;
                LblExitZoneGaugeName.ForeColor = Color.Black;
                LblExitZoneGaugeName.TextAlign = ContentAlignment.MiddleCenter;

                uiTopHeaterMonitorPanel.Controls.Add(LblExitZoneGaugeName);
            }
            catch (Exception)
            {
                //TError.WriteErrorLog(ex);
            }
        }

        private void LocateExitZone()
        {
            if (!PREF2.Get.UseExitZone)
            {
                return;
            }
            try
            {
                var zoneW = uiTopHeaterMonitorPanel.Width / (HEAT_NUMBER + COOL_NUMBER + PREF2.Get.CountExitZone) - 10;
                int zoneH = uiTopHeaterMonitorPanel.Height - 30;

                var titleW = zoneW;
                var titleH = 20;

                var zoneX = (zoneW + 10) * (PREF.Get().SetDirectionLeftToRight ? HEAT_NUMBER + COOL_NUMBER : 0) + 5;
                var zoneY = 25;

                var titleX = zoneX;
                var titleY = 5;

                var bmX = zoneX;
                var bmY = 5;

                var hoX = zoneX;
                var hoY = 5;

                var ecX = zoneX;
                var ecY = 5;

                if (RPMS.SVAL.Get().UseRPMS)
                {
                    zoneY += titleH;
                    zoneH -= titleH;
                    titleY += titleH;
                }
                if (PREF2.Get.UseEcMonitorHeaters)
                {
                    zoneY += titleH;
                    zoneH -= titleH;
                    titleY += titleH;
                    bmY += titleH;
                }

                if (GaugeExitZone != null)
                {
                    GaugeExitZone.Location = new Point(zoneX, zoneY + 30);
                    GaugeExitZone.Size = new Size(zoneW, zoneH - 30);
                }
                if (LblExitZoneGaugeName != null)
                {
                    LblExitZoneGaugeName.Font = new Font("맑은 고딕", GetFontSize(GaugeExitZone.Width), FontStyle.Bold, GraphicsUnit.Point, 129);
                    LblExitZoneGaugeName.Location = new Point(titleX, titleY + 30);
                    LblExitZoneGaugeName.Size = new Size(titleW, titleH);
                }
            }
            catch (Exception)
            {
                //TError.WriteErrorLog(ex);
            }
        }

        private void DisposeExitZoneThermometer()
        {
            try
            {
                if (GaugeExitZone != null)
                {
                    GaugeExitZone.Above430Celsius -= UICoolGauges_Above350Celsius;
                    GaugeExitZone?.Dispose();
                    GaugeExitZone = null;
                }
                LblExitZoneGaugeName?.Dispose();
                LblExitZoneGaugeName = null;
            }
            catch (Exception)
            {
                //TError.WriteErrorLog(ex);
            }
        }

        private bool FTD_Disposed = true;
        private ToolStripMenuItem FTD_MenuShowSettings;

        private void FTD_Apply()
        {
            if (PREF2.Get.UseFmsTempMonitoring)
            {
                FTD_Initial();
            }
            else
            {
                FTD_Dispose();
            }
        }

        private void FTD_Initial()
        {
            if (!FTD_Disposed)
                return;

            UiMainMid_PnlModeAndTime?.HideFmsTmp(false);

            if (FTD_MenuShowSettings == null)
            {
                FTD_MenuShowSettings = new ToolStripMenuItem(Langs.FTD_MenuShowSettings);
                FTD_MenuShowSettings.Click += FTD_MenuShowSettings_Click;

                if (!MnuEnvironment.DropDownItems.Contains(FTD_MenuShowSettings))
                    MnuEnvironment.DropDownItems.Add(FTD_MenuShowSettings);
            }

            FTD_Disposed = false;
        }

        private void FTD_Dispose()
        {
            if (FTD_Disposed)
                return;

            UiMainMid_PnlModeAndTime?.HideFmsTmp(true);

            if (FTD_MenuShowSettings != null)
            {
                if (MnuEnvironment.DropDownItems.Contains(FTD_MenuShowSettings))
                    MnuEnvironment.DropDownItems.Remove(FTD_MenuShowSettings);

                FTD_MenuShowSettings.Click -= FTD_MenuShowSettings_Click;
                FTD_MenuShowSettings.Dispose();
                FTD_MenuShowSettings = null;
            }

            FTD_Disposed = true;
        }

        private void FTD_MenuShowSettings_Click(object sender, EventArgs e)
        {
            if (!PREF2.Get.UseFmsTempMonitoring)
                return;

            var dlg = new FMSTempreatureSettingDialog();
            var result = dlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                UiMainMid_PnlModeAndTime?.UpdateUI_FmsTmpVisible();
            }
        }

        private void OnD9100_4W_FMSTemperature(int address, int value)
        {
            if (!PREF2.Get.UseFmsTempMonitoring)
                return;
            if (address.Inside(DM.D9100_PV_FMS_CIRCULATION_TEMPERATURE0, 4))
            {
                var index = address - (int)DM.D9100_PV_FMS_CIRCULATION_TEMPERATURE0;
                UiMainMid_PnlModeAndTime?.SetFmsTmp(index, value);
            }
        }

        private void UiView_ModelPanel_FmsTmpMntAlarmed()
        {
            if (!PREF2.Get.UseFmsTempMonitoring)
                return;
            _plcPort?.Write(DM.D1207_AlarmButtons3, REF.B09);
        }

        private string FTD_GetLogItem()
        {
            if (!PREF2.Get.UseFmsTempMonitoring)
                return string.Empty;

            var sb = new StringBuilder();
            for (int i = 1; i <= FmsTmpSettings.Get.Count; i++)
            {
                sb.Append($"\tFMS Temperature {i}");
            }
            return sb.ToString();
        }

        private string FTD_GetLogData()
        {
            if (!PREF2.Get.UseFmsTempMonitoring)
                return string.Empty;

            var sb = new StringBuilder();
            for (int i = 0; i < FmsTmpSettings.Get.Count; i++)
            {
                sb.Append($"\t{UiMainMid_PnlModeAndTime?.GetFmsTmp(i)}");
            }
            return sb.ToString();
        }

        private void ActivateIdleMode()
        {
            ChangeBypass(false);

            _plcPort.Write(DM.D36PowerSwitches, 0xFFFF.ResetBit(13));

            uiLblHanwhaIdleTime.BackColor = System.Drawing.Color.LightGreen;
        }

        private void DeactivateIdleMode()
        {
            ChangeReflowMode(REFLOW_MODE.AUTO);

            uiLblHanwhaIdleTime.BackColor = System.Drawing.Color.LightCoral;
        }

        private KeyenceHandScanner.Main process_keyenceHandScanner;
        private KeyenceHandScanner.UiSettingDialog uiForm_settings_KeyenceHandScanner;
        private BarcodViewForm uiForm_autoClosingPopup;
        private ToolStripMenuItem uiMenu_keyenceHandScanner;
        private RecipeForm uiForm_recipeSettings_keyenceHandScanner;

        private void InitializeKeyenceHandScanner()
        {
            if (PREF.Get().OPT_UseHandScannerSystem)
            {
                if (uiMenu_keyenceHandScanner == null)
                {
                    uiMenu_keyenceHandScanner = new ToolStripMenuItem("Keyence");
                    uiMenu_keyenceHandScanner.Font = new System.Drawing.Font("ver", 9, System.Drawing.FontStyle.Bold);
                    uiMenu_keyenceHandScanner.Click += UiMenu_KeyenceHandScanner_Click;
                    uiMainMenuStrip.Items.Add(uiMenu_keyenceHandScanner);
                }
                if (uiForm_settings_KeyenceHandScanner == null)
                {
                    uiForm_settings_KeyenceHandScanner = new KeyenceHandScanner.UiSettingDialog();
                    uiForm_settings_KeyenceHandScanner.Applied += UiForm_settings_KeyenceHandScanner_Applied;
                }
                if (process_keyenceHandScanner == null)
                {
                    process_keyenceHandScanner = new KeyenceHandScanner.Main();
                    process_keyenceHandScanner.DataReceived += Process_keyenceHandScanner_DataReceived;
                }
                process_keyenceHandScanner.Start();
            }
            else
            {
                if (process_keyenceHandScanner != null)
                {
                    process_keyenceHandScanner.DataReceived -= Process_keyenceHandScanner_DataReceived;
                    process_keyenceHandScanner.Stop();
                    process_keyenceHandScanner.Dispose();
                    process_keyenceHandScanner = null;
                }
                if (uiForm_autoClosingPopup != null)
                {
                    uiForm_autoClosingPopup.Close();
                    uiForm_autoClosingPopup.Dispose();
                    uiForm_autoClosingPopup = null;
                }
                if (uiForm_settings_KeyenceHandScanner != null)
                {
                    uiForm_settings_KeyenceHandScanner.Applied -= UiForm_settings_KeyenceHandScanner_Applied;
                    uiForm_settings_KeyenceHandScanner.Dispose();
                    uiForm_settings_KeyenceHandScanner = null;
                }
                if (uiMenu_keyenceHandScanner != null)
                {
                    uiMainMenuStrip.Items.Remove(uiMenu_keyenceHandScanner);
                    uiMenu_keyenceHandScanner.Dispose();
                    uiMenu_keyenceHandScanner = null;
                }
            }
        }

        private void UiMenu_KeyenceHandScanner_Click(object sender, EventArgs e)
        {
            if (uiForm_settings_KeyenceHandScanner == null)
            {
                uiForm_settings_KeyenceHandScanner = new KeyenceHandScanner.UiSettingDialog();
                uiForm_settings_KeyenceHandScanner.Applied += UiForm_settings_KeyenceHandScanner_Applied;
            }
            uiForm_settings_KeyenceHandScanner.ShowDialog();
        }

        private void UiForm_settings_KeyenceHandScanner_Applied(object s, params object[] e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new TDelegate<object, object[]>(UiForm_settings_KeyenceHandScanner_Applied), s, e);
            }
            else
            {
                if (process_keyenceHandScanner != null) process_keyenceHandScanner.Start();
            }
        }

        private void Process_keyenceHandScanner_DataReceived(object s, string barcode)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new TDelegate<object, string>(Process_keyenceHandScanner_DataReceived), s, barcode);
            }
            else
            {
                barcode = barcode.ToUpper();

                Notice($"Barcode read. [{barcode}]");

                var isRecipeSettingsDialogOpened = File.RecipeForm.IsOpen;
                if (isRecipeSettingsDialogOpened)
                {
                    var pgmPath = GetJobFilePath(barcode + REF.JOB_FILE_EXTENSION);
                    var pgmName = "";

                    if (PgmExists(pgmPath, ref pgmName))
                    {
                        Notice("Recipe exists.");
                        Notice($"Change the recipe. {barcode}");

                        uiForm_recipeSettings_keyenceHandScanner?.SetList(pgmName);
                    }
                    else
                    {
                        Notice("No recipe exists.");
                        MessageBox.Show("No recipe exists.");
                    }
                }
                else
                {
                    var isValid = barcode == Path.GetFileNameWithoutExtension(PREF.Get().SetCurrentJobFileName).ToUpper();

                    Notice(isValid ? $"OK, {barcode}" : $"NG, {barcode}");

                    if (uiForm_autoClosingPopup == null || uiForm_autoClosingPopup.IsDisposed)
                    {
                        uiForm_autoClosingPopup = new BarcodViewForm(true);
                    }
                    uiForm_autoClosingPopup.ChangeBarcode(isValid ? "OK" : "NG");
                    uiForm_autoClosingPopup.Show();

                    Notice(isValid ? "SMEMA ON." : "SMEMA OFF.");

                    _plcPort?.WriteD1206_04_SmemaBlock(Lane.All, isValid ? false : true);
                }
            }
        }

        private ToolStripButton uiLgeStatusButton;

        private ToolStripMenuItem RPMSPortSettingMenu;
        private System.Timers.Timer RPMSMotorStopTimer;
        private RPMS.Main RPMSMain;
        private bool[] RPMSIvtOn = new bool[5];
        private List<string> RPMSValues;
        private List<Label> LblRPMS;
        private List<Label> LblRPMSEntireTitles = new List<Label>();
        private bool _isRPMSStarted = false;

        private void RPMS_Initial()
        {
            RPMSPortSettingMenu_Initial();
            RPMSMain_Initial();
        }

        private void RPMS_Dispose()
        {
            RPMSPortSettingMenu_Dispose();
            RPMSMain_Dispose();
        }

        private void RPMS_Apply()
        {
            try
            {
                if (PREF2.Get.UseRPMS)
                {
                    RPMS_Start();
                }
                else
                {
                    RPMS_Stop();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void RPMS_Start()
        {
            try
            {
                if (_isRPMSStarted)
                    return;

                if (RPMSPortSettingMenu != null)
                    RPMSPortSettingMenu.Visible = true;
                RPMSMain_Start();

                _isRPMSStarted = true;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void RPMS_Stop()
        {
            try
            {
                if (!_isRPMSStarted)
                    return;

                RPMS_MotorStopTimer_Stop();

                if (RPMSPortSettingMenu != null)
                    RPMSPortSettingMenu.Visible = false;
                RPMSMain?.Stop();

                _isRPMSStarted = false;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void RPMSPortSettingMenu_Enabled(bool enable)
        {
            try
            {
                if (RPMSPortSettingMenu != null)
                {
                    if (PREF2.Get.UseRPMS)
                    {
                        RPMSPortSettingMenu.Enabled = enable;
                        RPMSPortSettingMenu.Visible = true;
                    }
                    else
                    {
                        RPMSPortSettingMenu.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void RPMSPortSettingMenu_Initial()
        {
            if (RPMSPortSettingMenu == null)
            {
                RPMSPortSettingMenu = new ToolStripMenuItem("RPMS");
                RPMSPortSettingMenu.BackColor = Color.Pink;
                // 260317 jdh 추가
                RPMSPortSettingMenu.AutoSize = false;
                RPMSPortSettingMenu.Width = 100;
                RPMSPortSettingMenu.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);

                RPMSPortSettingMenu.Click += RPMS_portSettingMenu_Click;

                if (!uiMainMenuStrip.Items.Contains(RPMSPortSettingMenu))
                {
                    uiMainMenuStrip.Items.Add(RPMSPortSettingMenu);
                }

                RPMSPortSettingMenu_Enabled(PV.Get.LoginLv == TsmReference.LOGIN_LV.MANAGER && PV.Get.ReflowMode == REFLOW_MODE.MANUAL);
            }
        }
        private void RPMSPortSettingMenu_Dispose()
        {
            if (RPMSPortSettingMenu != null)
            {
                if (uiMainMenuStrip.Items.Contains(RPMSPortSettingMenu))
                {
                    uiMainMenuStrip.Items.Remove(RPMSPortSettingMenu);
                }

                RPMSPortSettingMenu.Click -= RPMS_portSettingMenu_Click;
                RPMSPortSettingMenu.Dispose();
                RPMSPortSettingMenu = null;
            }
        }

        private void RPMSMain_Initial()
        {
            if (RPMSMain == null)
            {
                RPMSMain = new RPMS.Main();

                RPMSMain.PortOpenedChanged += RPMSMain_PortOpened;
                RPMSMain.DataReceived += RPMSMain_DataReceived;
                RPMSMain.ConnectedChanged += RPMSMain_ConnectedChanged;
            }
        }
        private void RPMSMain_Dispose()
        {
            if (RPMSMotorStopTimer != null)
            {
                RPMSMotorStopTimer.Stop();
                RPMSMotorStopTimer.Elapsed -= RPMS_MotorStopTimer_Elapsed;
                RPMSMotorStopTimer.Dispose();
                RPMSMotorStopTimer = null;
            }
            if (RPMSMain != null)
            {
                RPMSMain.Dispose();
                RPMSMain = null;
            }
        }
        private void RPMSMain_PortOpened(object s, bool open)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new TDelegate<object, bool>(RPMSMain_PortOpened), s, open);
            }
            else
            {
                if (RPMSPortSettingMenu == null)
                    return;

                try
                {
                    RPMSPortSettingMenu.BackColor = open ? System.Drawing.Color.Lime : System.Drawing.Color.Pink;
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }
        private void RPMSMain_DataReceived(object s, int i, int value)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new TDelegate<object, int, int>(RPMSMain_DataReceived), s, i, value);
            }
            else
            {
                try
                {
                    if (i < LblRPMS?.Count && i < RPMS.SVAL.Get().SVIdxs?.Count && i < RPMS.SVAL.Get().UCLs?.Count && i < RPMS.SVAL.Get().LCLs?.Count)
                    {
                        var ok = false;
                        var max = 2700;
                        var min = 0;
                        if (i < RPMS.SVAL.Get().SVIdxs?.Count && i < RPMS.SVAL.Get().UCLs?.Count)
                        {
                            var sv = (int)PV.Get.BmsSv[RPMS.SVAL.Get().SVIdxs[i]];
                            if (PREF.Get().SetBlowerUnit == PREF.BLOWER_HZ)
                            {
                                sv *= 60;
                            }
                            max = sv + RPMS.SVAL.Get().UCLs[i];
                            min = sv - RPMS.SVAL.Get().LCLs[i];
                            ok = min < value && value < max;
                        }

                        var val = $"{value} rpm";
                        var okColor = Color.Transparent;

                        if (RPMSIvtOn[RPMS.SVAL.Get().SVIdxs[i]])
                        {
                            okColor = ok ? Color.Lime : Color.Pink;
                        }

                        if (RPMSValues[i] != val || LblRPMS[i].BackColor != okColor)
                        {
                            RPMSValues[i] = val;
                            LblRPMS[i].Text = PREF2.Get.RPMS_HideValues ? "RPMS" : val;
                            if (LblRPMS[i].Visible)
                            {
                                LblRPMS[i].BackColor = okColor;
                            }
                            else
                            {
                                LblRPMS[i].BackColor = Color.Transparent;
                            }
                        }

                        // Motor Stop Detection
                        if (LblRPMS.All(x => x.BackColor == Color.Transparent || x.BackColor == Color.Lime))
                        {
                            RPMS_MotorStopTimer_Stop();
                        }
                        else if (LblRPMS.Any(x => x.BackColor == Color.Pink))
                        {
                            RPMS_MotorStopTimer_Start();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }
        private void RPMSMain_ConnectedChanged(object s, bool connected)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new TDelegate<object, bool>(RPMSMain_ConnectedChanged), s, connected);
            }
            else
            {
                try
                {
                    if (!connected)
                    {
                        //_plcPort?.WriteD1207_05_ToggleBMTimeout(true);
                        WriteAlarm3(5);
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }
        private void RPMSMain_Start()
        {
            if (RPMSMain != null)
            {
                RPMSMain.Start();
            }
        }

        private void RPMS_portSettingMenu_Click(object sender, EventArgs e)
        {
            try
            {
                RPMSMain?.ShowSettingDialog(Langs.Culture);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void RPMS_MotorStopTimer_Start()
        {
            try
            {
                var interval = RPMS.SVAL.Get().StopDetectionInterval_s * 1000;
                if (RPMSMotorStopTimer != null && RPMSMotorStopTimer?.Interval != interval)
                {
                    RPMSMotorStopTimer.Stop();
                    RPMSMotorStopTimer.Elapsed -= RPMS_MotorStopTimer_Elapsed;
                    RPMSMotorStopTimer.Dispose();
                    RPMSMotorStopTimer = null;
                }
                if (RPMSMotorStopTimer == null)
                {
                    RPMSMotorStopTimer = new System.Timers.Timer(interval);
                    RPMSMotorStopTimer.AutoReset = true;
                    RPMSMotorStopTimer.Elapsed += RPMS_MotorStopTimer_Elapsed;
                }
                if (RPMSMotorStopTimer?.Enabled == false)
                {
                    Debugs.Get.MMI.Info("[RPMS] Start Motor Stop Timer.");
                    RPMSMotorStopTimer?.Start();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void RPMS_MotorStopTimer_Stop()
        {
            try
            {
                if (RPMSMotorStopTimer?.Enabled == true)
                {
                    Debugs.Get.MMI.Info("[RPMS] Stop Motor Stop Timer.");
                    RPMSMotorStopTimer?.Stop();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void RPMS_MotorStopTimer_Elapsed(object s, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                RPMS_ToggleAlarm();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void RPMS_ToggleAlarm()
        {
            try
            {
                _plcPort?.WriteD1207_06_ToggleAlarm_BmMonitor();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void RPMS_D36()
        {
            try
            {
                if (PREF2.Get.UseRPMS)
                {
                    RPMSIvtOn[0] = D36_Switch.IsBitOn(0);
                    RPMSIvtOn[1] = D36_Switch.IsBitOn(1);
                    RPMSIvtOn[2] = D36_Switch.IsBitOn(2);
                    RPMSIvtOn[3] = D36_Switch.IsBitOn(3);
                    RPMSIvtOn[4] = D36_Switch.IsBitOn(4);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void RPMS_LblEntireTitles_Initial()
        {
            try
            {
                if (LblRPMSEntireTitles == null)
                {
                    LblRPMSEntireTitles = new List<Label>();
                }
                else
                {
                    LblRPMSEntireTitles.Clear();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void RPMS_LblEntireTiles_Add(Label label)
        {
            try
            {
                if (PREF2.Get.RPMS_EnableCoolMotors)
                {
                    LblRPMSEntireTitles.Add(label);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private string RPMS_GetLogPath()
        {
            var dirName = "Logs\\Log - RPMS";
            var fileName = $"{DateTime.Now:yyyy-MM-dd}.log";
            var filePath = System.IO.Path.Combine(".", dirName, fileName);

            return filePath;
        }
        private void RPMS_SaveLog()
        {
            try
            {
                var filePath = RPMS_GetLogPath();

                var firstTime = !System.IO.File.Exists(filePath);

                var names = new List<string>();
                var values = new List<string>();

                if (firstTime)
                    names.Add("Date");
                values.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                var isBot = false;
                for (int i = 0; i < PREF.Get().NumHeatZone && i < LblRPMS?.Count && i < LblRPMSEntireTitles?.Count; i++)
                {
                    isBot = i % 2 != 0;
                    if (isBot && !PREF2.Get.RPMS_UseBot)
                    {
                        continue;
                    }

                    if (firstTime)
                        names.Add(LblRPMSEntireTitles[i].Text);
                    values.Add(RPMSValues[i]);
                }

                if (PREF2.Get.RPMS_EnableCoolMotors)
                {
                    for (int i = 0, j = PREF.Get().NumHeatZone, k = PREF.Get().IdxCoolZone; i < PREF.Get().SetCoolNo && j < LblRPMS?.Count && k < LblRPMSEntireTitles?.Count; i++, j++, k++)
                    {
                        if (firstTime)
                            names.Add(LblRPMSEntireTitles[k].Text);
                        values.Add(RPMSValues[j]);
                    }
                }

                // Check directory
                if (!System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(filePath)))
                {
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(filePath));
                }

                // Save log
                using (var fs = new System.IO.FileStream(filePath, System.IO.FileMode.Append | System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.ReadWrite))
                {
                    using (var sw = new System.IO.StreamWriter(fs, Encoding.UTF8))
                    {
                        if (firstTime) sw.WriteLine(string.Concat(names.Select(x => $"{x}\t")));
                        sw.WriteLine(string.Concat(values.Select(x => $"{x}\t")));
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void RPMS_ShowLogViewer()
        {
            try
            {
                var dlg = new ProductionControl.PvLogViewer(this);
                dlg.UpdatePath(RPMS_GetLogPath());
                dlg.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void LblRPMS_Initial()
        {
            try
            {
                RPMSValues = new List<string>(new string[PREF.Get().NumHeatZone + PREF.Get().SetCoolNo]);
                for (int i = 0; i < RPMSValues?.Count; i++)
                {
                    RPMSValues[i] = "0 rpm";
                }
                LblRPMS = new List<Label>(new Label[PREF.Get().NumHeatZone + PREF.Get().SetCoolNo]);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void LblRPMS_Dispose()
        {
            try
            {
                LblRPMS?.ForEach(x => x.Dispose());
                LblRPMS = null;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void AddHeatLblRPMS(int i, bool isTop)
        {
            try
            {
                LblRPMS[i] = new Label()
                {
                    ForeColor = Color.Black,
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                };
                if (isTop)
                {
                    uiTopHeaterMonitorPanel.Controls.Add(LblRPMS[i]);
                }
                else
                {
                    uiBotHeaterMonitorPanel.Controls.Add(LblRPMS[i]);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void AddCoolLblRPMS(int i)
        {
            try
            {
                var j = PREF.Get().NumHeatZone + i;
                if (j < LblRPMS?.Count)
                {
                    LblRPMS[j] = new Label()
                    {
                        ForeColor = Color.Black,
                        BackColor = Color.Transparent,
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                    };
                    uiTopHeaterMonitorPanel.Controls.Add(LblRPMS[j]);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void LblRPMS_LocateHeatZone(int i, Size size, Point point)
        {
            try
            {
                var isBot = i % 2 != 0;
                LblRPMS[i].Visible = PREF2.Get.RPMS_IsVisible && (isBot ? PREF2.Get.RPMS_UseBot : true);

                LblRPMS[i].Font = new Font("Malgun Gothic", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                LblRPMS[i].Size = size;
                LblRPMS[i].Location = point;
                LblRPMS[i].Text = PREF2.Get.RPMS_HideValues ? "RPMS" : RPMSValues[i];// "0 rpm";

            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }                                                                  //RPMSValues[i] = "0 rpm";
        }

        private void LblRPMS_LocateCoolZone(int i, Size size, Point point)
        {
            try
            {
                var j = PREF.Get().NumHeatZone + i;
                if (j < LblRPMS?.Count)
                {
                    LblRPMS[j].Visible = PREF2.Get.RPMS_EnableCoolMotors && PREF2.Get.RPMS_IsVisible;
                    LblRPMS[j].Font = new Font("Malgun Gothic", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                    LblRPMS[j].Size = size;
                    LblRPMS[j].Location = point;
                    LblRPMS[j].Text = PREF2.Get.RPMS_HideValues ? "RPMS" : RPMSValues[j];// "0 rpm";
                                                                                         //RPMSValues[j] = "0 rpm";
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void LocateLblRPMS(int w11, int i)
        {
            try
            {
                LblRPMS[i].Location = new Point(LblRPMS[i].Location.X - w11, LblRPMS[i].Location.Y);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void LblRPMS_SettingChanged()
        {
            try
            {
                if (PREF2.Get.UseRPMS)
                {
                    var isBot = false;
                    for (int i = 0; i < LblRPMS?.Count; i++)
                    {
                        if (i < PREF.Get().NumHeatZone)
                        {
                            isBot = i % 2 != 0;
                            LblRPMS[i].Visible = PREF2.Get.RPMS_IsVisible && (isBot ? PREF2.Get.RPMS_UseBot : true);
                        }
                        else
                        {
                            LblRPMS[i].Visible = PREF2.Get.RPMS_EnableCoolMotors && PREF2.Get.RPMS_IsVisible;
                        }

                        LblRPMS[i].Text = PREF2.Get.RPMS_HideValues ? "RPMS" : RPMSValues[i];
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        /// //////////////////////////////////////////////////////////////////////////////////////
        /// //////////////////////////////////////////////////////////////////////////////////////
        /// //////////////////////////////////////////////////////////////////////////////////////

        private List<int> HoValues;
        private List<Label> LblHoMonitors;

        private string HO_GetLogPath()
        {
            var dirName = "Logs\\Log - HO Monitor";
            var fileName = $"{DateTime.Now:yyyy-MM-dd}.log";
            var filePath = System.IO.Path.Combine(".", dirName, fileName);

            return filePath;
        }
        private void HO_SaveLog()
        {
            try
            {
                var filePath = HO_GetLogPath();

                var firstTime = !System.IO.File.Exists(filePath);

                var names = new List<string>();
                var values = new List<string>();

                if (firstTime) names.Add("Date");
                values.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                for (int i = 0; i < LblHoMonitors?.Count && i < LblRPMSEntireTitles?.Count; i++)
                {
                    if (firstTime) names.Add($"{LblRPMSEntireTitles[i].Text}");
                    values.Add(LblHoMonitors[i].Text);
                }

                // Check directory
                if (!System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(filePath)))
                {
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(filePath));
                }

                // Save log
                using (var fs = new System.IO.FileStream(filePath, System.IO.FileMode.Append | System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.ReadWrite))
                {
                    using (var sw = new System.IO.StreamWriter(fs, Encoding.UTF8))
                    {
                        if (firstTime) sw.WriteLine(string.Concat(names.Select(x => $"{x}\t")));
                        sw.WriteLine(string.Concat(values.Select(x => $"{x}\t")));
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void HO_ShowLogViewer()
        {
            try
            {
                var dlg = new ProductionControl.PvLogViewer(this);
                dlg.UpdatePath(HO_GetLogPath());
                dlg.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void LblHoMonitors_LocateCool(int i, Size size, Point point)
        {
            try
            {
                var k = PREF.Get().IdxCoolZone + i;
                if (PREF.Get().SetCoolZoneUse && k < LblHoMonitors?.Count)
                {
                    LblHoMonitors[k].Visible = PREF2.Get.HO_IsVisible;
                    LblHoMonitors[k].Font = new Font("Malgun Gothic", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                    LblHoMonitors[k].Size = size;
                    LblHoMonitors[k].Location = point;
                    LblHoMonitors[k].Text = $"0 %";
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void LblHoMonitors_LocateHeat(int i, Size size, Point point)
        {
            try
            {
                LblHoMonitors[i].Visible = PREF2.Get.HO_IsVisible;
                LblHoMonitors[i].Font = new Font("Malgun Gothic", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                LblHoMonitors[i].Size = size;
                LblHoMonitors[i].Location = point;
                LblHoMonitors[i].Text = $"0 %";
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void LblHoMonitors_LocateEntry(Size size, Point point)
        {
            try
            {
                if (PREF.Get().SetFrontZoneUse && PREF.Get().IdxEntryZone < LblHoMonitors?.Count)
                {
                    LblHoMonitors[PREF.Get().IdxEntryZone].Visible = PREF2.Get.HO_IsVisible;
                    LblHoMonitors[PREF.Get().IdxEntryZone].Font = new Font("맑은 고딕", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                    LblHoMonitors[PREF.Get().IdxEntryZone].Size = size;
                    LblHoMonitors[PREF.Get().IdxEntryZone].Location = point;
                    LblHoMonitors[PREF.Get().IdxEntryZone].Text = $"0 %";
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void InitializeLblHoMonitors()
        {
            try
            {
                HoValues = new List<int>(new int[PREF.Get().NumEntireZone]);
                LblHoMonitors = new List<Label>(new Label[PREF.Get().NumEntireZone]);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void DisposeLblHoMonitors()
        {
            try
            {
                LblHoMonitors?.ForEach(x => x?.Dispose());
                LblHoMonitors = null;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void LocateLblHoMonitors(int w11, int i)
        {
            try
            {
                LblHoMonitors[i].Location = new Point(LblHoMonitors[i].Location.X - w11, LblHoMonitors[i].Location.Y);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void AddCoolLblHoMonitors(int i)
        {
            try
            {
                var k = PREF.Get().IdxCoolZone + i;
                if (PREF.Get().SetCoolZoneUse && k < LblHoMonitors?.Count)
                {
                    LblHoMonitors[k] = new Label()
                    {
                        ForeColor = Color.Black,
                        BackColor = Color.LightSteelBlue,
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                    };
                    uiTopHeaterMonitorPanel.Controls.Add(LblHoMonitors[k]);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void AddHeatLblHoMonitors(int i, bool isTop)
        {
            try
            {
                LblHoMonitors[i] = new Label()
                {
                    ForeColor = Color.Black,
                    BackColor = Color.LightSteelBlue,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                };
                if (isTop)
                {
                    uiTopHeaterMonitorPanel.Controls.Add(LblHoMonitors[i]);
                }
                else
                {
                    uiBotHeaterMonitorPanel.Controls.Add(LblHoMonitors[i]);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        private void AddEntryLblHoMonitors()
        {
            try
            {
                if (PREF.Get().SetFrontZoneUse && PREF.Get().IdxEntryZone < LblHoMonitors?.Count)
                {
                    LblHoMonitors[PREF.Get().IdxEntryZone] = new Label()
                    {
                        ForeColor = Color.Black,
                        BackColor = Color.LightSteelBlue,
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                    };
                    pnlPageDisplay1.Controls.Add(LblHoMonitors[PREF.Get().IdxEntryZone]);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void HideLblHoMonitors()
        {
            if (PREF2.Get.HO_Enabled)
            {
                try
                {
                    for (int i = 0; i < LblHoMonitors?.Count; i++)
                    {
                        LblHoMonitors[i].Visible = PREF2.Get.HO_IsVisible;
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }
        private void UpdateData_HoMonitors(int idx, int value)
        {
            if (LblHoMonitors == null)
                return;

            try
            {
                if (idx < HoValues?.Count)
                {
                    HoValues[idx] = value / 10;
                }

                if (idx < PREF.Get().NumHeatZone)
                {
                    LblHoMonitors[idx].Text = $"{HoValues[idx]} %";
                }
                else if (PREF.Get().SetFrontZoneUse && idx == PREF.Get().IdxEntryZone)
                {
                    LblHoMonitors[idx].Text = $"{HoValues[idx]} %";
                }
                else if (PREF.Get().SetCoolZoneUse && PREF.Get().IdxCoolZone <= idx && idx < PREF.Get().IdxCoolZone + PREF.Get().NumCoolZone)
                {
                    LblHoMonitors[idx].Text = $"{HoValues[idx]} %";
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        public int GetInnerPcbCount(int laneIdx)
        {
            if (laneIdx < uiPcbMotionView?.Length)
                return uiPcbMotionView[laneIdx].GetPcbCount();
            else
                return 0;
        }


        private ToolStripLabel LblSleepModeState;
        private System.Timers.Timer Sleep1Timer;
        private System.Timers.Timer Sleep2Timer;

        private REF.SLEEP_MODE_STATE _SleepModeState = REF.SLEEP_MODE_STATE.Normal;

        private void SleepMode_Apply()
        {
            try
            {
                Debugs.Get.MMI.Info("SleepMode_Apply");
                _plcPort?.WriteD1215_00_SetSleepModeState(_SleepModeState);
                if (PREF2.Get.SleepModeEnabled)
                {
                    SleepMode_CreateSleepModeFiles();
                    SleepMode_InitialUI();
                    SleepMode_Sleep1Timer_Initial();
                    SleepMode_Sleep2Timer_Initial();
                }
                else
                {
                    SleepMode_Sleep1Timer_Dispose();
                    SleepMode_Sleep2Timer_Dispose();
                    SleepMode_DisposeUI();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_CreateSleepModeFiles()
        {
            try
            {
                if (!System.IO.File.Exists(SleepModeSV.Get().SleepMode1_FilePath))
                {
                    JOB.SetRecipeData(new JOB());
                    JOB.Save(SleepModeSV.Get().SleepMode1_FilePath);
                    System.IO.File.SetAttributes(SleepModeSV.Get().SleepMode1_FilePath, System.IO.FileAttributes.Hidden);
                }

                if (!System.IO.File.Exists(SleepModeSV.Get().SleepMode2_FilePath))
                {
                    JOB.SetRecipeData(new JOB());
                    JOB.Save(SleepModeSV.Get().SleepMode2_FilePath);
                    System.IO.File.SetAttributes(SleepModeSV.Get().SleepMode2_FilePath, System.IO.FileAttributes.Hidden);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_ShowEditSleep1File()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(SleepMode_ShowEditSleep1File));
            }
            else
            {
                try
                {
                    if (!System.IO.File.Exists(SleepModeSV.Get().SleepMode1_FilePath))
                    {
                        JOB.SetRecipeData(new JOB());
                        JOB.Save(SleepModeSV.Get().SleepMode1_FilePath);
                        System.IO.File.SetAttributes(SleepModeSV.Get().SleepMode1_FilePath, System.IO.FileAttributes.Hidden);
                    }

                    System.IO.File.SetAttributes(SleepModeSV.Get().SleepMode1_FilePath, System.IO.FileAttributes.Normal);

                    Debugs.Get.MMI.Info("ShowEditSleep1File");
                    var dlg = new RecipeForm(this, RecipeForm.MODE_MODIFY);
                    dlg.SetSleepMode(true);
                    dlg.SetOneFileEditing(SleepModeSV.Get().SleepMode1_FilePath);
                    dlg.ShowDialog(this);

                    System.IO.File.SetAttributes(SleepModeSV.Get().SleepMode1_FilePath, System.IO.FileAttributes.Hidden);

                    Notice("Edited File of Sleep Lv.1.");
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        private void SleepMode_ShowEditSleep2File()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(SleepMode_ShowEditSleep2File));
            }
            else
            {
                try
                {
                    if (!System.IO.File.Exists(SleepModeSV.Get().SleepMode2_FilePath))
                    {
                        JOB.SetRecipeData(new JOB());
                        JOB.Save(SleepModeSV.Get().SleepMode2_FilePath);
                        System.IO.File.SetAttributes(SleepModeSV.Get().SleepMode2_FilePath, System.IO.FileAttributes.Hidden);
                    }

                    System.IO.File.SetAttributes(SleepModeSV.Get().SleepMode2_FilePath, System.IO.FileAttributes.Normal);

                    Debugs.Get.MMI.Info("ShowEditSleep2File");
                    var dlg = new RecipeForm(this, RecipeForm.MODE_MODIFY);
                    dlg.SetSleepMode(true);
                    dlg.SetOneFileEditing(SleepModeSV.Get().SleepMode2_FilePath);

                    dlg.ShowDialog(this);
                    dlg.Close();

                    System.IO.File.SetAttributes(SleepModeSV.Get().SleepMode2_FilePath, System.IO.FileAttributes.Hidden);

                    Notice("Edited File of Sleep Lv.2.");
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        private void SleepMode_InitialUI()
        {
            try
            {
                if (LblSleepModeState == null)
                {
                    LblSleepModeState = new ToolStripLabel("SLEEP")
                    {
                        BackColor = Color.DarkBlue,
                        ForeColor = Color.WhiteSmoke,
                        Alignment = ToolStripItemAlignment.Left,
                        AutoSize = false,
                        Margin = new Padding(1, 0, 1, 0),
                        Size = new Size(130, uiMainToolStrip.Size.Height),
                        Font = new Font("맑은 고딕", 15, FontStyle.Bold),
                        DoubleClickEnabled = true,
                        Visible = false,
                    };

                    if (!uiMainToolStrip.Items.Contains(LblSleepModeState))
                    {
                        uiMainToolStrip.Items.Add(LblSleepModeState);
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_DisposeUI()
        {
            try
            {
                if (LblSleepModeState != null)
                {
                    if (uiMainToolStrip.Items.Contains(LblSleepModeState))
                    {
                        uiMainToolStrip.Items.Remove(LblSleepModeState);
                    }
                    LblSleepModeState.Dispose();
                    LblSleepModeState = null;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_StartSleepMode()
        {
            try
            {
                SleepMode_Sleep1Timer_Start();
                SleepMode_Sleep2Timer_Start();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_StopSleepMode()
        {
            try
            {
                SleepMode_Sleep1Timer_Stop();
                SleepMode_Sleep2Timer_Stop();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_OnSleepModeSettingChanged()
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;

            try
            {
                if (SleepModeSV.Get().SleepMode1_Enabled && Sleep1Timer.Interval != SleepModeSV.Get().SleepMode1_Interval * 1000)
                {
                    Debugs.Get.MMI.Info("Restart Sleep Lv.1 Timer.");
                    var restart = Sleep1Timer.Enabled;
                    SleepMode_Sleep1Timer_Dispose();
                    SleepMode_Sleep1Timer_Initial();
                    if (restart)
                        SleepMode_Sleep1Timer_Start();
                }

                if (SleepModeSV.Get().SleepMode2_Enabled && Sleep2Timer.Interval != SleepModeSV.Get().SleepMode2_Interval * 1000)
                {
                    Debugs.Get.MMI.Info("Restart Sleep Lv.2 Timer.");
                    var restart = Sleep2Timer.Enabled;
                    SleepMode_Sleep2Timer_Dispose();
                    SleepMode_Sleep2Timer_Initial();
                    if (restart)
                        SleepMode_Sleep2Timer_Start();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        #region Sleep1

        private void SleepMode_Sleep1Timer_Initial()
        {
            try
            {
                if (Sleep1Timer == null && SleepModeSV.Get().SleepMode1_Interval > 0)
                {
                    Debugs.Get.MMI.Info("Sleep1Timer_Initial");
                    Sleep1Timer = new System.Timers.Timer();
                    Sleep1Timer.AutoReset = false;
                    Sleep1Timer.Interval = SleepModeSV.Get().SleepMode1_Interval * 1000;
                    Sleep1Timer.Elapsed += SleepMode_Sleep1Timer_Elapsed;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_Sleep1Timer_Dispose()
        {
            try
            {
                if (Sleep1Timer != null)
                {
                    Debugs.Get.MMI.Info("Sleep1Timer_Dispose");
                    SleepMode_Sleep1Timer_Stop();
                    Sleep1Timer.Elapsed -= SleepMode_Sleep1Timer_Elapsed;
                    Sleep1Timer.Dispose();
                    Sleep1Timer = null;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_Sleep1Timer_Elapsed(object s, EventArgs e)
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;
            if (!SleepModeSV.Get().SleepMode1_Enabled)
                return;

            try
            {
                Debugs.Get.MMI.Info("Sleep1Timer_Elapsed");
                SleepMode_ExeSleep1();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_Sleep1Timer_Start()
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;
            if (!SleepModeSV.Get().SleepMode1_Enabled)
                return;
            if (_SleepModeState == REF.SLEEP_MODE_STATE.Sleep1 || _SleepModeState == REF.SLEEP_MODE_STATE.Sleep2)
                return;

            try
            {
                SleepMode_Sleep1Timer_Initial();

                if (!Sleep1Timer.Enabled)
                {
                    Debugs.Get.MMI.Info("Sleep1Timer_Start");
                    Sleep1Timer?.Start();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_Sleep1Timer_Stop()
        {
            try
            {
                if (Sleep1Timer.Enabled)
                {
                    Debugs.Get.MMI.Info("Sleep1Timer_Stop");
                    Sleep1Timer?.Stop();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        #endregion

        #region Sleep2

        private void SleepMode_Sleep2Timer_Initial()
        {
            try
            {
                if (Sleep2Timer == null && SleepModeSV.Get().SleepMode2_Interval > 0)
                {
                    Debugs.Get.MMI.Info("Sleep2Timer_Initial");
                    Sleep2Timer = new System.Timers.Timer();
                    Sleep2Timer.AutoReset = false;
                    Sleep2Timer.Interval = SleepModeSV.Get().SleepMode2_Interval * 1000;
                    Sleep2Timer.Elapsed += SleepMode_Sleep2Timer_Elapsed;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_Sleep2Timer_Dispose()
        {
            try
            {
                if (Sleep2Timer != null)
                {
                    Debugs.Get.MMI.Info("Sleep2Timer_Dispose");
                    SleepMode_Sleep2Timer_Stop();
                    Sleep2Timer.Elapsed -= SleepMode_Sleep2Timer_Elapsed;
                    Sleep2Timer.Dispose();
                    Sleep2Timer = null;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_Sleep2Timer_Elapsed(object s, EventArgs e)
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;
            if (!SleepModeSV.Get().SleepMode2_Enabled)
                return;

            try
            {
                Debugs.Get.MMI.Info("Sleep2Timer_Elapsed");
                SleepMode_ExeSleep2();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_Sleep2Timer_Start()
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;
            if (!SleepModeSV.Get().SleepMode2_Enabled)
                return;
            if (_SleepModeState == REF.SLEEP_MODE_STATE.Sleep2)
                return;

            try
            {
                SleepMode_Sleep2Timer_Initial();

                if (!Sleep2Timer.Enabled)
                {
                    Debugs.Get.MMI.Info("Sleep2Timer_Start");
                    Sleep2Timer?.Start();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SleepMode_Sleep2Timer_Stop()
        {
            try
            {
                if (Sleep2Timer.Enabled)
                {
                    Debugs.Get.MMI.Info("Sleep2Timer_Stop");
                    Sleep2Timer?.Stop();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        #endregion

        private void SleepMode_ExeSleep1()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(SleepMode_ExeSleep1));
            }
            else
            {
                if (!PREF2.Get.SleepModeEnabled || !SleepModeSV.Get().SleepMode1_Enabled || _SleepModeState == REF.SLEEP_MODE_STATE.Sleep1 || _SleepModeState == REF.SLEEP_MODE_STATE.Sleep2)
                    return;

                try
                {
                    Debugs.Get.MMI.Info("ExeSleep1");

                    _SleepModeState = REF.SLEEP_MODE_STATE.Sleep1;
                    _plcPort?.WriteD1215_00_SetSleepModeState(_SleepModeState);

                    LblSleepModeState.Text = "SLEEP";
                    LblSleepModeState.Visible = true;

                    SleepModeSV.Get().Wakeup_FileNameWithExt = Path.GetFileName(PREF.Get().SetCurrentJobFileName);
                    SleepModeSV.Set();

                    ChangeJobAutomaticallyWithPath(SleepModeSV.Get().SleepMode1_FilePath, true);

                    Notice($"Sleep Mode Lv 1.  [{SleepModeSV.Get().Wakeup_FileNameWithExt}] ▶ [{SleepModeSV.Get().SleepMode1_FileNameWithExt}]");
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        private void SleepMode_ExeSleep2()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(SleepMode_ExeSleep2));
            }
            else
            {
                if (!PREF2.Get.SleepModeEnabled || !SleepModeSV.Get().SleepMode2_Enabled || _SleepModeState == REF.SLEEP_MODE_STATE.Sleep2)
                    return;

                try
                {
                    Debugs.Get.MMI.Info("ExeSleep2");

                    _SleepModeState = REF.SLEEP_MODE_STATE.Sleep2;
                    _plcPort?.WriteD1215_00_SetSleepModeState(_SleepModeState);

                    LblSleepModeState.Text = "HIBERNATE";
                    LblSleepModeState.Visible = true;

                    ChangeJobAutomaticallyWithPath(SleepModeSV.Get().SleepMode2_FilePath, true);

                    Notice($"Sleep Mode Lv 2.  [{SleepModeSV.Get().SleepMode1_FileNameWithExt}] ▶ [{SleepModeSV.Get().SleepMode2_FileNameWithExt}]");
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        private void SleepMode_ExeWakeup()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(SleepMode_ExeWakeup));
            }
            else
            {
                if (!PREF2.Get.SleepModeEnabled || _SleepModeState == REF.SLEEP_MODE_STATE.Normal)
                    return;

                try
                {
                    Debugs.Get.MMI.Info("ExeWakeup");

                    var preSleepModeState = _SleepModeState;
                    _SleepModeState = REF.SLEEP_MODE_STATE.Normal;
                    _plcPort?.WriteD1215_00_SetSleepModeState(_SleepModeState);

                    LblSleepModeState.Visible = false;

                    ChangeJobAutomaticallyWithPath(SleepModeSV.Get().Wakeup_FilePath, true);

                    Notice($"Wake Up. [{(preSleepModeState == REF.SLEEP_MODE_STATE.Sleep1 ? SleepModeSV.Get().SleepMode1_FileNameWithExt : SleepModeSV.Get().SleepMode2_FileNameWithExt)}] ▶ [{SleepModeSV.Get().Wakeup_FileNameWithExt}]");
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        private string SleepMode_SecToTime(int sec)
        {
            var time = TimeSpan.FromSeconds(sec);
            var h = time.Hours;
            var m = time.Minutes;
            var s = time.Seconds;
            var str = $"{h:00}:{m:00}:{s:00}";
            return str;
        }


        private void SEVT_SaveProductCountLogs()
        {
            if (PREF.Get().ProductCountLogUse && !string.IsNullOrEmpty(PREF.Get().ProductCountLogDirectory) && _productLogCount != null)
            {
                try
                {
                    DateTime now = DateTime.Now;
                    CultureInfo ci = CultureInfo.CreateSpecificCulture("en-US");
                    string filename = GetFileName(PREF.Get().ProductCountLogDirectory, SEVT_GetProductCountLogFileName(now));

                    int hours = Convert.ToInt32(now.ToString("HH", ci));
                    if (hours == 0)
                    {
                        hours = 24;
                    }
                    bool fileCreated = false;
                    if (!System.IO.File.Exists(filename))
                    {
                        RemoveRemindEventLog(PREF.Get().ProductCountLogDirectory, 30);
                        fileCreated = true;
                    }

                    var value = new StringBuilder("[Process Info]");
                    value.Append("\r\nRecipe ID=" + GetCurrentFileName());
                    value.Append("\r\nDate=" + now.ToString("yyyy-MM-dd", ci));
                    value.Append("\r\nTIME=" + now.ToString("HH:mm:ss", ci));

                    value.Append("\r\n\r\n[Hourly Product Count]");
                    int total = 0;
                    for (int i = 0; i < _productLogCount.Length; i++)
                    {
                        if (fileCreated)
                        {
                            _productLogCount[i] = 0;
                        }
                        if (i + 1 == hours)
                        {
                            _productLogCount[i]++;
                        }
                        value.Append("\r\n" + (i + 1) + "=" + _productLogCount[i]);
                        total += _productLogCount[i];
                    }
                    value.Append("\r\nDay Total=" + total);
                    value.Append("\r\nMachine Total=" + (uiOutCountDisplay != null ? uiOutCountDisplay.GetAllValue().ToString() : "0"));

                    using (var fs = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                    {
                        using (var sw = new StreamWriter(fs, Encoding.UTF8))
                        {
                            sw.WriteLine(value.ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        private void SEVT_InitializeProductCountLog()
        {
            if (PREF.Get().ProductCountLogUse && !string.IsNullOrEmpty(PREF.Get().ProductCountLogDirectory))
            {
                if (_productLogCount == null)
                {
                    _productLogCount = new int[24];
                }

                var now = DateTime.Now;
                var filename = GetFileName(PREF.Get().ProductCountLogDirectory, SEVT_GetProductCountLogFileName(now));

                if (new FileInfo(filename).Exists)
                {
                    for (int i = 0; i < _productLogCount.Length; i++)
                    {
                        _productLogCount[i] = GetIniValue("Hourly Product Count", (i + 1).ToString(), filename);
                    }
                }
            }
        }

        private string SEVT_GetProductCountLogFileName(DateTime now)
        {
            return string.Format("{0:yyyyMMdd}", now) + "_ProductCount.txt";
        }

        delegate void ProcessModelChangeServerData(string message);
        private TSM_Reflow.SSMC.NModelChangeServer ssmcSock = null;
        private bool m_flagTenSecWait = true;
        private string[] m_rcpNames = new string[2];
        public string ssmcAddress = "";
        private TSM_Reflow.SSMC.SSMCLogDialog uiSsmcLogDialog;
        private TSM_Reflow.SSMC.ModelChangeWaitingProgress uiWaitingByModelChangingDialog;

        public bool IsRunSSMC()
        {
            return uiWaitingByModelChangingDialog != null && uiWaitingByModelChangingDialog.Visible;
        }

        public int LaneNum
        {
            get
            {
                if (IsDualProgram())
                    return 2;
                else
                    return 1;
            }
        }
        public string EquipName
        {
            get
            {
                return "";
            }
        }

        public bool CloseWaitingDialogOfSsmc(Type tp, bool close)
        {
            foreach (Object activeForm in System.Windows.Forms.Application.OpenForms)
            {
                if (activeForm.GetType() == tp)
                {
                    if (close)
                    {
                        ((ModelChangeWaitingProgress)activeForm).Close();
                    }
                    return true;
                }
            }
            return false;
        }

        private void CloseWaitingDialogOfSsmc()
        {
            if (IsRunSSMC())
            {
                CloseWaitingDialogOfSsmc(uiWaitingByModelChangingDialog.GetType(), true);
            }
        }

        void InitializeSSMC()
        {
            if (PREF.Get().SetUseSSMC)
            {
                if (ssmcSock == null)
                {
                    ssmcSock = new TSM_Reflow.SSMC.NModelChangeServer(PREF.Get().SetSSMCPort);
                    ssmcSock.Recive += new TSM_Reflow.SSMC.NModelChangeServer.ReciveHandler(ssmcSock_Received);
                    ssmcSock.Connection += new TSM_Reflow.SSMC.NModelChangeServer.ConnectionHandler(ssmcSock_Connected);
                    ssmcSock.ServerRunStatus += new TSM_Reflow.SSMC.NModelChangeServer.ServerRunHandler(ssmcSock_ServerRunStatus);
                }
                //mmiLogger.Info( "[SSMC] socket initialized." );
            }
        }
        void SSMC_Setup()
        {
            if (PREF.Get().SetUseSSMC)
            {
                if (ssmcSock != null)
                {
                    SSMC_Initialize();
                }
            }
            else
            {
                if (ssmcSock != null)
                {
                    SSMC_Close();
                }
            }

            //mmiLogger.Info( "[SSMC] Setup" );
        }
        public void SSMC_Initialize()
        {
            if (ssmcSock != null)
            {
                ssmcSock.ChangePort(PREF.Get().SetSSMCPort);

                SSMC_ResetSmema();

                SSMC_WriteLog_Debug("[START SSMC SERVER]");
            }

            //mmiLogger.Info( "[SSMC] Initialize" );
        }
        public void SSMC_ResetSmema()
        {
            if (_plcPort != null)
            {
                if (REF.IsOn(SMEMA_Block1, REF.B00) || REF.IsOn(SMEMA_Block2, REF.B00))
                {
                    int[] addrs = new int[]
                    {
                        (int)DM.D291_SV_SSMC_SMEMA_BLOCK1,
                        (int)DM.D292_SV_SSMC_SMEMA_BLOCK2
                    };
                    string[] values = new string[]
                    {
                        String.Format("{0:X4}", REF.SetOff(SMEMA_Block1, REF.B00)),
                        String.Format("{0:X4}", REF.SetOff(SMEMA_Block2, REF.B00))
                    };
                    _plcPort.Write(addrs, values);
                }
            }
        }
        void SSMC_Close()
        {
            ssmcSock.Close();
            SetWaitingDialogAndShow(true);
            WriteSMEMABlocks(false);

            Notice("SSMC Server Close");
            uiMenu_SSMC.Visible = false;

            //mmiLogger.Info( "[SSMC] ssmc socket closed." );
        }
        void ssmcSock_Connected(bool Connected)
        {
            this.Invoke(new Action(() =>
            {
                //Console.WriteLine("[SSMC] Connect : " + Connected.ToString());
                //mmiLogger.Info( Connected ? "[SSMC] ON" : "[SSMC] OFF" );

                uiMenu_SSMC.ForeColor = Connected ? Color.Blue : Color.Black;
                uiMenu_SSMC.Text = Connected ? "SSMC ON" : "SSMC OFF";

                if (!Connected)
                {
                    SetWaitingDialogAndShow(true);
                    WriteSMEMABlocks(false);
                }
                else
                {
                    SetWaitingDialogAndShow(false);
                }

                m_rcpNames[0] = JobName;
                m_rcpNames[1] = JobName;
            }));
        }
        void ssmcSock_ServerRunStatus(bool run, string desc)
        {
            Notice((run ? "SSMC Server On" : Langs.MESSAGE_SSMC_SERVER_PORT_IS_IN_USE) + "(" + ssmcSock.Port + ")");

            if (!run)
            {
                SSMC_WriteLog_Debug("[SOCKET EXCEPTION]\t" + desc);
            }

            uiMenu_SSMC.Visible = run;
        }
        public void ssmcSock_Received(string message)
        {
            this.BeginInvoke(new ProcessModelChangeServerData(ssmcSock_Received_MsgHandler), new object[] { message });
        }
        void ssmcSock_Received_MsgHandler(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                //mmiLogger.Info( "[SSMC: RCV]" + message );
                int stxindex = message.IndexOf(TSM_Reflow.SSMC.NModelChangeServer.STX);
                int etxindex = message.IndexOf(TSM_Reflow.SSMC.NModelChangeServer.ETX);
                if (stxindex >= 0 && etxindex >= 0)
                {
                    string msg = message.Substring(stxindex + 1, etxindex - 1);
                    char[] token = { '^' };
                    string[] split = msg.Split(token);

                    switch (split[0])
                    {
                        case "MInfo": SndAck_MInfo(); break;
                        case "MVer": SndAck_MVer(split); break;
                        case "MModel": SndAck_MModel(split); break;
                        case "MSize": SndAck_MSize(split); break;
                        case "MWait": SndAck_MWait(split); break;
                        case "MChange": SndAck_MChange(split); break;
                        case "MStatus": SndAck_MStatus(split); break;
                        case "MStop": SndAck_MStop(split); break;
                        case "MPause": SndAck_MPause(split); break;
                        case "MRun": SndAck_MRun(split); break;
                        case "MMatch": SndAck_MMatch(split); break;
                        case "MMode": SndAck_MMode(split); break;
                    }
                }
            }
        }
        void SndAck_MInfo()
        {
            string ack = ssmcSock.BroadcastInfo(EquipName, LaneNum);
            SSMC_WriteLog_Debug(ack);

            //mmiLogger.Info( string.Format( "[SSMC] {0}", ack ) );
        }
        void SndAck_MVer(string[] split)
        {
            string ack = ssmcSock.BroadcastVer(split[1]);
            SSMC_WriteLog_Debug(ack);

            //mmiLogger.Info( string.Format( "[SSMC] {0}", ack ) );
        }
        void SndAck_MModel(string[] split)
        {
            string jobname = uiMainMidTop_Tbx_FileName.Text.Substring(0, uiMainMidTop_Tbx_FileName.Text.IndexOf('.'));

            if (split[2].Equals(TSM_Reflow.SSMC.NModelChangeServer.MODEL_SP_FRONT) || split[2].Equals(TSM_Reflow.SSMC.NModelChangeServer.MODEL_SP_REAR))
            {
                string ack = ssmcSock.BroadCastModel(split[1], split[2], jobname);
                SSMC_WriteLog_Debug(ack);

                //mmiLogger.Info( string.Format( "[SSMC] {0}", ack ) );
            }
            else
            {
                SSMC_WriteLog_Debug(ssmcSock.BoradcastModel_Dual(split[1], split[2], m_rcpNames));
            }
        }
        void SndAck_MSize(string[] split)
        {
            string jobname = uiMainMidTop_Tbx_FileName.Text.Substring(0, uiMainMidTop_Tbx_FileName.Text.IndexOf('.'));
            if (split[2].Equals(TSM_Reflow.SSMC.NModelChangeServer.MODEL_SP_FRONT))
            {
                string sentMsg = ssmcSock.BroadcastMSize(split[1], split[2], jobname, (float)PV.Get.CvwSvs[0]);
                SSMC_WriteLog_Debug(sentMsg);

                //mmiLogger.Info( string.Format( "[SSMC] {0}", sentMsg ) );
            }
            else if (split[2].Equals(TSM_Reflow.SSMC.NModelChangeServer.MODEL_SP_REAR))
            {
                string sentMsg = ssmcSock.BroadcastMSize(split[1], split[2], jobname, (float)PV.Get.CvwSvs[1]);
                SSMC_WriteLog_Debug(sentMsg);

                //mmiLogger.Info( string.Format( "[SSMC] {0}", sentMsg ) );
            }
            else
            {
                string sentMsg = ssmcSock.BroadcastSize_Dual(split[1], split[2], jobname, PV.Get.CvwSvs.Select(x => (float)x).ToArray());
                SSMC_WriteLog_Debug(sentMsg);

                //mmiLogger.Info( string.Format( "[SSMC] {0}", sentMsg ) );
            }
        }
        void SndAck_MWait(string[] split)
        {
            int innerCnt = GetInnerPcbCount();
            int maxTime = 0;
            string szMaxTime = "0";
            int ack = (int)TSM_Reflow.SSMC.NModelChangeServer.MWait_Status.Wait;
            try
            {
                SwitchSmemaBlocking(true);

                if (IsAlarmOccured)
                {
                    ack = (int)TSM_Reflow.SSMC.NModelChangeServer.MWait_Status.CheckUser;
                }
                else if (IsPcbInReflow)
                {
                    ack = (int)TSM_Reflow.SSMC.NModelChangeServer.MWait_Status.Working;
                    for (int i = 0; i < uiPcbMotionView.Length; i++)
                    {
                        int timeRemainder = ComputePassedTimeOfPcb(i);
                        maxTime = timeRemainder > maxTime ? timeRemainder : maxTime;
                    }
                    maxTime += 10 + PV.Get.D286PcbStopErrorCheckTime/*PcbStopCheckTime*/; // offset;
                    szMaxTime = maxTime.ToString();
                }
                else if (m_flagTenSecWait)
                {
                    ack = (int)TSM_Reflow.SSMC.NModelChangeServer.MWait_Status.Working;
                    szMaxTime = "10";
                    m_flagTenSecWait = !m_flagTenSecWait;
                }
                else
                {
                    m_flagTenSecWait = !m_flagTenSecWait;
                    ack = (int)TSM_Reflow.SSMC.NModelChangeServer.MWait_Status.Wait;
                }
            }
            catch (Exception ex)
            {
                ack = (int)NModelChangeServer.MWait_Status.Error;
                Debugs.Get.MMI.Error(ex);
            }
            finally
            {
                string sentMsg = ssmcSock.BroadcastMWait(split[1], split[2], ack, szMaxTime);

                SSMC_WriteLog_Debug(sentMsg);
                //mmiLogger.Info( string.Format( "[SSMC] {0}", sentMsg ) );
            }
        }
        void SndAck_MChange(string[] split)
        {
            int result = (int)TSM_Reflow.SSMC.NModelChangeServer.MChange_Result.Success;
            try
            {
                string[] rcpNames = split[3].Split(',');
                if (split[2] == "T")
                {
                    split[3] = rcpNames[0];
                    m_rcpNames[0] = rcpNames[0];
                    m_rcpNames[1] = rcpNames[1];
                }

                string recipeName = split[3];
                string pathOfRecipeFile = uiMainMidTop_Tbx_FilePath.Text + "\\" + recipeName + REF.JOB_FILE_EXTENSION;

                if (IsAlarmOccured)
                {
                    result = (int)TSM_Reflow.SSMC.NModelChangeServer.MChange_Result.UserConfirm;
                }
                else if (IsCvWidthChange)
                {
                    result = (int)TSM_Reflow.SSMC.NModelChangeServer.MChange_Result.Changing;
                }
                else if (!RecipeFileExists(recipeName) || IsPcbInReflow)
                {
                    result = (int)TSM_Reflow.SSMC.NModelChangeServer.MChange_Result.Failed;
                }
                else
                {
                    result = (int)TSM_Reflow.SSMC.NModelChangeServer.MChange_Result.Success;
                    SwitchSmemaBlocking(true);
                    RecipeChange(pathOfRecipeFile);
                    SwitchSmemaBlocking(false);
                }
            }
            catch (Exception ex)
            {
                result = (int)TSM_Reflow.SSMC.NModelChangeServer.MChange_Result.Error;
                Debugs.Get.MMI.Error(ex);
            }
            finally
            {
                string ackMsg = ssmcSock.BroadcastChange(split[1], split[2], result.ToString());
                SSMC_WriteLog_Debug(ackMsg);
                //mmiLogger.Info( string.Format( "[SSMC] {0}", ackMsg ) );
            }
        }
        void SndAck_MStatus(string[] split)
        {
            int result = (int)TSM_Reflow.SSMC.NModelChangeServer.MStatus_Result.Working;
            try
            {
                if (IsAlarmOccured)
                {
                    result = (int)TSM_Reflow.SSMC.NModelChangeServer.MStatus_Result.UserConfirm;
                }
                else if (IsCvWidthChange)
                {
                    result = (int)TSM_Reflow.SSMC.NModelChangeServer.MStatus_Result.Changing;
                }
                else if (IsPcbInReflow)
                {
                    result = (int)TSM_Reflow.SSMC.NModelChangeServer.MStatus_Result.Working;
                }
                else
                {
                    result = (int)TSM_Reflow.SSMC.NModelChangeServer.MStatus_Result.Ready;
                }
            }
            catch (Exception ex)
            {
                result = (int)TSM_Reflow.SSMC.NModelChangeServer.MStatus_Result.Error;
                Debugs.Get.MMI.Error(ex);
            }
            finally
            {
                string sentMsg = ssmcSock.BroadCastStatus(split[1], split[2], result.ToString());
                SSMC_WriteLog_Debug(sentMsg);
                //mmiLogger.Info( string.Format( "[SSMC] {0}", sentMsg ) );
            }
        }
        void SndAck_MStop(string[] split)
        {
            int result = (int)NModelChangeServer.MStop_Result.Success;
            try
            {
                ChangeManualRun();
                //Console.WriteLine("[SSMC] Alarm: {0}", IsAlarmOccured);
                if (IsAlarmOccured)
                {
                    result = (int)NModelChangeServer.MStop_Result.CheckUser;
                }
                //else if (IsPcbInReflow)
                //{
                //    result = (int)NModelChangeServer.MStop_Result.Fail;
                //}
                else
                {
                    result = (int)NModelChangeServer.MStop_Result.Success;
                }
            }
            catch (Exception ex)
            {
                result = (int)NModelChangeServer.MStop_Result.Error;
                Debugs.Get.MMI.Error(ex);
            }
            finally
            {
                string sentMsg = ssmcSock.BroadcastMStop(split[1], split[2], result);
                SSMC_WriteLog_Debug(sentMsg);
                //mmiLogger.Info( string.Format( "[SSMC] {0}", sentMsg ) );
            }
        }
        void SndAck_MPause(string[] split)
        {
            int result = (int)NModelChangeServer.MPause_Result.Fail;
            try
            {
                if (IsAlarmOccured)
                {
                    result = (int)NModelChangeServer.MPause_Result.CheckUser;
                }
                else if (IsPcbInReflow || IsCvWidthChange)
                {
                    result = (int)NModelChangeServer.MPause_Result.Fail;
                }
                else
                {
                    result = (int)NModelChangeServer.MPause_Result.Success;
                    ChangeStop();
                }
            }
            catch (Exception ex)
            {
                result = (int)NModelChangeServer.MPause_Result.Error;
                Debugs.Get.MMI.Error(ex);
            }
            finally
            {
                string ack = ssmcSock.BroadcastMStop(split[1], split[2], result);
                SSMC_WriteLog_Debug(ack);
                //mmiLogger.Info( string.Format( "[SSMC] {0}", ack ) );
            }
        }
        void SndAck_MRun(string[] split)
        {
            int result = (int)NModelChangeServer.MRun_Result.Success;
            try
            {
                if (IsAlarmOccured)
                {
                    result = (int)NModelChangeServer.MRun_Result.CheckUser;
                }
                else
                {
                    result = (int)NModelChangeServer.MRun_Result.Success;
                    SwitchSmemaBlocking(false);
                    ChangeReflowMode(REFLOW_MODE.AUTO);
                }
            }
            catch (Exception ex)
            {
                result = (int)NModelChangeServer.MRun_Result.Error;
                Debugs.Get.MMI.Error(ex);
            }
            finally
            {
                string ack = ssmcSock.BroadcastMRun(split[1], split[2], result);
                SSMC_WriteLog_Debug(ack);
                //mmiLogger.Info( string.Format( "[SSMC] {0}", ack ) );
            }
        }
        void SndAck_MMatch(string[] split)
        {
            List<string> infoList = GetModelListwithoutExt();
            string combinedModelList = CombineString(infoList, ",");

            string ackMsg = ssmcSock.BroadcastMMatch(split[1], split[2], infoList.Count, combinedModelList);

            SSMC_WriteLog_Debug(ackMsg);
            //mmiLogger.Info( string.Format( "[SSMC] {0}", ackMsg ) );
        }
        void SndAck_MMode(string[] split)
        {
            //List<string> infoList = GetModelList();
            //string combinedModelList = CombineString(infoList, ",");

            //string message = ssmcServer.BroadcastMMode(LaneNum, infoList.Count, combinedModelList);
            //SSMC_WriteLog_Debug(message);
        }
        bool RecipeFileExists(string recipeName)
        {
            if (Directory.Exists(uiMainMidTop_Tbx_FilePath.Text))
            {
                string recipePath = uiMainMidTop_Tbx_FilePath.Text + "\\" + recipeName + REF.JOB_FILE_EXTENSION;
                if (System.IO.File.Exists(recipePath))
                {
                    return true;
                }
            }
            return false;
        }
        void SwitchSmemaBlocking(bool blocking)
        {
            //flagSmemaBlock = blocking;
            //WriteSMEMABlocks(blocking);
        }
        int ComputePassedTimeOfPcb(int idxLane)
        {
            if (uiPcbMotionView[idxLane] == null)
                return 0;
            if (uiPcbMotionView[idxLane].LatestInputPcb == null)
                return 0;
            float distanceRemainder = _conveyorLength - uiPcbMotionView[idxLane].LatestInputPcb.CurrentPosition;
            if (distanceRemainder < 0)
                return 0;
            idxLane = PV.Get.CvsSvConverted.Length - 1 < idxLane ? PV.Get.CvsSvConverted.Length - 1 : idxLane;
            float speedOfConveyor = PV.Get.CvsSvConverted[idxLane];
            float minuteRemainder = distanceRemainder / speedOfConveyor;
            int toSecond = Convert.ToInt32(minuteRemainder * 60f);

            //Console.WriteLine("Length: {0} mm", distanceOfInOutSensor);
            //Console.WriteLine("Speed: {0} mm/min", conveyorSpeedSettingValues[idxLane < 2 ? idxLane : 0]);
            //Console.WriteLine("Last PCB Position: {0} mm", nConveyorControls[idxLane].LastPcb.Distance);
            //Console.WriteLine("remain time (s) : {0}", toSecond);

            return toSecond;
        }
        string CombineString(List<string> list, string seperator)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < list.Count; i++)
            {
                sb.Append(list[i]);
                sb.Append(seperator);
            }
            sb.Remove(sb.Length - 1, 1);

            return sb.ToString();
        }
        List<string> GetModelListwithoutExt()
        {
            List<string> modelList = new List<string>();

            string dir = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
            string[] files = Directory.GetFiles(dir, "*" + REF.JOB_FILE_EXTENSION);

            if (files == null)
                return null;
            if (files.Length < 1)
                return null;

            for (int i = 0; i < files.Length; i++)
            {
                int idx = files[i].IndexOf(REF.JOB_FILE_EXTENSION);

                string path = files[i].Remove(idx);
                modelList.Add(path.Replace(dir + @"\", ""));
            }

            return modelList;
        }
        void RecipeChange(string jobFilePath)
        {
            //mmiLogger.Info( "[STF] Model Change!!!" );
            this?.Invoke(new Action(() =>
            {
                ChangeJobAutomaticallyWithPath(jobFilePath);
            }));
        }
        int GetInnerPcbCount()
        {
            int innerCount = 0;
            if (uiPcbMotionView != null && uiPcbMotionView.Length > 0)
            {
                for (int i = 0; i < uiPcbMotionView.Length; i++)
                {
                    innerCount += uiPcbMotionView[i].GetPcbCount();
                }
            }

            return innerCount;
        }
        public void WriteSMEMABlocks(bool isBlock)
        {
            if (isBlock)
            {
                if (!REF.IsOn(SMEMA_Block1, REF.B00))
                {
                    SMEMA_Block1 = REF.SetOn(SMEMA_Block1, REF.B00);
                }

                if (!REF.IsOn(SMEMA_Block2, REF.B00))
                {
                    SMEMA_Block2 = REF.SetOn(SMEMA_Block2, REF.B00);
                }
            }
            else
            {
                if (REF.IsOn(SMEMA_Block1, REF.B00))
                {
                    SMEMA_Block1 = REF.SetOff(SMEMA_Block1, REF.B00);
                }
                if (REF.IsOn(SMEMA_Block2, REF.B00))
                {
                    SMEMA_Block2 = REF.SetOff(SMEMA_Block2, REF.B00);
                }
            }

            int[] addrs = new int[]
            {
                (int)DM.D291_SV_SSMC_SMEMA_BLOCK1,
                (int)DM.D292_SV_SSMC_SMEMA_BLOCK2
            };
            string[] values = new string[]
            {
                SMEMA_Block1.ToHex(),
                SMEMA_Block2.ToHex()
            };

            _plcPort.Write(addrs, values);

        }

        private void ShowLogDialogOfSSMC()
        {
            //mmiLogger.Info( "[MMI] Showing the ssmc log setting dialog." );
            if (uiSsmcLogDialog == null)
            {
                uiSsmcLogDialog = new TSM_Reflow.SSMC.SSMCLogDialog(this);
            }
            uiSsmcLogDialog.ShowDialog(this);
        }

        public void SetWaitingDialogAndShow(bool close)
        {
            uiWaitingByModelChangingDialog = new ModelChangeWaitingProgress(this);

            if (!close)
            {
                if (!CloseWaitingDialogOfSsmc(uiWaitingByModelChangingDialog.GetType(), false))
                {
                    uiWaitingByModelChangingDialog.Show(this);
                }
            }
            else
            {
                CloseWaitingDialogOfSsmc(uiWaitingByModelChangingDialog.GetType(), true);
            }
        }

        private void ReturnResult(string okSign)
        {
            string message = STF.ParseMessage.CombineMessage(okSign);
            _stfClient.Send(message);
            //PV.Get.DebugLog.Info($"[STF] 메시지 보냄: {message}");
        }

        private string CompareModel(string receivedModelName)
        {
            string currentModelName = GetCurrentFileName();
            if (currentModelName.Equals(receivedModelName))
            {
                return "OK";
            }
            else
            {
                return "NG";
            }
        }

        private void STFClient_Received(string receivedData)
        {
            _receivedDataFromSTF = STF.ParseMessage.TransLogMessage(receivedData);

            string receivedModelName = STF.ParseMessage.ExtractModelName(receivedData);
            string okNgSign = CompareModel(receivedModelName);
            if (okNgSign == "OK")
            {
                ReturnResult(okNgSign);
                Debugs.Get.MMI.Info("[STF] 기존 모델명과 동일합니다.");
            }
            else
            {
                // 지시받은 모델명이 현재 모델명과 다르면 모델 체인지를 진행한다.
                string pathOfChangingModelFile = Application.StartupPath + "\\Job\\" + receivedModelName + ".tsm";

                // 모델 셋업 파일을 확인하고 없으면 메시지를 띄우고 서버로 NG 신호를 보내고 진행하지 않는다.
                FileInfo fileInfo = new FileInfo(pathOfChangingModelFile);
                if (fileInfo.Exists == false)
                {
                    ReturnResult("NG");

                    //mmiLogger.Info("[STF] same file name was NOT existed.");
                    MessageBox.Show("모델 체인지에 필요한 모델 셋업 파일이 존재하지 않습니다.", "File Reading Error", System.Windows.Forms.MessageBoxButtons.OK);
                    return;
                }

                m_PathOfChangingModel = pathOfChangingModelFile;

                // 150821, 생산 중일 때 NG 신호를 서버로 송신하고, 생산 중이 아닐 때 OK 신호를 서버로 송신한다.
                if (IsPcbInEquip == false)
                {
                    // 미생산 중.
                    Debugs.Get.MMI.Info("[STF] not manufacturing...");

                    this?.Invoke(new Action(() =>
                    {
                        RecipeChange(m_PathOfChangingModel);
                    }));

                    ReturnResult("OK");
                    //logger.Info("[STF] 모델 체인지 완료 OK 리턴");
                    Debugs.Get.MMI.Info("[STF] 모델 체인지 완료 OK 리턴");
                }
                else
                {
                    // 생산 중
                    //logger.Info("[stf] manufacturing...");
                    Debugs.Get.MMI.Info("[STF] manufacturing...");
                    ReturnResult("NG");
                    Debugs.Get.MMI.Info("[STF] 생산 중이므로 NG 리턴.");
                    //logger.Info("[STF] 생산 중이므로 NG 리턴.");
                }
            }
        }

        private ToolStripLabel uiRsmsState;
        private TsmTCP.RSMS.ActiveSocket_1vsMany _rsmsActiveSocket;

        private void InitializeProcess_RSMS()
        {
            if (PREF.Get().RsmsEnabled)
            {
                if (uiRsmsState == null)
                {
                    uiRsmsState = new ToolStripLabel
                    {
                        Alignment = ToolStripItemAlignment.Right,
                        Size = new System.Drawing.Size(150, uiMainToolStrip.Height),
                        Font = new System.Drawing.Font("Malgun Gothic", 12, System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Bold),
                        TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                        Text = "RSMS : NG",
                        AutoSize = false,
                        BackColor = System.Drawing.Color.Red,
                        ToolTipText = $"127.0.0.1:9090",
                    };
                    uiMainToolStrip.Items.Add(uiRsmsState);
                }
                if (_rsmsActiveSocket == null)
                {
                    _rsmsActiveSocket = new TsmTCP.RSMS.ActiveSocket_1vsMany();
                    _rsmsActiveSocket.IP = "127.0.0.1";
                    _rsmsActiveSocket.PORT = 9090;
                    _rsmsActiveSocket.Connected += RSMS_Socket_Connected;
                    _rsmsActiveSocket.MessageReceived += RSMS_Socket_MessageReceived;
                    _rsmsActiveSocket.Initialize();
                }
            }
            else
            {
                if (_rsmsActiveSocket != null)
                {
                    _rsmsActiveSocket.MessageReceived -= RSMS_Socket_MessageReceived;
                    _rsmsActiveSocket.Connected -= RSMS_Socket_Connected;
                    _rsmsActiveSocket.Dispose();
                    _rsmsActiveSocket = null;
                }
                if (uiRsmsState != null)
                {
                    if (uiMainToolStrip.Items.Contains(uiRsmsState))
                    {
                        uiMainToolStrip.Items.Remove(uiRsmsState);
                    }
                    uiRsmsState.Dispose();
                    uiRsmsState = null;
                }
            }
        }

        private void RSMS_Socket_MessageReceived(object s, string message)
        {
            if (!PREF.Get().RsmsEnabled)
                return;

            if (string.IsNullOrEmpty(message))
                return;

            var data = TPacket<THeader>.Parse(message);
            if (data.Head == THeader.Mode.RSMS_Alarm)
            {
                var alarm = TPacket<RTSM_AlarmPacket>.Parse(message);
                //PV.Get.DebugLog.Info($"\t[RSMS] [R] {alarm}");
            }
        }

        private void RSMS_Socket_Connected(object s, bool connected)
        {
            this.Invoke(new Action(() =>
            {
                if (!PREF.Get().RsmsEnabled)
                    return;

                if (connected)
                {
                    uiRsmsState.BackColor = System.Drawing.Color.Green;
                    uiRsmsState.Text = "RSMS Link : OK";

                    var jonName = PV.Get.JobNameNoExt;
                    RSMS_OnRecipeChanged(JobName);
                }
                else
                {
                    uiRsmsState.BackColor = System.Drawing.Color.Red;
                    uiRsmsState.Text = "RSMS Link : NG";
                }
            }));
        }

        private void RSMS_OnRecipeChanged(string filePath)
        {
            if (!PREF.Get().RsmsEnabled)
                return;

            var data = new RTSM_RecipePacket
            {
                RecipeMode = RTSM_RecipePacket.RECIPE_MODE.CHANGE,
                Name = System.IO.Path.GetFileNameWithoutExtension(filePath),
            };

            var message = TPacket<RTSM_RecipePacket>.GetPacket(data);
            _rsmsActiveSocket?.Send(message);

            //PV.Get.DebugLog.Info($"\t[RSMS] [S] {message}");
        }

        private void RSMS_OnRecipeRemoved(string filePath)
        {
            if (!PREF.Get().RsmsEnabled)
                return;

            var data = new RTSM_RecipePacket
            {
                RecipeMode = RTSM_RecipePacket.RECIPE_MODE.DELETE,
                Name = System.IO.Path.GetFileNameWithoutExtension(filePath),
            };

            var message = TPacket<RTSM_RecipePacket>.GetPacket(data);
            _rsmsActiveSocket?.Send(message);

            //PV.Get.DebugLog.Info($"\t[RSMS] [S] {message}");
        }

        private void RSMS_OnRecipeSavedAs(string filePath)
        {
            var fileName = System.IO.Path.GetFileNameWithoutExtension(filePath);
            if (!PREF.Get().RsmsEnabled)
                return;

            var data = new RTSM_RecipePacket
            {
                RecipeMode = RTSM_RecipePacket.RECIPE_MODE.SAVEAS,
                Name = fileName,
            };

            var message = TPacket<RTSM_RecipePacket>.GetPacket(data);
            _rsmsActiveSocket?.Send(message);

            //PV.Get.DebugLog.Info($"\t[RSMS] [S] {message}");
        }

        private PopupForm2 _popupDialog;

        private string[] plcReadingBarcode = { "", "", "", "" };
        private string[] _LatestBarcodeInfos = { "", "", "", "" };
        private dynamic[] _LatestBoardInfos = new dynamic[4];

        /// <summary>
        /// 260327 lkb 전시회 에너지 절약모드 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// -> SLEEP 버튼
        private void MnuSleepMode_Click(object sender, EventArgs e)
        {
            EnergySleepModePassword energySleepModePassword = new EnergySleepModePassword();
            energySleepModePassword.ShowDialog();


            if (energySleepModePassword.DialogResult == DialogResult.Cancel)
            {
                return;
            }

            Debugs.Get.MMI.Info("EnergySaveMode_Click");

            if (Pv.Login && Pv.ReflowMode == REFLOW_MODE.MANUAL && !Pv.PcbExistsAll) //PCB 기판이 컨베이어에 없음
            {
                using (var energySleepModeDialog = new EnerySleepModeDialog()) // sleep 모드 팝업창
                {
                    if (energySleepModeDialog.ShowDialog(this) == DialogResult.OK)
                    {
                        PREF2.Get.energyPercent = energySleepModeDialog.SelectedEnergyPercent;
                        PREF2.Get.isN2Block = energySleepModeDialog.isN2Block;
                        PREF2.Get.isSleepMode = true;

                        PREF2.Set();
                        Debugs.Get.MMI.Info($"Energy save mode selected : {PREF2.Get.energyPercent}%, N2 : {PREF2.Get.isN2Block}");

                        // 여기서 에너지 세이브 모드 실행 -> PLC 동작
                        RunEnergySaveMode();
                    }
                }
            }
        }

        bool isEnergySleepAirMode;
        //260327 lkb  전시회
        private void RunEnergySaveMode()
        {
            MnuChangeAuto.Enabled = false;
            BtnChangeAuto.Enabled = false;

            var changeTmp = true;
            var tmps = GetTmpHexValues(ref changeTmp);

            var plc = new Dictionary<DM, string>();
            var d39 = GetD39Hex(changeTmp);
            var d40 = PLC.Get[DM.D40_SWITCH];
            var d42 = _d42;
            var d36 = D36_Switch;

            isEnergySleepAirMode = PREF.Get().SetAirMode;

            if (!PREF2.Get.isN2Block)
            {
                if (PREF.Get().UsePSA)
                {
                    d36 = d36.SetBit(REF.D36.B13_AIR_POW_SWITCH, false);
                    d42 = d42.SetBit(REF.D42.B04_PSA_ENA, false);
                }
                else
                {
                    d36 = d36.SetBit(REF.D36.B13_AIR_POW_SWITCH, false);
                }
            }


            // tmp
            plc.Add(DM.D200_16CH_SV_TMP01, tmps[0]);
            plc.Add(DM.D216_16CH_SV_TMP16, tmps[1]);
            Console.WriteLine(tmps.ToString());
            Console.WriteLine("tmps[0] = " + tmps[0]);
            Console.WriteLine("tmps[1] = " + tmps[1]);
            // cvs
            //plc.Add(DM.D284_SV_CVS1, GetCvs());
            if (PREF2.Get.IsCvs1Enabled && !PV.Get.PcbExists[0]) plc.Add(DM.D284_SV_CVS1, GetCVSValue_Sleep().ToHex());
            if (PREF2.Get.IsCvs2Enabled && !PV.Get.PcbExists[1]) plc.Add(DM.D285_SV_CVS2, GetCVSValue_Sleep().ToHex());
            // bms
            plc.Add(DM.D264_SV_BMS1, GetBlowerValues_Sleep());
            //질소차단
            plc.Add(DM.D36PowerSwitches, d36.ToHex());
            plc.Add(DM.D39_SettingChanged, d39.ToHex());
            plc.Add(DM.D42_SWITCH, d42.ToHex());

            _plcPort.Write(plc);
            WD.Set();
            IdleMode_EnableMainMenu(false);

            ShowEnergySleepOverlay();
        }

        private string[] GetTmpHexValues(ref bool changeTemp)
        {
            var hexes = new string[2];
            var values = new ArrayList();
            var totalCount = 0;

            hexes[0] = "";
            hexes[1] = "";

            WD.Get.Tmps = new float[32];
            for (int i = 0; i < uiEntireGuages.Count; i++)
            {
                //Console.WriteLine("Pre : " + SV_TMP[i]);

                var val = SV_TMP[i] * PREF2.Get.energyPercent / 100;
                //Console.WriteLine("변경: " + val.ToString());
                changeTemp = true;
                var val1 = (float)Data.DecimalPointable.Get().MultiplyTen(val);
                //Console.WriteLine("변경: " + val1.ToString());

                var val2 = TempOffset.Get.ConvertValueDisplayToReal(i, (decimal)val1);
                //Console.WriteLine("변경: " + val2.ToString());

                WD.Get.Tmps[i] = (float)val2;
                Console.WriteLine(val2);
                Console.WriteLine(val2.ToHex());
                values.Add(val2.ToHex());

                totalCount++;
            }

            var tcChannels = PREF.Get().SetHardwareChannelAssigns;

            for (int i = 0; i < 32; i++)
            {
                int index = Array.IndexOf(tcChannels, i);
                if (index >= 0 && index < values.Count)
                {
                    if (i < 16)
                    {
                        hexes[0] += (string)values[index];
                    }
                    else
                    {
                        hexes[1] += (string)values[index];
                    }
                }
                else
                {
                    if (i < 16)
                    {
                        hexes[0] += PREF.Get().SetSVTempNotChannelAssigns[i].ToHex();
                    }
                    else
                    {
                        hexes[1] += PREF.Get().SetSVTempNotChannelAssigns[i].ToHex();
                    }

                }
            }

            return hexes;
        }

        public int GetD39Hex(bool changeTmp)
        {
            int d39 = d39changed;

            d39 = d39.SetBit(REF.D39.B00_TMP_ACTIVATE_SWITCH, changeTmp);
            d39 = d39.SetBit(REF.D39.B01_ALM_ACTIVATE_SWITCH);
            d39 = d39.SetBit(REF.D39.B02_BMS_ACTIVATE_SWITCH);
            d39 = d39.SetBit(REF.D39.B03_AIR_ACTIVATE_SWITCH);
            d39 = d39.SetBit(REF.D39.B09_AIR_MODE, PREF2.Get.isN2Block);
            d39 = d39.SetBit(REF.D39.B10_AIR_PERCENT);
            d39 = d39.SetBit(REF.D39.B11_AIR_PPM);
            d39 = d39.SetBit(REF.D39.B12_SUB_MOTOR_OFF_SWITCH);
            return d39;
        }

        public int GetCVSValue_Sleep()
        {
            return (int)ConvertCvsToMilimeter((float)Math.Round((float)15, 1));
        }

        private string GetBlowerValues_Sleep()
        {
            string value = "";
            string v1 = "";
            for (int i = 0; i < BMS_NAMES.Length; i++)
            {
                v1 = ApplyBlowerValue(15).ToHex();
                value += (v1 + v1);
            }
            return value;
        }

        private void StopEnergySaveMode()
        {
            Debugs.Get.MMI.Info($"Energy save mode stop");

            MnuChangeAuto.Enabled = true;
            BtnChangeAuto.Enabled = true;

            var plc = new Dictionary<DM, string>();
            var d39 = d39changed;
            var d42 = _d42;
            var d36 = D36_Switch;

            if (!PREF2.Get.isN2Block)
            {
                if (!isEnergySleepAirMode)
                {
                    if (PREF.Get().UsePSA)
                    {
                        d36 = d36.SetBit(REF.D36.B13_AIR_POW_SWITCH, true);
                        d39 = d39.SetBit(REF.D39.B09_AIR_MODE, true);
                        d42 = d42.SetBit(REF.D42.B04_PSA_ENA, true);
                    }
                    else
                    {
                        d36 = d36.SetBit(REF.D36.B13_AIR_POW_SWITCH, true);
                        d39 = d39.SetBit(REF.D39.B09_AIR_MODE, true);
                        d42 = d42.SetBit(REF.D42.B04_PSA_ENA, false);
                    }
                }

                plc.Add(DM.D36PowerSwitches, d36.ToHex());
                plc.Add(DM.D39_SettingChanged, d39.ToHex());
                plc.Add(DM.D42_SWITCH, d42.ToHex());
                _plcPort.Write(plc);
            }

            IdleMode_EnableMainMenu(true);
        }

        private Panel pnlEnergySleepOverlay;
        private Label lblEnergySleepTitle;
        private Label lblEnergySleepTime;
        private Button btnEnergySleepClose;

        private DateTime _energySleepStartTime;
        private CancellationTokenSource _energySleepTimerCts;
        private bool _isEnergySleepModeShowing = false;
        private Label lblEnergySleepEfficiency;

        private void InitializeEnergySleepOverlay()
        {
            pnlEnergySleepOverlay = new Panel();
            lblEnergySleepTitle = new Label();
            lblEnergySleepTime = new Label();
            btnEnergySleepClose = new Button();
            lblEnergySleepEfficiency = new Label();


            Color overlayBackColor = Color.FromArgb(235, 248, 240);   // 연한 민트
            Color borderColor = Color.FromArgb(170, 220, 190);   // 연녹색
            Color titleColor = Color.FromArgb(46, 125, 50);     // 진한 초록
            Color timeColor = Color.FromArgb(56, 142, 60);     // 초록
            Color buttonBackColor = Color.FromArgb(102, 187, 106);   // 밝은 초록
            Color buttonHoverColor = Color.FromArgb(76, 175, 80);     // 호버용
            Color buttonTextColor = Color.White;
            Color infoColor = Color.FromArgb(56, 142, 60);

            pnlEnergySleepOverlay.Visible = false;
            pnlEnergySleepOverlay.Size = new Size(700, 380);
            pnlEnergySleepOverlay.BackColor = overlayBackColor;
            pnlEnergySleepOverlay.BorderStyle = BorderStyle.FixedSingle;

            // 제목
            lblEnergySleepTitle.AutoSize = false;
            lblEnergySleepTitle.Size = new Size(620, 80);
            lblEnergySleepTitle.Location = new Point(40, 35);
            lblEnergySleepTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblEnergySleepTitle.Font = new Font("맑은 고딕", 30, FontStyle.Bold);
            lblEnergySleepTitle.ForeColor = titleColor;
            lblEnergySleepTitle.Text = "에너지 효율 모드 동작중";

            // 효율
            lblEnergySleepEfficiency.AutoSize = false;
            lblEnergySleepEfficiency.Size = new Size(620, 55);
            lblEnergySleepEfficiency.Location = new Point(40, 130);
            lblEnergySleepEfficiency.TextAlign = ContentAlignment.MiddleCenter;
            lblEnergySleepEfficiency.Font = new Font("맑은 고딕", 22, FontStyle.Bold);
            lblEnergySleepEfficiency.ForeColor = infoColor;
            lblEnergySleepEfficiency.BackColor = Color.Transparent;
            lblEnergySleepEfficiency.Text = $"효율 : {(int)PREF2.Get.energyPercent}%";

            // 시간
            lblEnergySleepTime.AutoSize = false;
            lblEnergySleepTime.Size = new Size(620, 45);
            lblEnergySleepTime.Location = new Point(40, 195);
            lblEnergySleepTime.TextAlign = ContentAlignment.MiddleCenter;
            lblEnergySleepTime.Font = new Font("맑은 고딕", 18, FontStyle.Bold);
            lblEnergySleepTime.ForeColor = infoColor;
            lblEnergySleepTime.Text = "운전 시간 : 00:00:00";

            // 해제 버튼
            btnEnergySleepClose.Size = new Size(180, 58);
            btnEnergySleepClose.Location = new Point(260, 280);
            btnEnergySleepClose.Text = "모드 해제";
            btnEnergySleepClose.Font = new Font("맑은 고딕", 15, FontStyle.Bold);
            btnEnergySleepClose.BackColor = buttonBackColor;
            btnEnergySleepClose.ForeColor = buttonTextColor;
            btnEnergySleepClose.FlatStyle = FlatStyle.Flat;
            btnEnergySleepClose.FlatAppearance.BorderSize = 0;
            btnEnergySleepClose.Cursor = Cursors.Hand;
            btnEnergySleepClose.Click += BtnEnergySleepClose_Click;


            btnEnergySleepClose.MouseEnter += (s, e) =>
            {
                btnEnergySleepClose.BackColor = buttonHoverColor;
            };

            btnEnergySleepClose.MouseLeave += (s, e) =>
            {
                btnEnergySleepClose.BackColor = buttonBackColor;
            };

            pnlEnergySleepOverlay.Controls.Add(lblEnergySleepTitle);
            pnlEnergySleepOverlay.Controls.Add(lblEnergySleepEfficiency);
            pnlEnergySleepOverlay.Controls.Add(lblEnergySleepTime);
            pnlEnergySleepOverlay.Controls.Add(btnEnergySleepClose);

            this.Controls.Add(pnlEnergySleepOverlay);
            pnlEnergySleepOverlay.BringToFront();

            CenterEnergySleepOverlay();
        }

        private void CenterEnergySleepOverlay()
        {
            if (pnlEnergySleepOverlay == null) return;

            pnlEnergySleepOverlay.Left = (this.ClientSize.Width - pnlEnergySleepOverlay.Width) / 2;
            pnlEnergySleepOverlay.Top = (this.ClientSize.Height - pnlEnergySleepOverlay.Height) / 2;
        }

        private void ShowEnergySleepOverlay()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke((MethodInvoker)ShowEnergySleepOverlay);
                return;
            }

            _isEnergySleepModeShowing = true;
            _energySleepStartTime = DateTime.Now;

            lblEnergySleepTitle.Text = "에너지 슬립 모드 동작중";
            lblEnergySleepEfficiency.Text = $"에너지 효율 : {PREF2.Get.energyPercent.ToString()} %";
            lblEnergySleepTime.Text = "운전 시간 : 00:00:00";

            CenterEnergySleepOverlay();
            pnlEnergySleepOverlay.Visible = true;
            pnlEnergySleepOverlay.BringToFront();

            StartEnergySleepElapsedLoop();
        }

        private void HideEnergySleepOverlay()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke((MethodInvoker)HideEnergySleepOverlay);
                return;
            }

            _isEnergySleepModeShowing = false;

            if (_energySleepTimerCts != null)
            {
                _energySleepTimerCts.Cancel();
                _energySleepTimerCts.Dispose();
                _energySleepTimerCts = null;
            }

            pnlEnergySleepOverlay.Visible = false;
        }

        private async void StartEnergySleepElapsedLoop()
        {
            if (_energySleepTimerCts != null)
            {
                _energySleepTimerCts.Cancel();
                _energySleepTimerCts.Dispose();
            }

            _energySleepTimerCts = new CancellationTokenSource();
            var token = _energySleepTimerCts.Token;

            try
            {
                while (!token.IsCancellationRequested && _isEnergySleepModeShowing)
                {
                    TimeSpan elapsed = DateTime.Now - _energySleepStartTime;

                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.BeginInvoke((MethodInvoker)(() =>
                        {
                            lblEnergySleepTime.Text = $"경과 시간 : {elapsed:hh\\:mm\\:ss}";
                        }));
                    }

                    await Task.Delay(1000, token);
                }
            }
            catch (TaskCanceledException)
            {
                // 정상 취소
            }
            catch (Exception ex)
            {
                Console.WriteLine("EnergySleepElapsedLoop Error : " + ex.Message);
            }
        }
        private void BtnEnergySleepClose_Click(object sender, EventArgs e)
        {
            EnergySleepModePassword energySleepModePassword = new EnergySleepModePassword();
            energySleepModePassword.ShowDialog();

            if (energySleepModePassword.DialogResult == DialogResult.Cancel)
            {
                return;
            }

            StopEnergySaveMode();
            HideEnergySleepOverlay();

            PREF2.Get.isSleepMode = false;
            PREF2.Set();

            this.MnuOpenRecipe.PerformClick();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterEnergySleepOverlay();
        }


        private void IdleMode_EnableMainMenu(bool enable)
        {
            MnuSaveAsRecipe.Enabled = enable;
            MnuEditRecipe.Enabled = enable;
            MnuDeleteRecipe.Enabled = enable;
            MnuDeleteRecipe.Enabled = enable;


            Menu_Run.Enabled = enable;
            MnuShowReflowSetup.Enabled = enable;
            MnuShowOperation.Enabled = enable;
            MnuEnvironment.Enabled = enable;
            Menu_ProductionControl.Enabled = enable;
            uiMenu_Help.Enabled = enable;
            uiMenu_PLCCheck.Enabled = enable;
            uiMenu_SSMC.Enabled = enable;
            uiMenu_MultiTasking.Enabled = enable;
            MnuShowSecsGem.Enabled = enable;

            //BtnHotKeyLogin.Enabled = enable;
            //BtnHotKeyFileOpen.Enabled = enable;
            BtnShowAdvanced.Enabled = enable;
            BtnShowAlarmLevel.Enabled = enable;
            Btn_AlarmLog.Enabled = enable;
            uiMainTop_Btn_Help.Enabled = enable;
            BtnShowLubrication.Enabled = enable;
            BtnShowMaintenaceMessage.Enabled = enable;
            uiMainTop_Btn_O2Control.Enabled = enable;
            BtnShowOperation.Enabled = enable;
            BtnShowPSA.Enabled = enable;
            Btn_PVLog.Enabled = enable;
            BtnShowAdvanced.Enabled = enable;
            uiMainTop_Btn_TmpOffset.Enabled = enable;
            btnTempState.Enabled = enable;
            uiMainTop_Btn_WeeklyTimer.Enabled = enable;

            BtnChangeAuto.Enabled = enable;
            BtnChangeAutoStop.Enabled = enable;
            BtnChangeManual.Enabled = enable;
            uiMainBot_Btn_Clean.Enabled = enable;
            //uiMainBot_Btn_ResetAlarm.Enabled = enable;
            //uiMainBot_Btn_ResetBuzzer.Enabled = enable;
            BtnDeletePCBIcon.Enabled = enable;
            BtnResetPCBCount.Enabled = enable;
            BtnExitProgram.Enabled = enable;
        }

        private void uiMenu_Enviroment_AlarmGuide_Click(object sender, EventArgs e)
        {
            if (!PREF2.Get.UseAlarmGuide)
            {
                return;
            }
            Debugs.Get.MMI.Info("MnuAlarmGuideLibrary_Click");

            AlarmGuideLibraryForm alarmGuideLibraryForm = new AlarmGuideLibraryForm();
            alarmGuideLibraryForm.ShowDialog(this);
        }

        /// <summary>
        /// lkb 폼 사이즈 디버그용 콘솔
        /// </summary>
        /// <param name="step"></param>
        private void DebugFormSize(string step)
        {
            var screen = Screen.PrimaryScreen;

            Console.WriteLine(
                $"\n========== FORM SIZE [{step}] ==========\n" +
                $"Monitor Count    : {Screen.AllScreens.Length}\n" +
                $"Screen Bounds    : {screen.Bounds}\n" +
                $"WorkingArea      : {screen.WorkingArea}\n" +
                $"Navigator Option : {PREF.Get().IsSetNavigatorMode}\n" +
                $"Navigator Layout : {UseNavigatorLayout}\n" +
                $"Main Size Config : {MainWindowSizeWidth} x {MainWindowSizeHeight}\n" +
                $"Form Size        : {this.Size}\n" +
                $"Client Size      : {this.ClientSize}\n" +
                $"Minimum Size     : {this.MinimumSize}\n" +
                $"Maximum Size     : {this.MaximumSize}\n" +
                $"Window State     : {this.WindowState}\n" +
                $"Form Location    : {this.Location}\n" +
                $"AutoScaleMode    : {this.AutoScaleMode}\n" +
                $"AutoScaleDimensions : {this.AutoScaleDimensions}\n" +
                $"CurrentAutoScaleDimensions : {this.CurrentAutoScaleDimensions}\n" +
                $"=========================================\n"
            );
        }

    }
}


