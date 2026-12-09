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
    /// PSA C# 변환 앱에서 운전 데이터 로그용 현재값을 TCP로 읽습니다.
    /// C:\PSA\Data 파일을 읽지 않고, 실행 중인 변환 앱에 DATA 요청을 보냅니다.
    /// </summary>
    public sealed class ExternalPsaTcpBridgeDataClient
    {
        private readonly int _port;
        private readonly int _connectTimeoutMs;

        public const string CodeBridgeNotRunning = "BRIDGE_NOT_RUNNING";
        private const int RpcTotalTimeoutMs = 10000;

        public ExternalPsaTcpBridgeDataClient(int port, int connectTimeoutMs)
        {
            _port = port <= 0 || port > 65535 ? 28765 : port;
            _connectTimeoutMs = connectTimeoutMs <= 0 ? 800 : connectTimeoutMs;
        }

        public PsaExternalDataSnapshot ReadData()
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
                        writer.WriteLine("DATA");

                        string response = ReadLineWithTimeout(reader, RpcTotalTimeoutMs);
                        TimeSpan elapsed = DateTime.UtcNow - started;
                        if (response == null)
                        {
                            return PsaExternalDataSnapshot.Fail("DATA_TIMEOUT", "PSA bridge did not respond to DATA within " + RpcTotalTimeoutMs + "ms.", elapsed);
                        }
                        if (string.IsNullOrWhiteSpace(response))
                        {
                            return PsaExternalDataSnapshot.Fail("DATA_EMPTY_RESPONSE", "PSA bridge returned empty DATA response.", elapsed);
                        }
                        return ParseDataResponse(response, elapsed);
                    }
                }
            }
            catch (Exception ex)
            {
                return PsaExternalDataSnapshot.Fail("DATA_RPC_ERROR", ex.GetType().Name + ": " + ex.Message, DateTime.UtcNow - started);
            }
        }

        private static PsaExternalDataSnapshot ParseDataResponse(string response, TimeSpan elapsed)
        {
            string[] parts = response.Split('|');
            if (parts.Length <= 0)
            {
                return PsaExternalDataSnapshot.Fail("DATA_INVALID_RESPONSE", response, elapsed);
            }

            if (!string.Equals(parts[0], "DATA", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(parts[0], "OK", StringComparison.OrdinalIgnoreCase))
            {
                string code = GetNamedValue(parts, "Code");
                string message = GetNamedValue(parts, "Message");
                if (string.IsNullOrWhiteSpace(code)) code = "DATA_FAIL";
                if (string.IsNullOrWhiteSpace(message)) message = response;
                return PsaExternalDataSnapshot.Fail(code, message, elapsed);
            }

            DateTime time = DateTime.Now;
            string timeText = GetNamedValue(parts, "Time");
            DateTime parsed;
            if (DateTime.TryParseExact(timeText, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                time = parsed;
            }
            else if (DateTime.TryParse(timeText, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                time = parsed;
            }

            return PsaExternalDataSnapshot.Ok(
                GetNamedValue(parts, "Mode"),
                GetNamedValue(parts, "User"),
                time,
                GetNamedDouble(parts, "N2Pv", GetNamedDouble(parts, "N2PV", 0.0)),
                GetNamedDouble(parts, "N2Sv", GetNamedDouble(parts, "N2SV", 0.0)),
                GetNamedDouble(parts, "Real", 0.0),
                GetNamedDouble(parts, "N2Press", 0.0),
                GetNamedDouble(parts, "AirPress", 0.0),
                GetNamedDouble(parts, "N2Flow", 0.0),
                GetNamedDouble(parts, "SwingSv", 0.0),
                GetNamedDouble(parts, "SwingPv", 0.0),
                GetNamedInt(parts, "SolValve", 0),
                GetNamedInt(parts, "StatusWord", 0),
                GetNamedBool(parts, "Auto", false),
                GetNamedBool(parts, "Standby", false),
                GetNamedBool(parts, "ReflowCtrl", false),
                elapsed);
        }

        private static string ReadLineWithTimeout(StreamReader reader, int timeoutMs)
        {
            string line = null;
            Task t = Task.Run(delegate
            {
                try { line = reader.ReadLine(); }
                catch { line = null; }
            });
            return t.Wait(timeoutMs) ? line : null;
        }

        private static int GetNamedInt(string[] parts, string key, int defaultValue)
        {
            string text = GetNamedValue(parts, key);
            int value;
            if (text != null && text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)) return value;
            }
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) ? value : defaultValue;
        }

        private static double GetNamedDouble(string[] parts, string key, double defaultValue)
        {
            string text = GetNamedValue(parts, key);
            double value;
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ? value : defaultValue;
        }

        private static bool GetNamedBool(string[] parts, string key, bool defaultValue)
        {
            string text = GetNamedValue(parts, key);
            if (string.IsNullOrWhiteSpace(text)) return defaultValue;
            if (string.Equals(text, "1", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "on", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(text, "0", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "false", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "off", StringComparison.OrdinalIgnoreCase)) return false;
            return defaultValue;
        }

        private static string GetNamedValue(string[] parts, string key)
        {
            if (parts == null || string.IsNullOrWhiteSpace(key)) return string.Empty;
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

        private static PsaExternalDataSnapshot BridgeNotRunning(string message, DateTime started)
        {
            return PsaExternalDataSnapshot.Fail(CodeBridgeNotRunning, message, DateTime.UtcNow - started);
        }
    }
}
