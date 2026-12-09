using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using TsmReference;
using EZGemPlusCS;

namespace HSMS
{
    public partial class GEMDialog : Form
    {
        protected CEZGemPlusLib uiGEM;

        public bool IsOffline => SetControlState == CtrlStat.OFFLINE;

        public bool IsLocal => SetControlState == CtrlStat.ONLINE_LOCAL;

        public bool IsRemote => SetControlState == CtrlStat.ONLINE_REMOTE;

        public GEMDialog()
        {
            InitializeComponent();

            uiGEM = new CEZGemPlusLib();

            SetConnected = false;
            SetEstablished = false;
            SetControlState = CtrlStat.OFFLINE;

            uiGEM.OnEZGemEvent += new ON_EZGEM_EVENT(OnEventReceived);     // Gem내부 이밴트를 받음.
            uiGEM.OnEZGemMsg += new ON_EZGEM_MSG(OnMsgReceived);            // Host로 부터 받은 메세지를 전달.

            //uiGEM.OnMsgRequested += UiGEM_OnMsgRequested;
            //uiGEM.OnOnlineRequest += UiGEM_S1F17_OnOnlineRequest;
            //uiGEM.OnOfflineRequest += UiGEM_S1F15_OnOfflineRequest;
            //uiGEM.OnNewEquipConst += UiGEM_S2F15_OnNewEquipConst;
            //uiGEM.OnDateTimeSetRequest += UiGEM_S2F31_OnDateTimeSetRequest;
            //uiGEM.OnRemoteCommand += UiGEM_S2F41_OnRemoteCommand;
            //uiGEM.OnTerminalMessageSingle += UiGEM_S10F3_OnTerminalMessageSingle;
            //uiGEM.OnTerminalMessageMulti += UiGEM_S10F5_OnTerminalMessageMulti;
        }

        protected void StartButtonChecked(bool value)
        {
            if (InvokeRequired)
            {
               Invoke(new Action<bool>(StartButtonChecked), value);
            }
            else
            {
                uiRdo_Start.Checked = value;
            }
        }

        public virtual void BeginProcess()
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action(BeginProcess));
            }
            else
            {
                uiRdo_Start.Checked = true;

                LoadSetting();

                //각 ID는 미리 등록을 해두어야 사용이 가능하다.
                AddSVID(); // SVID등록하기
                AddCEID(); // CEID등록하기
                AddALID(); // ALAMR등록하기
                AddECID(); // ECID등록하기
                AddRCMD(); // Remote Command 등록하기

                DisableAutoReply();

                if (uiGEM.Start() == 0)
                {
                    uiGEM.GoOnlineRemote();
                    UpdateUI_OnlineLocal();

                    UpdateLog_Msg("GEM PROCESS STARTED");
                }
            }
        }

        protected virtual void AddSVID() { }
        protected virtual void AddCEID() { }
        protected virtual void AddALID() { }
        protected virtual void AddECID() { }
        protected virtual void AddRCMD() { }
        protected virtual void DisableAutoReply()
        {
            /************************************************************************/
            /*자동 응답이 아닌 경우, 즉 유저가 해당 메세지를 직접처리해야 할 경우 
             * DisableAutoReplyg함수를 통해서 해당 메세지가 들어오면 OnMsgRequested로 전달한다.
             * 
            */

            //uiGEM.DisableAutoReply(7, 3);
            //uiGEM.DisableAutoReply(7, 5);
            //uiGEM.DisableAutoReply(7, 19);
            //uiGEM.DisableAutoReply(7, 17);

            //uiGEM.DisableAutoReply(10, 2); 

            //uiGEM.DisableAutoReply(14, 2);

            //uiGEM.DisableAutoReply(2, 41);
            //uiGEM.DisableAutoReply(2, 49);

            //해당 메세지를 자동처리하지 않고 user message로 처리
            // OnMsgRecieved에서 처리 가능.
            uiGEM.DisableAutoReply(10, 3);
            uiGEM.DisableAutoReply(10, 5);
        }


        public virtual void EndProcess()
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action(EndProcess));
            }
            else
            {
                uiRdo_Stop.Checked = true;

                uiGEM.GoOffline();
                uiGEM.Stop();

                UpdateLog_Msg("GEM PROCESS STOPPED");
                //GemDialogLogger.Info("GEM Stopped");
            }
        }

        protected virtual void UpdateUI_OnlineRemote()
        {
            uiRdo_Remote.Checked = true;
            SetControlState = CtrlStat.ONLINE_REMOTE;
            OnControlStateChanged(CtrlStat.ONLINE_REMOTE);
        }

        protected virtual void UpdateUI_OnlineLocal()
        {
            uiRdo_Local.Checked = true;
            SetControlState = CtrlStat.ONLINE_LOCAL;
            OnControlStateChanged(CtrlStat.ONLINE_LOCAL);
        }

        protected virtual void UpdateUI_Offline()
        {
            uiRdo_Offline.Checked = true;
            SetControlState = CtrlStat.OFFLINE;
            OnControlStateChanged(CtrlStat.OFFLINE);
        }

        protected void ClearEvents()
        {
            TEVENT.Unsubscribe(ref Initialized);
            TEVENT.Unsubscribe(ref Connected);
            TEVENT.Unsubscribe(ref Established);
            TEVENT.Unsubscribe(ref ControlStateChanged);
            TEVENT.Unsubscribe(ref Applied);

            //for( int i = 0; i < Connected?.GetInvocationList().Length; i++ )
            //{
            //    Connected -= Connected.GetInvocationList()[i] as TEvent<bool, string>;
            //}

            //for( int i = 0; i < Established?.GetInvocationList().Length; i++ )
            //{
            //    Established -= Established.GetInvocationList()[i] as TEvent<bool>;
            //}

            //for( int i = 0; i < ControlStateChanged?.GetInvocationList().Length; i++ )
            //{
            //    ControlStateChanged -= ControlStateChanged.GetInvocationList()[i] as TEvent<CtrlStat>;
            //}

            //for( int i = 0; i < Applied?.GetInvocationList().Length; i++ )
            //{
            //    Applied -= Applied.GetInvocationList()[i] as TEvent;
            //}
        }

        protected void LoadSetting()
        {
            PassiveMode = Preference.Get().PassiveMode;
            ModelName = Preference.Get().ModelName;
            DevID = Preference.Get().DeviceID;
            SoftRev = Preference.Get().SoftRev;
            IP = Preference.Get().IP;
            Port = Preference.Get().Port;
            LinkTestInterval = Preference.Get().LinkTestInterval;
            Retry = Preference.Get().Retry;
            T3 = Preference.Get().T3;
            T5 = Preference.Get().T5;
            T6 = Preference.Get().T6;
            T7 = Preference.Get().T7;
            T8 = Preference.Get().T8;
            SpoolEnabled = Preference.Get().SpoolEnabled;
            SpoolOverwrite = Preference.Get().SpoolOverwrite;
            SpoolMaxCount = Preference.Get().MaxSpoolSize;
            SpoolMaxTransmitCount = Preference.Get().MaxSpoolTransmit;
            EstablishCommRequestTimer = Preference.Get().EstablishCommRetryTimer;
            TimeFormat = Preference.Get().TimeFormat;
            LogFilePath = Preference.Get().LogFilePath;
            LogRetention = Preference.Get().LogRetention;
            FormatCheckUse = Preference.Get().FormatCheckUse;
            FormatFileName = Preference.Get().FormatFileName;

            OnInitialized(PassiveMode, IP, Port);
        }

        protected void SaveSetting()
        {
            // GEM Setting and UI update.
            PassiveMode = uiRdo_Passive.Checked;
            DevID = uiTbx_deviceID.Text.ToInt();
            ModelName = uiTbx_ModelName.Text;
            SoftRev = uiTbx_SoftRev.Text;
            IP = uiTbx_IP.Text;
            Port = uiTbx_port.Text.ToInt();
            LinkTestInterval = uiTbx_linkTestInterval.Text.ToInt();
            Retry = uiTbx_retry.Text.ToInt();
            T3 = uiTbx_T3.Text.ToInt();
            T5 = uiTbx_T5.Text.ToInt();
            T6 = uiTbx_T6.Text.ToInt();
            T7 = uiTbx_T7.Text.ToInt();
            T8 = uiTbx_T8.Text.ToInt();
            SpoolEnabled = uiCbx_SpoolUse.Checked;
            SpoolOverwrite = uiCbx_SpoolOverwrite.Checked;
            SpoolMaxCount = uiTbx_SpoolMaxCount.Text.ToInt();
            SpoolMaxTransmitCount = uiTbx_SpoolMaxTransmit.Text.ToInt();

            Preference.Get().PassiveMode = PassiveMode;
            Preference.Get().ModelName = ModelName;
            Preference.Get().DeviceID = DevID;
            Preference.Get().SoftRev = SoftRev;
            Preference.Get().IP = IP;
            Preference.Get().Port = Port;
            Preference.Get().LinkTestInterval = LinkTestInterval;
            Preference.Get().Retry = Retry;
            Preference.Get().T3 = T3;
            Preference.Get().T5 = T5;
            Preference.Get().T6 = T6;
            Preference.Get().T7 = T7;
            Preference.Get().T8 = T8;
            Preference.Get().SpoolEnabled = SpoolEnabled;
            Preference.Get().SpoolOverwrite = SpoolOverwrite;
            Preference.Get().MaxSpoolSize = SpoolMaxCount;
            Preference.Get().MaxSpoolTransmit = SpoolMaxTransmitCount;
            Preference.Get().EstablishCommRetryTimer = EstablishCommRequestTimer;
            Preference.Get().TimeFormat = TimeFormat;
            Preference.Get().LogFilePath = LogFilePath;
            Preference.Get().LogRetention = LogRetention;
            Preference.Get().FormatCheckUse = FormatCheckUse;
            Preference.Get().FormatFileName = FormatFileName;

            Preference.Set();
        }

        protected void UpdateUI_Connected()
        {
            OnConnected(true, IP);

            uiLbl_HostIP.Text = IP;

            uiGEM?.GoOnlineLocal();
            UpdateUI_OnlineLocal();
        }

        protected void UpdateUI_Disconnected()
        {
            OnConnected(false, IP);

            OnEstablished(false);

            uiGEM?.GoOffline();
            UpdateUI_Offline();
        }

        protected void UpdateUI_Established()
        {
            OnEstablished(true);

            uiGEM?.GoOnlineRemote();
            UpdateUI_OnlineRemote();
        }

        protected void UpdateLog_MsgIn(int stream, int function)
        {
            var log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} (E<-H) S{stream}F{function}";

            UpdateLog_Msg(log);
        }

        protected void UpdateLog_MsgOut(int stream, int function)
        {
            var log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} (E->H) S{stream}F{function}";

            UpdateLog_Msg(log);
        }

        protected void UpdateLog_Msg(string strMsg)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action<string>(UpdateLog_Msg), strMsg);
            }
            else
            {
                if (uiList_Log.Items.Count >= 1000)
                {
                    uiList_Log.Items.Clear();
                }
                uiList_Log.Items.Add(strMsg);
            }
        }

        protected int GetListCount(int msgid)
        {
            return uiGEM.GetListItem(msgid);
        }

        protected void GetFile(int id, string filePath)
        {
            uiGEM.GetFileBinaryItem(id, filePath);
        }

        protected string GetA(int msgid)
        {
            string ret = "";
            uiGEM?.GetAsciiItem(msgid, ref ret);
            return ret;
        }

        protected short GetB(int msgid)
        {
            byte value = 0;
            uiGEM.GetBinaryItem(msgid, ref value);
            return value;
        }

        protected double GetU4(int msgid)
        {
            uint value = 0;
            uiGEM.GetU4Item(msgid, ref value);
            return value;
        }

        protected void AddFile(int id, string filePath)
        {
            uiGEM.AddFileBinaryItem(id, filePath);
        }

        protected void AddA(int id, string value, int cnt = 0)
        {
            if (cnt == 0)
                uiGEM.AddAsciiItem(id, value, value.Length);
            else
                uiGEM.AddAsciiItem(id, value, cnt);
        }

        protected void AddB(int id, byte value)
        {
            uiGEM.AddBinaryItem(id, value);
        }

        protected void AddU4(int id, uint val)
        {
            uiGEM.AddU4Item(id, val);
        }

        protected void AddU1(int id, byte val)
        {
            uiGEM.AddU1Item(id, val);
        }

        protected void AddI4(int id, int val)
        {
            uiGEM.AddI4Item(id, val);
        }

        protected void SetSpoolingUIEnable(bool enable)
        {
            groupBox1.Enabled = enable;
        }

        protected virtual void Timer_setSvid_Tick(object sender, EventArgs e)
        {
            //============== Parameter Setting for every 1 sec ============//
        }

        // GEM EVENTS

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

        protected virtual void OnConnected()
        {
            UpdateUI_Connected();
        }

        protected virtual void OnDisconnected()
        {
            UpdateUI_Disconnected();
        }

        protected virtual void OnOffline()
        {
            UpdateUI_Offline();
        }

        protected virtual void OnOnlineRemote()
        {
            UpdateUI_OnlineRemote();
        }

        protected virtual void OnOnlineLocal()
        {
            UpdateUI_OnlineLocal();
        }

        protected virtual void OnCummunicating()
        {
            UpdateUI_Established();
        }

        protected virtual void OnMsgIn(int lParam)
        {
            int nStream = 0, nFunction = 0;

            nStream = (int)(lParam / 1000);
            nFunction = lParam % 1000;

            UpdateLog_MsgIn(nStream, nFunction);
        }

        protected virtual void OnMsgOut(int lParam)
        {
            int nStream = 0, nFunction = 0;

            nStream = (int)(lParam / 1000);
            nFunction = lParam % 1000;

            UpdateLog_MsgOut(nStream, nFunction);
        }

        protected virtual void OnNewHOST_ECID(int lMsgId)
        {
            int nECCount = 0;
            int nECID = 0;
            string strNewValue = "";


            nECCount = 0;
            while (nECCount > -1)
            {
                nECCount = uiGEM.GetHostSetECID(lMsgId, ref nECID, ref strNewValue); // HOST에서 전송한 ECID, ECVALUE를 가져옴.

                if (nECCount < 0)
                {
                    break;
                }
                //AddLog(string.Format("ECID={0},VALUE={1}", nECID, strNewValue));
                uiGEM.SetECValue(nECID, strNewValue); //해당 값을 ECID에 저장.
            }


            uiGEM.ReplyHostSetECID(lMsgId, 0); // ECID에 대한 응답을 보냄.

        }

        protected virtual void OnRemoteCommand(int lMsgId)
        {
            //string strCommand = "", strCPName = "", strCPValue = "";
            //int nParamCount = 0;
            //int nFormat = 0;

            //short nHCACK = 0;

            ////---------- 받아서 처리하는 변수 선언 ----------------
            //string strLOTID = "", strPPID = "";
            //short nLotid = 0, nPPID = 0;

            //nParamCount = uiGEM.GetRemoteCommand(lMsgId, ref strCommand);

            //for (short i = 0; i < (short)nParamCount; i++)
            //{
            //    uiGEM.GetRemoteCommandParam(lMsgId, i, ref strCPName, ref strCPValue, ref nFormat);

            //    strCPName.ToUpper();
            //    if (strCPName == CPNAME.LOTID)
            //    {
            //        strLOTID = strCPValue;
            //        nLotid = i;
            //    }
            //    else if (strCPName == CPNAME.PPID)
            //    {
            //        strPPID = strCPValue;
            //        nPPID = i;
            //    }
            //    else //해당되는 CPNAME이 존재하지 않는 경우. NACK
            //    {
            //        nHCACK = 3;
            //        uiGEM.SetRemoteCommandErrorCode(lMsgId, strCommand, i, 3);

            //    }
            //}

            //if (nHCACK != 0)
            //{
            //    // 허용되지 않는 CPNAME이 존재함.
            //    uiGEM.ReplyRemoteCommand(lMsgId, nHCACK);
            //    return;
            //}
            //else
            //{
            //    // 
            //    if (strCommand == RCMD.START)
            //    {
            //        //들어온 LOTID나 CSTID,.. 등등을 비교하여 문제가 없으면 해당해서 보냄.

            //        if (strLOTID == "LOT_001")
            //        {
            //            uiGEM.SetRemoteCommandErrorCode(lMsgId, strCommand, nLotid, 2);
            //            nHCACK = 0;
            //            uiGEM.ReplyRemoteCommand(lMsgId, nHCACK); //응답후 해당작업 진행 가능하면 작업진행.
            //        }
            //        else
            //        {
            //            uiGEM.ReplyRemoteCommand(lMsgId, nHCACK); //응답후 해당작업 진행 가능하면 작업진행.

            //            uiGEM.SetSVIDValue(SVID.LOT_ID, strLOTID);
            //            uiGEM.SendEventReport(CEID.LOT_START);
            //        }
            //    }
            //    else if (strCommand == RCMD.PPSELECT)
            //    {
            //        if (strPPID != "")
            //        {
            //            uiGEM.ReplyRemoteCommand(lMsgId, nHCACK); //응답후 해당작업 진행 가능하면 작업진행.

            //            uiGEM.SetSVIDValue(SVID.PPID, strPPID);
            //            uiGEM.SendEventReport(CEID.PP_SELECTED_LOADED);
            //        }
            //        else
            //        {
            //            nHCACK = 3;//해당되는 레시피 이름이 없는 경우 작업진행 불가.
            //            uiGEM.ReplyRemoteCommand(lMsgId, nHCACK); //응답후 해당작업 진행 가능하면 작업진행.

            //        }
            //    }
            //}
        }

        protected virtual void OnTerminalMsg(int lMsgId)
        {
            // S10F3, S10F5를 받은 경우. 장비화면이나 팝업화면에 표시 
            int nTID = 0;
            int nCount = 0;
            string strMessage = "";

            var sb = new StringBuilder();
            nCount = 0;
            while (nCount > -1)
            {
                nCount = uiGEM.GetTerminalMsg(lMsgId, ref nTID, ref strMessage);
                sb.AppendLine(strMessage);

                // nCount는 Message를 처리하고 난 후 남은 갯 수를 리턴함. 0인 경우 더이상 받아 올 수 없음.
                if (nCount <= 0)
                {
                    break;
                }
            }

            // Showing.
            var dlg = new TerminalMSG();
            dlg.SetText(sb.ToString());
        }

        protected virtual void OnS1F15_OfflineRequest(int msgid)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action<int>(OnS1F15_OfflineRequest), msgid);
            }
            else
            {
                uiGEM?.GoOffline();
            }
        }

        protected virtual void OnS1F17_OnlineRequest(int msgid)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action<int>(OnS1F17_OnlineRequest), msgid);
            }
            else
            {
                uiGEM?.GoOnlineRemote();
            }
        }

        // MESSAGE HANDLER

        private void OnMsgReceived(IntPtr lpParam, int lMsgId)
        {
            //////////////////////////////////////////////////

            short nStream = 0, nFunction = 0, nWbit = 0;
            int nLength = 0;

            uiGEM.GetMsgInfo(lMsgId, ref nStream, ref nFunction, ref nWbit, ref nLength);

            if (IsOffline)
            {
                SxF0(lMsgId);
            }

            switch (nStream)
            {
                case 1:
                    ParseS1(nFunction, lMsgId);
                    break;
                case 2:
                    ParseS2(nFunction, lMsgId);
                    break;
                case 3:
                    ParseS3(nFunction, lMsgId);
                    break;
                case 5:
                    ParseS5(nFunction, lMsgId);
                    break;
                case 6:
                    ParseS6(nFunction, lMsgId);
                    break;
                case 7:
                    ParseS7(nFunction, lMsgId);
                    break;
                case 9:
                    ParseS9(nFunction, lMsgId);
                    break;
                case 10:
                    ParseS10(nFunction, lMsgId);
                    break;
                default:
                    uiGEM.CloseMsg(lMsgId);
                    break;
            }
        }

        protected virtual void ParseS1(short function, int msgid)
        {
            if (function == 15)
            {
                OnS1F15_OfflineRequest(msgid);
            }
            else if (function == 17)
            {
                OnS1F17_OnlineRequest(msgid);
            }
        }

        protected virtual void ParseS2(short function, int msgid)
        {

        }

        protected virtual void ParseS3(short function, int msgid)
        {

        }

        protected virtual void ParseS5(short function, int msgid)
        {

        }

        protected virtual void ParseS6(short function, int msgid)
        {

        }

        protected virtual void ParseS7(short function, int msgid)
        {

        }

        protected virtual void ParseS9(short function, int msgid)
        {

        }

        protected virtual void ParseS10(short function, int msgid)
        {

        }

        protected virtual void SxF0(int id)
        {
            int rid = uiGEM.AbortMsg(id);
            uiGEM.SendMsg(rid);
        }

        // UI EVENTS

        protected virtual void UiRdo_Start_Click(object sender, EventArgs e)
        {
            //GemDialogLogger.Info("[GEM] Start Button Click.");
            BeginProcess();
        }
        protected virtual void UiRdo_Stop_Click(object sender, EventArgs e)
        {
            //GemDialogLogger.Info("[GEM] Stop Button Click.");
            EndProcess();
        }
        protected virtual void UiRdo_Offline_Click(object sender, EventArgs e)
        {
            uiGEM.GoOffline();
            UpdateUI_Offline();
        }
        protected virtual void UiRdo_Local_Click(object sender, EventArgs e)
        {
            uiGEM.GoOnlineLocal();
        }
        protected virtual void UiRdo_Remote_Click(object sender, EventArgs e)
        {
            uiGEM.GoOnlineRemote();
        }
        protected virtual void UiBtn_Close_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }
        protected virtual void UiBtn_Apply_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure?", "Notification", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
                return;

            EndProcess();

            SaveSetting();

            BeginProcess();

            //GemDialogLogger.Info("GEM Cfg Applied");

            OnApplied(PassiveMode, IP, Port);
        }
        protected virtual void UiBtn_Send_Click(object sender, EventArgs e)
        {
            // Send Terminal Message.
            if (string.IsNullOrEmpty(TerminalMessage))
            {
                MessageBox.Show("Message is empty. This message can NOT be sent.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            using (new CreateMsg(out id, uiGEM, 10, 1, 1))
            {
                AddA(id, "0");
                AddA(id, TerminalMessage);
            }

            //GemDialogLogger.Info("S10F1 Terminal Request Send.");
        }
        protected virtual void UiRdo_Passive_Click(object sender, EventArgs e)
        {
            if (uiRdo_Passive.Checked)
            {
                uiTbx_IP.Enabled = false;
            }
        }
        protected virtual void UiRdo_Active_Click(object sender, EventArgs e)
        {
            if (uiRdo_Active.Checked)
            {
                uiTbx_IP.Enabled = true;
            }
        }
        protected virtual void uiBtn_Option_Click(object sender, EventArgs e)
        {
            // Show an option dialog. Use overriding
        }
    }
}
