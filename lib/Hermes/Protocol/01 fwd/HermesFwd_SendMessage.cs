using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

using TsmReference;

using TsmTCP;
using TsmTCP.Standard;

namespace HermesLib
{
    public partial class HermesFwd
    {
        protected virtual void SendCheckAlive()
        {
            var xml = new CheckAlive();
            Send(xml);
        }
        protected virtual void SendServiceDescription()
        {
            var xml = new ServiceDescription()
            {
                MachineId = _cfg.MachineId,
                LaneId = _cfg.LaneId,
                Version = _cfg.Version,
                SupportedFeatures = new Feature()
                {
                    FeatureBoardForecast = _cfg.FeatureBoardForecast,
                    FeatureCheckAliveResponse = _cfg.FeatureCheckAliveResponse,
                    FeatureCommand = _cfg.FeatureCommand,
                    FeatureQueryBoardInfo = _cfg.FeatureQueryBoardInfo,
                    FeatureSendBoardInfo = _cfg.FeatureSendBoardInfo,
                },
            };
            Send(xml);
        }
        protected Notification SendNotification(NotificationCodes NotificationCode, Severity Severity, string Description)
        {
            var xml = new Notification()
            {
                NotificationCode = NotificationCode,
                Description = Description,
                Severity = Severity,
            };
            Send(xml);

            return xml;
        }
        protected virtual void SendMachineReady()
        {
            var xml = new MachineReady()
            {
                FailedBoard = FailedBoards.ReadyToAcceptAnyBoard,
            };
            Send(xml);
        }
        protected virtual void SendRevokeMachineReady()
        {
            var xml = new RevokeMachineReady();
            Send(xml);
        }
        protected virtual void SendStartTransport()
        {
            var xml = new StartTransport()
            {
                BoardId = ReceivedBoardAvailable.BatchId,
            };
            Send(xml);
        }
        protected void SendStopTransport(string boardId, TransferStates state)
        {
            var xml = new StopTransport()
            {
                BoardId = boardId,
                TransferState = state,
            };
            Send(xml);
        }
        protected virtual void SendQueryBoardInfo()
        {
            if (!_cfg.FeatureQueryBoardInfo)
            {
                return;
            }
            var xml = new QueryBoardInfo();
            Send(xml);
        }
        public void SendCommand(int command)
        {
            if (!_cfg.FeatureCommand)
            {
                return;
            }
            var xml = new Command()
            {
                CommandNo = command,
            };
            Send(xml);
        }
    }
}
