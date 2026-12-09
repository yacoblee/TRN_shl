using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

using TsmTCP;
using TsmTCP.Standard;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace HermesLib
{
    public partial class HermesBwd
    {
        protected virtual void SendCheckAlive()
        {
            if (!_cfg.FeatureCheckAliveResponse)
                return;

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
                    FeatureSendBoardInfo = _cfg.FeatureSendBoardInfo,
                    FeatureQueryBoardInfo = _cfg.FeatureQueryBoardInfo,
                    FeatureBoardForecast = _cfg.FeatureBoardForecast,
                    FeatureCheckAliveResponse = _cfg.FeatureCheckAliveResponse,
                    FeatureCommand = _cfg.FeatureCommand,
                },
            };
            Send(xml);
        }
        private void SendNotification(NotificationCodes NotificationCode, Severity Severity, string Description)
        {
            var xml = new Notification()
            {
                NotificationCode = NotificationCode,
                Description = Description,
                Severity = Severity,
            };
            Send(xml);
        }
        private void SendBoardAvailable()
        {
            if(LastBoardInfo == null)
            {
                LastBoardInfo = new BoardAvailable();
            }
            var xml = new BoardAvailable()
            {
                BoardId = LastBoardInfo.BoardId,
                BoardIdCreatedBy = LastBoardInfo.BoardIdCreatedBy,
                FailedBoard = LastBoardInfo.FailedBoard,
                FlippedBoard = LastBoardInfo.FlippedBoard,
                ProductTypeId = LastBoardInfo.ProductTypeId,
                TopBarcode = LastBoardInfo.TopBarcode,
                BottomBarcode = LastBoardInfo.BottomBarcode,
                Length = LastBoardInfo.Length,
                Width = LastBoardInfo.Width,
                Thickness = LastBoardInfo.Thickness,
                ConveyorSpeed = LastBoardInfo.ConveyorSpeed,
                TopClearanceHeight = LastBoardInfo.TopClearanceHeight,
                BottomClearanceHeight = LastBoardInfo.BottomClearanceHeight,
                Weight = LastBoardInfo.Weight,
                WorkOrderId = LastBoardInfo.WorkOrderId,
                BatchId = LastBoardInfo.BatchId,
                Route = LastBoardInfo.Route,
                Action = LastBoardInfo.Action,
                SubBoards = LastBoardInfo.SubBoards,
            };
            Send(xml);
        }
        public void SendBoardAvailable(BoardAvailable ba)
        {
            var xml = new BoardAvailable()
            {
                BoardId = ba.BoardId,
                BoardIdCreatedBy = ba.BoardIdCreatedBy,
                FailedBoard = ba.FailedBoard,
                FlippedBoard = ba.FlippedBoard,
                ProductTypeId = ba.ProductTypeId,
                TopBarcode = ba.TopBarcode,
                BottomBarcode = ba.BottomBarcode,
                Length = ba.Length,
                Width = ba.Width,
                Thickness = ba.Thickness,
                ConveyorSpeed = ba.ConveyorSpeed,
                TopClearanceHeight = ba.TopClearanceHeight,
                BottomClearanceHeight = ba.BottomClearanceHeight,
                Weight = ba.Weight,
                WorkOrderId = ba.WorkOrderId,
                BatchId = ba.BatchId,
                Route = ba.Route,
                Action = ba.Action,
                SubBoards = ba.SubBoards,
            };
            Send(xml);
        }
        public void SendRevokeBoardAvailable()
        {
            var xml = new RevokeBoardAvailable();
            Send(xml);
        }
        private void SendTransportFinished(string BoardId, TransferStates TransferState)
        {
            var xml = new TransportFinished()
            {
                TransferState = TransferState,
                BoardId = BoardId,
            };
            Send(xml);
        }
        public void SendBoardForecast(BoardForecast board)
        {
            var xml = new BoardForecast()
            {
                FailedBoard = board.FailedBoard,
                FlippedBoard = board.FlippedBoard,
                ForecastId = board.ForecastId,
                TimeUntilAvailable = board.TimeUntilAvailable,
                BoardId = board.BoardId,
                BoardIdCreatedBy = board.BoardIdCreatedBy,
                ProductTypeId = board.ProductTypeId,
                TopBarcode = board.TopBarcode,
                BottomBarcode = board.BottomBarcode,
                Length = board.Length,
                Width = board.Width,
                Thickness = board.Thickness,
                ConveyorSpeed = board.ConveyorSpeed,
                TopClearanceHeight = board.TopClearanceHeight,
                BottomClearanceHeight = board.BottomClearanceHeight,
                Weight = board.Weight,
                WorkOrderId = board.WorkOrderId,
                BatchId = board.BatchId,
            };
            Send(xml);
        }
        private void SendSendBoardInfo()
        {
            if (!_cfg.FeatureSendBoardInfo)
            {
                return;
            }
            var xml = new SendBoardInfo()
            {
                BoardId = LastBoardInfo.BoardId,
                BoardIdCreatedBy = LastBoardInfo.BoardIdCreatedBy,
                FailedBoard = LastBoardInfo.FailedBoard,
                FlippedBoard = LastBoardInfo.FlippedBoard,
                TopBarcode = LastBoardInfo.TopBarcode,
                BottomBarcode = LastBoardInfo.BottomBarcode,

                ProductTypeId = LastBoardInfo.ProductTypeId,
                Length = LastBoardInfo.Length,
                Width = LastBoardInfo.Width,
                Thickness = LastBoardInfo.Thickness,
                TopClearanceHeight = LastBoardInfo.TopClearanceHeight,
                BottomClearanceHeight = LastBoardInfo.BottomClearanceHeight,
                WorkOrderId = LastBoardInfo.WorkOrderId,
                BatchId = LastBoardInfo.BatchId,
            };
            Send(xml);
        }
        public void SendCommand(int command)
        {
            if (!_cfg.FeatureCommand)
                return;

            var xml = new Command()
            {
                CommandNo = command,
            };
            Send(xml);
        }
    }
}
