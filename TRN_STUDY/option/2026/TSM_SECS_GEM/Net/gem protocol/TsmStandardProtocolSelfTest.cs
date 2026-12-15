using GEM2_STANDARD;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using TsmStandardSecsGem.Main;
using TsmSecsGem.PcbReporting;
using TsmReference;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// TsmStandardSecsGem SECS/GEM 옵션의 로컬 프로토콜 계약 테스트이다.
    /// Local protocol contract test for the TsmStandardSecsGem SECS/GEM option.
    /// 검증 기준은 SECS_GEM_Communication.docx이며, 개발 PC에서 확인할 수 있도록
    /// 외부 Host나 실제 장비 의존성을 두지 않는다.
    /// The assertions are based on SECS_GEM_Communication.docx and intentionally avoid
    /// external Host or equipment dependencies so the option can be checked on a developer PC.
    /// </summary>
    public static class TsmStandardProtocolSelfTest
    {
        /// <summary>
        /// 로컬 프로토콜 검사를 실행하고 프로세스 종료 코드로 반환한다.
        /// Runs the local protocol checks and returns a process-friendly exit code.
        /// </summary>
        public static int RunToConsole(TextWriter writer = null)
        {
            if (writer == null)
                writer = Console.Out;

            try
            {
                Run();
                writer.WriteLine("TsmStandardSecsGem protocol self-test passed.");
                return 0;
            }
            catch (Exception ex)
            {
                writer.WriteLine("TsmStandardSecsGem protocol self-test failed.");
                writer.WriteLine(ex.Message);
                return 1;
            }
        }

        /// <summary>
        /// 모든 로컬 검사를 실행하고 문서 기준과 다르면 예외를 던진다.
        /// Runs all local checks and throws when the current field-verified contract is not matched.
        /// </summary>
        public static void Run()
        {
            ValidateCanonicalRemoteCommands();
            ValidateDocumentIds();
            ValidateEquipmentStatusModel();
            ValidateEquipmentStatusResolver();
            ValidateTimeSetPolicy();
            ValidateRecipeNameNormalization();
            ValidateDefaultHsmsSettings();
            ValidateBasicProcessSnapshotReport();
            ValidateActiveTemperatureSnapshotReport();
            ValidateDefaultEventReports();
            ValidatePcbReportingModes();
            ValidatePassiveReconnectRecovery();
            ValidateConnectionSignalBuffer();
            ValidateInitialStartFailureCleanup();
            ValidateStartupRetryWithoutExternalInit();
        }

        private static void ValidateConnectionSignalBuffer()
        {
            var source = new object();
            var tracker = new TsmStandardConnectionSessionTracker();
            var signals = new TsmStandardConnectionSignalBuffer<object>();
            var startedAt = new DateTime(2026, 9, 3, 13, 0, 0, DateTimeKind.Utc);
            tracker.BeginStartObservation();

            // Protocol callbacks can finish their Main handlers out of order while Start holds
            // the lifecycle lock. The tracker order, rather than handler completion order, must
            // preserve the exact sequence and the dirty state observed at disconnect time.
            var firstConnected = tracker.ObserveConnection(true, false, startedAt);
            var oldSessionUsable = tracker.ObserveUsableSession(startedAt.AddSeconds(1));
            var dirtyDisconnected = tracker.ObserveConnection(false, true, startedAt.AddSeconds(2));
            var reconnected = tracker.ObserveConnection(true, false, startedAt.AddSeconds(3));

            signals.RecordConnection(source, reconnected);
            signals.RecordUsableSession(source, oldSessionUsable);
            signals.RecordConnection(source, dirtyDisconnected);
            signals.RecordConnection(source, firstConnected);

            var pending = signals.TakePending();
            AssertEqual(4, pending.Count, "all lifecycle-delayed signals must remain buffered");
            AssertEqual(
                TsmStandardBufferedSignalKind.Connection,
                pending[0].Kind,
                "first callback kind");
            AssertEqual(
                TsmStandardBufferedSignalKind.UsableSession,
                pending[1].Kind,
                "old-session usable callback kind");
            AssertEqual(
                TsmStandardBufferedSignalKind.Connection,
                pending[2].Kind,
                "dirty disconnect callback kind");
            AssertEqual(
                TsmStandardBufferedSignalKind.Connection,
                pending[3].Kind,
                "reconnect callback kind");
            AssertEqual(firstConnected.ProtocolOrder, pending[0].ProtocolOrder, "first callback order");
            AssertEqual(oldSessionUsable.ProtocolOrder, pending[1].ProtocolOrder, "usable callback order");
            AssertEqual(dirtyDisconnected.ProtocolOrder, pending[2].ProtocolOrder, "disconnect callback order");
            AssertEqual(reconnected.ProtocolOrder, pending[3].ProtocolOrder, "reconnect callback order");
            AssertTrue(
                pending[2].RestartAfterDisconnect,
                "Online dirty state must be captured by the callback before control state becomes Offline");
            AssertTrue(
                pending[3].SessionGeneration > pending[2].SessionGeneration,
                "reconnect must advance the connection generation");
            AssertFalse(
                tracker.IsCurrent(oldSessionUsable),
                "S6F12 from the previous connection generation must not validate the reconnected session");

            var finalStartObservation = tracker.CaptureLatestConnectionObservation();
            AssertTrue(finalStartObservation.Connected, "Start observation captures the final connected state");
            AssertTrue(
                finalStartObservation.ConnectedObservedSinceStart,
                "Start observation remembers that a connection occurred during Start");

            var recovery = new TsmStandardPassiveReconnectRecovery();
            recovery.StartMonitoring(true);
            foreach (var signal in pending)
            {
                if (signal.Kind == TsmStandardBufferedSignalKind.Connection)
                {
                    TsmStandardConnectionSignalReplay.Apply(recovery, signal);
                }
                else
                {
                    TsmStandardConnectionSignalReplay.Apply(recovery, signal.UsableSession);
                    if (tracker.IsCurrent(signal.UsableSession))
                        recovery.CancelDirtyRestartForUsableSession();
                }
            }

            AssertTrue(
                recovery.IsOnlineDisconnectPending,
                "dirty disconnect must stay pending after delayed old S6F12 and reconnect true");
            AssertTrue(
                recovery.TryBeginRestart(
                    startedAt.AddSeconds(2).Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.Listening),
                "dirty disconnect restart must not be downgraded to clean listener probing");

            recovery.CompleteRestart(false, startedAt.AddSeconds(6));
            var currentSessionUsable = tracker.ObserveUsableSession(startedAt.AddSeconds(7));
            AssertTrue(
                tracker.IsCurrent(currentSessionUsable),
                "S6F12 from the current connected generation is usable evidence");
            signals.RecordUsableSession(source, currentSessionUsable);
            var currentPending = signals.TakePending();
            AssertEqual(1, currentPending.Count, "current-session S6F12 remains buffered during lifecycle");
            AssertTrue(
                tracker.IsCurrent(currentPending[0].UsableSession),
                "buffered current-session S6F12 remains valid after lifecycle lock delay");
            AssertTrue(
                recovery.CancelDirtyRestartForUsableSession(),
                "current-session S6F12 cancels the retained dirty restart after a failed attempt");
            AssertFalse(recovery.IsPending, "current-session usable evidence clears dirty recovery");

            var startSnapshotTracker = new TsmStandardConnectionSessionTracker();
            startSnapshotTracker.BeginStartObservation();
            startSnapshotTracker.ObserveConnection(true, false, startedAt);
            startSnapshotTracker.ObserveConnection(false, true, startedAt.AddSeconds(1));
            var disconnectedStartObservation =
                startSnapshotTracker.CaptureLatestConnectionObservation();
            AssertFalse(disconnectedStartObservation.Connected, "Start observation final disconnected state");
            AssertTrue(
                disconnectedStartObservation.ConnectedObservedSinceStart,
                "Start observation retains the preceding true callback");
            AssertTrue(
                disconnectedStartObservation.RestartAfterDisconnect,
                "Start observation retains callback-time Online dirty state");

            ValidateSplitDrainWatermark(startedAt);

            signals.DiscardPending();
            AssertEqual(0, signals.TakePending().Count, "shutdown or replacement discards pending signals");
        }

        private static void ValidateSplitDrainWatermark(DateTime startedAt)
        {
            var source = new object();
            var tracker = new TsmStandardConnectionSessionTracker();
            var signals = new TsmStandardConnectionSignalBuffer<object>();
            tracker.BeginStartObservation();

            var firstConnected = tracker.ObserveConnection(true, false, startedAt);
            var delayedDirty = tracker.ObserveConnection(false, true, startedAt.AddSeconds(1));
            var latestReconnect = tracker.ObserveConnection(true, false, startedAt.AddSeconds(2));
            var latestUsable = tracker.ObserveUsableSession(startedAt.AddSeconds(3));

            // v2 handler만 늦고 v1/v3/v4가 먼저 drain되는 실제 callback 경합을 재현한다.
            AssertTrue(signals.RecordConnection(source, firstConnected), "split drain records v1");
            AssertTrue(signals.RecordConnection(source, latestReconnect), "split drain records v3");
            AssertTrue(signals.RecordUsableSession(source, latestUsable), "split drain records v4");

            var recovery = new TsmStandardPassiveReconnectRecovery();
            recovery.StartMonitoring(true);
            foreach (var signal in signals.TakePending())
            {
                if (signal.Kind == TsmStandardBufferedSignalKind.Connection)
                {
                    TsmStandardConnectionSignalReplay.Apply(recovery, signal);
                }
                else
                {
                    TsmStandardConnectionSignalReplay.Apply(recovery, signal.UsableSession);
                    if (tracker.IsCurrent(signal.UsableSession))
                        recovery.CancelDirtyRestartForUsableSession();
                }
            }

            AssertEqual(
                latestUsable.ProtocolOrder,
                signals.GetAppliedThrough(source),
                "split drain advances the source watermark through latest S6F12");
            AssertFalse(
                signals.RecordConnection(source, delayedDirty),
                "past dirty false arriving after latest S6F12 must be discarded");
            AssertEqual(0, signals.TakePending().Count, "discarded past dirty false cannot replay");
            AssertFalse(
                recovery.IsPending,
                "past dirty false cannot reopen an incident after current-session S6F12");

            var cleanSource = new object();
            var cleanTracker = new TsmStandardConnectionSessionTracker();
            var cleanSignals = new TsmStandardConnectionSignalBuffer<object>();
            var cleanRecovery = new TsmStandardPassiveReconnectRecovery();
            cleanTracker.BeginStartObservation();
            cleanRecovery.StartMonitoring(true);

            var delayedTrue = cleanTracker.ObserveConnection(true, false, startedAt);
            var latestCleanFalse = cleanTracker.ObserveConnection(false, false, startedAt.AddSeconds(1));
            AssertTrue(
                cleanSignals.RecordConnection(cleanSource, latestCleanFalse),
                "newer clean false records before delayed true");
            foreach (var signal in cleanSignals.TakePending())
            {
                TsmStandardConnectionSignalReplay.Apply(cleanRecovery, signal);
            }
            AssertTrue(
                cleanRecovery.IsPending,
                "newer clean false snapshot restores the preceding connected observation");

            AssertFalse(
                cleanSignals.RecordConnection(cleanSource, delayedTrue),
                "past true arriving after clean false must be discarded");
            var laterCleanFalse = cleanTracker.ObserveConnection(false, false, startedAt.AddSeconds(2));
            AssertTrue(
                cleanSignals.RecordConnection(cleanSource, laterCleanFalse),
                "a genuinely newer clean false remains recordable");
            foreach (var signal in cleanSignals.TakePending())
            {
                TsmStandardConnectionSignalReplay.Apply(cleanRecovery, signal);
            }
            AssertTrue(
                cleanRecovery.IsPending,
                "discarded past true cannot clear the newer clean-disconnect incident");

            var invalidEvidenceSource = new object();
            var invalidEvidenceTracker = new TsmStandardConnectionSessionTracker();
            var invalidEvidenceSignals = new TsmStandardConnectionSignalBuffer<object>();
            var invalidEvidenceRecovery = new TsmStandardPassiveReconnectRecovery();
            invalidEvidenceTracker.BeginStartObservation();
            invalidEvidenceRecovery.StartMonitoring(true);
            var invalidEvidenceTrue =
                invalidEvidenceTracker.ObserveConnection(true, false, startedAt);
            var delayedEvidenceFalse =
                invalidEvidenceTracker.ObserveConnection(false, false, startedAt.AddSeconds(1));
            var invalidEvidence =
                invalidEvidenceTracker.ObserveUsableSession(startedAt.AddSeconds(2));
            AssertFalse(invalidEvidence.IsValid, "disconnected S6F12 evidence precondition");
            AssertTrue(
                invalidEvidenceSignals.RecordUsableSession(invalidEvidenceSource, invalidEvidence),
                "newer invalid S6F12 snapshot records before delayed connection callbacks");
            foreach (var signal in invalidEvidenceSignals.TakePending())
                TsmStandardConnectionSignalReplay.Apply(invalidEvidenceRecovery, signal.UsableSession);
            AssertFalse(
                invalidEvidenceSignals.RecordConnection(invalidEvidenceSource, invalidEvidenceTrue),
                "invalid S6F12 watermark discards the older true callback");
            AssertFalse(
                invalidEvidenceSignals.RecordConnection(invalidEvidenceSource, delayedEvidenceFalse),
                "invalid S6F12 watermark discards the older clean false callback");
            AssertTrue(
                invalidEvidenceRecovery.IsPending,
                "invalid S6F12 snapshot retains the folded clean-disconnect incident");

            var boundarySource = new object();
            var boundaryTracker = new TsmStandardConnectionSessionTracker();
            var boundarySignals = new TsmStandardConnectionSignalBuffer<object>();
            boundaryTracker.BeginStartObservation();
            var allocatedBeforeBoundary =
                boundaryTracker.ObserveConnection(true, false, startedAt);
            var boundaryOrder = boundaryTracker.BeginStartObservation();
            boundarySignals.DiscardThrough(boundarySource, boundaryOrder);
            AssertFalse(
                boundarySignals.RecordConnection(boundarySource, allocatedBeforeBoundary),
                "callback allocated before the Start boundary is discarded even when Record is delayed");
            AssertEqual(
                boundaryOrder,
                boundarySignals.GetAppliedThrough(boundarySource),
                "Start boundary advances the discarded watermark");
        }

        private static void ValidateInitialStartFailureCleanup()
        {
            object ownedInstance = null;
            var createCalls = 0;
            var startCalls = 0;
            var disposeCalls = 0;
            var disposeErrors = 0;

            Func<bool, bool> tryInitialize = delegate(bool nativeStartSucceeded)
            {
                if (ownedInstance != null)
                    return true;

                var candidate = new object();
                createCalls++;
                ownedInstance = candidate;
                startCalls++;

                if (nativeStartSucceeded)
                    return true;

                TsmStandardSecsGemStartupPolicy.ReleaseFailedStart(
                    ref ownedInstance,
                    candidate,
                    delegate { disposeCalls++; },
                    delegate { disposeErrors++; });
                return false;
            };

            AssertFalse(tryInitialize(false), "first native Start failure must be reported");
            AssertTrue(ownedInstance == null, "failed native Start must release the owned protocol slot");
            AssertEqual(1, disposeCalls, "failed native Start protocol dispose count");
            AssertEqual(0, disposeErrors, "failed native Start protocol dispose errors");

            AssertTrue(tryInitialize(true), "second initialization must retry native Start");
            AssertTrue(ownedInstance != null, "successful retry must retain the new protocol instance");
            AssertEqual(2, createCalls, "failed initial Start must not block protocol recreation");
            AssertEqual(2, startCalls, "failed initial Start must not block native Start retry");

            var cleanupFailureCandidate = new object();
            ownedInstance = cleanupFailureCandidate;
            TsmStandardSecsGemStartupPolicy.ReleaseFailedStart(
                ref ownedInstance,
                cleanupFailureCandidate,
                delegate { throw new InvalidOperationException("expected cleanup failure"); },
                delegate { disposeErrors++; });
            AssertTrue(
                ownedInstance == null,
                "Dispose failure after native Start failure must still release the owned protocol slot");
            AssertEqual(1, disposeErrors, "Dispose failure callback count");
        }

        private static void ValidateStartupRetryWithoutExternalInit()
        {
            var optionInstance = new object();
            var retainedOptionInstance = optionInstance;
            var retry = new TsmStandardSecsGemStartupRetry();
            var now = new DateTime(2026, 9, 3, 12, 0, 0, DateTimeKind.Utc);
            var attemptNow = now;
            var externalInitCalls = 1;
            var nativeStartCalls = 0;
            object ownedProtocol = null;

            Func<bool> attemptStart = delegate
            {
                nativeStartCalls++;
                var candidate = new object();
                ownedProtocol = candidate;
                if (nativeStartCalls <= 2)
                {
                    TsmStandardSecsGemStartupPolicy.ReleaseFailedStart(
                        ref ownedProtocol,
                        candidate,
                        delegate { },
                        delegate { });
                    retry.Schedule(attemptNow);
                    return false;
                }

                retry.Cancel();
                return true;
            };

            AssertFalse(attemptStart(), "initial native Start failure precondition");
            AssertTrue(retry.IsPending, "initial native Start failure schedules an internal retry");
            AssertTrue(ownedProtocol == null, "failed initial protocol is not retained by the option");
            AssertEqual(
                TimeSpan.FromSeconds(5),
                TsmStandardSecsGemStartupRetry.RetryCooldown,
                "startup retry cooldown");

            AssertFalse(
                retry.TryClaim(now.Add(TsmStandardSecsGemStartupRetry.RetryCooldown).AddMilliseconds(-1)),
                "missing dependency must not cause a startup busy loop before cooldown");
            AssertEqual(1, nativeStartCalls, "native Start calls before cooldown");

            AssertTrue(
                retry.TryClaim(now.Add(TsmStandardSecsGemStartupRetry.RetryCooldown)),
                "internal startup retry becomes claimable after cooldown");
            attemptNow = now.Add(TsmStandardSecsGemStartupRetry.RetryCooldown);
            AssertFalse(attemptStart(), "missing dependency may fail the first internal retry");
            AssertTrue(retry.IsPending, "failed internal retry schedules another cooldown");
            AssertFalse(
                retry.TryClaim(
                    attemptNow.Add(TsmStandardSecsGemStartupRetry.RetryCooldown).AddMilliseconds(-1)),
                "repeated startup failure must not cause a retry busy loop");
            AssertEqual(2, nativeStartCalls, "native Start calls before the second cooldown");

            attemptNow = attemptNow.Add(TsmStandardSecsGemStartupRetry.RetryCooldown);
            AssertTrue(
                retry.TryClaim(attemptNow),
                "second internal startup retry becomes claimable after a fresh cooldown");
            AssertTrue(attemptStart(), "internal startup retry starts a fresh protocol instance");
            AssertTrue(ownedProtocol != null, "successful internal retry retains the fresh protocol");
            AssertFalse(retry.IsPending, "successful startup clears the retry state");
            AssertEqual(3, nativeStartCalls, "native Start calls in a single option lifetime");
            AssertEqual(1, externalInitCalls, "startup recovery must not require another external Init call");
            AssertTrue(
                ReferenceEquals(optionInstance, retainedOptionInstance),
                "startup recovery retains the originally stored option instance");

            retry.Schedule(now);
            retry.Cancel();
            AssertFalse(retry.IsPending, "shutdown or manual lifecycle reset cancels startup retry");
            AssertFalse(
                retry.TryClaim(now.AddMinutes(1)),
                "cancelled startup retry must not run later");
        }

        private static void ValidatePassiveReconnectRecovery()
        {
            var startedAt = new DateTime(2026, 9, 3, 10, 0, 0, DateTimeKind.Utc);
            AssertEqual(
                TimeSpan.FromSeconds(3),
                TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod,
                "passive reconnect grace period");
            AssertTrue(
                typeof(GemProtocol).GetEvent(
                    "UsableSessionConfirmed",
                    BindingFlags.Instance | BindingFlags.NonPublic) != null,
                "option protocol exposes usable-session confirmation");
            AssertTrue(
                typeof(GemProtocol).GetEvent(
                    "LifecycleConnectionChanged",
                    BindingFlags.Instance | BindingFlags.NonPublic) != null,
                "option protocol exposes callback-time connection state");
            var s6f12Handler = typeof(GemProtocol).GetMethod(
                "OnS6F12Received",
                BindingFlags.Instance | BindingFlags.NonPublic);
            AssertTrue(
                s6f12Handler != null && s6f12Handler.DeclaringType == typeof(GemProtocol),
                "option protocol overrides S6F12 handling");

            var beforeStart = new TsmStandardPassiveReconnectRecovery();
            beforeStart.StartMonitoring(true);
            beforeStart.OnConnectedChanged(false, true, startedAt);
            AssertFalse(beforeStart.IsPending, "disconnect callback before the first TCP connection must be ignored");

            var activeMode = new TsmStandardPassiveReconnectRecovery();
            activeMode.StartMonitoring(false);
            activeMode.OnConnectedChanged(false, true, startedAt);
            AssertFalse(activeMode.IsPending, "active HSMS mode must not use passive listener recovery");

            var activePostStart = new TsmStandardPassiveReconnectRecovery();
            activePostStart.StartMonitoring(false);
            activePostStart.SeedListenerHealthIncidentAfterSuccessfulStart(startedAt);
            AssertFalse(
                activePostStart.IsPending,
                "disconnected Start snapshot must not create a passive recovery incident in active mode");

            var healthyPostStart = new TsmStandardPassiveReconnectRecovery();
            healthyPostStart.StartMonitoring(true);
            healthyPostStart.SeedListenerHealthIncidentAfterSuccessfulStart(startedAt);
            AssertTrue(
                healthyPostStart.IsPending,
                "disconnected Start snapshot must seed passive listener health monitoring");
            AssertFalse(
                healthyPostStart.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.Listening),
                "healthy listener after Start must not restart");
            AssertFalse(
                healthyPostStart.IsPending,
                "healthy listener closes the post-Start health incident");

            var missingPostStartListener = new TsmStandardPassiveReconnectRecovery();
            missingPostStartListener.StartMonitoring(true);
            missingPostStartListener.SeedListenerHealthIncidentAfterSuccessfulStart(startedAt);
            AssertFalse(
                missingPostStartListener.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.NotListening),
                "post-Start listener health uses the first missing-listener probe");
            AssertTrue(
                missingPostStartListener.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod)
                        .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval),
                    TsmStandardListenerProbeState.NotListening),
                "post-Start listener health requires two consecutive missing-listener probes");
            missingPostStartListener.CompleteRestart(true, startedAt.AddSeconds(4));

            var normal = new TsmStandardPassiveReconnectRecovery();
            normal.StartMonitoring(true);
            normal.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            normal.OnConnectedChanged(false, false, startedAt);
            AssertTrue(normal.IsPending, "offline disconnect should be watched after protocol start");
            AssertFalse(
                normal.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod).AddMilliseconds(-1),
                    TsmStandardListenerProbeState.NotListening),
                "offline disconnect must observe the grace period");
            AssertFalse(
                normal.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.NotListening),
                "one missing-listener check must not restart");
            AssertFalse(
                normal.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod).AddMilliseconds(500),
                    TsmStandardListenerProbeState.NotListening),
                "listener checks less than one second apart must not accumulate");
            AssertTrue(
                normal.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod)
                        .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval),
                    TsmStandardListenerProbeState.NotListening),
                "two consecutive missing-listener checks should restart once");
            AssertFalse(
                normal.TryBeginRestart(startedAt.AddSeconds(4), TsmStandardListenerProbeState.NotListening),
                "a restart already in progress must not be requested twice");
            var normalFailedAt = startedAt
                .Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod)
                .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval);
            normal.CompleteRestart(false, normalFailedAt);
            AssertTrue(normal.IsPending, "failed normal-disconnect restart must keep monitoring");
            AssertFalse(
                normal.TryBeginRestart(
                    normalFailedAt.Add(TsmStandardPassiveReconnectRecovery.RestartFailureCooldown)
                        .AddMilliseconds(-1),
                    TsmStandardListenerProbeState.NotListening),
                "failed restart must observe the five-second cooldown");
            var normalRetryAt = normalFailedAt.Add(TsmStandardPassiveReconnectRecovery.RestartFailureCooldown);
            AssertFalse(
                normal.TryBeginRestart(normalRetryAt, TsmStandardListenerProbeState.NotListening),
                "normal disconnect requires a fresh first listener check after cooldown");
            AssertTrue(
                normal.TryBeginRestart(
                    normalRetryAt.Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval),
                    TsmStandardListenerProbeState.NotListening),
                "failed restart should remain retryable after cooldown and a fresh listener check pair");
            normal.CompleteRestart(
                true,
                normalRetryAt.Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval));
            AssertFalse(normal.IsPending, "successful restart must close the disconnect incident");

            var recoveredListener = new TsmStandardPassiveReconnectRecovery();
            recoveredListener.StartMonitoring(true);
            recoveredListener.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            recoveredListener.OnConnectedChanged(false, false, startedAt);
            AssertFalse(
                recoveredListener.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.Listening),
                "restored passive listener must not restart");
            AssertFalse(recoveredListener.IsPending, "restored passive listener should close normal disconnect monitoring");

            var unknownProbe = new TsmStandardPassiveReconnectRecovery();
            unknownProbe.StartMonitoring(true);
            unknownProbe.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            unknownProbe.OnConnectedChanged(false, false, startedAt);
            AssertFalse(
                unknownProbe.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.NotListening),
                "first missing-listener check should wait");
            AssertFalse(
                unknownProbe.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod)
                        .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval),
                    TsmStandardListenerProbeState.Unknown),
                "unknown listener state must never request a restart");
            AssertFalse(
                unknownProbe.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod)
                        .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval)
                        .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval),
                    TsmStandardListenerProbeState.NotListening),
                "unknown listener state must break consecutive missing checks");

            var normalReconnect = new TsmStandardPassiveReconnectRecovery();
            normalReconnect.StartMonitoring(true);
            normalReconnect.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            normalReconnect.OnConnectedChanged(false, false, startedAt);
            normalReconnect.OnConnectedChanged(true, false, startedAt.AddSeconds(1));
            AssertFalse(normalReconnect.IsPending, "normal reconnect should cancel offline-disconnect recovery");

            var connectedRestartRace = new TsmStandardPassiveReconnectRecovery();
            connectedRestartRace.StartMonitoring(true);
            connectedRestartRace.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            connectedRestartRace.OnConnectedChanged(false, false, startedAt);
            AssertFalse(
                connectedRestartRace.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.NotListening),
                "clean disconnect first missing listener probe");
            AssertTrue(
                connectedRestartRace.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod)
                        .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval),
                    TsmStandardListenerProbeState.NotListening),
                "clean disconnect reserves restart after two missing listener probes");
            connectedRestartRace.OnConnectedChanged(true, false, startedAt.AddSeconds(5));
            AssertFalse(
                connectedRestartRace.IsRestartInProgress,
                "connected callback that wins the lifecycle lock cancels the clean restart reservation");
            AssertFalse(connectedRestartRace.IsPending, "connected callback closes the clean disconnect incident");

            var onlineDisconnect = new TsmStandardPassiveReconnectRecovery();
            onlineDisconnect.StartMonitoring(true);
            onlineDisconnect.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            onlineDisconnect.OnConnectedChanged(false, true, startedAt);
            onlineDisconnect.OnConnectedChanged(true, false, startedAt.AddSeconds(1));
            AssertTrue(
                onlineDisconnect.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.Unknown),
                "online dirty disconnect should restart even after a reconnect callback and without a listener probe");
            var onlineFailedAt = startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod);
            onlineDisconnect.CompleteRestart(false, onlineFailedAt);
            AssertTrue(onlineDisconnect.IsPending, "failed stop/start must keep online-disconnect monitoring");
            onlineDisconnect.OnConnectedChanged(true, false, onlineFailedAt.AddMilliseconds(1));
            AssertTrue(
                onlineDisconnect.IsPending,
                "connected snapshot after failed Stop must retain dirty recovery while seeding the live session");
            AssertFalse(
                onlineDisconnect.TryBeginRestart(
                    onlineFailedAt.Add(TsmStandardPassiveReconnectRecovery.RestartFailureCooldown)
                        .AddMilliseconds(-1),
                    TsmStandardListenerProbeState.Listening),
                "failed online-disconnect recovery must observe the five-second cooldown");
            AssertTrue(
                onlineDisconnect.TryBeginRestart(
                    onlineFailedAt.Add(TsmStandardPassiveReconnectRecovery.RestartFailureCooldown),
                    TsmStandardListenerProbeState.Listening),
                "failed online-disconnect recovery must remain retryable after cooldown");
            onlineDisconnect.CompleteRestart(
                true,
                onlineFailedAt.Add(TsmStandardPassiveReconnectRecovery.RestartFailureCooldown));
            AssertFalse(onlineDisconnect.IsPending, "successful retry should finish online-disconnect recovery");
            onlineDisconnect.OnConnectedChanged(false, true, startedAt.AddSeconds(9));
            AssertFalse(
                onlineDisconnect.IsPending,
                "successful restart resets TCP connection history before the next connected callback");

            var usableSessionRace = new TsmStandardPassiveReconnectRecovery();
            usableSessionRace.StartMonitoring(true);
            usableSessionRace.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            usableSessionRace.OnConnectedChanged(false, true, startedAt);
            AssertTrue(
                usableSessionRace.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.Unknown),
                "dirty incident should reserve an automatic restart after grace");
            AssertTrue(usableSessionRace.IsRestartInProgress, "automatic restart reservation state");
            AssertTrue(
                usableSessionRace.CancelDirtyRestartForUsableSession(),
                "S6F12 race must cancel a reserved dirty restart before Stop");
            AssertFalse(usableSessionRace.IsRestartInProgress, "S6F12 clears automatic restart reservation");
            AssertFalse(usableSessionRace.IsPending, "S6F12 closes dirty incident");

            var preStopSource = new object();
            var preStopTracker = new TsmStandardConnectionSessionTracker();
            var preStopSignals = new TsmStandardConnectionSignalBuffer<object>();
            var preStopRecovery = new TsmStandardPassiveReconnectRecovery();
            preStopRecovery.StartMonitoring(true);
            preStopTracker.BeginStartObservation();
            preStopTracker.ObserveConnection(true, false, startedAt.AddSeconds(-2));
            preStopTracker.ObserveConnection(false, true, startedAt.AddSeconds(-1));
            preStopTracker.ObserveConnection(true, false, startedAt);
            preStopRecovery.OnConnectedChanged(true, false, startedAt.AddSeconds(-2));
            preStopRecovery.OnConnectedChanged(false, true, startedAt.AddSeconds(-1));
            preStopRecovery.OnConnectedChanged(true, false, startedAt);
            AssertTrue(
                preStopRecovery.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.Unknown),
                "pre-Stop race reserves an automatic dirty restart");

            var preStopReconcileCalls = 0;
            var preStopClaimAttempts = 0;
            var preStopNativeStopCalls = 0;
            var preStopNativeStartCalls = 0;
            Action replayPreStopSignals = delegate
            {
                foreach (var signal in preStopSignals.TakePending())
                {
                    if (signal.Kind == TsmStandardBufferedSignalKind.Connection)
                    {
                        TsmStandardConnectionSignalReplay.Apply(preStopRecovery, signal);
                        continue;
                    }

                    TsmStandardConnectionSignalReplay.Apply(
                        preStopRecovery,
                        signal.UsableSession);
                    if (preStopTracker.IsCurrent(signal.UsableSession))
                        preStopRecovery.CancelDirtyRestartForUsableSession();
                }
            };
            AssertFalse(
                TsmStandardSecsGemRestartPolicy.TryRestart(
                    delegate
                    {
                        preStopReconcileCalls++;
                        return TsmStandardAutomaticRestartBoundary.ReconcileAndTryClaim(
                            replayPreStopSignals,
                            preStopTracker.CaptureLatestConnectionObservation,
                            delegate(TsmStandardConnectionSignalEventArgs observation)
                            {
                                TsmStandardConnectionSignalReplay.Apply(
                                    preStopRecovery,
                                    observation);
                            },
                            delegate { return preStopTracker.CurrentProtocolOrder; },
                            delegate { return preStopRecovery.IsRestartInProgress; },
                            delegate(long expectedOrder)
                            {
                                preStopClaimAttempts++;
                                if (preStopClaimAttempts == 1)
                                {
                                    var evidence = preStopTracker.ObserveUsableSession(
                                        startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod));
                                    preStopSignals.RecordUsableSession(preStopSource, evidence);
                                }
                                return preStopTracker.TryClaimAutomaticStop(expectedOrder);
                            });
                    },
                    delegate { preStopNativeStopCalls++; return true; },
                    delegate { preStopNativeStartCalls++; return true; }),
                "current-session S6F12 immediately before the atomic Stop claim cancels restart");
            preStopTracker.ClearAutomaticStopClaim();
            AssertEqual(1, preStopReconcileCalls, "pre-Stop recovery reconciliation count");
            AssertEqual(2, preStopClaimAttempts, "pre-claim S6F12 forces one fresh snapshot before claim");
            AssertEqual(0, preStopNativeStopCalls, "canceled recovery must not call native Stop");
            AssertEqual(0, preStopNativeStartCalls, "canceled recovery must not call native Start");
            AssertFalse(preStopRecovery.IsPending, "pre-Stop current S6F12 closes the dirty incident");

            var preStopConnectedSource = new object();
            var preStopConnectedTracker = new TsmStandardConnectionSessionTracker();
            var preStopConnectedSignals = new TsmStandardConnectionSignalBuffer<object>();
            var preStopConnectedRecovery = new TsmStandardPassiveReconnectRecovery();
            preStopConnectedRecovery.StartMonitoring(true);
            preStopConnectedTracker.BeginStartObservation();
            preStopConnectedTracker.ObserveConnection(true, false, startedAt.AddSeconds(-1));
            preStopConnectedTracker.ObserveConnection(false, false, startedAt);
            preStopConnectedRecovery.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            preStopConnectedRecovery.OnConnectedChanged(false, false, startedAt);
            AssertFalse(
                preStopConnectedRecovery.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.NotListening),
                "pre-Stop connected race requires the first clean listener probe");
            AssertTrue(
                preStopConnectedRecovery.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod)
                        .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval),
                    TsmStandardListenerProbeState.NotListening),
                "pre-Stop connected race reserves a clean restart after two probes");

            var preStopConnectedStopCalls = 0;
            var preStopConnectedStartCalls = 0;
            var preStopConnectedClaimAttempts = 0;
            Action replayPreStopConnectedSignals = delegate
            {
                foreach (var pendingSignal in preStopConnectedSignals.TakePending())
                {
                    TsmStandardConnectionSignalReplay.Apply(
                        preStopConnectedRecovery,
                        pendingSignal);
                }
            };
            AssertFalse(
                TsmStandardSecsGemRestartPolicy.TryRestart(
                    delegate
                    {
                        return TsmStandardAutomaticRestartBoundary.ReconcileAndTryClaim(
                            replayPreStopConnectedSignals,
                            preStopConnectedTracker.CaptureLatestConnectionObservation,
                            delegate(TsmStandardConnectionSignalEventArgs observation)
                            {
                                TsmStandardConnectionSignalReplay.Apply(
                                    preStopConnectedRecovery,
                                    observation);
                            },
                            delegate { return preStopConnectedTracker.CurrentProtocolOrder; },
                            delegate { return preStopConnectedRecovery.IsRestartInProgress; },
                            delegate(long expectedOrder)
                            {
                                preStopConnectedClaimAttempts++;
                                if (preStopConnectedClaimAttempts == 1)
                                {
                                    var signal = preStopConnectedTracker.ObserveConnection(
                                        true,
                                        false,
                                        startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod)
                                            .Add(TsmStandardPassiveReconnectRecovery.ListenerProbeInterval));
                                    preStopConnectedSignals.RecordConnection(
                                        preStopConnectedSource,
                                        signal);
                                }
                                return preStopConnectedTracker.TryClaimAutomaticStop(expectedOrder);
                            });
                    },
                    delegate { preStopConnectedStopCalls++; return true; },
                    delegate { preStopConnectedStartCalls++; return true; }),
                "current reconnect immediately before the atomic Stop claim cancels clean restart");
            preStopConnectedTracker.ClearAutomaticStopClaim();
            AssertEqual(2, preStopConnectedClaimAttempts,
                "pre-claim reconnect forces one fresh snapshot before claim");
            AssertEqual(0, preStopConnectedStopCalls, "clean recovery cancellation must not call native Stop");
            AssertEqual(0, preStopConnectedStartCalls, "clean recovery cancellation must not call native Start");
            AssertFalse(preStopConnectedRecovery.IsPending, "pre-Stop reconnect closes the clean incident");

            var postClaimSource = new object();
            var postClaimTracker = new TsmStandardConnectionSessionTracker();
            var postClaimSignals = new TsmStandardConnectionSignalBuffer<object>();
            var postClaimRecovery = new TsmStandardPassiveReconnectRecovery();
            postClaimRecovery.StartMonitoring(true);
            postClaimTracker.BeginStartObservation();
            postClaimTracker.ObserveConnection(true, false, startedAt.AddSeconds(-2));
            postClaimTracker.ObserveConnection(false, true, startedAt.AddSeconds(-1));
            postClaimTracker.ObserveConnection(true, false, startedAt);
            postClaimRecovery.OnConnectedChanged(true, false, startedAt.AddSeconds(-2));
            postClaimRecovery.OnConnectedChanged(false, true, startedAt.AddSeconds(-1));
            postClaimRecovery.OnConnectedChanged(true, false, startedAt);
            AssertTrue(
                postClaimRecovery.TryBeginRestart(
                    startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod),
                    TsmStandardListenerProbeState.Unknown),
                "post-claim boundary test reserves a dirty restart");

            TsmStandardUsableSessionEventArgs postClaimEvidence = null;
            var postClaimStopCalls = 0;
            var postClaimStartCalls = 0;
            AssertTrue(
                TsmStandardSecsGemRestartPolicy.TryRestart(
                    delegate
                    {
                        return TsmStandardAutomaticRestartBoundary.ReconcileAndTryClaim(
                            delegate { postClaimSignals.TakePending(); },
                            postClaimTracker.CaptureLatestConnectionObservation,
                            delegate(TsmStandardConnectionSignalEventArgs observation)
                            {
                                TsmStandardConnectionSignalReplay.Apply(
                                    postClaimRecovery,
                                    observation);
                            },
                            delegate { return postClaimTracker.CurrentProtocolOrder; },
                            delegate { return postClaimRecovery.IsRestartInProgress; },
                            postClaimTracker.TryClaimAutomaticStop);
                    },
                    delegate
                    {
                        // 실제 tryStop 호출 직전 callback: claim 뒤 신호이므로 이번 Stop은
                        // 취소하지 않고 새 Start 경계에서 이전 세션 신호로 폐기한다.
                        postClaimEvidence = postClaimTracker.ObserveUsableSession(
                            startedAt.Add(TsmStandardPassiveReconnectRecovery.RecoveryGracePeriod));
                        postClaimSignals.RecordUsableSession(postClaimSource, postClaimEvidence);
                        postClaimStopCalls++;
                        return true;
                    },
                    delegate
                    {
                        var startBoundary = postClaimTracker.BeginStartObservation();
                        postClaimSignals.DiscardThrough(postClaimSource, startBoundary);
                        postClaimStartCalls++;
                        return true;
                    }),
                "a signal linearized after the Stop claim proceeds through Stop and Start");
            AssertEqual(1, postClaimStopCalls, "post-claim signal still calls native Stop once");
            AssertEqual(1, postClaimStartCalls, "post-claim signal still calls native Start once");
            AssertEqual(0, postClaimSignals.TakePending().Count,
                "new Start boundary discards the post-claim old-session signal");
            AssertTrue(postClaimEvidence != null, "post-claim hook produced current-session evidence");

            var cleanSession = new TsmStandardPassiveReconnectRecovery();
            cleanSession.StartMonitoring(true);
            cleanSession.OnConnectedChanged(true, false, startedAt.AddSeconds(-1));
            cleanSession.OnConnectedChanged(false, false, startedAt);
            AssertFalse(
                cleanSession.CancelDirtyRestartForUsableSession(),
                "S6F12 cancellation is limited to dirty online disconnects");
            AssertTrue(cleanSession.IsPending, "clean listener recovery remains probe-driven");

            var stopCalls = 0;
            var startCalls = 0;
            AssertFalse(
                TsmStandardSecsGemRestartPolicy.TryRestart(
                    delegate { stopCalls++; return false; },
                    delegate { startCalls++; return true; }),
                "failed native Stop must fail restart");
            AssertEqual(1, stopCalls, "native Stop call count after failure");
            AssertEqual(0, startCalls, "native Start must not run after failed Stop");

            AssertFalse(
                TsmStandardSecsGemRestartPolicy.TryRestart(
                    delegate { stopCalls++; return true; },
                    delegate { startCalls++; return false; }),
                "failed native Start must fail restart");
            AssertEqual(2, stopCalls, "native Stop call count before failed Start");
            AssertEqual(1, startCalls, "native Start call count after successful Stop");

            AssertTrue(
                TsmStandardSecsGemRestartPolicy.TryRestart(
                    delegate { stopCalls++; return true; },
                    delegate { startCalls++; return true; }),
                "restart succeeds only when native Stop and Start both succeed");
            AssertEqual(3, stopCalls, "native Stop total call count");
            AssertEqual(2, startCalls, "native Start total call count");

            AssertTrue(
                TsmStandardSecsGemRestartPolicy.RequiresStartupRetryAfterManualFailure(
                    false,
                    true,
                    false),
                "manual Stop success followed by Start failure must use startup retry");
            AssertFalse(
                TsmStandardSecsGemRestartPolicy.RequiresStartupRetryAfterManualFailure(
                    false,
                    false,
                    false),
                "manual Stop failure must preserve the existing protocol");
            AssertFalse(
                TsmStandardSecsGemRestartPolicy.RequiresStartupRetryAfterManualFailure(
                    true,
                    true,
                    false),
                "automatic restart failure remains owned by passive recovery");

            object stoppedManualProtocol = new object();
            var stoppedManualCandidate = stoppedManualProtocol;
            var stoppedManualDisposeCalls = 0;
            var stoppedManualRetry = new TsmStandardSecsGemStartupRetry();
            if (TsmStandardSecsGemRestartPolicy.RequiresStartupRetryAfterManualFailure(false, true, false))
            {
                TsmStandardSecsGemStartupPolicy.ReleaseFailedStart(
                    ref stoppedManualProtocol,
                    stoppedManualCandidate,
                    delegate { stoppedManualDisposeCalls++; },
                    delegate { });
                stoppedManualRetry.Schedule(startedAt);
            }
            AssertTrue(
                stoppedManualProtocol == null,
                "manual Start failure releases the stopped protocol ownership before retry");
            AssertEqual(1, stoppedManualDisposeCalls, "manual Start failure protocol dispose count");
            AssertFalse(
                stoppedManualRetry.TryClaim(
                    startedAt.Add(TsmStandardSecsGemStartupRetry.RetryCooldown).AddMilliseconds(-1)),
                "manual Start failure retry observes the startup cooldown");
            AssertTrue(
                stoppedManualRetry.TryClaim(startedAt.Add(TsmStandardSecsGemStartupRetry.RetryCooldown)),
                "manual Start failure becomes retryable after the startup cooldown");

            AssertEqual(
                TsmStandardListenerProbeState.Unknown,
                TsmStandardPassiveListenerProbe.Check("invalid-ip", 5000),
                "invalid configured endpoint must not trigger recovery");
            var listener = new TcpListener(IPAddress.Loopback, 0);
            try
            {
                listener.Start();
                var endpoint = (IPEndPoint)listener.LocalEndpoint;
                AssertEqual(
                    TsmStandardListenerProbeState.Listening,
                    TsmStandardPassiveListenerProbe.Check(endpoint.Address.ToString(), endpoint.Port),
                    "listener probe must use the configured endpoint");
            }
            finally
            {
                listener.Stop();
            }

            var stopped = new TsmStandardPassiveReconnectRecovery();
            stopped.StartMonitoring(true);
            stopped.StopMonitoring();
            stopped.OnConnectedChanged(false, true, startedAt);
            AssertFalse(stopped.IsPending, "shutdown callbacks must be ignored");
        }

        private static void ValidatePcbReportingModes()
        {
            AssertTrue(
                TsmStandardSecsGemPolicy.PcbLoadConfirmWaitTimeoutMs > TsmStandardSecsGemPolicy.PcbLoadConfirmPollMs,
                "PCB load confirm wait must have a finite timeout longer than its poll interval");
            AssertEqual(PcbReportMode.CountOnly, CFG.NormalizePcbReportMode((PcbReportMode)99), "unknown PCB report mode fallback");
            AssertFalse(GemProtocol.BuildPcbLoadTemperatureSnapshotReportLine().Contains("1100,"), "count-only LOAD report keeps the legacy schema");
            AssertFalse(GemProtocol.BuildPcbUnloadTemperatureSnapshotReportLine().Contains("1101,"), "count-only UNLOAD report keeps the legacy schema");
            AssertTrue(GemProtocol.BuildPcbLoadTemperatureSnapshotReportLine(true).StartsWith("REPORT[1005]=1100,"), "ID-required LOAD report includes PCB ID");
            AssertTrue(GemProtocol.BuildPcbUnloadTemperatureSnapshotReportLine(true).StartsWith("REPORT[1007]=1101,"), "ID-required UNLOAD report includes PCB ID");

            var changes = GemProtocol.GetLaneCountChanges(
                new[] { 1, 4 },
                new[] { 4, 2 },
                TsmStandardSecsGemPolicy.LaneCount)
                .Select(item => item.Key + ":" + item.Value)
                .ToArray();
            AssertSequenceEqual(new[] { "1:3", "2:-2" }, changes, "signed PCB count deltas");

            var loadedAt = new DateTime(2026, 8, 10, 12, 0, 0, DateTimeKind.Local);
            var normal = new PcbEventCorrelation();
            var pcbA = CreatePcb("A", 1, 1, loadedAt);
            AssertEqual(0, normal.ObserveLoaded(pcbA, "A").Loads.Count, "PCB object alone must not report LOAD");
            AssertSequenceEqual(new[] { "A" }, normal.ApplyInputCount(1, 0, 1, loadedAt).Loads.Select(item => item.PcbId), "ID-required LOAD A");
            AssertSequenceEqual(new[] { "A" }, normal.ApplyOutputCount(1, 0, 1, loadedAt.AddSeconds(30)).Unloads.Select(item => item.PcbId), "ID-required UNLOAD A");
            AssertEqual(0, normal.ObserveUnloaded(pcbA.ToCopy(), "A").UnmatchedCount, "completed PCB callback dedupe");

            var countFirst = new PcbEventCorrelation();
            AssertEqual(0, countFirst.ApplyInputCount(1, 0, 1, loadedAt).Loads.Count, "blank ID must hold LOAD");
            AssertEqual(0, countFirst.ApplyOutputCount(1, 0, 1, loadedAt.AddSeconds(30)).Unloads.Count, "blank ID must hold UNLOAD");
            var lateIdentity = countFirst.ObserveLoaded(CreatePcb("B", 1, 1, loadedAt), "B");
            AssertSequenceEqual(new[] { "B" }, lateIdentity.Loads.Select(item => item.PcbId), "late ID releases LOAD");
            AssertSequenceEqual(new[] { "B" }, lateIdentity.Unloads.Select(item => item.PcbId), "late ID releases UNLOAD");

            var staged = new PcbEventCorrelation();
            var stagedGeneration = staged.GetIdentityGeneration(1);
            AssertTrue(staged.StageIdentity(1, "STAGED").IdentityStagedForInput, "pre-input ID starts an input monitor");
            AssertTrue(staged.IsStagedIdentityPending(1, "STAGED", stagedGeneration), "staged ID remains pending before input count");
            AssertEqual(2, staged.StageIdentity(1, "SECOND").AmbiguousIdentityCount, "second pre-input ID must not overwrite latest lane identity");
            AssertSequenceEqual(new[] { "STAGED" }, staged.ApplyInputCount(1, 0, 1, loadedAt).Loads.Select(item => item.PcbId), "pre-input staged ID");
            AssertFalse(staged.IsStagedIdentityPending(1, "STAGED", stagedGeneration), "input count completes the staged ID monitor");

            var stagedAfterCount = new PcbEventCorrelation();
            stagedAfterCount.ApplyInputCount(1, 0, 1, loadedAt);
            var attachedAfterCount = stagedAfterCount.StageIdentity(1, "LATE-STAGED");
            AssertTrue(attachedAfterCount.IdentityAttachedToExistingSlot, "late ID belongs to the existing input slot");
            AssertSequenceEqual(new[] { "LATE-STAGED" }, attachedAfterCount.Loads.Select(item => item.PcbId), "late staged ID releases existing LOAD");

            var ambiguous = new PcbEventCorrelation();
            ambiguous.ApplyInputCount(1, 0, 2, loadedAt);
            AssertEqual(2, ambiguous.StageIdentity(1, "AMBIGUOUS").AmbiguousIdentityCount, "lane-only ID ambiguity");
            AssertSequenceEqual(new[] { "B2" }, ambiguous.ObserveLoaded(CreatePcb("B2", 1, 2, loadedAt.AddSeconds(1)), "B2").Loads.Select(item => item.PcbId), "exact second-slot ID is independent");
            AssertSequenceEqual(new[] { "A1" }, ambiguous.ObserveLoaded(CreatePcb("A1", 1, 1, loadedAt), "A1").Loads.Select(item => item.PcbId), "exact first-slot late ID");

            var duplicate = new PcbEventCorrelation();
            duplicate.StageIdentity(1, "DUP");
            AssertEqual(1, duplicate.StageIdentity(1, " dup ").DuplicateIdentityCount, "duplicate staged ID");
            AssertSequenceEqual(new[] { "DUP" }, duplicate.ApplyInputCount(1, 0, 1, loadedAt).Loads.Select(item => item.PcbId), "first duplicate ID load");
            AssertEqual(1, duplicate.StageIdentity(1, "DUP").DuplicateIdentityCount, "duplicate active ID");

            var whitespace = new PcbEventCorrelation();
            AssertEqual(1, whitespace.StageIdentity(1, "   ").UnmatchedCount, "whitespace staged ID");
            whitespace.ObserveLoaded(CreatePcb("   ", 1, 1, loadedAt), "   ");
            AssertEqual(0, whitespace.ApplyInputCount(1, 0, 1, loadedAt).Loads.Count, "whitespace PCB ID must wait");

            var conflict = new PcbEventCorrelation();
            conflict.StageIdentity(1, "A");
            conflict.ApplyInputCount(1, 0, 1, loadedAt);
            AssertEqual(1, conflict.ObserveLoaded(CreatePcb("B", 1, 1, loadedAt), "B").ConflictingIdentityCount, "conflicting PCB metadata");
            AssertEqual(0, conflict.ApplyOutputCount(1, 0, 1, loadedAt.AddSeconds(30)).Unloads.Count, "conflicting ID must not unload");

            var reset = new PcbEventCorrelation();
            var resetGeneration = reset.GetIdentityGeneration(1);
            reset.ApplyInputCount(1, 0, 1, loadedAt);
            reset.ApplyInputCount(1, 1, 0, loadedAt.AddSeconds(10));
            AssertEqual(1, reset.StageIdentity(1, "OLD-STAGE", resetGeneration).DiscardedCount, "old identity after counter reset");
            reset.ApplyInputCount(1, 0, 1, loadedAt.AddSeconds(11));
            AssertEqual(1, reset.ObserveLoaded(CreatePcb("OLD", 1, 1, loadedAt), "OLD").DiscardedCount, "old callback after counter reset");
            AssertSequenceEqual(new[] { "NEW" }, reset.ObserveLoaded(CreatePcb("NEW", 1, 1, loadedAt.AddSeconds(11)), "NEW").Loads.Select(item => item.PcbId), "new epoch ID");

            var resetWithOldPcb = new PcbEventCorrelation();
            resetWithOldPcb.ObserveLoaded(CreatePcb(string.Empty, 1, 5, loadedAt), string.Empty);
            resetWithOldPcb.ApplyInputCount(1, 4, 5, loadedAt);
            resetWithOldPcb.ApplyInputCount(1, 5, 0, loadedAt.AddSeconds(10));
            var newEpochIdentity = resetWithOldPcb.StageIdentity(1, "NEW-EPOCH");
            AssertFalse(newEpochIdentity.IdentityAttachedToExistingSlot, "new generation ID must not attach to an old-epoch PCB");
            AssertSequenceEqual(new[] { "NEW-EPOCH" }, resetWithOldPcb.ApplyInputCount(1, 0, 1, loadedAt.AddSeconds(11)).Loads.Select(item => item.PcbId), "new generation ID belongs to the new input slot");

            var outputFirst = new PcbEventCorrelation();
            AssertEqual(1, outputFirst.ApplyOutputCount(1, 0, 1, loadedAt).UnmatchedCount, "unmatched output retained");
            outputFirst.StageIdentity(1, "LATE");
            outputFirst.ApplyInputCount(1, 0, 1, loadedAt.AddSeconds(1));
            AssertSequenceEqual(new[] { "LATE" }, outputFirst.ApplyOutputCount(1, 1, 2, loadedAt.AddSeconds(30)).Unloads.Select(item => item.PcbId), "future output must use its own count");
            AssertTrue(outputFirst.GetPendingCount() > 0, "unmatched output requires reconciliation");

            var unloadFallback = new PcbEventCorrelation();
            unloadFallback.ApplyInputCount(1, 0, 1, loadedAt);
            unloadFallback.ApplyOutputCount(1, 0, 1, loadedAt.AddSeconds(30));
            var recovered = unloadFallback.ObserveUnloaded(CreatePcb("RECOVER", 1, 1, loadedAt), "RECOVER");
            AssertSequenceEqual(new[] { "RECOVER" }, recovered.Loads.Select(item => item.PcbId), "unload object recovers LOAD identity");
            AssertSequenceEqual(new[] { "RECOVER" }, recovered.Unloads.Select(item => item.PcbId), "unload object recovers UNLOAD identity");

            var seeded = new PcbEventCorrelation();
            seeded.SeedLoaded(CreatePcb(string.Empty, 1, 1, loadedAt), string.Empty);
            seeded.StageIdentity(1, "SEEDED");
            var seededOut = seeded.ApplyOutputCount(1, 0, 1, loadedAt.AddSeconds(30));
            AssertEqual(0, seededOut.Loads.Count, "startup seed must not repeat LOAD");
            AssertSequenceEqual(new[] { "SEEDED" }, seededOut.Unloads.Select(item => item.PcbId), "blank startup seed accepts late ID");

            var observedConflict = new PcbEventCorrelation();
            observedConflict.ObserveLoaded(CreatePcb("A", 1, 1, loadedAt), "A");
            AssertEqual(1, observedConflict.ObserveLoaded(CreatePcb("B", 1, 1, loadedAt.AddTicks(1)), "B").ConflictingIdentityCount, "same input count object conflict");
            AssertEqual(0, observedConflict.ApplyInputCount(1, 0, 1, loadedAt).Loads.Count, "conflicting observed object must not report");

            var stagedOrderConflict = new PcbEventCorrelation();
            stagedOrderConflict.StageIdentity(1, "A");
            stagedOrderConflict.StageIdentity(1, "B");
            stagedOrderConflict.ObserveLoaded(CreatePcb("B", 1, 1, loadedAt), "B");
            AssertEqual(0, stagedOrderConflict.ApplyInputCount(1, 0, 3, loadedAt).Loads.Count, "staged order conflict must not shift IDs");

            var crossLaneDuplicate = new PcbEventCorrelation();
            crossLaneDuplicate.StageIdentity(1, "GLOBAL");
            AssertEqual(1, crossLaneDuplicate.StageIdentity(2, "global").DuplicateIdentityCount, "active ID is unique across lanes");

            var cleared = new PcbEventCorrelation();
            var stale = CreatePcb("OLD", 1, 1, DateTime.Now.AddMinutes(-1));
            cleared.ObserveLoaded(stale, "OLD");
            var staleGeneration = cleared.GetIdentityGeneration(1);
            cleared.Clear();
            AssertEqual(1, cleared.ObserveLoaded(stale, "OLD").DiscardedCount, "late callback after clear");
            AssertEqual(1, cleared.StageIdentity(1, "OLD", staleGeneration).DiscardedCount, "late identity after clear");
            var fresh = CreatePcb("NEW", 1, 1, DateTime.Now.AddSeconds(1));
            cleared.ObserveLoaded(fresh, "NEW");
            AssertSequenceEqual(new[] { "NEW" }, cleared.ApplyInputCount(1, 0, 1, DateTime.Now).Loads.Select(item => item.PcbId), "new generation after clear");

            var cycle = new PcbCycleTimeTracker();
            cycle.AddInputs(1, 2, loadedAt);
            AssertSequenceEqual(new[] { loadedAt.ToString("O") }, cycle.TakeOutputs(1, 1).Select(x => x.ToString("O")), "count-only cycle FIFO");
            AssertEqual(1, cycle.GetPendingCount(), "count-only pending cycle");
            AssertEqual(1, cycle.Clear(), "count-only cycle clear");
            AssertEqual(DateTime.MinValue, cycle.TakeOutputs(1, 1)[0], "count-only missing cycle fallback");
            cycle.AddInputs(1, 1, loadedAt);
            AssertEqual(0, cycle.GetPendingCount(), "late input consumes unmatched output credit");
            AssertEqual(DateTime.MinValue, cycle.TakeOutputs(1, 1)[0], "next output must not steal late input cycle");

            var laneState = new PcbLoadLaneState(1);
            var waitSequence = laneState.BeginWait(new BarcodeInfo { Barcode = "VALUE", LaneNo = 1 }, 7);
            AssertTrue(laneState.IsSameBarcode(new BarcodeInfo { Barcode = " value ", LaneNo = 1 }), "barcode duplicate uses value equality");
            AssertFalse(laneState.CanReceiveConfirm(new PcbLoadConfirmInfo { LaneNo = "2", PcbId = "VALUE" }), "Host confirm lane must match");
            AssertFalse(laneState.CanReceiveConfirm(new PcbLoadConfirmInfo { LaneNo = "1", PcbId = "OTHER" }), "Host confirm PCB ID must match");
            AssertTrue(laneState.TryReceiveConfirm(new PcbLoadConfirmInfo { LaneNo = "1", PcbId = string.Empty }), "lane-only Host confirm may use the scanned ID");
            laneState.Reset();
            AssertFalse(laneState.IsCurrent(waitSequence), "clear cancels pending barcode wait");

            var sameIdLane1 = new PcbLoadLaneState(1);
            var sameIdLane2 = new PcbLoadLaneState(2);
            sameIdLane1.BeginWait(new BarcodeInfo { Barcode = "SAME", LaneNo = 1 }, 8);
            sameIdLane2.BeginWait(new BarcodeInfo { Barcode = "SAME", LaneNo = 2 }, 9);
            var idOnlyConfirm = new PcbLoadConfirmInfo { PcbId = "SAME" };
            AssertEqual(2, new[] { sameIdLane1, sameIdLane2 }.Count(x => x.CanReceiveConfirm(idOnlyConfirm)), "ID-only Host confirm ambiguity must be detectable before mutation");
        }

        private static PCBInfo CreatePcb(string pcbId, int laneNo, int inputCount, DateTime loadedTime)
        {
            return new PCBInfo
            {
                Barcode = pcbId,
                LaneNo = laneNo,
                InputCount = inputCount,
                LoadedTime = loadedTime,
            };
        }

        private static void ValidateCanonicalRemoteCommands()
        {
            var registered = GemProtocol.GetRegisteredRemoteCommands().ToArray();
            var enumValues = typeof(Rcmd)
                .GetAllCustomAttributes<StringValueAttribute>()
                .Select(item => item.StringValue)
                .ToArray();

            AssertSequenceEqual(TsmStandardSecsGemPolicy.CanonicalRemoteCommands, registered, "registered RCMD list");
            AssertContainsAll(TsmStandardSecsGemPolicy.CanonicalRemoteCommands, enumValues, "canonical RCMD enum retention");
            AssertEqual(TsmStandardSecsGemPolicy.RcmdStart, GemProtocol.NormalizeRemoteCommand("START"), "canonical START");
            AssertEqual(TsmStandardSecsGemPolicy.RcmdAutoStop, GemProtocol.NormalizeRemoteCommand("AUTOSTOP"), "canonical AUTOSTOP");
            AssertEqual(TsmStandardSecsGemPolicy.RcmdPpSelect, GemProtocol.NormalizeRemoteCommand("PP_SELECT"), "canonical PP_SELECT");
            AssertEqual("PPSELECT", GemProtocol.NormalizeRemoteCommand("PPSELECT"), "PPSELECT alias must remain unsupported");
            AssertEqual("PP-SELECT", GemProtocol.NormalizeRemoteCommand("PP-SELECT"), "PP-SELECT alias must remain unsupported");
            AssertFalse(registered.Contains(TsmStandardSecsGemPolicy.RcmdAuto), "AUTO must not be registered");
            AssertFalse(registered.Contains(TsmStandardSecsGemPolicy.RcmdStop), "STOP must not be registered");
            AssertFalse(registered.Contains(TsmStandardSecsGemPolicy.RcmdManual), "MANUAL must not be registered");
            AssertFalse(registered.Contains(TsmStandardSecsGemPolicy.RcmdPcbLoadConfirm), "PCB_LOAD_CONFIRM must not be registered");
            AssertFalse(registered.Contains(TsmStandardSecsGemPolicy.RcmdControlMode), "CONTROL_MODE must not be registered");
        }

        private static void ValidateDocumentIds()
        {
            AssertSetEqual(new[]
            {
                1000, 1001, 1002, 1003, 1004, 1005, 1006,
                1007, 1009, 1010, 1011, 1012, 1013
            }, typeof(Ceid).GetAllCustomAttributes<CeidAttribute>()
                .Where(item => TsmStandardSecsGemPolicy.IsDefaultActiveCeid(item.ID))
                .Select(item => item.ID), "active CEID Appendix C");

            AssertSetEqual(new[]
            {
                9000, 9001, 9002, 9005, 9006, 9007, 9008, 9009, 9010,
                9011, 9012, 9013, 9014, 9015, 9016, 9017, 9018, 9019,
                9020, 9023, 9024, 9025, 9026, 9027, 9028, 9029, 9030,
                9031, 9033, 9034, 9037, 9038, 9039, 9040, 9041
            }, typeof(Alid).GetAllCustomAttributes<AlidAttribute>()
                .Where(item => TsmStandardSecsGemPolicy.IsDefaultActiveAlid(item.ID))
                .Select(item => item.ID), "active ALID Appendix F");
            AssertFalse(TsmStandardSecsGemPolicy.IsDefaultActiveAlid(9003), "conveyor width alarm must not be registered for mesh conveyor field scope");
            AssertFalse(TsmStandardSecsGemPolicy.IsDefaultActiveAlid(9004), "anti-conveyor width alarm must not be registered for mesh conveyor field scope");
            AssertFalse(TsmStandardSecsGemPolicy.IsDefaultActiveAlid(9021), "RPPM alarm must not be registered when RPPM is not installed");
            AssertFalse(TsmStandardSecsGemPolicy.IsDefaultActiveAlid(9022), "conveyor width range alarm must not be registered for mesh conveyor field scope");
            AssertTrue(TsmStandardSecsGemPolicy.IsDefaultActiveAlid(9025), "RTPM alarm should remain registered because RTPM exists at the site");
            AssertFalse(TsmStandardSecsGemPolicy.IsDefaultActiveAlid(9032), "scanner alarm must not be registered while barcode/scanner interface is unused");
            AssertFalse(TsmStandardSecsGemPolicy.IsDefaultActiveAlid(9035), "barcode alarm must not be registered while barcode/scanner interface is unused");
            AssertFalse(TsmStandardSecsGemPolicy.IsDefaultActiveAlid(9036), "scanner alarm must not be registered while barcode/scanner interface is unused");

            AssertSetEqual(new[]
            {
                3001, 3002, 3003, 3005, 3006, 3007, 3008,
                3009, 3010, 3011, 3012, 3103
            }, typeof(Ecid).GetAllCustomAttributes<EcidAttribute>()
                .Where(item => TsmStandardSecsGemPolicy.IsDefaultActiveEcid(item.ID))
                .Select(item => item.ID), "active ECID Appendix E");

            var svids = typeof(Svid)
                .GetAllCustomAttributes<SvidAttribute>()
                .Where(item => TsmStandardSecsGemPolicy.IsDefaultActiveSvid(item.ID))
                .Select(item => item.ID)
                .ToArray();
            AssertSetEqual(BuildExpectedSvidIds(), svids, "active SVID Appendix B");
            AssertFalse(svids.Contains(1222), "TRACE DATA TIME must not be registered for current TsmStandardSecsGem Host scope");
            AssertFalse(svids.Contains(3040), "SMEMA LOAD ENABLE must not be registered without field PLC block/release support");
            AssertFalse(svids.Contains(3041), "SMEMA UNLOAD READY must not be registered without field PLC block/release support");
            AssertFalse(svids.Any(item => item >= TsmStandardSecsGemPolicy.RppmSvidStart && item <= TsmStandardSecsGemPolicy.RppmSvidEnd), "RPPM SVIDs must not be registered for current TsmStandardSecsGem scope");
            AssertFalse(svids.Any(item => item >= TsmStandardSecsGemPolicy.RtpmSvidStart && item <= TsmStandardSecsGemPolicy.RtpmSvidEnd), "RTPM detail SVIDs must not be registered for current TsmStandardSecsGem scope");
        }

        private static void ValidateEquipmentStatusModel()
        {
            AssertEqual(1, (int)EEquipmentState.Down, "EQP STATUS Down");
            AssertEqual(2, (int)EEquipmentState.Idle, "EQP STATUS Idle");
            AssertEqual(4, (int)EEquipmentState.Running, "EQP STATUS Run");
            AssertSequenceEqual(new[]
            {
                "Down",
                "Idle",
                "Running",
            }, Enum.GetNames(typeof(EEquipmentState)), "EQP STATUS Appendix B enum list");
        }

        private static void ValidateEquipmentStatusResolver()
        {
            AssertEqual(
                EEquipmentState.Down,
                GemProtocol.ResolveEquipmentStateForReport(true, true),
                "critical alarm must override PCB presence and report EQP STATUS Down");
            AssertEqual(
                EEquipmentState.Running,
                GemProtocol.ResolveEquipmentStateForReport(true, false),
                "PCB in oven should report EQP STATUS Run regardless of operation mode");
            AssertEqual(
                EEquipmentState.Idle,
                GemProtocol.ResolveEquipmentStateForReport(false, false),
                "no PCB and no critical alarm should report EQP STATUS Idle");
            AssertEqual(
                EEquipmentState.Down,
                GemProtocol.ResolveEquipmentStateForReport(false, true),
                "critical alarm without PCB should report EQP STATUS Down");

            AssertFalse(GemProtocol.IsDownAlarmLevel(ALARM_LEVEL.DISABLE), "disabled alarm level must not report Down");
            AssertFalse(GemProtocol.IsDownAlarmLevel(ALARM_LEVEL.LV1), "notification alarm level must not report Down");
            AssertFalse(GemProtocol.IsDownAlarmLevel(ALARM_LEVEL.LV2), "warning alarm level must not report Down");
            AssertTrue(GemProtocol.IsDownAlarmLevel(ALARM_LEVEL.LV3), "critical warning must report Down");
            AssertTrue(GemProtocol.IsDownAlarmLevel(ALARM_LEVEL.LV4), "critical alarm must report Down");

            AssertTrue(
                TsmStandardDownAlarmPolicy.IsDownAlarm(10, ALARM_LEVEL.LV1, true, false, null),
                "LV1 should report Down when the optional LV1 policy is enabled");
            AssertTrue(
                TsmStandardDownAlarmPolicy.IsDownAlarm(11, ALARM_LEVEL.LV2, false, true, null),
                "LV2 should report Down when the optional LV2 policy is enabled");
            AssertFalse(
                TsmStandardDownAlarmPolicy.IsDownAlarm(12, ALARM_LEVEL.LV2, false, false, null),
                "LV2 should preserve the current non-Down baseline by default");
            AssertTrue(
                TsmStandardDownAlarmPolicy.IsDownAlarm(12, ALARM_LEVEL.LV2, false, false, new[] { 12 }),
                "an explicitly selected source alarm ID should report Down regardless of its MMI level");
            AssertFalse(
                TsmStandardDownAlarmPolicy.IsDownAlarm(13, ALARM_LEVEL.LV2, false, false, new[] { 12 }),
                "an unrelated source alarm ID must not report Down");
            AssertEqual(
                "1,3",
                string.Join(",", TsmStandardDownAlarmPolicy.NormalizeAdditionalAlarmIds(new[] { 3, 1, 3, -1 })),
                "additional Down alarm IDs should be unique, sorted, and non-negative");
        }

        private static void ValidateTimeSetPolicy()
        {
            AssertEqual((byte)0x01, TsmStandardSecsGemPolicy.TimeSetRejectedTiack, "S2F32 TIACK rejected value");
        }

        private static void ValidatePcbLoadConfirmParser()
        {
            var minimal = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TsmStandardSecsGemPolicy.CpConfirmFlag, TsmStandardSecsGemPolicy.ConfirmAccept },
            };

            var minimalAccepted = GemProtocol.BuildPcbLoadConfirmInfo(minimal, lane => lane >= 1 && lane <= TsmStandardSecsGemPolicy.LaneCount);
            AssertFalse(minimalAccepted.HasParameterError, "minimal PCB_LOAD_CONFIRM should pass");
            AssertEqual(TsmStandardSecsGemPolicy.ConfirmAccept, minimalAccepted.Info.ConfirmFlag, "minimal CONFIRM_FLAG parse");
            AssertEqual(string.Empty, minimalAccepted.Info.LaneNo ?? string.Empty, "LANE should be optional");

            var valid = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TsmStandardSecsGemPolicy.CpConfirmFlag, TsmStandardSecsGemPolicy.ConfirmAccept },
                { TsmStandardSecsGemPolicy.CpPcbId, "PCB-001" },
                { TsmStandardSecsGemPolicy.CpLotId, "LOT-001" },
                { TsmStandardSecsGemPolicy.CpRecipeName, @"C:\TSM\Job\RCP-001.tsm" },
                { TsmStandardSecsGemPolicy.CpLane, "1" },
                { TsmStandardSecsGemPolicy.CpOperId, "OP" },
                { TsmStandardSecsGemPolicy.CpProdId, "PROD" },
                { TsmStandardSecsGemPolicy.CpConfirmMsg, "OK" },
            };

            var accepted = GemProtocol.BuildPcbLoadConfirmInfo(valid, lane => lane >= 1 && lane <= TsmStandardSecsGemPolicy.LaneCount);
            AssertFalse(accepted.HasParameterError, "valid PCB_LOAD_CONFIRM should pass");
            AssertEqual("PCB-001", accepted.Info.PcbId, "PCB_ID parse");
            AssertEqual("LOT-001", accepted.Info.LotId, "LOT_ID parse");
            AssertEqual("RCP-001", accepted.Info.RecipeName, "RECIPE_NAME parse");
            AssertEqual(TsmStandardSecsGemPolicy.ConfirmAccept, accepted.Info.ConfirmFlag, "CONFIRM_FLAG parse");

            var lotIdAsRecipe = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TsmStandardSecsGemPolicy.CpConfirmFlag, TsmStandardSecsGemPolicy.ConfirmAccept },
                { TsmStandardSecsGemPolicy.CpLotId, @"C:\TSM\Job\TsmStandardSecsGem PCB 060703.tsm" },
                { TsmStandardSecsGemPolicy.CpLane, "1" },
            };

            var lotIdAsRecipeResult = GemProtocol.BuildPcbLoadConfirmInfo(lotIdAsRecipe, lane => lane >= 1 && lane <= TsmStandardSecsGemPolicy.LaneCount);
            AssertFalse(lotIdAsRecipeResult.HasParameterError, "LOT_ID-as-recipe PCB_LOAD_CONFIRM should pass");
            AssertEqual(@"C:\TSM\Job\TsmStandardSecsGem PCB 060703.tsm", lotIdAsRecipeResult.Info.LotId, "LOT_ID raw value should be preserved");
            AssertEqual("TsmStandardSecsGem PCB 060703", lotIdAsRecipeResult.Info.RecipeName, "LOT_ID should be accepted as recipe name when RECIPE_NAME is omitted");
            AssertEqual(TsmStandardSecsGemPolicy.CpLotId, lotIdAsRecipeResult.RecipeKey, "LOT_ID should be used as recipe validation key");

            var missingOptional = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TsmStandardSecsGemPolicy.CpConfirmFlag, TsmStandardSecsGemPolicy.ConfirmAccept },
                { TsmStandardSecsGemPolicy.CpPcbId, "PCB-001" },
            };

            var missingOptionalResult = GemProtocol.BuildPcbLoadConfirmInfo(missingOptional, lane => lane >= 1 && lane <= TsmStandardSecsGemPolicy.LaneCount);
            AssertFalse(missingOptionalResult.HasParameterError, "optional PCB_LOAD_CONFIRM values may be omitted");

            var missingConfirmFlag = new Dictionary<string, string>(valid, StringComparer.OrdinalIgnoreCase);
            missingConfirmFlag.Remove(TsmStandardSecsGemPolicy.CpConfirmFlag);
            var missingConfirmResult = GemProtocol.BuildPcbLoadConfirmInfo(missingConfirmFlag, lane => lane >= 1 && lane <= TsmStandardSecsGemPolicy.LaneCount);
            AssertTrue(missingConfirmResult.HasParameterError, "missing CONFIRM_FLAG should fail");
            AssertEqual(CPACK.IllegalFormatForCpval, missingConfirmResult.Results[TsmStandardSecsGemPolicy.CpConfirmFlag], "missing CONFIRM_FLAG CPACK");

            var invalid = new Dictionary<string, string>(valid, StringComparer.OrdinalIgnoreCase)
            {
                [TsmStandardSecsGemPolicy.CpConfirmFlag] = "MAYBE",
                [TsmStandardSecsGemPolicy.CpLane] = "99",
            };

            var invalidResult = GemProtocol.BuildPcbLoadConfirmInfo(invalid, lane => lane >= 1 && lane <= TsmStandardSecsGemPolicy.LaneCount);
            AssertTrue(invalidResult.HasParameterError, "invalid CPVAL values should fail");
            AssertEqual(CPACK.IllegalValueForCpval, invalidResult.Results[TsmStandardSecsGemPolicy.CpConfirmFlag], "invalid CONFIRM_FLAG CPACK");
            AssertEqual(CPACK.IllegalValueForCpval, invalidResult.Results[TsmStandardSecsGemPolicy.CpLane], "invalid LANE CPACK");

            var emptyOptional = new Dictionary<string, string>(minimal, StringComparer.OrdinalIgnoreCase)
            {
                [TsmStandardSecsGemPolicy.CpPcbId] = string.Empty,
            };
            var emptyOptionalResult = GemProtocol.BuildPcbLoadConfirmInfo(emptyOptional, lane => lane >= 1 && lane <= TsmStandardSecsGemPolicy.LaneCount);
            AssertTrue(emptyOptionalResult.HasParameterError, "empty optional CPVAL should fail when the CPNAME is present");
            AssertEqual(CPACK.IllegalFormatForCpval, emptyOptionalResult.Results[TsmStandardSecsGemPolicy.CpPcbId], "empty PCB_ID CPACK");

            var recipeChangeMissingRecipe = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TsmStandardSecsGemPolicy.CpConfirmFlag, TsmStandardSecsGemPolicy.ConfirmRecipeChange },
            };
            var recipeChangeMissingRecipeResult = GemProtocol.BuildPcbLoadConfirmInfo(recipeChangeMissingRecipe, lane => lane >= 1 && lane <= TsmStandardSecsGemPolicy.LaneCount);
            AssertTrue(recipeChangeMissingRecipeResult.HasParameterError, "recipe change confirm should include RECIPE_NAME");
            AssertEqual(CPACK.IllegalFormatForCpval, recipeChangeMissingRecipeResult.Results[TsmStandardSecsGemPolicy.CpRecipeName], "missing RECIPE_NAME for recipe change CPACK");
        }

        private static void ValidateRecipeNameNormalization()
        {
            AssertEqual("TsmStandardSecsGem PCB 060703", GemProtocol.NormalizeRecipeName(@"C:\TSM\Job\TsmStandardSecsGem PCB 060703.tsm"), "recipe path normalization");
            AssertEqual("TsmStandardSecsGem PCB 060703", GemProtocol.NormalizeRecipeName("TsmStandardSecsGem PCB 060703.tsm"), "recipe extension normalization");
            AssertTrue(GemProtocol.IsSameRecipeName("TsmStandardSecsGem PCB 060703.tsm", "TsmStandardSecsGem PCB 060703"), "recipe compare ignores .tsm extension");
        }

        private static IEnumerable<int> BuildExpectedSvidIds()
        {
            var ids = new List<int>
            {
                1000, 1001, 1002, 1003, 1004, 1005,
                1010, 1011, 1012,
                1110, 1111,
                1200, 1201, 1202,
                1210, 1211, 1212,
                2000, 2100,
                3000, 3001, 3020, 3021, 3030,
                4000, 4001, 4002, 4003, 4100, 4101, 4102, 4103,
            };

            ids.AddRange(Enumerable.Range(2010, 12));
            ids.AddRange(Enumerable.Range(2030, 12));
            ids.AddRange(Enumerable.Range(2050, 4));
            ids.AddRange(Enumerable.Range(2110, 12));
            ids.AddRange(Enumerable.Range(2130, 12));
            ids.AddRange(Enumerable.Range(2150, 4));
            return ids;
        }

        private static void ValidateDefaultHsmsSettings()
        {
            var cfg = new CFG();
            AssertTrue(cfg.ApplyHsmsConnectionSettings, "default HSMS settings should be applied to EZGem");
            AssertTrue(cfg.PassiveMode, "default HSMS mode should be Passive");
            AssertEqual(0, cfg.DeviceID, "default Device ID");
            AssertEqual("127.0.0.1", cfg.IP, "default HSMS IP");
            AssertEqual(5000, cfg.Port, "default HSMS Port");
            AssertEqual(45, cfg.T3, "default T3");
            AssertEqual(10, cfg.T5, "default T5");
            AssertEqual(5, cfg.T6, "default T6");
            AssertEqual(10, cfg.T7, "default T7");
            AssertEqual(5, cfg.T8, "default T8");
            AssertEqual(TsmStandardPlcSmemaOutputMode.None, cfg.PlcSmemaOutputMode, "default PLC SMEMA output mode");
            AssertFalse(cfg.UseExternalBarcodeInterface, "TsmStandardSecsGem barcode interface should be disabled");
            AssertFalse(cfg.UseD1206ScannerRetry, "default D1206.00 scanner retry should be disabled");
            AssertFalse(cfg.EnableTraceDataReadyEvent, "TRACE_DATA_READY setting should be disabled for current TsmStandardSecsGem Host scope");
            AssertFalse(cfg.EnableRestrictedStartCommand, "remote operation mode commands should be disabled by default until approved field procedure test");
            AssertFalse(cfg.RequirePcbLoadConfirm, "MES PCB load confirm must be disabled while barcode and PLC/SMEMA blocking are unavailable");
            AssertFalse(cfg.RequireRecipeVerification, "recipe mismatch must not be used as a load-block condition without field load blocking");
        }

        private static void ValidateSmemaLoadPermissionGuards()
        {
            AssertTrue(
                GemProtocol.CanAcceptHostPcbLoadConfirm(EControlState.Remote, false),
                "Host PCB_LOAD_CONFIRM should be accepted only in Remote/no-alarm state");
            AssertFalse(
                GemProtocol.CanAcceptHostPcbLoadConfirm(EControlState.Local, false),
                "Host PCB_LOAD_CONFIRM must be blocked in Local");
            AssertFalse(
                GemProtocol.CanAcceptHostPcbLoadConfirm(EControlState.Remote, true),
                "Host PCB_LOAD_CONFIRM must be blocked while alarmed");
            AssertTrue(
                GemProtocol.CanAcceptHostOperationCommand(EControlState.Remote, false),
                "Host operation commands should be accepted only in Remote/no-MMI-alarm state");
            AssertFalse(
                GemProtocol.CanAcceptHostOperationCommand(EControlState.Offline, false),
                "Host operation commands must be blocked in Offline");
            AssertFalse(
                GemProtocol.CanAcceptHostOperationCommand(EControlState.Local, false),
                "Host operation commands must be blocked in Local");
            AssertFalse(
                GemProtocol.CanAcceptHostOperationCommand(EControlState.Remote, true),
                "Host operation commands must be blocked while MMI alarmed");

            AssertTrue(
                GemProtocol.CanPulseSmemaLoadPermission(EControlState.Remote, false, true, 1),
                "Host-confirmed lane 1 SMEMA pulse should be allowed in Remote/no-alarm state");
            AssertTrue(
                GemProtocol.CanPulseSmemaLoadPermission(EControlState.Remote, false, true, 3),
                "Host-confirmed lane 3 SMEMA pulse should be allowed by the current TsmStandardSecsGem field contract");
            AssertFalse(
                GemProtocol.CanPulseSmemaLoadPermission(EControlState.Remote, false, true, 4),
                "Host-confirmed lane 4 SMEMA pulse is outside the current TsmStandardSecsGem field contract");
            AssertFalse(
                GemProtocol.CanPulseSmemaLoadPermission(EControlState.Local, false, true, 1),
                "Host-confirmed SMEMA pulse must be blocked in Local");
            AssertTrue(
                GemProtocol.CanPulseSmemaLoadPermission(EControlState.Local, false, false, 1),
                "local-accept SMEMA pulse can be allowed outside Remote");
            AssertFalse(
                GemProtocol.CanPulseSmemaLoadPermission(EControlState.Remote, true, true, 1),
                "SMEMA pulse must be blocked while alarmed");
            AssertFalse(
                GemProtocol.CanPulseSmemaLoadPermission(EControlState.Remote, false, true, 99),
                "SMEMA pulse must be blocked for invalid lane");
        }

        private static void ValidatePlcLoadPermissionOutputMap()
        {
            AssertSequenceEqual(
                new string[0],
                GemProtocol.GetPlcLoadPermissionOutputNames(1, TsmStandardPlcSmemaOutputMode.None),
                "lane 1 default PLC load permission outputs");
            AssertSequenceEqual(
                new[] { "D1206.12 1L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(1, TsmStandardPlcSmemaOutputMode.D1206ToggleOnly),
                "lane 1 D1206 toggle PLC load permission outputs");
            AssertSequenceEqual(
                new[] { "D1206.13 2L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(2, TsmStandardPlcSmemaOutputMode.D1206BlockAndToggle),
                "lane 2 D1206 block/toggle PLC load permission outputs");
            AssertSequenceEqual(
                new[] { "D1206.14 3L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(3, TsmStandardPlcSmemaOutputMode.D1206BlockAndToggle),
                "lane 3 D1206 block/toggle PLC load permission outputs");
            AssertSequenceEqual(
                new string[0],
                GemProtocol.GetPlcLoadPermissionOutputNames(4, TsmStandardPlcSmemaOutputMode.D1206BlockAndToggle),
                "lane 4 PLC load permission outputs are outside the current TsmStandardSecsGem field contract");
            AssertSequenceEqual(
                new[] { "D3602.02 1L Scanner OK", "D1206.12 1L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(1, TsmStandardPlcSmemaOutputMode.StdTsmD3602AndD1206),
                "lane 1 STD_TSM PLC load permission outputs");
            AssertSequenceEqual(
                new[] { "D1206.14 3L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(3, TsmStandardPlcSmemaOutputMode.StdTsmD3602AndD1206),
                "lane 3 STD_TSM fallback PLC load permission outputs");
            AssertSequenceEqual(
                new string[0],
                GemProtocol.GetPlcLoadPermissionOutputNames(99, TsmStandardPlcSmemaOutputMode.D1206ToggleOnly),
                "invalid lane PLC load permission outputs");
        }

        private static void ValidateBasicProcessSnapshotReport()
        {
            var vids = GemProtocol.BuildBasicProcessSnapshotVidCsv()
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            AssertContainsAll(new[]
            {
                3000, 3001,
                3020, 3021,
                4000, 4001, 4002, 4003,
                4100, 4101, 4102, 4103
            }, vids, "basic process snapshot VIDs");
            AssertFalse(vids.Contains(3011), "mesh conveyor field scope must not include conveyor width PV");
        }

        private static void ValidateActiveTemperatureSnapshotReport()
        {
            var vids = GemProtocol.BuildActiveTemperatureSnapshotVidCsv()
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            AssertContainsAll(new[]
            {
                2000, 2100,
                2010, 2021,
                2030, 2041,
                2050, 2053,
                2110, 2121,
                2130, 2141,
                2150, 2153,
            }, vids, "TsmStandardSecsGem field temperature snapshot VIDs");

            AssertFalse(vids.Contains(2022), "inactive heat top zone 13 must not be included in the field snapshot");
            AssertFalse(vids.Contains(2054), "inactive cool zone 05 must not be included in the field snapshot");
        }

        private static void ValidateDefaultEventReports()
        {
            var temperatureVids = GemProtocol.BuildActiveTemperatureSnapshotVidCsv();
            AssertEqual(
                "REPORT[1005]=1110,1010,1000,1001,3000,3020,3021,3030,4000,4001,4002,4100,4101,4102," + temperatureVids,
                GemProtocol.BuildPcbLoadTemperatureSnapshotReportLine(),
                "PCB_LOAD default report");
            AssertEqual(
                "REPORT[1007]=1111,1010,3001,3020,3021,3030,4000,4001,4002,4100,4101,4102," + temperatureVids,
                GemProtocol.BuildPcbUnloadTemperatureSnapshotReportLine(),
                "PCB_UNLOAD default report");
        }

        private static void AssertContainsAll(IEnumerable<int> expected, IEnumerable<int> actual, string name)
        {
            var actualSet = new HashSet<int>(actual);
            var missing = expected.Where(item => !actualSet.Contains(item)).ToArray();
            if (missing.Length > 0)
                throw new InvalidOperationException(name + " missing: " + string.Join(", ", missing));
        }

        private static void AssertContainsAll(IEnumerable<string> expected, IEnumerable<string> actual, string name)
        {
            var actualSet = new HashSet<string>(actual, StringComparer.OrdinalIgnoreCase);
            var missing = expected.Where(item => !actualSet.Contains(item)).ToArray();
            if (missing.Length > 0)
                throw new InvalidOperationException(name + " missing: " + string.Join(", ", missing));
        }

        private static void AssertSetEqual(IEnumerable<int> expected, IEnumerable<int> actual, string name)
        {
            var expectedArray = expected.OrderBy(item => item).ToArray();
            var actualArray = actual.OrderBy(item => item).ToArray();
            if (!expectedArray.SequenceEqual(actualArray))
                throw new InvalidOperationException(name + " mismatch. Expected [" + string.Join(", ", expectedArray) + "], Actual [" + string.Join(", ", actualArray) + "]");
        }

        private static void AssertSequenceEqual(IEnumerable<string> expected, IEnumerable<string> actual, string name)
        {
            var expectedArray = expected.ToArray();
            var actualArray = actual.ToArray();
            if (!expectedArray.SequenceEqual(actualArray))
                throw new InvalidOperationException(name + " mismatch. Expected [" + string.Join(", ", expectedArray) + "], Actual [" + string.Join(", ", actualArray) + "]");
        }

        private static void AssertEqual<T>(T expected, T actual, string name)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new InvalidOperationException(name + " mismatch. Expected [" + expected + "], Actual [" + actual + "]");
        }

        private static void AssertTrue(bool condition, string name)
        {
            if (!condition)
                throw new InvalidOperationException(name);
        }

        private static void AssertFalse(bool condition, string name)
        {
            if (condition)
                throw new InvalidOperationException(name);
        }
    }
}
