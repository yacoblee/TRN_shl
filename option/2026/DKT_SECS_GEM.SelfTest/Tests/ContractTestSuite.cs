using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using System.Windows.Forms;
using DktSecsGem.Contract;
using DktSecsGem.Core;
using DktSecsGem.Gem;
using DktSecsGem.Integration;
using DktSecsGem.Models;
using DktSecsGem.SelfTest.Fakes;
using DktSecsGem.Serialization;
using DktSecsGem.UI;
using TsmReference;

namespace DktSecsGem.SelfTest.Tests
{
    internal sealed class SelfTestResult
    {
        private readonly List<string> _lines = new List<string>();
        public bool Passed { get; set; }
        public IList<string> Lines { get { return _lines.AsReadOnly(); } }
        public void Add(string value) { _lines.Add(value); }
    }

    internal static class ContractTestSuite
    {
        public static SelfTestResult RunAll()
        {
            var result = new SelfTestResult { Passed = true };
            Run(result, "CEID/RPTID/VID contract", TestIdentifiers);
            Run(result, "periodic publisher and process sequence", TestPublisher);
            Run(result, "DKT connection settings", TestConnectionSettings);
            Run(result, "DKT settings dialog supplies application revision", TestSettingsDialogRevision);
            Run(result, "DKT monitoring menu lifecycle", TestMonitoringMenu);
            Run(result, "DKT passive listener recovery", TestPassiveListenerRecovery);
            Run(result, "DKT active session recovery", TestActiveSessionRecovery);
            Run(result, "DKT native CEID 1001 completion correlation", TestNativeReportCompletionCorrelation);
            Run(result, "DKT default report path is isolated", TestDefaultReportPath);
            Run(result, "RTPM Sensor/CH/TC OBJECT lists", TestObjectSerialization);
            Run(result, "CEID report mapping", TestReportDefinition);
            Run(result, "Immediate state and alarm deduplication", TestImmediateReports);
            Run(result, "Strict S2F41 rejection", TestRemoteCommand);
            Run(result, "RTPM saved file source disposes and reopens without modifying results", TestRtpmFileSourceLifecycle);
            Run(result, "Control-state context bypasses full P133S validation", TestControlStateContextIsolation);
            return result;
        }

        private static void TestIdentifiers()
        {
            Equal(1000, DktProtocolContract.ControlOfflineCeid, "Offline CEID");
            Equal(1001, DktProtocolContract.ControlOnlineLocalCeid, "Online Local CEID");
            Equal(1100, DktProtocolContract.PeriodicCeid, "periodic CEID");
            Equal(1100, DktProtocolContract.ContextReportId, "context RPTID");
            Equal(1101, DktProtocolContract.TemperatureReportId, "temperature RPTID");
            Equal(1102, DktProtocolContract.ProcessReportId, "process RPTID");
            Equal(1103, DktProtocolContract.RtpmReportId, "RTPM RPTID");
            Equal(60, (int)DktProtocolContract.DefaultPublishInterval.TotalSeconds, "period seconds");
            Equal(7, DktProtocolContract.GetContextReportSvids().Count, "context VID count");
            Equal(8, DktProtocolContract.GetTemperatureReportSvids().Count, "temperature OBJECT VID count");
            Equal(12, DktProtocolContract.GetProcessReportSvids().Count, "process VID count");
            Equal(10, DktProtocolContract.GetRtpmReportSvids().Count, "RTPM VID count");
            Equal("DKT-1.1", DktProtocolContract.ContractVersion, "contract version");
            Equal(97, DktProtocolContract.GetSvidDefinitions().Count, "total SVID count");
            Equal(97, DktProtocolContract.GetSvidDefinitions().Select(x => x.Id).Distinct().Count(), "unique SVID count");
            True(DktProtocolContract.GetSvidDefinitions().All(x => x.Id < 7000), "unexpected private SVID range");
            Equal(1, (int)DktEquipmentState.Down, "Down code");
            Equal(2, (int)DktEquipmentState.Idle, "Idle code");
            Equal(4, (int)DktEquipmentState.Run, "Run code");
        }

        private static void TestPublisher()
        {
            var bridge = new FakeDktBridge();
            var sink = new RecordingReportSink();
            using (var publisher = new PeriodicSnapshotPublisher(bridge, sink))
            {
                var publishedCount = 0;
                publisher.Published += delegate { publishedCount++; };
                var first = publisher.TickOnce();
                var second = publisher.TickOnce();
                Equal(1U, first.Process.SampleSequence, "first process sequence");
                Equal(2U, second.Process.SampleSequence, "second process sequence");
                Equal(first.Rtpm.ResultSequence, second.Rtpm.ResultSequence, "unchanged RTPM result sequence");
                Equal(2, sink.PublishCount, "publish count");
                Equal(2, publishedCount, "successful Published event count");

                sink.PublishResult = false;
                publisher.TickOnce();
                Equal(3, sink.PublishCount, "failed publish attempt count");
                Equal(2, publishedCount, "failed sink result must not raise Published");
            }
        }

        private static void TestDefaultReportPath()
        {
            var protocol = new DktGemProtocol(new FakeDktBridge());
            try
            {
                var expected = Path.GetFullPath(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Settings",
                    "DKT_SECS_GEM",
                    "EZGEM.RPT"));
                Equal(expected, protocol.ReportFilePath, "default DKT report path");
            }
            finally
            {
                protocol.Dispose();
            }
        }

        private sealed class MenuHostProxy : RealProxy
        {
            internal readonly List<ToolStripMenuItem> Menus = new List<ToolStripMenuItem>();
            internal MenuHostProxy(Type type) : base(type) { }

            public override IMessage Invoke(IMessage message)
            {
                var call = (IMethodCallMessage)message;
                object result = null;
                switch (call.MethodName)
                {
                    case "get_Culture": result = CultureInfo.GetCultureInfo("en-US"); break;
                    case "AddMenu": Menus.Add((ToolStripMenuItem)call.Args[0]); break;
                    case "RemoveMenu": Menus.Remove((ToolStripMenuItem)call.Args[0]); break;
                    default: return new ReturnMessage(new NotSupportedException(call.MethodName), call);
                }
                return new ReturnMessage(result, null, 0, call.LogicalCallContext, call);
            }
        }

        private static void TestMonitoringMenu()
        {
            var host = new MenuHostProxy(typeof(IRF));
            var rtpm = new MenuHostProxy(typeof(IRtpmData));
            var owner = new DktSecsGem.Main.DktSecsGem(
                (IRF)host.GetTransparentProxy(), (IRtpmData)rtpm.GetTransparentProxy(),
                "SELF-TEST", Application.ProductVersion);
            var initMenu = owner.GetType().GetMethod("InitMenu", BindingFlags.Instance | BindingFlags.NonPublic);
            try
            {
                initMenu.Invoke(owner, new object[] { true });
                initMenu.Invoke(owner, new object[] { true });
                Equal(1, host.Menus.Count, "one monitoring menu");
                var commands = host.Menus[0].DropDownItems.Cast<ToolStripItem>().Select(item => item.Text).ToArray();
                Equal("Show Settings|Show Logs|Show SECS/GEM Logs",
                    string.Join("|", commands), "monitoring menu commands");
            }
            finally
            {
                initMenu.Invoke(owner, new object[] { false });
            }
            Equal(0, host.Menus.Count, "monitoring menu removed");
        }

        private static void TestSettingsDialogRevision()
        {
            using (var dialog = new SettingsDialog())
            {
                var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var dialogType = typeof(SettingsDialog);
                var modelName = (TextBox)dialogType.GetField("txtModelName", flags).GetValue(dialog);
                var communicationType = (ComboBox)dialogType.GetField("cmbCommType", flags).GetValue(dialog);
                var buildCandidate = dialogType.GetMethod("BuildCandidate", flags);
                modelName.Text = "SELF-TEST";

                for (var index = 0; index < 2; index++)
                {
                    communicationType.SelectedIndex = index;
                    DktHsmsSettings candidate;
                    try { candidate = (DktHsmsSettings)buildCandidate.Invoke(dialog, null); }
                    catch (TargetInvocationException ex) { throw ex.InnerException ?? ex; }

                    Equal(Application.ProductVersion, candidate.SoftwareRevision, "settings application revision");
                    Equal(index == 1, candidate.PassiveMode, "settings connection mode");
                    Equal("SELF-TEST", candidate.ModelName, "settings model name");
                    candidate.Validate();
                }
            }
        }

        private static void TestConnectionSettings()
        {
            var settings = new DktHsmsSettings();
            Equal(1, settings.PeriodicReportIntervalMinutes, "default report interval minutes");
            var rejected = false;
            try { settings.Validate(); }
            catch (InvalidOperationException) { rejected = true; }
            True(rejected, "required model name");

            settings.ModelName = "SELF-TEST";
            settings.SoftwareRevision = "7.33.29";
            settings.PeriodicReportIntervalMinutes = 15;
            settings.IpAddress = "192.168.0.10";
            settings.Port = 65535;
            settings.DeviceId = 255;
            settings.T3 = settings.T5 = settings.T6 = settings.T7 = settings.T8 = 255;
            settings.RetryCount = settings.LinkTestInterval = 255;
            settings.Validate();
            Equal(TimeSpan.FromMinutes(15), settings.GetPeriodicReportInterval(), "configured report interval");

            settings.DeviceId = 256;
            rejected = false;
            try { settings.Validate(); }
            catch (InvalidOperationException) { rejected = true; }
            True(rejected, "U1 Device ID range");

            settings.DeviceId = 0;
            settings.PeriodicReportIntervalMinutes = 0;
            rejected = false;
            try { settings.GetPeriodicReportInterval(); }
            catch (InvalidOperationException) { rejected = true; }
            True(rejected, "zero report interval");

            settings.PeriodicReportIntervalMinutes = 1441;
            rejected = false;
            try { settings.GetPeriodicReportInterval(); }
            catch (InvalidOperationException) { rejected = true; }
            True(rejected, "report interval upper bound");

            settings.PeriodicReportIntervalMinutes = 1;
            settings.IpAddress = "::1";
            rejected = false;
            try { settings.Validate(); }
            catch (InvalidOperationException) { rejected = true; }
            True(rejected, "IPv4-only HSMS address");

            settings.IpAddress = "127.0.0.1";
            settings.ModelName = new string('M', 21);
            rejected = false;
            try { settings.Validate(); }
            catch (InvalidOperationException) { rejected = true; }
            True(rejected, "MDLN A[20] limit");

            settings.ModelName = "TRN III-P133S";
            settings.SoftwareRevision = new string('V', 21);
            rejected = false;
            try { settings.Validate(); }
            catch (InvalidOperationException) { rejected = true; }
            True(rejected, "SOFTREV A[20] limit");
        }

        private static void TestActiveSessionRecovery()
        {
            var now = new DateTime(2026, 9, 29, 0, 0, 0, DateTimeKind.Utc);
            var recovery = new DktHsmsSessionRecovery(
                delegate { return now; },
                delegate { throw new InvalidOperationException("Active must not probe a local listener."); },
                TimeSpan.FromSeconds(3));
            var settings = new DktHsmsSettings { PassiveMode = false, T3 = 1 };
            recovery.Configure(settings);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(30);
            True(!recovery.ShouldRestart(), "initial Active connection retry belongs to native T5");

            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(30);
            True(!recovery.ShouldRestart(), "absent Active host must keep native T5 retry");
            recovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(2);
            True(!recovery.ShouldRestart(), "Active reconnect must allow current-session acknowledgement");
            now = now.AddSeconds(1);
            True(!recovery.ShouldRestart(true), "Active recovery must allow native T3 from actual CEID send");
            True(recovery.ShouldRestart(), "unverified Active reconnect must request DKT recovery");
            True(recovery.HasPendingRestartRequest, "Active recovery must reach the owner restart gate");
            True(!recovery.ShouldRestart(), "one Active incident must not issue duplicate restarts");
            var current = recovery.CaptureIncidentGeneration();
            True(recovery.TryVerifySession(current), "current CEID 1001 must cancel an unclaimed Active restart");
            True(!recovery.HasPendingRestartRequest, "verified Active session must cancel pending recovery");

            recovery.OnConnectedChanged(false, true);
            recovery.OnConnectedChanged(true, false);
            var stale = recovery.CaptureIncidentGeneration();
            recovery.OnConnectedChanged(false, true);
            recovery.OnConnectedChanged(true, false);
            True(!recovery.TryVerifySession(stale), "old Active completion must not verify a new connection");
            now = now.AddSeconds(3);
            True(recovery.ShouldRestart(), "new Active connection must still require verification");
            recovery.OnExpectedOffline();
            recovery.OnConnectedChanged(false, false);
            recovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(30);
            True(!recovery.ShouldRestart(), "explicit Active Offline must not be automatically restarted Online");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            recovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(3);
            True(recovery.ShouldRestart(), "Active failure probe must claim a restart");
            recovery.OnConnectedChanged(false, true);
            True(recovery.TryOnRestartFailed(recovery.CaptureIncidentGeneration()),
                "failed Active lifecycle restart must remain retryable");
            now = now.AddSeconds(4);
            True(!recovery.ShouldRestart(), "failed Active restart must respect cooldown");
            now = now.AddSeconds(1);
            True(recovery.ShouldRestart(true), "failed Active restart must retry even with an old pending completion");
            recovery.Reset();
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(30);
            True(!recovery.ShouldRestart() && !recovery.HasPendingRestartRequest,
                "Reset must disable recovery in both modes");

            settings.T3 = 10;
            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(30);
            recovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(10);
            True(!recovery.ShouldRestart(), "Active verification must allow the configured T3 response time");
            True(recovery.TryVerifySession(recovery.CaptureIncidentGeneration()),
                "a slow current-session ACK within T3 must verify Active reconnect");
            now = now.AddSeconds(2);
            True(!recovery.ShouldRestart(), "valid slow ACK must prevent recovery after the grace period");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            var failedBeforeOffline = recovery.CaptureIncidentGeneration();
            recovery.OnExpectedOffline();
            recovery.OnConnectedChanged(false, false);
            True(!recovery.TryOnRestartFailed(failedBeforeOffline),
                "late restart failure must not override a newer explicit Offline request");
            now = now.AddSeconds(30);
            True(!recovery.ShouldRestart(), "late failure must not restart Offline equipment Online");
        }

        private static void TestPassiveListenerRecovery()
        {
            var now = new DateTime(2026, 9, 3, 0, 0, 0, DateTimeKind.Utc);
            bool? listenerState = false;
            var listenerProbeThrows = false;
            var settings = new DktHsmsSettings
            {
                PassiveMode = true,
                IpAddress = "127.0.0.1",
                Port = 5000
            };
            var recovery = new DktHsmsSessionRecovery(
                delegate { return now; },
                delegate(string ipAddress, int port)
                {
                    Equal("127.0.0.1", ipAddress, "recovery listener IP");
                    Equal(5000, port, "recovery listener port");
                    if (listenerProbeThrows)
                        throw new InvalidOperationException("listener probe failure");
                    return listenerState;
                },
                TimeSpan.FromSeconds(3));

            recovery.Configure(settings);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(10);
            True(!recovery.ShouldRestart(), "initial disconnected state must not restart");

            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(2);
            True(!recovery.ShouldRestart(), "listener recovery grace period");
            now = now.AddSeconds(1);
            listenerState = true;
            True(!recovery.ShouldRestart(), "native listener recovery must not restart protocol");

            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(3);
            listenerState = false;
            True(!recovery.ShouldRestart(), "first missing listener sample must not restart");
            now = now.AddSeconds(1);
            True(recovery.ShouldRestart(), "consecutive missing passive listener must request restart");
            True(!recovery.ShouldRestart(), "one disconnect must request only one restart");

            settings.PassiveMode = false;
            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(10);
            True(!recovery.ShouldRestart(), "active mode must not use passive listener recovery");

            settings.PassiveMode = true;
            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(3);
            listenerState = false;
            True(!recovery.ShouldRestart(), "first missing sample before unknown listener state");
            now = now.AddSeconds(1);
            listenerState = null;
            True(!recovery.ShouldRestart(), "unknown listener state must break consecutive missing samples");
            now = now.AddSeconds(1);
            listenerState = false;
            True(!recovery.ShouldRestart(), "missing sample after unknown state must start a new sequence");
            now = now.AddSeconds(1);
            True(recovery.ShouldRestart(), "two new missing samples after unknown state must request restart");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(3);
            True(!recovery.ShouldRestart(), "first missing sample before listener probe exception");
            now = now.AddSeconds(1);
            listenerProbeThrows = true;
            True(!recovery.ShouldRestart(), "listener probe exception must break consecutive missing samples");
            listenerProbeThrows = false;
            now = now.AddSeconds(1);
            True(!recovery.ShouldRestart(), "missing sample after listener probe exception must start a new sequence");
            now = now.AddSeconds(1);
            True(recovery.ShouldRestart(), "two new missing samples after listener probe exception must request restart");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(1);
            recovery.OnConnectedChanged(true, false);
            var healthyIncidentGeneration = recovery.CaptureIncidentGeneration();
            True(recovery.TryVerifySession(healthyIncidentGeneration),
                "current CEID 1001 must verify the healthy reconnect generation");
            now = now.AddSeconds(2);
            listenerState = true;
            True(!recovery.ShouldRestart(), "verified CEID 1001 must keep a healthy quick reconnect");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(1);
            recovery.OnConnectedChanged(true, false);
            var staleIncidentGeneration = recovery.CaptureIncidentGeneration();
            recovery.OnConnectedChanged(false, true);
            True(!recovery.TryVerifySession(staleIncidentGeneration),
                "CEID 1001 snapshot must not clear a newer dirty disconnect incident");
            now = now.AddSeconds(3);
            True(recovery.ShouldRestart(),
                "new dirty disconnect after CEID 1001 snapshot must remain recoverable");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(1);
            recovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(2);
            True(recovery.ShouldRestart(), "quick reconnect without verified CEID 1001 must restart");
            True(recovery.HasPendingRestartRequest, "dirty disconnect must expose the pending restart request");
            True(!recovery.ShouldRestart(), "dirty disconnect must request only one restart at a time");

            var lateIncidentGeneration = recovery.CaptureIncidentGeneration();
            True(recovery.TryVerifySession(lateIncidentGeneration),
                "current CEID 1001 must cancel an unclaimed restart request");
            True(!recovery.HasPendingRestartRequest,
                "CEID 1001 arriving after ShouldRestart must cancel the unclaimed restart");
            now = now.AddSeconds(10);
            True(!recovery.ShouldRestart(),
                "cancelled restart must not be treated as a failed restart");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(1);
            recovery.OnConnectedChanged(true, false);
            now = now.AddSeconds(2);
            True(recovery.ShouldRestart(), "unverified reconnect must create a new restart request");
            True(recovery.HasPendingRestartRequest, "actual restart attempt must retain its request");
            var failedRestartGeneration = recovery.CaptureIncidentGeneration();
            True(recovery.TryOnRestartFailed(failedRestartGeneration),
                "current restart failure must enter cooldown");
            True(!recovery.HasPendingRestartRequest,
                "failed actual restart must move from pending into cooldown");
            now = now.AddSeconds(4);
            True(!recovery.ShouldRestart(), "failed restart must observe the five second cooldown");
            now = now.AddSeconds(1);
            True(recovery.ShouldRestart(), "failed restart must become retryable after five seconds");
            True(recovery.HasPendingRestartRequest, "retry must publish a new restart request");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            recovery.OnConnectedChanged(true, false);
            var staleFailureGeneration = recovery.CaptureIncidentGeneration();
            True(recovery.TryVerifySession(staleFailureGeneration),
                "current native CEID 1001 completion must verify the session");
            True(!recovery.TryOnRestartFailed(staleFailureGeneration),
                "stale restart failure must not rearm after a newer verified session");
            now = now.AddSeconds(10);
            True(!recovery.ShouldRestart(),
                "verified session must remain healthy after stale failure completion");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.ReconcileRetainedProtocol(false, false);
            now = now.AddSeconds(4);
            True(!recovery.ShouldRestart(),
                "retained failed protocol must observe the five second retry cooldown");
            now = now.AddSeconds(1);
            True(recovery.ShouldRestart(),
                "retained failed protocol must become automatically retryable");

            settings.PassiveMode = false;
            recovery.Configure(settings);
            recovery.ReconcileRetainedProtocol(false, false);
            now = now.AddSeconds(10);
            True(recovery.ShouldRestart(),
                "failed retained Active protocol must enter lifecycle recovery after cooldown");
            settings.PassiveMode = true;

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnConnectedChanged(false, true);
            now = now.AddSeconds(3);
            True(recovery.ShouldRestart(),
                "dirty disconnect must first create a restart request before expected Offline");
            recovery.OnExpectedOffline();
            now = now.AddSeconds(10);
            listenerState = false;
            True(!recovery.ShouldRestart(),
                "expected Offline must cancel a prior dirty restart request");

            recovery.Configure(settings);
            recovery.OnConnectedChanged(true, false);
            recovery.OnExpectedOffline();
            recovery.OnConnectedChanged(false, false);
            now = now.AddSeconds(10);
            True(!recovery.ShouldRestart(),
                "expected Offline disconnect must not arm passive auto restart");

            var oldProtocol = new object();
            var newProtocol = new object();
            True(!DktProtocolConnectionCallbackGate.ShouldTrack(
                    oldProtocol, oldProtocol, oldProtocol, false, false),
                "old protocol Stop callback must be ignored during restart");
            True(DktProtocolConnectionCallbackGate.ShouldTrack(
                    oldProtocol, oldProtocol, oldProtocol, false, true),
                "old protocol reconnect callback must remain observable if Stop fails");

            // StartProtocol.Configure는 이전 restart request를 정리한다.
            recovery.Configure(settings);
            True(DktProtocolConnectionCallbackGate.ShouldTrack(
                    newProtocol, newProtocol, null, false, true),
                "new protocol connected callback must be tracked during restart");
            recovery.OnConnectedChanged(true, false);
            True(DktProtocolConnectionCallbackGate.ShouldTrack(
                    newProtocol, newProtocol, null, false, false),
                "new protocol disconnected callback must be tracked during restart");
            True(DktProtocolConnectionCallbackGate.RequiresSessionVerification(
                    false, true, null),
                "new protocol disconnect during native Start must require session verification");
            recovery.OnConnectedChanged(false,
                DktProtocolConnectionCallbackGate.RequiresSessionVerification(false, true, null));
            // 성공한 restart는 Configure 뒤 기록된 새 protocol 상태를 다시 정리하지 않는다.
            now = now.AddSeconds(3);
            True(recovery.ShouldRestart(),
                "successful restart must preserve a new protocol dirty disconnect");
        }

        private static void TestNativeReportCompletionCorrelation()
        {
            var completions = new DktNativeReportCompletionCoordinator();

            var current = completions.TryRegister(1, 10, 20);
            True(completions.IsAwaitingCompletion,
                "registered CEID 1001 must defer Active session recovery");
            True(completions.OnSendAccepted(current) == null,
                "native send acceptance must not complete CEID 1001");
            Same(current, completions.OnNativeCompletion(),
                "matching EventID 612 must complete the accepted request");
            True(!completions.IsAwaitingCompletion,
                "completed CEID 1001 must release the Active recovery wait");

            completions = new DktNativeReportCompletionCoordinator();
            current = completions.TryRegister(2, 11, 21);
            True(completions.OnNativeCompletion() == null,
                "synchronous EventID 612 must wait for send acceptance");
            Same(current, completions.OnSendAccepted(current),
                "send acceptance must claim an already observed matching completion");

            completions = new DktNativeReportCompletionCoordinator();
            var previousSession = completions.TryRegister(3, 12, 22);
            True(completions.OnSendAccepted(previousSession) == null,
                "previous session send must wait for EventID 612");
            True(completions.TryRegister(4, 13, 23) == null,
                "new CEID 1001 send must wait while an older completion is outstanding");
            Same(previousSession, completions.OnNativeCompletion(),
                "first late EventID 612 must be consumed by the previous session");
            var newSession = completions.TryRegister(4, 13, 23);
            True(newSession != null,
                "new CEID 1001 may start only after the old completion is consumed");
            True(completions.OnSendAccepted(newSession) == null,
                "new session send acceptance must still wait for its own EventID 612");
            Same(newSession, completions.OnNativeCompletion(),
                "new session must be verified only by its own completion");

            completions = new DktNativeReportCompletionCoordinator();
            var failedSend = completions.TryRegister(5, 14, 24);
            completions.Cancel(failedSend);
            True(!completions.IsAwaitingCompletion,
                "canceled native send must release the Active recovery wait");
            True(completions.TryRegister(6, 14, 24) != null,
                "definite native send failure must release the unsent registration");

            completions = new DktNativeReportCompletionCoordinator();
            True(completions.TryRegister(7, 15, 25) != null,
                "pre-stop CEID 1001 registration");
            completions.ResetAfterNativeStop();
            True(completions.TryRegister(8, 16, 26) != null,
                "successful native Stop must fence the previous protocol lifetime");

            completions = new DktNativeReportCompletionCoordinator();
            var timedOut = completions.TryRegister(9, 17, 27);
            True(completions.OnSendAccepted(timedOut) == null,
                "timed-out request must first wait for EventID 612");
            Same(timedOut, completions.TryMarkPendingTimedOut(timedOut),
                "first T3 boundary must report the missing native completion");
            True(!completions.IsAwaitingCompletion,
                "timed-out native completion must allow Active session recovery");
            True(completions.TryMarkPendingTimedOut(timedOut) == null,
                "one pending request must report its timeout only once");
            True(completions.TryRegister(10, 18, 28) == null,
                "timeout must retain its tombstone until DKT protocol recycle");
            True(completions.RequiresNativeRecycle,
                "timed-out tombstone must request deferred DKT-only recycle");
            True(completions.TryClaimNativeRecycleRequest(),
                "timed-out tombstone must publish one recycle request");
            True(!completions.TryClaimNativeRecycleRequest(),
                "one tombstone must not repeatedly postpone the recycle cooldown");
            completions.RearmNativeRecycleRequest();
            True(completions.TryClaimNativeRecycleRequest(),
                "expected Offline must rearm deferred recycle for the next Local request");
            completions.ResetAfterNativeStop();
            True(!completions.RequiresNativeRecycle,
                "successful native Stop must clear deferred recycle fencing");

            completions = new DktNativeReportCompletionCoordinator();
            var priorTimerRegistration = completions.TryRegister(11, 19, 29);
            True(completions.OnSendAccepted(priorTimerRegistration) == null,
                "prior timer request must wait for completion");
            Same(priorTimerRegistration, completions.OnNativeCompletion(),
                "prior timer request completion");
            var currentTimerRegistration = completions.TryRegister(12, 20, 30);
            True(completions.TryMarkPendingTimedOut(priorTimerRegistration) == null,
                "queued prior timer callback must not timeout the current registration");
            Same(currentTimerRegistration,
                completions.TryMarkPendingTimedOut(currentTimerRegistration),
                "current timer callback must timeout only its own registration");

            True(DktOnlineLocalCompletionEligibility.IsCurrent(
                    currentTimerRegistration, 20, 30, true),
                "current Online Local availability may request recovery after timeout");
            True(!DktOnlineLocalCompletionEligibility.IsCurrent(
                    currentTimerRegistration, 20, 31, true),
                "superseded availability timeout must not request recovery");
            True(!DktOnlineLocalCompletionEligibility.IsCurrent(
                    currentTimerRegistration, 20, 30, false),
                "Offline timeout must not request recovery");
        }

        private static void TestObjectSerialization()
        {
            var bridge = new FakeDktBridge();
            var snapshot = bridge.CaptureCommittedRtpmSnapshot(DateTime.UtcNow);
            snapshot = new RtpmMonitoringSnapshot(snapshot.Status, snapshot.MaximumSignedPwi, snapshot.DataReady,
                snapshot.ResultTimeUtc, snapshot.ResultSequence, snapshot.Quality, snapshot.ProfileName,
                snapshot.Sensors, null, null, new[]
                {
                    new RtpmResultRow("CH", 1, Enumerable.Range(0, 16).Select(x => (double?)x)),
                    new RtpmResultRow("TC", 2, new double?[16])
                });
            var writer = new RecordingObjectWriter();
            new DktObjectSerializer().WriteRtpmObjects(writer, snapshot);
            writer.AssertBalanced();
            foreach (var svid in new[] { 6100, 6110, 6120 })
            {
                Equal(2, writer.GetRootItemCount(svid), "ASCII label and list wrapper " + svid);
                Equal(1, writer.CountExact("BEGIN " + svid), "one grouped object " + svid);
            }
            Equal(1, writer.CountExact("A 6100 RTPM_SENSOR_TEMPERATURE"), "sensor label");
            for (var channel = 1; channel <= 17; channel++)
                Equal(1, writer.CountExact("A 6100 T" + channel), "sensor ASCII identity " + channel);
            var expectedCodes = new[]
            {
                "SOAK_RISING_TIME", "SOAK_RISING_PWI", "SOAK_RISING_SLOPE",
                "SOAK_TIME", "SOAK_PWI", "SOAK_SLOPE",
                "RAMP_UP_TIME", "RAMP_UP_PWI", "RAMP_UP_SLOPE",
                "REFLOW_TIME", "REFLOW_PWI", "PEAK_TEMPERATURE", "PEAK_PWI",
                "COOL_DOWN_TIME", "COOLING_PWI", "COOLING_SLOPE"
            };
            True(writer.Operations.Where(x => x.StartsWith("A 6110 ", StringComparison.Ordinal)).SequenceEqual(
                new[] { "A 6110 RTPM_CH_REFERENCE_RESULT", "A 6110 CH1" }
                    .Concat(expectedCodes.Select(x => "A 6110 " + x))), "CH fixed result order");
            True(writer.Operations.Where(x => x.StartsWith("A 6120 ", StringComparison.Ordinal)).SequenceEqual(
                new[] { "A 6120 RTPM_TC_CALCULATED_RESULT", "A 6120 TC2" }
                    .Concat(expectedCodes.Select(x => "A 6120 " + x))), "TC fixed result order");
            Equal(16, writer.CountExact("U1 6110 1"), "sixteen valid CH fields");
            Equal(16, writer.CountExact("U1 6120 0"), "sixteen unavailable TC fields");
            Equal(1, writer.CountExact("F4 6110 0"), "valid zero retained");
            Equal(16, writer.CountExact("F4 6120 0"), "invalid placeholders retain F4 type");
            Equal(0, writer.CountExact("BEGIN 6115"), "obsolete CH metric object removed");
            Equal(0, writer.CountExact("BEGIN 6125"), "obsolete TC metric object removed");
        }

        private static void TestReportDefinition()
        {
            var contents = DktReportDefinition.BuildMinimal();
            True(DktReportDefinition.ContainsRequiredMapping(contents), "minimal mapping");
            True(contents.Contains("EVENT[1000]=1100,"), "Offline event report");
            True(contents.Contains("EVENT[1001]=1100,"), "Online Local event report");
            True(contents.Contains("EVENT[1100]=1100,1101,1102,1103,"), "periodic event reports");
            True(contents.Contains("REPORT[1101]=2200,2201,2210,2211,2220,2221,2230,2231,"), "temperature OBJECT order");
            True(contents.Contains("REPORT[1103]=6020,6021,6022,6023,6024,6025,6026,6100,6110,6120,"), "RTPM order");
            True(!contents.Contains("REPORT[700") && !contents.Contains("EVENT[700"), "unexpected private report mapping");
            var merged = DktReportDefinition.Merge(
                "EVENT[1000]=1000,\r\nEVENT[1001]=1001,\r\nDATAID=0\r\n");
            True(DktReportDefinition.ContainsRequiredMapping(merged), "merge mapping");
            True(
                merged.IndexOf("REPORT[1100]=", StringComparison.Ordinal) <
                merged.IndexOf("EVENT[1000]=1100,", StringComparison.Ordinal),
                "reports must be defined before events that reference them");
        }

        private static void TestImmediateReports()
        {
            var bridge = new FakeDktBridge();
            var sink = new RecordingReportSink();
            var coordinator = new DktImmediateReportCoordinator(bridge, new ProcessSnapshotSequencer(), sink);
            True(coordinator.ReportEquipmentStateChanged(DateTime.UtcNow), "first state report");
            True(!coordinator.ReportEquipmentStateChanged(DateTime.UtcNow), "duplicate state suppression");
            var alarm = new DktAlarmNotification(new DktAlarmDefinition(9025, "RTPM SPEC OUT"), true, DateTime.UtcNow);
            True(coordinator.ReportAlarmSetClear(alarm, DateTime.UtcNow), "alarm report");
            Equal(1, sink.AlarmSetClearCount, "alarm report count");
        }

        private static void TestRemoteCommand()
        {
            var rejected = StrictOneWayRemoteCommandPolicy.Reject("START");
            Equal((byte)1, rejected.Hcack, "HCACK");
            Equal(0, rejected.ParameterAckCount, "CPACK count");
        }

        private static void TestRtpmFileSourceLifecycle()
        {
            var directory = Path.Combine(Path.GetTempPath(), "DktFileLifecycle-" + Guid.NewGuid().ToString("N"));
            var now = DateTime.Now;
            now = new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Local);
            var savedTime = now.AddSeconds(-1);
            var path = Path.Combine(directory, savedTime.ToString("yyyyMMdd") + "_LIFECYCLE.txt");
            Directory.CreateDirectory(directory);
            try
            {
                var values = Enumerable.Range(1, 16).Select(x => x.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                File.WriteAllText(path,
                    savedTime.ToString("yyyy.MM.dd_HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture) +
                    "\tTC 1\t" + string.Join("\t", values) + "\t\r\n",
                    new System.Text.UTF8Encoding(false));
                var original = File.ReadAllBytes(path);
                var process = new DelegateProcessSnapshotSource(utc => new FakeDktBridge().CaptureProcessSnapshot(utc));
                using (var source = new DktRtpmFileSource(process, directory, false))
                {
                    source.Refresh(now);
                    source.Refresh(now);
                    var captured = source.CaptureCommittedRtpmSnapshot(now.ToUniversalTime());
                    True(captured.DataReady, "saved file is ready without an RTPM producer");
                    Equal(savedTime.ToUniversalTime(), captured.ResultTimeUtc, "saved timestamp retained");
                    Equal(1, captured.Results.Count, "only the saved TC row is present");
                    Equal("TC", captured.Results[0].Source, "saved row source");
                    Equal(16, captured.Results[0].Values.Count, "all sixteen saved result fields");
                    Equal(16d, captured.Results[0].Values[15].Value, "last saved result value");
                    source.Dispose();
                    source.AcceptLegacyMessage("FDC2_JOB_NAME/LIFECYCLE");
                    source.Refresh(now);
                    True(!source.DataReady, "Dispose clears data-ready state");
                    True(!source.CaptureCommittedRtpmSnapshot(now.ToUniversalTime()).DataReady,
                        "disposed source ignores further reads and messages");
                }
                using (var reopened = new DktRtpmFileSource(process, directory, false))
                {
                    reopened.Refresh(now);
                    reopened.Refresh(now);
                    True(reopened.DataReady, "a new source reads the existing saved file");
                }
                True(original.SequenceEqual(File.ReadAllBytes(path)), "reading never changes the RTPM result file");
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
                if (Directory.Exists(directory)) Directory.Delete(directory);
            }
        }

        private static void TestControlStateContextIsolation()
        {
            var source = new FullSnapshotRejectingSource();
            var sink = new RecordingReportSink();
            var coordinator = new DktImmediateReportCoordinator(source, new ProcessSnapshotSequencer(), sink);

            True(coordinator.ReportEquipmentStateChanged(DateTime.UtcNow), "control-state context report");
            Equal(0, source.FullCaptureCount, "full P133S capture count");
            Equal(1, source.ContextCaptureCount, "lightweight context capture count");
            Equal("CONTEXT_ONLY", sink.LastImmediateProcess.JobProfile, "context job");
            Equal(DktEquipmentState.Idle, sink.LastImmediateProcess.EquipmentState, "context equipment state");
            Equal(0, sink.LastImmediateProcess.Temperatures.Count, "context temperature layout must be unnecessary");
            Equal(0, sink.LastImmediateProcess.BlowerGroups.Count, "context blower layout must be unnecessary");
        }

        private sealed class FullSnapshotRejectingSource : IDktSnapshotSource, IDktEquipmentContextSource
        {
            public int FullCaptureCount { get; private set; }
            public int ContextCaptureCount { get; private set; }

            public ProcessSnapshot CaptureProcessSnapshot(DateTime utcNow)
            {
                FullCaptureCount++;
                throw new InvalidOperationException("Full P133S layout validation rejected the snapshot.");
            }

            public ProcessSnapshot CaptureEquipmentContext(DateTime utcNow)
            {
                ContextCaptureCount++;
                return new ProcessSnapshot(
                    string.Empty,
                    "CONTEXT_ONLY",
                    utcNow,
                    0,
                    DktDataQuality.Invalid,
                    DktEquipmentState.Idle,
                    null,
                    null,
                    null,
                    null);
            }

            public RtpmMonitoringSnapshot CaptureCommittedRtpmSnapshot(DateTime utcNow)
            {
                return RtpmMonitoringSnapshot.CreateUnavailable(utcNow);
            }
        }

        private static void Run(SelfTestResult result, string name, Action test)
        {
            try { test(); result.Add("PASS  " + name); }
            catch (Exception ex) { result.Passed = false; result.Add("FAIL  " + name + " :: " + ex.Message); }
        }

        private static void Equal<T>(T expected, T actual, string field)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new InvalidOperationException(field + ": expected " + expected + ", actual " + actual);
        }

        private static void Same(object expected, object actual, string field)
        {
            if (!ReferenceEquals(expected, actual)) throw new InvalidOperationException(field);
        }

        private static void True(bool value, string field)
        {
            if (!value) throw new InvalidOperationException(field);
        }
    }
}
