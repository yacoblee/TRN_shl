using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;

using TsmReference;

using TsmTCP.Standard;

namespace HanwhaPrecisionMachinery
{
    public class MainSocket
    {
        public event TEvent<bool> Connected;
        public event TEvent<string> Received;
        public event TEvent<string> Sent;
        public event TEvent<Exception> Excepted;

        private PassiveSocket_1vs1 _socket;

        public MainSocket()
        {
            Start();
        }

        public void Dispose()
        {
            Stop();

            try
            {
                TEVENT.Unsubscribe(ref Connected);
                TEVENT.Unsubscribe(ref Received);
                TEVENT.Unsubscribe(ref Sent);
                TEVENT.Unsubscribe(ref Excepted);
            }
            catch (Exception ex)
            {

            }
        }

        public void Start()
        {
            if (_socket == null)
            {
                _socket = new PassiveSocket_1vs1();
                _socket.PORT = SV.Get.Port;
                _socket.EncodingType = Encoding.UTF8;
                _socket.STX = "\x02";
                _socket.ETX = "\x03";

                _socket.Connected += _socket_Connected;
                _socket.MessageReceived += _socket_MessageReceived;
                _socket.MessageSent += _socket_MessageSent;
                _socket.ThrowException += _socket_ThrowException;

                _socket.Begin();
            }
        }

        public void Stop()
        {
            if (_socket != null)
            {
                if (_socket != null)
                {
                    _socket.Dispose();
                    _socket = null;
                }
            }
        }

        private void _socket_Connected(object s, bool e1)
        {
            Connected?.BeginInvoke(this, e1, new AsyncCallback(ConnectedCallback), null);
        }
        private void ConnectedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<bool>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void _socket_MessageReceived(object s, string e1)
        {
            Received?.BeginInvoke(this, e1, new AsyncCallback(ReceivedCallback), null);
        }
        private void ReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void _socket_MessageSent(object s, string e1)
        {
            Sent?.BeginInvoke(this, e1, new AsyncCallback(SentCallback), null);
        }
        private void SentCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void _socket_ThrowException(object s, Exception e1)
        {
            Excepted?.BeginInvoke(this, e1, new AsyncCallback(ExceptedCallback), null);
        }
        private void ExceptedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<Exception>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
