using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace HermesLib
{
    public partial class HermesBwd
    {
        public event TEvent<CheckAlive> CheckAliveReceived;
        public event TEvent<ServiceDescription> ServiceDescriptionReceived;
        public event TEvent<Notification> NotificationReceived;
        public event TEvent<BoardAvailable> BoardAvailableReceived;
        public event TEvent<RevokeBoardAvailable> RevokeBoardAvailableReceived;
        public event TEvent<MachineReady> MachineReadyReceived;
        public event TEvent<RevokeMachineReady> RevokeMachineReadyReceived;
        public event TEvent<StartTransport> StartTransportReceived;
        public event TEvent<StopTransport> StopTransportReceived;
        public event TEvent<TransportFinished> TransportFinishedReceived;
        public event TEvent<BoardForecast> BoardForecastReceived;
        public event TEvent<QueryBoardInfo> QueryBoardInfoReceived;
        public event TEvent<SendBoardInfo> SendBoardInfoReceived;
        public event TEvent<Command> CommandReceived;

        private void OnMessageReceived(string message)
        {
            try
            {
                if (message.Contains("<CheckAlive"))
                {
                    var xml = XML.ToClass<CheckAlive>(message);
                    //_logger.Info($"[RECEIVE] {xml.ToMessage()}");
                    if (_cfg.FeatureCheckAliveResponse)
                        OnCheckAlive(xml);
                }
                else if (message.Contains("<ServiceDescription"))
                {
                    var xml = XML.ToClass<ServiceDescription>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnServiceDescription(xml);
                }
                else if (message.Contains("<Notification"))
                {
                    var xml = XML.ToClass<Notification>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnNotification(xml);
                }

                else if (message.Contains("<MachineReady"))
                {
                    var xml = XML.ToClass<MachineReady>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnMachineReady(xml);
                }
                else if (message.Contains("<RevokeMachineReady"))
                {
                    var xml = XML.ToClass<RevokeMachineReady>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnRevokeMachineReady(xml);
                }
                else if (message.Contains("<StartTransport"))
                {
                    var xml = XML.ToClass<StartTransport>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnStartTransport(xml);
                }
                else if (message.Contains("<StopTransport"))
                {
                    var xml = XML.ToClass<StopTransport>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnStopTransport(xml);
                }

                else if (message.Contains("<QueryBoardInfo"))
                {
                    var xml = XML.ToClass<QueryBoardInfo>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    if (_cfg.FeatureQueryBoardInfo)
                        OnQueryBoardInfo(xml);
                }

                else if (message.Contains("<Command"))
                {
                    var xml = XML.ToClass<Command>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    if (_cfg.FeatureCommand)
                        OnCommand(xml);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        private void OnCheckAlive(CheckAlive data)
        {
            _receivedCheckAlive = data;
            CheckAliveReceived?.Invoke(this, data);

            PostCheckAliveReceived(data);

        }
        private void OnServiceDescription(ServiceDescription data)
        {
            _receivedServiceDescription = data;
            ServiceDescriptionReceived?.Invoke(this, data);

            PostServiceDescriptionReceived();
        }
        protected virtual void OnNotification(Notification data)
        {
            _receivedNotification = data;
            NotificationReceived?.Invoke(this, data);

            PostNotificationReceived(data);
        }
        protected virtual void OnMachineReady(MachineReady data)
        {
            _receivedMachineReady = data;
            MachineReadyReceived?.Invoke(this, data);

            PostMachineReadyReceived(data);
        }
        protected virtual void OnRevokeMachineReady(RevokeMachineReady data)
        {
            _receivedRevokeMachineReady = data;
            RevokeMachineReadyReceived?.Invoke(this, data);

            PostRevokeMachineReadyReceived(data);
        }
        protected virtual void OnStartTransport(StartTransport data)
        {
            _receivedStartTransport = data;
            StartTransportReceived?.Invoke(this, data);

            PostStartTransportReceived(data);
        }
        protected virtual void OnStopTransport(StopTransport data)
        {
            _receivedStopTransport = data;
            StopTransportReceived?.Invoke(this, data);

            PostStopTransportReceived(data);
        }
        protected virtual void OnQueryBoardInfo(QueryBoardInfo data)
        {
            _receivedQueryBoardInfo = data;
            QueryBoardInfoReceived?.Invoke(this, data);

            PostQueryBoardInfoReceived(data);
        }
        protected virtual void OnCommand(Command data)
        {
            _receivedCommand = data;
            CommandReceived?.Invoke(this, data);

            PostCommandReceived(data);
        }
    }
}
