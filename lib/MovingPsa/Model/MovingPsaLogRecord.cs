using System;

namespace MovingPsa.Model
{
    public sealed class MovingPsaLogRecord
    {
        public DateTime Time { get; set; }
        public string Trigger { get; set; }
        public string Route { get; set; }
        public int SwingTimeSec { get; set; }
        public int VentTimeSec { get; set; }
        public int VentDelayTimeSec { get; set; }
        public int EqTimeSec { get; set; }
        public int SwingDelayTimeSec { get; set; }

        public double N2PvPpm { get; set; }
        public double N2SvPpm { get; set; }
        public double RealPpm { get; set; }
        public double N2PressureBar { get; set; }
        public double AirPressureBar { get; set; }
        public double N2Flow { get; set; }
        public double SwingSvSec { get; set; }
        public double SwingPvSec { get; set; }
    }
}
