using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace HermesLib
{
    public partial class Supervisory
    {
        public event TEvent<CheckAlive>                     CheckAliveReceived;
        public event TEvent<SetConfiguration>               SetConfigurationReceived;
        public event TEvent<GetConfiguration>               GetConfigurationReceived;
        public event TEvent<CurrentConfiguration>           CurrentConfigurationReceived;
        public event TEvent<SupervisoryServiceDescription>  SupervisoryServiceDescriptionReceived;
        public event TEvent<BoardArrived>                   BoardArrivedReceived;
        public event TEvent<BoardDeparted>                  BoardDepartedReceived;
        public event TEvent<QueryWorkOrderInfo>             QueryWorkOrderInfoReceived;
        public event TEvent<SendWorkOrderInfo>              SendWorkOrderInfoReceived;
        public event TEvent<ReplyWorkOrderInfo>             ReplyWorkOrderInfoReceived;

        private void OnMessageReceived(string message)
        {
            try
            {
                if (message.Contains("<CheckAlive"))
                {
                    var xml = XML.ToClass<CheckAlive>(message);
                    if (FeatureCheckAliveResponse)
                        OnCheckAlive(xml);
                }
                else if (message.Contains("<SetConfiguration"))
                {
                    var xml = XML.ToClass<SetConfiguration>(message);
                    OnSetConfiguration(xml);
                }
                else if (message.Contains("<GetConfiguration"))
                {
                    var xml = XML.ToClass<GetConfiguration>(message);
                    OnGetConfiguration(xml);
                }
                else if (message.Contains("<CurrentConfiguration"))
                {
                    var xml = XML.ToClass<CurrentConfiguration>(message);
                    OnCurrentConfiguration(xml);
                }
                else if (message.Contains("<SupervisoryServiceDescription"))
                {
                    var xml = XML.ToClass<SupervisoryServiceDescription>(message);
                    OnSupervisoryServiceDescription(xml);
                }
                else if (message.Contains("<BoardArrived"))
                {
                    var xml = XML.ToClass<BoardArrived>(message);

                    if (FeatureBoardTracking)
                    {
                        OnBoardArrived(xml);
                    }
                }
                else if (message.Contains("<BoardDeparted"))
                {
                    var xml = XML.ToClass<BoardDeparted>(message);

                    if (FeatureBoardTracking)
                    {
                        OnBoardDeparted(xml);
                    }
                }
                else if (message.Contains("<QueryWorkOrderInfo"))
                {
                    var xml = XML.ToClass<QueryWorkOrderInfo>(message);

                    if (FeatureQueryWorkOrderInfo)
                    {
                        OnQueryWorkOrderInfo(xml);
                    }
                }
                else if (message.Contains("<SendWorkOrderInfo"))
                {
                    var xml = XML.ToClass<SendWorkOrderInfo>(message);

                    if (FeatureSendWorkOrderInfo)
                    {
                        OnSendWorkOrderInfo(xml);
                    }
                }
                else if (message.Contains("<ReplyWorkOrderInfo"))
                {
                    var xml = XML.ToClass<ReplyWorkOrderInfo>(message);
                    if (FeatureReplyWorkOrderInfo)
                    {
                        OnReplyWorkOrderInfo(xml);
                    }
                }
            }
            catch (Exception ex)
            {
                Logs.Get.HermesSupervisory.Error(ex);
            }
        }

        private void OnCheckAlive(CheckAlive data)
        {
            _receivedCheckAlive = data;
            CheckAliveReceived?.Invoke(this, data);

            _checkAliveTimeout?.Stop();

            SendCheckAlive(data.Id);
        }

        private void OnSupervisoryServiceDescription(SupervisoryServiceDescription data)
        {
            _receivedSupervisoryServiceDescription = data;
            SupervisoryServiceDescriptionReceived?.Invoke(this, data);

            SendSupervisoryServiceDescription(SystemId, Version);
        }

        public virtual void OnSetConfiguration(SetConfiguration data)
        {
            _receivedSetConfiguration = data;
            SetConfigurationReceived?.Invoke(this, data);
        }

        public virtual void OnGetConfiguration(GetConfiguration data)
        {
            _receivedGetConfiguration = data;
            GetConfigurationReceived?.Invoke(this, data);
        }

        public virtual void OnCurrentConfiguration(CurrentConfiguration data)
        {
            _receivedCurrentConfiguration = data;
            CurrentConfigurationReceived?.Invoke(this, data);
        }

        public virtual void OnBoardArrived(BoardArrived data)
        {
            _receivedBoardArrived = data;
            BoardArrivedReceived?.Invoke(this, data);
        }

        public virtual void OnBoardDeparted(BoardDeparted data)
        {
            _receivedBoardDeparted = data;
            BoardDepartedReceived?.Invoke(this, data);
        }

        public virtual void OnQueryWorkOrderInfo(QueryWorkOrderInfo data)
        {
            _receivedQueryWorkOrderInfo = data;
            QueryWorkOrderInfoReceived?.Invoke(this, data);
        }

        public virtual void OnSendWorkOrderInfo(SendWorkOrderInfo data)
        {
            _receivedSendWorkOrderInfo = data;
            SendWorkOrderInfoReceived?.Invoke(this, data);
        }

        public virtual void OnReplyWorkOrderInfo(ReplyWorkOrderInfo data)
        {
            _receivedReplyWorkOrderInfo = data;
            ReplyWorkOrderInfoReceived?.Invoke(this, data);
        }

    }
}
