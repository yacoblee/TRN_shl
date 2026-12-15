using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HermesLib
{
    public class BwdConfiguration
    {
        public int CheckAliveInterval { get; set; } = 60;
        public int CheckAliveTimeout { get; set; } = 9;
        public int Port { get; set; } = 50111;
        public int LaneId { get; set; } = 1;
        public string MachineId { get; set; } = "REFLOW";
        public string Version { get; set; } = "1.5";

        public bool FeatureCheckAliveResponse { get; set; }
        public bool FeatureBoardForecast { get; set; }
        public bool FeatureQueryBoardInfo { get; set; }
        public bool FeatureSendBoardInfo { get; set; }
        public bool FeatureCommand { get; set; }

        public float? Length { get; set; }
        public float? TopClearanceHeight { get; set; }
        public float? BottomClearanceHeight { get; set; }
    }
}
