using System;
using System.Collections.Generic;
using System.IO;
using DktSecsGem.Contract;

namespace DktSecsGem.SelfTest.Wire
{
    internal static class LiveHostTestRunner
    {
        public static int RunControlOnly(
            string ipAddress,
            int port,
            TimeSpan timeout,
            string outputPath,
            string expectedSoftwareRevision)
        {
            var log = new List<string>();
            try
            {
                ValidateArguments(ipAddress, port, timeout);
                log.Add("DKT LIVE CONTROL TEST");
                log.Add("Target=" + ipAddress + ":" + port);

                SecsItem offline;
                SecsItem onlineLocal;
                SecsItem offlineAgain;
                using (var host = new LocalHsmsHost(log))
                {
                    host.ConnectAndEstablish(ipAddress, port, timeout, expectedSoftwareRevision);
                    host.RequestControlStateReplyOnly(true, timeout);
                    offline = host.RequestControlState(false, DktProtocolContract.ControlOfflineCeid, timeout);
                    host.DiscardPendingEventReports(DktProtocolContract.ControlOnlineLocalCeid);
                    onlineLocal = host.RequestControlState(true, DktProtocolContract.ControlOnlineLocalCeid, timeout);
                    offlineAgain = host.RequestControlState(false, DktProtocolContract.ControlOfflineCeid, timeout);
                }

                LocalWireTestRunner.ValidateLiveControlStateEvent(offline, DktProtocolContract.ControlOfflineCeid, 1, log);
                LocalWireTestRunner.ValidateLiveControlStateEvent(onlineLocal, DktProtocolContract.ControlOnlineLocalCeid, 4, log);
                LocalWireTestRunner.ValidateLiveControlStateEvent(offlineAgain, DktProtocolContract.ControlOfflineCeid, 1, log);
                log.Add("PASS live Reflow HSMS remains available without RTPM and completes Offline/Online Local/Offline reporting");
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

        public static int Run(
            string ipAddress,
            int port,
            TimeSpan timeout,
            string outputPath,
            string expectedSoftwareRevision)
        {
            var log = new List<string>();
            try
            {
                ValidateArguments(ipAddress, port, timeout);

                log.Add("DKT LIVE HOST TEST");
                log.Add("Target=" + ipAddress + ":" + port);
                log.Add("TimeoutSeconds=" + timeout.TotalSeconds.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));

                SecsItem onlineLocal;
                SecsItem periodic;
                SecsItem offline;
                using (var host = new LocalHsmsHost(log))
                {
                    host.ConnectAndEstablish(ipAddress, port, timeout, expectedSoftwareRevision);

                    log.Add("INFO normalizing live equipment to Offline before the ordered Online/Periodic/Offline verification");
                    host.RequestControlStateReplyOnly(true, timeout);
                    var preconditionOffline = host.RequestControlState(
                        false,
                        DktProtocolContract.ControlOfflineCeid,
                        timeout);
                    LocalWireTestRunner.ValidateLiveControlStateEvent(
                        preconditionOffline,
                        DktProtocolContract.ControlOfflineCeid,
                        1,
                        log);
                    host.DiscardPendingEventReports(DktProtocolContract.ControlOnlineLocalCeid);

                    onlineLocal = host.RequestControlState(
                        true,
                        DktProtocolContract.ControlOnlineLocalCeid,
                        timeout);
                    periodic = host.WaitForPeriodicS6F11(timeout);
                    offline = host.RequestControlState(
                        false,
                        DktProtocolContract.ControlOfflineCeid,
                        timeout);
                }

                LocalWireTestRunner.ValidateLiveControlStateEvent(
                    onlineLocal,
                    DktProtocolContract.ControlOnlineLocalCeid,
                    4,
                    log);
                LocalWireTestRunner.ValidateLivePeriodic(periodic, log);
                LocalWireTestRunner.ValidateLiveControlStateEvent(
                    offline,
                    DktProtocolContract.ControlOfflineCeid,
                    1,
                    log);
                log.Add("PASS live Reflow HSMS Select + S1F13/14 + S1F17/18/CEID1001 + CEID1100/S6F12 + S1F15/16/CEID1000");
                log.Add(string.Empty);
                log.Add("LIVE CEID 1100 DECODED SML");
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

        private static void ValidateArguments(string ipAddress, int port, TimeSpan timeout)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                throw new ArgumentException("Live equipment IP address is required.", "ipAddress");
            if (port < 1 || port > ushort.MaxValue)
                throw new ArgumentOutOfRangeException("port", "Live equipment port is outside 1..65535.");
            if (timeout <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException("timeout", "Live equipment timeout must be positive.");
        }

        private static void WriteOutput(string outputPath, IEnumerable<string> lines)
        {
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DKT_HSMS_LIVE_HOST_TEST.log");
            var fullPath = Path.GetFullPath(string.IsNullOrWhiteSpace(outputPath) ? defaultPath : outputPath);
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            File.WriteAllLines(fullPath, lines);
        }
    }
}
