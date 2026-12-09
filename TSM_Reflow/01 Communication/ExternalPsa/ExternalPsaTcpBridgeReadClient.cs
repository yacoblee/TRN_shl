using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// ESP_CSharp PSA 변환 프로그램으로부터 현재 Moving PSA 설정값을 읽는 TCP 클라이언트입니다.
    /// 기존 APPLY 송신 클라이언트와 분리해, 기존 전송 코드를 건드리지 않습니다.
    ///
    /// 요청 : READ\n
    /// 응답 : OK|Swing=65|Vent=59|VentDelay=0|EQ=5|SwingDelay=1|O2Ppm=500\n
    /// 실패 : FAIL|Code=X|Message=Y\n
    /// </summary>
    public sealed class ExternalPsaTcpBridgeReadClient
    {
        private readonly int _port;
        private readonly int _connectTimeoutMs;

        public const string CodeBridgeNotRunning = "BRIDGE_NOT_RUNNING";
        private const int RpcTotalTimeoutMs = 10000;

        public ExternalPsaTcpBridgeReadClient(int port, int connectTimeoutMs)
        {
            _port = port <= 0 || port > 65535 ? 28765 : port;
            _connectTimeoutMs = connectTimeoutMs <= 0 ? 800 : connectTimeoutMs;
        }

        public PsaExternalTimingSnapshot ReadCurrentTiming()
        {
            DateTime started = DateTime.UtcNow;
            TcpClient client = null;

            try
            {
                client = new TcpClient();
                client.NoDelay = true;
                client.ReceiveTimeout = RpcTotalTimeoutMs;
                client.SendTimeout = RpcTotalTimeoutMs;

                IAsyncResult ar = client.BeginConnect(IPAddress.Loopback, _port, null, null);
                bool connected = ar.AsyncWaitHandle.WaitOne(_connectTimeoutMs);
                if (!connected)
                {
                    SafeClose(client);
                    return BridgeNotRunning("Bridge connect timeout after " + _connectTimeoutMs + "ms on 127.0.0.1:" + _port, started);
                }

                try
                {
                    client.EndConnect(ar);
                }
                catch (Exception ex)
                {
                    SafeClose(client);
                    return BridgeNotRunning("Bridge connect failed: " + ex.GetType().Name + " " + ex.Message, started);
                }

                if (!client.Connected)
                {
                    SafeClose(client);
                    return BridgeNotRunning("Bridge connect ended but not connected.", started);
                }
            }
            catch (SocketException ex)
            {
                SafeClose(client);
                return BridgeNotRunning("Bridge socket error: " + ex.SocketErrorCode + " " + ex.Message, started);
            }
            catch (Exception ex)
            {
                SafeClose(client);
                return BridgeNotRunning("Bridge connect generic error: " + ex.GetType().Name + " " + ex.Message, started);
            }

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    stream.ReadTimeout = RpcTotalTimeoutMs;
                    stream.WriteTimeout = RpcTotalTimeoutMs;

                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true, NewLine = "\n" })
                    {
                        writer.WriteLine("READ");

                        string response = ReadLineWithTimeout(reader, RpcTotalTimeoutMs);
                        TimeSpan elapsed = DateTime.UtcNow - started;

                        if (response == null)
                        {
                            return PsaExternalTimingSnapshot.Fail(
                                "BRIDGE_TIMEOUT",
                                "ESP_CSharp bridge did not respond to READ within " + RpcTotalTimeoutMs + "ms.",
                                elapsed);
                        }

                        if (string.IsNullOrWhiteSpace(response))
                        {
                            return PsaExternalTimingSnapshot.Fail("BRIDGE_EMPTY_RESPONSE", "ESP_CSharp bridge returned empty READ response.", elapsed);
                        }

                        return ParseReadResponse(response, elapsed);
                    }
                }
            }
            catch (Exception ex)
            {
                return PsaExternalTimingSnapshot.Fail(
                    "BRIDGE_READ_ERROR",
                    ex.GetType().Name + ": " + ex.Message,
                    DateTime.UtcNow - started);
            }
        }

        private static PsaExternalTimingSnapshot ParseReadResponse(string response, TimeSpan elapsed)
        {
            string[] parts = response.Split('|');
            if (parts.Length <= 0)
            {
                return PsaExternalTimingSnapshot.Fail("BRIDGE_INVALID_RESPONSE", response, elapsed);
            }

            if (!string.Equals(parts[0], "OK", StringComparison.OrdinalIgnoreCase))
            {
                string code = GetNamedValue(parts, "Code");
                string message = GetNamedValue(parts, "Message");
                if (string.IsNullOrWhiteSpace(code)) code = "BRIDGE_READ_FAIL";
                if (string.IsNullOrWhiteSpace(message)) message = response;
                return PsaExternalTimingSnapshot.Fail(code, message, elapsed);
            }

            int swing = GetNamedInt(parts, "Swing", 0);
            int vent = GetNamedInt(parts, "Vent", 0);
            int ventDelay = GetNamedInt(parts, "VentDelay", 0);
            int eq = GetNamedInt(parts, "EQ", 0);
            int swingDelay = GetNamedInt(parts, "SwingDelay", 0);
            int o2Ppm = GetNamedInt(parts, "O2Ppm", 0);
            int valveWord = GetNamedInt(parts, "ValveWord", GetNamedInt(parts, "SolValveWord", 0));
            int tankPhase = GetNamedInt(parts, "TankPhase", -1);
            int statusWord = GetNamedInt(parts, "StatusWord", 0);
            bool autoMode = GetNamedBool(parts, "Auto", (statusWord & (1 << 1)) != 0);
            bool standbyMode = GetNamedBool(parts, "Standby", (statusWord & (1 << 5)) != 0);
            bool reflowUnderControl = GetNamedBool(parts, "ReflowUnderControl", GetNamedBool(parts, "ReflowCtrl", (statusWord & (1 << 6)) != 0));

            if (tankPhase < -1 || tankPhase > 1) tankPhase = -1;

            if (swing <= 0)
            {
                return PsaExternalTimingSnapshot.Fail("BRIDGE_INVALID_TIMING", "READ response Swing value is invalid: " + response, elapsed);
            }

            if (vent < 0) vent = 0;
            if (ventDelay < 0) ventDelay = 0;
            if (eq < 0) eq = 0;
            if (swingDelay < 0) swingDelay = 0;
            if (o2Ppm < 0) o2Ppm = 0;

            return PsaExternalTimingSnapshot.Ok(swing, vent, ventDelay, eq, swingDelay, o2Ppm, valveWord, tankPhase, reflowUnderControl, statusWord, autoMode, standbyMode, elapsed);
        }

        private static string ReadLineWithTimeout(StreamReader reader, int timeoutMs)
        {
            string line = null;
            Task t = Task.Run(delegate
            {
                try { line = reader.ReadLine(); }
                catch { line = null; }
            });

            if (!t.Wait(timeoutMs))
            {
                return null;
            }
            return line;
        }

        private static int GetNamedInt(string[] parts, string key, int defaultValue)
        {
            string text = GetNamedValue(parts, key);
            int value;
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }
            return defaultValue;
        }

        private static bool GetNamedBool(string[] parts, string key, bool defaultValue)
        {
            string text = GetNamedValue(parts, key);
            if (string.IsNullOrWhiteSpace(text)) return defaultValue;
            if (string.Equals(text, "1", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(text, "true", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(text, "on", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(text, "0", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(text, "false", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(text, "off", StringComparison.OrdinalIgnoreCase)) return false;
            return defaultValue;
        }

        private static string GetNamedValue(string[] parts, string key)
        {
            if (parts == null || string.IsNullOrWhiteSpace(key))
                return string.Empty;

            string prefix = key + "=";
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i] ?? string.Empty;
                if (part.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return part.Substring(prefix.Length);
                }
            }
            return string.Empty;
        }

        private static void SafeClose(TcpClient client)
        {
            if (client == null) return;
            try { client.Close(); } catch { }
        }

        private static PsaExternalTimingSnapshot BridgeNotRunning(string message, DateTime started)
        {
            return PsaExternalTimingSnapshot.Fail(CodeBridgeNotRunning, message, DateTime.UtcNow - started);
        }
    }
}
