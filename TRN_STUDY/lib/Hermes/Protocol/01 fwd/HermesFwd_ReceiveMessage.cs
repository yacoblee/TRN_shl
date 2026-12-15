using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace HermesLib
{
    public partial class HermesFwd
    {
        public event TEvent<CheckAlive>                     CheckAliveReceived;
        public event TEvent<ServiceDescription>             ServiceDescriptionReceived;
        public event TEvent<Notification>                   NotificationReceived;
        public event TEvent<BoardAvailable>                 BoardAvailableReceived;
        public event TEvent<RevokeBoardAvailable>           RevokeBoardAvailableReceived;
        public event TEvent<TransportFinished>              TransportFinishedReceived;
        public event TEvent<BoardForecast>                  BoardForecastReceived;
        public event TEvent<SendBoardInfo>                  SendBoardInfoReceived;
        public event TEvent<Command>                        CommandReceived;

        private void OnMessageReceived(string message)
        {
            try
            {
                if (message.Contains("<CheckAlive"))
                {
                    var xml = XML.ToClass<CheckAlive>(message);
                    //_logger.Info($"[RECEIVE] {xml.ToMessage()}");
                    if (_cfg.FeatureCheckAliveResponse)
                    {
                        OnCheckAlive(xml);
                    }
                }
                else if (message.Contains("<ServiceDescription"))
                {
                    var xml = XML.ToClass<ServiceDescription>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnServiceDescription(xml);
                    IsEstablished = true;
                }
                else if (message.Contains("<Notification"))
                {
                    var xml = XML.ToClass<Notification>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnNotification(xml);
                }
                else if (message.Contains("<BoardAvailable"))
                {
                    var xml = XML.ToClass<BoardAvailable>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnBoardAvailable(xml);
                }
                else if (message.Contains("<RevokeBoardAvailable"))
                {
                    var xml = XML.ToClass<RevokeBoardAvailable>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnRevokeBoardAvailable(xml);
                }
                else if (message.Contains("<TransportFinished"))
                {
                    var xml = XML.ToClass<TransportFinished>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    OnTransportFinished(xml);
                }
                else if (message.Contains("<BoardForecast"))
                {
                    var xml = XML.ToClass<BoardForecast>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    if (_cfg.FeatureBoardForecast)
                    {
                        OnBoardForecast(xml);
                    }
                }
                else if (message.Contains("<SendBoardInfo"))
                {
                    var xml = XML.ToClass<SendBoardInfo>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    if (_cfg.FeatureSendBoardInfo)
                    {
                        OnSendBoardInfo(xml);
                    }
                }
                else if (message.Contains("<Command"))
                {
                    var xml = XML.ToClass<Command>(message);
                    _log.Info($"[RECEIVE] {xml.ToMessage()}");
                    if (_cfg.FeatureCommand)
                    {
                        OnCommand(xml);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        protected virtual void OnCheckAlive(CheckAlive data)
        {

            ReceivedCheckAlive = data;
            CheckAliveReceived?.Invoke(this, data);

            lock (_checkAliveTimeoutLocker)
            {
                _checkAliveTimeout.Stop(); 
            }

            PostCheckAliveReceived(data);
        }
        protected virtual void OnServiceDescription(ServiceDescription data)
        {
            ReceivedServiceDescription = data;
            ServiceDescriptionReceived?.Invoke(this, data);

            PostServiceDescriptionReceived(data);
        }
        protected virtual void OnNotification(Notification data)
        {
            ReceivedNotification = data;
            NotificationReceived?.Invoke(this, data);

            PostNotificationReceived(data);
        }
        protected virtual void OnBoardAvailable(BoardAvailable data)
        {
            ReceivedBoardAvailable = data;
            BoardAvailableReceived?.Invoke(this, data);

            PostBoardAvailableReceived(data);
        }
        protected virtual void OnRevokeBoardAvailable(RevokeBoardAvailable data)
        {
            ReceivedRevokeBoardAvailable = data;
            RevokeBoardAvailableReceived?.Invoke(this, data);

            PostRevokeBoardAvailableReceived(data);
        }
        protected virtual void OnTransportFinished(TransportFinished data)
        {
            ReceivedTransportFinished = data;
            TransportFinishedReceived?.Invoke(this, data);

            PostTransportFinishedReceived(data);
        }
        protected virtual void OnBoardForecast(BoardForecast data)
        {
            ReceivedBoardForecast = data;
            BoardForecastReceived?.Invoke(this, data);

            PostBoardForecastReceived(data);
        }
        protected virtual void OnSendBoardInfo(SendBoardInfo data)
        {
            ReceivedSendBoardInfo = data;
            SendBoardInfoReceived?.Invoke(this, data);

            PostSendBoardInfoReceived(data);
        }
        protected virtual void OnCommand(Command data)
        {
            ReceivedCommand = data;
            CommandReceived?.Invoke(this, data);

            PostCommandReceived(data);
        }
    }
}
