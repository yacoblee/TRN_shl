using System;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Text;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// Reflow가 실행 중인 ESP_CSharp 변환 프로그램으로 PSA 시간 설정을 전달하기 위한 NamedPipe 클라이언트입니다.
    /// ESP_CSharp 프로그램이 실행 중이면 이 경로를 사용합니다.
    /// Reflow의 직접 COM 접속은 사용자가 전송 경로 옵션에서 명시적으로 선택한 경우에만 수행합니다.
    /// </summary>
    public sealed class ExternalPsaBridgeClient
    {
        private readonly string _pipeName;
        private readonly int _timeoutMs;

        public const string CodeBridgeNotRunning = "BRIDGE_NOT_RUNNING";

        public ExternalPsaBridgeClient(string pipeName, int timeoutMs)
        {
            _pipeName = string.IsNullOrWhiteSpace(pipeName)
                ? "TSM_EXTERNAL_PSA_BRIDGE"
                : pipeName.Trim();

            _timeoutMs = timeoutMs <= 0 ? 300 : timeoutMs;
        }

        public PsaExternalSwingTimeResult ApplySwingTime(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            DateTime started = DateTime.UtcNow;

            // 1단계: pipe 존재 여부 / 연결 시도.
            //   여기서 발생하는 모든 예외는 "Bridge 가 안 켜진 것" 으로 분류해
            //   호출 측이 Direct COM fallback 을 시도할 수 있게 합니다.
            NamedPipeClientStream pipe = null;
            try
            {
                pipe = new NamedPipeClientStream(".", _pipeName, PipeDirection.InOut);
                pipe.Connect(_timeoutMs);
            }
            catch (TimeoutException ex)
            {
                SafeDisposePipe(pipe);
                return BridgeNotRunningResult(
                    "Bridge connect timeout after " + _timeoutMs + "ms. " + ex.Message,
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
            }
            catch (IOException ex)
            {
                SafeDisposePipe(pipe);
                return BridgeNotRunningResult(
                    "Bridge pipe not available (IO). " + ex.Message,
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
            }
            catch (UnauthorizedAccessException ex)
            {
                // pipe 가 존재하지만 권한/점유 문제로 못 붙는 경우.
                // 사용자가 ESP_CSharp 인스턴스를 여러 개 띄웠거나 권한이 꼬인 상태.
                // 이 경우엔 Bridge 가 응답할 수 없으므로 fallback 으로 분류합니다.
                SafeDisposePipe(pipe);
                return BridgeNotRunningResult(
                    "Bridge pipe access denied. " + ex.Message,
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
            }
            catch (Exception ex)
            {
                // 연결 단계에서의 임의 예외도 일단 fallback 대상으로 둡니다.
                // (예: pipe 이름 규칙 미스매치, 보안 정책 차단 등)
                SafeDisposePipe(pipe);
                return BridgeNotRunningResult(
                    "Bridge connect failed: " + ex.GetType().Name + " " + ex.Message,
                    swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, started);
            }

            // 2단계: 연결됨. 이 단계의 실패는 Bridge 가 살아있다는 뜻이므로
            //   fallback 하지 않고 그 실패를 그대로 호출자에게 돌려줍니다.
            //   이유: Bridge 가 살아있으면 ESP_CSharp 가 COM 을 점유 중이므로
            //         Direct COM fallback 을 해도 PORT_OCCUPIED 가 될 뿐입니다.
            //
            // 중요: ReadLine() 자체는 timeout 인자를 받지 않으므로 별도 Task 로 격리해서
            //       RpcTotalTimeoutMs 안에 강제 종료합니다. ESP_CSharp 가 죽거나 사라져도
            //       Reflow UI 가 영원히 hang 되지 않습니다.
            try
            {
                using (pipe)
                using (StreamWriter writer = new StreamWriter(pipe, Encoding.UTF8))
                using (StreamReader reader = new StreamReader(pipe, Encoding.UTF8))
                {
                    writer.AutoFlush = true;

                    string request =
                        "APPLY|" +
                        swingTimeSec.ToString(CultureInfo.InvariantCulture) + "|" +
                        ventTimeSec.ToString(CultureInfo.InvariantCulture) + "|" +
                        ventDelayTimeSec.ToString(CultureInfo.InvariantCulture) + "|" +
                        eqTimeSec.ToString(CultureInfo.InvariantCulture) + "|" +
                        swingDelayTimeSec.ToString(CultureInfo.InvariantCulture);

                    writer.WriteLine(request);

                    string response = ReadLineWithTimeout(reader, RpcTotalTimeoutMs);
                    TimeSpan elapsed = DateTime.UtcNow - started;

                    if (response == null)
                    {
                        // ReadLine 자체가 timeout. ESP_CSharp 가 응답을 못 만들고 멈춘 상태.
                        return PsaExternalSwingTimeResult.Fail(
                            "BRIDGE_TIMEOUT",
                            "ESP_CSharp bridge did not respond within " + RpcTotalTimeoutMs + "ms.",
                            swingTimeSec,
                            ventTimeSec,
                            ventDelayTimeSec,
                            eqTimeSec,
                            swingDelayTimeSec,
                            elapsed);
                    }

                    if (string.IsNullOrWhiteSpace(response))
                    {
                        return PsaExternalSwingTimeResult.Fail(
                            "BRIDGE_EMPTY_RESPONSE",
                            "ESP_CSharp bridge returned empty response.",
                            swingTimeSec,
                            ventTimeSec,
                            ventDelayTimeSec,
                            eqTimeSec,
                            swingDelayTimeSec,
                            elapsed);
                    }

                    return ParseResponse(
                        response,
                        swingTimeSec,
                        ventTimeSec,
                        ventDelayTimeSec,
                        eqTimeSec,
                        swingDelayTimeSec,
                        elapsed);
                }
            }
            catch (Exception ex)
            {
                return PsaExternalSwingTimeResult.Fail(
                    "BRIDGE_RPC_ERROR",
                    ex.GetType().Name + ": " + ex.Message,
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    DateTime.UtcNow - started);
            }
        }

        /// <summary>ESP server 의 HandlerBudgetMs(8s) 보다 살짝 큰 값.</summary>
        private const int RpcTotalTimeoutMs = 10000;

        /// <summary>
        /// StreamReader.ReadLine 은 timeout 인자를 받지 않으므로 Task 로 격리합니다.
        /// timeoutMs 안에 라인을 못 받으면 null 을 반환합니다 (호출자가 BRIDGE_TIMEOUT 으로 처리).
        /// </summary>
        private static string ReadLineWithTimeout(System.IO.StreamReader reader, int timeoutMs)
        {
            string line = null;
            System.Threading.Tasks.Task t = System.Threading.Tasks.Task.Run(() =>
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

        private static void SafeDisposePipe(NamedPipeClientStream pipe)
        {
            if (pipe == null) return;
            try { pipe.Dispose(); } catch { }
        }

        private static PsaExternalSwingTimeResult BridgeNotRunningResult(
            string message,
            int swingTimeSec, int ventTimeSec, int ventDelayTimeSec, int eqTimeSec, int swingDelayTimeSec,
            DateTime started)
        {
            return PsaExternalSwingTimeResult.Fail(
                CodeBridgeNotRunning,
                message,
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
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
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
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
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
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
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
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