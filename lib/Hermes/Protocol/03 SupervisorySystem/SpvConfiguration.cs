using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HermesLib
{
    public class SpvConfiguration
    {
        public int CheckAliveTimeout { get; set; } = 9;
        public int Port { get; set; } = 50100;
        public int LaneId { get; set; } = 1;
        public string SystemId { get; set; } = "REFLOW";
        public string Version { get; set; } = "1.5";

        public bool FeatureConfiguration { get; set; }
        public bool FeatureCheckAliveResponse { get; set; }
        public bool FeatureBoardTracking { get; set; }
        public bool FeatureQueryWorkOrderInfo { get; set; }
        public bool FeatureSendWorkOrderInfo { get; set; }
        public bool FeatureReplyWorkOrderInfo { get; set; }
    }
}
