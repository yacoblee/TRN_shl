using System.IO.Ports;
using MovingPsa.Model;

namespace MovingPsa.Data
{
    /// <summary>
    /// EcoScience.Data.O2AnalyzerConfig와 같은 역할의 단순 DTO입니다.
    /// 실제 저장은 Reflow의 PREF2가 담당하고, 이 클래스는 lib 내부 View/Model 전달용으로 사용합니다.
    /// </summary>
    public sealed class MovingPsaConfig
    {
        public MovingPsaSettings Settings { get; set; }
        public MovingPsaTiming Timing { get; set; }

        public MovingPsaConfig()
        {
            Settings = new MovingPsaSettings();
            Timing = new MovingPsaTiming
            {
                EcoPsaIndex = 0,
                SwingTimeSec = 65,
                VentTimeSec = 59,
                AutoCalculateVentTime = true,
                VentDelayTimeSec = 0,
                EqTimeSec = 5,
                SwingDelayTimeSec = 1,
                O2Ppm = 0
            };
            Timing.Normalize();
        }
    }
}
