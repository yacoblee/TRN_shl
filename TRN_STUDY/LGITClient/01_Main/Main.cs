using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;

using TsmReference;
using TsmTCP;
using EZGemPlusCS;
using GEM2;
using System.Threading.Tasks;

namespace LgitClient
{
    public partial class Main : Form, IMain
    {
        private enum PAGE { CONFIG, LOT_LIST, CONTROL, LOG }

        private Timer _focusTimer;
        private LotSchedulePage uiLotList;
        private LogViewPage uiLogViewer;
        private ControlPage uiControl;
        private ConfigurationPage uiConfiguration;
        private TerminalMessageDisplayForm _terminalMessageForm;

        public Form This => this;

        public Main()
        {
            Debugs.Get.LgitGm.Info();
            try
            {
                InitializeComponent();

                this.Text = $"LGIT Client  Ver. {Application.ProductVersion}";

                WindowState = LocationCfg.Get.MainViewMaximized;
                Location = LocationCfg.Get.MainViewLocation;
                Size = LocationCfg.Get.MainViewSize;

                // 시작 시 위치 및 크기 조정.
                this.Resize += (s, e) =>
                {
                    uiConfiguration?.ToCenterPosition();
                    uiControl?.ToCenterPosition();
                };

                _focusTimer = new Timer();
                _focusTimer.Interval = 500;
                _focusTimer.Tick += (s, e) =>
                {
                    if (Pv.Get.FocusingControl?.Focused == false)
                    {
                        Pv.Get.FocusingControl?.Focus();
                    }
                };
                _focusTimer.Start();

                InitializePages();

                InitializeLocalSocket();

                InitializeGemSocket();

                StartBCR();
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                Debugs.Get.LgitGm.Info();

                _focusTimer.Stop();

                var dlg = new MsgBox(Text, "종료하시겠습니까?", "예", "아니요");
                var res = dlg.ShowDialog();
                if (res == MsgBoxResult.B2)
                {
                    e.Cancel = true;
                    return;
                }

                base.OnFormClosing(e);

                StopBCR();

                DisposeLocalSocket();

                DisposeGemSocket();

                if (_iBCR != null)
                {
                    LocationCfg.Get.BCRStateViewLocation = _iBCR.StateViewLocation;
                }
                LocationCfg.Get.MainViewMaximized = WindowState;
                LocationCfg.Get.MainViewLocation = Location;
                LocationCfg.Get.MainViewSize = Size;
                LocationCfg.Set();
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void InitializePages()
        {
            Debugs.Get.LgitGm.Info();

            uiConfiguration = new ConfigurationPage(this);
            uiConfiguration.NotifyMessage += AddNotice;
            pnlMain.Controls.Add(uiConfiguration);
            uiConfiguration.ToCenterPosition();

            uiLotList = new LotSchedulePage(this);
            pnlMain.Controls.Add(uiLotList);
            uiLotList.Dock = DockStyle.Fill;

            uiControl = new ControlPage(this);
            uiControl.NotifyMessage += AddNotice;
            pnlMain.Controls.Add(uiControl);
            uiControl.ToCenterPosition();

            uiLogViewer = new LogViewPage(this);
            uiLogViewer.NotifyMessage += AddNotice;
            pnlMain.Controls.Add(uiLogViewer);
            uiLogViewer.Dock = DockStyle.Fill;

            ShowPage(0);
        }

        private void ShowPage(PAGE page)
        {
            Debugs.Get.LgitGm.Info(new { page });

            uiConfiguration.Visible = page == PAGE.CONFIG;
            uiLotList.Visible = page == PAGE.LOT_LIST;
            uiControl.Visible = page == PAGE.CONTROL;
            uiLogViewer.Visible = page == PAGE.LOG;
        }

        private void btnConfig_CheckedChanged(object sender, EventArgs e)
        {
            Debugs.Get.LgitGm.Info();

            ShowPage(PAGE.CONFIG);
        }

        private void btnLotList_Click(object sender, EventArgs e)
        {
            Debugs.Get.LgitGm.Info();

            ShowPage(PAGE.LOT_LIST);
        }

        private void btnControl_CheckedChanged(object sender, EventArgs e)
        {
            Debugs.Get.LgitGm.Info();

            ShowPage(PAGE.CONTROL);
        }

        private void btnLog_CheckedChanged(object sender, EventArgs e)
        {
            Debugs.Get.LgitGm.Info();

            ShowPage(PAGE.LOG);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Debugs.Get.LgitGm.Info();

            Close();
        }

        public void AddNotice(string notice)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AddNotice(notice)));
                return;
            }

            if (!IsHandleCreated)
                return;

            Debugs.Get.LgitGm.Info(new { notice });
            var log = $"{DateTime.Now:HH:mm:ss}\t{notice}\r\n";
            uiNotice.AppendText(log);
        }

        // 미사용
        private void ResetNotice()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ResetNotice));
                return;
            }

            if (!IsHandleCreated)
                return;

            Debugs.Get.LgitGm.Info();
            uiNotice.ResetText();
        }

        // 리플로우의 상태가 변경될 때 호출 된다. 자동운전, 수동운전 등.
        public void ChangeProcessState(ProcessState processState)
        {
            Debugs.Get.LgitGm.Info(new { processState });
            // 현재 상태와 다르면,
            if (Pv.Get.CurrentProcessState != processState)
            {
                Pv.Get.PreviousProcessState = Pv.Get.CurrentProcessState;
                Pv.Get.CurrentProcessState = processState;

                // 이벤트를 보고한다.
                _gemSocket.Send_ProcessStateChangedReport();

                //// Lot 첫 시작인가?
                //if (Pv.Get.CurrentProcessState == ProcessState.EXECUTING && Pv.Get.StartInProgressFlag == true)
                //{
                //    Debugs.Get.LgitGm?.Info($"Pv.Get.CurrentProcessState == ProcessState.EXECUTING && Pv.Get.StartInProgressFlag == true");
                //    StartLotProcessStarted();
                //    Pv.Get.StartInProgressFlag = false;
                //    Debugs.Get.LgitGm?.Info($"Pv.Get.StartInProgressFlag = false");
                //}

                // 화면을 갱신한다.
                UpdateUi_ProcessState(processState);

                // 로그 추가한다.
                AddNotice($"Precess State가 변경됐습니다. [{Pv.Get.PreviousProcessState}] => [{Pv.Get.CurrentProcessState}]");
            }
        }

        private void CancelLot(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson(false) });
            _gemSocket.Send_LotCanceledReport(info);

            // 프로그램 버퍼에서 삭제.
            LotInfoListSv.Get.LotList.TryRemove(info.LotId);
            LotInfoListSv.Set();

            // 통신 드라이버에서 삭제.
            _gemSocket.SetSvValueCurrentLotListAll();

            // UI에서 삭제.
            uiLotList.RemoveLot(info.LotId);

            AddNotice($"Canceled Lot : LotId = {info.LotId}");
        }

        private void PauseLot(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson(false) });
            // 리플로우를 수동 운전으로 변경하여, 제품 투입을 차단한다.
            ChangeReflowPause();
            AddNotice("리플로우를 [수동 운전]으로 변경합니다. 스메마가 꺼집니다.");

            // SVID를 갱신하고, 이벤트를 보고 한다.
            _gemSocket.Send_LotPausedReport(info);

            LotInfoListSv.Get.LotList.TrySet(info.LotId, info);
            LotInfoListSv.Set();

            uiLotList.ChangePause(info.LotId);

            // 장비 상태를 변경한다.
            //ChangeProcessState(ProcessState.PAUSED); //메뉴얼로 변경되면 이벤트 발생한다.

            AddNotice($"Pause Lot : LotId = {info.LotId}");
        }

        private void AbortLot(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson(false) });
            ChangeReflowAbort();
            AddNotice("리플로우를 [수동 운전]으로 변경합니다. 스메마가 꺼집니다.");

            // Lot Abort 이벤트를 보고한다.
            _gemSocket.Send_LotAbortedReport(info);

            LotInfoListSv.Get.LotList.TrySet(info.LotId, info);
            LotInfoListSv.Set();

            uiLotList.ChangeAbort(info.LotId);

            //// 공정 상태를 변경한다.
            //ChangeProcessState(ProcessState.IDLE);

            AddNotice($"Aborted Lot : LotId = {info.LotId}");
        }

        private void DeleteLot(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson(false) });
            _gemSocket.Send_LotDeletedReport(info);

            LotInfoListSv.Get.LotList.TryRemove(info.LotId);
            LotInfoListSv.Set();

            _gemSocket.SetSvValueCurrentLotListAll();

            uiLotList.RemoveLot(info.LotId);
            AddNotice($"Deleted Lot : LotId = {info.LotId}");
        }

        private void ChangeLotPq(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson(false) });
            _gemSocket.SetSvValueCurrentLotListAll();

            _gemSocket.Send_LotPQChangedReport(info);

            LotInfoListSv.Get.LotList.TrySet(info.LotId, info);
            LotInfoListSv.Set();

            uiLotList.ChangePq(info.LotId, info.TotalQty, info.ProcessingQty);
            AddNotice($"Changed PQ : LotId = {info.LotId},  TQ = {info.TotalQty}, PQ = {info.ProcessingQty}");

            // 260730 jdh
            if (Cfg.Get.IsFsConnection)
            {
                if (Pv.Get.CurrentLotInfo != null && info.ProcessingQty == this.OutCount)
                {
                    AddNotice($"End Lot Process Start");
                    EndLotProcess();
                }
            }
        }

        public void ReactAck_S2F49_PPSelect(LotInfo lotInfo, string userConfirm)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = lotInfo.ToJson(false), userConfirm });
            if (userConfirm == "1")
            {
                var dlg = new UserConfirmForm(lotInfo, "", "NG", "OK");
                dlg.ShowDialog();
                if (dlg.DialogResult == DialogResult.OK)
                {
                    // NG
                    lotInfo.UserLotConfirmedResult = 0;
                    _gemSocket.Send_LotConfirmedReport(lotInfo);

                    StartLotCancelByHost(lotInfo);
                }
                else
                {
                    // OK
                    lotInfo.UserLotConfirmedResult = 1;
                    _gemSocket.Send_LotConfirmedReport(lotInfo);
                    _gemSocket.Send_PPSelectedReport(lotInfo);
                }
            }
            else
            {
                lotInfo.UserLotConfirmedResult = 1;
                _gemSocket.Send_LotConfirmedReport(lotInfo);
                _gemSocket.Send_PPSelectedReport(lotInfo);
            }
        }

        public void ReactNack(LotInfo lotInfo, string nackReasonText)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = lotInfo.ToJson(false), nackReasonText });
            var dlg = new UserConfirmForm(lotInfo, nackReasonText, "Retry", "Cancel");
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                // Retry
                StartLotIdReading();
            }
            else
            {
                // Cancel
                StartLotCancelByHost(lotInfo);
            }
        }

        public void StartLotIdReading()
        {
            Debugs.Get.LgitGm.Info();
            var dlg = new LotIDReadingForm(this);
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                var info = new LotInfo()
                {
                    LotId = dlg.LotId,
                    LotRunningType = dlg.LotRunningType,
                    RecipeId = dlg.RecipeId,
                    ProcessingQty = dlg.PQ,
                    StartFlag = (byte)Pv.Get.LatestControlState,//_gemSocket.GetSvValue(Svid.CurrentControlState).ToByte(),
                };

                _gemSocket.Send_LoadedLotDataReport(info);
            }
        }

        public void StartLotProcess(LotInfo lotInfo)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = lotInfo.ToJson(false) });
            try
            {
                if (lotInfo == null)
                    return;

                if (Pv.Get.CurrentLotInfo == null)
                {
                    Pv.Get.StartInProgressFlag = true;
                    Debugs.Get.LgitGm?.Info(new { Pv.Get.StartInProgressFlag });

                    Pv.Get.CurrentLotInfo = lotInfo;
                    Debugs.Get.LgitGm?.Info(new { CurrentLotInfo = lotInfo.ToJson() });

                    LotInfoListSv.Get.LotList.TrySet(lotInfo.LotId, lotInfo);
                    LotInfoListSv.Set();

                    uiLotList.UpdateLotList();
                    uiLotList.ChangeWait(lotInfo.LotId);

                    _gemSocket.SetSvValueCurrentLotListAll();

                    _LoadedBcdQueue.Clear();

                    if (Pv.Get.GetJobNameList().Contains(lotInfo.RecipeId))
                    {
                        _LocalSocket.ChangeRecipe(lotInfo.RecipeId);
                        Debugs.Get.LgitGm.Info(new { lotInfo.RecipeId });
                        AddNotice($"리플로우의 레시피를 [{lotInfo.RecipeId}]로 변경합니다.");
                    }
                }
                else
                {
                    // 260730 jdh
                    if (Cfg.Get.IsFsConnection)
                    {
                        Pv.Get.StartInProgressFlag = true;
                        Debugs.Get.LgitGm?.Info(new { Pv.Get.StartInProgressFlag });

                        Debugs.Get.LgitGm?.Info(new { CurrentLotInfo = lotInfo.ToJson() });
                    }

                    LotInfoListSv.Get.LotList.TrySet(lotInfo.LotId, lotInfo);
                    LotInfoListSv.Set();

                    uiLotList.UpdateLotList();
                    uiLotList.ChangeWait(lotInfo.LotId);

                    _gemSocket.SetSvValueCurrentLotListAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\r\n{ex.StackTrace}");
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        // 260730 jdh
        public int OutCount { get; set; } = 0;

        public void EndLotProcess()
        {
            Debugs.Get.LgitGm.Info();
            try
            {
                var lotInfo = Pv.Get.CurrentLotInfo;

                lotInfo.LotState = LotState.Completed;
                lotInfo.EndTime = DateTime.Now;

                _gemSocket.Send_LotProcessCompletedReport(lotInfo);

                // 260723 jdh 주석처리
                //if (false)
                //{
                //    _gemSocket.Send_LotActualProcessingDataReport(lotInfo);
                //}

                LotInfoListSv.Get.LotList.TryRemove(lotInfo.LotId);
                LotInfoListSv.Set();

                _gemSocket.SetSvValueCurrentLotListAll();

                //uiLotList.RemoveLot(id);
                uiLotList.UpdateLotList();

                _LoadedBcdQueue?.Clear();
                Pv.Get.CurrentLotInfo = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\r\n{ex.StackTrace}");
                Debugs.Get.LgitGm?.Error(ex);
            }
        }

        public void ChangeReflowResume()
        {
            Debugs.Get.LgitGm.Info();
            _LocalSocket?.ChangeMode(REFLOW_MODE.AUTO);
        }

        public void ChangeReflowPause()
        {
            Debugs.Get.LgitGm.Info();
            _LocalSocket?.ChangeMode(REFLOW_MODE.MANUAL);
        }

        public void ChangeReflowAbort()
        {
            Debugs.Get.LgitGm.Info();
            _LocalSocket?.ChangeMode(REFLOW_MODE.MANUAL);
        }

        public void ChangeReflowRecipe(string jobName)
        {
            Debugs.Get.LgitGmLocal.Info(new { jobName });
            _LocalSocket.ChangeRecipe(jobName);
        }

        public void RestartGemSocket()
        {
            Debugs.Get.LgitGm.Info();
            DisposeGemSocket();

            Task.Delay(9000);

            InitializeGemSocket();
        }

        public void SetSvValue(SvidPs svid, string value)
        {
            Debugs.Get.LgitGm.Info(new { svid, value });
            _gemSocket.SetSvValue(svid, value);
        }

        public void SetSvValue(SvidFs svid, string value)
        {
            Debugs.Get.LgitGm.Info(new { svid, value });
            _gemSocket.SetSvValue(svid, value);
        }

        // s6 f11, s2 f17, s7 f25
        public void ShowT3TimeoutForm(int s, int f, int ceid, int sysByte, int msgId)
        {
            Debugs.Get.LgitGm.Info(new { s, f, ceid, sysByte, msgId });

            var title = $"T3TimeOut - S{s}F{f}";

            var msg = ceid != 0 ? $"CEID : {ceid}\r\n" : "";
            msg += $"SYS : {sysByte}\r\n";
            msg += $"Msg : {msgId}";

            var dlg = new MsgBox(title, msg, "Close", "Retry");
            var res = dlg.ShowDialog();
            if (res == MsgBoxResult.B1)
            {
                // Close
                _gemSocket?.CloseMsg(msgId);
                Debugs.Get.LgitGm.Info(new { s, f, sysByte, ceid = (Ceid)ceid });
            }
            else
            {
                // Retry
                _gemSocket?.SendMsgEx(msgId, ceid);
                Debugs.Get.LgitGm.Info(new { s, f, sysByte, ceid = (Ceid)ceid });
            }
        }

        public void UpdateUi_EquipmentOperationMode(EquipmentOperationMode eom)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<EquipmentOperationMode>(UpdateUi_EquipmentOperationMode), eom);
                return;
            }
            Debugs.Get.LgitGm.Info(new { EquipmentOperationMode = eom });
            switch (eom)
            {
                case EquipmentOperationMode.Undefined:
                    sttEquipmentOpreationMode.ChangeState(false, "UNDEFINED");
                    break;

                case EquipmentOperationMode.FullAutoMode:
                    sttEquipmentOpreationMode.ChangeState(true, "FULL AUTO MODE");
                    break;

                case EquipmentOperationMode.SemiAutoMode:
                    sttEquipmentOpreationMode.ChangeState(true, "SEMI AUTO MODE");
                    break;

                case EquipmentOperationMode.DryRunningMode:
                    sttEquipmentOpreationMode.ChangeState(true, "DRY RUNNING MODE");
                    break;

                case EquipmentOperationMode.BypassMode:
                    sttEquipmentOpreationMode.ChangeState(true, "BYPASS MODE");
                    break;

                case EquipmentOperationMode.PrototypeMode:
                    sttEquipmentOpreationMode.ChangeState(true, "PROTO TYPE MODE");
                    break;

                case EquipmentOperationMode.ManualMode:
                    sttEquipmentOpreationMode.ChangeState(true, "MANUAL MODE");
                    break;
            }
        }

        public void UpdateUi_ProcessState(ProcessState ps)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<ProcessState>(UpdateUi_ProcessState), ps);
                return;
            }

            Debugs.Get.LgitGm.Info(new { ps });
            if (ps == ProcessState.INIT)
            {
                sttProcessState.ChangeState(false, ps.ToString());
            }
            else
            {
                sttProcessState.ChangeState(true, ps.ToString());
            }
        }

        // Restart reflow link 
        private void uiReflowLink_DoubleClick(object sender, EventArgs e)
        {
            Debugs.Get.LgitGm.Info();
            DisposeLocalSocket();
            Task.Delay(1000);
            InitializeLocalSocket();
        }

        // 260730

    }
}
