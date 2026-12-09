using System;

namespace MovingPsa.Model
{
    public sealed class MovingPsaSettingEventArgs : EventArgs
    {
        public MovingPsaSettings Settings { get; private set; }
        public MovingPsaTiming Timing { get; private set; }
        public int SelectedEcoPsaIndex { get; private set; }

        public MovingPsaSettingEventArgs(MovingPsaSettings settings)
            : this(settings, null, -1)
        {
        }

        public MovingPsaSettingEventArgs(MovingPsaTiming timing)
            : this(null, timing, timing == null ? -1 : timing.EcoPsaIndex)
        {
        }

        public MovingPsaSettingEventArgs(MovingPsaSettings settings, MovingPsaTiming timing, int selectedEcoPsaIndex)
        {
            Settings = settings;
            Timing = timing;
            SelectedEcoPsaIndex = selectedEcoPsaIndex;
        }
    }
}
