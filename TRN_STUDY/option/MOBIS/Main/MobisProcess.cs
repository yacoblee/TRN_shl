using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using System.Threading.Tasks;

namespace MOBIS
{
    public class MobisProcess : IDisposable
    {
        public event TEvent<bool> MESEnabledChanged;
        public event TEvent EnterPCB;
        public event TEvent<string> NotifyAlarm;
        public event TEvent NotifyTimeout;
        public event TEvent<bool> MESLinked;
        public event TEvent<bool> PLCLinked;
        public event TEvent<string> MESLog;
        public event TEvent<string> BarcodeChanged;

        //public static readonly NLogger<MobisProcess> Logger = NLogger<MobisProcess>.GetLogger("MOBIS");
        public bool MESEnabled { get => SV.Get().MESEnabled; }

        private Dialogs.UiForm_LogViewer uiLogViewer = new Dialogs.UiForm_LogViewer();
        private UI.UiForm_Settings uiSettings;
        private MES.MESSocket _MESSocket;
        //private Barcode.PLCReader _PLCReader;
        private Barcode.RS232Port mitsubishReader2;
        //private Barcode.MitsbishReader mitsbishReader;
        private Barcode.PLCReader3 mitsubishReader3;

        private bool _disposed = false;

        // Initialize & Dispose.

        public MobisProcess(string jobName)
        {
            PV.Get().SetMode(PROCESS_MODE.MANUAL, PROCESS_STATE.PM_DOWN);
            PV.Get().SettingFileName = jobName;

            PV.Get().ProcessStateChanged += (s, e) => _MESSocket?.Send(MES.MESSocket.MSG_TYPE.MS);
        }

        public void Initialize()
        {
            InitializeUI();

            InitializePLCReader();

            InitializeMESSocket();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;
            if (disposing)
            {
                DisposeEvents();

                DisposeMESSocket();

                DisposePLCReader();

                DisposeUI();
            }
            _disposed = true;
        }

        private void DisposeEvents()
        {
            TEVENT.Unsubscribe(ref MESEnabledChanged);
            TEVENT.Unsubscribe(ref EnterPCB);
            TEVENT.Unsubscribe(ref NotifyAlarm);
            TEVENT.Unsubscribe(ref NotifyTimeout);
            TEVENT.Unsubscribe(ref MESLinked);
            TEVENT.Unsubscribe(ref PLCLinked);
            TEVENT.Unsubscribe(ref MESLog);
            TEVENT.Unsubscribe(ref BarcodeChanged);
        }


        public void InitializeVariable(float[] heats, float[] cools, int o2ppm, float[] cvss)
        {
            for(int i = 0; i < PV.Get().Heats.Length; i++)
            {
                PV.Get().Heats[i] = heats[i];
            }
            for(int i = 0; i < PV.Get().Cools.Length; i++)
            {
                PV.Get().Cools[i] = cools[i];
            }
            PV.Get().O2PPM = o2ppm;
            PV.Get().CVS_SV = cvss[0];
            PV.Get().CVS_PV = cvss[1];
        }

        // Call from MMI

        public void OnJobChanged(string jobName)
        {
            PV.Get().SettingFileName = jobName;
        }

        public void OnTrackedIn(bool pcbExits, string barcode)
        {
            PV.Get().SetMode(PROCESS_STATE.RUN);

            //Logger.Info($"MODE | {PV.Get().ProcessMode} | {PV.Get().ProcessState}");
        }

        public void OnTrackedOut(bool pcbExists, string barcode, float cycleTime)
        {
            _MESSocket?.Send(MES.MESSocket.MSG_TYPE.M3, barcode, cycleTime);

            if (pcbExists)
            {
                PV.Get().SetMode(PROCESS_STATE.RUN);
            }
            else
            {
                PV.Get().SetMode(PROCESS_STATE.IDLE);
            }

            //Logger.Info($"MODE | {PV.Get().ProcessMode} | {PV.Get().ProcessState}");
        }

        public void OnAlarmChanged(string alarmcode, bool occurred)
        {
            if (occurred)
            {
                PV.Get().SetMode(PROCESS_STATE.DOWN);
                _MESSocket?.Send(MES.MESSocket.MSG_TYPE.MA_S, null, 0, alarmcode);
            }
            else
            {
                PV.Get().SetMode(PROCESS_STATE.PM_DOWN);
                _MESSocket?.Send(MES.MESSocket.MSG_TYPE.MA_C, null, 0, alarmcode);
            }

            //Logger.Info($"MODE | {PV.Get().ProcessMode} | {PV.Get().ProcessState}");
        }

        public void OnModeChanged(REFLOW_MODE mode)
        {
            switch (mode)
            {
            case REFLOW_MODE.AUTO:
                PV.Get().SetMode(PROCESS_MODE.AUTO, PROCESS_STATE.IDLE);
                break;

            default:
                PV.Get().SetMode(PROCESS_MODE.MANUAL, PROCESS_STATE.PM_DOWN);
                break;
            }

            //Logger.Info($"MODE | {PV.Get().ProcessMode} | {PV.Get().ProcessState}");
        }

        public void OnHeatChanged(int idx, float celsius)
        {
            if (idx < 0 || 23 < idx) return;
            if (celsius < 0 || 400 < celsius) return;

            PV.Get().Heats[idx] = celsius;

            //Logger.Info($"HEAT | Index={idx} | PV={celsius}");
        }

        public void OnCoolChanged(int idx, float celsius)
        {
            if (idx < 0 || 3 < idx) return;
            if (celsius < 0 || 400 < celsius) return;

            PV.Get().Cools[idx] = celsius;

            //Logger.Info($"COOL | Index={idx} | PV={celsius}");
        }

        public void OnO2PPMChanged(int ppm)
        {
            PV.Get().O2PPM = ppm;

            //Logger.Info($"O2PPM | PV={ppm}");
        }

        public void OnCvsSvChanged(float speed)
        {
            PV.Get().CVS_SV = speed;

            //Logger.Info($"CVS | SV={speed}");
        }

        public void OnCvsPvChanged(float speed)
        {
            PV.Get().CVS_PV = speed;

            //Logger.Info($"CVS | PV={speed}");
        }

        // PLC Reader

        private void InitializePLCReader()
        {
            //Logger.Info("MES | SCANNER | INITIALIZE");

            //if (_PLCReader == null)
            //{
            //    _PLCReader = new Barcode.PLCReader(SV.Get().BarcodeIPAddress, SV.Get().BarcodePort.ToInt());
            //    _PLCReader.Connected += PLCReader_Connected;
            //    _PLCReader.Received += PLCReader_Received;
            //    _PLCReader.Sent += PLCReader_Sent;
            //    _PLCReader.Initialize();
            //}
            if (SV.Get().UseEthernet)
            {
                if (mitsubishReader2 != null)
                {
                    mitsubishReader2.Dispose();
                    mitsubishReader2 = null;
                }
                if (mitsubishReader3 == null)
                {
                    mitsubishReader3 = new Barcode.PLCReader3(SV.Get().BarcodeIPAddress, SV.Get().BarcodePort.ToInt());
                    mitsubishReader3.Connected += MitsbishReader3_Connected;
                    mitsubishReader3.Received += MitsbishReader3_MessageReceived;
                    mitsubishReader3.Sent += MitsbishReader3_Sent;
                    mitsubishReader3.Initialize();
                }
            }
            else
            {
                if (mitsubishReader3 != null)
                {
                    mitsubishReader3.Dispose();
                    mitsubishReader3 = null;
                }
                if (mitsubishReader2 == null)
                {
                    mitsubishReader2 = new Barcode.RS232Port(SV.Get().RS232C_PortName, SV.Get().RS232C_BaudRate, SV.Get().RS232C_Parity, SV.Get().RS232C_DataBits, SV.Get().RS232C_StopBits);
                    mitsubishReader2.PortOpened += PLCReader_Connected;
                    mitsubishReader2.DataReceived += PLCReader_Received;
                    mitsubishReader2.Initialize();
                }
            }
        }

        private void DisposePLCReader()
        {
            //Logger.Info("MES | SCANNER | DISPOSE");

            //if (_PLCReader != null)
            //{
            //    _PLCReader.Dispose();
            //    _PLCReader = null;
            //}
            if (mitsubishReader2 != null)
            {
                mitsubishReader2.Dispose();
                mitsubishReader2 = null;
            }
            if (mitsubishReader3 != null)
            {
                mitsubishReader3.Dispose();
                mitsubishReader3 = null;
            }
        }

        private void MitsbishReader3_Sent(object s, string data)
        {
            //Logger.Info($"MES | SCANNER | SD | {data}");
        }

        private void MitsbishReader3_MessageReceived(object s, string barcode)
        {
            //Logger.Info($"MES | SCANNER | RD | {barcode}");

            _MESSocket?.Send(MES.MESSocket.MSG_TYPE.M1, barcode);

            BarcodeChanged?.Invoke(this, barcode);
        }

        private void MitsbishReader3_Connected(object s, bool connected)
        {
            //Logger.Info($"MES | SCANNER | LINK={( connected ? "O" : "X" )}");
            PLCLinked?.Invoke(this, connected);
        }

        private void PLCReader_Connected(object s, bool connected)
        {
            //Logger.Info($"MES | PLC | LINK={( connected ? "O" : "X" )} | IP={_PLCReader.IPAddress} | PORT={_PLCReader.Port}");
            //Logger.Info($"MES | SCANNER | LINK={( connected ? "O" : "X" )}");

            //if (PLCLinked != null)
            //    Task.Factory.FromAsync(PLCLinked?.BeginInvoke( this, connected, null, null ), PLCLinked.EndInvoke);
            PLCLinked?.Invoke(this, connected);
        }

        private void PLCReader_Received(object s, string barcode)
        {
            //Logger.Info($"MES | SCANNER | RD | {barcode}");

            _MESSocket?.Send( MES.MESSocket.MSG_TYPE.M1, barcode );

            BarcodeChanged?.Invoke( this, barcode );
        }

        //private void PLCReader_Sent(object s, string msg)
        //{
        //    Logger.Info($"MES | SCANNER | SD | {msg}");
        //}

        // MES Socket

        public void InitializeMESSocket()
        {
            //Logger.Info("MES | SOCKET | Initialize");

            if (_MESSocket == null)
            {
                _MESSocket = new MES.MESSocket(SV.Get().SocketType, SV.Get().IPAddress, SV.Get().Port.ToInt());
                _MESSocket.Connected += MESSocket_Connected;
                _MESSocket.Received += MESSocket_Received;
                _MESSocket.Sent += MESSocket_Sent;
                _MESSocket.T3Timeout += MESSocket_Timeout;
                _MESSocket.Initialize();
            }
        }

        public void DisposeMESSocket()
        {
            //Logger.Info("MES | SOCKET | Dispose");

            if (_MESSocket != null)
            {
                _MESSocket.Dispose();
                _MESSocket = null;
            }
        }

        private void MESSocket_Connected(object s, bool connected)
        {
            //Logger.Info($"MES | SOCKET | LINK={( connected ? "O" : "X" )} | IP={_MESSocket.IPAddress} | PORT={_MESSocket.Port}");

            MESLinked?.Invoke(this, connected);

            if (connected)
            {
                Task.Delay(3000);
                _MESSocket?.Send(MES.MESSocket.MSG_TYPE.MS);
            }
        }

        private void MESSocket_Timeout(object s, object e)
        {
            //Logger.Info($"MES | SOCKET | Timeout");

            // 연결 끊고 재접속 시작.
            NotifyTimeout?.Invoke(this);
        }

        private void MESSocket_Sent(object s, string msg)
        {
            //Logger.Info($"MES | SOCKET | SD | {msg}");
            AddMESLog(msg);
        }

        private void MESSocket_Received(object s, string msg)
        {
            //Logger.Info($"MES | SOCKET | RD | {msg}");
            AddMESLog(msg);

            var data = msg.Split('/');

            if (data[2].StartsWith("M2"))
            {
                if (data[16].StartsWith("0"))
                {
                    EnterPCB?.Invoke(this);
                }
                else
                {
                    NotifyAlarm?.Invoke(this, data[23]);
                }
            }
            else if (data[2].StartsWith("M4"))
            {
                if (data[16].StartsWith("0"))
                {
                    //OK
                }
                else
                {

                }
            }
        }

        // MES Setting Dialog

        private void InitializeUI()
        {
            //Logger.Info("MES | UI | INITIALIZE");

            if (uiSettings == null)
            {
                uiSettings = new UI.UiForm_Settings();
                uiSettings.Applied += UiSettings_Applied;
            }
        }

        private void DisposeUI()
        {
            //Logger.Info("MES | UI | DISPOSE");

            if (uiSettings != null)
            {
                uiSettings.Dispose();
                uiSettings = null;
            }
        }

        public void ShowSettingDialog()
        {
            //Logger.Info($"MES | UI | OPEN SETTING DIALOG");

            if (uiSettings == null)
            {
                uiSettings = new UI.UiForm_Settings();
                uiSettings.Applied += UiSettings_Applied;
            }
            uiSettings.ShowDialog();
        }

        private void UiSettings_Applied(object s, bool willMESEnabledChanged, bool willPLCReaderRestart, bool willMESSocketRestart)
        {
            //Logger.Info("MES | UI | CLOSE SETTING DIALOG");

            if (willMESEnabledChanged)
            {
                if (SV.Get().MESEnabled)
                {
                    DisposePLCReader();
                    InitializePLCReader();

                    DisposeMESSocket();
                    InitializeMESSocket();
                }
                else
                {
                    DisposePLCReader();
                    DisposeMESSocket();
                }

                MESEnabledChanged?.Invoke(this, SV.Get().MESEnabled);
            }
            else
            {
                if (willPLCReaderRestart)
                {
                    DisposePLCReader();
                    InitializePLCReader();
                }

                if (willMESSocketRestart)
                {
                    DisposeMESSocket();
                    InitializeMESSocket();
                }
            }
        }

        // MES Log Dialog

        public void ShowLogDialog()
        {
            //Logger.Info("MES | UI | OPEN LOG VIEWER");

            uiLogViewer?.SetMESState(_MESSocket?.IsConnect ?? false);
            //uiLogViewer?.SetPLCState(_PLCReader?.IsConnect ?? false);
            //uiLogViewer?.SetPLCState(RS232Port?.IsOpen ?? false);
            uiLogViewer?.SetPLCState(mitsubishReader3?.IsConnect ?? false);
            uiLogViewer?.ShowDialog();
        }

        private void AddMESLog(string log)
        {
            uiLogViewer?.AddLog(log);
            MESLog?.Invoke(this, log);
        }
    }
}
