using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;
using TSMClientForSEG._4_Language;

namespace TSMClientForSEG
{
    public partial class Main : Form
    {
        //public static NLogger5 Logger = new NLogger5("SEGClient");
        private MESProtocol _mesSocket;
        private MMIEventReceiver _mmiSocket;
        private MMIProtocol2 _mmiSocket2;
        private Preference _page1;
        private ManualOperation _page2;
        private LogVeiw _page3;

        public Main()
        {
            Debugs.Get.SegClient?.Info("[START]");

            InitializeComponent();

            Text = $"TSM - 삼성전자 광주";

            Langs.Culture = EX.GetCulture(1);

            InitializeMESSocket();

            InitializeMMISocket();

            InitializePage1();

            InitializePage2();

            InitializePage3();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            WriteNotice("시작되었습니다.");

            _mmiSocket?.Start();
            _mmiSocket2?.Start();
            _mesSocket?.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            var dlg = new MsgBox2("TSM", Langs.WouldYouLikeToExit, Langs.yes, Langs.no);
            var result = dlg.ShowDialog2(this);
            if (result == Langs.no)
            {
                e.Cancel = true;
                return;
            }

            base.OnFormClosing(e);

            if (_mesSocket != null)
            {
                _mesSocket.Dispose();
                _mesSocket = null;
            }

            if (_mmiSocket != null)
            {
                _mmiSocket.Dispose();
                _mmiSocket = null;
            }

            if (_mmiSocket2 != null)
            {
                _mmiSocket2.Dispose();
                _mmiSocket2 = null;
            }

            Debugs.Get.SegClient?.Info("[END]");
        }

        #region page 1
        private void InitializePage1()
        {
            _page1 = new Preference();
            _page1.SettingsSaved += Page1_SettingsSaved;
            tabPage1.Controls.Add(_page1);
        }

        private void Page1_SettingsSaved(object s, object e)
        {
            WriteNotice("설정이 저장되었습니다.");
            if (e is bool changed)
            {
                if (_mesSocket != null)
                {
                    _mesSocket.Dispose();
                    InitializeMESSocket();
                    _mesSocket.Start();
                }
            }
        }
        #endregion

        #region page 2
        private void InitializePage2()
        {
            _page2 = new ManualOperation();
            _page2.UnblockSmema += _page2_UnblockSmema;
            tabPage2.Controls.Add(_page2);
        }

        private void _page2_UnblockSmema(object s, int lane)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object, int>(_page2_UnblockSmema), s, lane);
            }
            else
            {
                var result = _mmiSocket2?.SendBlockSmema(lane, false);
                Debugs.Get.SegClient?.Info($"MES.UnblockSmema({lane}, {false})");
                WriteNotice("수동으로 스메마 차단을 해제합니다.");
            }
        }
        #endregion

        #region page 3
        private void InitializePage3()
        {
            _page3 = new LogVeiw();
            _page3.NotifyMessage += Page3_NotifyMessage;
            tabPage3.Controls.Add(_page3);
        }

        private void Page3_NotifyMessage(object s, string message)
        {
            WriteNotice(message);
        }
        #endregion

        #region MMI socket
        private void InitializeMMISocket()
        {
            _mmiSocket = new MMIEventReceiver();
            _mmiSocket.Notice += MMISocket_Notice;
            _mmiSocket.ConnectedChanged += MMISocket_ConnectedChanged;
            _mmiSocket.ThrowException += MMISocket_ThrowException;
            //_mmiSocket.ReplyPcbOutTime += _mmiSocket_ReplyPcbOutTime;
            //_mmiSocket.JobFileAutoChangingCompleted += MMISocket_JobFileAutoChangingCompleted;
            //_mmiSocket.SmemaBlocked += _mmiSocket_SmemaBlocked;
            //_mmiSocket.PcbExistsChanged += MMISocket_PcbExistsChanged;
            //_mmiSocket.RecipeChanged += MMISocket_RecipeChanged;
            //_mmiSocket.RecipeListChanged += MMISocket_RecipeListChanged;
            //_mmiSocket.StandbyChanged += MMISocket_StandbyChanged;
            //_mmiSocket.AlarmStateChanged += MMISocket_AlarmedChanged;
            //_mmiSocket.LampStateChanged += MMISocket_LampStateChanged;

            _mmiSocket2 = new MMIProtocol2();
            _mmiSocket2.Notice += MMISocket_Notice;
            _mmiSocket2.ConnectedChanged += MMISocket_ConnectedChanged;
            _mmiSocket2.ThrowException += MMISocket_ThrowException;
            _mmiSocket2.ReplyPcbOutTime += _mmiSocket_ReplyPcbOutTime;
        }

        private void _mmiSocket_ReplyPcbOutTime(object s, object remainingTimes)
        {
            try
            {
                var lane = PV.Get.MWaitParams[1] == "T" ? 0 :
                           PV.Get.MWaitParams[1] == "F" ? 1 :
                           2; // R
                _mesSocket.SendMWait(PV.Get.MWaitParams[0], PV.Get.MWaitParams[1], PV.Get.GetMWaitResult(lane), PV.Get.GetMWaitTime(lane));
            }
            catch (Exception ex)
            {
                Debugs.Get.SegClient?.Error(ex);
            }
        }

        //private void _mmiSocket_SmemaBlocked(object s, int lane, bool blocked)
        //{

        //}

        private void MMISocket_ThrowException(object s, Exception ex)
        {
            Debugs.Get.SegClient?.Error(ex);
        }

        //private void MMISocket_JobFileAutoChangingCompleted(object s, object e1)
        //{
        //    if (e1 is string recipeName)
        //    {
        //        PV.Get.RecipeName = System.IO.Path.GetFileNameWithoutExtension(recipeName);
        //        PV.Get.RecipeChangeInProgress = false;
        //        Logger?.Info($"MMI.RecipeName = {PV.Get.RecipeName}");
        //        Logger?.Info($"MMI.RecipeChangeInProgress = {PV.Get.RecipeChangeInProgress}");
        //    }
        //}

        private void MMISocket_Notice(object s, object e)
        {
            if (e is string notice)
            {
                Debugs.Get.SegClient?.Info($"[Local] {notice}");
            }
        }

        private void MMISocket_ConnectedChanged(object s, bool connected)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new TEvent<bool>(MMISocket_ConnectedChanged), s, connected);
            }
            else
            {
                lblLocalConnectionDisplay.BackColor = connected ? Color.ForestGreen : Color.DimGray;
                Debugs.Get.SegClient?.Info($"MMI connected = {connected}");
            }
        }

        //private void MMISocket_StandbyChanged(object s, bool e)
        //{
        //    PV.Get.ReflowStandby = e;
        //    Logger?.Info($"MMI.ReflowStandby = {PV.Get.ReflowStandby}");
        //}

        //private void MMISocket_PcbExistsChanged(object s, bool e)
        //{
        //    PV.Get.PcbExists = e;
        //    _logger?.Info($"MMI.PcbExists = {PV.Get.PcbExists}");
        //}

        //private void MMISocket_RecipeListChanged(object s, string[] e)
        //{
        //    PV.Get.RecipeList = e;
        //    Logger?.Info($"MMI.RecipeList = {PV.Get.RecipeList.Join(",")}");
        //}

        //private void MMISocket_RecipeChanged(object s, string e)
        //{
        //    PV.Get.RecipeName = System.IO.Path.GetFileNameWithoutExtension(e);
        //    Logger?.Info($"MMI.RecipeName = {PV.Get.RecipeName}");
        //}

        //private void MMISocket_LampStateChanged(object s, TOWER_LAMP lampState)
        //{
        //    var ryg =
        //        $"{(lampState.HasFlag(TOWER_LAMP.G) ? 1 : 0)}" +
        //        $"{(lampState.HasFlag(TOWER_LAMP.Y) ? 1 : 0)}" +
        //        $"{(lampState.HasFlag(TOWER_LAMP.R) ? 1 : 0)}";

        //    if (PV.Get.LampState != ryg)
        //    {
        //        PV.Get.LampState = ryg;
        //        Logger?.Info($"MMI.LampState = {PV.Get.LampState}");

        //        if (PV.Get.IsAlarmed)
        //        {
        //            _mesSocket?.SendState(PV.Get.LampState, PV.Get.AlarmCode, PV.Get.AlarmMessage);
        //        }
        //        else
        //        {
        //            _mesSocket?.SendState(PV.Get.LampState, "", "");
        //        }
        //    }
        //}

        //private void MMISocket_AlarmedChanged(object s, int index, bool alarmed, string message)
        //{
        //    var code = index.ToString();
        //    if (PV.Get.AlarmCode != code)
        //    {
        //        PV.Get.AlarmCode = code;
        //        Logger?.Info($"MMI.AlarmCode = {PV.Get.AlarmCode}");
        //    }
        //    if (PV.Get.IsAlarmed != alarmed)
        //    {
        //        PV.Get.IsAlarmed = alarmed;
        //        Logger?.Info($"MMI.IsAlarmed = {PV.Get.IsAlarmed}");
        //    }
        //    if (PV.Get.AlarmMessage != message)
        //    {
        //        PV.Get.AlarmMessage = message;
        //        Logger?.Info($"MMI.AlarmMessage = {PV.Get.AlarmMessage}");
        //    }
        //}
        #endregion

        #region MES socket
        private void InitializeMESSocket()
        {
            _mesSocket = new MESProtocol();
            _mesSocket.Notice += MESSocket_Notice;
            _mesSocket.ConnectedChanged += MESSocket_ConnectedChanged;
            _mesSocket.ChangeAutoRun += MESSocket_ChangeAutoRun;
            _mesSocket.ChangeManualRun += _mesSocket_ChangeManualRun;
            _mesSocket.ChangeRecipe += MESSocket_ChangeRecipe;
            _mesSocket.BlockSmema += _mesSocket_BlockSmema;
            _mesSocket.RequestPcbOutTime += _mesSocket_RequestPcbOutTime;
            _mesSocket.TurnOnTowerLamp += _mesSocket_TurnOnTowerLamp;
            _mesSocket.ThrowException += MESSocket_ThrowException;
        }

        private void _mesSocket_TurnOnTowerLamp(object s, bool on)
        {
            _mmiSocket2?.SendTurnOnTowerLamp(on);
            Debugs.Get.SegClient?.Info($"[MES] Turn on tower lamp, {on}");
        }

        private void _mesSocket_RequestPcbOutTime(object s, object e)
        {
            _mmiSocket2?.SendRequestPcbOutTime();
            Debugs.Get.SegClient?.Info($"[MES] SendRequestPcbOutTime()");
        }

        private void _mesSocket_BlockSmema(object s, int lane, bool block)
        {
            var result = _mmiSocket2?.SendBlockSmema(lane, block);
            Debugs.Get.SegClient?.Info($"[MES] Block SMEMA, {lane}, {block}");
        }

        private void _mesSocket_ChangeManualRun(object s, object e1)
        {
            var result = _mmiSocket2?.SendChangeMode(REFLOW_MODE.MANUAL);
            Debugs.Get.SegClient?.Info("[MES] SendChangeManualRun();");
        }

        private void MESSocket_ThrowException(object s, Exception ex)
        {
            Debugs.Get.SegClient?.Error(ex);
        }

        private void MESSocket_Notice(object s, string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new TEvent<string>(MESSocket_Notice), s, message);
            }
            else
            {
                WriteNotice($"[MES] {message}");
                //_page3?.WriteLog(message);
            }
        }

        private void MESSocket_ConnectedChanged(object s, bool connected)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new TEvent<bool>(MESSocket_ConnectedChanged), s, connected);
            }
            else
            {
                lblServerConnected.BackColor = connected ? Color.ForestGreen : Color.DimGray;
                Debugs.Get.SegClient?.Info($"[MES] Connected = {connected}");
            }
        }

        private void MESSocket_ChangeRecipe(object s, string jobName1, string jobName2)
        {
            PV.Get.RecipeChangeInProgress = true;
            Debugs.Get.SegClient?.Info($"MES.RecipeChangeInProgress = {PV.Get.RecipeChangeInProgress}");

            if (!string.IsNullOrEmpty(jobName1))
            {
                PV.Get.NowJobName1 = jobName1;
            }
            if (!string.IsNullOrEmpty(jobName2))
            {
                PV.Get.NowJobName2 = jobName2;
            }
            _mmiSocket2?.SendStartRecipeChange(jobName1, jobName2);
            Debugs.Get.SegClient?.Info($"[MES] SendStartRecipeChange({jobName1}, {jobName2})");
        }

        private void MESSocket_ChangeAutoRun(object s, object e)
        {
            _mmiSocket2?.SendChangeMode(REFLOW_MODE.AUTO);
            Debugs.Get.SegClient?.Info("[MES] SendChangeAutoRun();");
        }
        #endregion

        private void WriteNotice(string notice)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(WriteNotice), notice);
            }
            else
            {
                var splited = rtbNoticeView.Text.SplitLine();
                if (splited?.Length > 10)
                {
                    rtbNoticeView?.ResetText();
                }
                var log = $"{DateTime.Now:HH:mm:ss}\t{notice}";

                if (!string.IsNullOrEmpty(rtbNoticeView.Text))
                {
                    rtbNoticeView?.AppendText("\r\n");
                }
                rtbNoticeView?.AppendText(log);
                rtbNoticeView?.ScrollToCaret();

                Debugs.Get.SegClient?.Info($"[Notice] {log}");

                _page3.WriteLog(log);
            }
        }

        private async void LblMesConnected_DoubleClick(object sender, EventArgs e)
        {
            var result = await MsgBox2.ShowDialogAsync(this, "TSM", Langs.wouldYouLikeToConnectToServerAgain, Langs.yes, Langs.no);
            if (result == Langs.yes)
            {
                _mesSocket.Dispose();
                InitializeMESSocket();
                _mesSocket.Start();

                WriteNotice("MES와 연결이 다시 시작됐습니다.");
            }
        }

        private async void LblMmiConnectionDisplay_DoubleClick(object sender, EventArgs e)
        {
            var result = await MsgBox2.ShowDialogAsync(this, "TSM", Langs.wouldYouLikeToConnectToMMIAgain, Langs.yes, Langs.no);
            if (result == Langs.yes)
            {
                _mmiSocket.Dispose();
                _mmiSocket2.Dispose();

                InitializeMMISocket();

                _mmiSocket.Start();
                _mmiSocket2.Start();

                WriteNotice("MMI와 연결이 다시 시작됐습니다.");
            }
        }
    }
}
