namespace MovingPsa.Model
{
    public sealed class MovingPsaTiming
    {
        public int EcoPsaIndex { get; set; }
        public int SwingTimeSec { get; set; }
        public int VentTimeSec { get; set; }
        public bool AutoCalculateVentTime { get; set; }
        public int VentDelayTimeSec { get; set; }
        public int EqTimeSec { get; set; }
        public int SwingDelayTimeSec { get; set; }
        public int O2Ppm { get; set; }

        public MovingPsaTiming()
        {
            EcoPsaIndex = -1;
            SwingTimeSec = 65;
            VentTimeSec = 59;
            AutoCalculateVentTime = true;
            VentDelayTimeSec = 0;
            EqTimeSec = 5;
            SwingDelayTimeSec = 1;
            O2Ppm = 0;
            Normalize();
        }

        public MovingPsaTiming Clone()
        {
            return new MovingPsaTiming
            {
                EcoPsaIndex = EcoPsaIndex,
                SwingTimeSec = SwingTimeSec,
                VentTimeSec = VentTimeSec,
                AutoCalculateVentTime = AutoCalculateVentTime,
                VentDelayTimeSec = VentDelayTimeSec,
                EqTimeSec = EqTimeSec,
                SwingDelayTimeSec = SwingDelayTimeSec,
                O2Ppm = O2Ppm
            };
        }

        public void Normalize()
        {
            if (SwingTimeSec <= 0) SwingTimeSec = 65;
            if (VentDelayTimeSec < 0) VentDelayTimeSec = 0;
            if (EqTimeSec < 0) EqTimeSec = 0;
            if (SwingDelayTimeSec < 0) SwingDelayTimeSec = 0;
            if (O2Ppm < 0) O2Ppm = 0;

            if (AutoCalculateVentTime)
            {
                VentTimeSec = SwingTimeSec - VentDelayTimeSec - EqTimeSec - SwingDelayTimeSec;
            }
            if (VentTimeSec < 0) VentTimeSec = 0;
        }
    }
}
