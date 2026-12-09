using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

using TsmTCP.Standard;

namespace HermesLib
{
    public partial class Supervisory : SpvConfiguration
    {
        //private NLogger6 _logger;

        private PassiveSocket_1vs1 _socket;
        private System.Timers.Timer _checkAliveTimeout;

        #region received messages
        private CheckAlive _receivedCheckAlive;

        private SetConfiguration _receivedSetConfiguration;
        private GetConfiguration _receivedGetConfiguration;
        private CurrentConfiguration _receivedCurrentConfiguration;

        private SupervisoryServiceDescription _receivedSupervisoryServiceDescription;

        private BoardArrived _receivedBoardArrived;
        private BoardDeparted _receivedBoardDeparted;

        private QueryWorkOrderInfo _receivedQueryWorkOrderInfo;
        private SendWorkOrderInfo _receivedSendWorkOrderInfo;
        private ReplyWorkOrderInfo _receivedReplyWorkOrderInfo; 
        #endregion

        


        public string LogFilePath => Logs.Get.HermesSupervisory.GetLogFilePath();

        public MSGTYPE? CurrentStep { get; set; }

        public Supervisory()
        {
            StartSocket();
        }

        public void Dispose()
        {

            StopSocket();

            TEVENT.Unsubscribe(ref CheckAliveReceived);
            TEVENT.Unsubscribe(ref SetConfigurationReceived);
            TEVENT.Unsubscribe(ref GetConfigurationReceived);
            TEVENT.Unsubscribe(ref CurrentConfigurationReceived);
            TEVENT.Unsubscribe(ref SupervisoryServiceDescriptionReceived);
            TEVENT.Unsubscribe(ref BoardArrivedReceived);
            TEVENT.Unsubscribe(ref BoardDepartedReceived);
            TEVENT.Unsubscribe(ref QueryWorkOrderInfoReceived);
            TEVENT.Unsubscribe(ref SendWorkOrderInfoReceived);
            TEVENT.Unsubscribe(ref ReplyWorkOrderInfoReceived);
        }

        public void StartSocket()
        {
            _checkAliveTimeout = new System.Timers.Timer(CheckAliveTimeout * 1000);
            _checkAliveTimeout.AutoReset = false;
            _checkAliveTimeout.Elapsed += _checkAliveTimeout_Elapsed;

            _socket = new PassiveSocket_1vs1()
            {
                EncodingType = Encoding.Default,
                PORT = Port,
                STX = "",
                ETX = "",
            };
            _socket.Connected += _socket_Connected;
            _socket.MessageReceived += _socket_MessageReceived;
            _socket.MessageSent += _socket_MessageSent;
            _socket.ThrowException += _socket_ThrowException;

            _socket.Begin();
        }

        public void StopSocket()
        {

            if (_checkAliveTimeout != null)
            {
                _checkAliveTimeout.Stop();
                _checkAliveTimeout.Elapsed -= _checkAliveTimeout_Elapsed;
                _checkAliveTimeout.Dispose();
                _checkAliveTimeout = null;
            }

            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }
        }

        public void Send(IHermesMsg xml)
        {
            _socket?.Send(xml.ToMessage());
        }

        // socket

        private void _socket_ThrowException(object s, Exception ex)
        {
            Logs.Get.HermesSupervisory.Error(ex);
        }

        private void _socket_MessageSent(object s, string msg)
        {
            Logs.Get.HermesSupervisory.Info($"[S] {msg}");
        }

        private void _socket_MessageReceived(object s, string msg)
        {
            Logs.Get.HermesSupervisory.Info($"[R] {msg}");

            OnMessageReceived(msg);
        }

        private void _socket_Connected(object s, bool connected)
        {
            Logs.Get.HermesSupervisory.Info($"[C] {connected}");
        }

        // check alive

        private void _checkAliveTimeout_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!FeatureCheckAliveResponse)
                return;

            // CheckAlive 송신 메시지의 응답이 시간 내에 미수신.

            StopSocket();
            StartSocket();
        }

    }
}
