using System;

namespace MovingPsa.Model
{
    public sealed class MovingPsaResult
    {
        public bool Success { get; private set; }
        public string Code { get; private set; }
        public string Message { get; private set; }
        public int? ReadBackSwingTimeSec { get; private set; }
        public TimeSpan Elapsed { get; private set; }

        private MovingPsaResult() { }

        public static MovingPsaResult Ok(int? readBackSwingTimeSec, TimeSpan elapsed)
        {
            return new MovingPsaResult
            {
                Success = true,
                Code = "OK",
                Message = "Moving PSA command completed.",
                ReadBackSwingTimeSec = readBackSwingTimeSec,
                Elapsed = elapsed
            };
        }

        public static MovingPsaResult Fail(string code, string message, TimeSpan elapsed)
        {
            return new MovingPsaResult
            {
                Success = false,
                Code = string.IsNullOrWhiteSpace(code) ? "FAIL" : code,
                Message = string.IsNullOrWhiteSpace(message) ? "Moving PSA command failed." : message,
                ReadBackSwingTimeSec = null,
                Elapsed = elapsed
            };
        }
    }
}
