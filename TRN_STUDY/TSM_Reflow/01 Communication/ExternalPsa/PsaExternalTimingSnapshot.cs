using System;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// Moving PSA에서 읽어온 현재 설정/상태값입니다.
    /// Reflow 쪽 초기 동기화와 주기 상태 동기화에 사용합니다.
    /// </summary>
    public sealed class PsaExternalTimingSnapshot
    {
        public bool Success { get; private set; }
        public string Code { get; private set; }
        public string Message { get; private set; }

        public int SwingTimeSec { get; private set; }
        public int VentTimeSec { get; private set; }
        public int VentDelayTimeSec { get; private set; }
        public int EqTimeSec { get; private set; }
        public int SwingDelayTimeSec { get; private set; }
        public int O2Ppm { get; private set; }

        /// <summary>D0010 솔밸브 상태 WORD입니다. 0이면 미수신/미지원으로 봅니다.</summary>
        public int ValveWord { get; private set; }

        /// <summary>A/B 탱크 표시 상태입니다. -1=미수신, 0=A, 1=B.</summary>
        public int TankPhase { get; private set; }

        /// <summary>PSA 쪽 Reflow Under Control/상위통신 상태입니다.</summary>
        public bool ReflowUnderControl { get; private set; }

        /// <summary>D0011 시스템 상태 WORD입니다. 운전/대기/원격 상태 bit 표시용입니다.</summary>
        public int StatusWord { get; private set; }

        /// <summary>D0011.1 자동운전 상태 bit입니다.</summary>
        public bool AutoMode { get; private set; }

        /// <summary>D0011.5 대기모드 상태 bit입니다.</summary>
        public bool StandbyMode { get; private set; }

        public TimeSpan Elapsed { get; private set; }

        private PsaExternalTimingSnapshot(
            bool success,
            string code,
            string message,
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            int valveWord,
            int tankPhase,
            bool reflowUnderControl,
            int statusWord,
            bool autoMode,
            bool standbyMode,
            TimeSpan elapsed)
        {
            Success = success;
            Code = code ?? string.Empty;
            Message = message ?? string.Empty;
            SwingTimeSec = swingTimeSec;
            VentTimeSec = ventTimeSec;
            VentDelayTimeSec = ventDelayTimeSec;
            EqTimeSec = eqTimeSec;
            SwingDelayTimeSec = swingDelayTimeSec;
            O2Ppm = o2Ppm;
            ValveWord = valveWord;
            TankPhase = tankPhase;
            ReflowUnderControl = reflowUnderControl;
            StatusWord = statusWord;
            AutoMode = autoMode;
            StandbyMode = standbyMode;
            Elapsed = elapsed;
        }

        public static PsaExternalTimingSnapshot Ok(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            TimeSpan elapsed)
        {
            return Ok(swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, o2Ppm, 0, -1, false, 0, false, false, elapsed);
        }

        public static PsaExternalTimingSnapshot Ok(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            int valveWord,
            int tankPhase,
            bool reflowUnderControl,
            TimeSpan elapsed)
        {
            return Ok(swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, o2Ppm, valveWord, tankPhase, reflowUnderControl, 0, false, false, elapsed);
        }

        public static PsaExternalTimingSnapshot Ok(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            int valveWord,
            int tankPhase,
            bool reflowUnderControl,
            int statusWord,
            bool autoMode,
            bool standbyMode,
            TimeSpan elapsed)
        {
            return new PsaExternalTimingSnapshot(
                true,
                "OK",
                "Moving PSA values have been read.",
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                o2Ppm,
                valveWord,
                tankPhase,
                reflowUnderControl,
                statusWord,
                autoMode,
                standbyMode,
                elapsed);
        }

        public static PsaExternalTimingSnapshot Fail(string code, string message, TimeSpan elapsed)
        {
            return new PsaExternalTimingSnapshot(false, code, message, 0, 0, 0, 0, 0, 0, 0, -1, false, 0, false, false, elapsed);
        }
    }
}
