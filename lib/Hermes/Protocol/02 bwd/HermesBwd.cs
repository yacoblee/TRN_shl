using HermesLib.Forms;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

using TsmTCP;
using TsmTCP.Standard;

namespace HermesLib
{
    public partial class HermesBwd
    {
        #region received messages
        private CheckAlive _receivedCheckAlive;

        private ServiceDescription _receivedServiceDescription;

        private Notification _receivedNotification;

        private BoardAvailable _receivedBoardAvailable;
        private RevokeBoardAvailable _receivedRevokeBoardAvailable;

        private MachineReady _receivedMachineReady;
        private RevokeMachineReady _receivedRevokeMachineReady;

        private StartTransport _receivedStartTransport;
        private StopTransport _receivedStopTransport;
        private TransportFinished _receivedTransportFinished;

        private BoardForecast _receivedBoardForecast;

        private QueryBoardInfo _receivedQueryBoardInfo;
        private SendBoardInfo _receivedSendBoardInfo;

        private Command _receivedCommand;
        #endregion

        private NLogger6 _log;
        private NLogger6 _errorLog;


        private PassiveSocket_1vs1 _socket;
        
        private object _checkAliveTimeoutLocker = new object();
        private System.Timers.Timer _checkAliveTimeout;
        
        private object _checkAliveSendTimerLocker = new object();
        private System.Timers.Timer _checkAliveSendTimer;
        

        private BwdConfiguration _cfg;
        private HermesBwdConfigurationForm uiDlgConfiguration;
        private int laneId = 0;


        public string CfgFilePath { get; set; } = @"Settings\HermesBwd.ini";

        public string LogFilePath => _log.GetLogFilePath();

        /// <summary>
        /// Command.RequestPause/Command.ConfirmPause/Command.ResumeOperation
        /// </summary>
        public bool IsStartingTransport { get; set; }

        public IRF RF { get; set; }
        //public string LogName { get; set; } = "HermesBwd";

        public BoardAvailable LastBoardInfo { get; set; }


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

        public bool IsBwdMachineReady { get; set; }
        public event TEvent<bool> BwdMachineReadyChanged;
        protected virtual void OnBwdMachineReadyChanged(bool machineReady)
        {
            if (IsBwdMachineReady != machineReady)
            {
                IsBwdMachineReady = machineReady;
                BwdMachineReadyChanged?.Invoke(this, machineReady);
            }
        }


        public HermesBwd(IRF rf, int laneId, string cfgFilePath = @"Settings\HermesBwd.ini"/*, string logName = "HermesBwd"*/)
        {
            this.laneId = laneId;
            //LogName = logName;
            var idx = laneId - 1;
            _log = Logs.Get.HermesBwds[idx];// new NLogger6("Logs\\Hermes", LogName);
            _errorLog = Logs.Get.HermesBwdErrors[idx];//new NLogger6("Logs\\Hermes", LogName + "_Error");

            CfgFilePath = cfgFilePath;

            RF = rf;
            RF.PcbUnloaded += RF_PcbUnloaded;

            LoadConfiguration();
        }

        public void Dispose()
        {
            SendNotification(NotificationCodes.MachineShutdown, Severity.Info, null);

            SaveConfiguration();

            StopSocket();

            RF.PcbUnloaded -= RF_PcbUnloaded;

            _log.Dispose();
            _log = null;

            _errorLog.Dispose();
            _errorLog = null;

            TEVENT.Unsubscribe(ref CheckAliveReceived);
            TEVENT.Unsubscribe(ref ServiceDescriptionReceived);
            TEVENT.Unsubscribe(ref NotificationReceived);
            TEVENT.Unsubscribe(ref BoardAvailableReceived);
            TEVENT.Unsubscribe(ref RevokeBoardAvailableReceived);
            TEVENT.Unsubscribe(ref MachineReadyReceived);
            TEVENT.Unsubscribe(ref RevokeMachineReadyReceived);
            TEVENT.Unsubscribe(ref StartTransportReceived);
            TEVENT.Unsubscribe(ref StopTransportReceived);
            TEVENT.Unsubscribe(ref TransportFinishedReceived);
            TEVENT.Unsubscribe(ref BoardForecastReceived);
            TEVENT.Unsubscribe(ref QueryBoardInfoReceived);
            TEVENT.Unsubscribe(ref SendBoardInfoReceived);
            TEVENT.Unsubscribe(ref CommandReceived);

            TEVENT.Unsubscribe(ref ConnectedChanged);
            TEVENT.Unsubscribe(ref BwdMachineReadyChanged);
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

        public void ShowConfigurationDialog()
        {
            if (uiDlgConfiguration == null || uiDlgConfiguration.IsDisposed)
            {
                uiDlgConfiguration = new HermesBwdConfigurationForm(_cfg);
            }
            if (uiDlgConfiguration.ShowDialog() == DialogResult.OK)
            {
                StopSocket();
                SaveConfiguration();
                StartSocket();
            }
        }
        private void LoadConfiguration()
        {
            _log.Info("[LOAD CONFIGURATION]");
            if (System.IO.File.Exists(CfgFilePath))
                JSON.FrJsonFile(out _cfg, CfgFilePath);
            else
                _cfg = new BwdConfiguration();

        }
        private void SaveConfiguration()
        {
            _log.Info("[SAVE CONFIGURATION]");
            if (_cfg != null)
            {
                JSON.ToJsonFile(_cfg, CfgFilePath);
            }
        }

        //-------------------------------------------------------------------------

        private void RF_PcbUnloaded(object s, PCBInfo pcb)
        {
            if (pcb?.LaneNo == laneId)
            {
                _log.Info("[UNLOADED]");
                LastBoardInfo = pcb.BoardInfo;
                if (LastBoardInfo != null)
                {
                    SendBoardAvailable();
                }
                else
                {
                    SendBoardAvailable();
                }
                IsStartingTransport = true;
            }
        }

        //-------------------------------------------------------------------------

        private void _checkAliveSendTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (_cfg.FeatureCheckAliveResponse)
            {
                SendCheckAlive();
                lock (_checkAliveTimeoutLocker)
                {
                    _checkAliveTimeout.Stop();
                    _checkAliveTimeout.Start(); 
                }
            }
            else
            {
                lock (_checkAliveTimeoutLocker)
                {
                    _checkAliveTimeout.Stop(); 
                }
            }
        }
        private void _checkAliveTimeout_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!_cfg.FeatureCheckAliveResponse)
                return;

            _log.Info("[CHECK ALIVE TIMEOUT]");
            // CheckAlive 송신 메시지의 응답이 시간 내에 미수신.
            StopSocket();
            StartSocket();
        }

        //-------------------------------------------------------------------------

        protected virtual void PostCheckAliveReceived(CheckAlive data)
        {
            lock (_checkAliveTimeoutLocker)
            {
                _checkAliveTimeout.Stop(); 
            }

            if (_cfg.FeatureCheckAliveResponse)
            {
                SendCheckAlive(); 
            }
        }
        protected virtual void PostServiceDescriptionReceived()
        {
            SendServiceDescription();
        }
        protected virtual void PostNotificationReceived(Notification data)
        {
            if (RF.MainForm.InvokeRequired)
            {
                RF.MainForm.Invoke(new Action(() => PostNotificationReceived(data)));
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
            dlg.Show(RF.MainForm);
        }
        protected virtual void PostMachineReadyReceived(MachineReady data)
        {
            OnBwdMachineReadyChanged(true);
        }
        protected virtual void PostRevokeMachineReadyReceived(RevokeMachineReady data)
        {
            OnBwdMachineReadyChanged(false);
        }
        protected virtual async void PostStartTransportReceived(StartTransport data)
        {
            await Task.Delay(3000);
            SendTransportFinished(data.BoardId, TransferStates.Complete);
            IsStartingTransport = false;
        }
        protected virtual void PostStopTransportReceived(StopTransport data)
        {
            if (IsStartingTransport && data.TransferState == TransferStates.Incomplete)
            {
                SendTransportFinished(data.BoardId, TransferStates.Incomplete);
                IsStartingTransport = false;
            }
        }
        protected virtual void PostQueryBoardInfoReceived(QueryBoardInfo data)
        {
            SendSendBoardInfo();
        }
        protected virtual void PostCommandReceived(Command data)
        {
            switch (data.CommandNo)
            {
                case (int)CMD.CommandUndefined:
                    break;

                case (int)CMD.LockInputConveyor:
                    // 뒷 장비에서 투입 차단을 요청함.
                    break;

                case (int)CMD.UnlockInputConveyor:
                    // 뒷 장비에서 투입 차단 해제를 요청함.
                    break;

                case (int)CMD.RequestPause:
                    // 뒷 장비의 커버가 열려서 멈춤 요청함.
                    SendCommand((int)CMD.ConfirmPause);
                    break;

                case (int)CMD.ConfirmPause:
                    // 여기서 커버를 열어야 하는데 자동으로 열 수 없으니 그냥 마무리 한다.(이미 열렸다)
                    break;

                case (int)CMD.ResumeOperation:
                    // 뒷 장비의 커버가 닫혀서 진행 요청함.
                    break;

                default:
                    break;
            }
        }



    }
}
