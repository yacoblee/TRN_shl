using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;
using HSMS;
using EZGemPlusCS;
using System.IO;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;

namespace Winpac
{
    public partial class Winpac : GEMDialog
    {
        //public readonly NLogger4 WinpacMainLog = new NLogger4(@"Winpac");

        public event TEvent<string> DoChangeover;
        protected virtual void OnDoChangeover(string jobName)
        {
            DoChangeover?.Invoke(this, jobName);
        }

        public event TEvent<string> EqModeChanged;
        protected virtual void OnEqModeChanged()
        {
            EqModeChanged?.Invoke(this, PV.Get().EqpStatus);
        }

        public event TEvent RemoteStop;
        protected virtual void OnRemoteStop()
        {
            RemoteStop?.BeginInvoke(this, null, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        private IRF reflowEvents;
        private bool isStarted;

        private string _RecipeFileName;
        private string _RecipeDirPath;

        private string EqpStatus = "";

        protected enum ACK7
        {
            Accepted = 0,
            PermissionNotGranted,
            LengthError,
            MatrixOverflow,
            PPIDNotFound,
            UnsupportedMode,
            InitiatedForAsynchronousCompletion,
            StorageLimitError,
        }
        protected enum SVID
        {
            IN_LANE_NO1 = 1000,
            IN_LANE_NO2,
            IN_LANE_NO3,
            IN_LANE_NO4,
            IN_SUB_ID1,
            IN_SUB_ID2,
            IN_SUB_ID3,
            IN_SUB_ID4,

            OUT_LANE_NO1 = 1010,
            OUT_LANE_NO2,
            OUT_LANE_NO3,
            OUT_LANE_NO4,
            OUT_SUB_ID1,
            OUT_SUB_ID2,
            OUT_SUB_ID3,
            OUT_SUB_ID4,

            OUT_TYPE = 1020,
            RECIPE_NAME,
            EQP_STATUS,
            DUMMY_ID,
            CONTROL_ID,
            CtrlMode,

            PPID_SELECT = 1030,
            PPID_SAVE,
            PPID_CREATE,
            PPID_DELETE,
            OS_VERSION
        }
        protected enum CEID
        {
            SubLoad1 = 1000,
            SubLoad2,
            SubLoad3,
            SubLoad4,

            SubUnload1,
            SubUnload2,
            SubUnload3,
            SubUnload4,

            DummyChange,
            EqpChange,
            RecipeSelect,
            RecipeSave,
            RecipeCreate,
        }


        public Winpac(IRF events, string jobFileFullPath) : base()
        {
            //WinpacMainLog?.Info();

            reflowEvents = events;

            _RecipeDirPath = Path.GetDirectoryName(jobFileFullPath);
            _RecipeFileName = Path.GetFileName(jobFileFullPath);

            //SetModelName(ModelName);
            //SetSoftwareRev("V 2.4");
            //LinkTestInterval = 30;
            //Retry = 3;
            //T3 = 45;
            //T5 = 5;
            //T6 = 6;
            //T7 = 7;
            //T8 = 8;
            //IP = "127.0.0.1";
            //Port = 5000;
            //DeviceID = 0;
            //HostMode = false;
            //PassiveMode = true;
            //EstablishCommRetryTimer = 60;
            //SetTimeFormat(16);
            //SetLogFile(@"C:\Log\Winpac\SECSGEM\GEM.LOG", 1);   // LOG 저장 경로 설정
            //SetLogRetention(30);                    // LOG 저장 일수 설정 
            //SetFormatFile(@"CFGs\FORMAT.SML");		// FORMAT 화일 설정
            //SetFormatCheck(1);                      // FORMAT CHECK 유/무 설정 

            // === 각종 ID의 Format 설정
            //		54 = U4, 52 = U2, 51 = U1
            //_GEM.SetFormatCodeALID( 54 );
            //_GEM.SetFormatCodeCEID( 54 );
            //_GEM.SetFormatCodeDATAID( 54 );
            //_GEM.SetFormatCodeECID( 54 );
            //_GEM.SetFormatCodeRPTID( 54 );
            //_GEM.SetFormatCodeSVID( 54 );
            //_GEM.SetFormatCodeTRACEID( 54 );
            // === 각종 ID의 Format 설정 

            //uiGEM.DisableAutoReply(7, 1);
            //uiGEM.DisableAutoReply(7, 3);
            //uiGEM.DisableAutoReply(7, 5);
            //uiGEM.DisableAutoReply(7, 17);
            //uiGEM.DisableAutoReply(7, 19);

            SetSpoolingUIEnable(false);

            RegisterEvents();
        }

        public void DisposeEvents()
        {
            //WinpacMainLog?.Info();

            UnregisterEvents();

            TEVENT.Unsubscribe(ref DoChangeover);
            TEVENT.Unsubscribe(ref EqModeChanged);
            TEVENT.Unsubscribe(ref RemoteStop);
        }

        public override void BeginProcess()
        {
            //WinpacMainLog?.Info();

            // === IDs register.
            //AddCeids();
            //AddSvids();
            //AddAlids();
            //AddRcmds();
            //AddEcids();


            if (!isStarted)
            {
                isStarted = true;

                base.BeginProcess();

                // === SVAL 초기화.
                SetSVID(SVID.OUT_TYPE, 0);
                SetSVID(SVID.RECIPE_NAME, _RecipeFileName);
                SetSVID(SVID.EQP_STATUS, "DOWN");
                SetSVID(SVID.DUMMY_ID, "");
                SetSVID(SVID.CONTROL_ID, 0);
                SetSVID(SVID.OS_VERSION, "V 2.4");
            }
        }

        public override void EndProcess()
        {
            //WinpacMainLog?.Info();

            if (isStarted)
            {
                isStarted = false;
                base.EndProcess();
            }
        }

        protected override void UpdateUI_Offline()
        {
            //WinpacMainLog?.Info();

            base.UpdateUI_Offline();

            PV.Get().CtrlMode = PV.CTRL_MODE.Offline;
            SetSVID(SVID.CtrlMode, (int)PV.CTRL_MODE.Offline);
        }

        protected override void UpdateUI_OnlineLocal()
        {
            //WinpacMainLog?.Info();

            base.UpdateUI_OnlineLocal();

            PV.Get().CtrlMode = PV.CTRL_MODE.OnlineLocal;
            SetSVID(SVID.CtrlMode, (int)PV.CTRL_MODE.OnlineLocal);
        }

        protected override void UpdateUI_OnlineRemote()
        {
            //WinpacMainLog?.Info();

            base.UpdateUI_OnlineRemote();

            PV.Get().CtrlMode = PV.CTRL_MODE.OnlineRemote;
            SetSVID(SVID.CtrlMode, (int)PV.CTRL_MODE.OnlineRemote);
        }

        protected override void UiRdo_Start_Click(object sender, EventArgs e)
        {
            //WinpacMainLog?.Info();

            BeginProcess();
        }

        protected override void UiRdo_Stop_Click(object sender, EventArgs e)
        {
            //WinpacMainLog?.Info();

            EndProcess();
        }

        protected override void uiBtn_Option_Click(object sender, EventArgs e)
        {
            //WinpacMainLog?.Info();
        }

        protected override void OnRemoteCommand(int lMsgId)
        {
            string strCommand = "";
            int nParamCount = 0;

            nParamCount = uiGEM.GetRemoteCommand(lMsgId, ref strCommand);

            var id = lMsgId;
            var rcmd = strCommand;
            var cnt = nParamCount;

            //WinpacMainLog?.Info($"S2F41 \t| ID = {id} \t| RCMD = {rcmd} \t| CNT = {cnt}");

            switch (rcmd)
            {
                case "PP_SELECT":
                    S2F41_PP_SELECT(id, rcmd);
                    break;

                case "Remote_Stop":
                    S2F41_RemoteStop(id, rcmd);
                    break;

                default:
                    uiGEM.ReplyRemoteCommand(id, -2);
                    return;
            }

            //// @ ACK code.
            //// => 0 = ACKNOWLEDGE, COMMAND PERFORMED 
            //// => 1 = ACKNOWLEDGE, COMMAND WILL BE PERFORMED SOON 
            //// @ NACK code.
            //// => -1 = CANNOT PERFORM NOW 
            //// => -2 = PARAMETER IS INVALID 
            //// => -3 = ALREADY IN DESIRED CONDITION 
            //// => -4 = UNABLE TO PERFORM, INTERNAL ERROR OCCURRED 

            bool isValidate = true;
            if (isValidate)
            {
                uiGEM.ReplyRemoteCommand(id, 0);
            }
            else
            {
                uiGEM.ReplyRemoteCommand(id, -1);
            }
        }

        protected override void ParseS7(short function, int msgid)
        {
            //WinpacMainLog?.Info();

            switch (function)
            {
                case 1: // Info
                    RcvS7F1_Info(msgid);
                    break;

                case 2:
                    RcvS7F2_Info(msgid);
                    break;

                case 3: // Download
                    RcvS7F3_Download(msgid);
                    break;

                case 4:
                    RcvS7F4_Download(msgid);
                    break;

                case 5: // Upload **
                    RcvS7F5_Upload(msgid);
                    break;

                case 6:
                    //RcvS7F6(msgid, ppid);
                    break;

                //case 17: // **
                //    RcvS7F17_RecipeDelete(msgid);
                //    break;

                case 19:
                    RcvS7F19_RecipeListRequest(msgid);
                    break;

                case 20:
                    {

                    }
                    break;
            }
        }

        protected override void AddALID()
        {
            uiGEM.AddALID(9000, "Emergency Stop                   ".TrimEnd(), "");
            uiGEM.AddALID(9001, "Conveyor Speed Error             ".TrimEnd(), "");
            uiGEM.AddALID(9002, "Conveyor Width Error             ".TrimEnd(), "");
            uiGEM.AddALID(9003, "Anti Width Error                 ".TrimEnd(), "");
            uiGEM.AddALID(9004, "Thermal Inverter Error           ".TrimEnd(), "");
            uiGEM.AddALID(9005, "PCB Drop Error                   ".TrimEnd(), "");
            uiGEM.AddALID(9006, "PCB Stop Error                   ".TrimEnd(), "");
            uiGEM.AddALID(9007, "Temperature Upper Limit Error    ".TrimEnd(), "");
            uiGEM.AddALID(9008, "Temperature Lower Limit Error    ".TrimEnd(), "");
            uiGEM.AddALID(9009, "CA Sensor Error                  ".TrimEnd(), "");
            uiGEM.AddALID(9010, "High Temp Error                  ".TrimEnd(), "");
            uiGEM.AddALID(9011, "Blower Fan Overheat              ".TrimEnd(), "");
            uiGEM.AddALID(9012, "Cover Open Error                 ".TrimEnd(), "");
            uiGEM.AddALID(9013, "PCB Drop Time Over               ".TrimEnd(), "");
            uiGEM.AddALID(9014, "Temperature Upper Limit Time Over".TrimEnd(), "");
            uiGEM.AddALID(9015, "Conveyor Width Compare Error     ".TrimEnd(), "");
            uiGEM.AddALID(9016, "N2 Pressure Error                ".TrimEnd(), "");
            uiGEM.AddALID(9017, "AIR Pressure Error               ".TrimEnd(), "");
            uiGEM.AddALID(9018, "%, PPM Error                     ".TrimEnd(), "");
            uiGEM.AddALID(9019, "Oxygen Error                     ".TrimEnd(), "");
            uiGEM.AddALID(9020, "Exhaust Error                    ".TrimEnd(), "");
            uiGEM.AddALID(9021, "RPPM SPEC OUT Error              ".TrimEnd(), "");
            uiGEM.AddALID(9022, "CV Width Compare Error           ".TrimEnd(), "");
            uiGEM.AddALID(9023, "RS485 Communication Error        ".TrimEnd(), "");
            uiGEM.AddALID(9024, "Inverter Error                   ".TrimEnd(), "");
            uiGEM.AddALID(9025, "RTPM SPEC OUT Error              ".TrimEnd(), "");
            uiGEM.AddALID(9026, "N2 Flowrate Error                ".TrimEnd(), "");
            uiGEM.AddALID(9027, "Temperature Upper Warning        ".TrimEnd(), "");
            uiGEM.AddALID(9028, "Temperature Lower Warning        ".TrimEnd(), "");
            uiGEM.AddALID(9029, "Chiller Error                    ".TrimEnd(), "");
            uiGEM.AddALID(9030, "Main Power Blackout Error        ".TrimEnd(), "");
            uiGEM.AddALID(9031, "Unuse                            ".TrimEnd(), "");
            uiGEM.AddALID(9032, "Motor Stop Error                 ".TrimEnd(), "");
            uiGEM.AddALID(9033, "Scanner Error                    ".TrimEnd(), "");
            uiGEM.AddALID(9050, "PLC Error                        ".TrimEnd(), "");
        }

        protected override void AddRCMD()
        {
            uiGEM.AddRemoteCommand("PP_SELECT");
            uiGEM.AddRemoteCommand("Remote_Stop");
        }

        protected override void AddSVID()
        {
            uiGEM.AddSVID(1000, "IN LANE NO 1", "U4", "");
            uiGEM.AddSVID(1001, "IN LANE NO 2", "U4", "");
            uiGEM.AddSVID(1002, "IN LANE NO 3", "U4", "");
            uiGEM.AddSVID(1003, "IN LANE NO 4", "U4", "");

            uiGEM.AddSVID(1004, "IN SUB ID 1", "A", "");
            uiGEM.AddSVID(1005, "IN SUB ID 2", "A", "");
            uiGEM.AddSVID(1006, "IN SUB ID 3", "A", "");
            uiGEM.AddSVID(1007, "IN SUB ID 4", "A", "");

            uiGEM.AddSVID(1010, "OUT LANE NO 1", "U4", "");
            uiGEM.AddSVID(1011, "OUT LANE NO 2", "U4", "");
            uiGEM.AddSVID(1012, "OUT LANE NO 3", "U4", "");
            uiGEM.AddSVID(1013, "OUT LANE NO 4", "U4", "");

            uiGEM.AddSVID(1014, "OUT SUB ID 1", "A", "");
            uiGEM.AddSVID(1015, "OUT SUB ID 2", "A", "");
            uiGEM.AddSVID(1016, "OUT SUB ID 3", "A", "");
            uiGEM.AddSVID(1017, "OUT SUB ID 4", "A", "");

            uiGEM.AddSVID(1020, "OUT TYPE", "U4", "");
            uiGEM.AddSVID(1021, "RECIPE NAME", "A", "");
            uiGEM.AddSVID(1022, "EQP STATUS", "A", "");
            uiGEM.AddSVID(1023, "DUMMY ID", "A", "");
            uiGEM.AddSVID(1024, "CONTROL ID", "U4", "");

            uiGEM.AddSVID(1030, "PPID (SELECT)", "A", "");
            uiGEM.AddSVID(1031, "PPID (SAVE)", "A", "");
            uiGEM.AddSVID(1032, "PPID (CREATE)", "A", "");
            uiGEM.AddSVID(1033, "PPID (DELETE)", "A", "");
            uiGEM.AddSVID(1034, "OS VERSION", "A", "");


            uiGEM.AddSVID(1100, "H Zone Top Tmp PV 1", "F4", "℃");
            uiGEM.AddSVID(1101, "H Zone Bot Tmp PV 1", "F4", "℃");
            uiGEM.AddSVID(1102, "H Zone Top Tmp PV 2", "F4", "℃");
            uiGEM.AddSVID(1103, "H Zone Bot Tmp PV 2", "F4", "℃");
            uiGEM.AddSVID(1104, "H Zone Top Tmp PV 3", "F4", "℃");
            uiGEM.AddSVID(1105, "H Zone Bot Tmp PV 3", "F4", "℃");
            uiGEM.AddSVID(1106, "H Zone Top Tmp PV 4", "F4", "℃");
            uiGEM.AddSVID(1107, "H Zone Bot Tmp PV 4", "F4", "℃");
            uiGEM.AddSVID(1108, "H Zone Top Tmp PV 5", "F4", "℃");
            uiGEM.AddSVID(1109, "H Zone Bot Tmp PV 5", "F4", "℃");
            uiGEM.AddSVID(1110, "H Zone Top Tmp PV 6", "F4", "℃");
            uiGEM.AddSVID(1111, "H Zone Bot Tmp PV 6", "F4", "℃");
            uiGEM.AddSVID(1112, "H Zone Top Tmp PV 7", "F4", "℃");
            uiGEM.AddSVID(1113, "H Zone Bot Tmp PV 7", "F4", "℃");
            uiGEM.AddSVID(1114, "H Zone Top Tmp PV 8", "F4", "℃");
            uiGEM.AddSVID(1115, "H Zone Bot Tmp PV 8", "F4", "℃");
            uiGEM.AddSVID(1116, "H Zone Top Tmp PV 9", "F4", "℃");
            uiGEM.AddSVID(1117, "H Zone Bot Tmp PV 9", "F4", "℃");
            uiGEM.AddSVID(1118, "E Zone Tmp PV", "F4", "℃");
            uiGEM.AddSVID(1119, "C Zone Tmp PV 1", "F4", "℃");
            uiGEM.AddSVID(1120, "C Zone Tmp PV 2", "F4", "℃");
            uiGEM.AddSVID(1121, "C Zone Tmp PV 3", "F4", "℃");
            uiGEM.AddSVID(1200, "BMS PV 1", "F4", "Hz");
            uiGEM.AddSVID(1201, "BMS PV 2", "F4", "Hz");
            uiGEM.AddSVID(1202, "BMS PV 3", "F4", "Hz");
            uiGEM.AddSVID(1203, "BMS PV 4", "F4", "Hz");
            uiGEM.AddSVID(1204, "BMS PV 5", "F4", "Hz");
            uiGEM.AddSVID(1300, "CVS PV 1", "F4", "mm/min");
            uiGEM.AddSVID(1400, "PPM PV 1", "F4", "ppm");

            uiGEM.AddSVID(1500, "SUCTION SPEED 1", "F4", "Hz");
            uiGEM.AddSVID(1501, "SUCTION SPEED 2", "F4", "Hz");
            uiGEM.AddSVID(1502, "SUCTION SPEED 3", "F4", "Hz");
            uiGEM.AddSVID(1503, "SUCTION SPEED 4", "F4", "Hz");
            uiGEM.AddSVID(1504, "SUCTION SPEED 5", "F4", "Hz");
            uiGEM.AddSVID(1505, "SUCTION SPEED 6", "F4", "Hz");
            uiGEM.AddSVID(1506, "SUCTION SPEED 7", "F4", "Hz");
            uiGEM.AddSVID(1507, "SUCTION SPEED 8", "F4", "Hz");
            uiGEM.AddSVID(1508, "SUCTION SPEED 9", "F4", "Hz");
            uiGEM.AddSVID(1509, "SUCTION SPEED 10", "F4", "Hz");
            uiGEM.AddSVID(1510, "SUCTION SPEED 11", "F4", "Hz");
            uiGEM.AddSVID(1511, "SUCTION SPEED 12", "F4", "Hz");

            uiGEM.AddSVID(1600, "RPPM PPM PV 1 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1601, "RPPM PPM PV 2 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1602, "RPPM PPM PV 3 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1603, "RPPM PPM PV 4 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1604, "RPPM PPM PV 5 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1605, "RPPM PPM PV 6 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1606, "RPPM PPM PV 7 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1607, "RPPM PPM PV 8 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1608, "RPPM PPM PV 9 ".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1609, "RPPM PPM PV 10".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1610, "RPPM PPM PV 11".TrimEnd(), "F4", "ppm");
            uiGEM.AddSVID(1611, "RPPM PPM PV 12".TrimEnd(), "F4", "ppm");

            uiGEM.AddSVID(1700, "RTPM Sensor PV 1 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1701, "RTPM Sensor PV 2 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1702, "RTPM Sensor PV 3 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1703, "RTPM Sensor PV 4 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1704, "RTPM Sensor PV 5 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1705, "RTPM Sensor PV 6 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1706, "RTPM Sensor PV 7 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1707, "RTPM Sensor PV 8 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1708, "RTPM Sensor PV 9 ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1709, "RTPM Sensor PV 10".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1710, "RTPM Sensor PV 11".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1711, "RTPM Sensor PV 12".TrimEnd(), "F4", "℃");

            uiGEM.AddSVID(1800, "CH1 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1801, "CH1 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1802, "CH1 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1803, "CH1 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1804, "CH1 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1805, "CH1 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1806, "CH1 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1807, "CH1 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1808, "CH1 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1809, "CH1 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1810, "CH1 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1811, "CH1 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1812, "CH1 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1813, "CH1 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1814, "CH1 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1815, "CH1 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1816, "CH2 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1817, "CH2 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1818, "CH2 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1819, "CH2 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1820, "CH2 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1821, "CH2 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1822, "CH2 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1823, "CH2 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1824, "CH2 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1825, "CH2 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1826, "CH2 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1827, "CH2 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1828, "CH2 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1829, "CH2 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1830, "CH2 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1831, "CH2 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1832, "CH3 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1833, "CH3 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1834, "CH3 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1835, "CH3 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1836, "CH3 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1837, "CH3 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1838, "CH3 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1839, "CH3 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1840, "CH3 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1841, "CH3 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1842, "CH3 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1843, "CH3 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1844, "CH3 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1845, "CH3 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1846, "CH3 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1847, "CH3 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1848, "CH4 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1849, "CH4 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1850, "CH4 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1851, "CH4 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1852, "CH4 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1853, "CH4 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1854, "CH4 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1855, "CH4 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1856, "CH4 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1857, "CH4 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1858, "CH4 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1859, "CH4 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1860, "CH4 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1861, "CH4 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1862, "CH4 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1863, "CH4 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1864, "CH5 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1865, "CH5 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1866, "CH5 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1867, "CH5 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1868, "CH5 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1869, "CH5 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1870, "CH5 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1871, "CH5 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1872, "CH5 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1873, "CH5 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1874, "CH5 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1875, "CH5 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1876, "CH5 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1877, "CH5 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1878, "CH5 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1879, "CH5 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1880, "CH6 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1881, "CH6 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1882, "CH6 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1883, "CH6 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1884, "CH6 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1885, "CH6 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1886, "CH6 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1887, "CH6 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1888, "CH6 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1889, "CH6 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1890, "CH6 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1891, "CH6 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1892, "CH6 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1893, "CH6 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1894, "CH6 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1895, "CH6 Peak Temp PWI           ".TrimEnd(), "F4", "%");

            uiGEM.AddSVID(1900, "TC1 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1901, "TC1 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1902, "TC1 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1903, "TC1 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1904, "TC1 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1905, "TC1 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1906, "TC1 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1907, "TC1 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1908, "TC1 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1909, "TC1 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1910, "TC1 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1911, "TC1 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1912, "TC1 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1913, "TC1 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1914, "TC1 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1915, "TC1 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1916, "TC2 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1917, "TC2 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1918, "TC2 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1919, "TC2 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1920, "TC2 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1921, "TC2 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1922, "TC2 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1923, "TC2 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1924, "TC2 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1925, "TC2 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1926, "TC2 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1927, "TC2 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1928, "TC2 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1929, "TC2 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1930, "TC2 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1931, "TC2 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1932, "TC3 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1933, "TC3 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1934, "TC3 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1935, "TC3 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1936, "TC3 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1937, "TC3 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1938, "TC3 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1939, "TC3 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1940, "TC3 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1941, "TC3 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1942, "TC3 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1943, "TC3 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1944, "TC3 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1945, "TC3 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1946, "TC3 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1947, "TC3 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1948, "TC4 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1949, "TC4 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1950, "TC4 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1951, "TC4 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1952, "TC4 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1953, "TC4 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1954, "TC4 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1955, "TC4 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1956, "TC4 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1957, "TC4 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1958, "TC4 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1959, "TC4 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1960, "TC4 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1961, "TC4 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1962, "TC4 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1963, "TC4 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1964, "TC5 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1965, "TC5 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1966, "TC5 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1967, "TC5 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1968, "TC5 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1969, "TC5 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1970, "TC5 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1971, "TC5 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1972, "TC5 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1973, "TC5 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1974, "TC5 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1975, "TC5 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1976, "TC5 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1977, "TC5 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1978, "TC5 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1979, "TC5 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1980, "TC6 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1981, "TC6 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1982, "TC6 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1983, "TC6 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1984, "TC6 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1985, "TC6 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1986, "TC6 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1987, "TC6 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1988, "TC6 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1989, "TC6 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM.AddSVID(1990, "TC6 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1991, "TC6 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM.AddSVID(1992, "TC6 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM.AddSVID(1993, "TC6 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM.AddSVID(1994, "TC6 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM.AddSVID(1995, "TC6 Peak Temp PWI           ".TrimEnd(), "F4", "%");

            uiGEM.AddSVID(2100, "H Zone Top Tmp SV 1", "F4", "℃");
            uiGEM.AddSVID(2101, "H Zone Bot Tmp SV 1", "F4", "℃");
            uiGEM.AddSVID(2102, "H Zone Top Tmp SV 2", "F4", "℃");
            uiGEM.AddSVID(2103, "H Zone Bot Tmp SV 2", "F4", "℃");
            uiGEM.AddSVID(2104, "H Zone Top Tmp SV 3", "F4", "℃");
            uiGEM.AddSVID(2105, "H Zone Bot Tmp SV 3", "F4", "℃");
            uiGEM.AddSVID(2106, "H Zone Top Tmp SV 4", "F4", "℃");
            uiGEM.AddSVID(2107, "H Zone Bot Tmp SV 4", "F4", "℃");
            uiGEM.AddSVID(2108, "H Zone Top Tmp SV 5", "F4", "℃");
            uiGEM.AddSVID(2109, "H Zone Bot Tmp SV 5", "F4", "℃");
            uiGEM.AddSVID(2110, "H Zone Top Tmp SV 6", "F4", "℃");
            uiGEM.AddSVID(2111, "H Zone Bot Tmp SV 6", "F4", "℃");
            uiGEM.AddSVID(2112, "H Zone Top Tmp SV 7", "F4", "℃");
            uiGEM.AddSVID(2113, "H Zone Bot Tmp SV 7", "F4", "℃");
            uiGEM.AddSVID(2114, "H Zone Top Tmp SV 8", "F4", "℃");
            uiGEM.AddSVID(2115, "H Zone Bot Tmp SV 8", "F4", "℃");
            uiGEM.AddSVID(2116, "H Zone Top Tmp SV 9", "F4", "℃");
            uiGEM.AddSVID(2117, "H Zone Bot Tmp SV 9", "F4", "℃");
            uiGEM.AddSVID(2118, "E Zone Tmp SV", "F4", "℃");
            uiGEM.AddSVID(2119, "C Zone Tmp SV 1", "F4", "℃");
            uiGEM.AddSVID(2120, "C Zone Tmp SV 2", "F4", "℃");
            uiGEM.AddSVID(2121, "C Zone Tmp SV 3", "F4", "℃");
            uiGEM.AddSVID(2200, "BMS SV 1", "F4", "Hz");
            uiGEM.AddSVID(2201, "BMS SV 2", "F4", "Hz");
            uiGEM.AddSVID(2202, "BMS SV 3", "F4", "Hz");
            uiGEM.AddSVID(2203, "BMS SV 4", "F4", "Hz");
            uiGEM.AddSVID(2204, "BMS SV 5", "F4", "Hz");
            uiGEM.AddSVID(2300, "CVS SV 1", "F4", "mm/min");
            uiGEM.AddSVID(2400, "PPM SV 1", "F4", "ppm");
        }

        protected override void AddCEID()
        {
            uiGEM.AddCEID(1000, "SubLoad1", "");
            uiGEM.AddCEID(1001, "SubLoad2", "");
            uiGEM.AddCEID(1002, "SubLoad3", "");
            uiGEM.AddCEID(1003, "SubLoad4", "");

            uiGEM.AddCEID(1004, "SubUnload1", "");
            uiGEM.AddCEID(1005, "SubUnload2", "");
            uiGEM.AddCEID(1006, "SubUnload3", "");
            uiGEM.AddCEID(1007, "SubUnload4", "");

            uiGEM.AddCEID(1008, "DummyChange", "");
            uiGEM.AddCEID(1009, "EqpChange", "");
            uiGEM.AddCEID(1010, "RecipeSelect", "");
            uiGEM.AddCEID(1011, "RecipeSave", "");
            uiGEM.AddCEID(1012, "RecipeCreate", "");
        }

        protected override void AddECID()
        {
            //uiGEM.AddECID(1000, "", "", "A");
            //uiGEM.SetEquipConstRange(1000, "", "");
            //uiGEM.SetEquipConstValue(1000, "");
        }

        protected override void DisableAutoReply()
        {
            uiGEM.DisableAutoReply(7, 1);
            uiGEM.DisableAutoReply(7, 3);
            uiGEM.DisableAutoReply(7, 5);
            uiGEM.DisableAutoReply(7, 17);
            uiGEM.DisableAutoReply(7, 19);
        }

        //private void SetALED(int alid, bool aled)
        //{
        //    //WinpacMainLog?.Info($"SET \t| ALID = {alid} \t| ALED = {aled}");
        //    if (aled)
        //    {
        //        uiGEM?.EnableAlarm(alid);
        //    }
        //    else
        //    {
        //        uiGEM?.DisableAlarm(alid);
        //    }
        //}

        private void SendALID(int alid, bool alcd)
        {
            var alcd1 = alcd ? 0x80 : 0x00;

            uiGEM?.SendAlarmReport(alid, (short)alcd1);
        }

        private void SetSVID(int svid, object sval)
        {
            //WinpacMainLog?.Info($"SET \t| SVID = {svid} \t| VAL = {sval}");
            uiGEM?.SetSVIDValue(svid, sval.ToString());
        }

        private void SetSVID(SVID svid, object sval)
        {
            //WinpacMainLog?.Info($"SET \t| SVID = {svid} \t| VAL = {sval}");
            uiGEM?.SetSVIDValue((int)svid, sval.ToString());
        }

        private void SendCEID(int ceid)
        {
            //WinpacMainLog?.Info($"Send Event \t| CEID = {ceid}, {(CEID)ceid}");
            uiGEM?.SendEventReport(ceid);
        }

        private void SendCEID(CEID ceid)
        {
            //WinpacMainLog?.Info($"Send Event \t| CEID = {ceid}, {(CEID)ceid}");
            uiGEM?.SendEventReport((int)ceid);
        }

        private void OnEqpStatusChanged()
        {
            if (EqpStatus != PV.Get().EqpStatus)
            {
                //WinpacMainLog?.Info();

                EqpStatus = PV.Get().EqpStatus;

                SetSVID((int)SVID.EQP_STATUS, PV.Get().EqpStatus);
                SendCEID((int)CEID.EqpChange);

                
                OnEqModeChanged();
            }
        }

        private void S2F41_PP_SELECT(int id, string rcmd)
        {
            //WinpacMainLog?.Info($"{id}, {rcmd}");

            string cpName = "", cpValue = "";
            int format = 0;

            uiGEM.GetRemoteCommandParam(id, 0, ref cpName, ref cpValue, ref format);

            if (PV.Get().PcbExists)
            {
                uiGEM.ReplyRemoteCommand(id, -1);
            }
            else
            {
                uiGEM.ReplyRemoteCommand(id, 0);
                SetSVID(SVID.PPID_SELECT, cpValue);
                
                OnDoChangeover(cpValue);
            }
        }

        private void S2F41_RemoteStop(int id, string rcmd)
        {
            //WinpacMainLog?.Info($"{id}, {rcmd}");
            // 수동 모드로 변경.( 스메마를 차단하여 제품 투입 방지)
            OnRemoteStop();
        }

        private void RcvS7F1_Info(int msgid)
        {
            try
            {
                var ppid = "";
                var length = -1d;

                using (new GetList(uiGEM, msgid, out int cnt))
                {
                    ppid = GetA(msgid);
                    length = GetU4(msgid);
                }

                //0 - Ok
                //1 - already have
                //2 - no space
                //3 - invalid PPID
                //4 - busy, try later
                //5 - will not accept
                //6 - other error
                //var ppgnt = ACK.PPGNT.OK;

                //if (File.Exists(Path.Combine(JobDirPath, $"{ppid}.tsm"))) ppgnt = ACK.PPGNT.AlreadyHave;
                //if (EX.GetDriveAvailableFreeSpace("C") <= length) ppgnt = ACK.PPGNT.NoSpace;
                //if (string.IsNullOrEmpty(ppid)) ppgnt = ACK.PPGNT.InvalidPPID;
                //if (PV.Get.PcbExists) ppgnt = ACK.PPGNT.BusyTryLater;
                ////else if( PcbExists ) ppgnt = ACK.PPGNT.WillNotAccept;
                ////else ppgnt = ACK.PPGNT.OtherError;

                using (new Reply(out int rid, uiGEM, msgid))
                {
                    AddB(rid, 0);
                }
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error(ex);
            }
        }

        private int SndS7F1(string ppid, int length)
        {
            int msgid = 0;
            try
            {
                using (new CreateMsg(out msgid, uiGEM, 7, 1))
                {
                    using (new SetList(uiGEM, msgid))
                    {
                        AddA(msgid, ppid);
                        AddU4(msgid, (uint)length);
                    }
                }
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error(ex);
            }
            return msgid;
        }

        private void RcvS7F2_Info(int msgid)
        {
            try
            {
                var ppgnt = GetB(msgid);

                //0 - Ok
                //1 - already have
                //2 - no space
                //3 - invalid PPID
                //4 - busy, try later
                //5 - will not accept
                //6 - other error
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error(ex);
            }
        }

        private void RcvS7F3_Download(int msgid)
        {
            try
            {
                var ppid = "";
                // 1. Download
                using (new GetList(uiGEM, msgid, out int cnt))
                {
                    ppid = GetA(msgid);
                    GetFile(msgid, Path.Combine(_RecipeDirPath, ppid));
                }

                //0 - Accepted
                //1 - Permission not granted
                //2 - length error
                //3 - matrix overflow
                //4 - PPID not found
                //5 - unsupported mode
                //6 - other error
                //var ack7 = ACK.ACK7.Accepted;
                //if() ack7 = ACK.ACK7.PermissionNotGranted;
                //if() ack7 = ACK.ACK7.LengthError;
                //if() ack7 = ACK.ACK7.MatrixOverflow;
                //if() ack7 = ACK.ACK7.PPIDNotFound;
                //if() ack7 = ACK.ACK7.UnsupportedMode;

                using (new Reply(out int rid, uiGEM, msgid))
                {
                    AddB(rid, 0);
                }
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error(ex);
            }
        }

        private void SndS7F3(string ppid)
        {
            try
            {
                using (new CreateMsg(out int msgid, uiGEM, 7, 3))
                {
                    using (new SetList(uiGEM, msgid))
                    {
                        AddA(msgid, ppid);
                    }
                }
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error(ex);
            }
        }

        private void RcvS7F4_Download(int msgid)
        {
            try
            {

            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error(ex);
            }
        }

        private int SndS7F5(string ppid)
        {
            int msgid = 0;

            try
            {
                using (new CreateMsg(out msgid, uiGEM, 7, 5))
                {
                    AddA(msgid, ppid);
                }
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error($"msgid = {msgid}, ppid = {ppid}");
                //WinpacMainLog?.Error(ex);
            }

            return msgid;
        }

        private void RcvS7F6(int msgid, string ppid)
        {
            try
            {
                using (new GetList(uiGEM, msgid, out int cnt))
                {
                    ppid = GetA(msgid);
                    GetFile(msgid, Path.Combine(_RecipeDirPath, ppid));
                }
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error($"msgid = {msgid}, ppid = {ppid}");
                //WinpacMainLog?.Error(ex);
            }
        }

        private void RcvS7F5_Upload(int msgid)
        {
            try
            {
                var ppid = GetA(msgid);

                using (new Reply(out int rid, uiGEM, msgid))
                {
                    using (new SetList(uiGEM, rid))
                    {
                        AddA(rid, ppid);
                        AddFile(rid, Path.Combine(_RecipeDirPath, ppid));
                    }
                }
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error(ex);
            }
        }

        //private void RcvS7F17_RecipeDelete(int msgid)
        //{
        //    try
        //    {
        //        // Receive S7F17
        //        var ppid = GetA(msgid);
        //        var path = Path.Combine(_RecipeDirPath, ppid);
        //        var ack = ACK7.Accepted;

        //        if (File.Exists(path))
        //        {
        //            File.Delete(path);
        //        }
        //        else
        //        {
        //            ack = ACK7.PPIDNotFound;
        //        }

        //        // Reply S7F18
        //        using (new Reply(out int rid, uiGEM, msgid))
        //        {
        //            AddB(rid, (byte)ACK7.Accepted);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //WinpacMainLog?.Error(ex);
        //    }
        //}

        private void RcvS7F19_RecipeListRequest(int msgid)
        {
            try
            {
                // Receive S7F19_RecipeListRequest
                var ppids = Directory.GetFiles(_RecipeDirPath).Select(x => Path.GetFileName(x)).ToArray();

                // Refply S7F20
                using (new Reply(out int rid, uiGEM, msgid))
                {
                    using (new SetList(uiGEM, rid))
                    {
                        for (int i = 0; i < ppids?.Length; i++)
                        {
                            AddA(rid, ppids[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //WinpacMainLog?.Error(ex);
            }
        }
    }
}
