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
    /// Reflow 가 실행 중인 ESP_CSharp 변환 프로그램으로 PSA 시간 설정을 전달하기 위한 TCP 클라이언트입니다.
    /// 127.0.0.1 루프백만 사용합니다.
    ///
    /// 선택 사유 (2026-05-19):
    ///   기존 NamedPipe 방식은 디버거/세션/권한 의존성으로 hang 이 잦아 TCP 로 교체되었습니다.
    ///   TCP 는 권한 문제 없고 동작이 단순하며 netstat 등 일반 도구로 즉시 확인 가능합니다.
    ///
    /// 와이어 프로토콜:
    ///   요청 : "APPLY|swingSec|ventSec|ventDelaySec|eqSec|swingDelaySec|AutoRun=0|1\n"
    ///          O2Ppm 은 Moving PSA와 매칭되는 항목이 없어 전송하지 않습니다.
    ///   응답 : "OK|ReadBack=N\n"  또는  "FAIL|Code=X|Message=Y\n"
    /// </summary>
    public sealed class ExternalPsaTcpBridgeClient
    {
        private readonly int _port;
        private readonly int _connectTimeoutMs;

        public const string CodeBridgeNotRunning = "BRIDGE_NOT_RUNNING";

        // RPC 전체 timeout. ESP server 의 HandlerBudgetMs(6s) 보다 충분히 크게 잡습니다.
        // ESP 가 죽거나 응답 못 만들면 이 시간 후 강제로 BRIDGE_TIMEOUT 으로 풀립니다.
        private const int RpcTotalTimeoutMs = 10000;

        public ExternalPsaTcpBridgeClient(int port, int connectTimeoutMs)
        {
            _port = port <= 0 || port > 65535 ? 28765 : port;
            _connectTimeoutMs = connectTimeoutMs <= 0 ? 800 : connectTimeoutMs;
        }

        public PsaExternalSwingTimeResult ApplySwingTime(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            return ApplySwingTime(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                0);
        }

        public PsaExternalSwingTimeResult ApplySwingTime(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm)
        {
            return ApplySwingTime(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                o2Ppm,
                false);
        }

        public PsaExternalSwingTimeResult ApplySwingTime(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            bool requestAutoRunMode)
        {
            DateTime started = DateTime.UtcNow;

            // 1단계: TCP connect.
            //   여기서의 모든 실패는 "Bridge 가 안 켜진 것" 으로 분류해
            //   호출 측이 Direct COM fallback 을 시도할 수 있게 합니다.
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
                    return BridgeNotRunningResult(
                        "Bridge connect timeout after " + _connectTimeoutMs + "ms on 127.0.0.1:" + _port,
                        swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
                }

                try
                {
                    client.EndConnect(ar);
                }
                catch (Exception ex)
                {
                    SafeClose(client);
                    return BridgeNotRunningResult(
                        "Bridge connect failed: " + ex.GetType().Name + " " + ex.Message,
                        swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
                }

                if (!client.Connected)
                {
                    SafeClose(client);
                    return BridgeNotRunningResult(
                        "Bridge connect ended but not connected.",
                        swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
                }
            }
            catch (SocketException ex)
            {
                SafeClose(client);
                return BridgeNotRunningResult(
                    "Bridge socket error: " + ex.SocketErrorCode + " " + ex.Message,
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
            }
            catch (Exception ex)
            {
                SafeClose(client);
                return BridgeNotRunningResult(
                    "Bridge connect generic error: " + ex.GetType().Name + " " + ex.Message,
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
            }

            // 2단계: 연결됨. 이 단계의 실패는 Bridge 가 살아있다는 뜻이므로 fallback 하지 않습니다.
            //   (Bridge 가 살아있으면 ESP_CSharp 가 COM 을 점유 중이므로
            //    Direct COM fallback 을 해도 PORT_OCCUPIED 가 될 뿐입니다.)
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
                        string request =
                            "APPLY|" +
                            swingTimeSec.ToString(CultureInfo.InvariantCulture) + "|" +
                            ventTimeSec.ToString(CultureInfo.InvariantCulture) + "|" +
                            ventDelayTimeSec.ToString(CultureInfo.InvariantCulture) + "|" +
                            eqTimeSec.ToString(CultureInfo.InvariantCulture) + "|" +
                            swingDelayTimeSec.ToString(CultureInfo.InvariantCulture);
                        // Moving PSA에는 O2Ppm과 매칭되는 PSA 항목이 없으므로 APPLY 요청에 싣지 않습니다.
                        // 파라미터는 기존 호출부 호환을 위해 유지합니다.
                        request += "|AutoRun=" + (requestAutoRunMode ? "1" : "0");

                        writer.WriteLine(request);

                        string response = ReadLineWithTimeout(reader, RpcTotalTimeoutMs);
                        TimeSpan elapsed = DateTime.UtcNow - started;

                        if (response == null)
                        {
                            return PsaExternalSwingTimeResult.Fail(
                                "BRIDGE_TIMEOUT",
                                "ESP_CSharp bridge did not respond within " + RpcTotalTimeoutMs + "ms.",
                                swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec,
                                elapsed);
                        }

                        if (string.IsNullOrWhiteSpace(response))
                        {
                            return PsaExternalSwingTimeResult.Fail(
                                "BRIDGE_EMPTY_RESPONSE",
                                "ESP_CSharp bridge returned empty response.",
                                swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec,
                                elapsed);
                        }

                        return ParseResponse(
                            response,
                            swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec,
                            elapsed);
                    }
                }
            }
            catch (Exception ex)
            {
                return PsaExternalSwingTimeResult.Fail(
                    "BRIDGE_RPC_ERROR",
                    ex.GetType().Name + ": " + ex.Message,
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec,
                    DateTime.UtcNow - started);
            }
        }

        private static string ReadLineWithTimeout(StreamReader reader, int timeoutMs)
        {
            string line = null;
            Task t = Task.Run(() =>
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

        private static void SafeClose(TcpClient client)
        {
            if (client == null) return;
            try { client.Close(); } catch { }
        }

        private static PsaExternalSwingTimeResult BridgeNotRunningResult(
            string message,
            int swingTimeSec, int ventTimeSec, int ventDelayTimeSec, int eqTimeSec, int swingDelayTimeSec,
            DateTime started)
        {
            return PsaExternalSwingTimeResult.Fail(
                CodeBridgeNotRunning,
                message,
                swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec,
                DateTime.UtcNow - started);
        }

        private static PsaExternalSwingTimeResult ParseResponse(
            string response,
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            TimeSpan elapsed)
        {
            string[] parts = response.Split('|');

            if (parts.Length <= 0)
            {
                return PsaExternalSwingTimeResult.Fail(
                    "BRIDGE_INVALID_RESPONSE",
                    response,
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec,
                    elapsed);
            }

            if (string.Equals(parts[0], "OK", StringComparison.OrdinalIgnoreCase))
            {
                int readBackValue;
                int? readBack = null;
                string readBackText = GetNamedValue(parts, "ReadBack");
                if (int.TryParse(readBackText, NumberStyles.Integer, CultureInfo.InvariantCulture, out readBackValue))
                {
                    readBack = readBackValue;
                }

                return PsaExternalSwingTimeResult.Ok(
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec,
                    readBack,
                    elapsed);
            }

            string code = GetNamedValue(parts, "Code");
            string message = GetNamedValue(parts, "Message");

            if (string.IsNullOrWhiteSpace(code))
                code = "BRIDGE_FAIL";
            if (string.IsNullOrWhiteSpace(message))
                message = response;

            return PsaExternalSwingTimeResult.Fail(
                code,
                message,
                swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec,
                elapsed);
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
    }
}
