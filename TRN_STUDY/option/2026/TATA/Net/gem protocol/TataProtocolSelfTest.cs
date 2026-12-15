using GEM2_TATA;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using TATA.Main;
using TsmSecsGem.PcbReporting;
using TsmReference;

namespace TATA
{
    /// <summary>
    /// TATA SECS/GEM 옵션의 로컬 프로토콜 계약 테스트이다.
    /// Local protocol contract test for the TATA SECS/GEM option.
    /// 검증 기준은 SECS_GEM_Communication.docx이며, 개발 PC에서 확인할 수 있도록
    /// 외부 Host나 실제 장비 의존성을 두지 않는다.
    /// The assertions are based on SECS_GEM_Communication.docx and intentionally avoid
    /// external Host or equipment dependencies so the option can be checked on a developer PC.
    /// </summary>
    public static class TataProtocolSelfTest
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
                writer.WriteLine("TATA protocol self-test passed.");
                return 0;
            }
            catch (Exception ex)
            {
                writer.WriteLine("TATA protocol self-test failed.");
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
            ValidatePcbLoadConfirmParser();
            ValidateRecipeNameNormalization();
            ValidateDefaultHsmsSettings();
            ValidateBasicProcessSnapshotReport();
            ValidateActiveTemperatureSnapshotReport();
            ValidateSmemaLoadPermissionGuards();
            ValidatePlcLoadPermissionOutputMap();
            ValidatePcbReportingModes();
            ValidatePassiveListenerRecovery();
            ValidatePassiveRecoverySynchronization();
            ValidateRecoverySignalBuffer();
            ValidateSecsGemStartupRecovery();
        }

        private static void ValidatePassiveListenerRecovery()
        {
            var now = new DateTime(2026, 9, 3, 0, 0, 0, DateTimeKind.Utc);
            bool? probeResult = false;
            var probeCount = 0;
            string probedAddress = null;
            var probedPort = 0;
            var recovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate(string address, int port)
                {
                    probeCount++;
                    probedAddress = address;
                    probedPort = port;
                    return probeResult;
                },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));

            AssertTrue(GemProtocol.IsNativeOperationSuccessful(0), "native zero result is success");
            AssertFalse(GemProtocol.IsNativeOperationSuccessful(1), "native nonzero result is failure");
            AssertFalse(GemProtocol.IsNativeOperationSuccessful(-1), "native negative result is failure");

            recovery.Configure(false, "10.20.30.40", 5100);
            recovery.OnConnectedChanged(true, true);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(10);
            AssertFalse(recovery.ShouldRestart(), "active HSMS must not use passive listener recovery");

            recovery.Configure(true, "10.20.30.40", 5100);
            recovery.OnConnectedChanged(false, true);
            AssertFalse(recovery.ShouldRestart(), "startup disconnected callback must be ignored");

            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(3);
            AssertFalse(recovery.ShouldRestart(), "normal offline disconnect requires two missing listener probes");
            AssertEqual("10.20.30.40", probedAddress, "listener recovery uses configured IP");
            AssertEqual(5100, probedPort, "listener recovery uses configured port");
            now = now.AddSeconds(1);
            AssertTrue(recovery.ShouldRestart(), "normal offline disconnect restarts after two missing probes");
            AssertFalse(recovery.ShouldRestart(), "only one restart may be in flight per disconnect");
            recovery.OnRestartCompleted(false);
            now = now.AddSeconds(4);
            AssertFalse(recovery.ShouldRestart(), "failed normal recovery observes the five-second cooldown");
            now = now.AddSeconds(1);
            AssertFalse(recovery.ShouldRestart(), "failed normal recovery requires a fresh first missing probe");
            now = now.AddSeconds(1);
            AssertTrue(recovery.ShouldRestart(), "failed normal recovery requires a fresh second missing probe");
            recovery.OnRestartCompleted(true);
            now = now.AddSeconds(10);
            AssertFalse(recovery.ShouldRestart(), "successful restart completes the disconnect recovery");

            probeResult = true;
            recovery.Configure(true, "127.0.0.1", 5200);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(3);
            AssertFalse(recovery.ShouldRestart(), "restored passive listener must not be restarted");

            probeCount = 0;
            recovery.Configure(true, "127.0.0.1", 5300);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            recovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(3);
            AssertTrue(recovery.ShouldRestart(), "online dirty disconnect restarts even after a transient reconnect");
            AssertEqual(0, probeCount, "online dirty disconnect does not depend on listener probe result");
            recovery.OnRestartCompleted(false);
            now = now.AddSeconds(4);
            AssertFalse(recovery.ShouldRestart(), "failed online recovery observes the five-second cooldown");
            now = now.AddSeconds(1);
            AssertTrue(recovery.ShouldRestart(), "failed stop keeps online dirty recovery pending after cooldown");
            recovery.OnRestartCompleted(true);
            AssertFalse(recovery.ShouldRestart(), "successful retry clears online dirty recovery");

            recovery.Configure(true, "127.0.0.1", 5350);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            recovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(3);
            AssertTrue(recovery.ShouldRestart(), "TCP reconnect alone keeps dirty reconnect recovery pending");
            AssertTrue(recovery.IsRestartInFlight, "dirty reconnect should expose the pending automatic restart");
            recovery.OnUsableSessionConfirmed();
            AssertFalse(recovery.IsRestartInFlight, "usable session evidence cancels an automatic restart not yet started");
            AssertFalse(recovery.ShouldRestart(), "usable S6F12 session evidence cancels dirty reconnect recovery");

            probeResult = null;
            recovery.Configure(true, "127.0.0.1", 5400);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(3);
            AssertFalse(recovery.ShouldRestart(), "unknown listener state must not trigger restart");
            now = now.AddSeconds(1);
            AssertFalse(recovery.ShouldRestart(), "unknown listener state remains non-destructive");

            probeResult = false;
            now = now.AddSeconds(1);
            AssertFalse(recovery.ShouldRestart(), "first missing probe after unknown does not restart");
            now = now.AddSeconds(1);
            AssertTrue(recovery.ShouldRestart(), "two consecutive missing probes after unknown restart");
            recovery.OnRestartCompleted(true);
        }

        private static void ValidatePassiveRecoverySynchronization()
        {
            var now = new DateTime(2026, 9, 3, 0, 0, 0, DateTimeKind.Utc);

            var usableSessionRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            usableSessionRecovery.Configure(true, "127.0.0.1", 5500);
            usableSessionRecovery.OnConnectedChanged(true, false);
            usableSessionRecovery.OnConnectedChanged(false, true);
            usableSessionRecovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(3);
            AssertRecoveryEvidenceWinsTimerClaim(
                usableSessionRecovery,
                usableSessionRecovery.OnUsableSessionConfirmed,
                "usable S6F12 session");

            var connectedRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            connectedRecovery.Configure(true, "127.0.0.1", 5600);
            connectedRecovery.OnConnectedChanged(true, false);
            connectedRecovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(3);
            AssertRecoveryEvidenceWinsTimerClaim(
                connectedRecovery,
                delegate { connectedRecovery.OnConnectedChanged(true, false); },
                "connected recovery");
        }

        private static void AssertRecoveryEvidenceWinsTimerClaim(
            TataPassiveListenerRecovery recovery,
            Action confirmRecovery,
            string name)
        {
            var lifecycleSync = new object();
            var evidenceHasGate = new ManualResetEvent(false);
            var releaseEvidence = new ManualResetEvent(false);
            var evidenceExecuted = false;
            Exception evidenceException = null;

            var evidenceThread = new Thread(
                new ThreadStart(
                    delegate
                    {
                        try
                        {
                            evidenceExecuted = TataPassiveRecoverySynchronization.TryExecute(
                                lifecycleSync,
                                delegate
                                {
                                    evidenceHasGate.Set();
                                    if (!releaseEvidence.WaitOne(TimeSpan.FromSeconds(5)))
                                        throw new TimeoutException(name + " test release timeout");
                                    confirmRecovery();
                                });
                        }
                        catch (Exception ex)
                        {
                            evidenceException = ex;
                        }
                    }));
            evidenceThread.IsBackground = true;

            var evidenceEntered = false;
            var evidenceJoined = false;
            var timerEntered = false;
            var restartClaimed = false;
            try
            {
                evidenceThread.Start();
                evidenceEntered = evidenceHasGate.WaitOne(TimeSpan.FromSeconds(5));
                if (evidenceEntered)
                {
                    timerEntered = TataPassiveRecoverySynchronization.TryExecute(
                        lifecycleSync,
                        delegate { restartClaimed = recovery.ShouldRestart(); });
                }
            }
            finally
            {
                releaseEvidence.Set();
                evidenceJoined = evidenceThread.Join(TimeSpan.FromSeconds(5));
                evidenceHasGate.Dispose();
                releaseEvidence.Dispose();
            }

            AssertTrue(evidenceEntered, name + " callback must acquire the lifecycle gate");
            AssertFalse(timerEntered, name + " callback must exclude the timer claim");
            AssertFalse(restartClaimed, name + " callback must prevent an early restart claim");
            AssertTrue(evidenceJoined, name + " callback thread must complete");
            if (evidenceException != null)
                throw new InvalidOperationException(name + " callback failed", evidenceException);
            AssertTrue(evidenceExecuted, name + " callback must execute under the lifecycle gate");

            var postRecoveryRestart = false;
            AssertTrue(
                TataPassiveRecoverySynchronization.TryExecute(
                    lifecycleSync,
                    delegate { postRecoveryRestart = recovery.ShouldRestart(); }),
                name + " next timer tick must acquire the lifecycle gate");
            AssertFalse(postRecoveryRestart, name + " must cancel pending automatic restart");
        }

        private static void ValidateRecoverySignalBuffer()
        {
            var now = new DateTime(2026, 9, 3, 0, 0, 0, DateTimeKind.Utc);
            var source = new object();
            var tracker = new TataSecsGemRecoverySignalTracker();
            var buffer = new TataSecsGemRecoverySignalBuffer<object>();
            var replay = new TataSecsGemRecoverySignalReplayState();
            var recovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            recovery.Configure(true, "127.0.0.1", 5650);
            buffer.SetSource(source);

            var initialConnected = tracker.CaptureConnection(true);
            AssertTrue(buffer.Record(source, initialConnected), "initial connection snapshot is buffered");
            foreach (var signal in buffer.TakePending(source))
                replay.Apply(recovery, signal);

            var lifecycleSync = new object();
            var callbackFinished = new ManualResetEvent(false);
            var callbackEnteredLifecycle = true;
            Exception callbackException = null;
            lock (lifecycleSync)
            {
                var callbackThread = new Thread(
                    new ThreadStart(
                        delegate
                        {
                            try
                            {
                                var disconnected = tracker.RecordConnection(false, true);
                                buffer.Record(source, disconnected);
                                callbackEnteredLifecycle = TataPassiveRecoverySynchronization.TryExecute(
                                    lifecycleSync,
                                    delegate
                                    {
                                        foreach (var signal in buffer.TakePending(source))
                                            replay.Apply(recovery, signal);
                                    });
                            }
                            catch (Exception ex)
                            {
                                callbackException = ex;
                            }
                            finally
                            {
                                callbackFinished.Set();
                            }
                        }));
                callbackThread.IsBackground = true;
                callbackThread.Start();
                AssertTrue(
                    callbackFinished.WaitOne(TimeSpan.FromSeconds(5)),
                    "timer-first callback must finish without waiting for the lifecycle gate");
            }
            callbackFinished.Dispose();
            if (callbackException != null)
                throw new InvalidOperationException("timer-first callback failed", callbackException);
            AssertFalse(callbackEnteredLifecycle,
                "timer-first lifecycle ownership must defer rather than apply the callback");
            AssertFalse(recovery.IsPending,
                "deferred disconnect is not applied while the lifecycle gate is owned");
            foreach (var signal in buffer.TakePending(source))
                replay.Apply(recovery, signal);
            AssertTrue(recovery.IsPending,
                "false arriving after the snapshot must survive for the next timer drain");

            var disconnectedUsable = tracker.RecordUsableSession(false);
            AssertTrue(buffer.Record(source, disconnectedUsable),
                "disconnected S6F12 one-shot is still ordered in the buffer");
            foreach (var signal in buffer.TakePending(source))
                replay.Apply(recovery, signal);
            AssertTrue(recovery.IsPending,
                "S6F12 observed while disconnected must not cancel dirty recovery");

            var currentSource = new object();
            var currentTracker = new TataSecsGemRecoverySignalTracker();
            var currentBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            var currentReplay = new TataSecsGemRecoverySignalReplayState();
            var currentRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            currentRecovery.Configure(true, "127.0.0.1", 5675);
            currentBuffer.SetSource(currentSource);

            var firstConnected = currentTracker.RecordConnection(true, false);
            var oldSessionUsable = currentTracker.RecordUsableSession(true);
            var dirtyDisconnect = currentTracker.RecordConnection(false, true);
            var reconnected = currentTracker.RecordConnection(true, false);
            var currentSessionUsable = currentTracker.RecordUsableSession(true);

            // Handler 실행 순서가 뒤집혀도 protocol version 순서로 적용되어야 한다.
            currentBuffer.Record(currentSource, dirtyDisconnect);
            currentBuffer.Record(currentSource, reconnected);
            currentBuffer.Record(currentSource, oldSessionUsable);
            currentBuffer.Record(currentSource, currentSessionUsable);
            currentBuffer.Record(currentSource, firstConnected);
            foreach (var signal in currentBuffer.TakePending(currentSource))
                currentReplay.Apply(currentRecovery, signal);

            AssertFalse(currentRecovery.IsPending,
                "lifecycle-buffered S6F12 from the current reconnect generation cancels dirty recovery");
            AssertTrue(
                currentSessionUsable.ConnectionGeneration > oldSessionUsable.ConnectionGeneration,
                "usable-session evidence is bound to a newer connection generation after reconnect");

            var splitSource = new object();
            var splitTracker = new TataSecsGemRecoverySignalTracker();
            var splitBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            var splitReplay = new TataSecsGemRecoverySignalReplayState();
            var splitRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            splitRecovery.Configure(true, "127.0.0.1", 5680);
            splitBuffer.SetSource(splitSource);
            var splitConnected = splitTracker.RecordConnection(true, false);
            var splitCleanDisconnect = splitTracker.RecordConnection(false, false);
            AssertTrue(splitBuffer.Record(splitSource, splitCleanDisconnect),
                "newer clean false may reach Main before the older true handler");
            AssertEqual(0, splitBuffer.TakePending(splitSource).Count,
                "a Version gap must prevent clean false from being applied before true");
            AssertTrue(splitBuffer.Record(splitSource, splitConnected),
                "late older true remains recordable before the applied watermark");
            var splitBatch = splitBuffer.TakePending(splitSource);
            AssertEqual(2, splitBatch.Count,
                "closing the Version gap drains true and clean false together");
            foreach (var signal in splitBatch)
                splitReplay.Apply(splitRecovery, signal);
            AssertTrue(splitRecovery.IsPending,
                "late true must not clear the newer clean disconnect incident");

            var gapSource = new object();
            var gapTracker = new TataSecsGemRecoverySignalTracker();
            var gapBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            var gapReplay = new TataSecsGemRecoverySignalReplayState();
            var gapRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            gapRecovery.Configure(true, "127.0.0.1", 5685);
            gapBuffer.SetSource(gapSource);
            var gapConnected = gapTracker.RecordConnection(true, false);
            gapBuffer.Record(gapSource, gapConnected);
            foreach (var signal in gapBuffer.TakePending(gapSource))
                gapReplay.Apply(gapRecovery, signal);
            var gapDirty = gapTracker.RecordConnection(false, true);
            gapBuffer.Record(gapSource, gapDirty);
            foreach (var signal in gapBuffer.TakePending(gapSource))
                gapReplay.Apply(gapRecovery, signal);
            AssertTrue(gapRecovery.IsPending, "dirty incident precondition for current S6F12 gap test");
            var gapReconnect = gapTracker.RecordConnection(true, false);
            var gapUsable = gapTracker.RecordUsableSession(true);
            gapBuffer.Record(gapSource, gapUsable);
            AssertEqual(0, gapBuffer.TakePending(gapSource).Count,
                "current S6F12 must wait while its reconnect true Version is missing");
            gapBuffer.Record(gapSource, gapReconnect);
            var gapBatch = gapBuffer.TakePending(gapSource);
            AssertEqual(2, gapBatch.Count,
                "late reconnect true releases itself and the following current S6F12");
            foreach (var signal in gapBatch)
                gapReplay.Apply(gapRecovery, signal);
            AssertFalse(gapRecovery.IsPending,
                "current S6F12 applies after reconnect true and cancels dirty recovery");

            var usableFirstSource = new object();
            var usableFirstTracker = new TataSecsGemRecoverySignalTracker();
            var usableFirstBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            var usableFirstReplay = new TataSecsGemRecoverySignalReplayState();
            var usableFirstRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            usableFirstRecovery.Configure(true, "127.0.0.1", 5687);
            usableFirstBuffer.SetSource(usableFirstSource);
            usableFirstBuffer.Record(
                usableFirstSource,
                usableFirstTracker.RecordConnection(true, false));
            usableFirstBuffer.Record(
                usableFirstSource,
                usableFirstTracker.RecordConnection(false, true));
            foreach (var signal in usableFirstBuffer.TakePending(usableFirstSource))
                usableFirstReplay.Apply(usableFirstRecovery, signal);
            AssertTrue(usableFirstRecovery.IsPending,
                "dirty incident precondition for usable-before-connected test");

            // Native Connected는 이미 true지만 explicit ConnectedChanged(true)는 아직
            // tracker에 들어오지 않은 실제 callback 순서를 재현한다.
            var usableBeforeConnected = usableFirstTracker.RecordUsableSession(true);
            usableFirstBuffer.Record(usableFirstSource, usableBeforeConnected);
            foreach (var signal in usableFirstBuffer.TakePending(usableFirstSource))
                usableFirstReplay.Apply(usableFirstRecovery, signal);
            AssertFalse(usableFirstRecovery.IsPending,
                "current S6F12 itself must preserve usable recovery before delayed connected true");
            usableFirstBuffer.Record(
                usableFirstSource,
                usableFirstTracker.RecordConnection(true, false));
            foreach (var signal in usableFirstBuffer.TakePending(usableFirstSource))
                usableFirstReplay.Apply(usableFirstRecovery, signal);
            AssertFalse(usableFirstRecovery.IsPending,
                "delayed connected true must not resurrect a recovery canceled by current S6F12");

            var captureSource = new object();
            var captureTracker = new TataSecsGemRecoverySignalTracker();
            var captureBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            var captureReplay = new TataSecsGemRecoverySignalReplayState();
            var captureRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            captureRecovery.Configure(true, "127.0.0.1", 5690);
            captureBuffer.SetSource(captureSource);
            var captureConnected = captureTracker.RecordConnection(true, false);
            captureBuffer.Record(captureSource, captureConnected);
            foreach (var signal in captureBuffer.TakePending(captureSource))
                captureReplay.Apply(captureRecovery, signal);
            var delayedDirtyCallback = captureTracker.RecordConnection(false, true);
            var overtakingSnapshot = captureTracker.CaptureConnection(false);
            captureBuffer.Record(captureSource, overtakingSnapshot);
            AssertEqual(0, captureBuffer.TakePending(captureSource).Count,
                "ReplayCurrent snapshot must not overtake its delayed callback Version");
            captureBuffer.Record(captureSource, delayedDirtyCallback);
            var captureBatch = captureBuffer.TakePending(captureSource);
            AssertEqual(2, captureBatch.Count,
                "delayed callback closes the snapshot Version gap without losing either signal");
            foreach (var signal in captureBatch)
                captureReplay.Apply(captureRecovery, signal);
            AssertTrue(captureRecovery.IsPending,
                "ReplayCurrent overtake must retain the callback-time dirty incident");

            var dirtyUpgradeSource = new object();
            var dirtyUpgradeTracker = new TataSecsGemRecoverySignalTracker();
            var dirtyUpgradeBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            var dirtyUpgradeReplay = new TataSecsGemRecoverySignalReplayState();
            var dirtyUpgradeRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return true; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            dirtyUpgradeRecovery.Configure(true, "127.0.0.1", 5692);
            dirtyUpgradeBuffer.SetSource(dirtyUpgradeSource);
            dirtyUpgradeBuffer.Record(
                dirtyUpgradeSource,
                dirtyUpgradeTracker.RecordConnection(true, false));
            dirtyUpgradeBuffer.Record(
                dirtyUpgradeSource,
                dirtyUpgradeTracker.CaptureConnection(false));
            foreach (var signal in dirtyUpgradeBuffer.TakePending(dirtyUpgradeSource))
                dirtyUpgradeReplay.Apply(dirtyUpgradeRecovery, signal);
            AssertTrue(dirtyUpgradeRecovery.IsPending,
                "clean disconnected snapshot starts listener-based recovery");
            dirtyUpgradeBuffer.Record(
                dirtyUpgradeSource,
                dirtyUpgradeTracker.RecordConnection(false, true));
            foreach (var signal in dirtyUpgradeBuffer.TakePending(dirtyUpgradeSource))
                dirtyUpgradeReplay.Apply(dirtyUpgradeRecovery, signal);
            now = now.AddSeconds(3);
            AssertTrue(dirtyUpgradeRecovery.ShouldRestart(),
                "late dirty callback must upgrade an existing clean incident even while listener remains open");
            dirtyUpgradeRecovery.OnRestartCompleted(true);

            var boundarySource = new object();
            var boundaryTracker = new TataSecsGemRecoverySignalTracker();
            var boundaryBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            boundaryBuffer.SetSource(boundarySource);
            var boundaryConnected = boundaryTracker.RecordConnection(true, false);
            boundaryBuffer.Record(boundarySource, boundaryConnected);
            boundaryBuffer.TakePending(boundarySource);
            var delayedIntentionalStop = boundaryTracker.RecordConnection(false, true);
            var startBoundaryVersion = boundaryTracker.CurrentVersion;
            boundaryBuffer.DiscardThrough(boundarySource, startBoundaryVersion);
            AssertFalse(boundaryBuffer.Record(boundarySource, delayedIntentionalStop),
                "late Record of an intentional Stop signal is rejected by the Start boundary watermark");
            var boundaryStarted = boundaryTracker.RecordConnection(true, false);
            AssertTrue(boundaryBuffer.Record(boundarySource, boundaryStarted),
                "the first signal after the Start boundary remains recordable");
            var boundaryBatch = boundaryBuffer.TakePending(boundarySource);
            AssertEqual(1, boundaryBatch.Count, "only the new Start session crosses the discard boundary");
            AssertEqual(boundaryStarted.Version, boundaryBatch[0].Version,
                "Start boundary batch begins after the discarded Stop Version");

            var guardSource = new object();
            var guardTracker = new TataSecsGemRecoverySignalTracker();
            var guardBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            var guardReplay = new TataSecsGemRecoverySignalReplayState();
            var guardRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            guardRecovery.Configure(true, "127.0.0.1", 5695);
            guardBuffer.SetSource(guardSource);
            var guardConnected = guardTracker.RecordConnection(true, false);
            var guardDirty = guardTracker.RecordConnection(false, true);
            var guardReconnect = guardTracker.RecordConnection(true, false);
            guardBuffer.Record(guardSource, guardConnected);
            guardBuffer.Record(guardSource, guardDirty);
            guardBuffer.Record(guardSource, guardReconnect);
            foreach (var signal in guardBuffer.TakePending(guardSource))
                guardReplay.Apply(guardRecovery, signal);
            now = now.AddSeconds(3);
            AssertTrue(guardRecovery.ShouldRestart(),
                "automatic restart must be claimed before the pre-Stop S6F12 test");
            AssertFalse(
                TataSecsGemAutomaticRestartGuard.TryCancelForCurrentUsableSession(
                    guardRecovery,
                    guardBuffer.GetPendingSnapshot(guardSource),
                    guardTracker.IsCurrentUsableSession),
                "the legacy pending-buffer guard passes before the gap-injected S6F12");

            var nativeStopCount = 0;
            var nativeStartCount = 0;
            TataSecsGemAutomaticStopClaim canceledStopClaim = null;
            AssertFalse(
                TataSecsGemRestartExecution.Run(
                    true,
                    delegate { return false; },
                    delegate
                    {
                        // 기존 pending guard가 끝난 직후, 실제 tryStop 직전에 S6F12가
                        // tracker에 배정되지만 buffer Record는 지연된 경합을 주입한다.
                        var guardGapUsable = guardTracker.RecordUsableSession(true);
                        TataSecsGemAutomaticStopClaim successfulStopClaim;
                        var stopped = TataSecsGemAutomaticStopFence.TryStop(
                            guardTracker.TryClaimAutomaticStop,
                            guardRecovery.OnUsableSessionConfirmed,
                            delegate { return guardRecovery.IsRestartInFlight; },
                            delegate { nativeStopCount++; return true; },
                            delegate(TataSecsGemAutomaticStopClaim claim)
                            {
                                guardTracker.ReleaseAutomaticStopClaim(claim.Version);
                            },
                            out successfulStopClaim);
                        guardBuffer.Record(guardSource, guardGapUsable);
                        canceledStopClaim = successfulStopClaim;
                        return stopped;
                    },
                    delegate { nativeStartCount++; return true; }),
                "atomic Stop claim must abort when S6F12 wins after the pending guard");
            AssertFalse(guardRecovery.IsRestartInFlight,
                "claim-time current S6F12 must release the automatic restart reservation");
            AssertEqual(0, nativeStopCount,
                "claim-time current S6F12 must cancel automatic recovery before native Stop");
            AssertEqual(0, nativeStartCount,
                "claim-time cancellation must not invoke native Start");
            AssertTrue(canceledStopClaim == null,
                "claim-time S6F12 cancellation must not retain an automatic Stop claim");

            var fenceSource = new object();
            var fenceTracker = new TataSecsGemRecoverySignalTracker();
            var fenceBuffer = new TataSecsGemRecoverySignalBuffer<object>();
            var fenceReplay = new TataSecsGemRecoverySignalReplayState();
            var fenceRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            fenceRecovery.Configure(true, "127.0.0.1", 5697);
            fenceBuffer.SetSource(fenceSource);
            fenceBuffer.Record(fenceSource, fenceTracker.RecordConnection(true, false));
            fenceBuffer.Record(fenceSource, fenceTracker.RecordConnection(false, true));
            fenceBuffer.Record(fenceSource, fenceTracker.RecordConnection(true, false));
            foreach (var signal in fenceBuffer.TakePending(fenceSource))
                fenceReplay.Apply(fenceRecovery, signal);
            now = now.AddSeconds(3);
            AssertTrue(fenceRecovery.ShouldRestart(),
                "post-claim S6F12 test reserves automatic restart");
            AssertFalse(
                TataSecsGemAutomaticRestartGuard.TryCancelForCurrentUsableSession(
                    fenceRecovery,
                    fenceBuffer.GetPendingSnapshot(fenceSource),
                    fenceTracker.IsCurrentUsableSession),
                "post-claim S6F12 test passes the pending-buffer guard");

            var fencedStopCount = 0;
            var fencedStartCount = 0;
            TataSecsGemAutomaticStopClaim retainedFenceClaim = null;
            AssertTrue(
                TataSecsGemRestartExecution.Run(
                    true,
                    delegate { return false; },
                    delegate
                    {
                        TataSecsGemAutomaticStopClaim successfulStopClaim;
                        var stopped = TataSecsGemAutomaticStopFence.TryStop(
                            fenceTracker.TryClaimAutomaticStop,
                            fenceRecovery.OnUsableSessionConfirmed,
                            delegate { return fenceRecovery.IsRestartInFlight; },
                            delegate
                            {
                                // Atomic claim 뒤 실제 native Stop 진입 직전 S6F12는 timer가
                                // 이긴 순서다. Stop false와 Start boundary가 이 신호를 대체한다.
                                fenceBuffer.Record(
                                    fenceSource,
                                    fenceTracker.RecordUsableSession(true));
                                fencedStopCount++;
                                fenceBuffer.Record(
                                    fenceSource,
                                    fenceTracker.RecordConnection(false, true));
                                return true;
                            },
                            delegate(TataSecsGemAutomaticStopClaim claim)
                            {
                                fenceTracker.ReleaseAutomaticStopClaim(claim.Version);
                            },
                            out successfulStopClaim);
                        retainedFenceClaim = successfulStopClaim;
                        return stopped;
                    },
                    delegate
                    {
                        var startBoundary =
                            fenceTracker.CompleteAutomaticStopClaimForStart(
                                retainedFenceClaim.Version);
                        retainedFenceClaim = null;
                        fenceBuffer.DiscardThrough(
                            fenceSource,
                            startBoundary);
                        fencedStartCount++;
                        return true;
                    }),
                "S6F12 assigned after the atomic Stop claim has a defined timer-first outcome");
            AssertEqual(1, fencedStopCount,
                "post-claim S6F12 does not cancel a Stop that already won the tracker fence");
            AssertEqual(1, fencedStartCount,
                "successful claimed Stop continues to one native Start");
            AssertTrue(retainedFenceClaim == null,
                "Start boundary completes the retained automatic Stop claim");
            AssertEqual(0, fenceBuffer.TakePending(fenceSource).Count,
                "Start boundary supersedes post-claim old-session S6F12 and Stop callbacks");
        }

        private static void ValidateSecsGemStartupRecovery()
        {
            var now = new DateTime(2026, 9, 3, 0, 0, 0, DateTimeKind.Utc);
            var createAndStartCount = 0;
            var stopCount = 0;
            var startCount = 0;
            AssertTrue(
                TataSecsGemRestartExecution.Run(
                    false,
                    delegate { createAndStartCount++; return true; },
                    delegate { stopCount++; return true; },
                    delegate { startCount++; return true; }),
                "restart with no GemProtocol must create and start a new protocol");
            AssertEqual(1, createAndStartCount, "null protocol restart create count");
            AssertEqual(0, stopCount, "null protocol restart must not call Stop");
            AssertEqual(0, startCount, "null protocol restart uses the create-and-start path");

            var retry = new TataSecsGemStartupRetry(
                delegate { return now; },
                TimeSpan.FromSeconds(5));
            var observation = new TataSecsGemConnectionObservation();
            var recovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            recovery.Configure(true, "127.0.0.1", 5700);

            var outerInitCount = 0;
            var nativeStartCount = 0;
            var replayCount = 0;
            Func<bool> nativeStart = delegate
            {
                nativeStartCount++;
                observation.Begin();
                if (nativeStartCount == 1)
                    return false;

                // Start 내부에서 true와 false callback이 모두 lifecycle gate에 막힌 상황이다.
                observation.Observe(true, false);
                observation.Observe(false, false);
                return true;
            };
            Action replay = delegate
            {
                replayCount++;
                TataSecsGemConnectionObservationReplay.Apply(
                    recovery,
                    observation.Capture(false));
            };

            outerInitCount++;
            var initialStarted = TataSecsGemStartupAttempt.Run(nativeStart, replay);
            if (initialStarted)
                retry.Clear();
            else
                retry.Schedule();

            AssertFalse(initialStarted, "initial native Start failure must remain inside the option lifecycle");
            AssertEqual(1, outerInitCount, "outer TATA Init must run only once");
            AssertEqual(1, nativeStartCount, "initial lifecycle must attempt native Start once");
            AssertEqual(0, replayCount, "failed Start must not replay connection callbacks");
            AssertTrue(retry.IsScheduled, "failed initial Start must schedule an internal retry");

            now = now.AddSeconds(4);
            AssertFalse(retry.TryConsumeDueAttempt(), "startup retry must observe the five-second cooldown");
            AssertEqual(1, nativeStartCount, "cooldown must not busy-loop native Start");

            now = now.AddSeconds(1);
            AssertTrue(retry.TryConsumeDueAttempt(), "startup retry must become due after five seconds");
            var retryStarted = TataSecsGemStartupAttempt.Run(nativeStart, replay);
            if (retryStarted)
                retry.Clear();
            else
                retry.Schedule();

            AssertTrue(retryStarted, "internal startup retry must recover without another outer Init");
            AssertEqual(1, outerInitCount, "internal retry must not invoke outer TATA Init again");
            AssertEqual(2, nativeStartCount, "internal retry must perform the second native Start");
            AssertEqual(1, replayCount, "successful retry must replay the observed connection state once");
            AssertFalse(retry.IsScheduled, "successful startup must clear the retry state");

            now = now.AddSeconds(3);
            AssertFalse(recovery.ShouldRestart(),
                "replayed true-false startup callbacks require the first missing listener sample");
            now = now.AddSeconds(1);
            AssertTrue(recovery.ShouldRestart(),
                "replayed true-false startup callbacks must preserve the disconnected listener incident");
            recovery.OnRestartCompleted(true);

            var disconnectedAfterUsableRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return true; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            disconnectedAfterUsableRecovery.Configure(true, "127.0.0.1", 5750);
            observation.Begin();
            observation.Observe(true, false);
            observation.ObserveUsableSession(true);
            observation.Observe(false, true);
            TataSecsGemConnectionObservationReplay.Apply(
                disconnectedAfterUsableRecovery,
                observation.Capture(false));
            now = now.AddSeconds(3);
            AssertTrue(disconnectedAfterUsableRecovery.ShouldRestart(),
                "S6F12 from a session that later disconnected must not clear the dirty incident");
            disconnectedAfterUsableRecovery.OnRestartCompleted(true);

            var staleUsableAfterReconnectRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return true; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            staleUsableAfterReconnectRecovery.Configure(true, "127.0.0.1", 5775);
            observation.Begin();
            observation.Observe(true, false);
            observation.ObserveUsableSession(true);
            observation.Observe(false, true);
            observation.Observe(true, false);
            TataSecsGemConnectionObservationReplay.Apply(
                staleUsableAfterReconnectRecovery,
                observation.Capture(true));
            now = now.AddSeconds(3);
            AssertTrue(staleUsableAfterReconnectRecovery.ShouldRestart(),
                "old-session S6F12 must not clear a dirty incident after reconnect");
            staleUsableAfterReconnectRecovery.OnRestartCompleted(true);

            var usableRecovery = new TataPassiveListenerRecovery(
                delegate { return now; },
                delegate { return false; },
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5));
            usableRecovery.Configure(true, "127.0.0.1", 5800);
            observation.Begin();
            observation.Observe(true, false);
            observation.Observe(false, true);
            observation.Observe(true, false);
            observation.ObserveUsableSession(true);
            TataSecsGemConnectionObservationReplay.Apply(
                usableRecovery,
                observation.Capture(true));
            now = now.AddSeconds(10);
            AssertFalse(usableRecovery.ShouldRestart(),
                "usable S6F12 observed during Start must cancel replayed dirty reconnect recovery");

            retry.Schedule();
            now = now.AddSeconds(4);
            AssertFalse(retry.TryConsumeDueAttempt(), "rescheduled startup retry must keep the cooldown");
            now = now.AddSeconds(1);
            AssertTrue(retry.TryConsumeDueAttempt(), "rescheduled startup retry must become due once");
            AssertFalse(retry.TryConsumeDueAttempt(), "a consumed startup retry must not repeat in the same tick");
        }

        private static void ValidatePcbReportingModes()
        {
            AssertTrue(
                TataSecsGemPolicy.PcbLoadConfirmWaitTimeoutMs > TataSecsGemPolicy.PcbLoadConfirmPollMs,
                "PCB load confirm wait must have a finite timeout longer than its poll interval");
            AssertEqual(PcbReportMode.CountOnly, CFG.NormalizePcbReportMode((PcbReportMode)99), "unknown PCB report mode fallback");
            var hostConfirmContract = new CFG
            {
                PcbReportMode = PcbReportMode.PcbIdRequired,
                RequireHostPcbLoadConfirm = true,
                EnableExternalPcbIdInterface = false,
            };
            AssertFalse(hostConfirmContract.RequirePcbLoadConfirm, "Host confirm requires an external scanner trigger");
            hostConfirmContract.EnableExternalPcbIdInterface = true;
            AssertTrue(hostConfirmContract.RequirePcbLoadConfirm, "Host confirm is effective with the external scanner trigger");

            var changes = GemProtocol.GetLaneCountChanges(
                new[] { 1, 4 },
                new[] { 4, 2 },
                TataSecsGemPolicy.LaneCount)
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

            AssertSequenceEqual(TataSecsGemPolicy.CanonicalRemoteCommands, registered, "registered RCMD list");
            AssertContainsAll(TataSecsGemPolicy.CanonicalRemoteCommands, enumValues, "canonical RCMD enum retention");
            AssertContainsAll(TataSecsGemPolicy.CompatibilityRemoteCommandAliases, enumValues, "legacy RCMD enum retention");
            AssertEqual(TataSecsGemPolicy.RcmdStart, GemProtocol.NormalizeRemoteCommand("START"), "canonical START");
            AssertEqual(TataSecsGemPolicy.RcmdAuto, GemProtocol.NormalizeRemoteCommand("AUTO"), "canonical AUTO");
            AssertEqual(TataSecsGemPolicy.RcmdStop, GemProtocol.NormalizeRemoteCommand("STOP"), "canonical STOP");
            AssertEqual(TataSecsGemPolicy.RcmdAutoStop, GemProtocol.NormalizeRemoteCommand("AUTOSTOP"), "canonical AUTOSTOP");
            AssertEqual(TataSecsGemPolicy.RcmdAutoStop, GemProtocol.NormalizeRemoteCommand("AUTO_STOP"), "AUTO_STOP compatibility alias");
            AssertEqual(TataSecsGemPolicy.RcmdManual, GemProtocol.NormalizeRemoteCommand("MANUAL"), "canonical MANUAL");
            AssertSequenceEqual(new[]
            {
                TataSecsGemPolicy.CpConfirmFlag,
                TataSecsGemPolicy.CpPcbId,
                TataSecsGemPolicy.CpLotId,
                TataSecsGemPolicy.CpOperId,
                TataSecsGemPolicy.CpProdId,
                TataSecsGemPolicy.CpRecipeName,
                TataSecsGemPolicy.CpConfirmMsg,
            }, TataSecsGemPolicy.PcbLoadConfirmCanonicalCpNames, "PCB_LOAD_CONFIRM Appendix G CPNAME list");
            AssertFalse(TataSecsGemPolicy.PcbLoadConfirmCanonicalCpNames.Contains(TataSecsGemPolicy.CpLane), "LANE must remain compatibility-only");
            AssertEqual(TataSecsGemPolicy.RcmdPcbLoadConfirm, GemProtocol.NormalizeRemoteCommand("PCB_LOAD_CONFIRM"), "canonical PCB_LOAD_CONFIRM");
            AssertEqual(TataSecsGemPolicy.RcmdPcbLoadConfirm, GemProtocol.NormalizeRemoteCommand("BOARD_ID_ASSIGN"), "legacy board command normalization");
            AssertEqual(TataSecsGemPolicy.RcmdPcbLoadConfirm, GemProtocol.NormalizeRemoteCommand("PCB_ID_ASSIGN"), "legacy PCB command normalization");
            AssertFalse(registered.Contains(TataSecsGemPolicy.RcmdBoardIdAssign), "BOARD_ID_ASSIGN must not be registered as official RCMD");
            AssertFalse(registered.Contains(TataSecsGemPolicy.RcmdPcbIdAssign), "PCB_ID_ASSIGN must not be registered as official RCMD");
        }

        private static void ValidateDocumentIds()
        {
            AssertSetEqual(new[]
            {
                1000, 1001, 1002, 1003, 1004, 1005, 1006,
                1007, 1008, 1009, 1010, 1011, 1012, 1013
            }, typeof(Ceid).GetAllCustomAttributes<CeidAttribute>().Select(item => item.ID), "CEID Appendix C");
            AssertFalse(
                typeof(Ceid).GetAllCustomAttributes<CeidAttribute>()
                    .Where(item => TataSecsGemPolicy.IsDefaultActiveCeid(item.ID))
                    .Select(item => item.ID)
                    .Contains(1008),
                "TRACE_DATA_READY must not be registered for current TATA Host scope");

            AssertSetEqual(Enumerable.Range(9000, 42), typeof(Alid).GetAllCustomAttributes<AlidAttribute>().Select(item => item.ID), "ALID Appendix F");
            AssertFalse(TataSecsGemPolicy.IsDefaultActiveAlid(9003), "conveyor width alarm must not be registered for mesh conveyor field scope");
            AssertFalse(TataSecsGemPolicy.IsDefaultActiveAlid(9004), "anti-conveyor width alarm must not be registered for mesh conveyor field scope");
            AssertFalse(TataSecsGemPolicy.IsDefaultActiveAlid(9021), "RPPM alarm must not be registered when RPPM is not installed");
            AssertFalse(TataSecsGemPolicy.IsDefaultActiveAlid(9022), "conveyor width range alarm must not be registered for mesh conveyor field scope");
            AssertTrue(TataSecsGemPolicy.IsDefaultActiveAlid(9025), "RTPM alarm should remain registered because RTPM exists at the site");
            AssertFalse(TataSecsGemPolicy.IsDefaultActiveAlid(9032), "scanner alarm must not be registered while barcode/scanner interface is unused");
            AssertFalse(TataSecsGemPolicy.IsDefaultActiveAlid(9035), "barcode alarm must not be registered while barcode/scanner interface is unused");
            AssertFalse(TataSecsGemPolicy.IsDefaultActiveAlid(9036), "scanner alarm must not be registered while barcode/scanner interface is unused");

            AssertSetEqual(new[]
            {
                3001, 3002, 3003, 3005, 3006, 3007, 3008,
                3009, 3010, 3011, 3012, 3103, 3104, 3105,
                3106
            }, typeof(Ecid).GetAllCustomAttributes<EcidAttribute>().Select(item => item.ID), "ECID Appendix E");

            var svids = typeof(Svid)
                .GetAllCustomAttributes<SvidAttribute>()
                .Where(item => TataSecsGemPolicy.IsDefaultActiveSvid(item.ID))
                .Select(item => item.ID)
                .ToArray();
            AssertSetEqual(BuildExpectedSvidIds(), svids, "active SVID Appendix B");
            AssertFalse(svids.Contains(1222), "TRACE DATA TIME must not be registered for current TATA Host scope");
            AssertFalse(svids.Contains(3040), "SMEMA LOAD ENABLE must not be registered without field PLC block/release support");
            AssertFalse(svids.Contains(3041), "SMEMA UNLOAD READY must not be registered without field PLC block/release support");
            AssertFalse(svids.Any(item => item >= TataSecsGemPolicy.RppmSvidStart && item <= TataSecsGemPolicy.RppmSvidEnd), "RPPM SVIDs must not be registered for current TATA scope");
            AssertFalse(svids.Any(item => item >= TataSecsGemPolicy.RtpmSvidStart && item <= TataSecsGemPolicy.RtpmSvidEnd), "RTPM detail SVIDs must not be registered for current TATA scope");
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
                TataDownAlarmPolicy.IsDownAlarm(10, ALARM_LEVEL.LV1, true, false, null),
                "LV1 should report Down when the optional LV1 policy is enabled");
            AssertTrue(
                TataDownAlarmPolicy.IsDownAlarm(11, ALARM_LEVEL.LV2, false, true, null),
                "LV2 should report Down when the optional LV2 policy is enabled");
            AssertFalse(
                TataDownAlarmPolicy.IsDownAlarm(12, ALARM_LEVEL.LV2, false, false, null),
                "LV2 should preserve the current non-Down baseline by default");
            AssertTrue(
                TataDownAlarmPolicy.IsDownAlarm(12, ALARM_LEVEL.LV2, false, false, new[] { 12 }),
                "a customer-selected source alarm ID should report Down regardless of its MMI level");
            AssertFalse(
                TataDownAlarmPolicy.IsDownAlarm(13, ALARM_LEVEL.LV2, false, false, new[] { 12 }),
                "an unrelated source alarm ID must not report Down");
            AssertEqual(
                "1,3",
                string.Join(",", TataDownAlarmPolicy.NormalizeAdditionalAlarmIds(new[] { 3, 1, 3, -1 })),
                "additional Down alarm IDs should be unique, sorted, and non-negative");
        }

        private static void ValidateTimeSetPolicy()
        {
            AssertEqual((byte)0x00, TataSecsGemPolicy.TimeSetAcceptedTiack, "S2F32 TIACK accepted value");
        }

        private static void ValidatePcbLoadConfirmParser()
        {
            var minimal = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TataSecsGemPolicy.CpConfirmFlag, TataSecsGemPolicy.ConfirmAccept },
            };

            var minimalAccepted = GemProtocol.BuildPcbLoadConfirmInfo(minimal, lane => lane >= 1 && lane <= TataSecsGemPolicy.LaneCount);
            AssertFalse(minimalAccepted.HasParameterError, "minimal PCB_LOAD_CONFIRM should pass");
            AssertEqual(TataSecsGemPolicy.ConfirmAccept, minimalAccepted.Info.ConfirmFlag, "minimal CONFIRM_FLAG parse");
            AssertEqual(string.Empty, minimalAccepted.Info.LaneNo ?? string.Empty, "LANE should be optional");

            var valid = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TataSecsGemPolicy.CpConfirmFlag, TataSecsGemPolicy.ConfirmAccept },
                { TataSecsGemPolicy.CpPcbId, "PCB-001" },
                { TataSecsGemPolicy.CpLotId, "LOT-001" },
                { TataSecsGemPolicy.CpRecipeName, @"C:\TSM\Job\RCP-001.tsm" },
                { TataSecsGemPolicy.CpLane, "1" },
                { TataSecsGemPolicy.CpOperId, "OP" },
                { TataSecsGemPolicy.CpProdId, "PROD" },
                { TataSecsGemPolicy.CpConfirmMsg, "OK" },
            };

            var accepted = GemProtocol.BuildPcbLoadConfirmInfo(valid, lane => lane >= 1 && lane <= TataSecsGemPolicy.LaneCount);
            AssertFalse(accepted.HasParameterError, "valid PCB_LOAD_CONFIRM should pass");
            AssertEqual("PCB-001", accepted.Info.PcbId, "PCB_ID parse");
            AssertEqual("LOT-001", accepted.Info.LotId, "LOT_ID parse");
            AssertEqual("RCP-001", accepted.Info.RecipeName, "RECIPE_NAME parse");
            AssertEqual(TataSecsGemPolicy.ConfirmAccept, accepted.Info.ConfirmFlag, "CONFIRM_FLAG parse");

            var lotIdAsRecipe = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TataSecsGemPolicy.CpConfirmFlag, TataSecsGemPolicy.ConfirmAccept },
                { TataSecsGemPolicy.CpLotId, @"C:\TSM\Job\TATA PCB 060703.tsm" },
                { TataSecsGemPolicy.CpLane, "1" },
            };

            var lotIdAsRecipeResult = GemProtocol.BuildPcbLoadConfirmInfo(lotIdAsRecipe, lane => lane >= 1 && lane <= TataSecsGemPolicy.LaneCount);
            AssertFalse(lotIdAsRecipeResult.HasParameterError, "LOT_ID-as-recipe PCB_LOAD_CONFIRM should pass");
            AssertEqual(@"C:\TSM\Job\TATA PCB 060703.tsm", lotIdAsRecipeResult.Info.LotId, "LOT_ID raw value should be preserved");
            AssertEqual("TATA PCB 060703", lotIdAsRecipeResult.Info.RecipeName, "LOT_ID should be accepted as recipe name when RECIPE_NAME is omitted");
            AssertEqual(TataSecsGemPolicy.CpLotId, lotIdAsRecipeResult.RecipeKey, "LOT_ID should be used as recipe validation key");

            var missingOptional = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TataSecsGemPolicy.CpConfirmFlag, TataSecsGemPolicy.ConfirmAccept },
                { TataSecsGemPolicy.CpPcbId, "PCB-001" },
            };

            var missingOptionalResult = GemProtocol.BuildPcbLoadConfirmInfo(missingOptional, lane => lane >= 1 && lane <= TataSecsGemPolicy.LaneCount);
            AssertFalse(missingOptionalResult.HasParameterError, "optional PCB_LOAD_CONFIRM values may be omitted");

            var missingConfirmFlag = new Dictionary<string, string>(valid, StringComparer.OrdinalIgnoreCase);
            missingConfirmFlag.Remove(TataSecsGemPolicy.CpConfirmFlag);
            var missingConfirmResult = GemProtocol.BuildPcbLoadConfirmInfo(missingConfirmFlag, lane => lane >= 1 && lane <= TataSecsGemPolicy.LaneCount);
            AssertTrue(missingConfirmResult.HasParameterError, "missing CONFIRM_FLAG should fail");
            AssertEqual(CPACK.IllegalFormatForCpval, missingConfirmResult.Results[TataSecsGemPolicy.CpConfirmFlag], "missing CONFIRM_FLAG CPACK");

            var invalid = new Dictionary<string, string>(valid, StringComparer.OrdinalIgnoreCase)
            {
                [TataSecsGemPolicy.CpConfirmFlag] = "MAYBE",
                [TataSecsGemPolicy.CpLane] = "99",
            };

            var invalidResult = GemProtocol.BuildPcbLoadConfirmInfo(invalid, lane => lane >= 1 && lane <= TataSecsGemPolicy.LaneCount);
            AssertTrue(invalidResult.HasParameterError, "invalid CPVAL values should fail");
            AssertEqual(CPACK.IllegalValueForCpval, invalidResult.Results[TataSecsGemPolicy.CpConfirmFlag], "invalid CONFIRM_FLAG CPACK");
            AssertEqual(CPACK.IllegalValueForCpval, invalidResult.Results[TataSecsGemPolicy.CpLane], "invalid LANE CPACK");

            var emptyOptional = new Dictionary<string, string>(minimal, StringComparer.OrdinalIgnoreCase)
            {
                [TataSecsGemPolicy.CpPcbId] = string.Empty,
            };
            var emptyOptionalResult = GemProtocol.BuildPcbLoadConfirmInfo(emptyOptional, lane => lane >= 1 && lane <= TataSecsGemPolicy.LaneCount);
            AssertTrue(emptyOptionalResult.HasParameterError, "empty optional CPVAL should fail when the CPNAME is present");
            AssertEqual(CPACK.IllegalFormatForCpval, emptyOptionalResult.Results[TataSecsGemPolicy.CpPcbId], "empty PCB_ID CPACK");

            var recipeChangeMissingRecipe = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { TataSecsGemPolicy.CpConfirmFlag, TataSecsGemPolicy.ConfirmRecipeChange },
            };
            var recipeChangeMissingRecipeResult = GemProtocol.BuildPcbLoadConfirmInfo(recipeChangeMissingRecipe, lane => lane >= 1 && lane <= TataSecsGemPolicy.LaneCount);
            AssertTrue(recipeChangeMissingRecipeResult.HasParameterError, "recipe change confirm should include RECIPE_NAME");
            AssertEqual(CPACK.IllegalFormatForCpval, recipeChangeMissingRecipeResult.Results[TataSecsGemPolicy.CpRecipeName], "missing RECIPE_NAME for recipe change CPACK");
        }

        private static void ValidateRecipeNameNormalization()
        {
            AssertEqual("TATA PCB 060703", GemProtocol.NormalizeRecipeName(@"C:\TSM\Job\TATA PCB 060703.tsm"), "recipe path normalization");
            AssertEqual("TATA PCB 060703", GemProtocol.NormalizeRecipeName("TATA PCB 060703.tsm"), "recipe extension normalization");
            AssertTrue(GemProtocol.IsSameRecipeName("TATA PCB 060703.tsm", "TATA PCB 060703"), "recipe compare ignores .tsm extension");
        }

        private static IEnumerable<int> BuildExpectedSvidIds()
        {
            var ids = new List<int>
            {
                1000, 1001, 1002, 1003, 1004, 1005,
                1010, 1011, 1012,
                1100, 1101, 1102, 1110, 1111, 1130,
                1140, 1141, 1142,
                1200, 1201, 1202,
                1210, 1211, 1212,
                1220, 1221,
                2000, 2100,
                3000, 3001, 3020, 3021, 3030,
                4000, 4001, 4002, 4003, 4100, 4101, 4102, 4103,
                4200, 4201, 4202,
            };

            ids.AddRange(Enumerable.Range(2010, 15));
            ids.AddRange(Enumerable.Range(2030, 15));
            ids.AddRange(Enumerable.Range(2050, 10));
            ids.AddRange(Enumerable.Range(2110, 15));
            ids.AddRange(Enumerable.Range(2130, 15));
            ids.AddRange(Enumerable.Range(2150, 10));
            ids.AddRange(Enumerable.Range(4010, 10));
            ids.AddRange(Enumerable.Range(4110, 10));
            ids.AddRange(Enumerable.Range(4210, 10));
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
            AssertEqual(TataPlcSmemaOutputMode.D1206BlockAndToggle, cfg.PlcSmemaOutputMode, "default PLC SMEMA output mode");
            AssertFalse(cfg.UseExternalBarcodeInterface, "TATA barcode interface should be disabled");
            AssertFalse(cfg.UseD1206ScannerRetry, "default D1206.00 scanner retry should be disabled");
            AssertFalse(cfg.EnableTraceDataReadyEvent, "TRACE_DATA_READY setting should be disabled for current TATA Host scope");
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
                "Host-confirmed lane 3 SMEMA pulse should be allowed by the current TATA field contract");
            AssertFalse(
                GemProtocol.CanPulseSmemaLoadPermission(EControlState.Remote, false, true, 4),
                "Host-confirmed lane 4 SMEMA pulse is outside the current TATA field contract");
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
                GemProtocol.GetPlcLoadPermissionOutputNames(1, TataPlcSmemaOutputMode.None),
                "lane 1 default PLC load permission outputs");
            AssertSequenceEqual(
                new[] { "D1206.12 1L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(1, TataPlcSmemaOutputMode.D1206ToggleOnly),
                "lane 1 D1206 toggle PLC load permission outputs");
            AssertSequenceEqual(
                new[] { "D1206.13 2L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(2, TataPlcSmemaOutputMode.D1206BlockAndToggle),
                "lane 2 D1206 block/toggle PLC load permission outputs");
            AssertSequenceEqual(
                new[] { "D1206.14 3L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(3, TataPlcSmemaOutputMode.D1206BlockAndToggle),
                "lane 3 D1206 block/toggle PLC load permission outputs");
            AssertSequenceEqual(
                new string[0],
                GemProtocol.GetPlcLoadPermissionOutputNames(4, TataPlcSmemaOutputMode.D1206BlockAndToggle),
                "lane 4 PLC load permission outputs are outside the current TATA field contract");
            AssertSequenceEqual(
                new[] { "D3602.02 1L Scanner OK", "D1206.12 1L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(1, TataPlcSmemaOutputMode.StdTsmD3602AndD1206),
                "lane 1 STD_TSM PLC load permission outputs");
            AssertSequenceEqual(
                new[] { "D1206.14 3L SMEMA Toggle" },
                GemProtocol.GetPlcLoadPermissionOutputNames(3, TataPlcSmemaOutputMode.StdTsmD3602AndD1206),
                "lane 3 STD_TSM fallback PLC load permission outputs");
            AssertSequenceEqual(
                new string[0],
                GemProtocol.GetPlcLoadPermissionOutputNames(99, TataPlcSmemaOutputMode.D1206ToggleOnly),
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
            }, vids, "TATA field temperature snapshot VIDs");

            AssertFalse(vids.Contains(2022), "inactive heat top zone 13 must not be included in the field snapshot");
            AssertFalse(vids.Contains(2054), "inactive cool zone 05 must not be included in the field snapshot");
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
