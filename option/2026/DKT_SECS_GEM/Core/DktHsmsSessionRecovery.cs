using System;
using System.Net;
using System.Net.NetworkInformation;

namespace DktSecsGem.Core
{
    /// <summary>
    /// DKT HSMS의 비정상 단절 후 세션 검증 실패 또는 Passive 수신 포트 미복구가
    /// 확인된 경우에만 재시작을 요청하고, 실패한 재시작은 제한적으로 재시도한다.
    /// </summary>
    internal sealed class DktHsmsSessionRecovery
    {
        private static readonly TimeSpan DefaultRecoveryDelay = TimeSpan.FromSeconds(3);
        private static readonly TimeSpan MinimumRestartRetryCooldown = TimeSpan.FromSeconds(5);

        private readonly object _sync = new object();
        private readonly Func<DateTime> _utcNow;
        private readonly Func<string, int, bool?> _listenerProbe;
        private readonly TimeSpan _recoveryDelay;
        private TimeSpan _activeVerificationDelay;

        private bool _configured;
        private bool _passiveMode;
        private bool _retryLifecycle;
        private bool _connected;
        private bool _connectedOnce;
        private bool _waitingForListener;
        private bool _restartRequested;
        private bool _requiresSessionVerification;
        private bool _sessionVerified;
        private bool _expectedOffline;
        private int _consecutiveMissingCount;
        private long _generation;
        private long _lastExpectedOfflineGeneration = -1;
        private string _ipAddress;
        private int _port;
        private DateTime _disconnectedAtUtc;
        private DateTime _nextProbeAtUtc;

        public DktHsmsSessionRecovery()
            : this(
                delegate { return DateTime.UtcNow; },
                DktPassiveListenerProbe.TryIsListening,
                DefaultRecoveryDelay)
        {
        }

        internal DktHsmsSessionRecovery(
            Func<DateTime> utcNow,
            Func<string, int, bool?> listenerProbe,
            TimeSpan recoveryDelay)
        {
            if (utcNow == null) throw new ArgumentNullException("utcNow");
            if (listenerProbe == null) throw new ArgumentNullException("listenerProbe");
            if (recoveryDelay < TimeSpan.Zero) throw new ArgumentOutOfRangeException("recoveryDelay");

            _utcNow = utcNow;
            _listenerProbe = listenerProbe;
            _recoveryDelay = recoveryDelay;
        }

        internal bool HasPendingRestartRequest
        {
            get
            {
                lock (_sync)
                    return _configured && _restartRequested;
            }
        }

        internal long CaptureIncidentGeneration()
        {
            lock (_sync)
                return _generation;
        }

        public void Configure(DktSecsGem.Contract.DktHsmsSettings settings)
        {
            if (settings == null) throw new ArgumentNullException("settings");

            lock (_sync)
            {
                _configured = true;
                _passiveMode = settings.PassiveMode;
                _activeVerificationDelay = TimeSpan.FromSeconds(Math.Max(0, settings.T3) + 1d);
                if (_activeVerificationDelay < _recoveryDelay)
                    _activeVerificationDelay = _recoveryDelay;
                _ipAddress = settings.IpAddress;
                _port = settings.Port;
                ClearSessionState();
            }
        }

        public void Reset()
        {
            lock (_sync)
            {
                _configured = false;
                _passiveMode = false;
                _ipAddress = null;
                _port = 0;
                ClearSessionState();
            }
        }

        public void OnConnectedChanged(bool connected, bool requiresSessionVerification)
        {
            lock (_sync)
            {
                if (!_configured)
                    return;

                if (connected)
                {
                    if (!_connected)
                    {
                        _connected = true;
                        _sessionVerified = false;
                        _generation++;
                        // Active의 T5 재접속 대기 시간은 세션 검증 시간에 포함하지 않는다.
                        if (!_passiveMode && _requiresSessionVerification && !_retryLifecycle)
                            _nextProbeAtUtc = _utcNow() + _activeVerificationDelay;
                    }
                    _expectedOffline = false;
                    _connectedOnce = true;
                    if (!_requiresSessionVerification)
                    {
                        _waitingForListener = false;
                        _restartRequested = false;
                        _consecutiveMissingCount = 0;
                    }
                    return;
                }

                // 시작 직후의 최초 disconnected 이벤트는 실제 연결 단절이 아니다.
                // 같은 연결의 중복 false callback도 새 incident로 만들지 않는다.
                if (!_connectedOnce || !_connected)
                    return;

                _connected = false;
                _sessionVerified = false;
                _generation++;

                // An explicit Offline transition owns this disconnect. It must not inherit
                // an earlier dirty-session request and later bring the option back Online.
                if (_expectedOffline)
                {
                    _expectedOffline = false;
                    _waitingForListener = false;
                    _restartRequested = false;
                    _requiresSessionVerification = false;
                    _consecutiveMissingCount = 0;
                    return;
                }

                // 이미 재시작이 claim된 뒤 발생한 새 단절은 claim을 유지하되,
                // 앞선 CEID 1001 검증 토큰만 무효화한다.
                if (_restartRequested)
                {
                    _requiresSessionVerification =
                        _requiresSessionVerification || requiresSessionVerification;
                    return;
                }

                var nextProbeAtUtc = _utcNow() + _recoveryDelay;
                if (_waitingForListener && _nextProbeAtUtc > nextProbeAtUtc)
                    nextProbeAtUtc = _nextProbeAtUtc;
                _waitingForListener = true;
                _requiresSessionVerification =
                    _requiresSessionVerification || requiresSessionVerification;
                _consecutiveMissingCount = 0;
                _disconnectedAtUtc = _utcNow();
                _nextProbeAtUtc = nextProbeAtUtc;
            }
        }

        public void OnExpectedOffline()
        {
            lock (_sync)
            {
                if (!_configured)
                    return;

                _generation++;
                _lastExpectedOfflineGeneration = _generation;
                _waitingForListener = false;
                _restartRequested = false;
                _requiresSessionVerification = false;
                _sessionVerified = false;
                _expectedOffline = true;
                _retryLifecycle = false;
                _consecutiveMissingCount = 0;
            }
        }

        public bool TryVerifySession(long incidentGeneration)
        {
            lock (_sync)
            {
                if (!_configured || !_connected || _generation != incidentGeneration)
                    return false;

                _waitingForListener = false;
                _restartRequested = false;
                _requiresSessionVerification = false;
                _sessionVerified = true;
                _expectedOffline = false;
                _retryLifecycle = false;
                _consecutiveMissingCount = 0;
                _generation++;
                return true;
            }
        }

        public bool TryOnRestartFailed(long observedGeneration)
        {
            lock (_sync)
            {
                // A verified session established after the failure result was observed wins.
                // Do not let a stale completion arm another restart over that session.
                if (_generation != observedGeneration &&
                    ((_connected && _sessionVerified) || _lastExpectedOfflineGeneration > observedGeneration))
                    return false;

                _generation++;
                _restartRequested = false;
                _consecutiveMissingCount = 0;
                _expectedOffline = false;

                if (!_configured)
                {
                    _waitingForListener = false;
                    _requiresSessionVerification = false;
                    _sessionVerified = false;
                    return false;
                }

                // Stop 또는 Start 실패 시 현재 DKT 옵션만 제한적으로 재시도한다.
                _connectedOnce = true;
                _waitingForListener = true;
                _retryLifecycle = true;
                _requiresSessionVerification = true;
                _sessionVerified = false;
                _disconnectedAtUtc = _utcNow();
                _nextProbeAtUtc = _disconnectedAtUtc + MinimumRestartRetryCooldown;
                return true;
            }
        }

        public void ReconcileRetainedProtocol(bool connected, bool verifiedOnlineLocalSession)
        {
            lock (_sync)
            {
                if (!_configured)
                    return;

                _generation++;
                _connected = connected;
                _connectedOnce = true;
                _restartRequested = false;
                _consecutiveMissingCount = 0;
                _expectedOffline = false;

                if (connected && verifiedOnlineLocalSession)
                {
                    _waitingForListener = false;
                    _requiresSessionVerification = false;
                    _sessionVerified = true;
                    _retryLifecycle = false;
                    return;
                }

                // Stop/Dispose failed and the instance remains owned by DKT. Preserve its
                // observed connection state, but retry the lifecycle operation unless the
                // retained session proves usable with its current CEID 1001 completion.
                _waitingForListener = true;
                _requiresSessionVerification = true;
                _retryLifecycle = true;
                _sessionVerified = false;
                _disconnectedAtUtc = _utcNow();
                _nextProbeAtUtc = _disconnectedAtUtc + MinimumRestartRetryCooldown;
            }
        }

        public bool ShouldRestart(bool nativeCompletionPending = false)
        {
            string ipAddress;
            int port;
            long generation;

            lock (_sync)
            {
                if (!_configured || !_waitingForListener || _restartRequested)
                    return false;
                if (_utcNow() < _nextProbeAtUtc)
                    return false;

                if (_requiresSessionVerification)
                {
                    // 실제 CEID 송신 이후의 T3는 native 완료 타이머가 관리한다.
                    if (!_passiveMode && !_retryLifecycle && nativeCompletionPending)
                        return false;
                    // 호스트가 꺼져 있으면 native T5에 맡긴다. 재접속 후 미검증 세션과
                    // 실패한 Stop/Start의 재시도만 DKT 소유자가 복구한다.
                    if (!_passiveMode && !_connected && !_retryLifecycle)
                        return false;
                    _waitingForListener = false;
                    _restartRequested = true;
                    return true;
                }

                // Active의 설정 주소는 호스트 주소이므로 로컬 수신 포트를 검사하지 않는다.
                if (!_passiveMode)
                    return false;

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
                // 상태를 확인할 수 없을 때는 정상 통신을 끊을 수 있는 재시작을 하지 않는다.
                lock (_sync)
                {
                    if (_configured && _passiveMode && _waitingForListener && !_restartRequested &&
                        _generation == generation &&
                        string.Equals(_ipAddress, ipAddress, StringComparison.Ordinal) && _port == port)
                    {
                        _consecutiveMissingCount = 0;
                        _nextProbeAtUtc = _utcNow().AddSeconds(1);
                    }
                }
                return false;
            }

            lock (_sync)
            {
                if (!_configured || !_passiveMode || !_waitingForListener || _restartRequested ||
                    _generation != generation ||
                    !string.Equals(_ipAddress, ipAddress, StringComparison.Ordinal) || _port != port)
                    return false;

                if (!isListening.HasValue)
                {
                    _consecutiveMissingCount = 0;
                    _nextProbeAtUtc = _utcNow().AddSeconds(1);
                    return false;
                }
                if (isListening.Value)
                {
                    _waitingForListener = false;
                    _consecutiveMissingCount = 0;
                    return false;
                }

                _consecutiveMissingCount++;
                if (_consecutiveMissingCount < 2)
                {
                    _nextProbeAtUtc = _utcNow().AddSeconds(1);
                    return false;
                }

                _waitingForListener = false;
                _restartRequested = true;
                return true;
            }
        }

        private void ClearSessionState()
        {
            _retryLifecycle = false;
            _lastExpectedOfflineGeneration = -1;
            _connected = false;
            _connectedOnce = false;
            _waitingForListener = false;
            _restartRequested = false;
            _requiresSessionVerification = false;
            _sessionVerified = false;
            _expectedOffline = false;
            _consecutiveMissingCount = 0;
            _generation++;
            _disconnectedAtUtc = DateTime.MinValue;
            _nextProbeAtUtc = DateTime.MinValue;
        }
    }

    internal static class DktProtocolConnectionCallbackGate
    {
        public static bool ShouldTrack(
            object callbackProtocol,
            object currentProtocol,
            object protocolStoppingForRestart,
            bool shutdownRequested,
            bool connected)
        {
            return !shutdownRequested &&
                callbackProtocol != null &&
                ReferenceEquals(callbackProtocol, currentProtocol) &&
                (connected || !ReferenceEquals(callbackProtocol, protocolStoppingForRestart));
        }

        public static bool RequiresSessionVerification(
            bool protocolRequiresSessionVerification,
            bool restartInProgress,
            object protocolStoppingForRestart)
        {
            return protocolRequiresSessionVerification ||
                (restartInProgress && protocolStoppingForRestart == null);
        }
    }

    internal static class DktPassiveListenerProbe
    {
        public static bool? TryIsListening(string configuredAddress, int configuredPort)
        {
            IPAddress address;
            if (!IPAddress.TryParse(configuredAddress, out address) || configuredPort <= 0)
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
