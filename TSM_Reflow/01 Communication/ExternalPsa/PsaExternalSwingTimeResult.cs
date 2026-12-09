using System;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// 외부 PSA SwingTime 전송 결과입니다.
    /// Reflow 본체 운전은 이 실패값으로 강제 중단하지 않고 로그/표시에만 사용합니다.
    /// </summary>
    public sealed class PsaExternalSwingTimeResult
    {
        public bool Success { get; private set; }
        public string Code { get; private set; }
        public string Message { get; private set; }
        public int RequestedSwingTimeSec { get; private set; }
        public int VentTimeSec { get; private set; }
        public int VentDelaySec { get; private set; }
        public int EqTimeSec { get; private set; }
        public int SwingDelaySec { get; private set; }
        public int? ReadBackSwingTime { get; private set; }
        public TimeSpan Elapsed { get; private set; }

        /// <summary>새 Main.ExternalPsa.cs 호환 alias.</summary>
        public int? ReadBackSwingTimeSec
        {
            get { return ReadBackSwingTime; }
        }

        /// <summary>이전 설명/로그 코드 호환 alias.</summary>
        public string Result
        {
            get { return Code; }
        }

        private PsaExternalSwingTimeResult(
            bool success,
            string code,
            string message,
            int requestedSwingTimeSec,
            int ventTimeSec,
            int ventDelaySec,
            int eqTimeSec,
            int swingDelaySec,
            int? readBackSwingTime,
            TimeSpan elapsed)
        {
            Success = success;
            Code = code ?? string.Empty;
            Message = message ?? string.Empty;
            RequestedSwingTimeSec = requestedSwingTimeSec;
            VentTimeSec = ventTimeSec;
            VentDelaySec = ventDelaySec;
            EqTimeSec = eqTimeSec;
            SwingDelaySec = swingDelaySec;
            ReadBackSwingTime = readBackSwingTime;
            Elapsed = elapsed;
        }

        public static PsaExternalSwingTimeResult Ok(
            int requestedSwingTimeSec,
            int ventTimeSec,
            int ventDelaySec,
            int eqTimeSec,
            int swingDelaySec,
            int? readBackSwingTime,
            TimeSpan elapsed)
        {
            return new PsaExternalSwingTimeResult(
                true,
                "OK",
                "External PSA swing time command has been applied.",
                requestedSwingTimeSec,
                ventTimeSec,
                ventDelaySec,
                eqTimeSec,
                swingDelaySec,
                readBackSwingTime,
                elapsed);
        }

        /// <summary>기존 3인자 Ok 호출 호환용.</summary>
        public static PsaExternalSwingTimeResult Ok(int requestedSwingTimeSec, int? readBackSwingTime, TimeSpan elapsed)
        {
            return Ok(requestedSwingTimeSec, 0, 0, 0, 0, readBackSwingTime, elapsed);
        }

        public static PsaExternalSwingTimeResult Fail(
            string code,
            string message,
            int requestedSwingTimeSec,
            int ventTimeSec,
            int ventDelaySec,
            int eqTimeSec,
            int swingDelaySec,
            TimeSpan elapsed)
        {
            return new PsaExternalSwingTimeResult(
                false,
                code,
                message,
                requestedSwingTimeSec,
                ventTimeSec,
                ventDelaySec,
                eqTimeSec,
                swingDelaySec,
                null,
                elapsed);
        }

        /// <summary>기존 4인자 Fail 호출 호환용.</summary>
        public static PsaExternalSwingTimeResult Fail(string code, string message, int requestedSwingTimeSec, TimeSpan elapsed)
        {
            return Fail(code, message, requestedSwingTimeSec, 0, 0, 0, 0, elapsed);
        }
    }
}
