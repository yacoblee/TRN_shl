using HermesLib.Forms;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

using TsmTCP;
using TsmTCP.Standard;

namespace HermesLib
{


    public partial class HermesFwd
    {
        #region Received Message
        public CheckAlive ReceivedCheckAlive { get; set; }
        public ServiceDescription ReceivedServiceDescription { get; set; }
        public Notification ReceivedNotification { get; set; }
        public BoardAvailable ReceivedBoardAvailable { get; set; }
        public RevokeBoardAvailable ReceivedRevokeBoardAvailable { get; set; }
        public TransportFinished ReceivedTransportFinished { get; set; }
        public BoardForecast ReceivedBoardForecast { get; set; }
        public SendBoardInfo ReceivedSendBoardInfo { get; set; }
        public Command ReceivedCommand { get; set; }
        #endregion

        private NLogger6 _log;
        private NLogger6 _errorLog;
        private ActiveSocket_1vs1 _socket;
        protected System.Timers.Timer _checkAliveSendTimer;
        protected System.Timers.Timer _checkAliveTimeout;

        private object _checkAliveSendTimerLocker = new object();
        private object _checkAliveTimeoutLocker = new object();

        private HermesFwdConfigurationForm uiDlgConfiguration;
        protected FwdConfiguration _cfg;


        public IRF RF;
        public string CfgFilePath { get; set; } = @"Settings\HermesFwd.ini";
        public string LogFilePath => _log.GetLogFilePath();

        private bool IsCheckAliveSent = false;
        private bool IsBoardAvailable = false;
        private int laneId = 0;

        public bool IsTransporting { get; set; }
        public bool IsEstablished { get; set; }

        public bool IsJobChanging { get; set; }

        public bool IsBwdMachineReady { get; set; }

        //-------------------------------------------------------------------------

        public bool IsConnected { get; set; }
        public event TEvent<bool> ConnectedChanged;
        protected virtual void OnConnectedChanged(bool connected)
        {
            if (IsConnected != connected)
            {
                IsConnected = connected;
                ConnectedChanged?.Invoke(this, connected);
            }
        }

        public bool IsMachineReady { get; set; }
        public event TEvent<bool> MachineReadyChanged;
        protected virtual void OnMachineReadyChanged(bool machineReady)
        {
            if (IsMachineReady != machineReady)
            {
                IsMachineReady = machineReady;
                _log.Info($"IsMachineReady = {IsMachineReady}");
                MachineReadyChanged?.Invoke(this, machineReady);
            }
        }

        public event TEvent<BoardAvailable> SendBoardAvailableToBwd;
        protected virtual void OnSendBoardAvailableToBwd(BoardAvailable msg)
        {
            SendBoardAvailableToBwd?.Invoke(this, msg);
        }

        public HermesFwd(IRF rf, int laneId, string cfgFilePath = @"Settings\HermesFwd.ini")
        {
            this.laneId = laneId;
            //LogName = logName;
            var idx = laneId - 1;
            _log = Logs.Get.HermesFwds[idx];//new NLogger6("Logs\\Hermes", LogName);
            _errorLog = Logs.Get.HermesFwdErrors[idx]; //new NLogger6("Logs\\Hermes", LogName + "_Error");
            _log.Info("[CREATE]");

            CfgFilePath = cfgFilePath;

            RF = rf;
            RF.StandbyChanged += RF_StandbyChanged;
            RF.JobFileChangedByComm += RF_JobFileAutoChangingCompleted;
            RF.RunModeChanged += RF_RunModeChanged;

            LoadConfiguration();
        }

        private void RF_RunModeChanged(object s, REFLOW_MODE changedMode)
        {
            _log.Info($"Changed Mode : {changedMode}");
        }

        public void Dispose()
        {
            _log.Info("[DISPOSE]");
            var noti = SendNotification(NotificationCodes.MachineShutdown, Severity.Info, null);
            ShowNotificationForm(noti);

            StopSocket();

            SaveConfiguration();

            RF.StandbyChanged -= RF_StandbyChanged;
            RF.JobFileChangedByComm -= RF_JobFileAutoChangingCompleted;
            RF.RunModeChanged -= RF_RunModeChanged;

            _log.Dispose();
            _log = null;

            _errorLog.Dispose();
            _errorLog = null;

            TEVENT.Unsubscribe(ref CheckAliveReceived);
            TEVENT.Unsubscribe(ref ServiceDescriptionReceived);
            TEVENT.Unsubscribe(ref NotificationReceived);
            TEVENT.Unsubscribe(ref BoardAvailableReceived);
            TEVENT.Unsubscribe(ref RevokeBoardAvailableReceived);
            TEVENT.Unsubscribe(ref TransportFinishedReceived);
            TEVENT.Unsubscribe(ref BoardForecastReceived);
            TEVENT.Unsubscribe(ref SendBoardInfoReceived);
            TEVENT.Unsubscribe(ref CommandReceived);

            TEVENT.Unsubscribe(ref ConnectedChanged);
            TEVENT.Unsubscribe(ref MachineReadyChanged);
            TEVENT.Unsubscribe(ref SendBoardAvailableToBwd);
        }

        public void Start()
        {
            StartSocket();
        }
        public void Stop()
        {
            StopSocket();
        }

        //-------------------------------------------------------------------------

        private void RF_StandbyChanged(object s, bool standby)
        {
            _log.Info($"Reflow standby changed : {standby}");

            if (standby)
            {
                StartTransportSequence();
            }
            else
            {
                StopTransportSequence();
            }
        }

        private void RF_JobFileAutoChangingCompleted(object s, string jobName)
        {
            _log?.Info("[END] Job Change. Not yet standby.");
            // 230915, Job Change 후 PLC와 동기화 지연에 의해 Standby가 안풀리면서 StartTransportSequence가 시작되었고, 제품이 파손되어 삭제한다.
            //if (RF.Pv.Standby)
            //{
            //    StartTransportSequence();
            //}
            
        }

        //-------------------------------------------------------------------------
        private void CheckAliveSendTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (_cfg.FeatureCheckAliveResponse)
            {
                SendCheckAlive();
                IsCheckAliveSent = true;

                lock (_checkAliveTimeoutLocker)
                {
                    _checkAliveTimeout?.Stop();
                    _checkAliveTimeout?.Start();
                }
            }
            else
            {
                lock (_checkAliveTimeoutLocker)
                {
                    _checkAliveTimeout?.Stop();
                }
            }
        }
        private void CheckAliveTimeout_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!_cfg.FeatureCheckAliveResponse)
                return;

            _log.Info("[CHECK ALIVE TIMEOUT]");

            StopSocket();
            StartSocket();
        }

        //-------------------------------------------------------------------------

        public void ChangeBwdMachineReady(bool machineReady)
        {
            if (IsBwdMachineReady != machineReady)
            {
                IsBwdMachineReady = machineReady;

                if (IsBwdMachineReady && RF.Pv.IsReflowStandby)
                {
                    StartTransportSequence();
                }
                else
                {
                    StopTransportSequence();
                }
            }
        }

        protected void PostCheckAliveReceived(CheckAlive data)
        {
            if (IsCheckAliveSent)
            {
                IsCheckAliveSent = false;
            }
            else
            {
                if (_cfg.FeatureCheckAliveResponse)
                {
                    SendCheckAlive();
                }
            }
        }
        protected void PostServiceDescriptionReceived(ServiceDescription data)
        {
            if (RF.Pv.IsReflowStandby)
            {
                StartTransportSequence();
            }
        }
        protected virtual void PostNotificationReceived(Notification data)
        {
            ShowNotificationForm(data);
        }

        private void ShowNotificationForm(Notification data)
        {
            if (RF.MainForm.InvokeRequired)
            {
                RF.MainForm.Invoke(new Action(() => ShowNotificationForm(data)));
                return;
            }
            if (data == null)
                return;
            var dlg = new NotificationForm()
            {
                TimeStamp = data.Timestamp.ToString(),
                NotificationCode = data.NotificationCode.GetEnumStringValue(),
                Severity = data.Severity.GetEnumStringValue(),
                Description = data.Description,
            };
            dlg.FormClosed += delegate
            {
                RF.WriteD1246_00_Buzzer(false);
            };
            dlg.Show(RF.MainForm);
            RF.WriteD1246_00_Buzzer(true);
        }

        protected virtual void PostBoardAvailableReceived(BoardAvailable data)
        {
            IsBoardAvailable = true;
            RF.SetLatestBoardInfo(_cfg.LaneId - 1, data);
            _log.Info($"[SAVE] BA info [{data.BoardId} | {data.WorkOrderId}]");

            if (data.WorkOrderId == RF.Pv.JobNameNoExt)
            {
                _log.Info($"Work order id is same. [{data.WorkOrderId}]");
                if (RF.Pv.IsReflowStandby)
                {
                    StartTransportSequence();
                }
                else
                {
                    StopTransportSequence();
                }
            }
            else
            {
                _log.Info($"Work order ID is difference. [{data.WorkOrderId} ≠ {RF.Pv.JobNameNoExt}]");
                StopTransportSequence();
                StartJobChange(data.WorkOrderId);
            }
        }
        private void StartTransportSequence()
        {
            _log?.Info($"[Start] Transport Sequence. \n" +
                $"IsBwdMachineReady = {IsBwdMachineReady}, \n" +
                $"IsMachineReady = {IsMachineReady}, \n" +
                $"IsTransporting = {IsTransporting}, \n" +
                $"RF.Pv.IsAutoRun = {RF.Pv.IsAutoRun} \n" +
                $"IsBoardAvailable = {IsBoardAvailable}\n" +
                $"IsStartTransportWaiting = {IsStartTransportWaiting}");

            if (RF.Pv.IsAutoRun && RF.Pv.IsReflowStandby && IsBwdMachineReady && !IsMachineReady && !IsTransporting)
            {
                SendMachineReady();
                OnMachineReadyChanged(true);
            }
            if (RF.Pv.IsAutoRun && RF.Pv.IsReflowStandby && IsBwdMachineReady && IsMachineReady && IsBoardAvailable && !IsTransporting && !IsStartTransportWaiting)
            {
                IsTransporting = true;
                SendStartTransport();
                if (IsJobChanging)
                {
                    IsJobChanging = false;
                    OnSendBoardAvailableToBwd(ReceivedBoardAvailable);
                }
            }
        }
        private void StopTransportSequence()
        {
            _log?.Info("[Stop] Transport Sequence.");

            StopTimerStartTransportWaiting();

            // 투입 전
            if (IsMachineReady && !IsTransporting)
            {
                SendRevokeMachineReady();
                OnMachineReadyChanged(false);
            }
            // 투입 중
            if (IsTransporting)
            {
                IsTransporting = false;
                SendStopTransport(null, TransferStates.Incomplete);
                OnMachineReadyChanged(false);
                IsBoardAvailable = false;
                StartTimerStartTransportWaiting();
            }
        }
        private void StartJobChange(string jobName)
        {
            if (RF.IsJobFileExists(jobName))
            {
                _log?.Info($"[START] Job Change. [{jobName}]");
                IsJobChanging = true;
                RF.ChangeReflowMode(REFLOW_MODE.MANUAL);
                RF.ChangeJob(jobName);
            }
            else
            {
                _log?.Info($"[ERROR] Job Change. The job fie does not exist. [{jobName}]");
                var noti = SendNotification(NotificationCodes.BoardForecastError, Severity.Error, "The job file does not exist.");
                ShowNotificationForm(noti);
                // 예외처리 필요.
                IsBoardAvailable = false;
            }
        }
        protected virtual void PostRevokeBoardAvailableReceived(RevokeBoardAvailable data)
        {
            IsBoardAvailable = false;

            StopTimerStartTransportWaiting();

            if (RF.Pv.IsReflowStandby)
            {
                StartTransportSequence();
            }
        }
        protected virtual void PostTransportFinishedReceived(TransportFinished data)
        {
            switch (data.TransferState)
            {
                case TransferStates.NotStarted:
                    if (IsTransporting)
                    {
                        IsTransporting = false;
                        SendStopTransport(data.BoardId, TransferStates.NotStarted);
                        OnMachineReadyChanged(false);
                        IsBoardAvailable = false;
                        StartTimerStartTransportWaiting();
                    }
                    if (RF.Pv.IsReflowStandby)
                    {
                        StartTransportSequence();
                    }
                    break;

                case TransferStates.Incomplete:
                    if (IsTransporting)
                    {
                        IsTransporting = false;
                        SendStopTransport(data.BoardId, TransferStates.Incomplete);
                        OnMachineReadyChanged(false);
                        IsBoardAvailable = false;
                        StartTimerStartTransportWaiting();
                    }
                    if (RF.Pv.IsReflowStandby)
                    {
                        StartTransportSequence();
                    }
                    break;

                case TransferStates.Complete:
                    if (IsTransporting)
                    {
                        IsTransporting = false;
                        OnMachineReadyChanged(false);
                        IsBoardAvailable = false;
                        SendStopTransport(data.BoardId, TransferStates.Complete);
                        StartTimerStartTransportWaiting();
                    }
                    if (RF.Pv.IsReflowStandby)
                    {
                        StartTransportSequence();
                    }
                    break;
            }
        }
        protected virtual void PostSendBoardInfoReceived(SendBoardInfo data)
        {

        }
        protected virtual void PostCommandReceived(Command data)
        {
            switch (data.CommandNo)
            {
                case (int)CMD.CommandUndefined:
                    break;

                case (int)CMD.RequestPause:
                    // 앞 장비의 커버가 열려서 수신됨.
                    SendCommand((int)CMD.ConfirmPause);
                    break;

                case (int)CMD.ConfirmPause:
                    // 여기서 커버를 열어야 하는데 자동으로 열 수 없으니 그냥 마무리 한다.(이미 열렸다)
                    break;

                case (int)CMD.ResumeOperation:
                    // 앞 장비의 커버가 닫혀서 수신됨.
                    break;

                default:
                    break;
            }
        }
        protected virtual void PostBoardForecastReceived(BoardForecast data)
        {
            if (data.ForecastId != null)
            {
                var jobName = data.WorkOrderId;
                if (RF.IsJobFileExists(jobName))
                {
                    RF.ChangeJob(data.WorkOrderId);
                }
                else
                {
                    var noti = SendNotification(NotificationCodes.BoardForecastError, Severity.Error, "The job file does not exist.");
                    ShowNotificationForm(noti);
                }
            }
        }

        //-------------------------------------------------------------------------

        private void LoadConfiguration()
        {
            _log.Info("[LOAD CONFIGURATION]");
            if (System.IO.File.Exists(CfgFilePath))
                JSON.FrJsonFile(out _cfg, CfgFilePath);
            else
                _cfg = new FwdConfiguration();

        }

        private void SaveConfiguration()
        {
            _log.Info("[SAVE CONFIGURATION]");
            if (_cfg != null)
            {
                JSON.ToJsonFile(_cfg, CfgFilePath);
            }
        }

        public void ShowConfigurationDialog()
        {
            if (uiDlgConfiguration == null || uiDlgConfiguration.IsDisposed)
            {
                uiDlgConfiguration = new HermesFwdConfigurationForm(_cfg);
            }
            if (uiDlgConfiguration.ShowDialog() == DialogResult.OK)
            {
                _log.Info("[APPLY CONFIGURATION SETTINGS]");
                StopSocket();
                SaveConfiguration();
                StartSocket();
            }
        }


        // SMEMA Delay

        public bool IsStartTransportWaiting { get; set; }

        private System.Timers.Timer TimerStartTransportWaiting;

        private void StartTimerStartTransportWaiting()
        {
            IsStartTransportWaiting = true;

            if (TimerStartTransportWaiting == null)
            {
                TimerStartTransportWaiting = new System.Timers.Timer();
                TimerStartTransportWaiting.AutoReset = false;
                TimerStartTransportWaiting.Elapsed += TimerStartTransportWaiting_Elapsed;
            }
            TimerStartTransportWaiting.Stop();
            TimerStartTransportWaiting.Interval = (double)RF.Pv.D260SmemaInterval * 1000d;
            TimerStartTransportWaiting.Start();
        }

        private void StopTimerStartTransportWaiting()
        {
            IsStartTransportWaiting = false;

            if (TimerStartTransportWaiting != null)
            {
                TimerStartTransportWaiting.Stop();
                TimerStartTransportWaiting.Elapsed -= TimerStartTransportWaiting_Elapsed;
                TimerStartTransportWaiting.Dispose();
                TimerStartTransportWaiting = null;
            }
        }

        private void TimerStartTransportWaiting_Elapsed(object s, System.Timers.ElapsedEventArgs e)
        {
            IsStartTransportWaiting = false;

            if (RF.Pv.IsAutoRun && IsMachineReady && IsBoardAvailable && !IsTransporting && !IsStartTransportWaiting)
            {
                IsTransporting = true;
                SendStartTransport();
                if (IsJobChanging)
                {
                    IsJobChanging = false;
                    OnSendBoardAvailableToBwd(ReceivedBoardAvailable);
                }
            }
        }

    }
}
