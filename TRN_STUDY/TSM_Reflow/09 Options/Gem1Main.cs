using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections;
using TSM_Reflow.Controls;
using System.Diagnostics;
using EZGemPlusCS;
using TsmReference;


namespace TSM_Reflow.GEM
{
    public partial class GEM : Form
    {
        protected CEZGemPlusLib uiGEM;

        public enum Opt
        {
            Amkor, SEM_ACI, SEM_EAD,
        };

        public Opt Mode
        {
            get;
            set;
        }

        public bool saveLogParameterChanged;
        public Hashtable parameterValuesBySVID = new Hashtable();

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        private static extern int EnableMenuItem(IntPtr hMenu, int wIDEnableItem, int wEnable);

        [DllImport("kernel32.dll")]
        private static extern int GetPrivateProfileString(String section, String key, String def, StringBuilder retVal, int size, String filePath);

        [DllImport("kernel32.dll")]
        private static extern long WritePrivateProfileString(String section, String key, String val, String filePath);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindow(string strClassName, string strWindowName);

        [DllImport("user32.dll")]
        public static extern int SendMessage(int hWnd, uint Msg, int wParam, ref DATA lParam);

        //For use with WM_COPYDATA and COPYDATASTRUCT
        [DllImport("User32.dll", EntryPoint = "PostMessage")]
        public static extern int PostMessage(int hWnd, int Msg, int wParam, ref DATA lParam);

        // INI 값 설정
        public void SetIniValue(String Section, String Key, String Value, String iniPath)
        {
            WritePrivateProfileString(Section, Key, Value, iniPath);
        }

        TerminalMSG m_fHostMSG;

        // port 클래스
        public class port
        {
            public bool m_bJOBSTART = false;
            public string m_strRCMD = "";
            public string m_strPPID = "";
        }

        public struct _spoolinfo_
        {
            public bool bSpoolEnabled;
            public uint nMaxSpoolSize;
            public uint nMaxSpoolTransmit;
            public bool bSpoolOverwrite;
        };

        // window send message structure 
        public struct DATA
        {
            public IntPtr dwData;
            public int cbData;
            [MarshalAs(UnmanagedType.LPStr)]
            public string lpData;
        };

        public const int SVID_SET = 9999;
        public const int CEID_EVENT_REPORT = 8888;

        // 공동으로 사용 START //
        public int CONTROL_UNKOWN = 0;
        public int CONTROL_EQUIPMENT_OFFLINE = 1;
        public int CONTROL_ONLINE_LOCAL = 2;
        public int CONTROL_ONLINE_REMOTE = 3;

        public int DFFAULT_EQUIPMENT_OFFLINE = 0;
        public int DEFAULT_HOST_OFFLINE = 1;
        public int DEFAULT_ONLINE_LOCAL = 2;
        public int DEFAULT_ONLINE_REMOTE = 3;

        public string HSMS = "HSMS";
        public string HSMS_PORT = "PORT";
        public string HSMS_DEVICEID = "DEVICEID";
        public string HSMS_LINKTEST = "LINKTEST";
        public string HSMS_RETRY = "RETRY";
        public string HSMS_T3 = "T3";
        public string HSMS_T5 = "T5";
        public string HSMS_T6 = "T6";
        public string HSMS_T7 = "T7";
        public string HSMS_T8 = "T8";
        public string EQMODL_TYPE = "72";

        //--------------------------------------------------

        public int SVID_CONTROLSTATE = 2001;
        public int SVID_PREV_CONTROLSTATE = 2002;
        public int SVID_PROC_STATE = 2003;
        public int SVID_PREV_PROCSTATE = 2004;
        public int SVID_PPID = 2010;
        public int SVID_CLOCK = 2012;
        public int SVID_PCB_INPUT = 2021;
        public int SVID_PCB_OUTPUT = 2022;

        //--------------------------------------------------

        public const int CEID_OFFLINE = 1001;
        public const int CEID_LOCAL = 1001;
        public const int CEID_REMOTE = 1001;
        public const int CEID_PROCESS_STATE_CHANGE = 1002;
        public const int CEID_PROCESS_START = 1003;
        public const int CEID_PROCESS_END = 1004;
        public const int CEID_ALARM_OCCUR = 1007;
        public const int CEID_ALARM_RESET = 1008;
        public const int CEID_RECIPE_CHANGED_START = 1021;
        public const int CEID_RECIPE_CHANGED_END = 1022;

        public enum CEID
        {
            Offline = 1001,
            Local = 1001,
            Remote = 1001,
            ProcessStateChange = 1002,
            ProcessStart = 1003,
            ProcessEnd = 1004,
            AlarmOccur = 1007,
            AlarmReset = 1008,
            RecipeChangedStart = 1021,
            RecipeChangedEnd = 1022,
        }

        //--------------------------------------------------

        public int ECID_ESTABLISH_TIMEOUT = 3001;
        public int ECID_PORT_ID = 3001;
        public int ECID_DEVICEID = 3002;
        public int ECID_T3 = 3003;
        public int ECID_T5 = 3005;
        public int ECID_T6 = 3006;
        public int ECID_T7 = 3007;
        public int ECID_T8 = 3008;
        public int ECID_LINKTEST = 3009;
        public int ECID_RETRY = 3010;

        // TIME DEFINE
        public int TIMERID_IDLE_SETTIME = 5000;
        public int INTERVAL_IDLE_SETTIME = 1000;
        public int TIMERID_IDLE = 1004;

        // PROCESS DEFINE
        public int PROCESS_UNDEFINE = 0;
        public int PROCESS_IDLE = 1;
        public int PROCESS_READY = 2;
        public int PROCESS_EXECUTING = 3;
        public int PROCESS_PAUSED = 4;

        // HSMS PARAM (ECID VARIABLES)
        public uint m_nDeviceID;
        public uint m_nRetry;
        public uint m_nLinkInterval;
        public uint m_nPort;
        public uint m_nT3;
        public uint m_nT5;
        public uint m_nT6;
        public uint m_nT7;
        public uint m_nT8;

        public string m_strIP;
        public string m_strMODE;
        public uint m_nIdleTime;

        public uint m_nTraceAdd;
        public uint m_nTimeFormat;	// 0, 1
        public uint m_nCommReqeustTimeout;
        public string m_szModelName;
        public string m_szSoftRev;
        public string m_szModelType;
        public uint m_nDefaultCommState;
        public string strParamName, strParamValue;
        public string strPPID;
        public string strLOTID;
        public string strCSTID;
        public string strPORTID;
        public string strReasonCode;
        public string strMapInfo;
        public string strCancelReason;
        public uint m_nControlState;
        public uint m_nPrevControlState;
        public uint m_nDefaultControlState;
        public bool m_bConnected = false;
        public port m_pPort = new port();
        public _spoolinfo_ SPOOLINFO;

        FileInfo fileinfo = new FileInfo(Application.ExecutablePath);

        public Timer time_Gem_Start = new Timer();

        private const int SC_CLOSE = 0xF060;
        private const int MF_ENABLED = 0x0;
        private const int MF_GRAYED = 0x1;
        private const int MF_DISABLED = 0x2;

        private Main main;
        private int gemModelType;

        //--------------------------------------------------

        public GEM(Main main)
        {
            InitializeComponent();

            uiGEM = new CEZGemPlusLib();
            uiGEM.OnEZGemEvent += new ON_EZGEM_EVENT(OnEventReceived);     // Gem내부 이밴트를 받음.
            uiGEM.OnEZGemMsg += new ON_EZGEM_MSG(OnMsgReceived);            // Host로 부터 받은 메세지를 전달.

            this.main = main;
            this.gemModelType = PREF.Get().SetSecsGemType;

            if (this.gemModelType == 2)
            {
                CONTROL_ONLINE_LOCAL = 4;
                CONTROL_ONLINE_REMOTE = 5;

                REF.STATE_UNKNOW = 1;
                REF.STATE_IDLE = 2;
                REF.STATE_READY = 3;
                REF.STATE_RUN = 4;
                REF.STATE_DOWN = 6;
            }
            else
            {
                CONTROL_ONLINE_LOCAL = 2;
                CONTROL_ONLINE_REMOTE = 3;

                REF.STATE_UNKNOW = 0;
                REF.STATE_IDLE = 1;
                REF.STATE_READY = 2;
                REF.STATE_RUN = 3;
                REF.STATE_DOWN = 4;
            }

            m_fHostMSG = new TerminalMSG(this, main);
            //m_fEq = new Equip(this);

            //m_fEq.Show();

            Trace.WriteLine("[MMI] Default setting.");
            // ----------- DEFAULT SETTING ---------------------//
            m_bConnected = false;
            m_nControlState = (uint)CONTROL_UNKOWN;
            m_nPrevControlState = (uint)CONTROL_UNKOWN;
            m_nDefaultControlState = (uint)DEFAULT_ONLINE_REMOTE;

            m_nCommReqeustTimeout = 5;
            m_nPort = 5000;
            m_nDeviceID = 0;
            m_nT3 = 15;
            m_nT5 = 5;
            m_nT6 = 6;
            m_nT7 = 7;
            m_nT8 = 8;
            m_nLinkInterval = 60;
            m_nRetry = 1;
            m_strIP = "127.0.0.1";
            m_strMODE = "PASSIVE";

            SPOOLINFO.bSpoolEnabled = true;
            SPOOLINFO.bSpoolOverwrite = false;
            SPOOLINFO.nMaxSpoolSize = 1000;
            SPOOLINFO.nMaxSpoolTransmit = 0;

            m_szModelName = "";
            m_szSoftRev = "";
            m_nTimeFormat = 1;
            m_nDefaultCommState = 1;	// COMM ENABLED=1

            m_szModelType = "72";
            //-------------------------------------------------//
            Trace.WriteLine("[MMI] GEM Read config file.");
            ReadConfigFile();

            Trace.WriteLine("[MMI] GEM timer start.");
            //======== Timer Set Clock ===============//
            time_Gem_Start.Tick += new EventHandler(Time_Start_Tick);                            //Timer 이벤트 등록
            TIMERID_START(1000);

            Trace.WriteLine("[MMI] GEM constructor - END.");
        }

        private void OnEventReceived(IntPtr lpParam, short nEventId, int lParam)
        {
            ///////////////////////////////////////////////////
            switch (nEventId)
            {
                case 1:
                    // tcp connect
                    OnConnected();
                    break;
                case 2:
                    // tcp disconnect
                    OnDisconnected();
                    break;

                case 401: // Msg In시 호출되는 함수.
                    OnMsgIn(lParam);
                    break;
                case 402: // Msg Out시 호출되는 함수.
                    OnMsgOut(lParam);
                    break;
                case 1001:
                    // S1F15
                    OnOffline();
                    break;
                case 1002:
                    // S1F17
                    OnOnlineLocal();
                    break;
                case 1003:
                    // S1F17
                    OnOnlineRemote();
                    break;

                case 1010:
                    OnCummunicating();
                    break;
                case 1030:
                    // S2F41w
                    OnRemoteCommand(lParam);
                    break;
                case 1015:
                    // S2F15w
                    OnNewHOST_ECID(lParam);
                    break;
                case 1050:
                    // S10F3, S10F5
                    OnTerminalMsg(lParam);
                    break;
                case 501:       // s2f37에 응답을 보낸 경우 호출
                    //OnOtherEvent(nEventId, lParam);
                    break;
                default:
                    //Debug.WriteLine("default");
                    //Debug.WriteLine(string.Format("nEventId={0}, lParam ={1}", nEventId, lParam));
                    break;

            }

        }

        // Event Handler
        private void m_btStop_Click(object sender, EventArgs e)
        {
            uiGEM.Stop();
            m_staticControl.Text = "OFFLINE";
            m_bConnected = false;
            setEnableButtons();
            m_staticCommState.Text = "DISABLED";
            AddLog("GEM PROCESS STOPPED");
            ConnectionStatusChanged();
        }

        private void m_btExit_Click(object sender, EventArgs e)
        {
            uiGEM.Stop();
            Close();
        }

        private void m_btOffline_Click(object sender, EventArgs e)
        {
            ChangeModeOffline();
        }

        private void m_btLocal_Click(object sender, EventArgs e)
        {
            uiGEM.GoOnlineLocal();
        }

        private void m_btRemote_Click(object sender, EventArgs e)
        {
            uiGEM.GoOnlineRemote();
        }

        private void m_btLoopBack_Click(object sender, EventArgs e)
        {
            int lMsgId = uiGEM.CreateMsg(2, 25, 1);

            uiGEM.AddFileBinaryItem(lMsgId, "loopback.bin");

            uiGEM.SendMsg((int)lMsgId);
        }

        private void m_radioActive_CheckedChanged(object sender, EventArgs e)
        {
            m_radioPassive.Checked = false;
            m_strMODE = "ACTIVE";
        }

        private void m_radioPassive_CheckedChanged(object sender, EventArgs e)
        {
            m_radioActive.Checked = false;
            m_strMODE = "PASSIVE";
        }

        private void m_btSave_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK != MessageBox.Show("Are you sure ?", Langs.MESSAGE_STATUS_NOTICE, System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
                return;

            string strTemp;

            //PORT ID
            m_nPort = uint.Parse(m_editPort.Text);
            //----------------------------------------------------------------------------------------

            //DEVICE ID
            m_nDeviceID = uint.Parse(m_editDevid.Text);

            //----------------------------------------------------------------------------------------
            strTemp = "";
            strTemp = m_editLinkTest.Text;
            m_nLinkInterval = uint.Parse(strTemp);
            //----------------------------------------------------------------------------------------
            strTemp = "";
            strTemp = m_editRetry.Text;
            m_nRetry = uint.Parse(strTemp);
            //----------------------------------------------------------------------------------------
            strTemp = "";
            strTemp = m_editT3.Text;
            m_nT3 = uint.Parse(strTemp);
            //----------------------------------------------------------------------------------------
            strTemp = "";
            strTemp = m_editT5.Text;
            m_nT5 = uint.Parse(strTemp);
            //----------------------------------------------------------------------------------------
            strTemp = "";
            strTemp = m_editT6.Text;
            m_nT6 = uint.Parse(strTemp);
            //----------------------------------------------------------------------------------------
            strTemp = "";
            strTemp = m_editT7.Text;
            m_nT7 = uint.Parse(strTemp);
            //----------------------------------------------------------------------------------------
            strTemp = "";
            strTemp = m_editT8.Text;
            m_nT8 = uint.Parse(strTemp);
            //----------------------------------------------------------------------------------------

            m_strIP = m_editIP.Text;
            //----------------------------------------------------------------------------------------
            if (m_radioActive.Checked == true)
            {

                m_strMODE = "ACTIVE";
            }
            else
            {
                m_strMODE = "PASSIVE";
            }
            //----------------------------------------------------------------------------------------
            WriteConfigFile();

            uiGEM.Port = (short)m_nPort;
            uiGEM.DeviceID = (short)m_nDeviceID;
            uiGEM.T3 = (short)m_nT3;
            uiGEM.T5 = (short)m_nT5;
            uiGEM.T6 = (short)m_nT6;
            uiGEM.T7 = (short)m_nT7;
            uiGEM.T8 = (short)m_nT8;
            uiGEM.LinkTestInterval = (short)m_nLinkInterval;
            uiGEM.RetryCount = (short)m_nRetry;
            uiGEM.SetIP(m_strIP);
            if (m_strMODE == "ACTIVE")
            {
                uiGEM.PassiveMode = 0;
            }
            else
            {
                uiGEM.PassiveMode = 1;
            }
        }

        private void m_btSend_Click(object sender, EventArgs e)
        {
            string strMsg = "";
            byte nTID = 0x00;

            strMsg = m_editMSG.Text;

            long lMsgId = uiGEM.CreateMsg(10, 1, 1);

            uiGEM.OpenListItem((int)lMsgId);
            uiGEM.AddBinaryItem((int)lMsgId, nTID);
            uiGEM.AddAsciiItem((int)lMsgId, strMsg, strMsg.Length);
            uiGEM.CloseListItem((int)lMsgId);

            uiGEM.SendMsg((int)lMsgId);

            AddLog("SEND TO HOST :");
            AddLog(strMsg);

            m_editMSG.Text = "";
        }

        private void m_btStart_Click(object sender, EventArgs e)
        {
            gemStart();
        }

        //-----------------------------------------------------------

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            switch (m.Msg)
            {
                case SVID_SET:
                    SndStatus(m);
                    break;

                case CEID_EVENT_REPORT:
                    SndEvent(m);
                    break;

                case CEID_ALARM_OCCUR:
                    SndAlarmOccur(m);
                    break;

                case CEID_ALARM_RESET:
                    SndAlarmReset(m);
                    break;
            }
        }

        private void SndAlarmReset(Message m)
        {
            int nALID = (int)m.WParam;
            AlarmReset(nALID);
            LogProcess.log("ALARM RESET >> ALID:" + nALID.ToString());
        }

        private void SndAlarmOccur(Message m)
        {
            int nALID = (int)m.WParam;
            AlarmOccur(nALID);
            LogProcess.log("ALARM OCCUR >> ALID:" + nALID.ToString());
        }

        private void SndEvent(Message m)
        {
            int nCEID = (int)m.WParam;
            uiGEM.SendEventReport(nCEID);
            LogProcess.log("CEID SET >> CEID:" + nCEID.ToString());
        }

        private void SndStatus(Message m)
        {
            DATA mystr = new DATA();
            Type mytype = mystr.GetType();
            mystr = (DATA)m.GetLParam(mytype);
            // cbData : message를 통해서 보낼 SVID의 ID
            // lpData : message를 통해서 보낼 SVID의 Value
            LogProcess.log("SVID SET >> SVID:" + mystr.cbData.ToString() + ", VALUE:" + mystr.lpData);
            uiGEM.SetSVIDValue(mystr.cbData, mystr.lpData);
        }

        //-----------------------------------------------------------

        public void SetMainButtonClickEventInit(Button start, Button stop, Button local, Button offline, Button remote)
        {
            start.Click += new EventHandler(m_btStart_Click);
            stop.Click += new EventHandler(m_btStop_Click);
            local.Click += new EventHandler(m_btLocal_Click);
            offline.Click += new EventHandler(m_btOffline_Click);
            remote.Click += new EventHandler(m_btRemote_Click);
        }

        public void gemStart()
        {
            ReadConfigFile(); //GEM.INI에서 통신관련 설정을 불러 옴

            m_nTraceAdd = 1;

            AddSVID();			//SVID 추가
            AddCEID();			//CEID[EVENT] 추가
            AddECID();			//ECID 추가
            AddALID();			//ALID[ALARM] 추가

            uiGEM.SetLogFile("LOG\\GEM.LOG");		//LOG 저장 경로 설정
            uiGEM.SetLogRetention(30);					        //LOG 저장 일수 설정
            uiGEM.SetFormatFile("FORMAT.SML");			    //FORMAT 화일 설정
            uiGEM.SetFormatCheck(1);					            //FORMAT CHECK 유/무 설정

            //////////////////////////////////////////////////////
            //			기본 통신관련 파라미터 설정		
            //			GEM.INI에서 읽어들인 내용 적용
            uiGEM.DeviceID = (short)m_nDeviceID;
            uiGEM.SetIP(m_strIP);
            m_editIP.Text = m_strIP;
            uiGEM.Port = (short)m_nPort;
            uiGEM.RetryCount = (short)m_nRetry;
            uiGEM.LinkTestInterval = (short)m_nLinkInterval;
            uiGEM.T3 = (short)m_nT3;
            uiGEM.T5 = (short)m_nT5;
            uiGEM.T6 = (short)m_nT6;
            uiGEM.T7 = (short)m_nT7;
            uiGEM.T8 = (short)m_nT8;

            if (m_strMODE == "ACTIVE")
            {
                m_radioActive.Checked = true;
                uiGEM.PassiveMode = 0;
            }
            else
            {
                m_radioPassive.Checked = true;
                uiGEM.PassiveMode = 1;
            }
            //////////////////////////////////////////////////////


            //////////////////////////////////////////////////////
            //		SPOOL 관련 설정
            if (SPOOLINFO.bSpoolEnabled)
                uiGEM.EnableSpooling();
            else
                uiGEM.DisableSpooling();
            if (SPOOLINFO.bSpoolOverwrite)
                uiGEM.EnableSpoolOverwrite();
            else
                uiGEM.DisableSpoolOverwrite();

            uiGEM.SetMaxSpoolCount((uint)SPOOLINFO.nMaxSpoolSize);
            uiGEM.SetMaxSpoolTransmitCount((uint)SPOOLINFO.nMaxSpoolTransmit);

            //////////////////////////////////////////////////////
            uiGEM.CommRequest = 1;// (short)m_nCommReqeustTimeout;


            uiGEM.SetModelName(m_szModelName);		//GEM.INI에서 읽어 들인 Model Name
            uiGEM.SetSoftRev(m_szSoftRev);		        //GEM.INI에서 읽어 들인 Software Revision
            if (m_nTimeFormat == 0)
            {
                uiGEM.SetTimeFormat(12);			                //Timeformat 설정 12자리와 16자리
            }
            else if (m_nTimeFormat == 1)
            {
                uiGEM.SetTimeFormat(16);
            }

            //////////////////////////////////////////////////////////////////////////
            //		GEM드라이버에서 자동으로 응답하는 것을 막아줌
            uiGEM.DisableAutoReply(7, 1);
            uiGEM.DisableAutoReply(7, 3);
            uiGEM.DisableAutoReply(7, 5);
            uiGEM.DisableAutoReply(7, 17);
            uiGEM.DisableAutoReply(7, 19);

            //m_gem.DisableAutoReply()
            /////////////////////////////////////////////////////////////////////////
            //		S2F41(REMOTE COMMAND)의 경우 상황에 따라 GEM함수 혹은 자체 처리
            //m_gem.DisableAutoReply(2, 41);	// REMOTECOMMAND AUTOREPLY DISABLE

            /////////////////////////////////////////////////////////////////////////
            //		각종 ID의 Format 설정
            //각 ID별로 포멧을 정의함. I1, I2 , I4 , U1 , U2 , U4 가능.
            uiGEM.SetFormatCode("SVID", "U4");
            uiGEM.SetFormatCode("CEID", "U4");
            uiGEM.SetFormatCode("ALID", "U4");
            uiGEM.SetFormatCode("TRACEID", "U4");
            uiGEM.SetFormatCode("RPTID", "U4");
            uiGEM.SetFormatCode("DATAID", "U4");

            ///////////////////////////////////////////////////////////////////////
            //				Remote Command 를 미리 추가 해 주어야 함
            uiGEM.AddRemoteCommand("START");
            uiGEM.AddRemoteCommand("STOP");
            uiGEM.AddRemoteCommand("PPSELECT");
            uiGEM.AddRemoteCommand("PP-SELECT");
            uiGEM.AddRemoteCommand("PCBID");

            //////////////////////////////
            //		Start전 Config파일에 Setting 정보를 써줌
            WriteConfigFile();

            //GEM Start

            if (uiGEM.Start() == 0)
            {
                //uiGEM.EnableCommunication();
                //if (m_nDefaultControlState == DEFAULT_ONLINE_LOCAL) m_gem.GoOnlineLocal();
                //else if (m_nDefaultControlState == DEFAULT_ONLINE_REMOTE) m_gem.GoOnlineRemote();
                //else if (m_nDefaultControlState == CONTROL_EQUIPMENT_OFFLINE) OfflineClick();
                uiGEM.GoOnlineRemote();
                m_staticCommState.Text = "ENABLED";
            }
            AddLog("GEM PROCESS STARTED");

            m_pPort.m_strPPID = "PP01";       // 장비의 Recipe를 여기에 참조 시켜야 한다.
            setEnableButtons();
            ConnectionStatusChanged();
            //m_gem.SetEquipConstValue(ECID_JOBINFO_OPCONFIRM, "0");
        }

        public void GemStop()
        {
            uiGEM.Stop();
            m_bConnected = false;
            ConnectionStatusChanged();
        }

        public void ReadConfigFile()
        {
            string filePath = fileinfo.Directory.FullName + @"\GEM.INI";
            if (!new System.IO.FileInfo(filePath).Exists)
            {
                return;
            }
            string strValue = "";
            strValue = GetIniValue(HSMS, HSMS_PORT, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nPort = uint.Parse(strValue);

            strValue = "";
            strValue = GetIniValue(HSMS, HSMS_DEVICEID, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nDeviceID = uint.Parse(strValue);

            strValue = "";
            strValue = GetIniValue(HSMS, HSMS_T3, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nT3 = uint.Parse(strValue);

            strValue = "";
            strValue = GetIniValue(HSMS, HSMS_T5, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nT5 = uint.Parse(strValue);

            strValue = "";
            strValue = GetIniValue(HSMS, HSMS_T6, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nT6 = uint.Parse(strValue);

            strValue = "";
            strValue = GetIniValue(HSMS, HSMS_T7, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nT7 = uint.Parse(strValue);

            strValue = "";
            strValue = GetIniValue(HSMS, HSMS_T8, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nT8 = uint.Parse(strValue);

            strValue = "";
            strValue = GetIniValue(HSMS, HSMS_LINKTEST, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nLinkInterval = uint.Parse(strValue);

            strValue = "";
            strValue = GetIniValue(HSMS, HSMS_RETRY, fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine(strValue);
            m_nRetry = uint.Parse(strValue);

            m_strIP = GetIniValue(HSMS, "IP", fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine("IP : " + m_strIP);

            m_strMODE = GetIniValue(HSMS, "MODE", fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine("MODE : " + m_strMODE);


            strValue = "";
            strValue = GetIniValue("GEM", "DefaultCommState", fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine("DefaultCommState : " + strValue);
            try
            {
                m_nDefaultCommState = uint.Parse(strValue);
            }
            catch
            {
            }

            strValue = "";
            strValue = GetIniValue("GEM", "MODELTYPE", fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine("MODELTYPE : " + strValue);
            m_szModelType = strValue;


            strValue = "";
            strValue = GetIniValue("GEM", "DefaultControlState", fileinfo.Directory.FullName + @"\GEM.INI");
            ////Console.WriteLine("DefaultControlState  : " + strValue);
            if (strValue != "")
            {
                if (strValue == "OFFLINE")
                    m_nDefaultControlState = (uint)DFFAULT_EQUIPMENT_OFFLINE;
                else if (strValue == "LOCAL")
                    m_nDefaultControlState = (uint)DEFAULT_ONLINE_LOCAL;
                else if (strValue == "REMOTE")
                    m_nDefaultControlState = (uint)DEFAULT_ONLINE_REMOTE;
            }

            strValue = "";
            strValue = GetIniValue("GEM", "CommRequestTimeout", fileinfo.Directory.FullName + @"\GEM.INI");
            //Console.WriteLine("CommRequestTimeout  : " + strValue);
            try
            {
                m_nCommReqeustTimeout = uint.Parse(strValue);
            }
            catch
            {
            }

            m_szModelName = GetIniValue("GEM", "MDLN", fileinfo.Directory.FullName + @"\GEM.INI");

            m_szSoftRev = GetIniValue("GEM", "SOFTREV", fileinfo.Directory.FullName + @"\GEM.INI");

            strValue = "";
            strValue = GetIniValue("GEM", "SpoolingMode", fileinfo.Directory.FullName + @"\GEM.INI");
            if (strValue == "0")
                SPOOLINFO.bSpoolEnabled = false;
            else if (strValue == "1")
                SPOOLINFO.bSpoolEnabled = true;

            strValue = "";
            strValue = GetIniValue("GEM", "MaxSpoolCount", fileinfo.Directory.FullName + @"\GEM.INI");
            try
            {
                SPOOLINFO.nMaxSpoolSize = uint.Parse(strValue);
            }
            catch
            {
            }

            strValue = "";
            strValue = GetIniValue("GEM", "MaxSpoolTransmit", fileinfo.Directory.FullName + @"\GEM.INI");
            try
            {
                SPOOLINFO.nMaxSpoolTransmit = uint.Parse(strValue);
            }
            catch
            {
            }

            strValue = "";
            strValue = GetIniValue("GEM", "SpoolOverwrite", fileinfo.Directory.FullName + @"\GEM.INI");
            if (strValue == "0")
                SPOOLINFO.bSpoolOverwrite = false;
            else if (strValue == "1")
                SPOOLINFO.bSpoolOverwrite = true;

            strValue = "";
            strValue = GetIniValue("GEM", "TimeFormat", fileinfo.Directory.FullName + @"\GEM.INI");
            try
            {
                m_nTimeFormat = uint.Parse(strValue);
            }
            catch
            {
            }

            strValue = "";
            strValue = GetIniValue("GEM", "IdleTime", fileinfo.Directory.FullName + @"\GEM.INI");
            try
            {
                m_nIdleTime = uint.Parse(strValue);
            }
            catch
            {
            }
        }

        public void WriteConfigFile()
        {
            string strValue = "";
            strValue = m_nPort.ToString();
            SetIniValue(HSMS, HSMS_PORT, strValue, fileinfo.Directory.FullName + @"\GEM.INI");

            strValue = "";
            strValue = m_nDeviceID.ToString();
            SetIniValue(HSMS, HSMS_DEVICEID, strValue, fileinfo.Directory.FullName + @"\GEM.INI");

            strValue = "";
            strValue = m_nT3.ToString();
            SetIniValue(HSMS, HSMS_T3, strValue, fileinfo.Directory.FullName + @"\GEM.INI");
            uiGEM.SetECValue(ECID_T3, strValue);

            strValue = "";
            strValue = m_nT5.ToString();
            SetIniValue(HSMS, HSMS_T5, strValue, fileinfo.Directory.FullName + @"\GEM.INI");
            uiGEM.SetECValue(ECID_T5, strValue);

            strValue = "";
            strValue = m_nT6.ToString();
            SetIniValue(HSMS, HSMS_T6, strValue, fileinfo.Directory.FullName + @"\GEM.INI");
            uiGEM.SetECValue(ECID_T6, strValue);

            strValue = "";
            strValue = m_nT7.ToString();
            SetIniValue(HSMS, HSMS_T7, strValue, fileinfo.Directory.FullName + @"\GEM.INI");
            uiGEM.SetECValue(ECID_T7, strValue);

            strValue = "";
            strValue = m_nT8.ToString();
            SetIniValue(HSMS, HSMS_T8, strValue, fileinfo.Directory.FullName + @"\GEM.INI");
            uiGEM.SetECValue(ECID_T8, strValue);

            strValue = "";
            strValue = m_nLinkInterval.ToString();
            SetIniValue(HSMS, HSMS_LINKTEST, strValue, fileinfo.Directory.FullName + @"\GEM.INI");
            uiGEM.SetECValue(ECID_LINKTEST, strValue);

            strValue = "";
            strValue = m_nRetry.ToString();
            SetIniValue(HSMS, HSMS_RETRY, strValue, fileinfo.Directory.FullName + @"\GEM.INI");
            uiGEM.SetECValue(ECID_RETRY, strValue);


        }

        public void AddSVID()
        {
            uiGEM.AddSVID((int)REF.GEM_SVID.CONTROLSTATE, "CONTROL STATE", "U1", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PREVIOUSCONTROLSTATE, "PREVIOUS CONTROL STATE", "U1", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.EQUIPMENTSTATE, "EQUIPMENT STATE", "U1", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PREVIOUSEQUIPMENTSTATE, "PREVIOUS EQUIPMENT STATE", "U1", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PPID, "PPID", "A", "");
            uiGEM.SetSVIDValue((int)REF.GEM_SVID.PPID, main.GetCurrentFileName());
            uiGEM.AddSVID((int)REF.GEM_SVID.CLOCK, "CLOCK", "A", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PcbInCount, "PCB IN COUNT", "U4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PcbOutCount, "PCB OUT COUNT", "U4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.FrontZonePV, "FRONT ZONE PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_1_TopPV, "1TOP ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_1_BottomPV, "1BOTTOM ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_2_TopPV, "2TOP ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_2_BottomPV, "2BOTTOM ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_3_TopPV, "3TOP ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_3_BottomPV, "3BOTTOM ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_4_TopPV, "4TOP ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_4_BottomPV, "4BOTTOM ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_5_TopPV, "5TOP ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_5_BottomPV, "5BOTTOM ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_6_TopPV, "6TOP ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_6_BottomPV, "6BOTTOM ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_7_TopPV, "7TOP ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_7_BottomPV, "7BOTTOM ZONE TEMP PV", "U2", "");
            if (gemModelType == 1 || gemModelType == 2)
            {
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_8_TopPV, "8TOP ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_8_BottomPV, "8BOTTOM ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_9_TopPV, "9TOP ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_9_BottomPV, "9BOTTOM ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_10_TopPV, "10TOP ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_10_BottomPV, "10BOTTOM ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_11_TopPV, "11TOP ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_11_BottomPV, "11BOTTOM ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_12_TopPV, "12TOP ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_12_BottomPV, "12BOTTOM ZONE TEMP PV", "U2", "");
            }
            uiGEM.AddSVID((int)REF.GEM_SVID.CoolZone_1_PV, "1COOL ZONE TEMP PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.CoolZone_2_PV, "2COOL ZONE TEMP PV", "U2", "");
            if (gemModelType == 1 || gemModelType == 2)
            {
                uiGEM.AddSVID((int)REF.GEM_SVID.CoolZone_3_PV, "3COOL ZONE TEMP PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.CoolZone_4_PV, "4COOL ZONE TEMP PV", "U2", "");
            }
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_1_PV, "1BLOWER FAN SPEED PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_2_PV, "2BLOWER FAN SPEED PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_3_PV, "3BLOWER FAN SPEED PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_4_PV, "4BLOWER FAN SPEED PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_5_PV, "5BLOWER FAN SPEED PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.ConveyorSpeed_1_PV, "1CONVEYOR SPEED PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.ConveyorWidth_1_PV, "1CONVEYOR WIDTH PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2PPM_PV, "N2 PPM PV", "U2", "");

            uiGEM.AddSVID((int)REF.GEM_SVID.OutSensorTempPV, "OUT SENSOR TEMP PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.ReflowTimePV, "DWELL TIME(REFLOWTIME) PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PeakTempPV, "PEAK TEMP PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.SoakTimePV, "SOAK TIME PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_1_Sensor, "1 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_2_Sensor, "2 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_3_Sensor, "3 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_4_Sensor, "4 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_5_Sensor, "5 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_6_Sensor, "6 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_7_Sensor, "7 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_8_Sensor, "8 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_9_Sensor, "9 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_10_Sensor, "10 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_11_Sensor, "11 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_12_Sensor, "12 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_13_Sensor, "13 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_14_Sensor, "14 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_15_Sensor, "15 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_16_Sensor, "16 TEMP PROFILER SENSOR", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Profiler_17_Sensor, "17 TEMP PROFILER SENSOR", "F4", "");

            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_1_Monitory, "N2 PURIRY 1MONITOR PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_2_Monitory, "N2 PURIRY 2MONITOR PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_3_Monitory, "N2 PURIRY 3MONITOR PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_4_Monitory, "N2 PURIRY 4MONITOR PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_5_Monitory, "N2 PURIRY 5MONITOR PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_6_Monitory, "N2 PURIRY 6MONITOR PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_7_Monitory, "N2 PURIRY 7MONITOR PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_8_Monitory, "N2 PURIRY 8MONITOR PV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_9_Monitory, "N2 PURIRY 9MONITOR PV", "U2", "");
            if (gemModelType == 1 || gemModelType == 2)
            {
                uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_10_Monitory, "N2 PURIRY 10MONITOR PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_11_Monitory, "N2 PURIRY 11MONITOR PV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.N2Puriry_12_Monitory, "N2 PURIRY 12MONITOR PV", "U2", "");
            }

            uiGEM.AddSVID((int)REF.GEM_SVID.FrontZoneSV, "FRONT ZONE SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_1_TopSV, "1TOP ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_1_BottomSV, "1BOTTOM ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_2_TopSV, "2TOP ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_2_BottomSV, "2BOTTOM ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_3_TopSV, "3TOP ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_3_BottomSV, "3BOTTOM ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_4_TopSV, "4TOP ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_4_BottomSV, "4BOTTOM ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_5_TopSV, "5TOP ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_5_BottomSV, "5BOTTOM ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_6_TopSV, "6TOP ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_6_BottomSV, "6BOTTOM ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_7_TopSV, "7TOP ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.Zone_7_BottomSV, "7BOTTOM ZONE TEMP SV", "U2", "");
            if (gemModelType == 1 || gemModelType == 2)
            {
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_8_TopSV, "8TOP ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_8_BottomSV, "8BOTTOM ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_9_TopSV, "9TOP ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_9_BottomSV, "9BOTTOM ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_10_TopSV, "10TOP ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_10_BottomSV, "10BOTTOM ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_11_TopSV, "11TOP ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_11_BottomSV, "11BOTTOM ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_12_TopSV, "12TOP ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Zone_12_BottomSV, "12BOTTOM ZONE TEMP SV", "U2", "");
            }
            uiGEM.AddSVID((int)REF.GEM_SVID.CoolZone_1_SV, "1COOL ZONE TEMP SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.CoolZone_2_SV, "2COOL ZONE TEMP SV", "U2", "");
            if (gemModelType == 1 || gemModelType == 2)
            {
                uiGEM.AddSVID((int)REF.GEM_SVID.CoolZone_3_SV, "3COOL ZONE TEMP SV", "U2", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.CoolZone_4_SV, "4COOL ZONE TEMP SV", "U2", "");
            }
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_1_SV, "1BLOWER FAN SPEED SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_2_SV, "2BLOWER FAN SPEED SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_3_SV, "3BLOWER FAN SPEED SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_4_SV, "4BLOWER FAN SPEED SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.BlowerFan_5_SV, "5BLOWER FAN SPEED SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.ConveyorSpeed_1_SV, "1CONVEYOR SPEED SV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.ConveyorWidth_1_SV, "1CONVEYOR WIDTH SV", "F4", "");

            uiGEM.AddSVID((int)REF.GEM_SVID.N2AIR_SV, "N2/AIR SV", "BOOL", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2PPM_SV, "N2 PPM SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.N2BlockTimeSV, "N2 BLOCK TIME SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.SmemaTimeSV, "SMEMA TIME SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.AutoStopTimeSV, "AUTO STOP TIME SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PartialSV, "PARTIAL SV", "BOOL", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PcbDropTimeUseSV, "PCB DROP TIME USE SV", "BOOL", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.PcbDropTimeSV, "PCB DROP TIME SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.TempLimitTimeUseSV, "TEMP LIMIT TIME USE SV", "BOOL", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.TempLimitTimeSV, "TEMP LIMIT TIME SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.SensorPeriodSV, "SENSOR PERIOD SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.ConveyorWidthOffsetSV, "C/V WIDTH OFFSET SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.ConveyorWidthClearanceSV, "C/V WIDTH CLEARANCE SV", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.ConveyorBuzzerUseSV, "C/V BUZZER USE SV", "BOOL", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.CoverBuzzerUseSV, "COVER BUZZER USE SV", "BOOL", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.AutoLogoutTime, "AUTO LOGOUT TIME", "U2", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.LubricationTime, "LUBRRICATION TIME", "U2", "");
            if (gemModelType == 2)
            {
                uiGEM.AddSVID((int)REF.GEM_SVID.HostPcbID, "HOST PCB ID", "A", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.CurrentPCBLocation, "Current PCB Location", "A", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.LaneNumber, "PCB Lane Number", "U1", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Lamp_RED, "Tower Lamp RED", "U1", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Lamp_YELLOW, "Tower Lamp YELLOW", "U1", "");
                uiGEM.AddSVID((int)REF.GEM_SVID.Lamp_GREEN, "Tower Lamp GREEN", "U1", "");
            }

            uiGEM.AddSVID((int)REF.GEM_SVID.RampToSoakTempPv, "RAMP TO SOAK TEMP PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.RampToSoakSlopePv, "RAMP TO SOAK SLOPE PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.SoakTempPv, "SOAK TEMP PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.RampToPeakTempPv, "RAMP TO PEAK TEMP PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.RampToPeakSlopePv, "RAMP TO PEAK SLOPE PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.CoolingTempPv, "COOLING TEMP PV", "F4", "");
            uiGEM.AddSVID((int)REF.GEM_SVID.CoolingSlope, "COOLING SLOPE", "F4", "");

            //=============== UNKNOWN =========================//
            uiGEM.SetSVIDValue(SVID_PREV_CONTROLSTATE, "0");
            uiGEM.SetSVIDValue(SVID_PREV_PROCSTATE, "0");

        }

        public void AddCEID()
        {
            /*
            string filePath = "";
            if (m_szModelType == "72") {
              filePath = fileinfo.Directory.FullName + @"\72" + @"\CEID.txt";
            }
            else {
              filePath = fileinfo.Directory.FullName + @"\124" + @"\CEID.txt";
            }

            using (FileStream fsIn = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
              using (StreamReader sr = new StreamReader(fsIn)) {
                while (sr.Peek() > -1) {
                  string input = sr.ReadLine();
                  char[] Separators = new char[] { '\t' };
                  string[] SplitNum = input.Split(Separators, StringSplitOptions.RemoveEmptyEntries);

                  m_gem.AddCEID(int.Parse(SplitNum[0]), SplitNum[1], "");
                }
                sr.Close();
              }
              fsIn.Close();
            }
            */

            if (gemModelType == 2)
            {
                uiGEM.AddCEID((int)REF.GEM_CEID.TowerLampStateChange, "Tower Lamp State Change", "");
            }
            uiGEM.AddCEID((int)REF.GEM_CEID.ControlStateChange, "Control State Change", "");
            uiGEM.AddCEID((int)REF.GEM_CEID.EquipmentStateChange, "Equipment State Change", "");
            uiGEM.AddCEID((int)REF.GEM_CEID.ProcessStart, "Process Start", "");
            uiGEM.AddCEID((int)REF.GEM_CEID.ProcessEnd, "Process End", "");
            uiGEM.AddCEID((int)REF.GEM_CEID.AlarmOccur, "ALARM OCCUR", "");
            uiGEM.AddCEID((int)REF.GEM_CEID.AlarmReset, "ALARM RESET", "");
            if (gemModelType == 2)
            {
                uiGEM.AddCEID((int)1, "Control State is Offline", "");
                uiGEM.AddCEID((int)2, "Control State is Local", "");
                uiGEM.AddCEID((int)3, "Control State is Remote", "");

                uiGEM.AddCEID((int)REF.GEM_CEID.MaterialReceived, "Material Received", "");
                uiGEM.AddCEID((int)REF.GEM_CEID.MaterialRemoved, "Material Removed", "");
            }
            uiGEM.AddCEID((int)REF.GEM_CEID.RECIPECHANGESTART, "RECIPE CHANGE START", "");
            uiGEM.AddCEID((int)REF.GEM_CEID.RECIPECHANGEEND, "RECIPE CHANGE END", "");
            uiGEM.AddCEID((int)REF.GEM_CEID.PARAMETERCHANGED, "Parameter Change", "");
        }

        public void AddECID()
        {
            uiGEM.AddECID(ECID_PORT_ID, "PortNumber", "", "A");
            uiGEM.SetECRange(ECID_PORT_ID, "5000", "10000");
            uiGEM.SetECValue(ECID_PORT_ID, m_nPort.ToString());
            m_editPort.Text = m_nPort.ToString();

            uiGEM.AddECID(ECID_DEVICEID, "DeviceID", "", "A");
            uiGEM.SetECRange(ECID_DEVICEID, "0", "1024");
            uiGEM.SetECValue(ECID_DEVICEID, m_nDeviceID.ToString());
            m_editDevid.Text = m_nDeviceID.ToString();

            uiGEM.AddECID(ECID_T3, "T3 Timeout", "second", "U1");
            uiGEM.SetECRange(ECID_T3, "1", "120");
            uiGEM.SetECValue(ECID_T3, m_nT3.ToString());
            m_editT3.Text = m_nT3.ToString();

            uiGEM.AddECID(ECID_T5, "T5 Timeout", "second", "U1");
            uiGEM.SetECRange(ECID_T5, "1", "240");
            uiGEM.SetECValue(ECID_T5, m_nT5.ToString());
            m_editT5.Text = m_nT5.ToString();

            uiGEM.AddECID(ECID_T6, "T6 Timeout", "second", "U1");
            uiGEM.SetECRange(ECID_T6, "1", "240");
            uiGEM.SetECValue(ECID_T6, m_nT6.ToString());
            m_editT6.Text = m_nT6.ToString();

            uiGEM.AddECID(ECID_T7, "T7 Timeout", "second", "U1");
            uiGEM.SetECRange(ECID_T7, "1", "240");
            uiGEM.SetECValue(ECID_T7, m_nT7.ToString());
            m_editT7.Text = m_nT7.ToString();

            uiGEM.AddECID(ECID_T8, "T8 Timeout", "second", "U1");
            uiGEM.SetECRange(ECID_T8, "1", "120");
            uiGEM.SetECValue(ECID_T8, m_nT8.ToString());
            m_editT8.Text = m_nT8.ToString();

            uiGEM.AddECID(ECID_LINKTEST, "LinkTestInterVal", "second", "U1");
            uiGEM.SetECRange(ECID_LINKTEST, "0", "240");
            uiGEM.SetECValue(ECID_LINKTEST, m_nLinkInterval.ToString());
            m_editLinkTest.Text = m_nLinkInterval.ToString();

            uiGEM.AddECID(ECID_RETRY, "RetryLimit", "Count", "U1");
            uiGEM.SetECRange(ECID_RETRY, "0", "5");
            uiGEM.SetECValue(ECID_RETRY, m_nRetry.ToString());
            m_editRetry.Text = m_nRetry.ToString();

        }

        public void AddALID()
        {
            /*
            string filePath = "";

            if (m_szModelType == "72") {
              filePath = fileinfo.Directory.FullName + @"\72" + @"\ALARM.txt";
            }
            else {
              filePath = fileinfo.Directory.FullName + @"\124" + @"\ALARM.txt";
            }

            using (FileStream fsIn = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
              using (StreamReader sr = new StreamReader(fsIn)) {
                while (sr.Peek() > -1) {
                  string input = sr.ReadLine();
                  char[] Separators = new char[] { '\t' };
                  string[] SplitNum = input.Split(Separators, StringSplitOptions.RemoveEmptyEntries);

                  m_gem.AddAlarmID(int.Parse(SplitNum[0]), SplitNum[2], SplitNum[1]); // ALID, ptr, strALCD
                }
                sr.Close();
              }
              fsIn.Close();
            }
             * */

            uiGEM.AddALID(1, "Emergency Stop", "6");
            uiGEM.AddALID(2, "Conveyor Speed Error", "1");
            uiGEM.AddALID(3, "Conveyor Width Error", "1");
            uiGEM.AddALID(4, "Thermal Inverter Error", "1");
            uiGEM.AddALID(5, "PCB Drop Error", "1");
            uiGEM.AddALID(6, "PCB Stop Error", "1");
            uiGEM.AddALID(7, "Temperature Upper Limit Error", "1");
            uiGEM.AddALID(8, "Temperature Upper Limit Alarm", "1");
            uiGEM.AddALID(9, "Temperature Lower Limit Error", "1");
            uiGEM.AddALID(10, "Temperature Lower Limit Alarm", "1");
            uiGEM.AddALID(11, "CA Sensor Error", "1");
            uiGEM.AddALID(12, "Blower Fan Over Heat", "1");
            uiGEM.AddALID(13, "Cover Open Error", "1");
            uiGEM.AddALID(14, "N2 Presure Error", "1");
            uiGEM.AddALID(15, "%, PPM Error", "1");
            uiGEM.AddALID(16, "Chiller Error", "1");
            uiGEM.AddALID(17, "Inverter Error", "1");
            uiGEM.AddALID(18, "RTPM Error", "1");

        }

        public void ProcessProgramLoadInquired(int lMsgId)
        {
            // Process Program load inquired(PPI)

            string strPPID = "";
            ushort nLength = 0;
            short nPPGNT = 0x00;

            string svidValue = "";
            uiGEM?.GetSVIDValue(SVID_PROC_STATE, ref svidValue);
            if (svidValue.Equals((REF.STATE_RUN).ToString()))
            {
                nPPGNT = (short)0x04;

                int rMsgId1 = uiGEM.CreateReplyMsg(lMsgId);
                uiGEM.AddBinaryItem(rMsgId1, (byte)nPPGNT);
                uiGEM.SendMsg(rMsgId1);

                return;
            }

            uiGEM.GetListItemOpen(lMsgId);
            uiGEM.GetAsciiItem(lMsgId, ref strPPID);
            uiGEM.GetU2Item(lMsgId, ref nLength);
            uiGEM.GetListItemClose(lMsgId);

            AddLog(strPPID);

            int rMsgId = uiGEM.CreateReplyMsg(lMsgId);

            uiGEM.AddBinaryItem(rMsgId, (byte)nPPGNT);

            ///////// PPGNT의 응답값 /////////////////
            // 0 : OK
            // 1 : Already Have
            // 2 : No space
            // 3 : Invalid PPID
            // 4 : Busy, try Later
            // 5 : Will not accept

            uiGEM.SendMsg(rMsgId);
        }

        public void ProcessProgramSend(int lMsgId)
        {
            ///////////  Process Program Send(PPS)

            string strPPID = "";
            short nACKC7 = 0x03;
            string strFilename = Main.GetJobDirectory();

            string svidValue = "";
            uiGEM.GetSVIDValue(SVID_PROC_STATE, ref svidValue);
            if (svidValue.Equals((REF.STATE_RUN).ToString()))
            {
                nACKC7 = (short)0x05;

                int rMsgId1 = uiGEM.CreateReplyMsg(lMsgId);
                uiGEM.AddBinaryItem(rMsgId1, (byte)nACKC7);
                uiGEM.SendMsg(rMsgId1);

                return;
            }

            uiGEM.GetListItemOpen(lMsgId);
            //GetAsciiItem((long)lMsgId, strPPID);	//Device Name을 strPPID에 담아 줌

            uiGEM.GetAsciiItem(lMsgId, ref strPPID);

            strFilename += strPPID + REF.JOB_FILE_EXTENSION;
            uiGEM.GetFileBinaryItem(lMsgId, strFilename);

            uiGEM.GetListItemClose(lMsgId);

            AddLog(strPPID);

            int rMsgId = uiGEM.CreateReplyMsg(lMsgId);

            bool b = main.ChangeSettingFileBySECSGEM(strPPID + REF.JOB_FILE_EXTENSION);
            nACKC7 = b ? (short)0 : (short)3;
            uiGEM.AddBinaryItem(rMsgId, (byte)nACKC7);


            ///////// ACKC7의 응답값 /////////////////
            // 0 : Accepted
            // 1 : Permission not granted
            // 2 : Length error
            // 3 : Matrix overflow
            // 4 : PPID not found
            // 5 : Mode unsupported
            // 6 : Command will be performed

            uiGEM.SendMsg(rMsgId);
        }

        public void ProcessProgramRequest(int lMsgId)
        {

            string strPPID = "";
            uiGEM.GetAsciiItem(lMsgId, ref strPPID);

            //strPPID에 들어 있는 Device Name으로 해당 Device에 대한 파일 생성하여 그 Path Name을 반한하는 함수를 만들어서 사용
            string strPathName = Main.GetJobDirectory() + strPPID + REF.JOB_FILE_EXTENSION;

            //S7F6을 생성하는 부분
            int rMsgId = uiGEM.CreateReplyMsg(lMsgId);

            uiGEM.OpenListItem(rMsgId);
            if (new System.IO.FileInfo(strPathName).Exists)
            {
                uiGEM.AddAsciiItem(rMsgId, strPPID, strPPID.Length);
                uiGEM.AddFileBinaryItem(rMsgId, strPathName);	//File PathName을 기반으로 파일을 추가 함

            }
            uiGEM.CloseListItem(rMsgId);
            uiGEM.SendMsg(rMsgId);			//Host로 S7F6 전송

        }

        public void AddLog(string strMsg)
        {
            if (m_listLog.Items.Count >= 1000)
            {
                m_listLog.Items.Clear();
            }
            m_listLog.Items.Add(strMsg);
        }

        public bool IsProcessStateReady()
        {
            return GetSVIDValue(SVID_PROC_STATE).Equals(REF.STATE_READY.ToString());
        }

        //이장비의 상태를 보고하기 위한 함수로 장비의 상태가 변할때마다 호출하여 이벤트를 발생시켜야 한다. (2: Idle 5: run 6:정지)
        public void SetProcessState(int nState)
        {
            string strTemp;
            strTemp = nState.ToString();

            if (GetSVIDValue(SVID_PROC_STATE) == strTemp)
                return;

            //Console.WriteLine("check Status : " + (nState == 0 ? "Unknow" : nState==1 ? "Idle" : nState ==2? "Ready" : nState == 3 ? "Run" : "Donw"));
            uiGEM.SetSVIDValue(SVID_PREV_PROCSTATE, GetSVIDValue(SVID_PROC_STATE));
            uiGEM.SetSVIDValue(SVID_PROC_STATE, strTemp);

            if (GetSVIDValue(SVID_PREV_PROCSTATE) != GetSVIDValue(SVID_PROC_STATE))
            {
                if (gemModelType == 2)
                {
                    SendEquipmentStateChange();
                }
                else
                {
                    uiGEM.SendEventReport(CEID_PROCESS_STATE_CHANGE);
                }
            }
        }

        private string GetSVIDValue(int svid)
        {
            string value = "";
            uiGEM.GetSVIDValue(svid, ref value);
            return value;
        }

        // Ascii 값을 쉽게 읽어 오기 위한 함수
        public void GetAsciiItem(long lMsgId, string strBuff)
        {
            int nSize = uiGEM.GetAsciiItem((int)lMsgId, ref strBuff);
        }

        public void CurrentEPPDRequest(int lMsgId)
        {
            //20100701
            //m_arrPPID는 전역 변수 입니다. Host로 부터 Recipe ID List Request 가 왔으므로 해당 Recipe List를 전송해야 합니다.
            //이 함수를 타는 시점에 m_arrPPID에 Recipe List를 Update 하는 부분을 추가 해 두면 됩니다.

            List<string> listPPID = new List<string>();
            string strPPID = "";
            int nCount = 0;


            NamkangControls.NFile.AddNameWithoutExtensions(Main.GetJobDirectory(), REF.JOB_FILE_EXTENSION, false, listPPID);

            nCount = listPPID.Count;

            int rMsgId = uiGEM.CreateReplyMsg(lMsgId);
            uiGEM.OpenListItem(rMsgId);

            for (int i = 0; i < nCount; i++)
            {
                strPPID = "";
                strPPID = listPPID[i];
                uiGEM.AddAsciiItem(rMsgId, strPPID, strPPID.Length);

                AddLog(strPPID);
            }
            uiGEM.CloseListItem(rMsgId);
            uiGEM.SendMsg(rMsgId);

        }

        // Host가 Recipe 삭제 요청
        public void DeleteProcessProgramSend(int lMsgId)
        {
            byte nACK7 = 0x00;
            int nCount = 0;
            string strPPID = "";

            if (GetSVIDValue(SVID_PROC_STATE).Equals((REF.STATE_RUN).ToString()))
            {
                nACK7 = 0x05;

                int rMsgId1 = uiGEM.CreateReplyMsg(lMsgId);
                uiGEM.AddBinaryItem(rMsgId1, nACK7);
                uiGEM.SendMsg(rMsgId1);

                return;
            }

            List<string> listPPID = new List<string>();

            ///////// ACKC7의 응답값 /////////////////
            // 0 : Accepted
            // 1 : Permission not granted
            // 2 : Length error
            // 3 : Matrix overflow
            // 4 : PPID not found
            // 5 : Mode unsupported
            // 6 : Command will be performed

            nACK7 = 0x00;

            nCount = uiGEM.GetListItemOpen(lMsgId);

            if (nCount == 0)
            {
                ////////////// 저장된 모든 레시피 삭제 
                if (main.DeleteAllRecipe(Main.GetJobDirectory()))
                {
                    int rMsgId = uiGEM.CreateReplyMsg(lMsgId);
                    uiGEM.AddBinaryItem(rMsgId, nACK7);
                    uiGEM.SendMsg(rMsgId);
                }
                else
                {
                    nACK7 = 0x05;
                    int rMsgId = uiGEM.CreateReplyMsg(lMsgId);
                    uiGEM.AddBinaryItem(rMsgId, nACK7);
                    uiGEM.SendMsg(rMsgId);
                }
                return;
            }
            else
            {
                ////////////// 삭제할 레시피 목록이 내려옴

                ////들어온 strPPID가 삭제가 가능한지, 존재하는 레시피인지 검색
                for (int i = 0; i < nCount; i++)
                {
                    strPPID = "";
                    uiGEM.GetAsciiItem(lMsgId, ref strPPID);


                    listPPID.Add(strPPID + REF.JOB_FILE_EXTENSION);
                }

            }
            uiGEM.GetListItemClose(lMsgId);


            if (nACK7 == 0x00 && nCount > 0)
            {
                /// strPPID에 저장된 레시피 삭제
                /// 
                for (int j = 0; j < nCount; j++)
                {
                    AddLog(listPPID[j]);
                    if (nACK7 == 0x00)
                    {
                        if (!new System.IO.FileInfo(Main.GetJobFilePath(listPPID[j])).Exists)
                        {
                            nACK7 = 0x04;
                        }
                        //else if (main.IsSameCurrentFileName(listPPID[j])) {
                        //nACK7 = 0x01;
                        //}
                    }
                }
            }

            if (nACK7 == 0)
            {
                for (int j = 0; j < nCount; j++)
                {
                    main.DeleteSettingFileBySECSGEM(listPPID[j]);
                }
            }
            //nACK7 = 0x04;

            /////// S7,F17의 응답인 S7,F18 Message를 만듬(rMsgId)
            int rMsgId2 = uiGEM.CreateReplyMsg(lMsgId);
            uiGEM.AddBinaryItem(rMsgId2, nACK7);
            uiGEM.SendMsg(rMsgId2);
        }

        public void RequestOffline(int lMsgId)
        {
            byte nAck = 0x00;

            int rMsgId = uiGEM.CreateReplyMsg(lMsgId);

            if (m_nControlState != CONTROL_ONLINE_LOCAL && m_nControlState != CONTROL_ONLINE_REMOTE)
                nAck = 0x02; // 이미 오프라인

            uiGEM.AddBinaryItem(rMsgId, nAck);
            uiGEM.SendMsg(rMsgId);

            if (nAck != 0x00)
                return;

            //m_gem.SetCurrentStatusValue(SVID_REASON_CODE, "HOSTOFFLINE REQUEST");
            //m_gem.SetCurrentStatusValue(SVID_OPERATOR_ID, "HOST");

            m_nPrevControlState = m_nControlState;
            m_nControlState = (uint)CONTROL_EQUIPMENT_OFFLINE;

            uiGEM.SetSVIDValue(SVID_CONTROLSTATE, m_nControlState.ToString());
            uiGEM.SetSVIDValue(SVID_PREV_CONTROLSTATE, m_nPrevControlState.ToString());

            if (gemModelType == 2)
            {
                SendControlState(CONTROL_EQUIPMENT_OFFLINE);
            }
            else
            {
                uiGEM.SendEventReport(CEID_OFFLINE);
            }
            uiGEM.GoOffline();

            m_staticControl.Text = "OFFLINE";

            ButtonStatusChanged(false, true, true);
            ConnectionStatusChanged();
        }

        public void OnS2F25W(int lMsgId)
        {
            int rMsgId = uiGEM.CreateReplyMsg(lMsgId);

            uiGEM.GetFileBinaryItem(lMsgId, "loopback.bin");

            uiGEM.AddFileBinaryItem(rMsgId, "loopback.bin");
            uiGEM.SendMsg(rMsgId);
        }

        // Port Class의 정보를 HOST 한테 전달하는 부분이다.
        public void PortSetStatusValue(int nPort)
        {

        }

        // 장비를 실행했을때 자동적으로 START가 되도록 구현된 타이머이다.
        public void TIMERID_START(int m_nIdleTime)
        {
            time_Gem_Start.Interval = m_nIdleTime; //타이머의 주기      
            time_Gem_Start.Start();                          //타이머시작
        }

        public void AlarmOccur(int nALID)
        {
            var nALCD = uiGEM.GetAlarmCode(nALID);
            var strALTX = uiGEM.GetAlarmText(nALID);

            nALCD += (short)0x80; // 1000 0000

            uiGEM.SendAlarmReport(nALID, (short)nALCD);
            uiGEM.SendEventReport(CEID_ALARM_OCCUR);
        }

        public void AlarmReset(int nALID)
        {
            int nALCD = uiGEM.GetAlarmCode(nALID);
            string strALTX = uiGEM.GetAlarmText(nALID);

            uiGEM.SendAlarmReport(nALID, (short)nALCD);
            uiGEM.SendEventReport(CEID_ALARM_RESET);
        }

        // 2015-06-30, 오프라인일 때 메시지를 보내서 발생하는 에러 수정.
        public void SendMaterialReceived(int laneNumber)
        {
            int lMsgId = uiGEM.CreateMsg(6, 11, 1);
            uiGEM.OpenListItem(lMsgId);

            double nDataID = 0;
            double nCEID = (int)REF.GEM_CEID.MaterialReceived;
            uiGEM.AddU4Item(lMsgId, (uint)nDataID);
            uiGEM.AddU4Item(lMsgId, (uint)nCEID);

            uiGEM.OpenListItem(lMsgId);
            uiGEM.OpenListItem(lMsgId);
            double nRPTID = (int)REF.GEM_RPTID.BoardExtered;
            uiGEM.AddU4Item(lMsgId, (uint)nRPTID);

            uiGEM.OpenListItem(lMsgId);

            //makeU2(lMsgId, (int)Utils.GEM_SVID.Lamp_RED);
            //makeU2(lMsgId, (int)Utils.GEM_SVID.Lamp_YELLOW);
            //makeU2(lMsgId, (int)Utils.GEM_SVID.Lamp_GREEN);
            makeASCII(lMsgId, (int)REF.GEM_SVID.PPID);
            makeU4(lMsgId, (int)REF.GEM_SVID.PcbInCount);
            makeASCII(lMsgId, (int)REF.GEM_SVID.HostPcbID, "");
            makeASCII(lMsgId, (int)REF.GEM_SVID.CurrentPCBLocation, "Work");
            makeU1(lMsgId, (int)REF.GEM_SVID.LaneNumber, laneNumber.ToString());
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);

            // 2015-06-30, Revised by KMH. 오프라인 일 때 에러 발생 수정.
            if ((m_bConnected == true) && (m_nControlState != CONTROL_EQUIPMENT_OFFLINE))
            {
                uiGEM.SendMsg(lMsgId);
            }
            else
            {
                uiGEM.CloseMsg(lMsgId);
            }

        }

        // 2015-06-30, 오프라인일 때 메시지를 보내서 발생하는 에러 수정.
        public void SendTowerLampStateChange()
        {
            int lMsgId = uiGEM.CreateMsg(6, 11, 1);
            uiGEM.OpenListItem(lMsgId);

            double nDataID = 0;
            double nCEID = (int)REF.GEM_CEID.TowerLampStateChange;
            uiGEM.AddU4Item(lMsgId, (uint)nDataID);
            uiGEM.AddU4Item(lMsgId, (uint)nCEID);

            uiGEM.OpenListItem(lMsgId);
            uiGEM.OpenListItem(lMsgId);
            double nRPTID = (int)REF.GEM_RPTID.TowerLampState;
            uiGEM.AddU4Item(lMsgId, (uint)nRPTID);

            uiGEM.OpenListItem(lMsgId);
            makeU2(lMsgId, (int)REF.GEM_SVID.Lamp_RED);
            makeU2(lMsgId, (int)REF.GEM_SVID.Lamp_YELLOW);
            makeU2(lMsgId, (int)REF.GEM_SVID.Lamp_GREEN);
            //makeASCII(lMsgId, (int)Utils.GEM_SVID.PPID);
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);

            //m_gem.SendMsg( lMsgId );
            // 2015-06-30, Revised by KMH. 오프라인 일 때 에러 발생 수정.
            if ((m_bConnected == true) && (m_nControlState != CONTROL_EQUIPMENT_OFFLINE))
            {
                uiGEM.SendMsg(lMsgId);
            }
            else
            {
                uiGEM.CloseMsg(lMsgId);
            }
        }

        // 2015-06-30, 오프라인일 때 메시지를 보내서 발생하는 에러 수정.
        public void SendS6F11_ParamChanged(Hashtable ht, bool IgnoreSend, string recipeID)
        {
            //Console.WriteLine("SEND CHANGE PARAMETER VALUES : " + parameterValuesBySVID.Count);
            if (IgnoreSend || saveLogParameterChanged)
            {
                if (ht.Count > 0 && (m_nControlState == CONTROL_ONLINE_LOCAL || m_nControlState == CONTROL_ONLINE_REMOTE))
                {
                    //Console.WriteLine("SEND OK");
                    int lMsgId = 0;
                    lMsgId = uiGEM.CreateMsg(6, 11, 1);

                    uiGEM.OpenListItem(lMsgId);
                    double nDataID = 0;
                    double nCEID = (int)REF.GEM_CEID.PARAMETERCHANGED;
                    uiGEM.AddU4Item(lMsgId, (uint)nDataID);
                    uiGEM.AddU4Item(lMsgId, (uint)nCEID);
                    uiGEM.OpenListItem(lMsgId);
                    uiGEM.OpenListItem(lMsgId);
                    double nRPTID = 1100;
                    uiGEM.AddU4Item(lMsgId, (uint)nRPTID);
                    uiGEM.OpenListItem(lMsgId);

                    string strRCPID = recipeID;// "RCPID";
                    uiGEM.AddAsciiItem(lMsgId, strRCPID, strRCPID.Length);

                    uiGEM.OpenListItem(lMsgId);

                    ArrayList arl = new ArrayList(ht.Keys);
                    arl.Sort();
                    for (int i = 0; i < arl.Count; i++)
                    {
                        uiGEM.OpenListItem(lMsgId);
                        int key = (int)arl[i];
                        double nID = key;
                        string str = (string)ht[key];
                        //Console.WriteLine("SEND CHANGE PARAMETER VALUES : " + key + " :" + str);
                        uiGEM.AddU4Item(lMsgId, (uint)nID);
                        uiGEM.AddAsciiItem(lMsgId, str, str.Length);
                        uiGEM.CloseListItem(lMsgId);
                    }

                    uiGEM.CloseListItem(lMsgId);

                    uiGEM.CloseListItem(lMsgId);
                    uiGEM.CloseListItem(lMsgId);
                    uiGEM.CloseListItem(lMsgId);


                    uiGEM.CloseListItem(lMsgId);

                    //m_gem.SendMsg( lMsgId );
                    // 2015-06-30, Revised by KMH. 오프라인 일 때 에러 발생 수정.
                    if ((m_bConnected == true) && (m_nControlState != CONTROL_EQUIPMENT_OFFLINE))
                    {
                        uiGEM.SendMsg(lMsgId);
                    }
                    else
                    {
                        uiGEM.CloseMsg(lMsgId);
                    }
                }
                ht.Clear();
                if (!IgnoreSend)
                {
                    saveLogParameterChanged = false;
                }
            }
        }

        // 2015-06-30, 오프라인일 때 메시지를 보내서 발생하는 에러 수정.
        public void SendMaterialRemoved(string hostid, int laneNumber)
        {
            if (string.IsNullOrEmpty(hostid))
            {
                hostid = "pcbsample";
            }
            int lMsgId = uiGEM.CreateMsg(6, 11, 1);
            uiGEM.OpenListItem(lMsgId);

            double nDataID = 0;
            double nCEID = (int)REF.GEM_CEID.MaterialRemoved;
            uiGEM.AddU4Item(lMsgId, (uint)nDataID);
            uiGEM.AddU4Item(lMsgId, (uint)nCEID);

            uiGEM.OpenListItem(lMsgId);
            uiGEM.OpenListItem(lMsgId);
            double nRPTID = (int)REF.GEM_RPTID.BoardExited;
            uiGEM.AddU4Item(lMsgId, (uint)nRPTID);

            uiGEM.OpenListItem(lMsgId);
            //makeU2(lMsgId, (int)Utils.GEM_SVID.Lamp_RED);
            // makeU2(lMsgId, (int)Utils.GEM_SVID.Lamp_YELLOW);
            //makeU2(lMsgId, (int)Utils.GEM_SVID.Lamp_GREEN);
            makeASCII(lMsgId, (int)REF.GEM_SVID.PPID);
            makeU4(lMsgId, (int)REF.GEM_SVID.PcbOutCount);

            for (int i = (int)REF.GEM_SVID.FrontZonePV; i <= (int)REF.GEM_SVID.Zone_12_BottomPV; i++)
            {
                makeU2(lMsgId, i);
            }
            for (int i = (int)REF.GEM_SVID.CoolZone_1_PV; i <= (int)REF.GEM_SVID.CoolZone_4_PV; i++)
            {
                makeU2(lMsgId, i);
            }
            for (int i = (int)REF.GEM_SVID.BlowerFan_1_PV; i <= (int)REF.GEM_SVID.BlowerFan_5_PV; i++)
            {
                makeU2(lMsgId, i);
            }
            makeF4(lMsgId, (int)REF.GEM_SVID.ConveyorSpeed_1_PV);
            makeF4(lMsgId, (int)REF.GEM_SVID.ConveyorWidth_1_PV);
            makeU2(lMsgId, (int)REF.GEM_SVID.N2PPM_PV);

            for (int i = (int)REF.GEM_SVID.FrontZoneSV; i <= (int)REF.GEM_SVID.Zone_12_BottomSV; i++)
            {
                makeU2(lMsgId, i);
            }
            for (int i = (int)REF.GEM_SVID.CoolZone_1_SV; i <= (int)REF.GEM_SVID.CoolZone_4_SV; i++)
            {
                makeU2(lMsgId, i);
            }
            for (int i = (int)REF.GEM_SVID.BlowerFan_1_SV; i <= (int)REF.GEM_SVID.BlowerFan_5_SV; i++)
            {
                makeU2(lMsgId, i);
            }
            makeF4(lMsgId, (int)REF.GEM_SVID.ConveyorSpeed_1_SV);
            makeF4(lMsgId, (int)REF.GEM_SVID.ConveyorWidth_1_SV);
            makeU2(lMsgId, (int)REF.GEM_SVID.N2PPM_SV);

            makeASCII(lMsgId, (int)REF.GEM_SVID.HostPcbID, hostid);
            makeASCII(lMsgId, (int)REF.GEM_SVID.CurrentPCBLocation, "Work");
            makeU1(lMsgId, (int)REF.GEM_SVID.LaneNumber, laneNumber.ToString());
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);

            //m_gem.SendMsg( lMsgId );
            // 2015-06-30, Revised by KMH. 오프라인 일 때 에러 발생 수정.
            if ((m_bConnected == true) && (m_nControlState != CONTROL_EQUIPMENT_OFFLINE))
            {
                uiGEM.SendMsg(lMsgId);
            }
            else
            {
                uiGEM.CloseMsg(lMsgId);
            }
        }

        public bool SetCurrentStatusValue(int svid, string v)
        {
            if (!GetSVIDValue(svid).Equals(v))
            {
                string old = GetSVIDValue(svid);
                uiGEM.SetSVIDValue(svid, v);
                if (svid == (int)REF.GEM_SVID.PPID)
                {
                    uiGEM.SendEventReport(CEID_RECIPE_CHANGED_START);
                }
                if (saveLogParameterChanged && svid >= (int)REF.GEM_SVID.FrontZoneSV)
                {
                    if (parameterValuesBySVID.ContainsKey(svid))
                    {
                        parameterValuesBySVID[svid] = v;
                    }
                    else
                    {
                        parameterValuesBySVID.Add(svid, v);
                    }
                }
                return true;
            }
            return false;
        }

        public void SetCurrentStatusValue(int svid, bool b)
        {
            string v = b ? "1" : "0"; // true -> 1 : false -> 0
            SetCurrentStatusValue(svid, v);
        }

        public void SendChangeParameterValues()
        {
            SendS6F11_ParamChanged(parameterValuesBySVID, false, main.GetCurrentFileName());
        }

        public String GetIniValue(String Section, String Key, String iniPath)
        {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(Section, Key, "", temp, 255, iniPath);
            return temp.ToString();
        }

        //--------------------------------------------------

        private void setEnableButtons()
        {
            bool start = uiGEM.Start() != 0;
            m_btStop.Enabled = start;
            m_btStart.Enabled = !start;
            main.SetEnabledGemStopButton(start);
            main.SetEnabledGemStartButton(!start);
        }

        private void ChangeModeOffline()
        {
            m_nPrevControlState = m_nControlState;
            m_nControlState = (uint)CONTROL_EQUIPMENT_OFFLINE;

            uiGEM.SetSVIDValue(SVID_CONTROLSTATE, m_nControlState.ToString());
            uiGEM.SetSVIDValue(SVID_PREV_CONTROLSTATE, m_nPrevControlState.ToString());

            if (gemModelType == 2)
            {
                SendControlState(CONTROL_EQUIPMENT_OFFLINE);
            }
            else
            {
                uiGEM.SendEventReport(CEID_OFFLINE);
            }
            uiGEM.GoOffline();

            m_staticControl.Text = "OFFLINE";

            ButtonStatusChanged(false, true, true);
            ConnectionStatusChanged();
        }

        private void Time_Start_Tick(object sender, EventArgs e)
        {
            // 1초 단위로 VID에 시간 설정
            string strTIME = "";

            DateTime now;
            now = DateTime.Now;

            if (m_nTimeFormat == 0)
            {
                strTIME = now.ToString("yyyy") + now.ToString("MM") + now.ToString("dd") + now.ToString("HH") + now.ToString("mm") + now.ToString("ss");
                strTIME = strTIME.Substring(2, strTIME.Length - 2);
            }
            else if (m_nTimeFormat == 1)
            {
                strTIME = now.ToString("yyyy") + now.ToString("MM") + now.ToString("dd") + now.ToString("HH") + now.ToString("mm") + now.ToString("ss") + "00";
            }

            uiGEM.SetSVIDValue(SVID_CLOCK, strTIME);
        }

        //--------------------------------------------------

        private void OnConnected()
        {
            m_staticConnect.Text = "CONNECTED";
            m_staticCommState.Text = "NOT COMM";
            m_staticHostIP.Text = uiGEM.GetIP();
            m_bConnected = true;
            ConnectionStatusChanged();
            main.SetGemLampColor();
        }

        private void OnDisconnected()
        {
            m_staticControl.Text = "OFFLINE";
            m_staticConnect.Text = "NOT CONNECTED";
            m_staticCommState.Text = "NOT COMM";

            m_bConnected = false;
            ConnectionStatusChanged();

            uiGEM.SetSVIDValue(SVID_PREV_CONTROLSTATE, m_nControlState.ToString());
        }

        private void OnCummunicating()
        {
            string oldCommState = m_staticCommState.Text;

            m_staticCommState.Text = "COMMUNICATING";

            int nSpoolCount = uiGEM.GetSpoolCount();//.GetActualSpoolCount();
            int nTotalSpoolCount = uiGEM.GetMaxSpoolCount();//.GetTotalSpoolCount();

            if (!oldCommState.Equals(m_staticCommState.Text))
            {
                ConnectionStatusChanged();
            }

            uiGEM.GoOnlineRemote();

            //m_gem.SetCurrentStatusValue(SVID_SPOOLCOUNT_ACTUAL, nSpoolCount.ToString());
            //m_gem.SetCurrentStatusValue(SVID_SPOOLCOUNT_TOTAL, nTotalSpoolCount.ToString());

            if (nSpoolCount > 0)
            {
                // SPOOL ACTIVE
                //m_gem.SetCurrentStatusValue(SVID_SPOOL_STATE, "1");
            }
            else
            {
                // SPOOL INACTIVE
                // m_gem.SetCurrentStatusValue(SVID_SPOOL_STATE, "0");
            }
        }

        private void OnS1F17_OnlineRequest(int msgid)
        {
            int lMsgId = msgid;

            if (m_nControlState == (uint)CONTROL_EQUIPMENT_OFFLINE)
            {

                //uiGEM.AcceptOnlineRequest(lMsgId);

                if (m_nPrevControlState == (uint)CONTROL_ONLINE_REMOTE)
                {
                    uiGEM.GoOnlineRemote();
                }
                else if (m_nPrevControlState == (uint)CONTROL_ONLINE_LOCAL)
                {
                    uiGEM.GoOnlineLocal();
                }
            }
            else
            {
                //uiGEM.DenyOnlineRequest(lMsgId);
            }
        }

        private void OnOnlineRemote()
        {
            if (m_nControlState != (uint)CONTROL_ONLINE_REMOTE)
            {
                m_nPrevControlState = m_nControlState;
                uiGEM.SetSVIDValue(SVID_PREV_CONTROLSTATE, m_nPrevControlState.ToString());
            }

            uint nPrevState = m_nControlState;
            m_nControlState = (uint)CONTROL_ONLINE_REMOTE;

            uiGEM.SetSVIDValue(SVID_CONTROLSTATE, m_nControlState.ToString());
            if (nPrevState != (uint)CONTROL_ONLINE_REMOTE)	            // 기존상태와 같으면 보고하지 않는다.
            {
                if (gemModelType == 2)
                {
                    SendControlState(CONTROL_ONLINE_REMOTE);
                }
                else
                {
                    uiGEM.SendEventReport(CEID_REMOTE);
                }
            }

            m_staticControl.Text = "ONLINE/REMOTE";

            ButtonStatusChanged(true, true, false);

            ConnectionStatusChanged();
        }

        private void OnOnlineLocal()
        {
            if (m_nControlState != (uint)CONTROL_ONLINE_LOCAL)
            {
                m_nPrevControlState = m_nControlState;
                uiGEM.SetSVIDValue(SVID_PREV_CONTROLSTATE, m_nPrevControlState.ToString());
            }

            uint nPrevState = m_nControlState;
            m_nControlState = (uint)CONTROL_ONLINE_LOCAL;

            uiGEM.SetSVIDValue(SVID_CONTROLSTATE, m_nControlState.ToString());
            if (nPrevState != (uint)CONTROL_ONLINE_LOCAL)         	// 기존상태와 같으면 보고하지 않는다.
            {
                if (gemModelType == 2)
                {
                    SendControlState(CONTROL_ONLINE_LOCAL);
                }
                else
                {
                    uiGEM.SendEventReport(CEID_LOCAL);
                }
            }

            m_staticControl.Text = "ONLINE/LOCAL";

            ButtonStatusChanged(true, false, true);
            ConnectionStatusChanged();
        }

        private void OnOffline()
        {
            //m_gem.SetCurrentStatusValue(SVID_REASON_CODE, "HOSTOFFLINE REQUEST");
            //m_gem.SetCurrentStatusValue(SVID_OPERATOR_ID, "HOST");

            m_nPrevControlState = m_nControlState;
            m_nControlState = (uint)CONTROL_EQUIPMENT_OFFLINE;

            uiGEM.SetSVIDValue(SVID_CONTROLSTATE, m_nControlState.ToString());
            uiGEM.SetSVIDValue(SVID_PREV_CONTROLSTATE, m_nPrevControlState.ToString());

            if (gemModelType == 2)
            {
                SendControlState(CONTROL_EQUIPMENT_OFFLINE);
            }
            else
            {
                uiGEM.SendEventReport(CEID_OFFLINE);
            }
            uiGEM.GoOffline();

            m_staticControl.Text = "OFFLINE";

            ButtonStatusChanged(false, true, true);

            ConnectionStatusChanged();
            //m_gem.SetCurrentStatusValue(SVID_REASON_CODE, "");
            //m_gem.SetCurrentStatusValue(SVID_OPERATOR_ID, "");
        }

        //private void uiGEM_DateTimeSetRequest()
        //{
        //    int lMsgId = e.lMsgId;
        //    string strNewDateTime = e.strNewDateTime;
        //    uiGEM.AcceptAndSetNewDateTime(lMsgId, strNewDateTime);
        //}

        private void OnNewHOST_ECID(int msgid)
        {
            int nECCount = 0;
            int ECID = 0;
            string strValue = "";

            nECCount = 0;
            while(nECCount > -1)
            {
                nECCount = uiGEM.GetHostSetECID(msgid, ref ECID, ref strValue); // HOST에서 전송한 ECID, ECVALUE를 가져옴.

                if (nECCount < 0)
                {
                    break;
                }
                //int ECID = uiGEM.GetNewEquipConst(lMsgId, (short)i);
                //string strValue = uiGEM.GetNewEquipConstValue(lMsgId, (short)i);

                switch (ECID)
                {
                    case 3001:
                        m_nPort = uint.Parse(strValue);
                        break;
                    case 3002:
                        m_nDeviceID = uint.Parse(strValue);
                        break;

                    case 3003:
                        m_nT3 = uint.Parse(strValue);
                        break;
                    case 3005:
                        m_nT5 = uint.Parse(strValue);
                        break;
                    case 3006:
                        m_nT6 = uint.Parse(strValue);
                        break;
                    case 3007:
                        m_nT7 = uint.Parse(strValue);
                        break;
                    case 3008:
                        m_nT8 = uint.Parse(strValue);
                        break;
                    case 3009:
                        m_nLinkInterval = uint.Parse(strValue);
                        break;
                    case 3010:
                        m_nRetry = uint.Parse(strValue);
                        break;

                }
            }
            uiGEM.ReplyHostSetECID(msgid, 0);

            WriteConfigFile();

            uiGEM.Port = (short)m_nPort;
            uiGEM.DeviceID = (short)m_nDeviceID;
            uiGEM.T3 = (short)m_nT3;
            uiGEM.T5 = (short)m_nT5;
            uiGEM.T6 = (short)m_nT6;
            uiGEM.T7 = (short)m_nT7;
            uiGEM.T8 = (short)m_nT8;
            uiGEM.LinkTestInterval = (short)m_nLinkInterval;
            uiGEM.RetryCount = (short)m_nRetry;


            /////////////////////////////////////////////////////////
            m_editPort.Text = m_nPort.ToString();
            m_editDevid.Text = m_nDeviceID.ToString();
            m_editT3.Text = m_nT3.ToString();
            m_editT5.Text = m_nT5.ToString();
            m_editT6.Text = m_nT6.ToString();
            m_editT7.Text = m_nT7.ToString();
            m_editT8.Text = m_nT8.ToString();
            m_editLinkTest.Text = m_nLinkInterval.ToString();
            m_editRetry.Text = m_nRetry.ToString();
        }

        private string GetRcmdValue(int msgid, int index)
        {
            string name = "", value = "";
            int format = 0;

            uiGEM?.GetRemoteCommandParam(msgid, index, ref name, ref value, ref format);

            return value;
        }

        private string GetRcmdName(int msgid, int index)
        {
            string name = "", value = "";
            int format = 0;

            uiGEM?.GetRemoteCommandParam(msgid, index, ref name, ref value, ref format);

            return name;
        }

        // H -> E: S2F41
        private void OnRemoteCommand(int lMsgId)
        {
            short nPPID = 0x00;
            short nAck = 0x00;
            string nHOSTId = "";
            string strCommand = "";
            int nParamCount = 0;

            nParamCount = uiGEM.GetRemoteCommand(lMsgId, ref strCommand);

            var id = lMsgId;
            var RCMD = strCommand;
            var cnt = nParamCount;

            for (int i = 0; i < nParamCount; i++)
            {
                strParamName = GetRcmdName(lMsgId, (short)i);
                strParamValue = GetRcmdValue(lMsgId, (short)i);

                if (strParamName.Equals("PPID"))
                {
                    strPPID = strParamValue;
                    nPPID = (short)i;
                }
                else if (strParamName.Equals("HOST_ID"))
                {
                    nHOSTId = strParamValue;
                    nPPID = (short)i;
                }
                else if (strParamName.Equals("LANEID"))
                {
                }
                else
                {
                    if (!RCMD.Equals("PCBID"))
                    {
                        nAck = 0x03;
                        strCancelReason = strParamName;
                        uiGEM.SetRemoteCommandErrorCode(lMsgId, RCMD, (short)i, 2);
                    }
                }
            }

            if (nAck == 3)
            {
                nAck = 0x03;
                strCancelReason = strParamName;
                uiGEM.ReplyRemoteCommand(lMsgId, nAck);
                return;
            }

            if (RCMD == "START")
            {
                if (main._runState != Main.RUN_AUTO)
                {
                    main.ChangeReflowMode(TsmReference.REFLOW_MODE.AUTO); // smema send
                    uiGEM.ReplyRemoteCommand(lMsgId, 0x04);
                }
                else
                {
                    uiGEM.ReplyRemoteCommand(lMsgId, 0x05);
                }
            }
            else if (RCMD.Equals("STOP"))
            {
                if (main._runState == Main.RUN_AUTO)
                {
                    main.ChangeManualRun();
                    uiGEM.ReplyRemoteCommand(lMsgId, 0x04);
                }
                else
                {
                    uiGEM.ReplyRemoteCommand(lMsgId, 0x05);
                }
            }
            else if (RCMD == "PPSELECT" || RCMD == "PP-SELECT")
            {
                if (!main.IsSameCurrentFileName(strPPID + REF.JOB_FILE_EXTENSION))
                {
                    bool bRecipeExist = main.ChangeSettingFileBySECSGEM(strPPID + REF.JOB_FILE_EXTENSION);

                    nAck = bRecipeExist ? (short)0x04 : (short)0x02;
                }
                else
                {
                    nAck = (short)0x05;
                }
                uiGEM.ReplyRemoteCommand(lMsgId, nAck);
            }
            else if (RCMD.Equals("PCBID"))
            {
                nAck = main.AddHostPcbName(nHOSTId) ? (short)0x00 : (short)0x01; // 0x01 is Empty PCB in board
                uiGEM.ReplyRemoteCommand(lMsgId, nAck);
            }
            else
            {
                uiGEM.ReplyRemoteCommand(lMsgId, 0x01);	 //CMD가 존재 하지 않는다
            }
        }



        // H -> E: S10F5
        private void OnTerminalMsg(int lMsgId)
        {
            int nTID = 0;
            int nCount = 0;
            string strMsg;

            AddLog("■ TERMINAL MESSAGE FROM HOST : ");

            string ret = "";
            while(nCount > -1)
            {
                strMsg = "";
                nCount = uiGEM.GetTerminalMsg(lMsgId, ref nTID, ref strMsg);
                ret += strMsg;

                AddLog(strMsg);

                // nCount는 Message를 처리하고 난 후 남은 갯 수를 리턴함. 0인 경우 더이상 받아 올 수 없음.
                if (nCount <= 0)
                {
                    break;
                }
            }

            //uiGEM.AcceptTerminalMessage(lMsgId);

            if (!string.IsNullOrEmpty(ret))
            {
                m_fHostMSG.SetText(ret);
            }
        }

        // Published when all message came in.
        private void OnMsgIn(int lParam)
        {
            string strLog;
            int nStream, nFunction;

            nStream = lParam / 1000;
            nFunction = lParam % 1000;

            DateTime now;
            now = DateTime.Now;

            strLog = now.ToString("yyyy") + "-" + now.ToString("MM") + "-" + now.ToString("dd") + " " + now.ToString("HH") + ":" + now.ToString("mm") + ":" + now.ToString("ss") + " (HOST->EQ) S" + nStream.ToString() + "F" + nFunction.ToString();
            AddLog(strLog);
        }

        // Published when all message came out.
        private void OnMsgOut(int lParam)
        {
            string strLog;
            int nStream, nFunction;

            nStream = lParam / 1000;
            nFunction = lParam % 1000;

            DateTime now;
            now = DateTime.Now;

            strLog = now.ToString("yyyy") + "-" + now.ToString("MM") + "-" + now.ToString("dd") + " " + now.ToString("HH") + ":" + now.ToString("mm") + ":" + now.ToString("ss") + " (HOST<-EQ) S" + nStream.ToString() + "F" + nFunction.ToString();
            AddLog(strLog);
        }

        private void OnMsgReceived(IntPtr lpParam, int lMsgId)
        {
            short nStream = 0, nFunction = 0, nWbit = 0;
            int nLength = 0;

            uiGEM.GetMsgInfo(lMsgId, ref nStream, ref nFunction, ref nWbit, ref nLength);

            //if (IsOffline)
            //{
            //    SxF0(lMsgId);
            //}

            if (nStream == 1 && nFunction == 15)
            {
                RequestOffline(lMsgId);
            }
            else if (nStream == 7 && nFunction == 1)
            {
                ProcessProgramLoadInquired(lMsgId);
            }
            else if (nStream == 7 && nFunction == 3)
            {
                ProcessProgramSend(lMsgId);
            }
            else if (nStream == 7 && nFunction == 5)
            {
                ProcessProgramRequest(lMsgId);
            }
            else if (nStream == 7 && nFunction == 17)
            {
                DeleteProcessProgramSend(lMsgId);
            }
            else if (nStream == 7 && nFunction == 19)
            {
                CurrentEPPDRequest(lMsgId);
            }
            else
            {
                uiGEM.CloseMsg(lMsgId);
            }
        }

        //--------------------------------------------------

        private void button1_Click(object sender, EventArgs e)
        {
            LogProcess.log("TEST");
        }

        private void btnFileList_Click(object sender, EventArgs e)
        {
            LogProcess.GetFileList();
        }

        private void Timer_setSvid_Tick(object sender, EventArgs e)
        {
            //============== Parameter Setting for every 1 sec ============//
        }

        private void GEM_Load(object sender, EventArgs e)
        {

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }

        private void makeU1(int lMsgId, int id)
        {
            makeU1(lMsgId, id, GetSVIDValue(id));
        }

        private void makeU1(int lMsgId, int id, string value)
        {
            double nID = (int)id;
            short nValue = 0;
            try
            {
                nValue = (short)Convert.ToInt32(value);
            }
            catch
            {
            }
            //m_gem.OpenListItem(lMsgId);
            //m_gem.AddU4Item(lMsgId, ref nID, 1);
            uiGEM.AddU1Item(lMsgId, (byte)nValue);
            //m_gem.CloseListItem(lMsgId);
        }

        private void makeU2(int lMsgId, int id)
        {
            makeU2(lMsgId, id, GetSVIDValue(id));
        }

        private void makeU2(int lMsgId, int id, string value)
        {
            double nID = (int)id;
            int nValue = 0;
            try
            {
                nValue = Convert.ToInt32(value);
            }
            catch
            {
            }
            //m_gem.OpenListItem(lMsgId);
            //m_gem.AddU4Item(lMsgId, ref nID, 1);
            uiGEM.AddU2Item(lMsgId, (ushort)nValue);
            //m_gem.CloseListItem(lMsgId);
        }

        private void makeU4(int lMsgId, int id)
        {
            string svidValue = "";
            uiGEM?.GetSVIDValue(id, ref svidValue);
            makeU4(lMsgId, id, svidValue);
        }

        private void makeU4(int lMsgId, int id, string value)
        {
            double nID = (int)id;
            double nValue = 0;
            try
            {
                nValue = Convert.ToDouble(value);
            }
            catch
            {
            }
            //m_gem.OpenListItem(lMsgId);
            //m_gem.AddU4Item(lMsgId, ref nID, 1);
            uiGEM.AddU4Item(lMsgId, (uint)nValue);
            //m_gem.CloseListItem(lMsgId);
        }

        private void makeF4(int lMsgId, int id)
        {
            string value = "";
            uiGEM?.GetSVIDValue(id, ref value);
            makeF4(lMsgId, id, value);
        }

        private void makeF4(int lMsgId, int id, string value)
        {
            double nID = (int)id;
            float nValue = 0;
            try
            {
                nValue = (float)Convert.ToDouble(value);
            }
            catch
            {
            }
            //m_gem.OpenListItem(lMsgId);
            //m_gem.AddU4Item(lMsgId, ref nID, 1);
            uiGEM.AddF4Item(lMsgId, (float)nValue);
            //m_gem.CloseListItem(lMsgId);
        }

        private void makeASCII(int lMsgId, int id)
        {
            string value = "";
            uiGEM.GetSVIDValue(id, ref value);
            makeASCII(lMsgId, id, value);
        }

        private void makeASCII(int lMsgId, int id, string value)
        {
            double nID = (int)id;
            if (value == null)
            {
                value = "";
            }
            //m_gem.OpenListItem(lMsgId);
            //m_gem.AddU4Item(lMsgId, ref nID, 1);
            uiGEM.AddAsciiItem(lMsgId, value, value.Length);
            // m_gem.CloseListItem(lMsgId);
        }

        private void ConnectionStatusChanged()
        {
            string ret = m_staticConnect.Text + "/" + m_staticCommState.Text + "/" + m_staticControl.Text + "/" + m_staticHostIP.Text;
            main.SetGemStatus(ret, m_bConnected);
        }

        private void ButtonStatusChanged(bool offline, bool local, bool remote)
        {
            m_btOffline.Enabled = offline;
            m_btLocal.Enabled = local;
            m_btRemote.Enabled = remote;
            main.SetEnabledGemOffLineButton(offline);
            main.SetEnabledGemLocalButton(local);
            main.SetEnabledGemRemoteButton(remote);
        }

        private void GEM_Shown(object sender, EventArgs e)
        {
            EnableMenuItem(GetSystemMenu(this.Handle, false), SC_CLOSE, MF_GRAYED);
        }

        // 2015-06-30, Revised by KMH. 오프라인일 때 메시지를 보내서 발생하는 에러 수정.
        private void SendControlState(int CEID)
        {
            int lMsgId = uiGEM.CreateMsg(6, 11, 1);
            uiGEM.OpenListItem(lMsgId);

            double nDataID = 0;
            double nCEID = (int)CEID;
            if (CEID == CONTROL_ONLINE_LOCAL)
            {
                nCEID = 2;
            }
            else if (CEID == CONTROL_ONLINE_REMOTE)
            {
                nCEID = 3;
            }
            uiGEM.AddU4Item(lMsgId, (uint)nDataID);
            uiGEM.AddU4Item(lMsgId, (uint)nCEID);

            uiGEM.OpenListItem(lMsgId);
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);

            //m_gem.SendMsg( lMsgId );
            // 2015-06-30, Revised by KMH. 오프라인 일 때 에러 발생 수정.
            if ((m_bConnected == true) && (m_nControlState != CONTROL_EQUIPMENT_OFFLINE))
            {
                uiGEM.SendMsg(lMsgId);
            }
            else
            {
                uiGEM.CloseMsg(lMsgId);
            }
        }

        // 2015-06-30, Revised by KMH. 오프라인일 때 메시지를 보내서 발생하는 에러 수정.
        private void SendEquipmentStateChange()
        {
            int lMsgId = uiGEM.CreateMsg(6, 11, 1);
            uiGEM.OpenListItem(lMsgId);

            double nDataID = 0;
            double nCEID = (int)CEID_PROCESS_STATE_CHANGE;
            uiGEM.AddU4Item(lMsgId, (uint)nDataID);
            uiGEM.AddU4Item(lMsgId, (uint)nCEID);

            uiGEM.OpenListItem(lMsgId);
            uiGEM.OpenListItem(lMsgId);
            double nRPTID = (int)9;
            uiGEM.AddU4Item(lMsgId, (uint)nRPTID);

            uiGEM.OpenListItem(lMsgId);
            makeU1(lMsgId, SVID_PROC_STATE);
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);
            uiGEM.CloseListItem(lMsgId);

            uiGEM.CloseListItem(lMsgId);

            //m_gem.SendMsg( lMsgId );
            // 2015-06-30, Revised by KMH. 오프라인 일 때 에러 발생 수정.
            if ((m_bConnected == true) && (m_nControlState != CONTROL_EQUIPMENT_OFFLINE))
            {
                uiGEM.SendMsg(lMsgId);
            }
            else
            {
                uiGEM.CloseMsg(lMsgId);
            }
        }
    }
}
