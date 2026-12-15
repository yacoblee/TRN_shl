using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace TsmStandardSecsGem
{
    internal enum TsmStandardListenerProbeState
    {
        Unknown,
        Listening,
        NotListening,
    }

    /// <summary>
    /// TSM Standard 옵션의 Passive HSMS 재접속 복구 판단만 담당한다.
    /// 공통 GEM 라이브러리의 수명주기는 변경하지 않는다.
    /// </summary>
    internal sealed class TsmStandardPassiveReconnectRecovery
    {
        internal static readonly TimeSpan RecoveryGracePeriod = TimeSpan.FromSeconds(3);
        internal static readonly TimeSpan ListenerProbeInterval = TimeSpan.FromSeconds(1);
        internal static readonly TimeSpan RestartFailureCooldown = TimeSpan.FromSeconds(5);
        internal const int RequiredMissingListenerChecks = 2;

        private readonly object _sync = new object();

        private bool _monitoring;
        private bool _connectedOnce;
        private bool _pending;
        private bool _onlineDisconnect;
        private bool _restartInProgress;
        private DateTime _disconnectedAtUtc;
        private DateTime _lastProbeAtUtc;
        private DateTime _restartNotBeforeUtc;
        private int _missingListenerChecks;

        internal bool IsPending
        {
            get
            {
                lock (_sync)
                    return _pending;
            }
        }

        internal bool IsOnlineDisconnectPending
        {
            get
            {
                lock (_sync)
                    return _pending && _onlineDisconnect;
            }
        }

        internal bool IsRestartInProgress
        {
            get
            {
                lock (_sync)
                    return _monitoring && _pending && _restartInProgress;
            }
        }

        internal bool RequiresListenerProbe
        {
            get
            {
                lock (_sync)
                    return _monitoring && _pending && !_onlineDisconnect && !_restartInProgress;
            }
        }

        internal void StartMonitoring(bool passiveMode)
        {
            lock (_sync)
            {
                _monitoring = passiveMode;
                _connectedOnce = false;
                ClearIncidentNoLock();
            }
        }

        internal void StopMonitoring()
        {
            lock (_sync)
            {
                _monitoring = false;
                _connectedOnce = false;
                ClearIncidentNoLock();
            }
        }

        internal void OnConnectedChanged(bool connected, bool wasOnline, DateTime utcNow)
        {
            lock (_sync)
            {
                if (!_monitoring)
                    return;

                if (connected)
                {
                    _connectedOnce = true;
                    // 정상 Offline 단절은 실제 재접속이 확인되면 복구 대상이 아니다.
                    // Online 중 강제 단절은 재접속 callback이 먼저 와도 기존 native
                    // listener 상태를 확정할 수 없으므로 한 번 재시작할 때까지 유지한다.
                    if (!_onlineDisconnect)
                        ClearIncidentNoLock();
                    return;
                }

                // Native Start/Stop 과정이나 Host가 한 번도 연결되지 않은 대기 상태의
                // false callback은 실제 세션 단절이 아니다.
                if (!_connectedOnce)
                    return;

                if (!_pending)
                {
                    _pending = true;
                    _onlineDisconnect = wasOnline;
                    _disconnectedAtUtc = utcNow;
                    _lastProbeAtUtc = DateTime.MinValue;
                    _restartNotBeforeUtc = DateTime.MinValue;
                    _missingListenerChecks = 0;
                    return;
                }

                // 같은 단절 구간에서 Online 단절이 확인되면 더 강한 복구 조건으로 승격한다.
                if (wasOnline)
                    _onlineDisconnect = true;
            }
        }

        /// <summary>
        /// Native Start가 성공했지만 lifecycle 구간이 끝난 시점에 TCP가 끊겨 있으면
        /// listener 상태를 다시 확인할 clean incident를 만든다. Start 내부에서 발생한
        /// connected=true/false callback이 lifecycle 보호 때문에 무시된 경우도 이 경로로 복구한다.
        /// </summary>
        internal void SeedListenerHealthIncidentAfterSuccessfulStart(DateTime utcNow)
        {
            lock (_sync)
            {
                if (!_monitoring)
                    return;

                _connectedOnce = false;
                _pending = true;
                _onlineDisconnect = false;
                _restartInProgress = false;
                _disconnectedAtUtc = utcNow;
                _lastProbeAtUtc = DateTime.MinValue;
                _restartNotBeforeUtc = DateTime.MinValue;
                _missingListenerChecks = 0;
            }
        }

        internal bool TryBeginRestart(DateTime utcNow, TsmStandardListenerProbeState listenerState)
        {
            lock (_sync)
            {
                if (!_monitoring || !_pending || _restartInProgress)
                    return false;

                if (utcNow - _disconnectedAtUtc < RecoveryGracePeriod)
                    return false;

                if (_restartNotBeforeUtc != DateTime.MinValue && utcNow < _restartNotBeforeUtc)
                    return false;

                if (_onlineDisconnect)
                {
                    _restartInProgress = true;
                    return true;
                }

                if (_lastProbeAtUtc != DateTime.MinValue &&
                    utcNow - _lastProbeAtUtc < ListenerProbeInterval)
                {
                    return false;
                }

                _lastProbeAtUtc = utcNow;

                if (listenerState == TsmStandardListenerProbeState.Unknown)
                {
                    // 확인할 수 없는 상태를 리스너 부재로 간주하지 않는다.
                    _missingListenerChecks = 0;
                    return false;
                }

                if (listenerState == TsmStandardListenerProbeState.Listening)
                {
                    ClearIncidentNoLock();
                    return false;
                }

                _missingListenerChecks++;
                if (_missingListenerChecks < RequiredMissingListenerChecks)
                    return false;

                _restartInProgress = true;
                return true;
            }
        }

        /// <summary>
        /// S6F12 수신은 Host가 직전 S6F11에 응답할 수 있는 실사용 세션임을 증명한다.
        /// 실제 Stop이 시작되기 전이면 Online dirty 복구 예약도 안전하게 취소한다.
        /// </summary>
        internal bool CancelDirtyRestartForUsableSession()
        {
            lock (_sync)
            {
                if (!_monitoring || !_pending || !_onlineDisconnect)
                    return false;

                ClearIncidentNoLock();
                return true;
            }
        }

        internal void CompleteRestart(bool succeeded, DateTime utcNow)
        {
            lock (_sync)
            {
                if (!_restartInProgress)
                    return;

                _restartInProgress = false;
                if (succeeded)
                {
                    ClearIncidentNoLock();
                    _connectedOnce = false;
                    return;
                }

                // Stop 또는 Start가 실패하면 감시를 유지한다. 정상 Offline 단절은
                // 다시 두 번 확인하고, Online 단절은 다음 tick에서 재시도할 수 있다.
                _lastProbeAtUtc = utcNow;
                _restartNotBeforeUtc = utcNow + RestartFailureCooldown;
                _missingListenerChecks = 0;
            }
        }

        private void ClearIncidentNoLock()
        {
            _pending = false;
            _onlineDisconnect = false;
            _restartInProgress = false;
            _disconnectedAtUtc = DateTime.MinValue;
            _lastProbeAtUtc = DateTime.MinValue;
            _restartNotBeforeUtc = DateTime.MinValue;
            _missingListenerChecks = 0;
        }
    }

    internal static class TsmStandardSecsGemRestartPolicy
    {
        internal static bool TryRestart(Func<bool> tryStop, Func<bool> tryStart)
        {
            return TryRestart(
                delegate { return true; },
                tryStop,
                tryStart);
        }

        internal static bool TryRestart(
            Func<bool> reconcileAndConfirmRestart,
            Func<bool> tryStop,
            Func<bool> tryStart)
        {
            if (reconcileAndConfirmRestart == null)
                throw new ArgumentNullException("reconcileAndConfirmRestart");
            if (tryStop == null) throw new ArgumentNullException("tryStop");
            if (tryStart == null) throw new ArgumentNullException("tryStart");

            // lifecycle lock을 선점한 뒤 Stop 직전에 한 번 더 정상 복구 신호를
            // 반영한다. 예약이 이미 취소됐다면 native Stop/Start를 호출하지 않는다.
            if (!reconcileAndConfirmRestart())
                return false;

            if (!tryStop())
                return false;

            return tryStart();
        }

        internal static bool RequiresStartupRetryAfterManualFailure(
            bool automaticRecovery,
            bool stopSucceeded,
            bool restartSucceeded)
        {
            return !automaticRecovery && stopSucceeded && !restartSucceeded;
        }
    }

    internal static class TsmStandardAutomaticRestartBoundary
    {
        internal static bool ReconcileAndTryClaim(
            Action replayPending,
            Func<TsmStandardConnectionSignalEventArgs> captureLatestObservation,
            Action<TsmStandardConnectionSignalEventArgs> replayLatestObservation,
            Func<long> getCurrentProtocolOrder,
            Func<bool> isRestartInProgress,
            Func<long, bool> tryClaim)
        {
            if (replayPending == null) throw new ArgumentNullException("replayPending");
            if (captureLatestObservation == null)
                throw new ArgumentNullException("captureLatestObservation");
            if (replayLatestObservation == null)
                throw new ArgumentNullException("replayLatestObservation");
            if (getCurrentProtocolOrder == null)
                throw new ArgumentNullException("getCurrentProtocolOrder");
            if (isRestartInProgress == null)
                throw new ArgumentNullException("isRestartInProgress");
            if (tryClaim == null) throw new ArgumentNullException("tryClaim");

            while (true)
            {
                replayPending();

                var observation = captureLatestObservation();
                if (observation != null)
                    replayLatestObservation(observation);

                var observedOrder = observation != null
                    ? observation.ProtocolOrder
                    : getCurrentProtocolOrder();
                var shouldRestart = isRestartInProgress();

                // snapshot 이후 callback이 하나라도 tracker에 들어오면 claim이 실패한다.
                // 새 누적 snapshot을 다시 적용한 뒤에만 Stop 경계를 확정한다.
                if (!tryClaim(observedOrder))
                    continue;

                return shouldRestart;
            }
        }
    }

    internal static class TsmStandardSecsGemStartupPolicy
    {
        /// <summary>
        /// 최초 native Start에 실패한 옵션 소유권을 먼저 비운 뒤 정리한다.
        /// Dispose가 실패해도 다음 초기화가 새 인스턴스를 만들 수 있도록 소유권은 null로 유지한다.
        /// </summary>
        internal static void ReleaseFailedStart<T>(
            ref T ownedInstance,
            T failedInstance,
            Action<T> dispose,
            Action<Exception> onDisposeError)
            where T : class
        {
            if (dispose == null) throw new ArgumentNullException("dispose");

            if (ReferenceEquals(ownedInstance, failedInstance))
                ownedInstance = null;

            if (failedInstance == null)
                return;

            try
            {
                dispose(failedInstance);
            }
            catch (Exception ex)
            {
                if (onDisposeError != null)
                    onDisposeError(ex);
            }
        }
    }

    internal sealed class TsmStandardSecsGemStartupRetry
    {
        internal static readonly TimeSpan RetryCooldown = TimeSpan.FromSeconds(5);

        private readonly object _sync = new object();
        private bool _pending;
        private DateTime _notBeforeUtc;

        internal bool IsPending
        {
            get
            {
                lock (_sync)
                    return _pending;
            }
        }

        internal void Schedule(DateTime utcNow)
        {
            lock (_sync)
            {
                _pending = true;
                _notBeforeUtc = utcNow + RetryCooldown;
            }
        }

        internal bool TryClaim(DateTime utcNow)
        {
            lock (_sync)
            {
                if (!_pending || utcNow < _notBeforeUtc)
                    return false;

                _pending = false;
                _notBeforeUtc = DateTime.MinValue;
                return true;
            }
        }

        internal void Cancel()
        {
            lock (_sync)
            {
                _pending = false;
                _notBeforeUtc = DateTime.MinValue;
            }
        }
    }

    internal sealed class TsmStandardConnectionSignalEventArgs : EventArgs
    {
        internal bool Connected { get; set; }
        internal bool RestartAfterDisconnect { get; set; }
        internal bool ConnectedObservedSinceStart { get; set; }
        internal bool DirtyDisconnectObservedSinceStart { get; set; }
        internal bool CurrentSessionUsable { get; set; }
        internal long SessionGeneration { get; set; }
        internal long ProtocolOrder { get; set; }
        internal DateTime OccurredAtUtc { get; set; }
    }

    internal sealed class TsmStandardUsableSessionEventArgs : EventArgs
    {
        internal bool IsValid { get; set; }
        internal bool Connected { get; set; }
        internal bool ConnectedObservedSinceStart { get; set; }
        internal bool DirtyDisconnectObservedSinceStart { get; set; }
        internal bool CurrentSessionUsable { get; set; }
        internal long SessionGeneration { get; set; }
        internal long ProtocolOrder { get; set; }
        internal DateTime OccurredAtUtc { get; set; }
    }

    /// <summary>
    /// GemProtocol callback이 속한 연결 세대와 발생 순서를 기록한다.
    /// 단절 뒤 재접속하면 세대가 바뀌므로 이전 S6F12는 새 세션의 증거가 될 수 없다.
    /// </summary>
    internal sealed class TsmStandardConnectionSessionTracker
    {
        private readonly object _sync = new object();
        private bool _connected;
        private bool _connectedObservedSinceStart;
        private bool _dirtyDisconnectObservedSinceStart;
        private bool _currentSessionUsable;
        private long _sessionGeneration;
        private long _protocolOrder;
        private bool _automaticStopClaimed;
        private long _automaticStopClaimOrder;
        private TsmStandardConnectionSignalEventArgs _latestConnectionSignal;

        internal long BeginStartObservation()
        {
            lock (_sync)
            {
                _connectedObservedSinceStart = false;
                _dirtyDisconnectObservedSinceStart = false;
                _currentSessionUsable = false;
                _automaticStopClaimed = false;
                _automaticStopClaimOrder = 0;
                _latestConnectionSignal = null;
                // 이 순번 이하의 callback은 Begin 호출 전에 이미 발생한 이전 Start/Stop
                // 구간 신호다. handler Record가 늦어도 새 Start 상태에 적용하면 안 된다.
                return _protocolOrder;
            }
        }

        internal TsmStandardConnectionSignalEventArgs ObserveConnection(
            bool connected,
            bool restartAfterDisconnect)
        {
            return ObserveConnection(connected, restartAfterDisconnect, DateTime.UtcNow);
        }

        internal TsmStandardConnectionSignalEventArgs ObserveConnection(
            bool connected,
            bool restartAfterDisconnect,
            DateTime occurredAtUtc)
        {
            lock (_sync)
            {
                _protocolOrder++;
                if (connected && !_connected)
                {
                    _sessionGeneration++;
                    _currentSessionUsable = false;
                }
                _connected = connected;
                if (connected)
                    _connectedObservedSinceStart = true;
                else
                {
                    _currentSessionUsable = false;
                    if (restartAfterDisconnect)
                        _dirtyDisconnectObservedSinceStart = true;
                }

                _latestConnectionSignal = new TsmStandardConnectionSignalEventArgs
                {
                    Connected = connected,
                    RestartAfterDisconnect = !connected && restartAfterDisconnect,
                    ConnectedObservedSinceStart = _connectedObservedSinceStart,
                    DirtyDisconnectObservedSinceStart = _dirtyDisconnectObservedSinceStart,
                    CurrentSessionUsable = _currentSessionUsable,
                    SessionGeneration = _sessionGeneration,
                    ProtocolOrder = _protocolOrder,
                    OccurredAtUtc = occurredAtUtc,
                };
                return Clone(_latestConnectionSignal);
            }
        }

        internal TsmStandardUsableSessionEventArgs ObserveUsableSession()
        {
            return ObserveUsableSession(DateTime.UtcNow);
        }

        internal TsmStandardUsableSessionEventArgs ObserveUsableSession(DateTime occurredAtUtc)
        {
            lock (_sync)
            {
                _protocolOrder++;
                var valid = _connected;
                if (valid)
                {
                    _currentSessionUsable = true;
                    _dirtyDisconnectObservedSinceStart = false;
                }
                return new TsmStandardUsableSessionEventArgs
                {
                    IsValid = valid,
                    Connected = _connected,
                    ConnectedObservedSinceStart = _connectedObservedSinceStart,
                    DirtyDisconnectObservedSinceStart = _dirtyDisconnectObservedSinceStart,
                    CurrentSessionUsable = _currentSessionUsable,
                    SessionGeneration = _sessionGeneration,
                    ProtocolOrder = _protocolOrder,
                    OccurredAtUtc = occurredAtUtc,
                };
            }
        }

        internal TsmStandardConnectionSignalEventArgs CaptureLatestConnectionObservation()
        {
            lock (_sync)
            {
                var observation = Clone(_latestConnectionSignal);
                if (observation != null)
                {
                    observation.DirtyDisconnectObservedSinceStart =
                        _dirtyDisconnectObservedSinceStart;
                    observation.CurrentSessionUsable = _currentSessionUsable;
                    // S6F12가 최신 신호이면 마지막 connection 객체의 원래 순번보다
                    // tracker 누적 상태가 더 새롭다. snapshot 안정성 확인에는 현재 순번을 쓴다.
                    observation.ProtocolOrder = _protocolOrder;
                }
                return observation;
            }
        }

        internal bool TryClaimAutomaticStop(long expectedProtocolOrder)
        {
            lock (_sync)
            {
                if (_protocolOrder != expectedProtocolOrder)
                    return false;

                if (_automaticStopClaimed)
                {
                    return _automaticStopClaimOrder == expectedProtocolOrder;
                }

                _automaticStopClaimed = true;
                _automaticStopClaimOrder = expectedProtocolOrder;
                return true;
            }
        }

        internal void ClearAutomaticStopClaim()
        {
            lock (_sync)
            {
                _automaticStopClaimed = false;
                _automaticStopClaimOrder = 0;
            }
        }

        internal bool IsCurrent(TsmStandardUsableSessionEventArgs evidence)
        {
            lock (_sync)
            {
                return evidence != null &&
                    evidence.IsValid &&
                    _connected &&
                    evidence.SessionGeneration == _sessionGeneration &&
                    evidence.ProtocolOrder <= _protocolOrder;
            }
        }

        internal bool IsConnected
        {
            get
            {
                lock (_sync)
                    return _connected;
            }
        }

        internal long CurrentProtocolOrder
        {
            get
            {
                lock (_sync)
                    return _protocolOrder;
            }
        }

        private static TsmStandardConnectionSignalEventArgs Clone(
            TsmStandardConnectionSignalEventArgs source)
        {
            if (source == null)
                return null;

            return new TsmStandardConnectionSignalEventArgs
            {
                Connected = source.Connected,
                RestartAfterDisconnect = source.RestartAfterDisconnect,
                ConnectedObservedSinceStart = source.ConnectedObservedSinceStart,
                DirtyDisconnectObservedSinceStart = source.DirtyDisconnectObservedSinceStart,
                CurrentSessionUsable = source.CurrentSessionUsable,
                SessionGeneration = source.SessionGeneration,
                ProtocolOrder = source.ProtocolOrder,
                OccurredAtUtc = source.OccurredAtUtc,
            };
        }
    }

    internal enum TsmStandardBufferedSignalKind
    {
        Connection,
        UsableSession,
    }

    internal sealed class TsmStandardBufferedSessionSignal<T> where T : class
    {
        internal long BufferOrder { get; set; }
        internal long ProtocolOrder { get; set; }
        internal T Source { get; set; }
        internal TsmStandardBufferedSignalKind Kind { get; set; }
        internal bool Connected { get; set; }
        internal bool RestartAfterDisconnect { get; set; }
        internal bool ConnectedObservedSinceStart { get; set; }
        internal bool DirtyDisconnectObservedSinceStart { get; set; }
        internal bool CurrentSessionUsable { get; set; }
        internal long SessionGeneration { get; set; }
        internal TsmStandardUsableSessionEventArgs UsableSession { get; set; }
        internal DateTime OccurredAtUtc { get; set; }
    }

    /// <summary>
    /// lifecycle lock 때문에 즉시 적용하지 못한 연결/S6F12 신호를 발생 순서대로 보존한다.
    /// latest-only snapshot 대신 모든 전이를 보존해 dirty false 뒤 reconnect true도 강등되지 않는다.
    /// </summary>
    internal sealed class TsmStandardConnectionSignalBuffer<T> where T : class
    {
        private sealed class SourceWatermark
        {
            internal T Source { get; set; }
            internal long AppliedThrough { get; set; }
        }

        private readonly object _sync = new object();
        private readonly List<TsmStandardBufferedSessionSignal<T>> _pending =
            new List<TsmStandardBufferedSessionSignal<T>>();
        private readonly List<SourceWatermark> _watermarks = new List<SourceWatermark>();
        private long _bufferOrder;

        internal bool RecordConnection(
            T source,
            TsmStandardConnectionSignalEventArgs signal)
        {
            if (signal == null) throw new ArgumentNullException("signal");

            lock (_sync)
            {
                if (signal.ProtocolOrder <= GetAppliedThroughNoLock(source))
                    return false;

                _pending.Add(new TsmStandardBufferedSessionSignal<T>
                {
                    BufferOrder = ++_bufferOrder,
                    ProtocolOrder = signal.ProtocolOrder,
                    Source = source,
                    Kind = TsmStandardBufferedSignalKind.Connection,
                    Connected = signal.Connected,
                    RestartAfterDisconnect = signal.RestartAfterDisconnect,
                    ConnectedObservedSinceStart = signal.ConnectedObservedSinceStart,
                    DirtyDisconnectObservedSinceStart = signal.DirtyDisconnectObservedSinceStart,
                    CurrentSessionUsable = signal.CurrentSessionUsable,
                    SessionGeneration = signal.SessionGeneration,
                    OccurredAtUtc = signal.OccurredAtUtc,
                });
                return true;
            }
        }

        internal bool RecordUsableSession(
            T source,
            TsmStandardUsableSessionEventArgs evidence)
        {
            if (evidence == null) throw new ArgumentNullException("evidence");

            lock (_sync)
            {
                if (evidence.ProtocolOrder <= GetAppliedThroughNoLock(source))
                    return false;

                _pending.Add(new TsmStandardBufferedSessionSignal<T>
                {
                    BufferOrder = ++_bufferOrder,
                    ProtocolOrder = evidence.ProtocolOrder,
                    Source = source,
                    Kind = TsmStandardBufferedSignalKind.UsableSession,
                    SessionGeneration = evidence.SessionGeneration,
                    UsableSession = evidence,
                    OccurredAtUtc = evidence.OccurredAtUtc,
                });
                return true;
            }
        }

        internal IList<TsmStandardBufferedSessionSignal<T>> TakePending()
        {
            lock (_sync)
            {
                var result = new List<TsmStandardBufferedSessionSignal<T>>(_pending);
                _pending.Clear();
                result.Sort(delegate(
                    TsmStandardBufferedSessionSignal<T> left,
                    TsmStandardBufferedSessionSignal<T> right)
                {
                    var protocolOrder = left.ProtocolOrder.CompareTo(right.ProtocolOrder);
                    return protocolOrder != 0
                        ? protocolOrder
                        : left.BufferOrder.CompareTo(right.BufferOrder);
                });

                // 반환한 batch는 이 lock 안에서 적용 대상으로 확정한다. 이후 Record된
                // 더 낮은 protocol order는 이전 callback이 늦게 handler에 도착한 것이므로
                // 폐기해 split drain 사이에서도 시간 순서가 역전되지 않게 한다.
                foreach (var signal in result)
                    AdvanceWatermarkNoLock(signal.Source, signal.ProtocolOrder);
                return result;
            }
        }

        internal void DiscardThrough(T source, long protocolOrder)
        {
            lock (_sync)
            {
                AdvanceWatermarkNoLock(source, protocolOrder);
                _pending.RemoveAll(delegate(TsmStandardBufferedSessionSignal<T> signal)
                {
                    return ReferenceEquals(signal.Source, source) &&
                        signal.ProtocolOrder <= protocolOrder;
                });
            }
        }

        internal void DiscardPending()
        {
            lock (_sync)
            {
                foreach (var signal in _pending)
                    AdvanceWatermarkNoLock(signal.Source, signal.ProtocolOrder);
                _pending.Clear();
            }
        }

        internal void ForgetSource(T source)
        {
            lock (_sync)
            {
                _pending.RemoveAll(delegate(TsmStandardBufferedSessionSignal<T> signal)
                {
                    return ReferenceEquals(signal.Source, source);
                });
                _watermarks.RemoveAll(delegate(SourceWatermark watermark)
                {
                    return ReferenceEquals(watermark.Source, source);
                });
            }
        }

        internal long GetAppliedThrough(T source)
        {
            lock (_sync)
                return GetAppliedThroughNoLock(source);
        }

        private long GetAppliedThroughNoLock(T source)
        {
            foreach (var watermark in _watermarks)
            {
                if (ReferenceEquals(watermark.Source, source))
                    return watermark.AppliedThrough;
            }

            return 0;
        }

        private void AdvanceWatermarkNoLock(T source, long protocolOrder)
        {
            foreach (var watermark in _watermarks)
            {
                if (!ReferenceEquals(watermark.Source, source))
                    continue;

                if (protocolOrder > watermark.AppliedThrough)
                    watermark.AppliedThrough = protocolOrder;
                return;
            }

            _watermarks.Add(new SourceWatermark
            {
                Source = source,
                AppliedThrough = protocolOrder,
            });
        }
    }

    internal static class TsmStandardConnectionSignalReplay
    {
        internal static void Apply(
            TsmStandardPassiveReconnectRecovery recovery,
            TsmStandardConnectionSignalEventArgs signal)
        {
            if (signal == null) throw new ArgumentNullException("signal");
            Apply(
                recovery,
                signal.Connected,
                signal.RestartAfterDisconnect,
                signal.ConnectedObservedSinceStart,
                signal.DirtyDisconnectObservedSinceStart,
                signal.CurrentSessionUsable,
                true,
                signal.OccurredAtUtc);
        }

        internal static void Apply<T>(
            TsmStandardPassiveReconnectRecovery recovery,
            TsmStandardBufferedSessionSignal<T> signal)
            where T : class
        {
            if (signal == null) throw new ArgumentNullException("signal");
            Apply(
                recovery,
                signal.Connected,
                signal.RestartAfterDisconnect,
                signal.ConnectedObservedSinceStart,
                signal.DirtyDisconnectObservedSinceStart,
                signal.CurrentSessionUsable,
                true,
                signal.OccurredAtUtc);
        }

        internal static void Apply(
            TsmStandardPassiveReconnectRecovery recovery,
            TsmStandardUsableSessionEventArgs evidence)
        {
            if (evidence == null) throw new ArgumentNullException("evidence");
            Apply(
                recovery,
                evidence.Connected,
                false,
                evidence.ConnectedObservedSinceStart,
                evidence.DirtyDisconnectObservedSinceStart,
                evidence.CurrentSessionUsable,
                false,
                evidence.OccurredAtUtc);
        }

        private static void Apply(
            TsmStandardPassiveReconnectRecovery recovery,
            bool connected,
            bool restartAfterDisconnect,
            bool connectedObservedSinceStart,
            bool dirtyDisconnectObservedSinceStart,
            bool currentSessionUsable,
            bool confirmUsableSession,
            DateTime occurredAtUtc)
        {
            if (recovery == null) throw new ArgumentNullException("recovery");

            // Watermark가 더 늦은 snapshot을 먼저 적용해 과거 callback을 버리더라도,
            // 그 snapshot에 누적된 dirty/connected 상태로 생략된 전이의 효과를 복원한다.
            if (dirtyDisconnectObservedSinceStart)
            {
                recovery.OnConnectedChanged(true, false, occurredAtUtc);
                recovery.OnConnectedChanged(false, true, occurredAtUtc);
            }
            else if (!connected && connectedObservedSinceStart)
            {
                recovery.OnConnectedChanged(true, false, occurredAtUtc);
            }

            recovery.OnConnectedChanged(connected, restartAfterDisconnect, occurredAtUtc);

            // 현재 세션에서 이미 확인된 S6F12가 더 낮은 order로 늦게 Record되더라도
            // 이후 connection snapshot이 그 usable 효과를 이어받는다.
            if (confirmUsableSession && connected && currentSessionUsable)
                recovery.CancelDirtyRestartForUsableSession();
        }
    }

    internal static class TsmStandardPassiveListenerProbe
    {
        internal static TsmStandardListenerProbeState Check(string configuredIp, int configuredPort)
        {
            IPAddress address;
            if (configuredPort < IPEndPoint.MinPort || configuredPort > IPEndPoint.MaxPort ||
                !IPAddress.TryParse(configuredIp, out address))
            {
                return TsmStandardListenerProbeState.Unknown;
            }

            try
            {
                var listeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners();
                foreach (var listener in listeners)
                {
                    if (listener.Port == configuredPort && IsAddressMatch(address, listener.Address))
                        return TsmStandardListenerProbeState.Listening;
                }

                return TsmStandardListenerProbeState.NotListening;
            }
            catch
            {
                return TsmStandardListenerProbeState.Unknown;
            }
        }

        private static bool IsAddressMatch(IPAddress configured, IPAddress listening)
        {
            if (configured.Equals(IPAddress.Any))
                return listening.AddressFamily == AddressFamily.InterNetwork;

            if (configured.Equals(IPAddress.IPv6Any))
                return listening.AddressFamily == AddressFamily.InterNetworkV6;

            if (listening.Equals(IPAddress.Any))
                return configured.AddressFamily == AddressFamily.InterNetwork;

            if (listening.Equals(IPAddress.IPv6Any))
                return configured.AddressFamily == AddressFamily.InterNetworkV6;

            if (configured.Equals(listening))
                return true;

            if (configured.IsIPv4MappedToIPv6)
                configured = configured.MapToIPv4();
            if (listening.IsIPv4MappedToIPv6)
                listening = listening.MapToIPv4();

            return configured.Equals(listening);
        }
    }
}
