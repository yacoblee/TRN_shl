using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace HermesLib
{
    public class FwdConfiguration
    {
        public int CheckAliveInterval { get; set; } = 60;
        public int CheckAliveTimeout { get; set; } = 9;

        public string IP { get; set; }
        public int Port { get; set; } = 50101;
        public int LaneId { get; set; } = 1;
        public string MachineId { get; set; } = "REFLOW";
        public string Version { get; set; } = "1.5";


        public bool FeatureCheckAliveResponse { get; set; }
        public bool FeatureBoardForecast { get; set; }
        public bool FeatureQueryBoardInfo { get; set; }
        public bool FeatureSendBoardInfo { get; set; }
        public bool FeatureCommand { get; set; }



        // Machine Ready
        public FailedBoards     FailedBoard { get; set; }
        public FlippedBoards?   FlippedBoard { get; set; }
        public string           ProductTypeId { get; set; }
        public float?           Length { get; set; }
        public float?           Width { get; set; }
        public float?           Thickness { get; set; }
        public float?           ConveyorSpeed { get; set; }
        public float?           TopClearanceHeight { get; set; }
        public float?           BottomClearanceHeight { get; set; }
        public float?           Weight { get; set; }
        public string           BatchId { get; set; }
    }
}
