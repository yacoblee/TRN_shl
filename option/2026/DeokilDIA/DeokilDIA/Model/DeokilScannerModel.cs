using DeokilDIA.Data;
using DeokilDIA.Lib;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace DeokilDIA.Model
{
    public sealed class DeokilScannerResult
    {
        public string Value { get; }
        public long Generation { get; }

        public DeokilScannerResult(string value, long generation)
        {
            Value = value ?? "";
            Generation = generation;
        }
    }

    public class DeokilScannerModel : IDisposable
    {
        #region Config

        private DeokilScannerConfig _config;

        public bool IsPassiveMode
        {
            get { return _config.IsPassiveMode; }
            set
            {
                if (_config.IsPassiveMode != value)
                {
                    _config.IsPassiveMode = value;
                }
            }
        }
        public bool UseAutoStart
        {
            get { return _config.UseAutoStart; }
            set
            {
                if (_config.UseAutoStart != value)
                {
                    _config.UseAutoStart = value;
                }
            }
        }
        public bool UseBarcode
        {
            get { return _config.UseBarcode; }
            set
            {
                if (_config.UseBarcode != value)
                {
                    _config.UseBarcode = value;
                    UseBarcodeChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        public string Ip
        {
            get { return _config.Ip; }
            set
            {
                if (_config.Ip != value)
                {
                    _config.Ip = value;
                }
            }
        }
        public int Port
        {
            get { return _config.Port; }
            set
            {
                if (_config.Port != value)
                {
                    _config.Port = value;
                }
            }
        }
        public int ReconnectInterval
        {
            get { return _config.ReconnectInterval; }
            set
            {
                if (_config.ReconnectInterval != value)
                {
                    _config.ReconnectInterval = value;
                }
            }
        }
        public DeokilScannerProfile ScannerProfile
        {
            get { return _config.ScannerProfile; }
            set
            {
                if (_config.ScannerProfile == value) { return; }
                if (IsStarted) { throw new InvalidOperationException("Stop the reader before changing its profile."); }
                _config.ScannerProfile = value;
                UseBarcodeChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        public bool IsConnectionPerRead
        {
            get { return _config.IsConnectionPerRead; }
            set { if (_config.IsConnectionPerRead != value) { _config.IsConnectionPerRead = value; } }
        }
        public bool UsesPlcBarcode => ScannerProfile == DeokilScannerProfile.PlcBarcode;
        public bool WasLastPerReadSessionComplete
        {
            get { lock (_receiveLock) { return _lastPerReadSessionComplete; } }
        }
        public string ScannerProfileText
        {
            get
            {
                switch (ScannerProfile)
                {
                    case DeokilScannerProfile.KeyenceExternalInput:
                        return "SR-X100W / TCP Input";
                    case DeokilScannerProfile.PlcBarcode:
                        return "SR-X100W / PLC Input";
                    default:
                        return $"Unsupported ({(int)ScannerProfile})";
                }
            }
        }

        #endregion

        #region Event

        public event EventHandler<string> LogOccurred;
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler UseBarcodeChanged;
        public event EventHandler<DeokilScannerResult> DataReceived;
        public event EventHandler<DeokilAlarm> AlarmOccurred;

        #endregion

        private readonly DeokilTcp _deokilTcp;

        private bool _plcStarted;
        public bool IsStarted => _plcStarted || _deokilTcp.IsStarted;
        public bool IsConnected => _deokilTcp.IsConnected;

        private readonly object _receiveLock = new object();
        private readonly DeokilScannerFrameDecoder _frameDecoder;
        private bool _noReadLatched;
        private bool _lastPerReadSessionComplete;
        private bool _sessionInvalid;
        private bool _stopping;
        private int _sessionResultCount;
        private long _connectionGeneration;
        private long _resultGeneration;

        public DeokilScannerModel(DeokilScannerConfig config)
        {
            _config = config;

            _frameDecoder = new DeokilScannerFrameDecoder();

            _deokilTcp = new DeokilTcp();
            _deokilTcp.StartStateChanged += OnStartStateChanged;
            _deokilTcp.ConnectStateChanged += OnConnectStateChanged;
            _deokilTcp.LogOccurred += OnLogOccurred;
            _deokilTcp.AlarmOccurred += OnAlarmOccurred;
            _deokilTcp.DataReceived += OnDataReceived;

            if (UseAutoStart && (UsesPlcBarcode || IPAddress.TryParse(Ip, out IPAddress ipAddress))) { Start(); }
        }

        public bool IsCurrentResultGeneration(long generation)
        {
            lock (_receiveLock) { return generation == _resultGeneration; }
        }
        public void Dispose()
        {
            _plcStarted = false;
            ResetReceiveState(true);
            if (_deokilTcp != null)
            {
                _deokilTcp.StartStateChanged -= OnStartStateChanged;
                _deokilTcp.ConnectStateChanged -= OnConnectStateChanged;
                _deokilTcp.LogOccurred -= OnLogOccurred;
                _deokilTcp.AlarmOccurred -= OnAlarmOccurred;
                _deokilTcp.DataReceived -= OnDataReceived;
                _deokilTcp.Dispose();
            }
        }

        private void OnStartStateChanged(object sender, EventArgs e)
        {
            ResetReceiveState(true);
            StartStateChanged?.Invoke(this, e);
            if (!IsStarted) { _stopping = false; }
        }
        private void OnConnectStateChanged(object sender, EventArgs e)
        {
            string eofFrame = null;
            bool incompletePerRead = false;
            long eventConnectionGeneration;
            long eventResultGeneration;
            lock (_receiveLock)
            {
                unchecked
                {
                    _connectionGeneration++;
                    _resultGeneration++;
                }
                eventConnectionGeneration = _connectionGeneration;
                eventResultGeneration = _resultGeneration;

                if (IsConnected)
                {
                    _frameDecoder.Reset();
                    _sessionResultCount = 0;
                    _sessionInvalid = false;
                    _lastPerReadSessionComplete = false;
                }
                else if (!_stopping && IsConnectionPerRead &&
                    ScannerProfile == DeokilScannerProfile.KeyenceExternalInput)
                {
                    // 일부 Keyence data-client 설정은 종료문자 없이 한 건을 보낸 뒤 EOF로 끝낸다.
                    // Only a confirmed orderly EOF may complete an unterminated code.
                    // Socket errors and unknown disconnect causes invalidate the session.
                    if (!(e is DeokilDisconnectEventArgs disconnect) || !disconnect.IsGracefulEof)
                    {
                        _sessionInvalid = true;
                    }
                    if (!_sessionInvalid) { eofFrame = _frameDecoder.Flush(Encoding.UTF8); }
                    else { _frameDecoder.Reset(); }
                }
                else
                {
                    _frameDecoder.Reset();
                    _sessionResultCount = 0;
                    _sessionInvalid = false;
                    _lastPerReadSessionComplete = false;
                }
            }

            if (!string.IsNullOrEmpty(eofFrame))
            {
                ProcessScannerFrame(eofFrame, eventConnectionGeneration, eventResultGeneration, true);
            }

            lock (_receiveLock)
            {
                if (eventConnectionGeneration == _connectionGeneration &&
                    eventResultGeneration == _resultGeneration &&
                    !IsConnected && IsConnectionPerRead &&
                    ScannerProfile == DeokilScannerProfile.KeyenceExternalInput)
                {
                    _lastPerReadSessionComplete = !_sessionInvalid && _sessionResultCount > 0;
                    incompletePerRead = !_lastPerReadSessionComplete && !_stopping;
                    _frameDecoder.Reset();
                    _sessionResultCount = 0;
                    _sessionInvalid = false;
                }
            }

            if (incompletePerRead)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.BarcodeReadError,
                    "Keyence per-read connection closed without a complete barcode result."));
            }
            ConnectStateChanged?.Invoke(this, e);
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
            try
            {
                IList<string> frames;
                bool overflowed;
                long eventConnectionGeneration;
                long eventResultGeneration;
                lock (_receiveLock)
                {
                    eventConnectionGeneration = _connectionGeneration;
                    eventResultGeneration = _resultGeneration;
                    frames = _frameDecoder.Push(e, Encoding.UTF8, out overflowed);
                    if (overflowed) { _sessionInvalid = true; }
                }

                if (overflowed)
                {
                    AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.BarcodeReadError,
                        "Scanner frame exceeded 4096 bytes and was discarded."));
                }

                foreach (string rawFrame in frames)
                {
                    ProcessScannerFrame(rawFrame, eventConnectionGeneration, eventResultGeneration, false);
                }
            }
            catch (Exception ex)
            {
                LogOccurred?.Invoke(this, $"[Error] {ex.Message}");
            }
        }

        private void ProcessScannerFrame(string rawFrame, long expectedConnectionGeneration,
            long expectedResultGeneration, bool allowDisconnected)
        {
            string frame = (rawFrame ?? "").Trim();
            if (frame == "") { return; }

            bool ignoreWhileNoReadLatched = false;
            bool noRead;
            long resultGeneration;
            lock (_receiveLock)
            {
                if (expectedConnectionGeneration != _connectionGeneration ||
                    expectedResultGeneration != _resultGeneration ||
                    (!allowDisconnected && !IsConnected))
                {
                    return;
                }

                _sessionResultCount++;
                noRead = IsNoReadFrame(frame);
                if (noRead)
                {
                    if (_noReadLatched) { return; }
                    _noReadLatched = true;
                }
                else
                {
                    // No-read 후 정상값이 연속 출력되어도 Alarm Clear 전에는
                    // 새 PCB 승인으로 사용하지 않는다.
                    ignoreWhileNoReadLatched = _noReadLatched;
                }
                resultGeneration = _resultGeneration;
            }

            LogOccurred?.Invoke(this, $"[Scanner Recv] {frame}");
            if (ignoreWhileNoReadLatched)
            {
                LogOccurred?.Invoke(this, $"Scanner frame ignored until the no-read alarm is cleared: {frame}");
                return;
            }

            if (noRead)
            {
                if (UseBarcode) { DataReceived?.Invoke(this, new DeokilScannerResult("NG", resultGeneration)); }
                return;
            }

            if (UseBarcode) { DataReceived?.Invoke(this, new DeokilScannerResult(frame, resultGeneration)); }
        }

        public void Start()
        {
            if (UsesPlcBarcode)
            {
                _plcStarted = !_plcStarted;
                ResetReceiveState(true);
                StartStateChanged?.Invoke(this, EventArgs.Empty);
                return;
            }
            if (IsStarted)
            {
                _stopping = true;
                _deokilTcp.Start();
                return;
            }
            _stopping = false;
            if (!Enum.IsDefined(typeof(DeokilScannerProfile), ScannerProfile))
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.BarcodeReadError,
                    $"Unsupported scanner profile: {(int)ScannerProfile}"));
                return;
            }
            if (IsConnectionPerRead &&
                (ScannerProfile != DeokilScannerProfile.KeyenceExternalInput || !IsPassiveMode))
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.BarcodeReadError,
                    "Connection-per-read is only valid for Keyence External Input in PC Server (Passive) mode."));
                return;
            }
            if (IPAddress.TryParse(Ip, out IPAddress ip))
            {
                LogOccurred?.Invoke(this, $"Scanner Connect Start: {ScannerProfileText}");
                if (ScannerProfile == DeokilScannerProfile.KeyenceExternalInput)
                {
                    LogOccurred?.Invoke(this,
                        "Keyence reader requirement: Data Protocol=None, one code per PCB, result terminator=CR/CRLF.");
                }
                _deokilTcp.IsPassiveMode = IsPassiveMode;
                _deokilTcp.Ip = ip;
                _deokilTcp.Port = Port;
                _deokilTcp.ReconnectInterval = ReconnectInterval;
                _deokilTcp.Start();
            }
            else
            {
                LogOccurred?.Invoke(this, $"Scanner Start Error: Invalid IP");
            }
        }

        public void ResetNoReadLatch()
        {
            lock (_receiveLock) { _noReadLatched = false; }
        }

        public void ResetPendingResult()
        {
            lock (_receiveLock)
            {
                _frameDecoder.CancelPartialFrame();
                _sessionResultCount = 0;
                _lastPerReadSessionComplete = false;
                unchecked
                {
                    _resultGeneration++;
                }
                _noReadLatched = false;
            }
        }

        public void Save()
        {
            LogOccurred?.Invoke(this, $"Scanner Data Save: {ScannerProfileText}");
            _config.Save();
        }

        private void ResetReceiveState(bool clearNoReadLatch)
        {
            lock (_receiveLock)
            {
                _frameDecoder.Reset();
                if (clearNoReadLatch) { _noReadLatched = false; }
                unchecked
                {
                    _connectionGeneration++;
                    _resultGeneration++;
                }
                _lastPerReadSessionComplete = false;
                _sessionInvalid = false;
                _sessionResultCount = 0;
            }
        }

        private static bool IsNoReadFrame(string frame)
        {
            return string.Equals(frame, "NG", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(frame, "ERROR", StringComparison.OrdinalIgnoreCase);
        }

    }


}
