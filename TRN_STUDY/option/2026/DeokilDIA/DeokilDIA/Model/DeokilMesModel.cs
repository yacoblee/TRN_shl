using DeokilDIA.Data;
using DeokilDIA.Lib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeokilDIA.Model
{
    public class DeokilMesModel : IDisposable
    {
        #region Config

        private DeokilMesConfig _config;

        public bool UseAutoStart
        {
            get { return _config.UseAutoStart; }
            set { if (_config.UseAutoStart != value) { _config.UseAutoStart = value; } }
        }
        public bool UseMes
        {
            get { return _config.UseMes; }
            set { if (_config.UseMes != value) { _config.UseMes = value; } }
        }
        public string Ip
        {
            get { return _config.Ip; }
            set { if (_config.Ip != value) { _config.Ip = value; } }
        }
        public int Port
        {
            get { return _config.Port; }
            set { if (_config.Port != value) { _config.Port = value; } }
        }
        public int ReconnectInterval
        {
            get { return _config.ReconnectInterval; }
            set { if (_config.ReconnectInterval != value) { _config.ReconnectInterval = value; } }
        }
        public int PollingIntervalMilliseconds
        {
            get { return _config.PollingIntervalMilliseconds; }
            set { if (_config.PollingIntervalMilliseconds != value) { _config.PollingIntervalMilliseconds = value; } }
        }
        public int Timeout
        {
            get { return _config.Timeout; }
            set { if (_config.Timeout != value) { _config.Timeout = value; } }
        }
        public int ResendCount
        {
            get { return _config.ResendCount; }
            set { if (_config.ResendCount != value) { _config.ResendCount = value; } }
        }
        public string EquipmentId
        {
            get { return _config.EquipmentId; }
            set
            {
                string equipmentId = (value ?? "").Trim();
                if (_config.EquipmentId != equipmentId)
                {
                    _config.EquipmentId = equipmentId;
                    SetEquipmentVerified(false);
                }
            }
        }
        public bool IsLoggedIn
        {
            get
            {
                lock (_loginLock)
                {
                    return _loginPhase == DeokilMesLoginPhase.Verified;
                }
            }
        }
        public string LoginEmployeeId
        {
            get
            {
                lock (_loginLock)
                {
                    return _loginInfo.EmployeeId;
                }
            }
        }
        public string LoginEmployeeName
        {
            get
            {
                lock (_loginLock)
                {
                    return _loginInfo.EmployeeName;
                }
            }
        }
        public bool IsEmployeeIdentityVerified
        {
            get
            {
                lock (_loginLock)
                {
                    return _loginInfo.IsEmployeeIdentityVerified;
                }
            }
        }
        public List<DeokilMesEquipmentInfo> EquipmentList
        {
            get
            {
                lock (_equipmentLock)
                {
                    return _equipmentList.Select(equipment => equipment.Clone()).ToList();
                }
            }
        }
        public List<DeokilMesEquipmentInfo> RegisteredEquipmentList
        {
            get
            {
                return RegisteredReflowEquipmentIds.Select(id => new DeokilMesEquipmentInfo
                {
                    EquipmentId = id,
                    ProcessCode = "REF01"
                }).ToList();
            }
        }
        public string SelectedEquipmentText
        {
            get
            {
                lock (_equipmentLock)
                {
                    if (_selectedEquipment == null) { return EquipmentId; }
                    return _selectedEquipment.DisplayText;
                }
            }
        }
        public string SelectedBarcodeType
        {
            get
            {
                lock (_equipmentLock)
                {
                    return _selectedEquipment == null ? "" : _selectedEquipment.BarcodeType;
                }
            }
        }
        public string SelectedBarcodeTypeText
        {
            get
            {
                lock (_equipmentLock)
                {
                    return _selectedEquipment == null ? "" : _selectedEquipment.BarcodeTypeText;
                }
            }
        }
        public bool IsSelectedBarcodeTypeDefined
        {
            get
            {
                string barcodeType = (SelectedBarcodeType ?? "").Trim().ToUpperInvariant();
                return barcodeType == "M" || barcodeType == "P" || barcodeType == "I";
            }
        }
        public bool IsEquipmentVerified
        {
            get
            {
                lock (_equipmentLock)
                {
                    return _isEquipmentVerified;
                }
            }
        }
        public bool IsEquipmentSearchPending
        {
            get
            {
                lock (_equipmentLock)
                {
                    return _isEquipmentSearchPending;
                }
            }
        }
        public bool RequiresReconnect => _responseSyncLost;
        public bool IsReady => IsConnected && IsLoggedIn && IsEquipmentVerified &&
            (!WorkflowState.WorkOrderRecipeSelection.IsConfigured || _isWorkOrderRecipeReady) && !RequiresReconnect;
        public DeokilMesWorkflowState WorkflowState => DeokilMesWorkflowState.Create(_config.Workflow);

        #endregion

        #region Event

        public event EventHandler<string> LogOccurred;
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> DataReceived;
        public event EventHandler<DeokilAlarm> AlarmOccurred;
        public event EventHandler<DeokilMesLoginInfo> LoginStateChanged;
        public event EventHandler EquipmentListChanged;
        public event EventHandler<DeokilBarcodeSearchResult> BarcodeSearchCompleted;
        public event EventHandler<DeokilMesWorkOrderRecipeSelectionRequest> WorkOrderRecipeSelectionRequested;
        public event EventHandler<DeokilMesInspectionResultAcknowledgement> InspectionResultAcknowledged;
        public event EventHandler<DeokilMesInspectionDeliveryStatusChanged> InspectionResultDeliveryStatusChanged;

        #endregion

        // 26.06.10 ssy 덕일 산업 DIMES 패킷 처리
        // - 송신은 248 byte header + CP949 body 형식으로 구성한다.
        // - 26.06.12 ssy 이엠포커스 C#Client SendMessage 예제 기준으로 빈 헤더 필드는 NULL로 보낸다.
        // - TR00001은 MMI 로그인 절차에서 MES 회신 OK를 받은 뒤 MMI 로그인 성공으로 인정한다.
        // - TR95009 조회 응답은 RCnt 기준으로 모은 뒤 배열 전체의 XOUT 결과를 판정한다.
        // - TR95032 body는 세미콜론 구분 문자열이며 DeokilReflowResult 필드 순서를 그대로 따른다.
        // - 수신은 TotLength 기준으로 buffer를 조립해 partial packet과 연속 packet을 모두 처리한다.
        // - ErrGu 오류, XOUT3, 전 배열 XOUT1/2는 조회 요청 단위로 판정해 투입을 거절한다.
        private const int DimesHeaderSize = 248;
        private const int DimesHeaderBodySize = 244;
        private const byte DimesPacketSearch = 0x90;
        private const byte DimesPacketInput = 0x92;
        private const byte DimesPacketPolling = 0x10;
        private const byte DimesSqlGu = 0x05;
        private const int DimesTrPolling = 0;
        private const int DimesTrLogin = 1;
        private const int DimesTrEquipmentSearch = 95001;
        private const int DimesTrBarcodeSearch = 95009;
        private const int DimesSequentialResponseSettleMs = 250;
        private static readonly Encoding DimesEncoding = Encoding.GetEncoding(949);
        private static readonly string[] RegisteredReflowEquipmentIds = { "S1-REF01-001", "S2-REF01-001" };

        private readonly DeokilTcp _deokilTcp;
        private readonly List<byte> _receiveBuffer = new List<byte>();
        private readonly object _bufferLock = new object();
        private readonly Queue<MesSendItem> _sendQueue = new Queue<MesSendItem>();
        private MesSendItem _currentItem;
        private readonly object _queueLock = new object();
        private readonly System.Timers.Timer _timeoutTimer;
        private readonly System.Timers.Timer _sequentialResponseTimer;
        private readonly System.Timers.Timer _pollingTimer;
        private readonly object _pollingTimerLock = new object();
        private bool _pollingTimerDisposed;
        private int _pollingSendActive;
        private long _lastLoggedPollingEpoch = -1;
        private int _disposed;
        private readonly object _loginLock = new object();
        private readonly ManualResetEvent _loginWaitHandle = new ManualResetEvent(false);
        private DeokilMesLoginInfo _loginInfo = new DeokilMesLoginInfo();
        private DeokilMesLoginInfo _lastLoginResult;
        private DeokilMesLoginPhase _loginPhase;
        private int _sessionEpoch;
        private readonly object _equipmentLock = new object();
        private List<DeokilMesEquipmentInfo> _equipmentList;
        private DeokilMesEquipmentInfo _selectedEquipment;
        private bool _isEquipmentVerified;
        private long _equipmentVerificationGeneration;
        private bool _isEquipmentSearchPending;
        private bool _isWorkOrderRecipeReady;
        private string _activeWorkOrderId = "";
        private string _activeRecipeFileName = "";
        private volatile bool _responseSyncLost;
        private bool _isCompletingItem;

        public bool IsStarted => _deokilTcp.IsStarted;
        public bool IsConnected => _deokilTcp.IsConnected;
        public int InspectionResultTrCode => _config != null
            ? _config.InspectionResultTrCode
            : DeokilMesConfig.DefaultInspectionResultTrCode;

        public DeokilMesModel(DeokilMesConfig config)
        {
            _config = config;
            _equipmentList = RegisteredReflowEquipmentIds.Select(id => new DeokilMesEquipmentInfo
            {
                EquipmentId = id,
                ProcessCode = "REF01"
            }).ToList();
            _selectedEquipment = _equipmentList.FirstOrDefault(equipment =>
                string.Equals(equipment.EquipmentId, EquipmentId, StringComparison.OrdinalIgnoreCase));

            _deokilTcp = new DeokilTcp();
            _deokilTcp.StartStateChanged += OnStartStateChanged;
            _deokilTcp.ConnectStateChanged += OnConnectStateChanged;
            _deokilTcp.LogOccurred += OnLogOccurred;
            _deokilTcp.AlarmOccurred += OnAlarmOccurred;
            _deokilTcp.DataReceived += OnDataReceived;

            _timeoutTimer = new System.Timers.Timer();
            _timeoutTimer.Interval = Timeout;
            _timeoutTimer.Elapsed += TimeoutCheck;

            _sequentialResponseTimer = new System.Timers.Timer(DimesSequentialResponseSettleMs);
            _sequentialResponseTimer.AutoReset = false;
            _sequentialResponseTimer.Elapsed += CompleteSequentialResponse;

            _pollingTimer = new System.Timers.Timer();
            _pollingTimer.AutoReset = true;
            _pollingTimer.Elapsed += SendPolling;

            if (UseAutoStart && IPAddress.TryParse(Ip, out IPAddress ipAddress)) { Start(); }
        }
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0) { return; }
            CompleteLogin(new DeokilMesLoginInfo { Message = "MES Disposed" });
            SetEquipmentVerified(false);
            SetEquipmentSearchPending(false);
            _timeoutTimer.Stop();
            _timeoutTimer.Elapsed -= TimeoutCheck;
            _timeoutTimer.Dispose();
            _sequentialResponseTimer.Stop();
            _sequentialResponseTimer.Elapsed -= CompleteSequentialResponse;
            _sequentialResponseTimer.Dispose();
            DisposePollingTimer();
            if (_deokilTcp != null)
            {
                // Invalidate/close the transport before classifying queued results.
                // Otherwise a guarded task classified as CancelledBeforeSend could
                // start WriteAsync immediately afterwards and be replayed on restart.
                _deokilTcp.Dispose();
                lock (_queueLock)
                {
                    // A guarded callback may already have removed the item from
                    // the queue and be publishing its durable delivery status.
                    // Keep Dispose from returning (and the UI from detaching the
                    // journal handler) until that publication finishes.
                    while (_isCompletingItem) { Monitor.Wait(_queueLock); }
                }
                CancelPendingRequests("MES Disposed");
                _deokilTcp.StartStateChanged -= OnStartStateChanged;
                _deokilTcp.ConnectStateChanged -= OnConnectStateChanged;
                _deokilTcp.LogOccurred -= OnLogOccurred;
                _deokilTcp.AlarmOccurred -= OnAlarmOccurred;
                _deokilTcp.DataReceived -= OnDataReceived;
            }
            else
            {
                CancelPendingRequests("MES Disposed");
            }
            _loginWaitHandle.Close();
        }
        private void OnStartStateChanged(object sender, EventArgs e)
        {
            StartStateChanged?.Invoke(this, e);
        }
        private void OnConnectStateChanged(object sender, EventArgs e)
        {
            if (Volatile.Read(ref _disposed) != 0) { return; }
            if (!IsConnected)
            {
                StopPollingTimer();
                CompleteLogin(new DeokilMesLoginInfo { Message = "MES Disconnected" });
                SetEquipmentVerified(false);
                SetEquipmentSearchPending(false);
                lock (_bufferLock) { _receiveBuffer.Clear(); }
                CancelPendingRequests("MES Disconnected");
            }
            else
            {
                _responseSyncLost = false;
                StartPollingTimer();
                lock (_queueLock)
                {
                    TrySendNext();
                }
            }
            ConnectStateChanged?.Invoke(this, e);
        }
        private void StopPollingTimer()
        {
            lock (_pollingTimerLock)
            {
                if (_pollingTimerDisposed) { return; }
                _pollingTimer.Stop();
            }
        }
        private void DisposePollingTimer()
        {
            lock (_pollingTimerLock)
            {
                if (_pollingTimerDisposed) { return; }
                _pollingTimerDisposed = true;
                _pollingTimer.Stop();
                _pollingTimer.Elapsed -= SendPolling;
                _pollingTimer.Dispose();
            }
        }
        private void StartPollingTimer()
        {
            int interval = PollingIntervalMilliseconds;
            if (interval <= 0 || !UseMes || !IsConnected || Volatile.Read(ref _disposed) != 0) { return; }

            lock (_pollingTimerLock)
            {
                if (_pollingTimerDisposed || Volatile.Read(ref _disposed) != 0 || !IsConnected) { return; }
                _pollingTimer.Stop();
                _pollingTimer.Interval = Math.Max(1000, interval);
                _pollingTimer.Start();
            }
        }
        private void SendPolling(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!UseMes || !IsConnected || PollingIntervalMilliseconds <= 0 ||
                Volatile.Read(ref _disposed) != 0) { return; }

            long connectionEpoch;
            lock (_queueLock)
            {
                // 일반 TR 송수신 자체가 세션 트래픽이므로 그 사이에는 Polling을
                // 끼워 넣지 않는다. Polling 예약도 같은 lock에서 확정하고,
                // 완료될 때까지 TrySendNext가 업무 TR을 시작하지 않게 한다.
                if (_currentItem != null || _sendQueue.Count > 0 || _responseSyncLost ||
                    Interlocked.CompareExchange(ref _pollingSendActive, 1, 0) != 0) { return; }
                connectionEpoch = _deokilTcp.ConnectionEpoch;
            }

            byte[] packet = BuildDimesPacket(DimesPacketPolling, DimesTrPolling, "");
            _deokilTcp.SendGuardedDetailed(packet, connectionEpoch, null, outcome =>
            {
                try
                {
                    if (Volatile.Read(ref _disposed) == 0 &&
                        outcome == DeokilTcpGuardedSendOutcome.Succeeded &&
                        Interlocked.Read(ref _lastLoggedPollingEpoch) != connectionEpoch)
                    {
                        Interlocked.Exchange(ref _lastLoggedPollingEpoch, connectionEpoch);
                        LogOccurred?.Invoke(this,
                            "DIMES Polling Sent: PacketId=0x10, TrCd=00000, no response expected.");
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref _pollingSendActive, 0);
                    if (Volatile.Read(ref _disposed) == 0)
                    {
                        lock (_queueLock) { TrySendNext(); }
                    }
                }
            });
        }
        private void OnLogOccurred(object sender, string e)
        {
            LogOccurred?.Invoke(this, e);
        }
        private void OnAlarmOccurred(object sender, DeokilAlarm e)
        {
            AlarmOccurred?.Invoke(this, e);
        }
        private void OnDataReceived(object sender, byte[] e)
        {
            List<DimesMessage> messages = new List<DimesMessage>();
            try
            {
                lock (_bufferLock)
                {
                    _receiveBuffer.AddRange(e);

                    while (_receiveBuffer.Count >= 4)
                    {
                        int totalLength = BitConverter.ToInt32(_receiveBuffer.Take(4).ToArray(), 0);
                        int packetLength = totalLength + 4;

                        if (totalLength < DimesHeaderBodySize)
                        {
                            _receiveBuffer.Clear();
                            throw new FormatException("DIMES Packet Length Error");
                        }

                        if (_receiveBuffer.Count < packetLength) { break; }

                        byte[] packet = _receiveBuffer.Take(packetLength).ToArray();
                        _receiveBuffer.RemoveRange(0, packetLength);
                        messages.Add(ParseDimesPacket(packet));
                    }
                }

                foreach (DimesMessage message in messages)
                {
                    HandleDimesReturn(message);
                    LogOccurred?.Invoke(this, message.TrCode == DimesTrLogin
                        ? $"[Recv] TR{message.TrCode} PacketId=0x{message.PacketId:X2} ErrGu=0x{(int)message.ErrGu:X2} " +
                          $"RCnt={message.RecordCount} MsgCd={message.MsgCd} Msg={message.Msg} Body=<redacted>"
                        : $"[Recv] {message}");
                }
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.DimesPacketError, ex.Message));
            }
        }
        private void HandleDimesReturn(DimesMessage message)
        {
            // DIMES V3 does not define a TR95032 success-response body or a
            // correlation key.  The result report therefore completes when its
            // TCP write completes.  A same-TR frame received before/after that
            // callback is telemetry only and must never keep the report queue
            // waiting or consume the next business request.
            if (message != null && message.TrCode == InspectionResultTrCode)
            {
                bool hasActiveNonResultWithSameTr;
                lock (_queueLock)
                {
                    // 호환 설정에서 결과 TR을 95011로 바꿔도 동일 TR을 쓰는 선택
                    // workflow 응답까지 결과 telemetry로 삼키지 않는다.
                    hasActiveNonResultWithSameTr = _currentItem != null &&
                        _currentItem.CommandType != DeokilMesCommandType.InspectionResult &&
                        _currentItem.TrCode == message.TrCode;
                }
                if (!hasActiveNonResultWithSameTr)
                {
                    DeokilMesInspectionDeliveryStatus status = EvaluateInspectionResultAcknowledgement(message);
                    RaiseInspectionResultAcknowledged(message, null, status);
                    DataReceived?.Invoke(this, message.ToString());
                    LogOccurred?.Invoke(this,
                        "TR95032 response retained as telemetry; one-way delivery status is unchanged.");
                    if (message.IsError || message.IsXoutStopRequired)
                    {
                        AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                            "TR95032 telemetry: " + message.ErrorText));
                    }
                    return;
                }
            }

            MesSendItem completedItem = null;
            string unexpectedResponse = "";
            lock (_queueLock)
            {
                if (_currentItem == null) { return; }

                if (_currentItem.TrCode > 0 && message.TrCode != _currentItem.TrCode)
                {
                    unexpectedResponse = $"Unexpected MES response: expected TR{_currentItem.TrCode}, received TR{message.TrCode}";
                }
                else
                {
                    _timeoutTimer.Stop();
                    _sequentialResponseTimer.Stop();

                    MesSendItem currentItem = _currentItem;
                    currentItem.Responses.Add(message);
                    currentItem.LastResponseTime = DateTime.Now;
                    currentItem.ExpectedRecordCount = Math.Max(currentItem.ExpectedRecordCount, message.RecordCount);
                    currentItem.ReceivedRecordCount += CountResponseRecords(message);

                    if (IsWorkflowListCommand(currentItem.CommandType) &&
                        GetWorkflowListResponseMode(currentItem.CommandType) == DeokilMesListResponseMode.SequentialUntilQuiet)
                    {
                        currentItem.SendTime = DateTime.Now;
                        _timeoutTimer.Interval = Timeout;
                        _timeoutTimer.Start();
                        _sequentialResponseTimer.Interval = GetWorkflowListResponseSettleMilliseconds(currentItem.CommandType);
                        _sequentialResponseTimer.Start();
                        return;
                    }

                    if (IsWorkflowListCommand(currentItem.CommandType) &&
                        GetWorkflowListResponseMode(currentItem.CommandType) == DeokilMesListResponseMode.Single)
                    {
                        currentItem.ExpectedRecordCount = currentItem.ReceivedRecordCount;
                    }

                    int expectedRecordCount = Math.Max(1, currentItem.ExpectedRecordCount);
                    if (currentItem.ReceivedRecordCount < expectedRecordCount)
                    {
                        currentItem.SendTime = DateTime.Now;
                        _timeoutTimer.Interval = Timeout;
                        _timeoutTimer.Start();
                        return;
                    }

                    if (currentItem.CommandType == DeokilMesCommandType.BarcodeSearch && expectedRecordCount <= 1)
                    {
                        currentItem.SendTime = DateTime.Now;
                        _timeoutTimer.Interval = Math.Max(Timeout, DimesSequentialResponseSettleMs * 2);
                        _timeoutTimer.Start();
                        _sequentialResponseTimer.Interval = DimesSequentialResponseSettleMs;
                        _sequentialResponseTimer.Start();
                        return;
                    }

                    if (_sendQueue.Count > 0)
                    {
                        _sendQueue.Dequeue();
                    }
                    _currentItem = null;
                    _isCompletingItem = true;
                    completedItem = currentItem;
                }
            }

            if (unexpectedResponse != "")
            {
                LogOccurred?.Invoke(this, unexpectedResponse);
                return;
            }
            if (completedItem == null) { return; }

            try
            {
                ProcessCompletedItem(completedItem);
            }
            finally
            {
                lock (_queueLock)
                {
                    _isCompletingItem = false;
                    Monitor.PulseAll(_queueLock);
                    TrySendNext();
                }
            }
        }
        private void CompleteSequentialResponse(object sender, EventArgs e)
        {
            MesSendItem completedItem = null;
            lock (_queueLock)
            {
                if (_currentItem == null ||
                    (_currentItem.CommandType != DeokilMesCommandType.BarcodeSearch &&
                     !(IsWorkflowListCommand(_currentItem.CommandType) &&
                       GetWorkflowListResponseMode(_currentItem.CommandType) == DeokilMesListResponseMode.SequentialUntilQuiet))) { return; }
                if (_currentItem.CommandType == DeokilMesCommandType.BarcodeSearch &&
                    Math.Max(1, _currentItem.ExpectedRecordCount) > 1) { return; }
                if (_currentItem.Responses.Count == 0) { return; }

                double quietMilliseconds = (DateTime.Now - _currentItem.LastResponseTime).TotalMilliseconds;
                if (quietMilliseconds < DimesSequentialResponseSettleMs)
                {
                    _sequentialResponseTimer.Interval = Math.Max(1, DimesSequentialResponseSettleMs - quietMilliseconds);
                    _sequentialResponseTimer.Start();
                    return;
                }

                _timeoutTimer.Stop();
                _sequentialResponseTimer.Stop();
                completedItem = _currentItem;
                if (_sendQueue.Count > 0) { _sendQueue.Dequeue(); }
                _currentItem = null;
                _isCompletingItem = true;
            }

            try
            {
                ProcessCompletedItem(completedItem);
            }
            finally
            {
                lock (_queueLock)
                {
                    _isCompletingItem = false;
                    Monitor.PulseAll(_queueLock);
                    TrySendNext();
                }
            }
        }
        private void ProcessCompletedItem(MesSendItem currentItem)
        {
            if (currentItem.CommandType == DeokilMesCommandType.Login)
            {
                HandleLoginReturn(currentItem.Responses[0], currentItem);
            }
            else if (currentItem.CommandType == DeokilMesCommandType.EquipmentSearch)
            {
                DeokilEquipmentVerificationResult result = null;
                try
                {
                    result = HandleEquipmentSearchReturn(currentItem.Responses, currentItem);
                }
                catch (Exception ex)
                {
                    SetEquipmentSearchPending(false);
                    SetEquipmentVerified(false);
                    result = CreateEquipmentVerificationFailure(currentItem.RequestValue,
                        $"MES Equipment Response Error: {ex.Message}", _responseSyncLost || !IsConnected);
                    try
                    {
                        AlarmOccurred?.Invoke(this,
                            new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, result.Message));
                    }
                    catch (Exception) { }
                }
                finally
                {
                    CompleteEquipmentVerification(currentItem, result);
                }
            }
            else if (currentItem.CommandType == DeokilMesCommandType.BarcodeSearch)
            {
                HandleBarcodeSearchReturn(currentItem.Responses, currentItem);
            }
            else if (IsWorkflowCommand(currentItem.CommandType))
            {
                CompleteWorkflowRequest(currentItem,
                    CreateWorkflowResponse(currentItem, currentItem.Responses, false));
            }
            else
            {
                DimesMessage resultMessage = currentItem.Responses.Last();
                if (currentItem.CommandType == DeokilMesCommandType.InspectionResult)
                {
                    DeokilMesInspectionDeliveryStatus deliveryStatus =
                        EvaluateInspectionResultAcknowledgement(resultMessage);
                    DeokilMesInspectionResultAcknowledgement acknowledgement =
                        RaiseInspectionResultAcknowledged(resultMessage, currentItem, deliveryStatus);
                    RaiseInspectionResultDeliveryStatus(currentItem, deliveryStatus,
                        GetInspectionAcknowledgementMessage(deliveryStatus, resultMessage), acknowledgement);
                    DataReceived?.Invoke(this, resultMessage.ToString());
                }
                // TR95032 실패/불확정 알람은 RequestId와 저널 상태를 함께 처리하는
                // InspectionResultDeliveryStatusChanged 경로가 단독으로 소유한다.
                // 같은 응답을 일반 DIMES 알람으로도 올리면 PCB 1건에 알람이 두 번 발생한다.
                else if (resultMessage.IsError || resultMessage.IsXoutStopRequired)
                {
                    AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, resultMessage.ErrorText));
                }
                else if (resultMessage.IsXout)
                {
                    LogOccurred?.Invoke(this, $"[XOUT] {resultMessage.XoutCode}: {resultMessage.XoutText}");
                }
            }
        }
        private void TimeoutCheck(object sender, EventArgs e)
        {
            MesSendItem timeoutItem = null;
            MesSendItem retryItem = null;
            lock (_queueLock)
            {
                if (_currentItem == null) { return; }

                var elapsed = (DateTime.Now - _currentItem.SendTime).TotalMilliseconds;
                if (elapsed < Timeout) { return; }

                // Never replay a structured DIMES transaction automatically.
                // In particular, a timed-out TR95032 may already be registered
                // and must remain UNKNOWN until vendor duplicate semantics are confirmed.
                bool failWithoutRetry = _currentItem.CommandType != DeokilMesCommandType.Raw ||
                    _currentItem.Responses.Count > 0 ||
                    _currentItem.RetryCount >= ResendCount;
                if (failWithoutRetry)
                {
                    timeoutItem = _currentItem;
                    _timeoutTimer.Stop();
                    _sequentialResponseTimer.Stop();

                    if (_sendQueue.Count > 0)
                    {
                        _sendQueue.Dequeue();
                    }
                    _currentItem = null;
                    _isCompletingItem = true;
                }
                else
                {
                    _currentItem.RetryCount++;
                    _currentItem.SendTime = DateTime.Now;
                    _currentItem.Responses.Clear();
                    _currentItem.ExpectedRecordCount = 0;
                    _currentItem.ReceivedRecordCount = 0;
                    retryItem = _currentItem;
                }
            }

            if (retryItem != null)
            {
                LogOccurred?.Invoke(this, $"Retry {retryItem.RetryCount}: {retryItem.LogText}");
                SendCurrentRequestGuarded(retryItem);
                return;
            }
            if (timeoutItem == null) { return; }

            try
            {
                if (timeoutItem.CommandType == DeokilMesCommandType.Login)
                {
                    CompleteLogin(new DeokilMesLoginInfo
                    {
                        IsLoggedIn = false,
                        EmployeeId = timeoutItem.RequestValue,
                        Message = "MES Login Timeout"
                    });
                }

                if (timeoutItem.CommandType != DeokilMesCommandType.Raw)
                {
                    _responseSyncLost = true;
                    SetEquipmentVerified(false);
                    CancelQueuedEquipmentVerifications(
                        "MES reconnect required after an earlier response timeout.", true);
                    if (timeoutItem.CommandType != DeokilMesCommandType.BarcodeSearch)
                    {
                        CancelQueuedBarcodeSearches("MES reconnect required after response timeout");
                    }
                }

                string timeoutText = timeoutItem.CommandType == DeokilMesCommandType.InspectionResult
                    ? $"MES inspection result response timeout; registration status unknown: {timeoutItem.RequestValue}"
                    : timeoutItem.Responses.Count > 0
                        ? "MES response sequence timeout."
                        : "MES Timeout";
                if (timeoutItem.CommandType == DeokilMesCommandType.InspectionResult)
                {
                    RaiseInspectionResultDeliveryStatus(timeoutItem,
                        DeokilMesInspectionDeliveryStatus.UnknownTimeout, timeoutText, null);
                }
                if (timeoutItem.CommandType == DeokilMesCommandType.BarcodeSearch)
                {
                    LogOccurred?.Invoke(this, timeoutText);
                }
                else if (timeoutItem.CommandType != DeokilMesCommandType.InspectionResult)
                {
                    AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpTimeoutError, timeoutText));
                }

                if (timeoutItem.CommandType == DeokilMesCommandType.EquipmentSearch)
                {
                    SetEquipmentSearchPending(false);
                    SetEquipmentVerified(false);
                }
                else if (timeoutItem.CommandType == DeokilMesCommandType.BarcodeSearch)
                {
                    BarcodeSearchCompleted?.Invoke(this, new DeokilBarcodeSearchResult
                    {
                        RequestId = timeoutItem.RequestId,
                        ScannedBarcode = timeoutItem.RequestValue,
                        Message = "MES Barcode Search Timeout"
                    });
                    CancelQueuedBarcodeSearches("MES reconnect required after response timeout");
                }
                else if (IsWorkflowCommand(timeoutItem.CommandType))
                {
                    CompleteWorkflowRequest(timeoutItem, new DeokilMesWorkflowResponse
                    {
                        IsSuccess = false,
                        IsError = true,
                        RequiresReconnect = true,
                        Message = timeoutText
                    });
                }
            }
            finally
            {
                if (timeoutItem.CommandType == DeokilMesCommandType.EquipmentSearch)
                {
                    CompleteEquipmentVerification(timeoutItem, CreateEquipmentVerificationFailure(
                        timeoutItem.RequestValue, "MES Equipment Search Timeout", true));
                }
                lock (_queueLock)
                {
                    _isCompletingItem = false;
                    Monitor.PulseAll(_queueLock);
                    TrySendNext();
                }
            }
        }
        public void Start()
        {
            if (IPAddress.TryParse(Ip, out IPAddress ip))
            {
                LogOccurred?.Invoke(this, "MES Client Connect Start");
                // DIMES is always the remote server. This model has no listener/server mode.
                _deokilTcp.IsPassiveMode = false;
                _deokilTcp.Ip = ip;
                _deokilTcp.Port = Port;
                _deokilTcp.ReconnectInterval = ReconnectInterval;
                _deokilTcp.Start();
            }
            else
            {
                LogOccurred?.Invoke(this, "MES Start Error");
            }
        }
        public void Send(string msg)
        {
            if (!UseMes) { return; }
            Send(DimesEncoding.GetBytes(msg ?? ""), msg ?? "");
        }
        public bool TrySendInspectionResult(DeokilReflowResult result, long requestId, out string message)
        {
            message = "";
            if (!UseMes) { message = "MES is disabled."; return false; }
            if (requestId <= 0) { message = "TR95032 request ID is invalid."; return false; }
            if (result == null) { message = "TR95032 result is empty."; return false; }

            string mainBarcode = NormalizeField(result.MainBarcode);
            string equipmentId = NormalizeField(result.EquipmentId);
            // TR95032 is an independent one-way report based on the immutable
            // input snapshot. A timeout of an earlier query must not discard a
            // PCB that has already passed through the Reflow.
            if (!IsConnected) { message = "MES is not connected."; return false; }
            if (mainBarcode == "") { message = "TR95032 main barcode is empty."; return false; }
            if (equipmentId == "") { message = "TR95032 equipment ID is empty."; return false; }
            int trCode = InspectionResultTrCode;
            if (trCode != 95011 && trCode != DeokilMesConfig.DefaultInspectionResultTrCode)
            {
                message = $"Unsupported inspection result TR code: {trCode}.";
                return false;
            }
            DeokilMesInspectionResultPayloadFormat payloadFormat =
                _config == null
                    ? DeokilMesInspectionResultPayloadFormat.DimesV3NineFieldsWithEmployeeId
                    : _config.InspectionResultPayloadFormat;
            if (!Enum.IsDefined(typeof(DeokilMesInspectionResultPayloadFormat), payloadFormat))
            {
                message = "TR95032 inspection result payload format is invalid.";
                return false;
            }
            if (payloadFormat == DeokilMesInspectionResultPayloadFormat.DimesV3NineFieldsWithEmployeeId &&
                NormalizeField(result.EmployeeId) == "")
            {
                message = "TR95032 employee ID is empty for the DIMES V3 payload.";
                return false;
            }
            string inspectionResult = NormalizeField(result.Result).ToUpperInvariant();
            if (inspectionResult != "OK" && inspectionResult != "NG")
            {
                message = "TR95032 inspection result must be OK or NG.";
                return false;
            }
            string body = BuildInspectionResultBody(result);
            byte[] packet = BuildDimesPacket(DimesPacketInput, trCode, body);
            bool includesEmployeeId = payloadFormat ==
                DeokilMesInspectionResultPayloadFormat.DimesV3NineFieldsWithEmployeeId;
            LogOccurred?.Invoke(this, $"TR{trCode:D5} Payload: Format={payloadFormat}, " +
                $"Fields={body.Split(';').Length}, EmployeeIdIncluded={includesEmployeeId}, " +
                $"Result={inspectionResult}, BodyBytes={DimesEncoding.GetByteCount(body)}, " +
                $"OrgLen={BitConverter.ToInt32(packet, 220)}");
            if (!includesEmployeeId)
            {
                LogOccurred?.Invoke(this, $"WARNING: TR{trCode:D5} is using the non-standard " +
                    "eight-field compatibility probe; employee ID is omitted.");
            }
            Send(packet, $"Inspection Result {mainBarcode}", DeokilMesCommandType.InspectionResult,
                mainBarcode, requestId, equipmentId);
            return true;
        }
        public void SendBarcodeSearch(string scannedBarcode, long requestId)
        {
            if (!UseMes) { return; }

            scannedBarcode = NormalizeField(scannedBarcode);
            string equipmentId = NormalizeField(EquipmentId);
            string message = "";
            if (_responseSyncLost) { message = "MES reconnect required after response timeout."; }
            else if (!IsReady) { message = "MES login, equipment, or work-order/recipe verification is required."; }
            else if (scannedBarcode == "") { message = "Barcode is empty."; }
            else if (scannedBarcode.Length > 200) { message = "Barcode exceeds 200 characters."; }
            else if (equipmentId == "") { message = "Equipment ID is empty."; }

            if (message != "")
            {
                LogOccurred?.Invoke(this, message);
                BarcodeSearchCompleted?.Invoke(this, new DeokilBarcodeSearchResult
                {
                    RequestId = requestId,
                    ScannedBarcode = scannedBarcode,
                    Message = message
                });
                return;
            }

            string body = string.Join(";", new[] { scannedBarcode, equipmentId });
            byte[] packet = BuildDimesPacket(DimesPacketSearch, DimesTrBarcodeSearch, body);
            Send(packet, $"Barcode Search {scannedBarcode}", DeokilMesCommandType.BarcodeSearch,
                scannedBarcode, requestId, equipmentId);
        }
        // These generic requests are deliberately driven only by the configured
        // vendor field order.  When the V3 gaps are still unresolved their
        // definitions are disabled (TR=0), so no speculative packet is sent.
        public async Task<DeokilMesWorkflowResponse> RequestDynamicEquipmentListAsync()
        {
            DeokilMesProtocolDefinition definition = GetWorkflowDefinition(true);
            DeokilMesWorkflowResponse response = await SendWorkflowRequestAsync(
                definition, false, DeokilMesCommandType.DynamicEquipmentList,
                CreateWorkflowValues("", ""));

            if (!response.IsSuccess) { return response; }
            List<DeokilMesEquipmentInfo> candidates = response.Rows
                .Select(row => CreateEquipmentFromWorkflowRow(definition.ListResponseFields, row))
                .Where(item => item != null && !string.IsNullOrWhiteSpace(item.EquipmentId) &&
                    IsAllowedEquipmentId(item.EquipmentId))
                .ToList();
            if (candidates.Count == 0)
            {
                response.IsSuccess = false;
                response.Message = "MES dynamic equipment response contained no approved Reflow equipment.";
                return response;
            }

            lock (_equipmentLock)
            {
                _equipmentList = candidates.Select(item => item.Clone()).ToList();
            }
            RaiseEquipmentListChanged();
            return response;
        }
        public async Task<DeokilMesWorkflowResponse> SelectDynamicEquipmentAsync(string equipmentId)
        {
            equipmentId = NormalizeField(equipmentId);
            if (equipmentId == "")
            {
                return new DeokilMesWorkflowResponse { IsError = true, Message = "Equipment ID is empty." };
            }
            bool candidateExists;
            lock (_equipmentLock)
            {
                candidateExists = _equipmentList.Any(item =>
                    string.Equals(item.EquipmentId, equipmentId, StringComparison.OrdinalIgnoreCase));
            }
            if (!candidateExists)
            {
                return new DeokilMesWorkflowResponse { IsError = true, Message = "Equipment is not in the MES candidate list." };
            }

            DeokilMesProtocolDefinition definition = GetWorkflowDefinition(true);
            DeokilMesWorkflowResponse response = definition.RequireSelectAcknowledgement
                ? await SendWorkflowRequestAsync(definition, true, DeokilMesCommandType.DynamicEquipmentSelect,
                    CreateWorkflowValues(equipmentId, ""))
                : new DeokilMesWorkflowResponse { IsSuccess = true };
            if (!response.IsSuccess) { return response; }

            // Selection acknowledgement proves only the vendor's select TR.
            // Existing TR95001 remains the authoritative Reflow verification.
            DeokilEquipmentVerificationResult verification = await VerifyEquipmentAsync(equipmentId);
            if (!verification.IsVerified)
            {
                response.IsSuccess = false;
                response.IsError = true;
                response.RequiresReconnect = verification.RequiresReconnect;
                response.Message = verification.Message;
            }
            return response;
        }
        public async Task<DeokilMesWorkflowResponse> RequestWorkOrderListAsync()
        {
            if (!TryCaptureWorkOrderSelectionSession(out int sessionEpoch, out string equipmentId,
                out long equipmentVerificationGeneration))
            {
                return new DeokilMesWorkflowResponse
                {
                    IsError = true,
                    RequiresReconnect = !IsConnected || _responseSyncLost,
                    Message = "MES login/equipment session is not ready to load work orders."
                };
            }
            DeokilMesProtocolDefinition definition = GetWorkflowDefinition(false);
            DeokilMesWorkflowResponse response = await SendWorkflowRequestAsync(definition, false,
                DeokilMesCommandType.WorkOrderList, CreateWorkflowValues(equipmentId, ""));
            response.SourceEquipmentId = equipmentId;
            response.SourceSessionEpoch = sessionEpoch;
            response.SourceEquipmentVerificationGeneration = equipmentVerificationGeneration;
            if (response.IsSuccess && !IsWorkOrderSelectionSessionCurrent(sessionEpoch, equipmentId,
                equipmentVerificationGeneration))
            {
                response.IsSuccess = false;
                response.IsError = true;
                response.RequiresReconnect = !IsConnected || _responseSyncLost;
                response.Message = "MES equipment or login session changed while loading work orders.";
            }
            return response;
        }
        public async Task<DeokilMesWorkflowResponse> SelectWorkOrderAsync(DeokilMesWorkOrderInfo workOrder)
        {
            if (workOrder == null || string.IsNullOrWhiteSpace(workOrder.WorkOrderId))
            {
                return new DeokilMesWorkflowResponse { IsError = true, Message = "Work order is empty." };
            }
            if (!TryCaptureWorkOrderSelectionSession(out int sessionEpoch, out string equipmentId,
                out long equipmentVerificationGeneration))
            {
                return new DeokilMesWorkflowResponse
                {
                    IsError = true,
                    RequiresReconnect = !IsConnected || _responseSyncLost,
                    Message = "MES login/equipment session is not ready for work order selection."
                };
            }
            if ((!string.IsNullOrWhiteSpace(workOrder.SourceEquipmentId) &&
                    !string.Equals(workOrder.SourceEquipmentId, equipmentId, StringComparison.OrdinalIgnoreCase)) ||
                (workOrder.SourceEquipmentVerificationGeneration != 0 &&
                    workOrder.SourceEquipmentVerificationGeneration != equipmentVerificationGeneration) ||
                (workOrder.SourceSessionEpoch != 0 && workOrder.SourceSessionEpoch != sessionEpoch))
            {
                return new DeokilMesWorkflowResponse
                {
                    IsError = true,
                    Message = "The selected work order belongs to a previous MES equipment or login session."
                };
            }
            lock (_equipmentLock)
            {
                _isWorkOrderRecipeReady = false;
                _activeWorkOrderId = "";
                _activeRecipeFileName = "";
            }
            DeokilMesProtocolDefinition definition = GetWorkflowDefinition(false);
            DeokilMesWorkflowResponse response = definition.RequireSelectAcknowledgement
                ? await SendWorkflowRequestAsync(definition, true, DeokilMesCommandType.WorkOrderSelect,
                    CreateWorkflowValues(equipmentId, workOrder.WorkOrderId, workOrder.RecipeKey))
                : new DeokilMesWorkflowResponse { IsSuccess = true };
            if (response.IsSuccess)
            {
                if (!IsWorkOrderSelectionSessionCurrent(sessionEpoch, equipmentId,
                    equipmentVerificationGeneration))
                {
                    response.IsSuccess = false;
                    response.IsError = true;
                    response.RequiresReconnect = !IsConnected || _responseSyncLost;
                    response.Message = "MES equipment or login session changed before recipe selection.";
                    return response;
                }
                var request = new DeokilMesWorkOrderRecipeSelectionRequest
                {
                    WorkOrderId = workOrder.WorkOrderId,
                    RecipeKey = workOrder.RecipeKey,
                    RecipeMatchMode = _config.Workflow.WorkOrderRecipeMatchMode,
                    SourceTrCode = definition.RequireSelectAcknowledgement ? definition.SelectTrCode.ToString() : ""
                };
                WorkOrderRecipeSelectionRequested?.Invoke(this, request);
                if (!request.Handled || !request.IsSuccessful)
                {
                    _isWorkOrderRecipeReady = false;
                    response.IsSuccess = false;
                    response.IsError = true;
                    response.Message = string.IsNullOrWhiteSpace(request.FailureMessage)
                        ? "TRN recipe selection was not completed."
                        : request.FailureMessage;
                }
                else
                {
                    if (!TryActivateWorkOrderRecipeSelection(sessionEpoch, equipmentId,
                        equipmentVerificationGeneration, workOrder.WorkOrderId, request.SelectedRecipeFileName))
                    {
                        response.IsSuccess = false;
                        response.IsError = true;
                        response.RequiresReconnect = !IsConnected || _responseSyncLost;
                        response.Message = "MES equipment or login session changed during recipe selection.";
                    }
                }
            }
            return response;
        }
        public List<DeokilMesWorkOrderInfo> ParseWorkOrderRows(DeokilMesWorkflowResponse response)
        {
            DeokilMesProtocolDefinition definition = GetWorkflowDefinition(false);
            List<DeokilMesWorkOrderInfo> workOrders = (response?.Rows ?? new List<string[]>()).Select(row =>
                CreateWorkOrderFromWorkflowRow(definition.ListResponseFields, row))
                .Where(item => item != null && !string.IsNullOrWhiteSpace(item.WorkOrderId)).ToList();
            foreach (DeokilMesWorkOrderInfo workOrder in workOrders)
            {
                workOrder.SourceEquipmentId = response?.SourceEquipmentId ?? "";
                workOrder.SourceSessionEpoch = response?.SourceSessionEpoch ?? 0;
                workOrder.SourceEquipmentVerificationGeneration =
                    response?.SourceEquipmentVerificationGeneration ?? 0;
            }
            return workOrders;
        }
        public void InvalidateWorkOrderRecipeSelection(string changedRecipeFileName)
        {
            if (!WorkflowState.WorkOrderRecipeSelection.IsConfigured) { return; }

            string workOrderId;
            string previousRecipe;
            lock (_equipmentLock)
            {
                if (!_isWorkOrderRecipeReady) { return; }
                workOrderId = _activeWorkOrderId;
                previousRecipe = _activeRecipeFileName;
                _isWorkOrderRecipeReady = false;
                _activeWorkOrderId = "";
                _activeRecipeFileName = "";
            }
            LogOccurred?.Invoke(this,
                $"MES work-order/recipe selection invalidated: WorkOrder={workOrderId}, " +
                $"PreviousRecipe={previousRecipe}, ChangedRecipe={NormalizeField(changedRecipeFileName)}");
        }
        public void SendLogin(string employeeId, string password)
        {
            if (!UseMes) { return; }

            employeeId = (employeeId ?? "").Trim();
            password = password ?? "";

            if (_responseSyncLost)
            {
                CompleteLogin(new DeokilMesLoginInfo
                {
                    EmployeeId = employeeId,
                    Message = "MES reconnect required after response timeout."
                });
                return;
            }
            if (employeeId == "")
            {
                CompleteLogin(new DeokilMesLoginInfo { Message = "MES Login ID is empty." });
                return;
            }

            ResetLogin(false);
            SetEquipmentVerified(false);

            // 26.06.25 ssy 덕일 산업 DIMES 로그인
            // MMI 로그인 시 TR00001로 사번/비밀번호를 송신하고, MES 회신 OK일 때만 MMI 로그인을 완료한다.
            string body = string.Join(";", new[] { NormalizeField(employeeId), NormalizeField(password) });
            byte[] packet = BuildDimesPacket(DimesPacketSearch, DimesTrLogin, body);
            Send(packet, $"MES Login {employeeId}", DeokilMesCommandType.Login, employeeId,
                sensitiveRequestFingerprint: CreateSensitiveRequestFingerprint(body));
        }
        public Task<DeokilEquipmentVerificationResult> SendEquipmentSearch()
        {
            return VerifyEquipmentAsync(EquipmentId);
        }
        public Task<DeokilEquipmentVerificationResult> VerifyEquipmentAsync(string equipmentId)
        {
            equipmentId = NormalizeField(equipmentId);
            var completion = new TaskCompletionSource<DeokilEquipmentVerificationResult>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            string validationMessage = "";
            if (!UseMes) { validationMessage = "MES is disabled."; }
            else if (!IsConnected) { validationMessage = "MES Not Connected"; }
            else if (!HasEquipmentVerificationSession())
            {
                validationMessage = "MES login is required before equipment verification.";
            }
            else if (_responseSyncLost) { validationMessage = "MES reconnect required before equipment verification."; }
            else if (equipmentId == "") { validationMessage = "Equipment ID is empty."; }
            else if (!IsAllowedEquipmentId(equipmentId))
            {
                validationMessage = $"Equipment is not registered for reflow: {equipmentId}";
            }

            if (validationMessage != "")
            {
                completion.TrySetResult(CreateEquipmentVerificationFailure(equipmentId, validationMessage,
                    _responseSyncLost || !IsConnected));
                return completion.Task;
            }

            DeokilMesEquipmentInfo selectedEquipment;
            lock (_equipmentLock)
            {
                if (_isEquipmentSearchPending)
                {
                    completion.TrySetResult(CreateEquipmentVerificationFailure(equipmentId,
                        "Equipment verification is already in progress.", false));
                    return completion.Task;
                }

                selectedEquipment = _equipmentList.FirstOrDefault(equipment =>
                    string.Equals(equipment.EquipmentId, equipmentId, StringComparison.OrdinalIgnoreCase));
                if (selectedEquipment == null)
                {
                    selectedEquipment = RegisteredEquipmentList.First(equipment =>
                        string.Equals(equipment.EquipmentId, equipmentId, StringComparison.OrdinalIgnoreCase));
                }

                _selectedEquipment = selectedEquipment.Clone();
                _config.EquipmentId = _selectedEquipment.EquipmentId;
                _isEquipmentVerified = false;
                unchecked { _equipmentVerificationGeneration++; }
                _isEquipmentSearchPending = true;
            }

            try
            {
                RaiseEquipmentListChanged();
                byte[] packet = BuildDimesPacket(DimesPacketSearch, DimesTrEquipmentSearch, equipmentId);
                var item = new MesSendItem
                {
                    Packet = packet,
                    LogText = $"Equipment Search {equipmentId}",
                    RetryCount = 0,
                    CommandType = DeokilMesCommandType.EquipmentSearch,
                    RequestValue = equipmentId,
                    EquipmentId = equipmentId,
                    TrCode = DimesTrEquipmentSearch,
                    EquipmentCompletion = completion
                };

                string enqueueFailure = "";
                lock (_queueLock)
                {
                    if (!UseMes) { enqueueFailure = "MES is disabled."; }
                    else if (!_deokilTcp.IsConnected) { enqueueFailure = "MES Not Connected"; }
                    else if (!HasEquipmentVerificationSession())
                    {
                        enqueueFailure = "MES login was cleared before equipment verification.";
                    }
                    else if (_responseSyncLost) { enqueueFailure = "MES reconnect required before equipment verification."; }
                    else
                    {
                        _sendQueue.Enqueue(item);
                        TrySendNext();
                    }
                }

                if (enqueueFailure != "")
                {
                    SetEquipmentSearchPending(false);
                    SetEquipmentVerified(false);
                    completion.TrySetResult(CreateEquipmentVerificationFailure(equipmentId, enqueueFailure,
                        _responseSyncLost || !IsConnected));
                }
                else
                {
                    try { LogOccurred?.Invoke(this, $"[Send] Equipment Search {equipmentId}"); }
                    catch (Exception) { }
                }
            }
            catch (Exception ex)
            {
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
                completion.TrySetResult(CreateEquipmentVerificationFailure(equipmentId,
                    $"Equipment verification request failed: {ex.Message}", _responseSyncLost || !IsConnected));
            }

            return completion.Task;
        }
        public bool SelectEquipment(string equipmentId)
        {
            equipmentId = NormalizeField(equipmentId);
            if (!IsAllowedEquipmentId(equipmentId)) { return false; }

            lock (_equipmentLock)
            {
                DeokilMesEquipmentInfo selectedEquipment = _equipmentList.FirstOrDefault(equipment =>
                    string.Equals(equipment.EquipmentId, equipmentId, StringComparison.OrdinalIgnoreCase));
                if (selectedEquipment == null)
                {
                    selectedEquipment = RegisteredEquipmentList.First(equipment =>
                        string.Equals(equipment.EquipmentId, equipmentId, StringComparison.OrdinalIgnoreCase));
                }

                _selectedEquipment = selectedEquipment.Clone();
                _config.EquipmentId = _selectedEquipment.EquipmentId;
                _isEquipmentVerified = false;
                unchecked { _equipmentVerificationGeneration++; }
            }
            RaiseEquipmentListChanged();
            return true;
        }
        public bool SendLoginAndWait(string employeeId, string password, out string message)
        {
            message = "";

            if (!UseMes) { return true; }
            employeeId = (employeeId ?? "").Trim();
            if (!IsConnected)
            {
                message = "MES Not Connected";
                return false;
            }
            if (_responseSyncLost)
            {
                message = "MES reconnect required after response timeout.";
                return false;
            }
            if (employeeId == "")
            {
                message = "MES Login ID is empty.";
                return false;
            }

            lock (_queueLock)
            {
                if (_currentItem != null || _sendQueue.Count > 0 || _isCompletingItem)
                {
                    message = "MES Busy";
                    return false;
                }

                lock (_loginLock)
                {
                    _lastLoginResult = null;
                    _loginWaitHandle.Reset();
                }
                SendLogin(employeeId, password);
            }

            int waitTime = Math.Max(Timeout + 1000, 3000);
            if (!_loginWaitHandle.WaitOne(waitTime))
            {
                lock (_loginLock)
                {
                    if (_lastLoginResult != null)
                    {
                        message = _lastLoginResult.Message;
                        return _lastLoginResult.IsLoggedIn;
                    }
                }
                bool abandoned = AbandonCurrentLogin(employeeId);
                if (!abandoned && _loginWaitHandle.WaitOne(1000))
                {
                    lock (_loginLock)
                    {
                        if (_lastLoginResult != null)
                        {
                            message = _lastLoginResult.Message;
                            return _lastLoginResult.IsLoggedIn;
                        }
                    }
                }
                if (!abandoned)
                {
                    _responseSyncLost = true;
                    SetEquipmentVerified(false);
                }
                message = "MES Login Timeout";
                return false;
            }

            lock (_loginLock)
            {
                if (_lastLoginResult == null)
                {
                    message = "MES Login Response Error";
                    return false;
                }

                message = _lastLoginResult.Message;
                return _lastLoginResult.IsLoggedIn;
            }
        }
        private bool AbandonCurrentLogin(string employeeId)
        {
            bool abandoned = false;
            lock (_queueLock)
            {
                if (_currentItem != null && _currentItem.CommandType == DeokilMesCommandType.Login &&
                    string.Equals(_currentItem.RequestValue, employeeId, StringComparison.Ordinal))
                {
                    _timeoutTimer.Stop();
                    _sequentialResponseTimer.Stop();
                    if (_sendQueue.Count > 0) { _sendQueue.Dequeue(); }
                    _currentItem = null;
                    _responseSyncLost = true;
                    abandoned = true;
                }
            }
            if (abandoned)
            {
                SetEquipmentVerified(false);
                CompleteLogin(new DeokilMesLoginInfo
                {
                    EmployeeId = employeeId,
                    Message = "MES Login Timeout"
                });
            }
            return abandoned;
        }
        public void ClearLogin()
        {
            try
            {
                ResetLogin(true);
            }
            finally
            {
                CompletePendingEquipmentVerifications("MES login cleared.");
                CancelPendingWorkflowRequests("MES login cleared.");
                SetEquipmentVerified(false);
                SetEquipmentSearchPending(false);
            }
        }
        private void Send(byte[] packet, string logText)
        {
            Send(packet, logText, DeokilMesCommandType.Raw, "");
        }
        private void Send(byte[] packet, string logText, DeokilMesCommandType commandType, string requestValue,
            long requestId = 0, string equipmentId = "", string sensitiveRequestFingerprint = "")
        {
            if (!UseMes) { return; }

            LogOccurred?.Invoke(this, $"[Send] {logText}");

            var item = new MesSendItem
            {
                Packet = packet,
                LogText = logText,
                RetryCount = 0,
                CommandType = commandType,
                RequestValue = requestValue ?? "",
                RequestId = requestId,
                EquipmentId = equipmentId ?? "",
                SensitiveRequestFingerprint = sensitiveRequestFingerprint ?? "",
                TrCode = packet != null && packet.Length >= 11 ? BitConverter.ToInt32(packet, 7) : 0
            };

            if (commandType == DeokilMesCommandType.InspectionResult)
            {
                RaiseInspectionResultDeliveryStatus(item, DeokilMesInspectionDeliveryStatus.Queued,
                    "TR95032 queued for TCP transmission.", null);
            }

            lock (_queueLock)
            {
                _sendQueue.Enqueue(item);
                TrySendNext();
            }
        }
        private void TrySendNext()
        {
            if (_isCompletingItem) { return; }
            if (_currentItem != null) { return; }
            if (Volatile.Read(ref _pollingSendActive) != 0) { return; }
            while (_sendQueue.Count > 0 && _deokilTcp.IsConnected)
            {
                if (_responseSyncLost &&
                    _sendQueue.Peek().CommandType != DeokilMesCommandType.InspectionResult)
                {
                    // Request/response commands must wait for reconnect after sync
                    // loss, but an independent one-way result behind them must not.
                    List<MesSendItem> pending = _sendQueue.ToList();
                    int resultIndex = pending.FindIndex(item =>
                        item.CommandType == DeokilMesCommandType.InspectionResult);
                    if (resultIndex < 0) { return; }

                    MesSendItem result = pending[resultIndex];
                    _sendQueue.Clear();
                    _sendQueue.Enqueue(result);
                    for (int i = 0; i < pending.Count; i++)
                    {
                        if (i != resultIndex) { _sendQueue.Enqueue(pending[i]); }
                    }
                }
                MesSendItem next = _sendQueue.Peek();
                // A timed-out query blocks further request/response commands until
                // reconnect, but must not suppress the independent one-way TR95032.
                if (_responseSyncLost && next.CommandType != DeokilMesCommandType.InspectionResult) { return; }

                _currentItem = next;
                _currentItem.SendTime = DateTime.Now;
                _sequentialResponseTimer.Stop();
                if (_currentItem.CommandType == DeokilMesCommandType.InspectionResult)
                {
                    MesSendItem transmitted = _currentItem;
                    long connectionEpoch = _deokilTcp.ConnectionEpoch;
                    _deokilTcp.SendGuardedDetailed(transmitted.Packet, connectionEpoch,
                        transmitted.MarkWriteStarted,
                        outcome =>
                        {
                            transmitted.GuardedSendOutcome = outcome;
                            CompleteInspectionResultTransmission(transmitted,
                                outcome == DeokilTcpGuardedSendOutcome.Succeeded);
                        });
                    return;
                }

                SendCurrentRequestGuarded(_currentItem);
                _timeoutTimer.Interval = Timeout;
                _timeoutTimer.Start();
                return;
            }
        }
        private void SendCurrentRequestGuarded(MesSendItem item)
        {
            long connectionEpoch = _deokilTcp.ConnectionEpoch;
            _deokilTcp.SendGuardedDetailed(item.Packet, connectionEpoch, () =>
            {
                // The asynchronous transport queue can outlive this request after
                // reconnect or timeout. Check both connection epoch (transport) and
                // request identity immediately before the captured stream is written.
                // Do not hold the model queue lock across the network write.
                lock (_queueLock)
                {
                    if (Volatile.Read(ref _disposed) != 0 || !ReferenceEquals(_currentItem, item))
                    {
                        throw new OperationCanceledException("MES request was cancelled before transmission.");
                    }
                    item.HasBeenDispatched = true;
                }
            }, null);
        }
        private void CompleteInspectionResultTransmission(MesSendItem item, bool sent)
        {
            bool completed = false;
            lock (_queueLock)
            {
                if (item == null || !ReferenceEquals(_currentItem, item)) { return; }
                if (!sent)
                {
                    // 실제 WriteAsync가 시작된 뒤 실패한 경우에만 상대 수신 여부가
                    // 불명확하다. 세션 검사 단계에서 취소된 요청은 안전하게 재시도할 수 있다.
                    bool registrationUnknown = item.HasBeenDispatched ||
                        item.GuardedSendOutcome == DeokilTcpGuardedSendOutcome.WriteFailedUnknown;
                    if (registrationUnknown) { _responseSyncLost = true; }
                }
                if (_sendQueue.Count > 0 && ReferenceEquals(_sendQueue.Peek(), item))
                {
                    _sendQueue.Dequeue();
                }
                _currentItem = null;
                _isCompletingItem = true;
                completed = true;
            }
            if (!completed) { return; }

            try
            {
                bool registrationUnknown = !sent && (item.HasBeenDispatched ||
                    item.GuardedSendOutcome == DeokilTcpGuardedSendOutcome.WriteFailedUnknown);
                DeokilMesInspectionDeliveryStatus status = sent
                    ? DeokilMesInspectionDeliveryStatus.Transmitted
                    : registrationUnknown
                        ? DeokilMesInspectionDeliveryStatus.UnknownDisconnect
                        : DeokilMesInspectionDeliveryStatus.CancelledBeforeSend;
                string message = sent
                    ? "TR95032 written to the connected TCP stream (one-way report; no ACK required)."
                    : registrationUnknown
                        ? "TR95032 TCP write failed after dispatch started; registration status is unknown."
                        : "TR95032 was cancelled before TCP transmission.";
                RaiseInspectionResultDeliveryStatus(item, status, message, null);
            }
            finally
            {
                lock (_queueLock)
                {
                    _isCompletingItem = false;
                    Monitor.PulseAll(_queueLock);
                    TrySendNext();
                }
            }
        }
        private void CancelPendingRequests(string reason)
        {
            List<MesSendItem> cancelledItems;
            MesSendItem inFlightItem;
            lock (_queueLock)
            {
                cancelledItems = _sendQueue.ToList();
                inFlightItem = _currentItem;
                _timeoutTimer.Stop();
                _sequentialResponseTimer.Stop();
                _sendQueue.Clear();
                _currentItem = null;
            }

            List<MesSendItem> equipmentItems = cancelledItems
                .Where(item => item.CommandType == DeokilMesCommandType.EquipmentSearch)
                .Distinct()
                .ToList();
            if (equipmentItems.Count > 0)
            {
                foreach (MesSendItem item in equipmentItems)
                {
                    CompleteEquipmentVerification(item, CreateEquipmentVerificationFailure(
                        item.RequestValue, reason, _responseSyncLost || !IsConnected));
                }
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
            }
            foreach (MesSendItem item in cancelledItems.Where(item => item.CommandType == DeokilMesCommandType.BarcodeSearch))
            {
                BarcodeSearchCompleted?.Invoke(this, new DeokilBarcodeSearchResult
                {
                    RequestId = item.RequestId,
                    ScannedBarcode = item.RequestValue,
                    IsCancelled = true,
                    Message = reason
                });
            }
            foreach (MesSendItem item in cancelledItems.Where(item => item.CommandType == DeokilMesCommandType.InspectionResult))
            {
                bool registrationUnknown = ReferenceEquals(item, inFlightItem) && item.HasBeenDispatched;
                DeokilMesInspectionDeliveryStatus status = registrationUnknown
                    ? DeokilMesInspectionDeliveryStatus.UnknownDisconnect
                    : DeokilMesInspectionDeliveryStatus.CancelledBeforeSend;
                string statusMessage = registrationUnknown
                    ? $"MES disconnected during TR95032 TCP write; registration status unknown: {item.RequestValue}"
                    : $"MES disconnected before TR95032 was sent: {item.RequestValue}";
                RaiseInspectionResultDeliveryStatus(item, status, statusMessage, null);
            }
            foreach (MesSendItem item in cancelledItems.Where(item => IsWorkflowCommand(item.CommandType)))
            {
                CompleteWorkflowRequest(item, new DeokilMesWorkflowResponse
                {
                    IsError = true,
                    RequiresReconnect = _responseSyncLost || !IsConnected,
                    Message = reason
                });
            }
        }
        private DeokilMesProtocolDefinition GetWorkflowDefinition(bool equipmentWorkflow)
        {
            if (_config.Workflow == null) { _config.Workflow = new DeokilMesWorkflowConfig(); }
            _config.Workflow.EnsureDefaults();
            return equipmentWorkflow
                ? _config.Workflow.DynamicEquipmentSelection
                : _config.Workflow.WorkOrderRecipeSelection;
        }
        private Dictionary<string, string> CreateWorkflowValues(string equipmentId, string workOrderId,
            string recipeKey = "")
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "EmployeeId", NormalizeField(LoginEmployeeId) },
                { "EquipmentId", NormalizeField(equipmentId) },
                { "WorkOrderId", NormalizeField(workOrderId) },
                { "RecipeKey", NormalizeField(recipeKey) }
            };
        }
        private async Task<DeokilMesWorkflowResponse> SendWorkflowRequestAsync(
            DeokilMesProtocolDefinition definition, bool select, DeokilMesCommandType commandType,
            Dictionary<string, string> values)
        {
            if (definition == null || !definition.IsConfigured)
            {
                return new DeokilMesWorkflowResponse
                {
                    IsError = true,
                    Message = "MES workflow TR/field order is not confirmed."
                };
            }
            bool equipmentWorkflow = commandType == DeokilMesCommandType.DynamicEquipmentList ||
                commandType == DeokilMesCommandType.DynamicEquipmentSelect;
            bool sessionReady = equipmentWorkflow
                ? HasEquipmentVerificationSession()
                : HasWorkOrderSelectionSession();
            if (!UseMes || !IsConnected || !sessionReady || _responseSyncLost)
            {
                return new DeokilMesWorkflowResponse
                {
                    IsError = true,
                    RequiresReconnect = _responseSyncLost || !IsConnected,
                    Message = !UseMes ? "MES is disabled." : !IsConnected ? "MES Not Connected" :
                        _responseSyncLost ? "MES reconnect required." :
                        equipmentWorkflow ? "MES login session is required." : "MES equipment verification is required."
                };
            }

            string fieldOrder = select ? definition.SelectRequestFields : definition.ListRequestFields;
            string body;
            try
            {
                bool bodyRequired = select ? true : definition.ListRequestBodyRequired;
                body = string.IsNullOrWhiteSpace(fieldOrder) && !bodyRequired
                    ? "" : BuildWorkflowBody(fieldOrder, values);
            }
            catch (Exception ex)
            {
                return new DeokilMesWorkflowResponse { IsError = true, Message = ex.Message };
            }

            int trCode = select ? definition.SelectTrCode : definition.ListTrCode;
            byte packetId = select ? definition.SelectPacketId : definition.ListPacketId;
            int sessionEpoch = CurrentSessionEpoch;
            var completion = new TaskCompletionSource<DeokilMesWorkflowResponse>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            var item = new MesSendItem
            {
                Packet = BuildDimesPacket(packetId, trCode, body),
                LogText = "DIMES " + commandType + " TR" + trCode,
                CommandType = commandType,
                RequestValue = body,
                TrCode = trCode,
                WorkflowCompletion = completion,
                SessionEpoch = sessionEpoch,
                WorkflowValues = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase)
            };

            lock (_queueLock)
            {
                if (_responseSyncLost || !_deokilTcp.IsConnected)
                {
                    return new DeokilMesWorkflowResponse
                    {
                        IsError = true,
                        RequiresReconnect = true,
                        Message = "MES reconnect required."
                    };
                }
                _sendQueue.Enqueue(item);
                TrySendNext();
            }
            LogOccurred?.Invoke(this, "[Send] " + item.LogText);
            DeokilMesWorkflowResponse response = await completion.Task;
            if (sessionEpoch != CurrentSessionEpoch)
            {
                return new DeokilMesWorkflowResponse
                {
                    IsError = true,
                    Message = "MES login session changed before the workflow response completed."
                };
            }
            return response;
        }
        private static string BuildWorkflowBody(string fieldOrder, Dictionary<string, string> values)
        {
            string[] tokens = SplitWorkflowDefinition(fieldOrder);
            if (tokens.Length == 0) { throw new InvalidOperationException("DIMES workflow request field order is empty."); }
            List<string> fields = new List<string>();
            foreach (string token in tokens)
            {
                if (!values.TryGetValue(token, out string value))
                {
                    throw new InvalidOperationException("Unsupported DIMES workflow field: " + token);
                }
                fields.Add(NormalizeField(value));
            }
            return string.Join(";", fields);
        }
        private static string[] SplitWorkflowDefinition(string definition)
        {
            return (definition ?? "").Split(new[] { ',', '|', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(token => token.Trim()).Where(token => token != "").ToArray();
        }
        private static Dictionary<string, string> MapWorkflowRow(string fieldDefinition, string[] row)
        {
            string[] names = SplitWorkflowDefinition(fieldDefinition);
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < names.Length; i++)
            {
                values[names[i]] = i < (row?.Length ?? 0) ? NormalizeField(row[i]) : "";
            }
            return values;
        }
        private static DeokilMesEquipmentInfo CreateEquipmentFromWorkflowRow(string fieldDefinition, string[] row)
        {
            Dictionary<string, string> fields = MapWorkflowRow(fieldDefinition, row);
            return new DeokilMesEquipmentInfo
            {
                EquipmentId = GetWorkflowField(fields, "EquipmentId"),
                DisplayName = GetWorkflowField(fields, "DisplayName"),
                ProcessCode = GetWorkflowField(fields, "ProcessCode"),
                BarcodeType = GetWorkflowField(fields, "BarcodeType"),
                MaxInspectionCount = GetWorkflowField(fields, "MaxInspectionCount"),
                CheckPreviousProcess = GetWorkflowField(fields, "CheckPreviousProcess"),
                MaterialRequired = GetWorkflowField(fields, "MaterialRequired"),
                ProcessType = GetWorkflowField(fields, "ProcessType"),
                LineCode = GetWorkflowField(fields, "LineCode"),
                MasterSampleRequired = GetWorkflowField(fields, "MasterSampleRequired")
            };
        }
        private static DeokilMesWorkOrderInfo CreateWorkOrderFromWorkflowRow(string fieldDefinition, string[] row)
        {
            Dictionary<string, string> fields = MapWorkflowRow(fieldDefinition, row);
            return new DeokilMesWorkOrderInfo
            {
                WorkOrderId = GetWorkflowField(fields, "WorkOrderId"),
                RevisionPartNumber = GetWorkflowField(fields, "RevisionPartNumber"),
                ItemName = GetWorkflowField(fields, "ItemName"),
                OrderedQuantity = GetWorkflowField(fields, "OrderedQuantity"),
                CompletedQuantity = GetWorkflowField(fields, "CompletedQuantity"),
                RemainingQuantity = GetWorkflowField(fields, "RemainingQuantity"),
                RecipeKey = GetWorkflowField(fields, "RecipeKey")
            };
        }
        private static string GetWorkflowField(Dictionary<string, string> fields, string name)
        {
            return fields.TryGetValue(name, out string value) ? value : "";
        }
        private static bool IsWorkflowCommand(DeokilMesCommandType commandType)
        {
            return commandType == DeokilMesCommandType.DynamicEquipmentList ||
                commandType == DeokilMesCommandType.DynamicEquipmentSelect ||
                commandType == DeokilMesCommandType.WorkOrderList ||
                commandType == DeokilMesCommandType.WorkOrderSelect;
        }
        private static bool IsWorkflowListCommand(DeokilMesCommandType commandType)
        {
            return commandType == DeokilMesCommandType.DynamicEquipmentList ||
                commandType == DeokilMesCommandType.WorkOrderList;
        }
        private DeokilMesListResponseMode GetWorkflowListResponseMode(DeokilMesCommandType commandType)
        {
            if (!IsWorkflowListCommand(commandType)) { return DeokilMesListResponseMode.RecordCountTotal; }
            return GetWorkflowDefinition(commandType == DeokilMesCommandType.DynamicEquipmentList).ListResponseMode;
        }
        private int GetWorkflowListResponseSettleMilliseconds(DeokilMesCommandType commandType)
        {
            int configured = GetWorkflowDefinition(commandType == DeokilMesCommandType.DynamicEquipmentList)
                .ListResponseSettleMilliseconds;
            return Math.Max(50, configured);
        }
        private DeokilMesWorkflowResponse CreateWorkflowResponse(MesSendItem item,
            IEnumerable<DimesMessage> messages, bool requiresReconnect)
        {
            List<DimesMessage> source = (messages ?? Enumerable.Empty<DimesMessage>()).ToList();
            DimesMessage error = source.FirstOrDefault(message => message.IsError || message.IsXout);
            var response = new DeokilMesWorkflowResponse
            {
                IsSuccess = error == null,
                IsError = error != null,
                RequiresReconnect = requiresReconnect,
                Message = error == null ? "" : error.ErrorText,
                Rows = source.Where(message => !message.IsError)
                    .SelectMany(message => Regex.Split(message.Body ?? "", @"\r\n|\n"))
                    .Where(row => !string.IsNullOrWhiteSpace(row))
                    .Select(row => SplitDimesBody(row.Trim())).ToList(),
                Headers = source.Select(message => CreateInspectionResultAcknowledgement(message)).ToList()
            };

            if (!response.IsSuccess || item == null) { return response; }

            bool equipmentWorkflow = item.CommandType == DeokilMesCommandType.DynamicEquipmentList ||
                item.CommandType == DeokilMesCommandType.DynamicEquipmentSelect;
            bool select = item.CommandType == DeokilMesCommandType.DynamicEquipmentSelect ||
                item.CommandType == DeokilMesCommandType.WorkOrderSelect;
            DeokilMesProtocolDefinition definition = GetWorkflowDefinition(equipmentWorkflow);
            string fieldDefinition = select ? definition.SelectResponseFields : definition.ListResponseFields;
            bool bodyRequired = select && definition.SelectAckBodyRequired;
            string[] expectedFields = SplitWorkflowDefinition(fieldDefinition);

            if (bodyRequired && response.Rows.Count == 0)
            {
                response.IsSuccess = false;
                response.IsError = true;
                response.Message = "DIMES selection ACK body is required but empty.";
                return response;
            }

            if (expectedFields.Length > 0 && response.Rows.Count > 0)
            {
                string[] malformed = response.Rows.FirstOrDefault(row => row == null || row.Length != expectedFields.Length);
                if (malformed != null)
                {
                    response.IsSuccess = false;
                    response.IsError = true;
                    response.Message = $"DIMES workflow response field count mismatch: Expected={expectedFields.Length}, " +
                        $"Actual={malformed?.Length ?? 0}.";
                    return response;
                }

                if (select && item.WorkflowValues != null)
                {
                    foreach (string[] row in response.Rows)
                    {
                        Dictionary<string, string> fields = MapWorkflowRow(fieldDefinition, row);
                        foreach (KeyValuePair<string, string> expected in item.WorkflowValues)
                        {
                            if (string.IsNullOrWhiteSpace(expected.Value) || !fields.ContainsKey(expected.Key)) { continue; }
                            if (!string.Equals(fields[expected.Key], expected.Value, StringComparison.OrdinalIgnoreCase))
                            {
                                response.IsSuccess = false;
                                response.IsError = true;
                                response.Message = $"DIMES selection ACK mismatch: Field={expected.Key}, " +
                                    $"Expected={expected.Value}, Actual={fields[expected.Key]}.";
                                return response;
                            }
                        }
                    }
                }

                if (bodyRequired)
                {
                    string successField = (definition.SelectSuccessField ?? "").Trim();
                    string[] successValues = (definition.SelectSuccessValues ?? "")
                        .Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(value => value.Trim()).Where(value => value != "").ToArray();
                    foreach (string[] row in response.Rows)
                    {
                        Dictionary<string, string> fields = MapWorkflowRow(fieldDefinition, row);
                        if (!fields.TryGetValue(successField, out string actualValue) ||
                            !successValues.Any(value => string.Equals(value, actualValue,
                                StringComparison.OrdinalIgnoreCase)))
                        {
                            response.IsSuccess = false;
                            response.IsError = true;
                            response.Message = $"DIMES selection ACK success value mismatch: " +
                                $"Field={successField}, Actual={actualValue ?? "<missing>"}.";
                            return response;
                        }
                    }
                }
            }
            return response;
        }
        private static void CompleteWorkflowRequest(MesSendItem item, DeokilMesWorkflowResponse response)
        {
            item?.WorkflowCompletion?.TrySetResult(response ?? new DeokilMesWorkflowResponse
            {
                IsError = true,
                Message = "DIMES workflow response was empty."
            });
        }
        private static DeokilMesInspectionResultAcknowledgement CreateInspectionResultAcknowledgement(
            DimesMessage message, MesSendItem item = null,
            DeokilMesInspectionDeliveryStatus deliveryStatus =
                DeokilMesInspectionDeliveryStatus.ResponseReceivedUnverified)
        {
            message = message ?? new DimesMessage();
            return new DeokilMesInspectionResultAcknowledgement
            {
                RequestId = item?.RequestId ?? 0,
                MainBarcode = item?.RequestValue ?? "",
                EquipmentId = item?.EquipmentId ?? "",
                DeliveryStatus = deliveryStatus,
                TrCode = message.TrCode,
                PacketId = message.PacketId,
                ErrGu = message.ErrGu,
                MsgCd = message.MsgCd ?? "",
                Msg = message.Msg ?? "",
                Body = message.Body ?? "",
                RecordCount = message.RecordCount,
                IsError = message.IsError,
                IsAccepted = deliveryStatus == DeokilMesInspectionDeliveryStatus.Accepted
            };
        }
        private DeokilMesInspectionResultAcknowledgement RaiseInspectionResultAcknowledged(
            DimesMessage message, MesSendItem item, DeokilMesInspectionDeliveryStatus deliveryStatus)
        {
            DeokilMesInspectionResultAcknowledgement acknowledgement =
                CreateInspectionResultAcknowledgement(message, item, deliveryStatus);
            try { InspectionResultAcknowledged?.Invoke(this, acknowledgement); }
            catch (Exception ex) { LogOccurred?.Invoke(this, "DIMES TR95032 acknowledgement event error: " + ex.Message); }
            return acknowledgement;
        }
        private void RaiseInspectionResultDeliveryStatus(MesSendItem item,
            DeokilMesInspectionDeliveryStatus status, string message,
            DeokilMesInspectionResultAcknowledgement acknowledgement)
        {
            if (item == null || item.CommandType != DeokilMesCommandType.InspectionResult) { return; }
            try
            {
                InspectionResultDeliveryStatusChanged?.Invoke(this,
                    new DeokilMesInspectionDeliveryStatusChanged
                    {
                        RequestId = item.RequestId,
                        MainBarcode = item.RequestValue ?? "",
                        EquipmentId = item.EquipmentId ?? "",
                        Status = status,
                        Message = message ?? "",
                        Acknowledgement = acknowledgement
                    });
            }
            catch (Exception ex)
            {
                try { LogOccurred?.Invoke(this, "DIMES TR95032 delivery event error: " + ex.Message); }
                catch (Exception) { }
            }
        }
        private DeokilMesInspectionDeliveryStatus EvaluateInspectionResultAcknowledgement(DimesMessage message)
        {
            message = message ?? new DimesMessage();
            if (message.IsError || message.IsXoutStopRequired)
            {
                return DeokilMesInspectionDeliveryStatus.Rejected;
            }

            DeokilMesInspectionAcknowledgementConfig rule = _config?.Workflow?.InspectionResultAcknowledgement;
            if (rule == null || !rule.HasConfirmedRule)
            {
                return DeokilMesInspectionDeliveryStatus.ResponseReceivedUnverified;
            }
            if (rule.AcceptAnyNonErrorResponse)
            {
                return DeokilMesInspectionDeliveryStatus.Accepted;
            }

            bool matches = true;
            if (rule.ExpectedRecordCount >= 0) { matches &= message.RecordCount == rule.ExpectedRecordCount; }
            matches &= MatchesConfiguredExactValue(rule.SuccessMsgCodes, message.MsgCd);
            matches &= MatchesConfiguredExactValue(rule.SuccessMessages, message.Msg);
            matches &= MatchesConfiguredExactValue(rule.SuccessBodies, message.Body);
            matches &= ContainsConfiguredValue(message.Msg, rule.SuccessMessageContains);
            matches &= ContainsConfiguredValue(message.Body, rule.SuccessBodyContains);
            return matches
                ? DeokilMesInspectionDeliveryStatus.Accepted
                : DeokilMesInspectionDeliveryStatus.Rejected;
        }
        private static bool MatchesConfiguredExactValue(string configuredValues, string actualValue)
        {
            if (string.IsNullOrWhiteSpace(configuredValues)) { return true; }
            return configuredValues.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(value => value.Trim())
                .Any(value => string.Equals(value, (actualValue ?? "").Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }
        private static bool ContainsConfiguredValue(string actualValue, string configuredValue)
        {
            if (string.IsNullOrWhiteSpace(configuredValue)) { return true; }
            return (actualValue ?? "").IndexOf(configuredValue.Trim(),
                StringComparison.OrdinalIgnoreCase) >= 0;
        }
        private static string GetInspectionAcknowledgementMessage(
            DeokilMesInspectionDeliveryStatus status, DimesMessage message)
        {
            switch (status)
            {
                case DeokilMesInspectionDeliveryStatus.Accepted:
                    return "TR95032 registration accepted by the confirmed MES ACK rule.";
                case DeokilMesInspectionDeliveryStatus.Rejected:
                    return message == null ? "TR95032 registration rejected."
                        : "TR95032 registration was not accepted: " + message.ErrorText;
                default:
                    return "TR95032 response received, but the vendor ACK success rule is not confirmed.";
            }
        }
        private void CompletePendingEquipmentVerifications(string reason)
        {
            List<MesSendItem> pendingItems;
            lock (_queueLock)
            {
                pendingItems = _sendQueue
                    .Where(item => item.CommandType == DeokilMesCommandType.EquipmentSearch)
                    .ToList();
                if (_currentItem != null && _currentItem.CommandType == DeokilMesCommandType.EquipmentSearch &&
                    !pendingItems.Contains(_currentItem))
                {
                    pendingItems.Add(_currentItem);
                }
            }

            foreach (MesSendItem item in pendingItems)
            {
                CompleteEquipmentVerification(item,
                    CreateEquipmentVerificationFailure(item.RequestValue, reason, false));
            }
        }
        private void CancelPendingWorkflowRequests(string reason)
        {
            List<MesSendItem> pendingItems;
            lock (_queueLock)
            {
                pendingItems = _sendQueue.Where(item => IsWorkflowCommand(item.CommandType))
                    .Distinct().ToList();
                if (_currentItem != null && IsWorkflowCommand(_currentItem.CommandType) &&
                    !pendingItems.Contains(_currentItem))
                {
                    pendingItems.Add(_currentItem);
                }

                Queue<MesSendItem> remaining = new Queue<MesSendItem>(_sendQueue.Where(item =>
                    ReferenceEquals(item, _currentItem) || !IsWorkflowCommand(item.CommandType)));
                _sendQueue.Clear();
                foreach (MesSendItem item in remaining) { _sendQueue.Enqueue(item); }
            }

            foreach (MesSendItem item in pendingItems)
            {
                CompleteWorkflowRequest(item, new DeokilMesWorkflowResponse
                {
                    IsError = true,
                    Message = reason ?? "MES workflow cancelled."
                });
            }
        }
        private void CancelQueuedEquipmentVerifications(string reason, bool requiresReconnect)
        {
            List<MesSendItem> cancelledItems;
            lock (_queueLock)
            {
                cancelledItems = _sendQueue
                    .Where(item => item.CommandType == DeokilMesCommandType.EquipmentSearch)
                    .ToList();
                if (cancelledItems.Count == 0) { return; }

                Queue<MesSendItem> remainingItems = new Queue<MesSendItem>(_sendQueue
                    .Where(item => item.CommandType != DeokilMesCommandType.EquipmentSearch));
                _sendQueue.Clear();
                foreach (MesSendItem item in remainingItems) { _sendQueue.Enqueue(item); }
            }

            foreach (MesSendItem item in cancelledItems)
            {
                CompleteEquipmentVerification(item, CreateEquipmentVerificationFailure(
                    item.RequestValue, reason, requiresReconnect));
            }
            SetEquipmentSearchPending(false);
            SetEquipmentVerified(false);
        }
        private bool IsAllowedEquipmentId(string equipmentId)
        {
            string normalized = NormalizeField(equipmentId);
            string configured = _config?.Workflow?.AllowedReflowEquipmentIds;
            string[] allowed = string.IsNullOrWhiteSpace(configured)
                ? RegisteredReflowEquipmentIds
                : configured.Split(new[] { '|', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(NormalizeField).Where(value => value != "").ToArray();
            return allowed.Any(allowedId =>
                string.Equals(allowedId, normalized, StringComparison.OrdinalIgnoreCase));
        }
        private static DeokilEquipmentVerificationResult CreateEquipmentVerificationFailure(
            string equipmentId, string message, bool requiresReconnect)
        {
            return new DeokilEquipmentVerificationResult
            {
                EquipmentId = NormalizeField(equipmentId),
                IsVerified = false,
                RequiresReconnect = requiresReconnect,
                Message = message ?? "Equipment verification failed."
            };
        }
        private static void CompleteEquipmentVerification(
            MesSendItem item, DeokilEquipmentVerificationResult result)
        {
            if (item == null || item.EquipmentCompletion == null) { return; }
            item.EquipmentCompletion.TrySetResult(result ?? CreateEquipmentVerificationFailure(
                item.RequestValue, "Equipment verification failed.", false));
        }
        private void CancelQueuedBarcodeSearches(string reason)
        {
            List<MesSendItem> cancelledItems;
            lock (_queueLock)
            {
                cancelledItems = _sendQueue
                    .Where(item => item.CommandType == DeokilMesCommandType.BarcodeSearch)
                    .ToList();
                Queue<MesSendItem> remainingItems = new Queue<MesSendItem>(_sendQueue
                    .Where(item => item.CommandType != DeokilMesCommandType.BarcodeSearch));

                _sendQueue.Clear();
                foreach (MesSendItem item in remainingItems) { _sendQueue.Enqueue(item); }
            }

            foreach (MesSendItem item in cancelledItems)
            {
                BarcodeSearchCompleted?.Invoke(this, new DeokilBarcodeSearchResult
                {
                    RequestId = item.RequestId,
                    ScannedBarcode = item.RequestValue,
                    IsCancelled = true,
                    Message = reason
                });
            }
        }
        private string BuildInspectionResultBody(DeokilReflowResult result)
        {
            // DIMES TR95032 필드 순서
            // 상대 MES 사양의 순서를 유지해야 하므로 필드 추가/삭제 시 DIMES 사양서와 함께 확인한다.
            List<string> fields = new List<string>
            {
                NormalizeField(result.MainBarcode),
                NormalizeField(result.EquipmentId),
                NormalizeField(result.OxygenPpm),
                NormalizeField(result.ConveyorSpeed),
                NormalizeField(result.MasterFileName),
                NormalizeField(result.TopMeasuredValues),
                NormalizeField(result.BotMeasuredValues)
            };
            DeokilMesInspectionResultPayloadFormat payloadFormat = _config == null
                ? DeokilMesInspectionResultPayloadFormat.DimesV3NineFieldsWithEmployeeId
                : _config.InspectionResultPayloadFormat;
            if (payloadFormat == DeokilMesInspectionResultPayloadFormat.DimesV3NineFieldsWithEmployeeId)
            {
                fields.Add(NormalizeField(result.EmployeeId));
            }
            fields.Add(NormalizeField(result.Result).ToUpperInvariant());
            return string.Join(";", fields);
        }
        private static string NormalizeField(string value)
        {
            return (value ?? "").Replace(";", ",").Replace("\r", " ").Replace("\n", " ").Trim();
        }
        private static string CreateSensitiveRequestFingerprint(string value)
        {
            byte[] bytes = DimesEncoding.GetBytes(value ?? "");
            using (SHA256 sha256 = SHA256.Create())
            {
                return Convert.ToBase64String(sha256.ComputeHash(bytes));
            }
        }
        private static byte[] BuildDimesPacket(byte packetId, int trCode, string body)
        {
            byte[] bodyBytes = DimesEncoding.GetBytes(body ?? "");
            byte[] packet = new byte[DimesHeaderSize + bodyBytes.Length];

            WriteInt32(packet, 0, DimesHeaderBodySize + bodyBytes.Length);
            packet[5] = packetId;
            WriteInt32(packet, 7, trCode);
            WriteInt32(packet, 216, 0);
            // DIMES V3 예제와 이엠포커스 기준 패킷은 비압축 송신 시
            // PacketID 0x90/0x92 모두 Org_Len을 0으로 사용한다. 본문 길이는
            // TotLength로 이미 전달되므로, 여기에 원문 길이를 쓰면 상대가
            // 압축 본문으로 오인할 수 있다.
            WriteInt32(packet, 220, 0);
            packet[224] = DimesSqlGu;
            WriteInt32(packet, 225, 0);
            WriteInt32(packet, 244, 0);
            Buffer.BlockCopy(bodyBytes, 0, packet, DimesHeaderSize, bodyBytes.Length);

            return packet;
        }
        private static DimesMessage ParseDimesPacket(byte[] packet)
        {
            int totalLength = BitConverter.ToInt32(packet, 0);
            int bodyLength = Math.Max(0, totalLength - DimesHeaderBodySize);
            string body = "";

            if (bodyLength > 0 && packet.Length >= DimesHeaderSize + bodyLength)
            {
                body = DimesEncoding.GetString(packet, DimesHeaderSize, bodyLength).TrimEnd('\0', ' ');
            }

            int recordCount = BitConverter.ToInt32(packet, 244);
            if (recordCount < 0 || recordCount > 1000)
            {
                throw new FormatException($"Invalid DIMES record count: {recordCount}");
            }

            return new DimesMessage
            {
                TotalLength = totalLength,
                PacketId = packet[5],
                ErrGu = (char)packet[6],
                TrCode = BitConverter.ToInt32(packet, 7),
                BeAf = (char)packet[11],
                MsgCd = DimesEncoding.GetString(packet, 12, 4).Trim('\0', ' '),
                Msg = DimesEncoding.GetString(packet, 16, 200).Trim('\0', ' '),
                Body = body,
                RecordCount = recordCount
            };
        }
        private void HandleLoginReturn(DimesMessage message, MesSendItem currentItem)
        {
            DeokilMesLoginInfo info;
            bool isProvisionalLogin = false;
            if (message.PacketId != DimesPacketSearch)
            {
                info = new DeokilMesLoginInfo
                {
                    EmployeeId = currentItem.RequestValue,
                    Message = "MES Login Packet ID Error"
                };
            }
            else if (currentItem.SensitiveRequestFingerprint != "" &&
                string.Equals(currentItem.SensitiveRequestFingerprint,
                CreateSensitiveRequestFingerprint(message.Body), StringComparison.Ordinal))
            {
                // The DIMES development account returns the two request fields unchanged, then
                // authorizes protected TR95001 requests on the same TCP session. Accept this as a
                // provisional login without retaining/logging field 2; mandatory equipment
                // verification immediately proves the authenticated session or rolls login back.
                info = new DeokilMesLoginInfo
                {
                    IsLoggedIn = !message.IsError,
                    IsEmployeeIdentityVerified = false,
                    EmployeeId = currentItem.RequestValue,
                    EmployeeName = currentItem.RequestValue,
                    RawBody = "<redacted echo>",
                    Message = message.IsError
                        ? message.ErrorText
                        : "MES Login OK; equipment verification required"
                };
                isProvisionalLogin = info.IsLoggedIn;
            }
            else if (message.IsError)
            {
                info = ParseLoginInfo(message, currentItem.RequestValue);
            }
            else
            {
                info = ParseLoginInfo(message, currentItem.RequestValue);
            }
            if (info.IsLoggedIn && !IsConnected)
            {
                info.IsLoggedIn = false;
                info.Message = "MES Disconnected";
            }

            CompleteLogin(info, isProvisionalLogin
                ? DeokilMesLoginPhase.Provisional
                : info.IsLoggedIn ? DeokilMesLoginPhase.Verified : DeokilMesLoginPhase.None);

            if (!info.IsLoggedIn)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, info.Message));
            }
            else
            {
                LogOccurred?.Invoke(this, isProvisionalLogin
                    ? $"MES Login Response OK; equipment verification required: {info.EmployeeId}"
                    : $"MES Login OK: {info.EmployeeId} {info.EmployeeName}");
            }
        }
        private DeokilEquipmentVerificationResult HandleEquipmentSearchReturn(
            List<DimesMessage> messages, MesSendItem currentItem)
        {
            string requestedEquipmentId = NormalizeField(currentItem.RequestValue);
            if (!IsConnected || _responseSyncLost)
            {
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
                return CreateEquipmentVerificationFailure(requestedEquipmentId,
                    !IsConnected ? "MES Disconnected" : "MES reconnect required after response synchronization loss.", true);
            }
            if (!HasEquipmentVerificationSession())
            {
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
                return CreateEquipmentVerificationFailure(requestedEquipmentId,
                    "MES login was cleared before equipment verification completed.", false);
            }
            if (!string.Equals(EquipmentId, requestedEquipmentId, StringComparison.OrdinalIgnoreCase))
            {
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
                string message = $"Equipment ID changed during verification: {requestedEquipmentId}";
                LogOccurred?.Invoke(this, message);
                return CreateEquipmentVerificationFailure(requestedEquipmentId, message, false);
            }

            DimesMessage error = messages.FirstOrDefault(message => message.IsError);
            if (error != null)
            {
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, error.ErrorText));
                return CreateEquipmentVerificationFailure(requestedEquipmentId, error.ErrorText, false);
            }

            List<DeokilMesEquipmentInfo> equipments = ParseEquipmentList(CombineResponseBodies(messages));
            DeokilMesEquipmentInfo selectedEquipment = equipments.FirstOrDefault(equipment =>
                string.Equals(equipment.EquipmentId, requestedEquipmentId, StringComparison.OrdinalIgnoreCase));

            if (selectedEquipment == null)
            {
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
                string message = $"Equipment not found: {requestedEquipmentId}";
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                    message));
                return CreateEquipmentVerificationFailure(requestedEquipmentId, message, false);
            }
            if (!string.Equals(selectedEquipment.ProcessCode, "REF01", StringComparison.OrdinalIgnoreCase))
            {
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
                string message = $"Invalid reflow process: {selectedEquipment.ProcessCode}";
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                    message));
                return CreateEquipmentVerificationFailure(requestedEquipmentId, message, false);
            }
            if (string.Equals(selectedEquipment.MasterSampleRequired, "Y", StringComparison.OrdinalIgnoreCase))
            {
                SetEquipmentSearchPending(false);
                SetEquipmentVerified(false);
                string message = $"Master sample verification is required for {selectedEquipment.EquipmentId}.";
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                    message));
                return CreateEquipmentVerificationFailure(requestedEquipmentId, message, false);
            }

            lock (_equipmentLock)
            {
                _equipmentList = equipments;
                _selectedEquipment = selectedEquipment;
                _config.EquipmentId = selectedEquipment.EquipmentId;
                _isEquipmentVerified = true;
                unchecked { _equipmentVerificationGeneration++; }
                _isEquipmentSearchPending = false;
            }

            PromoteProvisionalLogin();

            LogOccurred?.Invoke(this, $"MES Equipment Verified: {selectedEquipment.DisplayText}");
            RaiseEquipmentListChanged();
            return new DeokilEquipmentVerificationResult
            {
                EquipmentId = selectedEquipment.EquipmentId,
                Equipment = selectedEquipment.Clone(),
                IsVerified = true,
                RequiresReconnect = false,
                Message = $"MES Equipment Verified: {selectedEquipment.DisplayText}"
            };
        }
        private void HandleBarcodeSearchReturn(List<DimesMessage> messages, MesSendItem currentItem)
        {
            List<DeokilBarcodeInfo> barcodes = ParseBarcodeSearchRecords(messages);
            List<string> xoutCodes = messages.SelectMany(message => message.XoutCodes)
                .Concat(barcodes.SelectMany(barcode => barcode.XoutCodes ?? new List<string>()))
                .Distinct().ToList();
            bool hasHeaderXout = messages.Any(message =>
                DimesMessage.ExtractXoutCodes($"{message.MsgCd} {message.Msg}").Count > 0);
            DimesMessage error = messages.FirstOrDefault(message => message.IsError && !message.IsXout);
            bool hasXout3 = xoutCodes.Contains("XOUT3");
            bool equipmentMatches = string.Equals(EquipmentId, currentItem.EquipmentId, StringComparison.OrdinalIgnoreCase);
            int expectedRecordCount = Math.Max(1, currentItem.ExpectedRecordCount);
            bool requiresExactMultiRowMap = currentItem.ExpectedRecordCount > 1;
            int[] arraySequences = barcodes.Select(barcode => barcode.ArraySequence).OrderBy(value => value).ToArray();
            bool hasUniqueArraySequences = arraySequences.Distinct().Count() == arraySequences.Length;
            bool hasUniquePcbBarcodes = barcodes
                .Where(barcode => !string.IsNullOrWhiteSpace(barcode.PcbBarcode))
                .Select(barcode => barcode.PcbBarcode.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase).Count() == barcodes.Count;
            string requestedBarcode = NormalizeField(currentItem.RequestValue);
            bool containsRequestedBarcode = barcodes.Any(barcode =>
                string.Equals(barcode.MainBarcode, requestedBarcode, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(barcode.PcbBarcode, requestedBarcode, StringComparison.OrdinalIgnoreCase));
            bool hasCompleteBarcodeMap = barcodes.Count > 0 && hasUniqueArraySequences &&
                hasUniquePcbBarcodes && containsRequestedBarcode &&
                (!requiresExactMultiRowMap ||
                 (barcodes.Count == expectedRecordCount &&
                  arraySequences.SequenceEqual(Enumerable.Range(1, expectedRecordCount))));
            bool canProceed = IsReady && equipmentMatches && error == null && hasCompleteBarcodeMap &&
                CanProceedBarcodeXoutPolicy(xoutCodes, barcodes, hasHeaderXout);

            string messageText;
            if (error != null)
            {
                messageText = error.ErrorText;
            }
            else if (hasXout3)
            {
                messageText = "XOUT3: Previous process missing";
            }
            else if (barcodes.Count == 0 && xoutCodes.Count > 0)
            {
                messageText = $"{string.Join(",", xoutCodes.ToArray())}: No processable barcode";
            }
            else if (hasHeaderXout && !canProceed)
            {
                messageText = $"{string.Join(",", xoutCodes.ToArray())}: Header/Msg XOUT mapping is unconfirmed";
            }
            else if (barcodes.Count == 0)
            {
                messageText = "Barcode not found.";
            }
            else if (!hasCompleteBarcodeMap)
            {
                if (!containsRequestedBarcode)
                {
                    messageText = "Barcode response does not contain the requested representative code.";
                }
                else if (!hasUniquePcbBarcodes)
                {
                    messageText = "Barcode response contains duplicate PCB barcode values.";
                }
                else
                {
                    messageText = requiresExactMultiRowMap
                    ? $"Barcode response map is incomplete: Expected={expectedRecordCount}, Parsed={barcodes.Count}."
                    : "Barcode response contains duplicate or invalid array sequence values.";
                }
            }
            else if (!equipmentMatches)
            {
                messageText = "Equipment ID changed during barcode search.";
            }
            else if (!IsReady)
            {
                messageText = "MES is not ready.";
            }
            else
            {
                messageText = xoutCodes.Count == 0
                    ? $"Barcode Search OK: {barcodes.Count}"
                    : $"Barcode Search OK: {barcodes.Count}, {string.Join(",", xoutCodes.ToArray())}";
            }

            if (!canProceed)
            {
                LogOccurred?.Invoke(this, $"Barcode Search Rejected: {messageText}");
            }
            else
            {
                LogOccurred?.Invoke(this, messageText);
            }

            BarcodeSearchCompleted?.Invoke(this, new DeokilBarcodeSearchResult
            {
                RequestId = currentItem.RequestId,
                ScannedBarcode = currentItem.RequestValue,
                EquipmentId = currentItem.EquipmentId,
                CanProceed = canProceed,
                Message = messageText,
                Barcodes = barcodes
            });
        }
        private bool CanProceedBarcodeXoutPolicy(List<string> xoutCodes, List<DeokilBarcodeInfo> barcodes,
            bool hasHeaderXout)
        {
            if (barcodes == null || barcodes.Count == 0) { return false; }
            if (xoutCodes == null || xoutCodes.Count == 0) { return true; }
            if (xoutCodes.Contains("XOUT3")) { return false; }

            DeokilMesXoutPolicy policy = _config.Workflow == null
                ? DeokilMesXoutPolicy.LegacySafe
                : _config.Workflow.BarcodeXoutPolicy;
            if (hasHeaderXout && policy != DeokilMesXoutPolicy.AllowAnyXoutWithBarcodeRows)
            {
                // Header/Msg XOUT cannot be assigned to a particular array row
                // until the vendor supplies an actual multi-row example.
                return false;
            }
            switch (policy)
            {
                case DeokilMesXoutPolicy.BlockAnyXout:
                    return false;
                case DeokilMesXoutPolicy.RequireMixedOkAndXout12:
                    return barcodes.Any(barcode => barcode.XoutCodes == null || barcode.XoutCodes.Count == 0);
                case DeokilMesXoutPolicy.AllowAnyXoutWithBarcodeRows:
                    return true;
                default:
                    return barcodes.Any(barcode => barcode.XoutCodes == null || barcode.XoutCodes.Count == 0);
            }
        }
        private DeokilMesLoginInfo ParseLoginInfo(DimesMessage message, string requestEmployeeId)
        {
            requestEmployeeId = NormalizeField(requestEmployeeId);
            DeokilMesLoginInfo info = new DeokilMesLoginInfo
            {
                IsLoggedIn = false,
                EmployeeId = requestEmployeeId,
                RawBody = message.IsError ? "<redacted error body>" : message.Body ?? "",
                Message = message.ErrorText
            };

            if (message.IsError)
            {
                return info;
            }

            string responseEmployeeId = "";
            string responseEmployeeName = "";
            string[] fields = SplitDimesBody(message.Body);
            bool isFixedWidthResponse = fields.Length == 1 && (message.Body ?? "").Length > 10;
            if (fields.Length < 2 && !isFixedWidthResponse)
            {
                info.Message = "MES Login Response Field Error";
                return info;
            }
            if (fields.Length > 0) { responseEmployeeId = fields[0]; }
            if (fields.Length > 1) { responseEmployeeName = fields[1]; }

            if (isFixedWidthResponse)
            {
                string body = message.Body ?? "";
                responseEmployeeId = body.Substring(0, 10).Trim();
                responseEmployeeName = body.Substring(10, Math.Min(20, body.Length - 10)).Trim();
            }

            info.EmployeeId = responseEmployeeId == "" ? requestEmployeeId : responseEmployeeId;
            info.EmployeeName = responseEmployeeName;
            info.IsLoggedIn = responseEmployeeId != "" && responseEmployeeName != "" &&
                string.Equals(responseEmployeeId, requestEmployeeId, StringComparison.Ordinal);
            info.IsEmployeeIdentityVerified = info.IsLoggedIn;
            info.Message = info.IsLoggedIn
                ? "MES Login OK"
                : responseEmployeeId != "" && !string.Equals(responseEmployeeId, requestEmployeeId, StringComparison.Ordinal)
                    ? "MES Login Response ID Mismatch"
                    : "MES Login Response Error";
            return info;
        }
        private void CompleteLogin(DeokilMesLoginInfo info)
        {
            CompleteLogin(info, info != null && info.IsLoggedIn
                ? DeokilMesLoginPhase.Verified
                : DeokilMesLoginPhase.None);
        }
        private void CompleteLogin(DeokilMesLoginInfo info, DeokilMesLoginPhase phase)
        {
            if (info == null) { info = new DeokilMesLoginInfo(); }

            DeokilMesLoginInfo publicInfo;
            lock (_loginLock)
            {
                _loginPhase = info.IsLoggedIn ? phase : DeokilMesLoginPhase.None;
                if (_loginPhase == DeokilMesLoginPhase.Verified)
                {
                    _loginInfo = info;
                }
                else if (_loginPhase == DeokilMesLoginPhase.Provisional)
                {
                    _loginInfo = new DeokilMesLoginInfo
                    {
                        IsLoggedIn = false,
                        IsEmployeeIdentityVerified = false,
                        EmployeeId = info.EmployeeId,
                        EmployeeName = info.EmployeeName,
                        RawBody = "<redacted echo>",
                        Message = "MES equipment verification required"
                    };
                }
                else
                {
                    _loginInfo = new DeokilMesLoginInfo
                    {
                        EmployeeId = info.EmployeeId,
                        Message = info.Message
                    };
                }
                _lastLoginResult = info;
                _loginWaitHandle.Set();
                publicInfo = _loginInfo;
            }

            RaiseLoginStateChanged(publicInfo);
        }
        private bool HasEquipmentVerificationSession()
        {
            lock (_loginLock)
            {
                return _loginPhase == DeokilMesLoginPhase.Provisional ||
                    _loginPhase == DeokilMesLoginPhase.Verified;
            }
        }
        private bool HasWorkOrderSelectionSession()
        {
            return IsConnected && IsLoggedIn && IsEquipmentVerified && !_responseSyncLost;
        }
        private bool TryCaptureWorkOrderSelectionSession(out int sessionEpoch, out string equipmentId,
            out long equipmentVerificationGeneration)
        {
            sessionEpoch = 0;
            equipmentId = "";
            equipmentVerificationGeneration = 0;
            if (!IsConnected || _responseSyncLost) { return false; }
            lock (_loginLock)
            {
                if (_loginPhase != DeokilMesLoginPhase.Verified) { return false; }
                lock (_equipmentLock)
                {
                    if (!_isEquipmentVerified) { return false; }
                    sessionEpoch = _sessionEpoch;
                    equipmentId = NormalizeField(_selectedEquipment?.EquipmentId ?? _config.EquipmentId);
                    equipmentVerificationGeneration = _equipmentVerificationGeneration;
                    if (equipmentId == "") { return false; }
                    return true;
                }
            }
        }
        private bool IsWorkOrderSelectionSessionCurrent(int sessionEpoch, string equipmentId,
            long equipmentVerificationGeneration)
        {
            if (!IsConnected || _responseSyncLost) { return false; }
            lock (_loginLock)
            {
                if (_loginPhase != DeokilMesLoginPhase.Verified || _sessionEpoch != sessionEpoch)
                {
                    return false;
                }
                lock (_equipmentLock)
                {
                    return _isEquipmentVerified &&
                        _equipmentVerificationGeneration == equipmentVerificationGeneration &&
                        string.Equals(_selectedEquipment?.EquipmentId ?? _config.EquipmentId,
                            equipmentId, StringComparison.OrdinalIgnoreCase);
                }
            }
        }
        private bool TryActivateWorkOrderRecipeSelection(int sessionEpoch, string equipmentId,
            long equipmentVerificationGeneration, string workOrderId, string selectedRecipeFileName)
        {
            if (!IsConnected || _responseSyncLost) { return false; }
            lock (_loginLock)
            {
                if (_loginPhase != DeokilMesLoginPhase.Verified || _sessionEpoch != sessionEpoch)
                {
                    return false;
                }
                lock (_equipmentLock)
                {
                    if (!_isEquipmentVerified ||
                        _equipmentVerificationGeneration != equipmentVerificationGeneration ||
                        !string.Equals(_selectedEquipment?.EquipmentId ?? _config.EquipmentId,
                            equipmentId, StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }
                    _activeWorkOrderId = NormalizeField(workOrderId);
                    _activeRecipeFileName = NormalizeField(selectedRecipeFileName);
                    _isWorkOrderRecipeReady = true;
                    return true;
                }
            }
        }
        private int CurrentSessionEpoch
        {
            get
            {
                lock (_loginLock) { return _sessionEpoch; }
            }
        }
        private void PromoteProvisionalLogin()
        {
            DeokilMesLoginInfo verifiedInfo = null;
            lock (_loginLock)
            {
                if (_loginPhase != DeokilMesLoginPhase.Provisional) { return; }

                _loginPhase = DeokilMesLoginPhase.Verified;
                verifiedInfo = new DeokilMesLoginInfo
                {
                    IsLoggedIn = true,
                    // TR95001 proves the authenticated equipment session only.
                    // It cannot turn a credential echo into a verified operator ID.
                    IsEmployeeIdentityVerified = _loginInfo.IsEmployeeIdentityVerified,
                    EmployeeId = _loginInfo.EmployeeId,
                    EmployeeName = _loginInfo.EmployeeName,
                    RawBody = "<redacted echo>",
                    Message = "MES session OK; equipment verified; employee identity unverified"
                };
                _loginInfo = verifiedInfo;
            }

            RaiseLoginStateChanged(verifiedInfo);
        }
        private void ResetLogin(bool signalWait)
        {
            DeokilMesLoginInfo info = new DeokilMesLoginInfo();

            lock (_loginLock)
            {
                unchecked { _sessionEpoch++; }
                _loginPhase = DeokilMesLoginPhase.None;
                _loginInfo = info;
                if (signalWait)
                {
                    _lastLoginResult = info;
                    _loginWaitHandle.Set();
                }
            }

            RaiseLoginStateChanged(info);
        }
        private void SetEquipmentVerified(bool value)
        {
            bool changed;
            lock (_equipmentLock)
            {
                changed = _isEquipmentVerified != value;
                _isEquipmentVerified = value;
                unchecked { _equipmentVerificationGeneration++; }
                if (!value)
                {
                    _isWorkOrderRecipeReady = false;
                    _activeWorkOrderId = "";
                    _activeRecipeFileName = "";
                }
            }

            if (changed)
            {
                RaiseEquipmentListChanged();
            }
        }
        private void SetEquipmentSearchPending(bool value)
        {
            bool changed;
            lock (_equipmentLock)
            {
                changed = _isEquipmentSearchPending != value;
                _isEquipmentSearchPending = value;
            }

            if (changed)
            {
                RaiseEquipmentListChanged();
            }
        }
        private void RaiseEquipmentListChanged()
        {
            try
            {
                EquipmentListChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                try { LogOccurred?.Invoke(this, $"Equipment UI update error: {ex.Message}"); }
                catch (Exception) { }
            }
        }
        private void RaiseLoginStateChanged(DeokilMesLoginInfo info)
        {
            try
            {
                LoginStateChanged?.Invoke(this, info);
            }
            catch (Exception ex)
            {
                try { LogOccurred?.Invoke(this, $"Login UI update error: {ex.Message}"); }
                catch (Exception) { }
            }
        }
        private static string[] SplitDimesBody(string body)
        {
            if (string.IsNullOrEmpty(body)) { return new string[0]; }
            return body.Split(new[] { ';' }, StringSplitOptions.None).Select(field => NormalizeField(field)).ToArray();
        }
        private static string CombineResponseBodies(IEnumerable<DimesMessage> messages)
        {
            return string.Join(Environment.NewLine, messages
                .Where(message => !string.IsNullOrWhiteSpace(message.Body))
                .Select(message => message.Body)
                .ToArray());
        }
        private static int CountResponseRecords(DimesMessage message)
        {
            if (message == null || string.IsNullOrWhiteSpace(message.Body)) { return 1; }

            // The live DIMES TR95009 server packs every result row into one Body
            // without CR/LF.  A row is MainBarcode;ArraySequence;PcbBarcode plus
            // four reserved fields.  Treat it as a packed response only when the
            // field count exactly matches RCnt * 7; reserved values must never be
            // mistaken for the start of another row.  This also keeps the existing
            // one-row-per-packet and CR/LF-delimited forms valid.
            if (message.TrCode == DimesTrBarcodeSearch && (!message.IsError || message.IsXout))
            {
                int barcodeRecordCount = SplitBarcodeSearchRecordFields(message.Body, message.RecordCount).Count;
                if (barcodeRecordCount > 0) { return barcodeRecordCount; }
            }

            int count = Regex.Split(message.Body, @"\r\n|\n")
                .Count(record => !string.IsNullOrWhiteSpace(record));
            return Math.Max(1, count);
        }
        private static List<string[]> SplitBarcodeSearchRecordFields(string body, int recordCount)
        {
            List<string[]> records = new List<string[]>();
            string[] lines = Regex.Split(body ?? "", @"\r\n|\n")
                .Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
            foreach (string line in lines)
            {
                string[] fields = SplitDimesBody((line ?? "").Trim());
                if (fields.Length < 3) { continue; }

                // CR/LF already provides an unambiguous record boundary.  DIMES also
                // supports the legacy one-row-per-packet form where every packet may
                // still carry the total RCnt, so only apply packed chunking to the
                // sole line whose complete field count proves that shape.
                bool isPackedBody = lines.Length == 1 && recordCount > 1 &&
                    fields.Length == recordCount * 7;
                if (!isPackedBody)
                {
                    records.Add(fields);
                    continue;
                }

                List<string[]> packedRecords = new List<string[]>();
                for (int index = 0; index < recordCount; index++)
                {
                    packedRecords.Add(fields.Skip(index * 7).Take(7).ToArray());
                }

                // RCnt says every packed row belongs to one result set.  Never
                // accept a partial map when one of those rows is malformed.
                if (!packedRecords.All(IsValidBarcodeSearchRecordFields))
                {
                    continue;
                }
                records.AddRange(packedRecords);
            }
            return records;
        }
        private static bool IsValidBarcodeSearchRecordFields(string[] fields)
        {
            int arraySequence;
            return fields != null && fields.Length >= 3 && fields[0] != "" &&
                int.TryParse(fields[1], out arraySequence) && arraySequence > 0 && fields[2] != "";
        }
        private static List<DeokilBarcodeInfo> ParseBarcodeSearchRecords(IEnumerable<DimesMessage> messages)
        {
            List<DeokilBarcodeInfo> barcodes = new List<DeokilBarcodeInfo>();
            foreach (DimesMessage message in messages)
            {
                // XOUT can be supplied in a reserved field of one record in a
                // multi-row Body.  Keep valid rows and attach row-level XOUT;
                // policy is evaluated only after every row has been parsed.
                if (message.IsError && !message.IsXout) { continue; }
                List<string> headerXoutCodes = DimesMessage.ExtractXoutCodes($"{message.MsgCd} {message.Msg}");

                foreach (string[] fields in SplitBarcodeSearchRecordFields(message.Body, message.RecordCount))
                {
                    int arraySequence;
                    if (!IsValidBarcodeSearchRecordFields(fields) ||
                        !int.TryParse(fields[1], out arraySequence)) { continue; }
                    string record = string.Join(";", fields);
                    List<string> rowXoutCodes = headerXoutCodes
                        .Concat(DimesMessage.ExtractXoutCodes(record)).Distinct().ToList();
                    barcodes.Add(new DeokilBarcodeInfo
                    {
                        MainBarcode = fields[0],
                        ArraySequence = arraySequence,
                        PcbBarcode = fields[2],
                        XoutCodes = rowXoutCodes
                    });
                }
            }
            return barcodes;
        }
        private static List<DeokilMesEquipmentInfo> ParseEquipmentList(string body)
        {
            List<DeokilMesEquipmentInfo> equipments = new List<DeokilMesEquipmentInfo>();
            foreach (string record in Regex.Split(body ?? "", @"\r\n|\n"))
            {
                string text = (record ?? "").Trim();
                if (text == "") { continue; }

                string[] fields = SplitDimesBody(text);
                if (fields.Length == 0) { continue; }

                // TR95001 응답 필드
                DeokilMesEquipmentInfo equipment = new DeokilMesEquipmentInfo
                {
                    EquipmentId = fields.Length > 0 ? fields[0] : "",
                    ProcessCode = fields.Length > 1 ? fields[1] : "",
                    BarcodeType = fields.Length > 2 ? fields[2] : "",
                    MaxInspectionCount = fields.Length > 3 ? fields[3] : "",
                    CheckPreviousProcess = fields.Length > 4 ? fields[4] : "",
                    MaterialRequired = fields.Length > 5 ? fields[5] : "",
                    ProcessType = fields.Length > 6 ? fields[6] : "",
                    LineCode = fields.Length > 7 ? fields[7] : "",
                    MasterSampleRequired = fields.Length > 8 ? fields[8] : ""
                };

                if (equipment.EquipmentId != "")
                {
                    equipments.Add(equipment);
                }
            }
            return equipments;
        }
        private static void WriteInt32(byte[] data, int offset, int value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bytes, 0, data, offset, bytes.Length);
        }
        public void Save()
        {
            LogOccurred?.Invoke(this, "MES Data Save");
            _config.Save();
        }
    }

    class MesSendItem
    {
        private int _hasBeenDispatched;

        public byte[] Packet { get; set; }
        public string LogText { get; set; }
        public int RetryCount { get; set; }
        public DateTime SendTime { get; set; }
        public DeokilMesCommandType CommandType { get; set; }
        public string RequestValue { get; set; } = "";
        public long RequestId { get; set; }
        public string EquipmentId { get; set; } = "";
        public string SensitiveRequestFingerprint { get; set; } = "";
        public int TrCode { get; set; }
        public int ExpectedRecordCount { get; set; }
        public int ReceivedRecordCount { get; set; }
        public DateTime LastResponseTime { get; set; }
        public List<DimesMessage> Responses { get; } = new List<DimesMessage>();
        public TaskCompletionSource<DeokilEquipmentVerificationResult> EquipmentCompletion { get; set; }
        public TaskCompletionSource<DeokilMesWorkflowResponse> WorkflowCompletion { get; set; }
        public int SessionEpoch { get; set; }
        public Dictionary<string, string> WorkflowValues { get; set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public bool HasBeenDispatched
        {
            get { return Volatile.Read(ref _hasBeenDispatched) != 0; }
            set { Interlocked.Exchange(ref _hasBeenDispatched, value ? 1 : 0); }
        }
        public DeokilTcpGuardedSendOutcome GuardedSendOutcome { get; set; } =
            DeokilTcpGuardedSendOutcome.NotStarted;

        public void MarkWriteStarted()
        {
            Interlocked.Exchange(ref _hasBeenDispatched, 1);
        }
    }

    enum DeokilMesCommandType
    {
        Raw,
        Login,
        EquipmentSearch,
        BarcodeSearch,
        InspectionResult,
        DynamicEquipmentList,
        DynamicEquipmentSelect,
        WorkOrderList,
        WorkOrderSelect
    }

    enum DeokilMesLoginPhase
    {
        None,
        Provisional,
        Verified
    }

    public class DeokilMesEquipmentInfo
    {
        public string EquipmentId { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string ProcessCode { get; set; } = "";
        public string BarcodeType { get; set; } = "";
        public string MaxInspectionCount { get; set; } = "";
        public string CheckPreviousProcess { get; set; } = "";
        public string MaterialRequired { get; set; } = "";
        public string ProcessType { get; set; } = "";
        public string LineCode { get; set; } = "";
        public string MasterSampleRequired { get; set; } = "";
        public string DisplayText
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(DisplayName)) { return EquipmentId + " / " + DisplayName; }
                if (ProcessCode == "" && LineCode == "") { return EquipmentId; }
                return $"{EquipmentId} / {ProcessCode} / {LineCode}".Trim(' ', '/');
            }
        }
        public string BarcodeTypeText
        {
            get
            {
                // 26.06.25 ssy TR95001 바코드구분 표시
                // M: 대표 바코드, P: PCB 바코드, I: 개별 바코드로 host 설비조회 결과를 작업자 화면에 노출한다.
                switch ((BarcodeType ?? "").Trim().ToUpperInvariant())
                {
                    case "M": return "M / Main Barcode";
                    case "P": return "P / PCB Barcode";
                    case "I": return "I / Individual Barcode";
                    default:
                        string rawType = (BarcodeType ?? "").Trim();
                        return rawType == "" ? "" : $"{rawType} / Undefined (DIMES V3)";
                }
            }
        }
        public DeokilMesEquipmentInfo Clone()
        {
            return new DeokilMesEquipmentInfo
            {
                EquipmentId = EquipmentId,
                DisplayName = DisplayName,
                ProcessCode = ProcessCode,
                BarcodeType = BarcodeType,
                MaxInspectionCount = MaxInspectionCount,
                CheckPreviousProcess = CheckPreviousProcess,
                MaterialRequired = MaterialRequired,
                ProcessType = ProcessType,
                LineCode = LineCode,
                MasterSampleRequired = MasterSampleRequired
            };
        }
        public override string ToString()
        {
            return DisplayText;
        }
    }

    public class DeokilMesLoginInfo : EventArgs
    {
        public bool IsLoggedIn { get; set; }
        public bool IsEmployeeIdentityVerified { get; set; }
        public string EmployeeId { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        public string RawBody { get; set; } = "";
        public string Message { get; set; } = "";
    }

    public class DeokilEquipmentVerificationResult
    {
        public bool IsVerified { get; set; }
        public bool RequiresReconnect { get; set; }
        public string EquipmentId { get; set; } = "";
        public string Message { get; set; } = "";
        public DeokilMesEquipmentInfo Equipment { get; set; }
    }

    public class DeokilBarcodeInfo
    {
        public string MainBarcode { get; set; } = "";
        public int ArraySequence { get; set; }
        public string PcbBarcode { get; set; } = "";
        public List<string> XoutCodes { get; set; } = new List<string>();
    }

    public class DeokilBarcodeSearchResult : EventArgs
    {
        public long RequestId { get; set; }
        public string ScannedBarcode { get; set; } = "";
        public string EquipmentId { get; set; } = "";
        public bool CanProceed { get; set; }
        public bool IsCancelled { get; set; }
        public string Message { get; set; } = "";
        public List<DeokilBarcodeInfo> Barcodes { get; set; } = new List<DeokilBarcodeInfo>();
    }

    public class DimesMessage
    {
        public int TotalLength { get; set; }
        public byte PacketId { get; set; }
        public char ErrGu { get; set; }
        public int TrCode { get; set; }
        public char BeAf { get; set; }
        public string MsgCd { get; set; }
        public string Msg { get; set; }
        public string Body { get; set; }
        public int RecordCount { get; set; }

        public bool IsError => ErrGu == '1' || ErrGu == (char)1;
        public bool IsXout => XoutCodes.Count > 0;
        public bool IsXoutStopRequired => XoutCodes.Contains("XOUT3") || (XoutCodes.Count > 0 && !HasOkResult);
        public string ErrorText => IsXout ? $"{XoutCode}: {XoutText}" : string.IsNullOrEmpty(Msg) ? "DIMES Error" : Msg;
        public bool HasOkResult => Regex.IsMatch($"{MsgCd} {Msg} {Body}".ToUpper(), @"(^|[^A-Z0-9])OK([^A-Z0-9]|$)");
        public List<string> XoutCodes => ExtractXoutCodes($"{MsgCd} {Msg} {Body}");
        public string XoutCode
        {
            get
            {
                return string.Join(",", XoutCodes.ToArray());
            }
        }
        public string XoutText
        {
            get
            {
                List<string> texts = new List<string>();
                foreach (string code in XoutCodes)
                {
                    switch (code)
                    {
                        case "XOUT1": texts.Add("Already completed process"); break;
                        case "XOUT2": texts.Add("Previous process NG"); break;
                        case "XOUT3": texts.Add("Previous process missing"); break;
                    }
                }
                return string.Join(", ", texts.Distinct().ToArray());
            }
        }
        public static List<string> ExtractXoutCodes(string text)
        {
            List<string> codes = new List<string>();
            foreach (Match match in Regex.Matches(text ?? "", @"XOUT\s*([123](?:\s*[,/]\s*[123])*)", RegexOptions.IgnoreCase))
            {
                foreach (char code in match.Groups[1].Value)
                {
                    if (code >= '1' && code <= '3')
                    {
                        string value = $"XOUT{code}";
                        if (!codes.Contains(value)) { codes.Add(value); }
                    }
                }
            }
            return codes;
        }
        public override string ToString()
        {
            string xout = IsXout ? $" Xout={XoutCode}" : "";
            return $"TR{TrCode} PacketId=0x{PacketId:X2} ErrGu={GetDisplayChar(ErrGu)} RCnt={RecordCount} MsgCd={MsgCd} Msg={Msg} Body={Body}{xout}";
        }
        private static string GetDisplayChar(char value)
        {
            if (char.IsControl(value))
            {
                return $"0x{(int)value:X2}";
            }
            return value.ToString();
        }
    }

}


