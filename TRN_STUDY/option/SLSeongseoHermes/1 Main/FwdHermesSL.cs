using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HermesLib;

using TsmReference;

namespace SLSeongseoHermes
{
    public class FwdHermesSL : HermesFwd
    {

        public FwdHermesSL(IRF rf) : base(rf)
        {
        }

        public override void SendMachineReady()
        {
            var xml = new MachineReady()
            {
                FailedBoard = FailedBoards.ReadyToAcceptAnyBoard,
                Width = _rf.Pv.CvwPv[0],
                ConveyorSpeed = _rf.Pv.CvsPv[0],
                TopClearanceHeight = _cfg.TopClearanceHeight,
                BottomClearanceHeight = _cfg.BottomClearanceHeight,
                WorkOrderId = _rf.Pv.JobFileNameWithoutExtension,
            };
            Send(xml);
        }
    }
}
