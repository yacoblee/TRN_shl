using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DktSecsGem.Contract;
using DktSecsGem.Core;
using DktSecsGem.Gem;
using DktSecsGem.Models;
using DktSecsGem.SelfTest.Fakes;

namespace DktSecsGem.SelfTest.Wire
{
    internal static class LocalWireTestRunner
    {
        private static readonly TimeSpan ActiveStopUpperBound = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan PeerStopObservationTimeout = TimeSpan.FromSeconds(8);
        private static readonly TimeSpan NativeReportCompletionTimeout = TimeSpan.FromSeconds(10);
        private static readonly string[] TemperatureLabels = {
            "ENTRY_SV", "ENTRY_PV", "HEAT_TOP_SV", "HEAT_TOP_PV",
            "HEAT_BOTTOM_SV", "HEAT_BOTTOM_PV", "COOL_SV", "COOL_PV" };
        private static readonly int[] TemperatureCounts = { 1, 1, 13, 13, 13, 13, 3, 3 };
        private static readonly uint[][] FixtureTemperatures = {
            new uint[] { 25 }, new uint[] { 26 },
            new uint[] { 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113 },
            new uint[] { 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113 },
            new uint[] { 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114 },
            new uint[] { 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113 },
            new uint[] { 35, 35, 35 }, new uint[] { 36, 36, 36 } };
        private static readonly string[] ResultCodes = {
            "SOAK_RISING_TIME", "SOAK_RISING_PWI", "SOAK_RISING_SLOPE",
            "SOAK_TIME", "SOAK_PWI", "SOAK_SLOPE",
            "RAMP_UP_TIME", "RAMP_UP_PWI", "RAMP_UP_SLOPE",
            "REFLOW_TIME", "REFLOW_PWI", "PEAK_TEMPERATURE", "PEAK_PWI",
            "COOL_DOWN_TIME", "COOLING_PWI", "COOLING_SLOPE" };

        private sealed class NativeReportCompletionTracker
        {
            private const int ReportCompletedEventId = 612;
            private readonly object _sync = new object();
            private readonly Dictionary<int, int> _counts = new Dictionary<int, int>();

            public void OnEventOccurred(object sender, GEM2_STANDARD.EventID eventId, int parameter)
            {
                if ((int)eventId != ReportCompletedEventId)
                    return;

                lock (_sync)
                {
                    int count;
                    _counts.TryGetValue(parameter, out count);
                    _counts[parameter] = count + 1;
                    Monitor.PulseAll(_sync);
                }
            }

            public int CaptureCount(int ceid)
            {
                lock (_sync)
                {
                    int count;
                    return _counts.TryGetValue(ceid, out count) ? count : 0;
                }
            }

            public void WaitForNext(int ceid, int baseline, TimeSpan timeout, IList<string> log)
            {
                var deadline = DateTime.UtcNow + timeout;
                lock (_sync)
                {
                    while (true)
                    {
                        int count;
                        _counts.TryGetValue(ceid, out count);
                        if (count > baseline)
                        {
                            log.Add("PASS EZGem native report completion EventID=612 received for CEID " + ceid);
                            return;
                        }

                        var remaining = deadline - DateTime.UtcNow;
                        if (remaining <= TimeSpan.Zero || !Monitor.Wait(_sync, remaining))
                            throw new TimeoutException(
                                "EZGem native report completion EventID=612 was not received for CEID " + ceid + ".");
                    }
                }
            }
        }

        public static int Run(string outputPath, bool waitForTimer)
        {
            var log = new List<string>();
            DktGemProtocol protocol = null;
            Exception controlStatePublishFault = null;
            try
            {
                Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                var port = ReserveLocalPort();
                var settings = new DktHsmsSettings
                {
                    IpAddress = "127.0.0.1", Port = port, PassiveMode = true, DeviceId = 0,
                    ModelName = "WIRE-TEST", SoftwareRevision = "DKT-WIRE-TEST",
                    T3 = 10, T5 = 2, T6 = 2, T7 = 5, T8 = 2, RetryCount = 1, LinkTestInterval = 30
                };
                var reportRoot = Path.Combine(
                    Path.GetTempPath(),
                    "DktSecsGemWire",
                    Guid.NewGuid().ToString("N"));
                var commonReportPath = Path.Combine(reportRoot, "EZGEM.RPT");
                var commonReportSentinel = new byte[] { 0x44, 0x4b, 0x54, 0x2d, 0x53, 0x45, 0x4e, 0x54, 0x49, 0x4e, 0x45, 0x4c };
                Directory.CreateDirectory(reportRoot);
                File.WriteAllBytes(commonReportPath, commonReportSentinel);
                var reportPath = Path.Combine(reportRoot, "Settings", "DKT_SECS_GEM", "EZGEM.RPT");
                var bridge = new FakeDktBridge();
                var idleProtocol = new DktGemProtocol(bridge, reportPath, settings);
                idleProtocol.Start();
                Require(!idleProtocol.Connected && !idleProtocol.Communicated,
                    "Idle lifecycle probe unexpectedly accepted a host.");
                idleProtocol.Dispose();
                idleProtocol = null;
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                log.Add("PASS never-connected protocol completed managed Stop/Dispose and forced GC");

                protocol = new DktGemProtocol(bridge, reportPath, settings);
                var completionTracker = new NativeReportCompletionTracker();
                var passiveRecovery = new DktHsmsSessionRecovery();
                passiveRecovery.Configure(settings);
                protocol.ConnectedChanged += delegate(object sender, bool connected)
                {
                    var current = sender as DktGemProtocol;
                    passiveRecovery.OnConnectedChanged(
                        connected,
                        !connected && current != null &&
                        current.RequiresSessionVerificationAfterDisconnect);
                };
                protocol.EventOccurred += completionTracker.OnEventOccurred;
                DateTime lastOnlineLocalCompletedUtc = DateTime.MinValue;
                protocol.ControlStatePublishFaulted += delegate(object sender, DktPublisherFaultEventArgs e)
                {
                    controlStatePublishFault = e.Exception;
                };
                protocol.ControlStatePublishSucceeded += delegate
                {
                    var incidentGeneration = passiveRecovery.CaptureIncidentGeneration();
                    if (protocol.HasVerifiedOnlineLocalSession)
                        passiveRecovery.TryVerifySession(incidentGeneration);
                    if (protocol.ControlState == GEM2_STANDARD.ControlState.Local)
                        lastOnlineLocalCompletedUtc = DateTime.UtcNow;
                };
                protocol.Start();
                Require(!protocol.IsPeriodicPublisherRunning,
                    "Periodic publisher started before CEID 1001 received native completion.");
                log.Add("PASS EZGem equipment started in HSMS Passive mode on 127.0.0.1:" + port);
                log.Add("PASS periodic publisher remained stopped before CEID 1001 native completion");

                SecsItem onlineLocal = null;
                SecsItem offline = null;
                SecsItem onlineLocalAgain = null;
                SecsItem periodic = null;
                SecsItem offlineAgain = null;
                using (var host = new LocalHsmsHost(log))
                {
                    var established = new ManualResetEventSlim(false);
                    var onlineLocalReceived = new ManualResetEventSlim(false);
                    var offlineReceived = new ManualResetEventSlim(false);
                    var onlineLocalAgainReceived = new ManualResetEventSlim(false);
                    var offlineAgainReceived = new ManualResetEventSlim(false);
                    var hostTask = Task.Run(delegate
                    {
                        var onlineBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.ControlOnlineLocalCeid);
                        host.ConnectAndEstablish(
                            "127.0.0.1",
                            port,
                            TimeSpan.FromSeconds(10),
                            settings.SoftwareRevision);
                        established.Set();
                        onlineLocal = host.WaitForS6F11(
                            DktProtocolContract.ControlOnlineLocalCeid,
                            TimeSpan.FromSeconds(10),
                            delegate
                            {
                                Require(!protocol.HasVerifiedOnlineLocalSession,
                                    "CEID 1001 was verified before S6F12.");
                                Require(!protocol.IsPeriodicPublisherRunning,
                                    "Periodic publisher started before CEID 1001 S6F12.");
                                log.Add("PASS CEID 1001 remained unverified and publisher stayed stopped before S6F12");
                            });
                        completionTracker.WaitForNext(
                            DktProtocolContract.ControlOnlineLocalCeid,
                            onlineBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        onlineLocalReceived.Set();
                        var offlineBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.ControlOfflineCeid);
                        offline = host.RequestControlState(
                            false,
                            DktProtocolContract.ControlOfflineCeid,
                            TimeSpan.FromSeconds(10));
                        completionTracker.WaitForNext(
                            DktProtocolContract.ControlOfflineCeid,
                            offlineBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        offlineReceived.Set();
                        onlineBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.ControlOnlineLocalCeid);
                        onlineLocalAgain = host.RequestControlState(
                            true,
                            DktProtocolContract.ControlOnlineLocalCeid,
                            TimeSpan.FromSeconds(10));
                        completionTracker.WaitForNext(
                            DktProtocolContract.ControlOnlineLocalCeid,
                            onlineBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        onlineLocalAgainReceived.Set();
                        var periodicBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.PeriodicCeid);
                        periodic = host.WaitForPeriodicS6F11(TimeSpan.FromSeconds(waitForTimer ? 75 : 10));
                        completionTracker.WaitForNext(
                            DktProtocolContract.PeriodicCeid,
                            periodicBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        offlineBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.ControlOfflineCeid);
                        offlineAgain = host.RequestControlState(
                            false,
                            DktProtocolContract.ControlOfflineCeid,
                            TimeSpan.FromSeconds(10));
                        completionTracker.WaitForNext(
                            DktProtocolContract.ControlOfflineCeid,
                            offlineBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        offlineAgainReceived.Set();
                    });
                    PumpUntil(delegate { return established.IsSet && protocol.Communicated && protocol.ControlState == GEM2_STANDARD.ControlState.Local; }, TimeSpan.FromSeconds(10), "equipment did not reach Communicating/Online Local");
                    log.Add("PASS equipment state is Communicating / Online Local");

                    PumpUntil(delegate
                    {
                        ThrowControlStatePublishFault(controlStatePublishFault);
                        return onlineLocalReceived.IsSet;
                    }, TimeSpan.FromSeconds(10), "Host did not receive CEID 1001");
                    PumpUntil(delegate { return protocol.IsPeriodicPublisherRunning; },
                        TimeSpan.FromSeconds(2),
                        "Periodic publisher did not start after CEID 1001 native completion.");

                    PumpUntil(delegate
                    {
                        ThrowControlStatePublishFault(controlStatePublishFault);
                        return offlineReceived.IsSet && protocol.ControlState == GEM2_STANDARD.ControlState.Offline;
                    }, TimeSpan.FromSeconds(10), "Host S1F15 did not produce Offline and CEID 1000");

                    PumpUntil(delegate
                    {
                        ThrowControlStatePublishFault(controlStatePublishFault);
                        return onlineLocalAgainReceived.IsSet && protocol.ControlState == GEM2_STANDARD.ControlState.Local;
                    }, TimeSpan.FromSeconds(10), "Host S1F17 did not produce Online Local and CEID 1001");

                    Require(bridge.EquipmentContextCaptureCount >= 3, "Control-state events did not use the lightweight equipment context source.");
                    Require(bridge.FullProcessCaptureCount == 0, "Control-state events unexpectedly captured the full P133S periodic snapshot.");
                    log.Add("PASS control-state events used lightweight context without full P133S snapshot validation");

                    if (waitForTimer)
                        log.Add("WAIT actual 60-second equipment timer");
                    else
                        protocol.TickOnce();
                    PumpUntil(delegate
                    {
                        ThrowControlStatePublishFault(controlStatePublishFault);
                        return hostTask.IsCompleted;
                    }, TimeSpan.FromSeconds(waitForTimer ? 90 : 22), "Host did not complete periodic and repeated Offline exchanges");
                    hostTask.GetAwaiter().GetResult();
                    Require(offlineAgainReceived.IsSet && protocol.ControlState == GEM2_STANDARD.ControlState.Offline,
                        "Repeated host S1F15 did not produce Offline and CEID 1000.");
                    if (waitForTimer)
                    {
                        Require(lastOnlineLocalCompletedUtc != DateTime.MinValue,
                            "CEID 1001 native completion time was not recorded.");
                        Require(DateTime.UtcNow - lastOnlineLocalCompletedUtc >= protocol.PeriodicReportInterval - TimeSpan.FromSeconds(1),
                            "CEID 1100 was sent before a full interval elapsed after CEID 1001.");
                    }
                }

                PumpUntil(delegate { return !protocol.Connected && !protocol.Communicated; },
                    TimeSpan.FromSeconds(10),
                    "Equipment did not process the first host disconnect.");
                log.Add("PASS first host close reached Disconnected/Not Communicating");

                Require(protocol.CanChangeControlState,
                    "Protocol disabled control-state handling after a normal host disconnect.");
                log.Add("PASS normal host disconnect kept the running protocol available for reconnect");

                SecsItem reconnectedOnlineLocal = null;
                SecsItem reconnectedPeriodic = null;
                DateTime dirtyDisconnectUtc = DateTime.MinValue;
                using (var reconnectedHost = new LocalHsmsHost(log))
                {
                    var reconnected = new ManualResetEventSlim(false);
                    var reconnectedOnlineReceived = new ManualResetEventSlim(false);
                    var reconnectedExchangeCompleted = new ManualResetEventSlim(false);
                    var proceedWithReconnectedOnline = new ManualResetEventSlim(false);
                    var reconnectTask = Task.Run(delegate
                    {
                        var onlineBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.ControlOnlineLocalCeid);
                        reconnectedHost.ConnectAndEstablish(
                            "127.0.0.1",
                            port,
                            TimeSpan.FromSeconds(10),
                            settings.SoftwareRevision);
                        reconnected.Set();
                        if (!proceedWithReconnectedOnline.Wait(TimeSpan.FromSeconds(10)))
                            throw new TimeoutException(
                                "Main test did not release the second host Online request.");
                        reconnectedOnlineLocal = reconnectedHost.RequestControlState(
                            true,
                            DktProtocolContract.ControlOnlineLocalCeid,
                            TimeSpan.FromSeconds(10));
                        completionTracker.WaitForNext(
                            DktProtocolContract.ControlOnlineLocalCeid,
                            onlineBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        reconnectedOnlineReceived.Set();
                        var periodicBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.PeriodicCeid);
                        reconnectedPeriodic = reconnectedHost.WaitForPeriodicS6F11(TimeSpan.FromSeconds(10));
                        completionTracker.WaitForNext(
                            DktProtocolContract.PeriodicCeid,
                            periodicBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        dirtyDisconnectUtc = DateTime.UtcNow;
                        reconnectedHost.AbortTransport();
                        reconnectedExchangeCompleted.Set();
                    });

                    PumpUntil(delegate
                    {
                        return reconnected.IsSet && protocol.Connected && protocol.Communicated;
                    }, TimeSpan.FromSeconds(10), "Equipment did not establish the second TCP/HSMS session.");
                    Require(protocol.ControlState == GEM2_STANDARD.ControlState.Offline,
                        "Second host session did not preserve the requested Offline state.");
                    proceedWithReconnectedOnline.Set();

                    PumpUntil(delegate
                    {
                        ThrowControlStatePublishFault(controlStatePublishFault);
                        return reconnectedOnlineReceived.IsSet &&
                            protocol.ControlState == GEM2_STANDARD.ControlState.Local &&
                            protocol.IsPeriodicPublisherRunning;
                    }, TimeSpan.FromSeconds(10), "Second host S1F17 did not produce Online Local and CEID 1001.");

                    protocol.TickOnce();
                    PumpUntil(delegate
                    {
                        ThrowControlStatePublishFault(controlStatePublishFault);
                        return reconnectedExchangeCompleted.IsSet;
                    }, TimeSpan.FromSeconds(22), "Second host session did not complete periodic reporting and dirty disconnect.");
                    PumpUntil(delegate { return reconnectTask.IsCompleted; },
                        TimeSpan.FromSeconds(10),
                        "Second host did not finish its immediate close sequence.");
                    reconnectTask.GetAwaiter().GetResult();
                }

                ValidateControlStateEvent(
                    reconnectedOnlineLocal,
                    DktProtocolContract.ControlOnlineLocalCeid,
                    4,
                    log);
                ValidatePeriodic(reconnectedPeriodic, log);
                log.Add("PASS second TCP/HSMS session reached Online Local before a dirty host disconnect");

                PumpUntil(delegate
                    {
                        return !protocol.Connected &&
                            !protocol.Communicated &&
                            protocol.ControlState == GEM2_STANDARD.ControlState.Offline &&
                            !protocol.IsPeriodicPublisherRunning;
                    },
                    TimeSpan.FromSeconds(10),
                    "Equipment did not process the Online Local dirty host disconnect.");
                log.Add("PASS dirty host disconnect reached Disconnected / Not Communicating / Offline");

                var recoveryRestartRequired = false;
                var recoverySessionVerified = false;
                var quickReconnectCompletionBaseline = completionTracker.CaptureCount(
                    DktProtocolContract.ControlOnlineLocalCeid);
                var quickReconnectEstablishedUtc = DateTime.MinValue;
                Exception quickReconnectError = null;
                using (var quickReconnectHost = new LocalHsmsHost(log))
                {
                    var quickReconnectReady = new ManualResetEventSlim(false);
                    var closeQuickReconnect = new ManualResetEventSlim(false);
                    var quickReconnectTask = Task.Run(delegate
                    {
                        try
                        {
                            quickReconnectHost.ConnectAndEstablish(
                                "127.0.0.1",
                                port,
                                TimeSpan.FromSeconds(10),
                                settings.SoftwareRevision);
                            quickReconnectEstablishedUtc = DateTime.UtcNow;
                            quickReconnectHost.RequestControlStateAndWithholdS6F12(
                                true,
                                DktProtocolContract.ControlOnlineLocalCeid,
                                TimeSpan.FromSeconds(5));
                            quickReconnectReady.Set();
                            closeQuickReconnect.Wait(TimeSpan.FromSeconds(10));
                        }
                        catch (Exception ex)
                        {
                            quickReconnectError = ex;
                            quickReconnectReady.Set();
                        }
                        finally
                        {
                            quickReconnectHost.AbortTransport();
                        }
                    });

                    PumpUntil(delegate { return quickReconnectReady.IsSet; },
                        TimeSpan.FromSeconds(10),
                        "Quick reconnect did not complete Select/S1F13/S1F17 replies.");
                    if (quickReconnectError != null)
                        throw new InvalidOperationException("Quick reconnect failed.", quickReconnectError);
                    Require(quickReconnectEstablishedUtc != DateTime.MinValue,
                        "Quick reconnect time was not recorded.");
                    var quickReconnectElapsed = quickReconnectEstablishedUtc - dirtyDisconnectUtc;
                    Require(quickReconnectElapsed <= TimeSpan.FromSeconds(15),
                        "Passive listener did not accept a new host within 15 seconds after dirty disconnect: " +
                        quickReconnectElapsed + ".");
                    log.Add("PASS passive listener accepted a quick host " +
                        quickReconnectElapsed.TotalMilliseconds.ToString("F0") +
                        " ms after dirty disconnect");
                    Require(!protocol.IsPeriodicPublisherRunning,
                        "Periodic publisher started before the withheld CEID 1001 S6F12.");

                    PumpUntil(delegate
                    {
                        recoverySessionVerified = protocol.HasVerifiedOnlineLocalSession;
                        if (recoverySessionVerified)
                            return true;
                        recoveryRestartRequired = passiveRecovery.ShouldRestart();
                        return recoveryRestartRequired;
                    }, TimeSpan.FromSeconds(8),
                        "Quick reconnect was neither verified by CEID 1001 nor selected for DKT recovery.");

                    Require(!recoverySessionVerified,
                        "CEID 1001 send acceptance was incorrectly treated as native completion.");
                    Require(recoveryRestartRequired,
                        "Quick reconnect without S6F12 did not request DKT recovery.");
                    Require(completionTracker.CaptureCount(
                            DktProtocolContract.ControlOnlineLocalCeid) ==
                        quickReconnectCompletionBaseline,
                        "Quick reconnect unexpectedly received native EventID 612 without S6F12.");
                    log.Add("PASS quick reconnect without CEID 1001 S6F12 remained unverified and requested DKT recovery");

                    closeQuickReconnect.Set();
                    PumpUntil(delegate { return quickReconnectTask.IsCompleted; },
                        TimeSpan.FromSeconds(5),
                        "Quick reconnect host did not close.");
                    quickReconnectTask.GetAwaiter().GetResult();
                }

                protocol.Dispose();
                protocol = null;
                passiveRecovery.Reset();
                controlStatePublishFault = null;
                completionTracker = new NativeReportCompletionTracker();
                protocol = new DktGemProtocol(bridge, reportPath, settings);
                passiveRecovery.Configure(settings);
                protocol.ConnectedChanged += delegate(object sender, bool connected)
                {
                    var current = sender as DktGemProtocol;
                    passiveRecovery.OnConnectedChanged(
                        connected,
                        !connected && current != null &&
                        current.RequiresSessionVerificationAfterDisconnect);
                };
                protocol.EventOccurred += completionTracker.OnEventOccurred;
                protocol.ControlStatePublishFaulted += delegate(object sender, DktPublisherFaultEventArgs e)
                {
                    controlStatePublishFault = e.Exception;
                };
                protocol.ControlStatePublishSucceeded += delegate
                {
                    var incidentGeneration = passiveRecovery.CaptureIncidentGeneration();
                    if (protocol.HasVerifiedOnlineLocalSession)
                        passiveRecovery.TryVerifySession(incidentGeneration);
                };
                protocol.Start();
                log.Add(recoveryRestartRequired
                    ? "PASS DKT owner restarted only the DKT protocol after unverified recovery"
                    : "PASS DKT protocol was recreated for the remaining lifecycle test");

                SecsItem activeStopOnlineLocal = null;
                SecsItem activeStopPeriodic = null;
                string onlineStopObservation = null;
                using (var activeStopHost = new LocalHsmsHost(log))
                {
                    var activeStopConnected = new ManualResetEventSlim(false);
                    var activeStopOnlineReady = new ManualResetEventSlim(false);
                    var activeStopReady = new ManualResetEventSlim(false);
                    var activeStopTask = Task.Run(delegate
                    {
                        var onlineBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.ControlOnlineLocalCeid);
                        activeStopHost.ConnectAndEstablish(
                            "127.0.0.1",
                            port,
                            TimeSpan.FromSeconds(10),
                            settings.SoftwareRevision);
                        activeStopConnected.Set();
                        activeStopOnlineLocal = activeStopHost.WaitForS6F11(
                            DktProtocolContract.ControlOnlineLocalCeid,
                            TimeSpan.FromSeconds(10));
                        completionTracker.WaitForNext(
                            DktProtocolContract.ControlOnlineLocalCeid,
                            onlineBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        activeStopOnlineReady.Set();
                        var periodicBaseline = completionTracker.CaptureCount(
                            DktProtocolContract.PeriodicCeid);
                        activeStopPeriodic = activeStopHost.WaitForPeriodicS6F11(TimeSpan.FromSeconds(10));
                        completionTracker.WaitForNext(
                            DktProtocolContract.PeriodicCeid,
                            periodicBaseline,
                            NativeReportCompletionTimeout,
                            log);
                        activeStopReady.Set();
                        onlineStopObservation = activeStopHost.WaitForEquipmentStop(PeerStopObservationTimeout);
                    });

                    PumpUntil(delegate
                    {
                        return activeStopConnected.IsSet && protocol.Connected && protocol.Communicated;
                    }, TimeSpan.FromSeconds(10), "Equipment did not establish the third TCP/HSMS session.");
                    log.Add("PASS post-recovery DKT protocol accepted another host");
                    PumpUntil(delegate
                    {
                        ThrowControlStatePublishFault(controlStatePublishFault);
                        return activeStopOnlineReady.IsSet &&
                            protocol.ControlState == GEM2_STANDARD.ControlState.Local &&
                            protocol.IsPeriodicPublisherRunning;
                    }, TimeSpan.FromSeconds(10), "Third host session did not reach Online Local.");
                    protocol.TickOnce();
                    PumpUntil(delegate
                    {
                        ThrowControlStatePublishFault(controlStatePublishFault);
                        return activeStopReady.IsSet;
                    }, TimeSpan.FromSeconds(20), "Third host session did not reach Online Local active-stop readiness.");

                    var activeStopElapsed = Stopwatch.StartNew();
                    protocol.Dispose();
                    activeStopElapsed.Stop();
                    protocol = null;
                    Require(activeStopElapsed.Elapsed <= ActiveStopUpperBound,
                        "Online Local Dispose exceeded " + ActiveStopUpperBound.TotalSeconds +
                        " seconds: " + activeStopElapsed.Elapsed + ".");
                    PumpUntil(delegate { return activeStopTask.IsCompleted; },
                        PeerStopObservationTimeout + TimeSpan.FromSeconds(2),
                        "Host did not observe equipment Stop during Online Local Dispose.");
                    activeStopTask.GetAwaiter().GetResult();
                    Require(!string.IsNullOrWhiteSpace(onlineStopObservation),
                        "Online Local Dispose produced no HSMS Stop observation.");
                    log.Add("PASS Online Local Dispose completed in " +
                            activeStopElapsed.Elapsed.TotalMilliseconds.ToString("F0") +
                            " ms and peer observed " + onlineStopObservation);
                }

                ValidateControlStateEvent(
                    activeStopOnlineLocal,
                    DktProtocolContract.ControlOnlineLocalCeid,
                    4,
                    log);
                ValidatePeriodic(activeStopPeriodic, log);
                log.Add("PASS third immediate TCP/HSMS session exercised Online Local active Stop");

                RunConnectedOfflineDisposeProbe(
                    log,
                    Path.Combine(reportRoot, "OfflineStop", "EZGEM.RPT"),
                    settings.SoftwareRevision);

                Require(File.ReadAllBytes(commonReportPath).SequenceEqual(commonReportSentinel),
                    "DKT modified the common application EZGEM.RPT file.");
                log.Add("PASS DKT used its dedicated report path and preserved the common EZGEM.RPT sentinel");
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                log.Add("PASS reconnect-capable protocol completed managed Stop/Dispose and forced GC");

                Require(bridge.FullProcessCaptureCount >= 1, "Periodic CEID 1100 did not capture the full P133S process snapshot.");
                log.Add("PASS periodic CEID 1100 used the full P133S process snapshot path");

                ValidateControlStateEvent(onlineLocal, DktProtocolContract.ControlOnlineLocalCeid, 4, log);
                ValidateControlStateEvent(offline, DktProtocolContract.ControlOfflineCeid, 1, log);
                ValidateControlStateEvent(onlineLocalAgain, DktProtocolContract.ControlOnlineLocalCeid, 4, log);
                ValidatePeriodic(periodic, log);
                ValidateControlStateEvent(offlineAgain, DktProtocolContract.ControlOfflineCeid, 1, log);
                log.Add("PASS repeated S1F15/S1F16 produced a second CEID 1000 in the same HSMS session");
                log.Add("PASS actual EZGem -> TCP/HSMS -> SECS-II decode -> S6F12 loopback");
                if (waitForTimer) log.Add("PASS actual 60-second periodic timer triggered CEID 1100");
                log.Add(string.Empty);
                log.Add("S6F11 CEID 1100 DECODED SML");
                log.Add(periodic.ToSml());
                WriteOutput(outputPath, log);
                return 0;
            }
            catch (Exception ex)
            {
                log.Add("FAIL " + ex);
                WriteOutput(outputPath, log);
                return 1;
            }
        }

        private static void RunConnectedOfflineDisposeProbe(
            List<string> log,
            string reportPath,
            string softwareRevision)
        {
            var port = ReserveLocalPort();
            var settings = new DktHsmsSettings
            {
                IpAddress = "127.0.0.1",
                Port = port,
                PassiveMode = true,
                DeviceId = 0,
                ModelName = "WIRE-OFFLINE-STOP",
                SoftwareRevision = softwareRevision,
                T3 = 10,
                T5 = 2,
                T6 = 2,
                T7 = 5,
                T8 = 2,
                RetryCount = 1,
                LinkTestInterval = 30
            };
            var bridge = new FakeDktBridge();
            var protocol = new DktGemProtocol(bridge, reportPath, settings);
            var completionTracker = new NativeReportCompletionTracker();
            protocol.EventOccurred += completionTracker.OnEventOccurred;
            Exception publishFault = null;
            protocol.ControlStatePublishFaulted += delegate(object sender, DktPublisherFaultEventArgs e)
            {
                publishFault = e.Exception;
            };
            protocol.Start();

            SecsItem onlineLocal = null;
            SecsItem offline = null;
            string stopObservation = null;
            using (var host = new LocalHsmsHost(log))
            {
                var connected = new ManualResetEventSlim(false);
                var offlineReady = new ManualResetEventSlim(false);
                var hostTask = Task.Run(delegate
                {
                    var onlineBaseline = completionTracker.CaptureCount(
                        DktProtocolContract.ControlOnlineLocalCeid);
                    host.ConnectAndEstablish(
                        "127.0.0.1",
                        port,
                        TimeSpan.FromSeconds(10),
                        settings.SoftwareRevision);
                    connected.Set();
                    onlineLocal = host.WaitForS6F11(
                        DktProtocolContract.ControlOnlineLocalCeid,
                        TimeSpan.FromSeconds(10));
                    completionTracker.WaitForNext(
                        DktProtocolContract.ControlOnlineLocalCeid,
                        onlineBaseline,
                        NativeReportCompletionTimeout,
                        log);
                    var offlineBaseline = completionTracker.CaptureCount(
                        DktProtocolContract.ControlOfflineCeid);
                    offline = host.RequestControlState(
                        false,
                        DktProtocolContract.ControlOfflineCeid,
                        TimeSpan.FromSeconds(10));
                    completionTracker.WaitForNext(
                        DktProtocolContract.ControlOfflineCeid,
                        offlineBaseline,
                        NativeReportCompletionTimeout,
                        log);
                    offlineReady.Set();
                    stopObservation = host.WaitForEquipmentStop(PeerStopObservationTimeout);
                });

                PumpUntil(delegate
                {
                    return connected.IsSet && protocol.Connected && protocol.Communicated;
                }, TimeSpan.FromSeconds(10), "Offline-stop probe did not establish TCP/HSMS.");
                PumpUntil(delegate
                {
                    ThrowControlStatePublishFault(publishFault);
                    return offlineReady.IsSet &&
                        protocol.ControlState == GEM2_STANDARD.ControlState.Offline &&
                        !protocol.IsPeriodicPublisherRunning;
                }, TimeSpan.FromSeconds(20), "Offline-stop probe did not reach Offline readiness.");

                var elapsed = Stopwatch.StartNew();
                protocol.Dispose();
                elapsed.Stop();
                protocol = null;
                Require(elapsed.Elapsed <= ActiveStopUpperBound,
                    "Offline Dispose exceeded " + ActiveStopUpperBound.TotalSeconds +
                    " seconds: " + elapsed.Elapsed + ".");
                PumpUntil(delegate { return hostTask.IsCompleted; },
                    PeerStopObservationTimeout + TimeSpan.FromSeconds(2),
                    "Host did not observe equipment Stop during Offline Dispose.");
                hostTask.GetAwaiter().GetResult();
                Require(!string.IsNullOrWhiteSpace(stopObservation),
                    "Offline Dispose produced no HSMS Stop observation.");
                log.Add("PASS Offline Dispose completed in " +
                        elapsed.Elapsed.TotalMilliseconds.ToString("F0") +
                        " ms and peer observed " + stopObservation);
            }

            ValidateControlStateEvent(
                onlineLocal,
                DktProtocolContract.ControlOnlineLocalCeid,
                4,
                log);
            ValidateControlStateEvent(
                offline,
                DktProtocolContract.ControlOfflineCeid,
                1,
                log);
            log.Add("PASS connected Offline active Stop completed without an artificial callback delay");
        }

        internal static void ValidatePeriodic(SecsItem root, IList<string> log)
        {
            ValidatePeriodic(root, log, true);
        }

        internal static void ValidateLivePeriodic(SecsItem root, IList<string> log)
        {
            ValidatePeriodic(root, log, false);
        }

        private static void ValidatePeriodic(SecsItem root, IList<string> log, bool requireFixtureRows)
        {
            Require(root.IsList && root.Children.Count == 3, "S6F11 root must be L[3].");
            Require(root.Children[1].AsInt64() == 1100, "S6F11 CEID must be 1100.");
            var reports = root.Children[2];
            Require(reports.IsList && reports.Children.Count == 4, "CEID 1100 must contain four reports.");
            var expected = new Dictionary<int, int> { { 1100, 7 }, { 1101, 8 }, { 1102, 12 }, { 1103, 10 } };
            var decodedReportIds = new HashSet<int>();
            foreach (var report in reports.Children)
            {
                Require(report.IsList && report.Children.Count == 2, "Report entry must be L[2].");
                var rptid = checked((int)report.Children[0].AsInt64());
                var values = report.Children[1];
                Require(expected.ContainsKey(rptid), "Unexpected RPTID " + rptid);
                Require(decodedReportIds.Add(rptid), "Duplicate RPTID " + rptid + ".");
                Require(values.IsList && values.Children.Count == expected[rptid], "RPTID " + rptid + " value count mismatch.");
                log.Add("PASS RPTID " + rptid + " decoded with " + values.Children.Count + " VIDs");
                if (rptid == 1101) ValidateTemperatures(values, log, requireFixtureRows);
                if (rptid == 1103) ValidateRtpm(values, log, requireFixtureRows);
            }
            Require(decodedReportIds.Count == expected.Count, "CEID 1100 does not contain every required RPTID.");
        }

        internal static void ValidateLiveControlStateEvent(SecsItem root, int expectedCeid, int expectedControlStatus, IList<string> log)
        {
            var values = ValidateControlStateEventStructure(root, expectedCeid, expectedControlStatus);
            var equipmentStatus = values.Children[1].AsInt64();
            Require(equipmentStatus == 1 || equipmentStatus == 2 || equipmentStatus == 4, "Equipment Status must be Down, Idle, or Run for CEID " + expectedCeid + ".");
            Require(values.Children[2].Value is string, "Recipe context must be ASCII for CEID " + expectedCeid + ".");
            Require(values.Children[3].Value is string, "Job context must be ASCII for CEID " + expectedCeid + ".");
            var alarmCode = values.Children[4].Value as byte[];
            Require(alarmCode != null && alarmCode.Length == 1, "Alarm state must be one binary byte for CEID " + expectedCeid + ".");
            values.Children[5].AsInt64();
            Require(values.Children[6].Value is string, "Alarm text must be ASCII for CEID " + expectedCeid + ".");
            log.Add("PASS live CEID " + expectedCeid + " RPTID 1100 decoded with seven context values");
            log.Add("INFO live context EQP_STATUS=" + equipmentStatus +
                    ", RECIPE=\"" + (string)values.Children[2].Value +
                    "\", JOB=\"" + (string)values.Children[3].Value + "\"");
        }

        private static void ValidateControlStateEvent(SecsItem root, int expectedCeid, int expectedControlStatus, IList<string> log)
        {
            var values = ValidateControlStateEventStructure(root, expectedCeid, expectedControlStatus);
            Require(values.Children[1].AsInt64() == 4, "Equipment Status SVID is not the live Run value for CEID " + expectedCeid + ".");
            Require(string.Equals(values.Children[2].Value as string, "DKT_FAKE_PROFILE", StringComparison.Ordinal), "Recipe context is not refreshed for CEID " + expectedCeid + ".");
            Require(string.Equals(values.Children[3].Value as string, "DKT_FAKE_PROFILE", StringComparison.Ordinal), "Job context is not refreshed for CEID " + expectedCeid + ".");
            var alarmCode = values.Children[4].Value as byte[];
            Require(alarmCode != null && alarmCode.Length == 1 && alarmCode[0] == 0, "Alarm state must be neutral for CEID " + expectedCeid + ".");
            Require(values.Children[5].AsInt64() == 0, "Alarm ID must be neutral for CEID " + expectedCeid + ".");
            Require(string.Equals(values.Children[6].Value as string, string.Empty, StringComparison.Ordinal), "Alarm text must be empty for CEID " + expectedCeid + ".");
            log.Add("PASS CEID " + expectedCeid + " RPTID 1100 contains all seven refreshed context values");
        }

        private static SecsItem ValidateControlStateEventStructure(SecsItem root, int expectedCeid, int expectedControlStatus)
        {
            Require(root != null && root.IsList && root.Children.Count == 3, "Control-state S6F11 root must be L[3].");
            Require(root.Children[1].AsInt64() == expectedCeid, "Control-state S6F11 CEID mismatch.");
            var reports = root.Children[2];
            Require(reports.IsList && reports.Children.Count == 1, "Control-state event must contain one report.");
            var report = reports.Children[0];
            Require(report.IsList && report.Children.Count == 2, "Control-state report entry must be L[2].");
            Require(report.Children[0].AsInt64() == DktProtocolContract.ContextReportId, "Control-state report must use RPTID 1100.");
            var values = report.Children[1];
            Require(values.IsList && values.Children.Count == 7, "Control-state RPTID 1100 must contain seven VIDs.");
            Require(values.Children[0].AsInt64() == expectedControlStatus, "Control Status SVID is not refreshed for CEID " + expectedCeid + ".");
            return values;
        }

        private static void ValidateRtpm(SecsItem values, IList<string> log, bool requireFixtureRows)
        {
            var status = values.Children[0].AsInt64();
            var maximumSignedPwi = AsSingle(values.Children[1], "RTPM maximum signed PWI");
            var dataReady = values.Children[2].AsInt64();
            var resultTime = values.Children[3].Value as string;
            var resultSequence = values.Children[4].AsInt64();
            var quality = values.Children[5].AsInt64();
            var profileName = values.Children[6].Value as string;

            Require(status >= (byte)RtpmResultStatus.Ready && status <= (byte)RtpmResultStatus.SpecOut, "RTPM result status is outside 0..2.");
            Require(!float.IsNaN(maximumSignedPwi) && !float.IsInfinity(maximumSignedPwi), "RTPM maximum signed PWI must be finite.");
            Require(dataReady == 1, "RTPM DataReady must be 1 for CEID 1100.");
            Require(IsSecsTimestamp(resultTime), "RTPM result time must be a 16-digit SECS timestamp with hundredths.");
            Require(resultSequence > 0, "RTPM result sequence must be greater than zero.");
            Require(quality == (byte)DktDataQuality.Good, "RTPM data quality must be Good for a completed live result.");
            Require(!string.IsNullOrWhiteSpace(profileName), "RTPM profile name must not be empty.");

            var sensorList = LabeledPayload(values.Children[7], "RTPM_SENSOR_TEMPERATURE");
            Require(sensorList.IsList, "RTPM sensor value must be a list.");
            Require(sensorList.Children.Count <= 20, "RTPM sensor list exceeds 20 rows.");
            Require(sensorList.Children.All(RowHas(3)), "RTPM sensor row must be L[3].");
            var sensorNumbers = new HashSet<int>();
            foreach (var sensor in sensorList.Children)
            {
                var number = ReadIdentifier(sensor.Children[0], "T", 20);
                Require(sensorNumbers.Add(number), "Duplicate RTPM sensor identifier.");
                var temperature = AsFiniteSingle(sensor.Children[1], "RTPM sensor temperature");
                Require(sensor.Children[2].Format == 0xA4 && sensor.Children[2].AsInt64() == 0,
                    "Ready sensor quality must be U1 Good.");
                if (requireFixtureRows) Require(temperature == 20 + number, "Fixture sensor temperature mismatch.");
            }
            ValidateResultRows(values.Children[8], "CH", requireFixtureRows ? new[] { 1, 3, 12 } : null);
            ValidateResultRows(values.Children[9], "TC", requireFixtureRows ? new[] { 2, 7 } : null);
            if (requireFixtureRows)
            {
                Require(status == (byte)RtpmResultStatus.SpecIn, "RTPM fixture status must be SpecIn.");
                Require(Math.Abs(maximumSignedPwi - 72.5f) < 0.001f, "RTPM fixture maximum signed PWI mismatch.");
                Require(resultSequence == 1, "RTPM fixture result sequence mismatch.");
                Require(string.Equals(profileName, "DKT_FAKE_PROFILE", StringComparison.Ordinal), "RTPM fixture profile name mismatch.");
                Require(sensorNumbers.SetEquals(Enumerable.Range(1, 17)), "RTPM fixture sensor identifiers must be T1..T17.");
                log.Add("PASS RTPM scalars decoded: DataReady=1, Quality=Good, Seq=1, Profile=DKT_FAKE_PROFILE");
                log.Add("PASS DKT 1.1 OBJECT: T1..T17, CH1/CH3/CH12, TC2/TC7; sixteen A/U1/F4 slots with valid zero, missing zero and signed values");
            }
            else
            {
                Require(sensorList.Children.Count > 0, "Live RTPM sensor list must not be empty when DataReady=1.");
                Require(LabeledPayload(values.Children[8], "RTPM_CH_REFERENCE_RESULT").Children.Count +
                    LabeledPayload(values.Children[9], "RTPM_TC_CALCULATED_RESULT").Children.Count > 0,
                    "A live ready result must contain at least one CH or TC row.");
                log.Add("PASS live RTPM scalars: DataReady=1, Quality=Good, Seq=" + resultSequence +
                        ", Profile=\"" + profileName + "\", MaxSignedPWI=" +
                        maximumSignedPwi.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
                log.Add("PASS live RTPM OBJECT decoded: Sensor " + sensorList.Children.Count + " rows; labeled CH/TC rows contain sixteen A/U1/F4 slots");
            }
        }

        private static void ValidateTemperatures(SecsItem values, IList<string> log, bool fixture)
        {
            for (var group = 0; group < TemperatureLabels.Length; group++)
            {
                var payload = LabeledPayload(values.Children[group], TemperatureLabels[group]);
                Require(payload.Children.Count == TemperatureCounts[group], "Temperature group count mismatch: " + TemperatureLabels[group]);
                for (var zone = 0; zone < payload.Children.Count; zone++)
                {
                    var item = payload.Children[zone];
                    Require(item.Format == 0xB0, "Temperature value must be U4.");
                    if (fixture) Require(item.AsInt64() == FixtureTemperatures[group][zone], "Temperature group order/value mismatch.");
                }
            }
            log.Add("PASS eight labeled temperature OBJECT lists: Entry SV/PV, Heat Top SV/PV, Heat Bottom SV/PV, Cool SV/PV");
        }

        private static SecsItem LabeledPayload(SecsItem outer, string label)
        {
            Require(outer.IsList && outer.Children.Count == 2, label + " must be L[2].");
            Require(outer.Children[0].Format == 0x40 && string.Equals(outer.Children[0].Value as string, label, StringComparison.Ordinal),
                "ASCII OBJECT label mismatch: " + label);
            Require(outer.Children[1].IsList, label + " payload must be a list.");
            return outer.Children[1];
        }

        private static int ReadIdentifier(SecsItem item, string prefix, int maximum)
        {
            var value = item.Value as string;
            int number = 0;
            Require(item.Format == 0x40 && value != null && value.StartsWith(prefix, StringComparison.Ordinal) &&
                int.TryParse(value.Substring(prefix.Length), System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out number) && number >= 1 && number <= maximum &&
                value == prefix + number.ToString(System.Globalization.CultureInfo.InvariantCulture), "Invalid ASCII " + prefix + " identifier.");
            return number;
        }

        private static void ValidateResultRows(SecsItem outer, string prefix, int[] fixtureChannels)
        {
            var payload = LabeledPayload(outer, prefix == "CH" ? "RTPM_CH_REFERENCE_RESULT" : "RTPM_TC_CALCULATED_RESULT");
            Require(payload.Children.Count <= 12, prefix + " result list exceeds 12 rows.");
            var channels = new HashSet<int>();
            foreach (var row in payload.Children)
            {
                Require(row.IsList && row.Children.Count == 2, prefix + " result row must be L[2].");
                var channel = ReadIdentifier(row.Children[0], prefix, 12);
                Require(channels.Add(channel), "Duplicate " + prefix + " result identifier.");
                var slots = row.Children[1];
                Require(slots.IsList && slots.Children.Count == 16, prefix + " row must contain sixteen result slots.");
                for (var index = 0; index < ResultCodes.Length; index++)
                {
                    var slot = slots.Children[index];
                    Require(slot.IsList && slot.Children.Count == 3, "Result slot must contain A/U1/F4.");
                    Require(slot.Children[0].Format == 0x40 && string.Equals(slot.Children[0].Value as string,
                        ResultCodes[index], StringComparison.Ordinal), "Result code/order mismatch.");
                    var validity = slot.Children[1];
                    Require(validity.Format == 0xA4 && (validity.AsInt64() == 0 || validity.AsInt64() == 1), "Result validity must be U1 0 or 1.");
                    var numeric = AsFiniteSingle(slot.Children[2], "Result value");
                    if (validity.AsInt64() == 0) Require(numeric == 0f, "Missing result must carry F4 zero.");
                    if (fixtureChannels != null)
                    {
                        var expected = index == 0 || index == 1 ? 0f : index == 15 ? -1.25f : channel * 100 + index + 0.25f;
                        Require(validity.AsInt64() == (index == 1 ? 0 : 1), "Fixture validity must distinguish missing and actual zero.");
                        Require(numeric == expected, "Fixture result value mismatch.");
                    }
                }
            }
            if (fixtureChannels != null) Require(channels.SetEquals(fixtureChannels), prefix + " sparse fixture identifiers mismatch.");
        }

        private static float AsFiniteSingle(SecsItem item, string name)
        {
            Require(item.Format == 0x90, name + " must be F4.");
            var value = AsSingle(item, name);
            Require(!float.IsNaN(value) && !float.IsInfinity(value), name + " must be finite.");
            return value;
        }

        private static float AsSingle(SecsItem item, string name)
        {
            if (item != null && item.Value is float)
                return (float)item.Value;
            throw new InvalidOperationException(name + " must be F4.");
        }

        private static bool IsSecsTimestamp(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 16)
                return false;
            for (var index = 0; index < value.Length; index++)
                if (value[index] < '0' || value[index] > '9')
                    return false;
            return true;
        }

        private static Func<SecsItem, bool> RowHas(int count)
        {
            return delegate(SecsItem item) { return item.IsList && item.Children.Count == count; };
        }

        private static int ReserveLocalPort()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            return port;
        }

        private static void PumpUntil(Func<bool> predicate, TimeSpan timeout, string failure)
        {
            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                if (predicate()) return;
                Application.DoEvents();
                Thread.Sleep(10);
            }
            throw new TimeoutException(failure);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static void ThrowControlStatePublishFault(Exception exception)
        {
            if (exception != null)
                throw new InvalidOperationException("DKT control-state event publish failed.", exception);
        }

        private static void WriteOutput(string outputPath, IEnumerable<string> lines)
        {
            var fullPath = Path.GetFullPath(string.IsNullOrWhiteSpace(outputPath) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DKT_HSMS_WIRE_TEST.log") : outputPath);
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            File.WriteAllLines(fullPath, lines);
        }
    }
}
