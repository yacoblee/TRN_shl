using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HermesLib
{
    public partial class Supervisory

    {
        public void SendCheckAlive(string id = null)
        {
            if (!FeatureCheckAliveResponse)
                return;

            var xml = new CheckAlive()
            {
                Id = id,
                Type = CheckAliveType.Pong,
            };
            Send(xml);

            _checkAliveTimeout?.Start();
        }

        public void SendSupervisoryServiceDescription(
            string SystemId,
            string Version)
        {
            var xml = new SupervisoryServiceDescription()
            {
                SystemId = SystemId,
                Version = Version,
                SupportedFeatures = new SupervisoryFeature()
                {
                    FeatureCheckAliveResponse = FeatureCheckAliveResponse,
                    FeatureConfiguration = FeatureConfiguration,
                    FeatureBoardTracking = FeatureBoardTracking,
                    FeatureQueryWorkOrderInfo = FeatureQueryWorkOrderInfo,
                    FeatureSendWorkOrderInfo = FeatureSendWorkOrderInfo,
                    FeatureReplyWorkOrderInfo = FeatureReplyWorkOrderInfo,
                }
            };
            Send(xml);

            _checkAliveTimeout?.Start();
        }

        public void SendSetConfiguration(string MachineId,
            UpstreamConfiguration UpstreamConfigurations,
            DownstreamConfiguration DownstreamConfigurations)
        {
            if (!FeatureConfiguration)
            {
                return;
            }
            var xml = new SetConfiguration()
            {
                MachineId = MachineId,
            };
            Send(xml);
        }

        public void SendGetConfiguration()
        {
            if (!FeatureConfiguration)
            {
                return;
            }

            var xml = new GetConfiguration()
            {

            };
            Send(xml);
        }

        public void SendCurrentConfiguration()
        {
            if (!FeatureConfiguration)
            {
                return;
            }

            var xml = new CurrentConfiguration()
            {

            };
            Send(xml);
        }

        public void SendBoardArrived(
            string MachineId,
            int UpstreamLaneId,
            BoardTransfers BoardTransfer,
            string BoardId,
            string BoardIdCreatedBy,
            FailedBoards FailedBoard,
            FlippedBoards FlippedBoard)
        {
            if (!FeatureBoardTracking)
            {
                return;
            }
            var xml = new BoardArrived()
            {
                MachineId = MachineId,
                UpstreamLaneId = UpstreamLaneId,
                BoardTransfer = BoardTransfer,
                BoardId = BoardId,
                BoardIdCreatedBy = BoardIdCreatedBy,
                FailedBoard = FailedBoard,
                FlippedBoard = FlippedBoard,
            };
            Send(xml);
        }

        public void SendBoardDeparted(
            string MachineId,
            int DownstreamLaneId,
            BoardTransfers BoardTransfer,
            string BoardId,
            string BoardIdCreatedBy,
            FailedBoards FailedBoard,
            FlippedBoards FlippedBoard)
        {
            if (!FeatureBoardTracking)
            {
                return;
            }
            var xml = new BoardDeparted()
            {
                MachineId = MachineId,
                DownstreamLaneId = DownstreamLaneId,
                BoardTransfer = BoardTransfer,
                BoardId = BoardId,
                BoardIdCreatedBy = BoardIdCreatedBy,
                FailedBoard = FailedBoard,
                FlippedBoard = FlippedBoard,
            };
            Send(xml);
        }

        public void SendQueryWorkOrderInfo()
        {
            if (!FeatureSendWorkOrderInfo)
            {
                return;
            }
            var xml = new QueryWorkOrderInfo()
            {

            };
            Send(xml);
        }

        public void SendSendWorkOrderInfo()
        {
            if (!FeatureSendWorkOrderInfo)
            {
                return;
            }

            var xml = new SendWorkOrderInfo()
            {

            };
            Send(xml);
        }

        public void SendReplyWorkOrderInfo(string workOrderId, Statuses status)
        {
            if (!FeatureReplyWorkOrderInfo)
                return;

            var xml = new ReplyWorkOrderInfo()
            {
                WorkOrderId = workOrderId,
                Status = status,
            };
            Send(xml);
        }

        //public void SendCommand(int command)
        //{
        //    var xml = new Command()
        //    {
        //        CommandNo = command,
        //    };
        //    Send(xml);
        //}
    }
}
