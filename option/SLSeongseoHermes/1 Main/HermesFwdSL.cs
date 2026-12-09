using HermesLib;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace SLSeongseoHermes
{
    public class HermesFwdSL : HermesFwd
    {
        public HermesFwdSL(IRF rf, int laneId, string cfgFilePath/*, string logName*/) : 
            base(rf, laneId, cfgFilePath/*, logName*/)
        {

        }

        protected override void SendMachineReady()
        {
            var xml = new MachineReady()
            {
                FailedBoard = FailedBoards.ReadyToAcceptAnyBoard,
                BoardId = ReceivedBoardAvailable?.BoardId,
                ProductTypeId = _cfg?.ProductTypeId,
                FlippedBoard = null,
                Length = _cfg?.Length,
                Width = (float)RF.Pv.CvwPvs[_cfg.LaneId - 1],
                Thickness = _cfg?.Thickness,
                ConveyorSpeed = RF.Pv.CvsPvConverted[0],
                TopClearanceHeight = _cfg?.TopClearanceHeight,
                BottomClearanceHeight = _cfg?.BottomClearanceHeight,
                Weight = _cfg?.Weight,
                WorkOrderId = RF.Pv.JobNameNoExt,
                BatchId = _cfg?.BatchId,
            };
            Send(xml);
        }

        protected override void SendStartTransport()
        {
            var xml = new StartTransport()
            {
                BoardId = ReceivedBoardAvailable.BoardId,
                ConveyorSpeed = RF.Pv.CvsPvConverted[0],
            };
            Send(xml);
        }
    }
}
