using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;

namespace TATA.Main
{
    /// <summary>
    /// 정상 세션 복구 확인과 자동 재시작 예약을 동일한 lifecycle 경계에서 처리한다.
    /// lifecycle 작업이 이미 진행 중이면 callback/timer 쪽에서는 기다리지 않고 다음 신호를 사용한다.
    /// </summary>
    internal static class TataPassiveRecoverySynchronization
    {
        public static bool TryExecute(object lifecycleSync, Action action)
        {
            if (lifecycleSync == null) throw new ArgumentNullException("lifecycleSync");
            if (action == null) throw new ArgumentNullException("action");

            if (!Monitor.TryEnter(lifecycleSync))
                return false;

            try
            {
                action();
                return true;
            }
            finally
            {
                Monitor.Exit(lifecycleSync);
            }
        }
    }

    internal enum TataSecsGemRecoverySignalKind
    {
        Connection,
        UsableSession,
    }

    /// <summary>
    /// GemProtocol callback 시점에 확정한 연결 세대와 순서를 보존한다.
    /// Main lifecycle lock을 얻지 못해도 이 값은 먼저 버퍼에 기록된다.
    /// </summary>
    internal sealed class TataSecsGemRecoverySignal : EventArgs
    {
        public TataSecsGemRecoverySignalKind Kind { get; private set; }
        public long Version { get; private set; }
        public long ConnectionGeneration { get; private set; }
        public bool Connected { get; private set; }
        public bool RestartAfterDisconnect { get; private set; }
        public bool UsableSessionConfirmed { get; private set; }

        internal TataSecsGemRecoverySignal(
            TataSecsGemRecoverySignalKind kind,
            long version,
            long connectionGeneration,
            bool connected,
            bool restartAfterDisconnect,
            bool usableSessionConfirmed)
        {
            Kind = kind;
            Version = version;
            ConnectionGeneration = connectionGeneration;
            Connected = connected;
            RestartAfterDisconnect = restartAfterDisconnect;
            UsableSessionConfirmed = usableSessionConfirmed;
        }
    }

    internal enum TataSecsGemAutomaticStopClaimResult
    {
        Acquired,
        CurrentSessionUsable,
        AlreadyClaimed,
    }

    internal sealed class TataSecsGemAutomaticStopClaim
    {
        internal TataSecsGemAutomaticStopClaimResult Result { get; private set; }
        internal long Version { get; private set; }

        internal TataSecsGemAutomaticStopClaim(
            TataSecsGemAutomaticStopClaimResult result,
            long version)
        {
            Result = result;
            Version = version;
        }
    }

    internal sealed class TataSecsGemRecoverySignalTracker
    {
        private readonly object _sync = new object();
        private long _version;
        private long _connectionGeneration;
        private long _usableConnectionGeneration = -1;
        private long _automaticStopClaimVersion;
        private bool _connected;
        private bool _automaticStopClaimed;

        internal TataSecsGemRecoverySignal RecordConnection(
            bool connected,
            bool restartAfterDisconnect)
        {
            lock (_sync)
            {
                UpdateConnectionNoLock(connected);
                return CreateNoLock(
                    TataSecsGemRecoverySignalKind.Connection,
                    connected,
                    restartAfterDisconnect,
                    false);
            }
        }

        internal TataSecsGemRecoverySignal RecordUsableSession(bool nativeConnected)
        {
            lock (_sync)
            {
                if (nativeConnected && !_connected)
                    UpdateConnectionNoLock(true);

                var usable = nativeConnected && _connected;
                if (usable)
                    _usableConnectionGeneration = _connectionGeneration;
                return CreateNoLock(
                    TataSecsGemRecoverySignalKind.UsableSession,
                    nativeConnected && _connected,
                    false,
                    usable);
            }
        }

        internal TataSecsGemRecoverySignal CaptureConnection(bool nativeConnected)
        {
            lock (_sync)
            {
                UpdateConnectionNoLock(nativeConnected);
                return CreateNoLock(
                    TataSecsGemRecoverySignalKind.Connection,
                    nativeConnected,
                    false,
                    false);
            }
        }

        internal long CurrentVersion
        {
            get
            {
                lock (_sync)
                    return _version;
            }
        }

        internal bool IsCurrentUsableSession(TataSecsGemRecoverySignal signal)
        {
            lock (_sync)
            {
                return signal != null &&
                    signal.Kind == TataSecsGemRecoverySignalKind.UsableSession &&
                    signal.UsableSessionConfirmed &&
                    signal.Connected &&
                    _connected &&
                    signal.ConnectionGeneration == _connectionGeneration &&
                    signal.Version <= _version;
            }
        }

        /// <summary>
        /// 현재 세션 usable 확인과 automatic Stop 순서 선점을 tracker lock 하나에서 결정한다.
        /// claim 이후의 S6F12는 더 높은 Version을 받아 성공한 Stop의 Start 경계에서 폐기되고,
        /// Stop 실패 시에는 pending 신호로 남아 정상 세션 복구를 다시 적용할 수 있다.
        /// </summary>
        internal TataSecsGemAutomaticStopClaim TryClaimAutomaticStop()
        {
            lock (_sync)
            {
                if (_connected &&
                    _usableConnectionGeneration == _connectionGeneration)
                {
                    return new TataSecsGemAutomaticStopClaim(
                        TataSecsGemAutomaticStopClaimResult.CurrentSessionUsable,
                        _version);
                }

                if (_automaticStopClaimed)
                {
                    return new TataSecsGemAutomaticStopClaim(
                        TataSecsGemAutomaticStopClaimResult.AlreadyClaimed,
                        _automaticStopClaimVersion);
                }

                _automaticStopClaimed = true;
                _automaticStopClaimVersion = _version;
                return new TataSecsGemAutomaticStopClaim(
                    TataSecsGemAutomaticStopClaimResult.Acquired,
                    _automaticStopClaimVersion);
            }
        }

        internal void ReleaseAutomaticStopClaim(long claimVersion)
        {
            lock (_sync)
            {
                if (!_automaticStopClaimed ||
                    claimVersion != _automaticStopClaimVersion)
                    return;

                _automaticStopClaimed = false;
                _automaticStopClaimVersion = 0;
            }
        }

        internal long CompleteAutomaticStopClaimForStart(long claimVersion)
        {
            lock (_sync)
            {
                var boundaryVersion = _version;
                if (_automaticStopClaimed &&
                    claimVersion == _automaticStopClaimVersion)
                {
                    _automaticStopClaimed = false;
                    _automaticStopClaimVersion = 0;
                }
                return boundaryVersion;
            }
        }

        private void UpdateConnectionNoLock(bool connected)
        {
            if (connected && !_connected)
            {
                _connectionGeneration++;
                _usableConnectionGeneration = -1;
            }
            else if (!connected)
            {
                _usableConnectionGeneration = -1;
            }
            _connected = connected;
        }

        private TataSecsGemRecoverySignal CreateNoLock(
            TataSecsGemRecoverySignalKind kind,
            bool connected,
            bool restartAfterDisconnect,
            bool usableSessionConfirmed)
        {
            _version++;
            return new TataSecsGemRecoverySignal(
                kind,
                _version,
                _connectionGeneration,
                connected,
                restartAfterDisconnect,
                usableSessionConfirmed);
        }
    }

    internal sealed class TataSecsGemRecoverySignalBuffer<T> where T : class
    {
        private readonly object _sync = new object();
        private readonly List<TataSecsGemRecoverySignal> _pending =
            new List<TataSecsGemRecoverySignal>();
        private T _source;
        private long _appliedVersion;

        internal void SetSource(T source)
        {
            lock (_sync)
            {
                _source = source;
                _appliedVersion = 0;
                _pending.Clear();
            }
        }

        internal bool Record(T source, TataSecsGemRecoverySignal signal)
        {
            if (signal == null) throw new ArgumentNullException("signal");

            lock (_sync)
            {
                if (!ReferenceEquals(source, _source) || signal.Version <= _appliedVersion)
                    return false;

                for (var i = 0; i < _pending.Count; i++)
                {
                    if (_pending[i].Version == signal.Version)
                        return false;
                }
                _pending.Add(signal);
                return true;
            }
        }

        internal IList<TataSecsGemRecoverySignal> TakePending(T source)
        {
            lock (_sync)
            {
                if (!ReferenceEquals(source, _source) || _pending.Count == 0)
                    return new TataSecsGemRecoverySignal[0];

                _pending.Sort(delegate(TataSecsGemRecoverySignal left, TataSecsGemRecoverySignal right)
                {
                    return left.Version.CompareTo(right.Version);
                });

                var result = new List<TataSecsGemRecoverySignal>();
                var retained = new List<TataSecsGemRecoverySignal>();
                var nextVersion = _appliedVersion + 1;
                foreach (var signal in _pending)
                {
                    if (signal.Version <= _appliedVersion)
                        continue;

                    if (signal.Version == nextVersion)
                    {
                        result.Add(signal);
                        _appliedVersion = signal.Version;
                        nextVersion++;
                    }
                    else
                    {
                        // 앞선 callback handler가 Record 전에 선점된 경우에는 gap 뒤의
                        // 신호를 먼저 적용하지 않고 다음 drain까지 보존한다.
                        retained.Add(signal);
                    }
                }
                _pending.Clear();
                _pending.AddRange(retained);
                return result;
            }
        }

        internal void DiscardThrough(T source, long version)
        {
            lock (_sync)
            {
                if (!ReferenceEquals(source, _source))
                    return;

                if (version > _appliedVersion)
                    _appliedVersion = version;
                _pending.RemoveAll(delegate(TataSecsGemRecoverySignal signal)
                {
                    return signal.Version <= _appliedVersion;
                });
            }
        }

        internal IList<TataSecsGemRecoverySignal> GetPendingSnapshot(T source)
        {
            lock (_sync)
            {
                if (!ReferenceEquals(source, _source))
                    return new TataSecsGemRecoverySignal[0];

                return new List<TataSecsGemRecoverySignal>(_pending);
            }
        }

        internal void Discard()
        {
            lock (_sync)
            {
                _source = null;
                _appliedVersion = 0;
                _pending.Clear();
            }
        }
    }

    internal sealed class TataSecsGemRecoverySignalReplayState
    {
        private long _connectionGeneration;
        private bool _connected;

        internal void Reset()
        {
            _connectionGeneration = 0;
            _connected = false;
        }

        internal void Apply(
            TataPassiveListenerRecovery recovery,
            TataSecsGemRecoverySignal signal)
        {
            if (recovery == null) throw new ArgumentNullException("recovery");
            if (signal == null) throw new ArgumentNullException("signal");

            if (signal.Kind == TataSecsGemRecoverySignalKind.Connection)
            {
                _connectionGeneration = signal.ConnectionGeneration;
                _connected = signal.Connected;
                recovery.OnConnectedChanged(
                    signal.Connected,
                    signal.RestartAfterDisconnect);
                return;
            }

            if (!signal.UsableSessionConfirmed || !signal.Connected)
                return;

            // Native Connected 값은 true인데 ConnectedChanged handler가 아직 실행되지 않은
            // 순서에서도 S6F12 자체가 현재 세션의 연결/왕복을 증명한다. 이 경우 동일 세대의
            // 지연 true callback을 기다리며 usable 증거를 버리지 않는다.
            if (signal.ConnectionGeneration > _connectionGeneration)
            {
                _connectionGeneration = signal.ConnectionGeneration;
                _connected = true;
                recovery.OnConnectedChanged(true, false);
            }

            if (_connected && signal.ConnectionGeneration == _connectionGeneration)
                recovery.OnUsableSessionConfirmed();
        }
    }

    internal static class TataSecsGemAutomaticRestartGuard
    {
        internal static bool TryCancelForCurrentUsableSession(
            TataPassiveListenerRecovery recovery,
            IEnumerable<TataSecsGemRecoverySignal> pendingSignals,
            Func<TataSecsGemRecoverySignal, bool> isCurrentUsableSession)
        {
            if (recovery == null) throw new ArgumentNullException("recovery");
            if (pendingSignals == null) throw new ArgumentNullException("pendingSignals");
            if (isCurrentUsableSession == null)
                throw new ArgumentNullException("isCurrentUsableSession");

            foreach (var signal in pendingSignals)
            {
                if (!isCurrentUsableSession(signal))
                    continue;

                recovery.OnUsableSessionConfirmed();
                return !recovery.IsRestartInFlight;
            }
            return false;
        }
    }

    internal static class TataSecsGemAutomaticStopFence
    {
        internal static bool TryStop(
            Func<TataSecsGemAutomaticStopClaim> tryClaim,
            Action onCurrentSessionUsable,
            Func<bool> isRestartReserved,
            Func<bool> tryStop,
            Action<TataSecsGemAutomaticStopClaim> releaseClaim,
            out TataSecsGemAutomaticStopClaim successfulStopClaim)
        {
            if (tryClaim == null) throw new ArgumentNullException("tryClaim");
            if (onCurrentSessionUsable == null)
                throw new ArgumentNullException("onCurrentSessionUsable");
            if (isRestartReserved == null)
                throw new ArgumentNullException("isRestartReserved");
            if (tryStop == null) throw new ArgumentNullException("tryStop");
            if (releaseClaim == null) throw new ArgumentNullException("releaseClaim");

            successfulStopClaim = null;

            var claim = tryClaim();
            if (claim == null)
                return false;
            if (claim.Result == TataSecsGemAutomaticStopClaimResult.CurrentSessionUsable)
            {
                onCurrentSessionUsable();
                return false;
            }
            if (claim.Result != TataSecsGemAutomaticStopClaimResult.Acquired)
                return false;

            try
            {
                if (!isRestartReserved())
                    return false;
                if (!tryStop())
                    return false;

                // Stop이 성공하면 Start 경계가 old-session 신호를 폐기할 때까지 claim을
                // 유지한다. 실패 경로만 여기서 즉시 해제한다.
                successfulStopClaim = claim;
                claim = null;
                return true;
            }
            finally
            {
                if (claim != null)
                    releaseClaim(claim);
            }
        }
    }

    /// <summary>
    /// native Start 실패 뒤 옵션 인스턴스를 유지한 채 다음 내부 재시도 시각을 관리한다.
    /// </summary>
    internal sealed class TataSecsGemStartupRetry
    {
        private static readonly TimeSpan DefaultRetryCooldown = TimeSpan.FromSeconds(5);

        private readonly object _sync = new object();
        private readonly Func<DateTime> _utcNow;
        private readonly TimeSpan _retryCooldown;

        private bool _scheduled;
        private DateTime _nextAttemptAtUtc;

        public TataSecsGemStartupRetry()
            : this(delegate { return DateTime.UtcNow; }, DefaultRetryCooldown)
        {
        }

        internal TataSecsGemStartupRetry(Func<DateTime> utcNow, TimeSpan retryCooldown)
        {
            if (utcNow == null) throw new ArgumentNullException("utcNow");
            if (retryCooldown < TimeSpan.FromSeconds(5))
                throw new ArgumentOutOfRangeException("retryCooldown");

            _utcNow = utcNow;
            _retryCooldown = retryCooldown;
        }

        internal bool IsScheduled
        {
            get
            {
                lock (_sync)
                    return _scheduled;
            }
        }

        public void Schedule()
        {
            lock (_sync)
            {
                _scheduled = true;
                _nextAttemptAtUtc = _utcNow() + _retryCooldown;
            }
        }

        public void Clear()
        {
            lock (_sync)
            {
                _scheduled = false;
                _nextAttemptAtUtc = DateTime.MinValue;
            }
        }

        public bool TryConsumeDueAttempt()
        {
            lock (_sync)
            {
                if (!_scheduled || _utcNow() < _nextAttemptAtUtc)
                    return false;

                // 실제 시도 중에는 pending을 먼저 내리고, 실패한 시도만 새 cooldown을 예약한다.
                _scheduled = false;
                _nextAttemptAtUtc = DateTime.MinValue;
                return true;
            }
        }
    }

    /// <summary>
    /// Start가 성공했을 때 이미 연결된 native callback snapshot을 한 번 replay한다.
    /// </summary>
    internal static class TataSecsGemStartupAttempt
    {
        public static bool Run(Func<bool> start, Action replayAfterStart)
        {
            if (start == null) throw new ArgumentNullException("start");
            if (replayAfterStart == null) throw new ArgumentNullException("replayAfterStart");

            if (!start())
                return false;

            replayAfterStart();
            return true;
        }
    }

    internal static class TataSecsGemRestartExecution
    {
        public static bool Run(
            bool hasProtocol,
            Func<bool> createAndStart,
            Func<bool> stop,
            Func<bool> start)
        {
            if (createAndStart == null) throw new ArgumentNullException("createAndStart");
            if (stop == null) throw new ArgumentNullException("stop");
            if (start == null) throw new ArgumentNullException("start");

            if (!hasProtocol)
                return createAndStart();
            if (!stop())
                return false;
            return start();
        }
    }

    internal sealed class TataSecsGemConnectionObservationSnapshot
    {
        public bool SawConnected { get; set; }
        public bool SawDisconnectAfterConnected { get; set; }
        public bool RestartAfterDisconnect { get; set; }
        public bool Connected { get; set; }
        public bool UsableSessionConfirmed { get; set; }
    }

    /// <summary>
    /// native Start 호출 안에서 발생해 UI lifecycle gate가 놓칠 수 있는 연결 전이를 보존한다.
    /// </summary>
    internal sealed class TataSecsGemConnectionObservation
    {
        private readonly object _sync = new object();
        private bool _sawConnected;
        private bool _sawDisconnectAfterConnected;
        private bool _restartAfterDisconnect;
        private bool _currentlyConnected;
        private long _connectionSession;
        private long _usableSession;

        public void Begin()
        {
            lock (_sync)
            {
                _sawConnected = false;
                _sawDisconnectAfterConnected = false;
                _restartAfterDisconnect = false;
                _currentlyConnected = false;
                _connectionSession = 0;
                _usableSession = -1;
            }
        }

        public void Observe(bool connected, bool restartAfterDisconnect)
        {
            lock (_sync)
            {
                if (connected)
                {
                    _sawConnected = true;
                    if (!_currentlyConnected)
                    {
                        _connectionSession++;
                        _usableSession = -1;
                    }
                    _currentlyConnected = true;
                    return;
                }

                if (!_sawConnected)
                    return;

                _currentlyConnected = false;
                _usableSession = -1;
                _sawDisconnectAfterConnected = true;
                _restartAfterDisconnect =
                    _restartAfterDisconnect || restartAfterDisconnect;
            }
        }

        public void ObserveUsableSession(bool connected)
        {
            lock (_sync)
            {
                // S6F12는 현재 연결 세션에서 관측된 경우에만 유효하다.
                // 이미 단절된 이전 세션의 지연 callback은 다음 세션의 복구 증거가 아니다.
                if (!connected)
                    return;

                if (!_currentlyConnected)
                {
                    _sawConnected = true;
                    _currentlyConnected = true;
                    _connectionSession++;
                }
                _usableSession = _connectionSession;
            }
        }

        public TataSecsGemConnectionObservationSnapshot Capture(bool connected)
        {
            lock (_sync)
            {
                return new TataSecsGemConnectionObservationSnapshot
                {
                    SawConnected = _sawConnected,
                    SawDisconnectAfterConnected = _sawDisconnectAfterConnected,
                    RestartAfterDisconnect = _restartAfterDisconnect,
                    Connected = connected,
                    UsableSessionConfirmed =
                        connected &&
                        _currentlyConnected &&
                        _usableSession == _connectionSession,
                };
            }
        }
    }

    internal static class TataSecsGemConnectionObservationReplay
    {
        public static void Apply(
            TataPassiveListenerRecovery recovery,
            TataSecsGemConnectionObservationSnapshot observation)
        {
            if (recovery == null) throw new ArgumentNullException("recovery");
            if (observation == null) throw new ArgumentNullException("observation");

            if (observation.SawConnected)
            {
                recovery.OnConnectedChanged(true, false);
                if (observation.SawDisconnectAfterConnected)
                {
                    recovery.OnConnectedChanged(
                        false,
                        observation.RestartAfterDisconnect);
                    if (observation.Connected)
                        recovery.OnConnectedChanged(true, false);
                }
            }
            else if (observation.Connected)
            {
                recovery.OnConnectedChanged(true, false);
            }

            if (observation.UsableSessionConfirmed)
                recovery.OnUsableSessionConfirmed();
        }
    }

    /// <summary>
    /// TATA passive HSMS 연결이 끊긴 뒤 EZGem 수신 상태가 복구되지 않은 경우에만
    /// 옵션 수명주기에 한 차례 재시작을 요청한다.
    /// </summary>
    internal sealed class TataPassiveListenerRecovery
    {
        private static readonly TimeSpan DefaultRecoveryDelay = TimeSpan.FromSeconds(3);
        private static readonly TimeSpan DefaultRetryCooldown = TimeSpan.FromSeconds(5);

        private readonly object _sync = new object();
        private readonly Func<DateTime> _utcNow;
        private readonly Func<string, int, bool?> _listenerProbe;
        private readonly TimeSpan _recoveryDelay;
        private readonly TimeSpan _retryCooldown;

        private bool _passiveMode;
        private bool _connectedOnce;
        private bool _waitingForRecovery;
        private bool _restartInFlight;
        private bool _restartAfterDisconnect;
        private int _consecutiveMissingCount;
        private long _generation;
        private string _ipAddress;
        private int _port;
        private DateTime _nextProbeAtUtc;

        public bool IsRestartInFlight
        {
            get
            {
                lock (_sync)
                    return _restartInFlight;
            }
        }

        internal bool IsPending
        {
            get
            {
                lock (_sync)
                    return _waitingForRecovery;
            }
        }

        public TataPassiveListenerRecovery()
            : this(
                delegate { return DateTime.UtcNow; },
                TataPassiveListenerProbe.TryIsListening,
                DefaultRecoveryDelay,
                DefaultRetryCooldown)
        {
        }

        internal TataPassiveListenerRecovery(
            Func<DateTime> utcNow,
            Func<string, int, bool?> listenerProbe,
            TimeSpan recoveryDelay)
            : this(utcNow, listenerProbe, recoveryDelay, DefaultRetryCooldown)
        {
        }

        internal TataPassiveListenerRecovery(
            Func<DateTime> utcNow,
            Func<string, int, bool?> listenerProbe,
            TimeSpan recoveryDelay,
            TimeSpan retryCooldown)
        {
            if (utcNow == null) throw new ArgumentNullException("utcNow");
            if (listenerProbe == null) throw new ArgumentNullException("listenerProbe");
            if (recoveryDelay < TimeSpan.Zero) throw new ArgumentOutOfRangeException("recoveryDelay");
            if (retryCooldown < TimeSpan.FromSeconds(5)) throw new ArgumentOutOfRangeException("retryCooldown");

            _utcNow = utcNow;
            _listenerProbe = listenerProbe;
            _recoveryDelay = recoveryDelay;
            _retryCooldown = retryCooldown;
        }

        public void Configure(bool passiveMode, string ipAddress, int port)
        {
            lock (_sync)
            {
                _passiveMode = passiveMode;
                _ipAddress = ipAddress;
                _port = port;
                ClearSessionState();
            }
        }

        public void Reset()
        {
            lock (_sync)
            {
                _passiveMode = false;
                _ipAddress = null;
                _port = 0;
                ClearSessionState();
            }
        }

        public void OnConnectedChanged(bool connected, bool restartAfterDisconnect)
        {
            lock (_sync)
            {
                if (!_passiveMode)
                    return;

                if (connected)
                {
                    _connectedOnce = true;
                    _generation++;

                    // Online 상태에서 비정상 단절된 세션은 TCP가 잠시 다시 붙어도
                    // 깨진 GEM runtime을 그대로 사용하지 않고 예정된 재시작을 완료한다.
                    if (!_restartAfterDisconnect)
                    {
                        _waitingForRecovery = false;
                        _restartInFlight = false;
                        _consecutiveMissingCount = 0;
                    }
                    return;
                }

                // Start/Stop 과정에서 발생하는 최초 false는 실제 연결 단절이 아니다.
                if (!_connectedOnce || _restartInFlight)
                    return;

                if (_waitingForRecovery)
                {
                    // Connected snapshot이 먼저 clean false를 기록한 뒤 실제 callback의
                    // dirty 판정이 늦게 도착해도 강제 복구 성격을 잃지 않는다.
                    if (restartAfterDisconnect && !_restartAfterDisconnect)
                    {
                        _restartAfterDisconnect = true;
                        _generation++;
                    }
                    return;
                }

                _generation++;
                _waitingForRecovery = true;
                _restartAfterDisconnect = restartAfterDisconnect;
                _consecutiveMissingCount = 0;
                _nextProbeAtUtc = _utcNow() + _recoveryDelay;
            }
        }

        public bool ShouldRestart()
        {
            string ipAddress;
            int port;
            long generation;

            lock (_sync)
            {
                if (!_passiveMode || !_waitingForRecovery || _restartInFlight)
                    return false;
                if (_utcNow() < _nextProbeAtUtc)
                    return false;

                if (_restartAfterDisconnect)
                {
                    _restartInFlight = true;
                    return true;
                }

                ipAddress = _ipAddress;
                port = _port;
                generation = _generation;
            }

            bool? isListening;
            try
            {
                isListening = _listenerProbe(ipAddress, port);
            }
            catch
            {
                isListening = null;
            }

            lock (_sync)
            {
                if (!_passiveMode || !_waitingForRecovery || _restartInFlight ||
                    _generation != generation ||
                    !string.Equals(_ipAddress, ipAddress, StringComparison.Ordinal) ||
                    _port != port)
                    return false;

                // 확인 불가 상태에서는 정상 통신을 끊을 수 있는 재시작을 하지 않는다.
                if (!isListening.HasValue)
                {
                    _consecutiveMissingCount = 0;
                    _nextProbeAtUtc = _utcNow().AddSeconds(1);
                    return false;
                }
                if (isListening.Value)
                {
                    _waitingForRecovery = false;
                    _consecutiveMissingCount = 0;
                    return false;
                }

                _consecutiveMissingCount++;
                if (_consecutiveMissingCount < 2)
                {
                    _nextProbeAtUtc = _utcNow().AddSeconds(1);
                    return false;
                }

                _restartInFlight = true;
                return true;
            }
        }

        /// <summary>
        /// S6F12처럼 현재 Host 세션에서 실제 요청/응답 왕복이 확인되면
        /// dirty reconnect의 예약 재시작을 취소한다.
        /// </summary>
        public void OnUsableSessionConfirmed()
        {
            lock (_sync)
            {
                if (!_passiveMode)
                    return;

                _connectedOnce = true;
                _waitingForRecovery = false;
                _restartInFlight = false;
                _restartAfterDisconnect = false;
                _consecutiveMissingCount = 0;
                _generation++;
                _nextProbeAtUtc = DateTime.MinValue;
            }
        }

        /// <summary>
        /// 실제 Stop/Start가 성공한 경우에만 감시를 끝낸다.
        /// Stop 실패 시에는 다음 tick에서 같은 단절 복구를 다시 시도할 수 있게 유지한다.
        /// </summary>
        public void OnRestartCompleted(bool succeeded)
        {
            lock (_sync)
            {
                if (!_restartInFlight)
                    return;

                if (succeeded)
                {
                    ClearSessionState();
                    return;
                }

                _restartInFlight = false;
                _waitingForRecovery = true;
                _consecutiveMissingCount = 0;
                _nextProbeAtUtc = _utcNow() + _retryCooldown;
            }
        }

        private void ClearSessionState()
        {
            _connectedOnce = false;
            _waitingForRecovery = false;
            _restartInFlight = false;
            _restartAfterDisconnect = false;
            _consecutiveMissingCount = 0;
            _generation++;
            _nextProbeAtUtc = DateTime.MinValue;
        }
    }

    internal static class TataPassiveListenerProbe
    {
        public static bool? TryIsListening(string configuredAddress, int configuredPort)
        {
            IPAddress address;
            if (!IPAddress.TryParse(configuredAddress, out address) ||
                configuredPort <= IPEndPoint.MinPort ||
                configuredPort > IPEndPoint.MaxPort)
                return null;

            IPEndPoint[] listeners;
            try
            {
                listeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners();
            }
            catch
            {
                return null;
            }

            foreach (var listener in listeners)
            {
                if (listener.Port != configuredPort)
                    continue;
                if (listener.Address.Equals(address) ||
                    listener.Address.Equals(IPAddress.Any) ||
                    listener.Address.Equals(IPAddress.IPv6Any))
                    return true;
            }

            return false;
        }
    }
}
