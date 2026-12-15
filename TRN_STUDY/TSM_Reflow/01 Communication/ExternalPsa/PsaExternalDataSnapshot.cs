using System;
using System.Globalization;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// Moving PSA 운전 데이터 로그 한 줄에 해당하는 현재값입니다.
    /// 통신 진단 로그가 아니라 PSA Data 로그용 값만 담습니다.
    /// </summary>
    public sealed class PsaExternalDataSnapshot
    {
        public bool Success { get; private set; }
        public string Code { get; private set; }
        public string Message { get; private set; }
        public string Mode { get; private set; }
        public string User { get; private set; }
        public DateTime Time { get; private set; }

        public double N2PvPpm { get; private set; }
        public double N2SvPpm { get; private set; }
        public double RealPpm { get; private set; }
        public double N2PressureBar { get; private set; }
        public double AirPressureBar { get; private set; }
        public double N2Flow { get; private set; }
        public double SwingSvSec { get; private set; }
        public double SwingPvSec { get; private set; }

        public int SolValveWord { get; private set; }
        public int StatusWord { get; private set; }
        public bool AutoMode { get; private set; }
        public bool StandbyMode { get; private set; }
        public bool ReflowControl { get; private set; }
        public TimeSpan Elapsed { get; private set; }

        private PsaExternalDataSnapshot() { }

        public static PsaExternalDataSnapshot Ok(
            string mode,
            string user,
            DateTime time,
            double n2PvPpm,
            double n2SvPpm,
            double realPpm,
            double n2PressureBar,
            double airPressureBar,
            double n2Flow,
            double swingSvSec,
            double swingPvSec,
            int solValveWord,
            int statusWord,
            bool autoMode,
            bool standbyMode,
            bool reflowControl,
            TimeSpan elapsed)
        {
            return new PsaExternalDataSnapshot
            {
                Success = true,
                Code = "OK",
                Message = "OK",
                Mode = mode ?? string.Empty,
                User = user ?? string.Empty,
                Time = time == DateTime.MinValue ? DateTime.Now : time,
                N2PvPpm = n2PvPpm,
                N2SvPpm = n2SvPpm,
                RealPpm = realPpm,
                N2PressureBar = n2PressureBar,
                AirPressureBar = airPressureBar,
                N2Flow = n2Flow,
                SwingSvSec = swingSvSec,
                SwingPvSec = swingPvSec,
                SolValveWord = solValveWord,
                StatusWord = statusWord,
                AutoMode = autoMode,
                StandbyMode = standbyMode,
                ReflowControl = reflowControl,
                Elapsed = elapsed
            };
        }

        public static PsaExternalDataSnapshot Fail(string code, string message, TimeSpan elapsed)
        {
            return new PsaExternalDataSnapshot
            {
                Success = false,
                Code = string.IsNullOrWhiteSpace(code) ? "FAIL" : code,
                Message = message ?? string.Empty,
                Mode = string.Empty,
                User = string.Empty,
                Time = DateTime.Now,
                Elapsed = elapsed
            };
        }

        public static string FormatWord(int word)
        {
            if (word < 0) word = 0;
            if (word > 0xFFFF) word = 0xFFFF;
            return "0x" + word.ToString("X4", CultureInfo.InvariantCulture);
        }
    }
}
