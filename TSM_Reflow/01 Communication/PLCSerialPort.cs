using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Windows.Forms;
using System.Threading;
using TSM_Reflow.Controls;
using System.IO;
using TsmReference;
using System.Threading.Tasks;
using System.Linq;
using static TsmReference.REF;

namespace TSM_Reflow
{
    public enum BARCODE_MODE { NONE = 0, MES, PLC }

    public enum PLC_COMMUNICATION_STATE
    {
        NORMAL = 0,
        PORT_OPEN_FAILED,
        PORT_CLOSED,
        RESPONSE_TIMEOUT,
        INVALID_RESPONSE,
        PLC_RESPONSE_ERROR,
        SERIAL_PORT_ERROR,
    }

    public partial class PLCSerialPort : SerialPort
    {
        #region Events

        public delegate void ChangeAddressHandler(int address, string data);
        public event ChangeAddressHandler MessageReceived;

        protected virtual void OnMessageReceived(int address, string message)
        {
            Debugs.Get.OmronPLC1?.Info($"[RD] D{address} => {message.SplitCount(4).Join(" ")}");
            MessageReceived?.Invoke(address, message);
        }

        public bool IsDisconnected => isDisconnected;
        private bool isDisconnected = false;
        public delegate void CommunicationHandler(bool error);
        public event CommunicationHandler Disconnected;
        public delegate void CommunicationStateHandler(PLC_COMMUNICATION_STATE state, string detail);
        public event CommunicationStateHandler CommunicationStateChanged;

        public PLC_COMMUNICATION_STATE CommunicationState { get; private set; } = PLC_COMMUNICATION_STATE.NORMAL;
        public string CommunicationStateDetail { get; private set; } = "";

        protected virtual void OnDisconnected(bool disconnected)
        {
            SetCommunicationState(
                disconnected ? PLC_COMMUNICATION_STATE.RESPONSE_TIMEOUT : PLC_COMMUNICATION_STATE.NORMAL,
                "");
        }

        private DateTime? _communicationErrorStartedAt;
        private readonly object _communicationStateLocker = new object();

        private void SetCommunicationState(PLC_COMMUNICATION_STATE state, string detail)
        {
            if (_isEnding)
            {
                return;
            }

            bool disconnected = state != PLC_COMMUNICATION_STATE.NORMAL;
            bool disconnectedChanged;
            PLC_COMMUNICATION_STATE previousState;
            TimeSpan? errorDuration = null;
            var stateDetail = detail ?? "";

            lock (_communicationStateLocker)
            {
                previousState = CommunicationState;
                disconnectedChanged = isDisconnected != disconnected;

                CommunicationStateDetail = stateDetail;

                if (previousState == state && !disconnectedChanged)
                {
                    return;
                }

                if (!isDisconnected && disconnected)
                {
                    _communicationErrorStartedAt = DateTime.Now;
                }
                else if (isDisconnected && !disconnected && _communicationErrorStartedAt.HasValue)
                {
                    errorDuration = DateTime.Now - _communicationErrorStartedAt.Value;
                    _communicationErrorStartedAt = null;
                }

                CommunicationState = state;
                isDisconnected = disconnected;
            }

            if (disconnected)
            {
                IsInitialized = false;
                lock (_communicationCycleLocker)
                {
                    _validResponseCount = 0;
                }
            }

            var request = _willWriteAddress >= 0
                ? $"D{_willWriteAddress}/{_willWriteCount}"
                : "-";
            var duration = errorDuration.HasValue
                ? $" | Duration={errorDuration.Value.TotalSeconds:F1}s"
                : "";
            var log = $"[PLC 통신 상태] {previousState} -> {state} | Port={PortName} | Request={request} | Detail={stateDetail}{duration}";

            Debugs.Get.OmronPLC1?.Info(log);
            Debugs.Get.MMI?.Info(log);

            try
            {
                CommunicationStateChanged?.Invoke(state, stateDetail);
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error($"[PLC 통신 상태 알림 오류] {ex}");
                Debugs.Get.MMI?.Error(ex);
            }

            if (disconnectedChanged)
            {
                Disconnected?.BeginInvoke(disconnected, new AsyncCallback(DisconnectedCallback), null);
            }
        }

        private void DisconnectedCallback(IAsyncResult ar)
        {
            var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
            var caller = result?.AsyncDelegate as CommunicationHandler;
            caller?.EndInvoke(ar);
        }

        public bool IsInitialized { get; private set; }
        public event TEvent Initialized;
        protected virtual void OnInitialized()
        {
            Debugs.Get.OmronPLC1?.Info();
            IsInitialized = true;
            Initialized?.BeginInvoke(this, null, new AsyncCallback(InitializedCallback), null);
        }
        private void InitializedCallback(IAsyncResult ar)
        {
            var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
            var caller = result?.AsyncDelegate as TEvent;
            caller?.EndInvoke(ar);
        }

        private bool isMessageShown = false;
        public event TEvent<string> ShowMessage;
        protected virtual void OnShowMessage(string message)
        {
            if (!isMessageShown)
            {
                Debugs.Get.OmronPLC1?.Info($"message = {message}");
                isMessageShown = true;
                ShowMessage?.BeginInvoke(this, message, new AsyncCallback(ShowMessageCallback), null);
            }
        }
        private void ShowMessageCallback(IAsyncResult ar)
        {
            var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
            var caller = result?.AsyncDelegate as TEvent<string>;
            caller?.EndInvoke(ar);
        }

        #endregion

        #region Properties
        public bool SettingOK => !_IsFirst; // PLC 와 동기화 여부 확인
        public bool PortOpened { get; set; } = false;
        #endregion

        #region Variables
        private readonly byte RD = 0;
        private readonly byte WR = 1;
        private readonly byte WT = 2;

        private Main _main;
        private List<Command> _readRequests = new List<Command>();
        private List<Command> _writeRequests = new List<Command>();
        private System.Timers.Timer _requestTimer150ms;
        private System.Timers.Timer _errorTimer;
        private System.Timers.Timer _portOpenTimer;
        private readonly object _communicationCycleLocker = new object();
        private bool _awaitingResponse;
        private long _requestGeneration;
        private DateTime _responseDeadlineUtc;
        private volatile bool _isEnding;
        private object _writeLocker = new object();
        private string _inputData = String.Empty;
        private string _willWriteData;
        private bool _IsFirst = true; // PLC 통신요청 및 응답이 완료되었을때 false 로 변경
        private bool _IsInitMsgAdded;
        private int _willWriteAddress;
        private int _willWriteCount;
        private int _mntMsgsIdx;
        private int _firstCommandCount = 0;
        private int _cmdMsgsIdx;
        private byte _errorCount = 0;
        private int _invalidResponseCount;
        private int _plcResponseErrorCount;
        private int _serialPortErrorCount;
        private string _lastResponseErrorDetail = "";
        private bool _responseErrorLoggedForCurrentRequest;
        private int _validResponseCount;
        private readonly object _responseStateLocker = new object();
        #endregion

        #region Main Process
        public PLCSerialPort(Main main, string port) : base(port, 19200, Parity.Even)
        {
            _main = main;
            WriteTimeout = 1000;

            DataReceived += This_DataReceived;
            ErrorReceived += This_ErrorReceived;

            InitializeReadRequests();
        }

        private void InitializeReadRequests()
        {
            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D35_SWITCH, 9, "")); // D35, 9개

            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D200_16CH_SV_TMP01 + 00, 8, "")); //D200, 25개
            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D200_16CH_SV_TMP01 + 08, 8, "")); //D200, 25개
            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D200_16CH_SV_TMP01 + 16, 9, "")); //D200, 25개

            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D225_SV_TMP26 + 00, 8, "")); //D225, 25개
            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D225_SV_TMP26 + 08, 8, "")); //D225, 25개
            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D225_SV_TMP26 + 16, 9, "")); //D225, 25개

            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D250_10CH_SV_MAINTENANCE_SETTING_TIME + 00, 8, "")); //D250, 25개
            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D250_10CH_SV_MAINTENANCE_SETTING_TIME + 08, 8, "")); //D250, 25개
            _readRequests.Add(new Command(Command.READ_HEADER, (int)DM.D250_10CH_SV_MAINTENANCE_SETTING_TIME + 16, 9, "")); //D250, 25개

            _readRequests.Add(new Command(Command.READ_HEADER, 275 + 00, 8, "")); //D275, 25개
            _readRequests.Add(new Command(Command.READ_HEADER, 275 + 08, 8, "")); //D275, 25개
            _readRequests.Add(new Command(Command.READ_HEADER, 275 + 16, 9, "")); //D275, 25개

            int prmax = 22;

            if (PREF.Get().SetUseElectricEnergy)
            {
                prmax += 8;
            }

            if (PREF.Get().SetUseFlowMeter)
            {
                prmax += 7;
            }

            _main.UiProgressBar_SetMax(prmax);
        }

        public void Begin()
        {
            _isEnding = false;
            ErrorTimer_Initial();
            PortOpenTimer_Initial();
            OpenPort();
            WriteTimer100ms_Initial();
        }

        public void End()
        {
            _isEnding = true;
            bool closePort;

            lock (_communicationCycleLocker)
            {
                DataReceived -= This_DataReceived;
                ErrorReceived -= This_ErrorReceived;
                _awaitingResponse = false;

                PortOpenTimer_Dispose();
                ErrorTimer_Dispose();
                WriteTimer100ms_Dispose();

                if (_writeRequests != null)
                {
                    _writeRequests = null;
                }

                closePort = IsOpen;
                PortOpened = false;
            }

            if (closePort)
            {
                DiscardInBuffer();
                DiscardOutBuffer();
                Task.Factory.StartNew(() => Close())?.Wait();
            }
        }

        private void OpenPort()
        {
            if (_isEnding)
            {
                return;
            }

            lock (_communicationCycleLocker)
            {
                if (_isEnding || IsOpen)
                {
                    return;
                }

                try
                {
                    Open();
                    PortOpened = true;
                    _awaitingResponse = false;
                    _errorCount = 0;
                    _validResponseCount = 0;
                    lock (_responseStateLocker)
                    {
                        _inputData = "";
                        ResetResponseErrorEvidence();
                        _responseErrorLoggedForCurrentRequest = false;
                    }
                    Debugs.Get.OmronPLC1?.Info($"{PortName}, {BaudRate}, {Parity}, {DataBits}, {StopBits}");
                }
                catch (Exception ex)
                {
                    PortOpened = false;
                    Debugs.Get.MMI.Error(ex);
                    Debugs.Get.OmronPLC1?.Error(ex);
                    SetCommunicationState(PLC_COMMUNICATION_STATE.PORT_OPEN_FAILED, ex.Message);
                    PortOpenTimer_Start();
                }
            }
        }

        private void AddReadRequestMessages(byte rw, DM plc, int num, string hex = "")
        {
            _readRequests?.Add(new Command(rw, (int)plc, num, hex));
        }
        #endregion

        #region PortOpenTimer
        private void PortOpenTimer_Initial()
        {
            if (_portOpenTimer == null)
            {
                _portOpenTimer = new System.Timers.Timer(3000);
                _portOpenTimer.Elapsed += PortOpenTimer_Elapsed;
            }
        }

        private void PortOpenTimer_Dispose()
        {
            if (_portOpenTimer != null)
            {
                _portOpenTimer.Stop();
                _portOpenTimer.Elapsed -= PortOpenTimer_Elapsed;
                _portOpenTimer.Dispose();
                _portOpenTimer = null;
            }
        }

        private void PortOpenTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (_isEnding)
            {
                return;
            }

            OpenPort();

            if (IsOpen)
            {
                isMessageShown = false;
                _portOpenTimer?.Stop();
                WriteTimer100ms_Start();
            }
        }

        private void PortOpenTimer_Start()
        {
            lock (_communicationCycleLocker)
            {
                if (!_isEnding && _portOpenTimer?.Enabled == false)
                {
                    _portOpenTimer.Start();
                }
            }
        }
        #endregion

        #region WriteTimer
        private void WriteTimer100ms_Initial()
        {
            if (_requestTimer150ms == null)
            {
                _requestTimer150ms = new System.Timers.Timer(150);
                _requestTimer150ms.AutoReset = false;
                _requestTimer150ms.Elapsed += WriteTimer150ms_Elapsed;
                _requestTimer150ms.Start();
            }
        }

        private void WriteTimer100ms_Dispose()
        {
            if (_requestTimer150ms != null)
            {
                _requestTimer150ms.Stop();
                _requestTimer150ms.Elapsed -= WriteTimer150ms_Elapsed;
                _requestTimer150ms.Dispose();
                _requestTimer150ms = null;
            }
        }

        private void WriteTimer150ms_Elapsed(object s, EventArgs e)
        {
            if (_isEnding)
            {
                return;
            }

            This_SendRequestMessages();
        }

        private void WriteTimer100ms_Start()
        {
            lock (_communicationCycleLocker)
            {
                if (!_isEnding)
                {
                    _requestTimer150ms?.Start();
                }
            }
        }
        #endregion

        #region ErrorTimer
        private void ErrorTimer_Initial()
        {

            if (_errorTimer == null)
            {
                _errorTimer = new System.Timers.Timer(1000);
                _errorTimer.AutoReset = false;
                _errorTimer.Elapsed += ErrorTimer_Elapsed;
            }
        }

        private void ErrorTimer_Dispose()
        {
            if (_errorTimer != null)
            {
                _errorTimer.Stop();
                _errorTimer.Elapsed -= ErrorTimer_Elapsed;
                _errorTimer.Dispose();
                _errorTimer = null;
            }
        }

        private void ErrorTimer_Elapsed(object s, EventArgs e)
        {
            lock (_communicationCycleLocker)
            {
                if (_isEnding || !_awaitingResponse)
                {
                    return;
                }

                var remaining = _responseDeadlineUtc - DateTime.UtcNow;
                if (remaining.TotalMilliseconds > 0)
                {
                    if (_errorTimer?.Enabled == false)
                    {
                        _errorTimer.Interval = Math.Max(1, remaining.TotalMilliseconds);
                        _errorTimer.Start();
                    }
                    return;
                }

                string partialResponse;
                lock (_responseStateLocker)
                {
                    partialResponse = _responseErrorLoggedForCurrentRequest ? "" : _inputData;
                }

                if (!string.IsNullOrEmpty(partialResponse))
                {
                    RecordResponseError(
                        PLC_RESPONSE_VALIDATION_RESULT.INVALID_FRAME,
                        $"IncompleteFrame Length={partialResponse.Length}",
                        partialResponse);
                }

                _errorCount++;
                _validResponseCount = 0;

                if (_errorCount >= 6)
                {
                    int invalidResponseCount;
                    int plcResponseErrorCount;
                    int serialPortErrorCount;
                    string lastResponseErrorDetail;

                    lock (_responseStateLocker)
                    {
                        invalidResponseCount = _invalidResponseCount;
                        plcResponseErrorCount = _plcResponseErrorCount;
                        serialPortErrorCount = _serialPortErrorCount;
                        lastResponseErrorDetail = _lastResponseErrorDetail;
                        ResetResponseErrorEvidence();
                    }

                    var detail = $"Generation={_requestGeneration}, Invalid={invalidResponseCount}, " +
                        $"PlcError={plcResponseErrorCount}, SerialError={serialPortErrorCount}";
                    if (!string.IsNullOrEmpty(lastResponseErrorDetail))
                    {
                        detail += $", Last={lastResponseErrorDetail}";
                    }

                    if (serialPortErrorCount > 0)
                    {
                        SetCommunicationState(PLC_COMMUNICATION_STATE.SERIAL_PORT_ERROR, detail);
                    }
                    else if (plcResponseErrorCount > 0)
                    {
                        SetCommunicationState(PLC_COMMUNICATION_STATE.PLC_RESPONSE_ERROR, detail);
                    }
                    else if (invalidResponseCount > 0)
                    {
                        SetCommunicationState(PLC_COMMUNICATION_STATE.INVALID_RESPONSE, detail);
                    }
                    else
                    {
                        SetCommunicationState(
                            PLC_COMMUNICATION_STATE.RESPONSE_TIMEOUT,
                            $"Generation={_requestGeneration}, No valid response for 6 seconds");
                    }

                    _errorCount = 0;
                }

                _awaitingResponse = false;
                _IsFirst = true;
                _IsInitMsgAdded = false;

                DiscardBuffer();

                This_SendRequestMessages();
            }
        }

        private void ErrorTimer_Start()
        {
            lock (_communicationCycleLocker)
            {
                if (!_isEnding && _errorTimer?.Enabled == false)
                {
                    _errorTimer.Interval = 1000;
                    _errorTimer.Start();
                }
            }
        }

        private void ResetResponseErrorEvidence()
        {
            _invalidResponseCount = 0;
            _plcResponseErrorCount = 0;
            _serialPortErrorCount = 0;
            _lastResponseErrorDetail = "";
        }
        #endregion

        #region get hex value for the mode.
        public void GetHexForCleanMode()
        {
            var d36 = "FFFF";
            var d37 = "FFFF";
            var d38 = "FFFF";

            Write(DM.D36PowerSwitches, d36 + d37 + d38);
        }

        private string GetHeaterOn(List<int> zones)
        {
            uint val = 0;

            for (int i = 0; i < zones.Count; i++)
            {
                val += HeaterOn(zones[i]);
            }

            return String.Format("{0:X8}", val);
        }

        private string GetHeatersOn(int totalZoneCount)
        {
            uint val = 0;
            for (int i = 0; i < totalZoneCount; i++)
            {
                val += HeaterOn(i);
            }
            return String.Format("{0:X8}", val);
        }

        public uint HeaterOn(int index)
        {
            int zone = _main.GetIdx_ZoneAdr(index);

            if (zone == 0)
                return 0x00010000;
            if (zone == 1)
                return 0x00020000;
            if (zone == 2)
                return 0x00040000;
            if (zone == 3)
                return 0x00080000;
            if (zone == 4)
                return 0x00100000;
            if (zone == 5)
                return 0x00200000;
            if (zone == 6)
                return 0x00400000;
            if (zone == 7)
                return 0x00800000;
            if (zone == 8)
                return 0x01000000;
            if (zone == 9)
                return 0x02000000;
            if (zone == 10)
                return 0x04000000;
            if (zone == 11)
                return 0x08000000;
            if (zone == 12)
                return 0x10000000;
            if (zone == 13)
                return 0x20000000;
            if (zone == 14)
                return 0x40000000;
            if (zone == 15)
                return 0x80000000;
            if (zone == 16)
                return 0x00000001;
            if (zone == 17)
                return 0x00000002;
            if (zone == 18)
                return 0x00000004;
            if (zone == 19)
                return 0x00000008;
            if (zone == 20)
                return 0x00000010;
            if (zone == 21)
                return 0x00000020;
            if (zone == 22)
                return 0x00000040;
            if (zone == 23)
                return 0x00000080;
            if (zone == 24)
                return 0x00000100;
            if (zone == 25)
                return 0x00000200;
            if (zone == 26)
                return 0x00000400;
            if (zone == 27)
                return 0x00000800;
            if (zone == 28)
                return 0x00001000;
            if (zone == 29)
                return 0x00002000;
            if (zone == 30)
                return 0x00004000;
            if (zone == 31)
                return 0x00008000;

            return 0x00000000;
        }

        public string GetAutoModeString(List<int> zones)
        {
            string runmode = "";

            if (PREF.Get().SetPSAModeChange)
            {
                runmode = _main.GetD35_PSA(true).Substring(0, 2);
            }
            else
            {
                runmode = _main._d35.ToHex().Substring(0, 2);
            }

            return runmode + "01" + GetOperateValue() + GetHeaterOn(zones);
        }

        public string GetAutoModeString(int totalZoneCount)
        {
            string runmode = "";
            if (PREF.Get().SetPSAModeChange)
            {
                runmode = _main.GetD35_PSA(true).Substring(0, 2);
            }
            else
            {
                runmode = _main._d35.ToHex().Substring(0, 2);//String.Format("{0:X4}", _Main.D35_Switch).Substring(0, 2);
            }
            return runmode + "01" + GetOperateValue() + GetHeatersOn(totalZoneCount);
        }

        public string GetCleanModeString(int totalZoneCount)
        {
            return GetOperateValue() + GetHeatersOn(totalZoneCount);
        }

        public string GetAutoStopModeString()
        {
            string runmode = "";
            if (PREF.Get().SetPSAModeChange)
            {
                runmode = _main.GetD35_PSA(false).Substring(0, 2);
            }
            else
            {
                runmode = _main._d35.ToHex(4).Substring(0, 2);
            }
            return runmode + "02" + GetOperateValue(false) + "00000000"; // D35 + D36 + D37 + D38
        }

        public string GetManualModeString()
        {
            string runmode = String.Format("{0:X4}", _main._d35).Substring(0, 2);
            return runmode + "04";
        }

        public string GetStopModeString()
        {
            string runmode = "";
            if (PREF.Get().SetPSAModeChange)
            {
                runmode = _main.GetD35_PSA(false).Substring(0, 2);
            }
            else
            {
                runmode = String.Format("{0:X4}", _main._d35).Substring(0, 2);
            }

            int hexStopMode = 0x08;

            return runmode + hexStopMode.ToString("X2") + "000000000000";
        }

        public string GetBypassModeString()
        {
            string runmode = "";

            if (PREF.Get().SetPSAModeChange)
            {
                runmode = _main.GetD35_PSA(false).Substring(0, 2);
            }
            else
            {
                runmode = _main._d35.ToHex().Substring(0, 2);
            }

            int operateValue = 0x0000;

            for (int i = 0; i < Main.CVS_NAMES.Length; i++)
            {
                operateValue += REF.CONVEYOR_SPEED_VALUES[i];
            }

            int hexStopMode = 0x08;
            int hexBypassMode = 0x10;
            int hexSum = hexStopMode + hexBypassMode;

            return runmode + hexSum.ToString("X2") + operateValue.ToHex() + "00000000";
        }

        private string GetOperateValue(bool OvenOn = true)
        {
            int d36 = 0x0000;
            for (int i = 0; i < Main.BMS_NAMES.Length; i++)
            {
                d36 = d36.SetBit(REF.D36.B00_BMS1_POW_SWITCH + i);// += REF.BLOWER_VALUES[i];
            }
            for (int i = 0; i < Main.CVS_NAMES.Length; i++)
            {
                if (i == 0)
                    d36 = d36.SetBit(REF.D36.B12_CVS1_POW_SWITCH);
                else if (i == 1)
                    d36 = d36.SetBit(REF.D36.B14_CVS2_POW_SWITCH);
                //d36 += REF.CONVEYOR_SPEED_VALUES[i];
            }
            if (OvenOn /*&& !PREF.Get().SetAirMode*/)
            {
                d36 = d36.SetBit(REF.D36.B13_AIR_POW_SWITCH);// += REF.N2_VALUES;
            }

            return d36.ToHex();// string.Format( "{0:X4}", d36 );
        }
        #endregion

        #region Write
        private void This_SendRequestMessages()
        {
            if (_isEnding)
            {
                return;
            }

            lock (_communicationCycleLocker)
            {
                if (_isEnding || _awaitingResponse)
                {
                    return;
                }

                try
                {
                    if (!IsOpen)
                    {
                        if (CommunicationState != PLC_COMMUNICATION_STATE.PORT_OPEN_FAILED)
                        {
                            SetCommunicationState(PLC_COMMUNICATION_STATE.PORT_CLOSED, "SerialPort.IsOpen=false");
                        }
                        PortOpenTimer_Start();
                        return;
                    }

                    if (_IsFirst)
                    {
                        if (!_IsInitMsgAdded)
                        {
                            WriteSvRequestMessages();
                        }

                        if (_IsInitMsgAdded)
                        {
                            WritePvRequestMessages();
                        }
                    }

                    if (!_IsFirst)
                    {
                        WriteRequestMessages();
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.OmronPLC1?.Error($"[PLC 통신 내부 처리 오류] {ex}");
                    Debugs.Get.MMI?.Error(ex);
                }
                finally
                {
                    if (!_awaitingResponse && IsOpen && !_isEnding)
                    {
                        WriteTimer100ms_Start();
                    }
                }
            }
        }

        private void WriteRequestMessages()
        {
            if (_writeRequests != null)
            {
                if (_cmdMsgsIdx < _writeRequests.Count)
                {
                    WriteData(_writeRequests[_cmdMsgsIdx]);
                }
                else
                {
                    lock (_writeLocker)
                        _writeRequests?.Clear();
                    _cmdMsgsIdx = 0;
                }
            }

            if (_writeRequests?.Count == 0)
            {
                if (_mntMsgsIdx > _readRequests.Count - 1)
                {
                    _mntMsgsIdx = 0;

                    if (!IsInitialized)
                    {
                        OnInitialized();
                    }
                }

                WriteData(_readRequests[_mntMsgsIdx]);
            }
        }

        private void WriteSvRequestMessages()
        {
            if (_mntMsgsIdx < _readRequests.Count)
            {
                _main.UiProgressBar_AddValue(_firstCommandCount + _mntMsgsIdx);
                WriteData(_readRequests[_mntMsgsIdx]);
            }
            else
            {
                _firstCommandCount = _mntMsgsIdx;
                _mntMsgsIdx = 0;
                _readRequests.Clear();

                #region Add command

                //AddCmd( RD, REF.PLC.D35_SWITCH, 9 );
                //#region READ D200-299
                //AddCmd( RD, REF.PLC.D200_16CH_SV_TMP01, 25 );
                //AddCmd( RD, REF.PLC.D225_SV_TMP26, 25 );
                //AddCmd( RD, REF.PLC.D250_10CH_SV_MAINTENANCE_SETTING_TIME, 25 );
                //AddCmd( RD, 275, 25 );
                //#endregion

                AddReadRequestMessages(RD, DM.D149_SV_AL_N2_UPPER_LIMIT, 11); // 149 ~ 159
                //AddCmd(RD, REF.PLC.D159_SV_CVW_TOLERANCE, 21); // 159 ~ 179
                AddReadRequestMessages(RD, DM.D166_SV_AL_BMS_UPPER_LIMIT, 14); // 166 ~ 179
                AddReadRequestMessages(RD, DM.D180_19CH_SV_ALARM_LV, 19);
                AddReadRequestMessages(RD, DM.D250_10CH_SV_MAINTENANCE_SETTING_TIME, 10);
                AddReadRequestMessages(RD, DM.D260_SV_SMEMA_INTERVAL, 2);
                AddReadRequestMessages(RD, DM.D264_SV_BMS1, 10);
                AddReadRequestMessages(RD, DM.D1300_SV_DELAY_TIME_PCB_DROP, 1);
                AddReadRequestMessages(RD, DM.D5401_22CH_SV_SMEMA_SETTING, 22);
                //AddCmd( RD, REF.PLC.D1205_PV_ALARM_FLAG3, 3 );
                AddReadRequestMessages(RD, DM.D1242_PcbInputWaitTime, 5); // 1242 ~ 1246 : REF.PLC.D1246_BuzzerSwitch
                AddReadRequestMessages(RD, DM.D1255_PcbInputWaitState, 1);
                AddReadRequestMessages(RD, DM.D1220_12CH_AlarmLevels2, 12);
                AddReadRequestMessages(RD, DM.D1303_16CH_AlarmLevels3, 16);
                AddReadRequestMessages(RD, DM.D1259_16CH_AlarmLevels4, 16);
                // 261107 jdh 알람5 추가
                AddReadRequestMessages(RD, DM.D1283_16CH_AlarmLevels5, 16);

                // 삼성전자 4라인 3층 컨베이어속도 펄스값이 같은 장비에서 다르게 설정되어 표시 및 설정 기능 개발.
                AddReadRequestMessages(RD, DM.D5001_ConveyorSpeedPulse, 1);

                if (PREF.Get().IsMOBIS)
                {
                    AddReadRequestMessages(RD, DM.D1206_BarcodeSystemSwitch, 2);
                }

                if (PREF.Get().IsSingleAcwEnabled)
                {
                    AddReadRequestMessages(RD, DM.D283_SV_CVW2, 1);
                }

                if (PREF.Get().IsDualAcwEnabled)
                {
                    AddReadRequestMessages(RD, DM.D8206_ACW_OFFSET, 1);
                    AddReadRequestMessages(RD, DM.D8290_ACW_TOLERANCE, 1);
                    AddReadRequestMessages(RD, DM.D8200_ACW_SV1, 1);
                    AddReadRequestMessages(RD, DM.D8300_ACW_SV2, 1);
                }

                if (PREF.Get().SetN2QuickCharge)
                {
                    AddReadRequestMessages(RD, DM.D1006_SV_N2_QUICK_CHARGE, 1);
                }
                if (PREF.Get().SetPWBMonitor >= 3)
                {
                    AddReadRequestMessages(RD, DM.D446_PV_PCB_IN_CNT_3, 4);
                }
                if (PREF.Get().SetUseElectricEnergy)
                {
                    AddReadRequestMessages(RD, DM.D4300_AccumulatedPower_Jan, 28);
                    AddReadRequestMessages(RD, DM.D4328_AccumulatedPower_Aug, 20);
                    AddReadRequestMessages(RD, DM.D4440_AccumulatedPowerTotal12Months, 4);
                    AddReadRequestMessages(RD, DM.D4450_AccumulatedPowerLastYear, 4);
                    AddReadRequestMessages(RD, DM.D4500_AccumulatedPowerThisYear, 4);
                    AddReadRequestMessages(RD, DM.D4800_AccumulatedPowerDay01, 30);
                    AddReadRequestMessages(RD, DM.D4830_AccumulatedPowerDay16, 30);
                    AddReadRequestMessages(RD, DM.D4860_AccumulatedPowerDay31, 2);
                }
                if (PREF.Get().SetUseFlowMeter)
                {
                    AddReadRequestMessages(RD, DM.D4600_AccumulatedFlow_Jan, 28);
                    AddReadRequestMessages(RD, DM.D4628_AccumulatedFlow_Aug, 20);
                    AddReadRequestMessages(RD, DM.D4740_AccumulatedFlow_Total12Months, 4);
                    AddReadRequestMessages(RD, DM.D4750_AccumulatedFLow_LastYear, 4);
                    AddReadRequestMessages(RD, DM.D4760_AccumulatedFlow_ThisYear, 4);
                    AddReadRequestMessages(RD, DM.D4900_AccumulatedFlow_Day01, 30);
                    AddReadRequestMessages(RD, DM.D4930_AccumulatedFlow_Day16, 30);
                    AddReadRequestMessages(RD, DM.D4960_AccumulatedFlow_Day31, 2);
                }
                if (PREF.Get().useEachTmpAlarm)
                {
                    AddReadRequestMessages(RD, DM.D2300_16CH_SV_TMP_UPPER_ERROR_EX, 16);
                    AddReadRequestMessages(RD, DM.D2316_16CH_SV_TMP_UPPER_ERROR_EX, 16);

                    AddReadRequestMessages(RD, DM.D2400_16CH_SV_TMP_LOWER_ERROR_EX, 16);
                    AddReadRequestMessages(RD, DM.D2416_16CH_SV_TMP_LOWER_ERROR_EX, 16);

                    AddReadRequestMessages(RD, DM.D2350_16CH_SV_TMP_UPPER_WARNING_EX, 16);
                    AddReadRequestMessages(RD, DM.D2366_16CH_SV_TMP_UPPER_WARNING_EX, 16);

                    AddReadRequestMessages(RD, DM.D2450_16CH_SV_TMP_LOWER_WARNING_EX, 16);
                    AddReadRequestMessages(RD, DM.D2466_16CH_SV_TMP_LOWER_WARNING_EX, 16);
                }
                if (PREF.Get().useBmsWithDecimalPoint)
                {
                    AddReadRequestMessages(RD, DM.D9500_PV_BMS_DECIMAL_POINT_VALUE, 1);
                }

                // 260307 jdh 전시회
                // 261020 lkb TRN N2 발란스 적용
                if (PREF2.Get.AutoN2Concentration || PREF2.Get.UseN2BalanceMode)
                {
                    AddReadRequestMessages(RD, DM.D3605_N2Pressure, 1);
                    AddReadRequestMessages(RD, DM.D3610_FrontZoneFlowRateSv, 2);
                }

                Download_AntiWarp();

                //Download_TmpOffset();

                //WRITE///////////////////////////////////////////////////////////////

                AddReadRequestMessages(WR, DM.D1206_BarcodeSystemSwitch, 1, "0000");
                AddReadRequestMessages(WT, DM.D96_4CH_SV_PC_SETTING_TIME, 1);
                AddReadRequestMessages(WR, DM.D154_CVW_ORG1, 1, (PREF.Get().SetCvwOrg * 10).ToHex());
                AddReadRequestMessages(WR, DM.D1528_SV_MOTOR_SEN_USE, 1, PREF.Get().SetUseMotorSensor ? "0001" : "0000");
                //AddCmd( WR, REF.PLC.SV_OPTION_FLAG, 1, REF.SetOnOff( PREF.Get().SetPSAMachine, _main.Bits_MachineSetting, REF.A04 ).ToHex() );
                AddReadRequestMessages(WR, DM.D42_SWITCH, 1, PREF.Get().UsePSA ? _main._d42.SetBit(4).ToHex() : _main._d42.ResetBit(4).ToHex());
                AddReadRequestMessages(WR, DM.D1320_MMIQuitCheckFlag, 1, "0000");
                

                if (PREF.Get().IsSingleAcwEnabled)
                {
                    AddReadRequestMessages(WR, DM.D155_CVW_ORG2, 1, (PREF.Get().AcwOrg * 10).ToHex());
                }

                if (PREF.Get().IsDualAcwEnabled)
                {
                    AddReadRequestMessages(WR, DM.D8204_ACW_ORG_SV, 1, (PREF.Get().AcwOrg * 10).ToHex());
                }

                int runflag = _main._d35;
                AddReadRequestMessages(WR, DM.D35_SWITCH, 1, (runflag = runflag.SetBit(10)).ToHex(4));
                AddReadRequestMessages(WR, DM.D35_SWITCH, 1, (runflag = runflag.SetBit(8)).ToHex(4));
                AddReadRequestMessages(WR, DM.D35_SWITCH, 1, (runflag = runflag.ResetBit(8)).ToHex(4));

                if (PREF.Get().SetN2ModeOnly)
                {
                    //AddCmd(WR, REF.PLC.D39_SettingChanged, 1, PV.Get.D39Writeonly.SetBit(9).ToHex());
                    AddReadRequestMessages(WR, DM.D39_SettingChanged, 1, PLC.Get[DM.D39_SettingChanged].SetBit(9).ToHex());

                }

                int cvw = 0;
                if (PREF.Get().SetLubication)
                {
                    cvw = cvw.SetBit(0);
                }
                if (Main.CVW_NAMES != null && Main.CVW_NAMES.Length != 0)
                {
                    if (Main.CVW_NAMES.Length == 1)
                    {
                        cvw = cvw.SetBit(1);
                    }
                    else if (Main.CVW_NAMES.Length == 2)
                    {
                        cvw = cvw.SetBit(1).SetBit(2);
                    }
                }
                AddReadRequestMessages(WR, DM.D405_gwKyuyuOn, 1, cvw.ToHex(4));

                string motorSensors = "000000000000";
                if (PREF.Get().SetUseMotorSensor)
                {
                    motorSensors = PREF.Get().SetTopMotorSensors.ToHex(4) + PREF.Get().SetBottomMotorSensors.ToHex(4) + PREF.Get().SetCoolMotorSensors.ToHex(4);
                }
                AddReadRequestMessages(WR, DM.D1522_SV_TOP_MOTOR_SEN_USE, 1, motorSensors);

                var barcodeMode = GetValue_D5549BcdSysType();
                PrepareDeokilBarcodeMode(ref barcodeMode);
                AddReadRequestMessages(WR, DM.D5549_SV_BRCD_USE, 1, barcodeMode);

                // Write the current job name for the bar code system.
                if (PREF.Get().SetUseScanner || PREF.Get().IsYoungHwa)
                {
                    string filename = string.Empty;

                    if (_main.INFAC_Used)
                    {
                        // INFAC option (2015-11-30).
                        string filePath = Path.GetFileName(PREF.Get().SetCurrentJobFileName);
                        filePath = filePath.Substring(0, filePath.IndexOf(REF.JOB_FILE_EXTENSION));
                        if (filePath.Length > 9)
                        {
                            filePath = filePath.Substring(0, 9);
                        }
                        filename = _main.ToHex(filePath);
                    }
                    else
                    {
                        filename = _main.GetHexaCurrentJobName();
                    }

                    if (!string.IsNullOrEmpty(filename))
                    {
                        AddReadRequestMessages(WR, DM.D5500_SV_JOB_NAME, 1, filename);
                    }
                }
                if (PREF.Get().UseLegacySecsGem)
                {
                    AddReadRequestMessages(WR, DM.D180_19CH_SV_ALARM_LV, 1, "0420010400010104000101040504050401040104050801040104010401040104050401040001");
                }
                AddReadRequestMessages(WR, DM.D670_ActiveDurationOfBwdBA0, 1,
                    (PREF2.Get.ActiveDurationsOfBwdBA[0] * 10m).ToHex() +
                    (PREF2.Get.ActiveDurationsOfBwdBA[1] * 10m).ToHex() +
                    (PREF2.Get.ActiveDurationsOfBwdBA[2] * 10m).ToHex() +
                    (PREF2.Get.ActiveDurationsOfBwdBA[3] * 10m).ToHex());
                //if ( PREF.Get().SetPSAMachine ) {
                //    if( Preference.Get().SetFluxVoltageUse ) {
                //        try {
                //            int swingtimev = 650;

                //            int index1 = Convert.ToInt32(Preference.Get().SetCurrentFluxVoltageName.ToString()) - 1;
                //            if( index1 >= 0 && Preference.Get().Fluxs.Count > index1 ) {
                //                swingtimev = Preference.Get().Fluxs[index1].SwingTime * 10;
                //            }

                //            int venttime = swingtimev - 60;
                //            if( venttime < 0 ) {
                //                venttime = 0;
                //            }

                //            string swingTime = String.Format("{0:X4}", swingtimev);
                //            swingTime += String.Format( "{0:X4}", venttime );
                //            swingTime += String.Format( "{0:X4}", 0 );
                //            swingTime += String.Format( "{0:X4}", 50 );
                //            swingTime += String.Format( "{0:X4}", 10 );

                //            AddCmd( WR, Utils.PLC.PSA_SWING_TIME, 1, swingTime );
                //        }
                //        catch {
                //        }
                //    }
                //}
                #endregion

                _IsInitMsgAdded = true;
            }
        }

        private void WritePvRequestMessages()
        {
            if (_mntMsgsIdx < _readRequests.Count)
            {
                _main.UiProgressBar_AddValue(_firstCommandCount + _mntMsgsIdx);
                WriteData(_readRequests[_mntMsgsIdx]);
            }
            else
            {
                _IsFirst = false;

                _mntMsgsIdx = 0;
                _readRequests.Clear();

                #region Add command
                AddReadRequestMessages(RD, DM.D00_16CH_PV_TMP01, 16); // 0 ~ 15
                AddReadRequestMessages(RD, DM.D16_16CH_PV_TMP17, 16); // 16 ~ 31

                AddReadRequestMessages(RD, DM.D32_PV_PCB_IN_CNT1, 18); // 32 ~ 49

                AddReadRequestMessages(RD, DM.D87_PV_PSA_VALVE_STATE_FLAG, 5); // 87 ~ 91
                AddReadRequestMessages(RD, DM.D96_4CH_SV_PC_SETTING_TIME, 12); // 96 ~ 107
                AddReadRequestMessages(RD, DM.D240_10CH_PV_MAINTENANCE_TARGET_TIME, 10);

                if (PREF2.Get.IsDongAElectricParts) { AddReadRequestMessages(RD, DM.D1155_Alarm_ScannerErrorAll, 1); }

                AddReadRequestMessages(RD, DM.D1201_PV_AL_ERROR_MOTOR, 9);                   // D1201 ~ D1209
                AddReadRequestMessages(RD, DM.D6104_IO_04, 1);
                AddReadRequestMessages(RD, DM.D1255_PcbInputWaitState, 4); // 1255 ~ 1258

                // 261107 jdh 알람5 추가
                AddReadRequestMessages(RD, DM.D1280_AlarmOccurred5, 2);

                //Download_TmpOffset();

                //if (PREF.Get().UsePSATuning)
                if (PREF.Get().UsePSA)
                {
                    AddReadRequestMessages(RD, DM.D263_PV_PSAO2Level, 1);
                }

                //if( PREF.Get().IsSingleAcwEnabled )
                //{
                //    AddCmd( RD, REF.PLC.D045_CVW_PV2, 1 );
                //}

                if (PREF.Get().IsMOBIS)
                {
                    AddReadRequestMessages(RD, DM.D8100_32CH_EfficiencyOfHeaters, 16);
                    AddReadRequestMessages(RD, DM.D8100_32CH_EfficiencyOfHeaters + 16, 16);
                }

                if (PREF.Get().IsDualAcwEnabled)
                {
                    AddReadRequestMessages(RD, DM.D8212_ACW_PV1, 1);
                    AddReadRequestMessages(RD, DM.D8308_ACW_PV2, 1);
                }

                if (PREF.Get().SetPWBMonitor >= 3)
                {
                    AddReadRequestMessages(RD, DM.D446_PV_PCB_IN_CNT_3, 4);
                }

                if (PREF.Get().SetUseElectricEnergy)
                {
                    AddReadRequestMessages(RD, DM.D1504_2CH_PV_POWER_TOTAL, 2);
                    AddReadRequestMessages(RD, DM.D1512_2CH_PV_POWER_NOW, 2);
                }

                if (PREF.Get().SetUseFlowMeter)
                {
                    AddReadRequestMessages(RD, DM.D1730_2CH_N2_FLOW_TOTAL, 2);
                    AddReadRequestMessages(RD, DM.D1870_2CH_N2_FLOW_NOW, 2);
                }

                if (PREF.Get().SetUseMotorSensor)
                {
                    AddReadRequestMessages(RD, DM.D1525_PV_BOT_MOTOR_SEN_VAL, 5);
                }

                if (IsBcdSysUsed())
                {
                    AddReadRequestMessages(RD, DM.D5520_16CH_PV_BRCD_DATA1, 16);
                }

                AddReadRequestMessages(RD, DM.D6001_X1, 6);
                if (PREF.Get().SetN2QuickCharge)
                {
                    AddReadRequestMessages(RD, DM.D6007_ASE_FwdEquipReady, 1);
                }
                AddReadRequestMessages(RD, DM.D6100_IO_00, 16);
                AddReadRequestMessages(RD, DM.D6116_6131_DebugLog, 16);
                AddReadRequestMessages(RD, DM.D6132_IO_16, 16);


                if (PREF.Get().KyungSinOptionEnabled || PREF.Get().SSMD_ADCUsed || PREF.Get().ILNBUsed || PREF.Get().IsSEMT)
                {
                    AddReadRequestMessages(RD, DM.D1206_BarcodeSystemSwitch, 1);
                }

                if (PREF2.Get.HO_Enabled)
                {
                    AddReadRequestMessages(RD, DM.D7250_32CH_HeaterOutput + 00, 16);
                    AddReadRequestMessages(RD, DM.D7250_32CH_HeaterOutput + 16, 16);
                }

                //if( PREF.Get().IsSKHynix )
                //{
                //    AddCmd( RD, REF.PLC.D5520_16CH_PV_BRCD_DATA1, 16 );
                //    AddCmd( RD, REF.PLC.D5570_16CH_PV_BRCD_DATA2, 16 );
                //    AddCmd( RD, REF.PLC.D5620_16CH_PV_BRCD_DATA3, 16 );
                //    AddCmd( RD, REF.PLC.D5670_16CH_PV_BRCD_DATA4, 16 );
                //}
                if (PREF2.Get.UseFmsTempMonitoring)
                {
                    AddReadRequestMessages(RD, DM.D9100_PV_FMS_CIRCULATION_TEMPERATURE0, 4);
                }

                // 260307 jdh 전시회
                // 261020 lkb TRN N2 발란스 적용
                if (PREF2.Get.AutoN2Concentration || PREF2.Get.UseN2BalanceMode)
                {
                    AddReadRequestMessages(RD, DM.D3605_N2Pressure, 1);
                    AddReadRequestMessages(RD, DM.D3615_FrontZoneFlowRatePv, 2);
                    AddReadRequestMessages(RD, DM.D3620_O2AnalyzerSolValveState, 1);
                    AddReadRequestMessages(RD, DM.D3635_N2PressureLowerLimit, 2);
                }

                //lkb 26.03.01 앞라인 제품 감지센서
                //lkb 26.09.21 나무가 옵션 추가
                if (PREF2.Get.IsSTD_TSM || PREF2.Get.isSamHyun || PREF2.Get.isNamuga_Vina)
                {
                    AddReadRequestMessages(RD, DM.D3602_STD_TSM_BARCODE, 10);
                }
                AddDeokilScannerReadRequests();

                #endregion
            }
        }

        public bool IsEmptyWriteCommands()
        {
            return _writeRequests?.Count == 0;
        }

        public void Write(DM ch, string values, int count)
        {
            var ch1 = (int)ch;

            if (string.IsNullOrEmpty(values) || ch1 < 0)
                return;

            lock (_writeLocker)
            {
                _writeRequests?.Add(new Command(Command.WRITE_HEADER, ch1, count, values));
            }
        }

        public void Write(int ch, string value)
        {
            try
            {
                if (string.IsNullOrEmpty(value) || ch < 0)
                    return;

                lock (_writeLocker)
                {
                    _writeRequests?.Add(new Command(Command.WRITE_HEADER, ch, 1, value));
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error(ex);
            }
        }

        public void Write(int ch, int val)
        {

            Write(ch, val.ToHex());
        }

        public void Write(DM ch, string val)
        {
            if (ch >= DM.D200_16CH_SV_TMP01 && ch <= DM.D216_16CH_SV_TMP16)
            {
                Console.WriteLine(ch + " ll " + val);
            }

            Write((int)ch, val);
        }

        public void Write(DM ch, int val)
        {
            Write((int)ch, val.ToHex(4));
        }

        public void Write(Dictionary<DM, string> plc, bool savePrmChanged = false)
        {
            if (savePrmChanged)
            {
                _main.SaveGemLogParameterChanged();
            }

            if (plc == null || plc.Count < 1)
                return;

            foreach (var data in plc)
            {
                Write(data.Key, data.Value);
            }
        }

        public void Write(int ch, string val, bool saveParameterChanged)
        {
            if (saveParameterChanged)
            {
                _main.SaveGemLogParameterChanged();
            }
            Write(ch, val);
        }

        public void Write(int[] ch, string[] val, bool saveParameterChanged = false)
        {
            try
            {
                if (saveParameterChanged)
                {
                    _main.SaveGemLogParameterChanged();
                }

                for (int i = 0; i < ch?.Length && i < val?.Length; i++)
                {
                    Write(ch[i], val[i]);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error(ex);
            }
        }

        public void Write(DM ch, int bit, bool activated)
        {
            Write(ch, PLC.Get.GetInt((int)ch).SetBit(activated, bit));
        }

        public void Write(List<int> ch, List<string> val, bool saveParameterChanged = false)
        {
            if (saveParameterChanged)
            {
                _main.SaveGemLogParameterChanged();
            }

            for (int i = 0; i < ch?.Count && i < val?.Count; i++)
            {
                Write(ch[i], val[i]);
            }
        }

        public void Write(List<DM> ch, List<string> val, bool saveParameterChanged = false)
        {
            if (saveParameterChanged)
            {
                _main.SaveGemLogParameterChanged();
            }

            for (int i = 0; i < ch?.Count && i < val?.Count; i++)
            {
                Write(ch[i], val[i]);
            }
        }

        public void Write(object adr, object bit, bool on = true)
        {
            Write((int)adr, PLC.Get[(int)adr].SetBit(on, (int)bit));
        }

        private void WriteData(Command packet)
        {
            try
            {
                if (_isEnding)
                {
                    return;
                }

                var add = packet.StartAddress;
                var msg = packet.getCommand();
                var cnt = packet.count;

                if (!IsOpen || msg.Length < 1)
                {
                    Debugs.Get.OmronPLC1?.Info($"IsOpen = {IsOpen} | msg.Length = {msg?.Length}");
                    return;
                }

                _willWriteAddress = add;
                _willWriteData = msg;
                _willWriteCount = cnt;
                _requestGeneration++;
                _awaitingResponse = true;
                _responseDeadlineUtc = DateTime.UtcNow.AddSeconds(1);
                lock (_responseStateLocker)
                {
                    _inputData = "";
                    _responseErrorLoggedForCurrentRequest = false;
                }

                var wm = msg + GetCheckSumHexString(msg) + "*" + '\r';

                Debugs.Get.OmronPLC1?.Info(
                    $"[WT] Generation={_requestGeneration} | D{add} => " +
                    $"{msg.Substring(0, 5)} {msg.Substring(5).SplitCount(4).Join(" ")}");
                ErrorTimer_Start();
                WriteLine(wm);
            }
            catch (IOException ex)
            {
                HandleSerialWriteError(ex);
            }
            catch (InvalidOperationException ex)
            {
                HandleSerialWriteError(ex);
            }
            catch (TimeoutException ex)
            {
                HandleSerialWriteError(ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                HandleSerialWriteError(ex);
            }
            catch (Exception ex)
            {
                _awaitingResponse = false;
                _errorTimer?.Stop();
                Debugs.Get.OmronPLC1?.Error($"[PLC 송신 내부 처리 오류] {ex}");
                Debugs.Get.MMI?.Error(ex);
            }
        }

        private void HandleSerialWriteError(Exception ex)
        {
            Debugs.Get.OmronPLC1?.Error(ex);

            if (!IsOpen)
            {
                _awaitingResponse = false;
                _errorTimer?.Stop();
                SetCommunicationState(PLC_COMMUNICATION_STATE.PORT_CLOSED, ex.Message);
                PortOpenTimer_Start();
                return;
            }

            RecordResponseError(
                PLC_RESPONSE_VALIDATION_RESULT.SERIAL_PORT_ERROR,
                ex.Message,
                "");
        }

        private bool IsCommandMessage(int address, bool isCommandMessage)
        {
            // ----- ReadOnly
            //switch ((REF.PLC)address)
            //{
            //    case REF.PLC.D1730_2CH_N2_FLOW_TOTAL: return false;
            //    case REF.PLC.D1870_2CH_N2_FLOW_NOW: return false;
            //    case REF.PLC.D5520_16CH_PV_BRCD_DATA1: return false;
            //    case REF.PLC.D5570_16CH_PV_BRCD_DATA2: return false;
            //    case REF.PLC.D5620_16CH_PV_BRCD_DATA3: return false;
            //    case REF.PLC.D5670_16CH_PV_BRCD_DATA4: return false;
            //    case REF.PLC.D6007_ASE_FwdEquipReady: return false;
            //    case REF.PLC.D8230_ACW_PV1: return false;
            //    case REF.PLC.D8330_ACW_PV2: return false;
            //    //case REF.PLC.D8100_16CH_EfficiencyOfHeaters1: return false;
            //    //case REF.PLC.D8116_16CH_EfficiencyOfHeaters2: return false;
            //    default:
            //        //if (address.Inside(REF.PLC.D6100_PV_IO_X0, 16)) return false;
            //        if (address.Inside(REF.PLC.D7250_32CH_HeaterOutput, 32)) return false;
            //        if (PREF2.Get.UseFmsTempMonitoring && address.Inside(REF.PLC.D9100_PV_FMS_CIRCULATION_TEMPERATURE0, 4))
            //            return false;
            //        break;
            //}

            //// ----- Read & Write
            //if (!isCommandMessage)
            //{
            //    return false;
            //if (address < 4001)
            //    return false;
            //if ((int)REF.PLC.D8100_32CH_EfficiencyOfHeaters <= address && address < (int)REF.PLC.D8100_32CH_EfficiencyOfHeaters + 32)
            //    return false;
            //if (address.Equal(REF.PLC.D5001_ConveyorSpeedPulse))
            //    return false;
            //if (address.Inside(6000, 1000)) return false;
            //}

            //// ----- WriteOnly
            //return true;

            if (_writeRequests.Any(x => x.StartAddress == address))
            {
                // 수신된 메시지의 주소가 wdPackets에 있는 주소와 같은게 있으면 true를 반환하여 wdPacketsIndex를 증가시킨다.
                return true;
            }

            if (isCommandMessage)
            {
                // WD에 대한 응답을 받으면 @01WD0052*로 오는데, 그럼 성공한 것이고, isCommandMessage = true 이다.
                return true;
                // true를 반환하면 WDPacketIndex가 증가한다.
            }
            else
            {
                // RD에 대한 응답을 받으면 isCommandMessage = false이다.
                return false;
                // false를 반환하면 RDPacketIndex가 증가한다.
            }
        }

        public void UpdatePLC_EXIT()
        {
            int v = _main._d35;
            v = REF.SetOff(v, REF.B09);//Buzzor Off
            v = REF.SetOff(v, REF.B10);//PowerOff
            v = REF.SetOff(v, REF.B11);//PSA Off
            string runmode = String.Format("{0:X4}", v).Substring(0, 2);
            Write((int)DM.D35_SWITCH, runmode + "08000000000000");
        }

        public void ChangeStepRun(List<int> zones, string d39HEX, string d40HEX, /*string d239HEX, */string d1006HEX)
        {
            try
            {
                Debugs.Get.OmronPLC1?.Info("<AUTORUN>1");
                var plc = new Dictionary<DM, string>();

                plc.Add(DM.D35_SWITCH, GetAutoModeString(zones));
                plc.Add(DM.D39_SettingChanged, d39HEX);
                plc.Add(DM.D40_SWITCH, d40HEX);
                //plc.Add(DM.D239_SV_PSAFlowValveVoltage, d239HEX);
                plc.Add(DM.D1006_SV_N2_QUICK_CHARGE, d1006HEX);

                Write(plc);
                Debugs.Get.OmronPLC1?.Info("<AUTORUN>2");
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error(ex);
            }
        }

        public void ChangeAutoRun(int totalZoneCount, string d39HEX, string d40HEX, /*string d239HEX,*/ string d1006HEX)
        {
            try
            {
                Debugs.Get.OmronPLC1?.Info("<AUTORUN>3");
                var plc = new Dictionary<DM, string>();

                plc.Add(DM.D35_SWITCH, GetAutoModeString(totalZoneCount));
                plc.Add(DM.D39_SettingChanged, d39HEX);
                plc.Add(DM.D40_SWITCH, d40HEX);
                //plc.Add(DM.D239_SV_PSAFlowValveVoltage, d239HEX);
                plc.Add(DM.D1006_SV_N2_QUICK_CHARGE, d1006HEX);

                Write(plc);
                Debugs.Get.OmronPLC1?.Info("<AUTORUN>4");
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error(ex);
            }
        }

        public void ChangeAutoStop()
        {
            try
            {
                Debugs.Get.OmronPLC1?.Info("<AUTOSTOP> 1");
                var plc = new Dictionary<DM, string>()
                {
                    { DM.D35_SWITCH, GetAutoStopModeString() },
                    //{ DM.D239_SV_PSAFlowValveVoltage, _main.GetD239_PsaFlowValveVoltage( false ) },
                    { DM.D1006_SV_N2_QUICK_CHARGE, _main.GetN2QuickChargeValue( false ) }
                };

                Write(plc);
                Debugs.Get.OmronPLC1?.Info("<AUTOSTOP> 2");
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error(ex);
            }
        }

        public void ChangeManualRun()
        {
            try
            {
                Debugs.Get.OmronPLC1?.Info("<MANUAL> 1");
                Write(new int[]
                {
                    (int)DM.D35_SWITCH, (int)DM.D1006_SV_N2_QUICK_CHARGE
                },
                new string[]
                {
                    GetManualModeString(), _main.GetN2QuickChargeValue(false)
                });
                Debugs.Get.OmronPLC1?.Info("<MANUAL> 2");
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error(ex);
            }
        }

        public void ChangeStop()
        {
            Write(new int[]
            {
                (int)DM.D35_SWITCH,
                //(int)DM.D239_SV_PSAFlowValveVoltage,
                (int)DM.D1006_SV_N2_QUICK_CHARGE
            }, new string[]
            {
                GetStopModeString(),
                //_main.GetD239_PsaFlowValveVoltage(false),
                _main.GetN2QuickChargeValue(false)
            });
        }

        public void ChangeBypass()
        {
            Write(new int[]
            {
                (int) DM.D35_SWITCH,
                //(int) DM.D239_SV_PSAFlowValveVoltage,
                (int) DM.D1006_SV_N2_QUICK_CHARGE,
            }, new string[]
            {
                GetBypassModeString(),
                //_main.GetD239_PsaFlowValveVoltage(false),
                _main.GetN2QuickChargeValue(false)
            });
        }

        public void Upload_TmpOffset()
        {
            if (PREF.Get().SetTempOffsetSW)
            {
                var val = PREF.Get().GetTmpOffsetHexString;

                Write(DM.D7900_32CH_TmpOffset_WT + 00, val.Substring(00, 64), 16);
                Write(DM.D7900_32CH_TmpOffset_WT + 16, val.Substring(64, 64), 16);
                Write(DM.D40_SWITCH, REF.D40.B15_TMP_OFFSET_WRITING_SWITCH);
            }
        }

        public void Update_BuzzerOff()
        {
            var val = _main._d35;
            val = REF.SetOn(val, REF.B09);

            Write((int)DM.D35_SWITCH, val.ToHex());
        }

        public void Update_ResetAlarm()
        {
            var d35 = _main._d35;

            var adrs = new List<DM>();
            var vals = new List<string>();

            adrs.Add(DM.D35_SWITCH);
            vals.Add(d35.SetBit(REF.D35.B08_ALARM_RESET_SWITCH).ToHex());

            adrs.Add(DM.D35_SWITCH);
            vals.Add(d35.ResetBit(REF.D35.B08_ALARM_RESET_SWITCH, REF.D35.B09_BUZZER_OFF_SWITCH).ToHex());

            Write(adrs, vals);
        }

        public void Update_ResetPCB()
        {
            // @01WD0039 2E0F
            // @01WD0039 0E0F
            var val = PLC.Get[DM.D39_SettingChanged];//PV.Get.D39Writeonly;

            val = val.SetBit(REF.D39.B13_PCB_MONITOR_RESET_SWITCH);
            var on = val.ToHex();

            val = val.ResetBit(REF.D39.B13_PCB_MONITOR_RESET_SWITCH);
            var off = val.ToHex();

            Write(new int[] { 39, 39 }, new string[] { on, off });
        }

        public void Update_ResetPcbCount()
        {
            Write(new int[] { 32, 90, 446 }, new string[] { "00000000", "00000000", "0000000000000000" });
        }

        public void WriteD1530_MotorOverheatSensorEnables()
        {
            var d1530 = PREF.Get().SetTopMotorSensors.ToHex();
            var d1531 = PREF.Get().SetBottomMotorSensors.ToHex();

            var value = PREF.Get().SetCoolMotorSensors;
            for (int i = 0, j = 10; i < PREF2.Get.FMSOverheat_EnableMotors?.Length; i++, j++)
            {
                value = value.SetBit(PREF2.Get.FMSOverheat_EnableMotors[i], j);
            }
            for (int i = 0, j = 14; i < PREF2.Get.UseAutoCleaningMotors?.Length; i++, j++)
            {
                value = value.SetBit(PREF2.Get.UseAutoCleaningMotors[i], j);
            }
            var d1532 = value.ToHex();

            Write(DM.D1530_UPPER_OVERHEAT_SENSOR_ENABLES, $"{d1530}{d1531}{d1532}");
        }

        public void WriteD1541_FMSOperatioinEnables()
        {
            var value = 0;
            for (int i = 0; i < PREF2.Get.FMSMotion_EnableMotors?.Length; i++)
            {
                value = value.SetBit(PREF2.Get.FMSMotion_EnableMotors[i], i);
            }
            var d1541 = value.ToHex();

            Write(DM.D1541_FMS_MOTION_ENABLE_FLAG, $"{d1541}");
        }
        public void WriteD3620_UseSmcFlowRate()
        {
            var value = PV.Get.O2AnalyzerSolValveState;
            // 261020 lkb TRN N2 발란스 적용
            if (PREF2.Get.AutoN2Concentration || PREF2.Get.UseN2BalanceMode)
            {
                value = value.SetBit(15);
            }
            else
            {
                value = value.ResetBit(15);
            }
            var d3620 = value.ToHex();

            Write(DM.D3620_O2AnalyzerSolValveState, $"{d3620}");
        }

        public void WriteD149_SV_AL_N2_UPPER_LIMIT(int upperLimit)
        {
            var d149 = upperLimit.ToHex();

            Write(DM.D149_SV_AL_N2_UPPER_LIMIT, $"{d149}");
        }

        #endregion

        #region Read
        public void Read(int[] ch, int[] readcount)
        {
            for (int i = 0; i < ch.Length; i++)
            {
                if (ch[i] != -1 && readcount[i] > 0)
                {
                    lock (_writeLocker)
                    {
                        _writeRequests?.Add(new Command(RD, ch[i], readcount[i], ""));
                    }
                }
            }
        }

        public void ReadElectricEnergyMemorys()
        {
            int[] address = new int[] { 4300, 4328, 4440, 4450, 4500, 4800, 4830, 4860 };
            int[] readcount = new int[] { 28, 20, 4, 4, 4, 30, 30, 2 };

            Read(address, readcount);
        }

        public void ReadN2FlowMemorys()
        {
            int[] address = new int[] { 4600, 4628, 4740, 4750, 4760, 4900, 4930, 4960 };
            int[] readcount = new int[] { 28, 20, 4, 4, 4, 30, 30, 2 };

            Read(address, readcount);
        }
        #endregion

        #region receive
        private void DiscardBuffer()
        {
            try
            {
                if (IsOpen)
                {
                    DiscardInBuffer();
                    DiscardOutBuffer();
                    Debugs.Get.OmronPLC1?.Info();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error(ex);
            }
        }

        private enum PLC_RESPONSE_VALIDATION_RESULT
        {
            VALID = 0,
            INVALID_FRAME,
            CHECKSUM_ERROR,
            PLC_RESPONSE_ERROR,
            INVALID_DATA,
            SERIAL_PORT_ERROR,
        }

        private void This_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            if (_isEnding)
            {
                return;
            }

            lock (_communicationCycleLocker)
            {
                if (_isEnding)
                {
                    return;
                }

                var detail = $"SerialError={e.EventType}";
                Debugs.Get.OmronPLC1?.Error($"[PLC 시리얼 오류] Port={PortName} | {detail}");
                _validResponseCount = 0;

                if (_awaitingResponse)
                {
                    RecordResponseError(PLC_RESPONSE_VALIDATION_RESULT.SERIAL_PORT_ERROR, detail, "");
                }
            }
        }

        private void This_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (_isEnding)
            {
                return;
            }

            lock (_communicationCycleLocker)
            {
                if (_isEnding)
                {
                    return;
                }

                This_DataReceivedLocked(sender, e);
            }
        }

        private void This_DataReceivedLocked(object sender, SerialDataReceivedEventArgs e)
        {
            if (_isEnding)
            {
                return;
            }

            string input;

            try
            {
                input = ReadExisting();
            }
            catch (IOException ex)
            {
                HandleSerialReadError(ex);
                return;
            }
            catch (InvalidOperationException ex)
            {
                HandleSerialReadError(ex);
                return;
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error($"[PLC 수신 내부 처리 오류] {ex}");
                Debugs.Get.MMI?.Error(ex);
                return;
            }

            if (string.IsNullOrEmpty(input))
            {
                return;
            }

            string response;
            try
            {
                if (!TryTakeResponseFrame(input, out response))
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error($"[PLC 프레임 조립 내부 오류] {ex}");
                Debugs.Get.MMI?.Error(ex);
                return;
            }

            lock (_communicationCycleLocker)
            {
                if (_isEnding)
                {
                    return;
                }

                if (!_awaitingResponse)
                {
                    Debugs.Get.OmronPLC1?.Info(
                        $"[PLC 예상 외 응답 무시] Generation={_requestGeneration} | Raw={SanitizeResponse(response)}");
                    return;
                }

                try
                {
                    PLC_RESPONSE_VALIDATION_RESULT validationResult;
                    string validationDetail;
                    string responseMessage;
                    bool isCommandMessage;

                    if (TryValidateResponse(
                        response,
                        out validationResult,
                        out validationDetail,
                        out responseMessage,
                        out isCommandMessage))
                    {
                        var address = _willWriteAddress;
                        var requestMessage = _willWriteData;

                        _awaitingResponse = false;
                        _errorCount = 0;
                        _errorTimer?.Stop();

                        lock (_responseStateLocker)
                        {
                            ResetResponseErrorEvidence();
                            _responseErrorLoggedForCurrentRequest = false;
                        }

                        if (_validResponseCount < 2)
                        {
                            _validResponseCount++;
                        }
                        if (!IsDisconnected || _validResponseCount >= 2)
                        {
                            SetCommunicationState(PLC_COMMUNICATION_STATE.NORMAL, "Valid PLC response");
                        }

                        ProcessValidatedResponse(address, requestMessage, responseMessage, isCommandMessage);
                        DiscardBuffer();
                        WriteTimer100ms_Start();
                    }
                    else
                    {
                        _validResponseCount = 0;
                        RecordResponseError(validationResult, validationDetail, response);
                        DiscardBuffer();
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.OmronPLC1?.Error($"[PLC 응답 처리 내부 오류] {ex}");
                    Debugs.Get.MMI?.Error(ex);

                    if (!_awaitingResponse)
                    {
                        WriteTimer100ms_Start();
                    }
                }
            }
        }

        private void HandleSerialReadError(Exception ex)
        {
            lock (_communicationCycleLocker)
            {
                if (_isEnding)
                {
                    return;
                }

                Debugs.Get.OmronPLC1?.Error(ex);

                if (!IsOpen)
                {
                    _awaitingResponse = false;
                    _errorTimer?.Stop();
                    SetCommunicationState(PLC_COMMUNICATION_STATE.PORT_CLOSED, ex.Message);
                    PortOpenTimer_Start();
                }
                else if (_awaitingResponse)
                {
                    RecordResponseError(
                        PLC_RESPONSE_VALIDATION_RESULT.SERIAL_PORT_ERROR,
                        ex.Message,
                        "");
                }
            }
        }

        private bool TryTakeResponseFrame(string input, out string response)
        {
            response = "";

            lock (_responseStateLocker)
            {
                _inputData += input;
                _inputData = _inputData.TrimStart('\r', '\n');

                var starIndex = _inputData.IndexOf("*", StringComparison.Ordinal);
                if (starIndex < 0)
                {
                    return false;
                }

                var candidate = _inputData.Substring(0, starIndex + 1);
                var startIndex = candidate.LastIndexOf("@", StringComparison.Ordinal);
                response = startIndex >= 0 ? candidate.Substring(startIndex) : candidate;

                // 요청 하나에 응답 하나만 처리한다. 뒤늦게 분리 수신된 CR이나 중복 프레임은
                // 다음 요청의 응답으로 오인하지 않도록 여기서 소비한다.
                _inputData = "";
                return true;
            }
        }

        private bool TryValidateResponse(
            string response,
            out PLC_RESPONSE_VALIDATION_RESULT validationResult,
            out string validationDetail,
            out string responseMessage,
            out bool isCommandMessage)
        {
            validationResult = PLC_RESPONSE_VALIDATION_RESULT.INVALID_FRAME;
            validationDetail = "Response frame is empty";
            responseMessage = "";
            isCommandMessage = false;

            if (_willWriteAddress < 0 || string.IsNullOrEmpty(_willWriteData))
            {
                validationDetail = "No pending PLC request";
                return false;
            }

            if (string.IsNullOrEmpty(response) || !response.StartsWith("@"))
            {
                validationDetail = "Response does not start with @";
                return false;
            }

            var starIndex = response.IndexOf("*");
            if (starIndex < 2)
            {
                validationDetail = "Response terminator or checksum is missing";
                return false;
            }

            var message = response.Substring(0, starIndex - 2);
            var receivedChecksum = response.Substring(starIndex - 2, 2);
            var calculatedChecksum = GetCheckSumHexString(message);

            if (!receivedChecksum.Equals(calculatedChecksum, StringComparison.OrdinalIgnoreCase))
            {
                validationResult = PLC_RESPONSE_VALIDATION_RESULT.CHECKSUM_ERROR;
                validationDetail = $"FCS={receivedChecksum}/{calculatedChecksum}";
                return false;
            }

            if (message.Length < 7)
            {
                validationDetail = $"Response length={message.Length}, minimum=7";
                return false;
            }

            var expectedHeader = _willWriteData.Length >= 5
                ? _willWriteData.Substring(0, 5)
                : "";
            var responseHeader = message.Substring(0, 5);

            if (!responseHeader.Equals(expectedHeader, StringComparison.OrdinalIgnoreCase))
            {
                validationDetail = $"Header={responseHeader}/{expectedHeader}";
                return false;
            }

            var endCode = message.Substring(5, 2);
            if (!endCode.Equals("00", StringComparison.OrdinalIgnoreCase))
            {
                validationResult = PLC_RESPONSE_VALIDATION_RESULT.PLC_RESPONSE_ERROR;
                validationDetail = $"EndCode={endCode}";
                return false;
            }

            if (responseHeader.EndsWith(Command.READ_DATA_AREA_HEADER, StringComparison.OrdinalIgnoreCase))
            {
                var expectedLength = _willWriteCount * 4 + 7;
                if (message.Length != expectedLength)
                {
                    validationDetail = $"ReadLength={message.Length}/{expectedLength}";
                    return false;
                }

                var data = message.Substring(7);
                if (!data.IsHex())
                {
                    validationResult = PLC_RESPONSE_VALIDATION_RESULT.INVALID_DATA;
                    validationDetail = "ReadData=NonHex";
                    return false;
                }

                isCommandMessage = false;
            }
            else if (responseHeader.EndsWith(Command.WRITE_DATA_AREA_HEADER, StringComparison.OrdinalIgnoreCase))
            {
                if (message.Length != 7)
                {
                    validationDetail = $"WriteLength={message.Length}/7";
                    return false;
                }

                isCommandMessage = true;
            }
            else
            {
                validationDetail = $"UnsupportedHeader={responseHeader}";
                return false;
            }

            validationResult = PLC_RESPONSE_VALIDATION_RESULT.VALID;
            validationDetail = "";
            responseMessage = message;
            return true;
        }

        private void RecordResponseError(
            PLC_RESPONSE_VALIDATION_RESULT validationResult,
            string detail,
            string response)
        {
            lock (_responseStateLocker)
            {
                if (_responseErrorLoggedForCurrentRequest)
                {
                    return;
                }

                _responseErrorLoggedForCurrentRequest = true;
                _lastResponseErrorDetail = detail ?? "";

                if (validationResult == PLC_RESPONSE_VALIDATION_RESULT.PLC_RESPONSE_ERROR)
                {
                    _plcResponseErrorCount++;
                }
                else if (validationResult == PLC_RESPONSE_VALIDATION_RESULT.SERIAL_PORT_ERROR)
                {
                    _serialPortErrorCount++;
                }
                else
                {
                    _invalidResponseCount++;
                }

                var raw = SanitizeResponse(response);

                Debugs.Get.OmronPLC1?.Error(
                    $"[PLC 응답 검증 실패] Port={PortName} | Generation={_requestGeneration} | " +
                    $"Request=D{_willWriteAddress}/{_willWriteCount} | " +
                    $"Type={validationResult} | Detail={_lastResponseErrorDetail} | Raw={raw}");
            }
        }

        private static string SanitizeResponse(string response)
        {
            var value = (response ?? "")
                .Replace("\r", "<CR>")
                .Replace("\n", "<LF>");

            return value.Length > 80 ? value.Substring(0, 80) + "..." : value;
        }

        private string GetCheckSumHexString(string message)
        {
            if (message.Length > 0)
            {
                char[] c = message.ToCharArray();
                int bcc = Convert.ToInt32(c[0]);
                for (int i = 1; i < c.Length; i++)
                {
                    bcc ^= Convert.ToInt32(c[i]);
                }
                return String.Format("{0:X2}", bcc);
            }
            return "";
        }

        private void ProcessValidatedResponse(
            int address,
            string requestMessage,
            string responseMessage,
            bool isCommandMessage)
        {
            string message;
            try
            {
                message = isCommandMessage
                    ? requestMessage.Substring(9)
                    : responseMessage.Substring(7);
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error($"[PLC 응답 변환 내부 오류] D{address} | {ex}");
                Debugs.Get.MMI?.Error(ex);
                return;
            }

            if (!(message?.IsHex() ?? false))
            {
                Debugs.Get.OmronPLC1?.Error("[PLC 응답 적용 실패] 데이터가 16진수가 아닙니다.");
                return;
            }
            try
            {
                OnMessageReceived(address, message);
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error($"[PLC 응답 적용 내부 오류] D{address} | {ex}");
                Debugs.Get.MMI?.Error(ex);
            }

            try
            {
                if (!_IsFirst && IsCommandMessage(address, isCommandMessage))
                {
                    _cmdMsgsIdx++;
                }
                else
                {
                    _mntMsgsIdx++;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.OmronPLC1?.Error($"[PLC 요청 순번 처리 내부 오류] D{address} | {ex}");
                Debugs.Get.MMI?.Error(ex);
            }
        }

        private void Download_AntiWarp()
        {
            if (PREF.Get().UseAntiFlex)
            {
                AddReadRequestMessages(RD, DM.D6018_SV_ANTI_WARP_PCB_LENG_F, 1);
                AddReadRequestMessages(RD, DM.D6012_SV_ANTI_WARP_PIN_POINT_F, 1);
                AddReadRequestMessages(RD, DM.D6016_SV_ANTI_WARP_LIMIT_F, 1);
                AddReadRequestMessages(RD, DM.D6180_SV_ANTI_WARP_PCB_LENG_R, 1);
                AddReadRequestMessages(RD, DM.D6188_SV_ANTI_WARP_PIN_POINT_R, 1);
                AddReadRequestMessages(RD, DM.D6196_SV_ANTI_WARP_LIMIT_R, 1);
                AddReadRequestMessages(RD, DM.D6010_SV_ANTI_WARP_SET_PNT, 1);
                AddReadRequestMessages(RD, DM.D6014_SV_ANTI_WARP_OFFSET, 1);
            }
        }
        #endregion

        #region barcode
        private string GetValue_D5549BcdSysType()
        {
            string value = "0000";

            _main.Yura_EnableBarcodeScanner(ref value);
            _main.KSH_UseScanner(ref value);
            _main.STF_UseScanner(ref value);
            _main.INFAC_UseScanner(ref value);
            _main.YOUNGHWA_UseScanner(ref value);
            _main.DWE_UseScanner(ref value);
            _main?.MOBASE_UseScanner(ref value);
            if (PREF2.Get.IsKS2 && KyungSin2.SV.Get.UseScanner)
            {
                value = "0001";
            }
            if (PREF2.Get.IsPungsan)
            {
                value = "0001";
            }

            return value;
        }

        private static bool IsBcdSysUsed()
        {
            return PREF.Get().SetUseScanner ||
                PREF.Get().UseKSH ||
                (PREF.Get().SSMD_GEMUsed && PREF.Get().SSMD_ADCUsed) ||
                PREF.Get().IsSEMT ||
                PREF.Get().IsYoungHwa ||
                PREF.Get().IsDWE ||
                PREF2.Get.IsKS2 ||
                PREF2.Get.IsPungsan;
        }

        public void ChangeD5549BcdSysType(BcdSysType type)
        {
            if (type == BcdSysType.NONE)
            {
                Write(DM.D5549_SV_BRCD_USE, 0x0000);
            }
            else if (type == BcdSysType.MES)
            {
                Write(DM.D5549_SV_BRCD_USE, 0x0001);
            }
            else if (type == BcdSysType.PLC)
            {
                Write(DM.D5549_SV_BRCD_USE, 0x0002);
            }
        }
        #endregion

        #region smema
        /// <summary>
        /// 새 바코드 확인이 시작되는 레인의 차단 비트를 세우고 이전 투입 허가 비트를 내린다.
        /// NE7119에서는 D1206.04/05가 W476.04/05 차단 조건이고 D1206.12/13이
        /// Confirm=T 이후에만 세워야 하는 투입 허가 SET 비트이므로 두 상태를 한 워드로 함께 갱신한다.
        /// </summary>
        public void WriteD1206_SmemaScanPending(Lane lane)
        {
            var value = PV.Get.D1206;

            if (lane.HasFlag(Lane.Lane1))
            {
                value = value.SetBit(true, 4);
                value = value.SetBit(false, 12);
            }
            if (lane.HasFlag(Lane.Lane2))
            {
                value = value.SetBit(true, 5);
                value = value.SetBit(false, 13);
            }
            if (lane.HasFlag(Lane.Lane3))
            {
                value = value.SetBit(true, 6);
                value = value.SetBit(false, 14);
            }
            if (lane.HasFlag(Lane.Lane4))
            {
                value = value.SetBit(true, 7);
                value = value.SetBit(false, 15);
            }

            PV.Get.D1206 = value;
            Write(DM.D1206_BarcodeSystemSwitch, value);
        }

        public void WriteD1206_04_SmemaBlock(Lane lane, bool block)
        {
            if (lane.HasFlag(Lane.Lane1))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(block, 4);
            }
            if (lane.HasFlag(Lane.Lane2))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(block, 5);
            }
            if (lane.HasFlag(Lane.Lane3))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(block, 6);
            }
            if (lane.HasFlag(Lane.Lane4))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(block, 7);
            }
            if (lane.HasFlag(Lane.All))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(block, 4);
                PV.Get.D1206 = PV.Get.D1206.SetBit(block, 5);
                PV.Get.D1206 = PV.Get.D1206.SetBit(block, 6);
                PV.Get.D1206 = PV.Get.D1206.SetBit(block, 7);
            }
            Write(DM.D1206_BarcodeSystemSwitch, PV.Get.D1206);
        }

        public void WriteD1206_12_SmemaPulse(Lane lane)
        {
            if (lane.HasFlag(Lane.Lane1))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(true, 12);
            }
            if (lane.HasFlag(Lane.Lane2))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(true, 13);
            }
            if (lane.HasFlag(Lane.Lane3))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(true, 14);
            }
            if (lane.HasFlag(Lane.Lane4))
            {
                PV.Get.D1206 = PV.Get.D1206.SetBit(true, 15);
            }
            Write(DM.D1206_BarcodeSystemSwitch, PV.Get.D1206);
        }

        public void WriteD1207_ToggleAlarm(REF.ALARM_TOGGLE index)
        {
            PV.Get.D1207 = PV.Get.D1207.SetBit(true, (int)index);
            Write(DM.D1207_AlarmButtons3, PV.Get.D1207);
            // 260727 jdh 테스트용 주석
            //Write(DM.D1205_AlarmOccurred3, PV.Get.D1207); 
        }

        public void WriteD1207_12_ScannerError(Lane lane)
        {
            if (lane.HasFlag(Lane.Lane1))
            {
                PV.Get.D1207 = PV.Get.D1207.SetBit(true, 12);
            }
            if (lane.HasFlag(Lane.Lane2))
            {
                PV.Get.D1207 = PV.Get.D1207.SetBit(true, 13);
            }
            if (lane.HasFlag(Lane.Lane3))
            {
                PV.Get.D1207 = PV.Get.D1207.SetBit(true, 14);
            }
            if (lane.HasFlag(Lane.Lane4))
            {
                PV.Get.D1207 = PV.Get.D1207.SetBit(true, 15);
            }
            Write(DM.D1207_AlarmButtons3, PV.Get.D1207);
        }

        public void WriteD1207_08_BarcodeError(Lane lane)
        {
            if (lane.HasFlag(Lane.Lane1))
            {
                PV.Get.D1207 = PV.Get.D1207.SetBit(true, 8);
            }
            if (lane.HasFlag(Lane.Lane2))
            {
                PV.Get.D1207 = PV.Get.D1207.SetBit(true, 9);
            }
            if (lane.HasFlag(Lane.Lane3))
            {
                PV.Get.D1207 = PV.Get.D1207.SetBit(true, 10);
            }
            if (lane.HasFlag(Lane.Lane4))
            {
                PV.Get.D1207 = PV.Get.D1207.SetBit(true, 11);
            }
            Write(DM.D1207_AlarmButtons3, PV.Get.D1207);
        }

        // 261125 lkb 삼현 제품 NG 알람
        public void WriteD1207_12_ProductNG()
        {
            if (!PREF2.Get.isSamHyun) return;

            PV.Get.D1207 = PV.Get.D1207.SetBit(true, 12);
            Write(DM.D1207_AlarmButtons3, PV.Get.D1207);
        }

        // 261125 lkb 삼현 중복 바코드 알람
        public void WriteD1207_13_DuplicateBarcode()
        {
            if (!PREF2.Get.isSamHyun) return;

            PV.Get.D1207 = PV.Get.D1207.SetBit(true, 13);
            Write(DM.D1207_AlarmButtons3, PV.Get.D1207);
        }

        // 261030 동아전기 부품 바코드 알람
        public void SetScannerAlarm()
        {
            int val = PV.Get.D1155;
            val = val.SetBit(0);
            Write(DM.D1155_Alarm_ScannerErrorAll, val);
        }

        public void WriteD1258_04_Error(bool IsOn)
        {
            int D1258 = PV.Get.D1258;
            D1258 = D1258.SetBit(IsOn, 4);

            Write(DM.D1258_AlarmOccurred4, D1258);
        }
        /// <summary>
        /// 풍산 제품투입 인터락 알람
        /// lkb 풍산 전용으로 필요하면 풍산 이외 사용가능
        /// </summary>
        /// <param name="isOn"></param>
        public void WriteD1258_06_Error(bool isOn)
        {
            if (PREF2.Get.IsPungsan)
            {
                int D1258 = PV.Get.D1258;
                D1258 = D1258.SetBit(isOn, 6);

                Write(DM.D1258_AlarmOccurred4, D1258);
            }
        }

        public void WriteD3602_00_STD_TSM_READY(bool isREADY)
        {
            int D3602 = PV.Get.D3602.SetBit(isREADY, 0);

            // NAMUGA_TEST_260922
            /*Console.WriteLine(
                 $"[{DateTime.Now:HH:mm:ss.fff}]" +
                $"[NAMUGA_TEST][MMI][D3602 WRITE] " +
                $"READY={isREADY}, " +
                $"Before=0x{PV.Get.D3602:X4}, " +
                $"Write=0x{D3602:X4}");*/

            Write(DM.D3602_STD_TSM_BARCODE, D3602);
        }

        public void WriteD3602_02_1LSCANNEROK()
        {
            int D3602 = PV.Get.D3602.SetBit(true, 2);

            // TEST_260922
          /*  Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss.fff}][MMI][D3602 WRITE] " +
                $"Lane=1, ScannerOK=ON, " +
                $"Before=0x{PV.Get.D3602:X4}, " +
                $"Write=0x{D3602:X4}");*/

            Write(DM.D3602_STD_TSM_BARCODE, D3602);
        }
        public void WriteD3602_06_2LSCANNEROK()
        {
            int D3602 = PV.Get.D3602.SetBit(true, 6);

            // TEST_260922
            /*Console.WriteLine(
            $"[{DateTime.Now:HH:mm:ss.fff}][MMI][D3602 WRITE] " +
            $"Lane=2, ScannerOK=ON, " +
            $"Before=0x{PV.Get.D3602:X4}, " +
            $"Write=0x{D3602:X4}");*/

            Write(DM.D3602_STD_TSM_BARCODE, D3602);
        }
        /// <summary>
        /// 261125 lkb 제품배출 허용시간 설정
        /// sec -> 0.1sec
        /// </summary>
        public void WriteD3603_ProductExitTimeout(int value)
        {
            if (value < 1 || value > 6553)
                return;

            Write(DM.D3603_ProductExitTimeout, value * 10);
        }

        public void WriteD5549_SetBarcodeMode(BARCODE_MODE mode)
        {
            Write(DM.D5549_SV_BRCD_USE, (int)mode);
        }

        public void WriteD5548_PassPCB(bool pass)
        {
            if (pass)
            {
                Write(DM.D5548_SV_BRCD_RESET_1, 1);
            }
            else
            {
                Write(DM.D5548_SV_BRCD_RESET_1, 2);
            }
        }

        public void WriteD1207_04_ToggleRtsmError()
        {
            WriteD1207_ToggleAlarm(REF.ALARM_TOGGLE.B04_RTSM_ERROR);
        }

        public void WriteD1207_06_ToggleAlarm_BmMonitor()
        {
            PV.Get.D1207 = PV.Get.D1207.SetBit(6);
            Write(DM.D1207_AlarmButtons3, PV.Get.D1207);
        }

        public void WriteD1207_05_ToggleBMTimeout(bool error)
        {
            PV.Get.D1207 = PV.Get.D1207.SetBit(error, 5);
            Write(DM.D1207_AlarmButtons3, PV.Get.D1207);
        }


        // 알람 리셋 버튼으로 해제된다.
        public void WirteD1246_00_BuzzerOn(bool on)
        {
            Write(DM.D1246_BuzzerSwitch, PLC.Get[(int)DM.D1246_BuzzerSwitch].SetBit(on, 0));
        }

        // 알람 리셋 버튼으로 해제된다.
        public void WirteD1247_00_TriggerAlarm(bool on)
        {
            Write(DM.D1247_AlarmSwitch, PLC.Get[(int)DM.D1247_AlarmSwitch].SetBit(on, 0));
        }

        public void WriteD1215_00_SetSleepModeState(REF.SLEEP_MODE_STATE state)
        {
            Write(DM.D1215_SleepModeState, (int)state);
        }

        public void WriteD1206_00_ToggleRescan()
        {
            PV.Get.D1206 = PV.Get.D1206.SetBit(0);
            Write(DM.D1206_BarcodeSystemSwitch, PV.Get.D1206);
        }
        #endregion

    }
}
