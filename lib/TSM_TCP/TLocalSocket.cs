using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

using TsmTCP.Standard;

namespace TsmTCP
{
    public class TLocalSocket
    {
        public event TEvent<bool> Connected;
        protected virtual void OnConnected(bool connected)
        {
            Debugs.Get.TLocalSocket.Info($"{connected}");

            Connected?.BeginInvoke(this, connected, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<bool>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    Debugs.Get.TLocalSocket.Info(ex.ToJson());
                    throw ex;
                }
            }), null);
        }

        public event TEvent<string> MessageReceived;
        protected virtual void OnMessageReceived(string message)
        {
            Debugs.Get.TLocalSocket.Info(message);

            MessageReceived?.BeginInvoke(this, message, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<string>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    Debugs.Get.TLocalSocket.Info(ex.ToJson());
                    throw ex;
                }
            }), null);
        }

        public event TEvent<string> MessageSent;
        protected virtual void OnMessageSent(string message)
        {
            Debugs.Get.TLocalSocket.Info(message);

            MessageSent?.BeginInvoke(this, message, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<string>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    Debugs.Get.TLocalSocket.Info(ex.ToJson());
                    throw ex;
                }
            }), null);
        }

        private PassiveSocket_1vs1 _host;
        private ActiveSocket_1vs1 _client;

        public enum MODE { Host, Client }
        private MODE _mode;

        public TLocalSocket(MODE mode)
        {
            _mode = mode;

            switch (_mode)
            {
                case MODE.Host:
                    _host = new PassiveSocket_1vs1(Encoding.UTF8, 30000);
                    _host.Connected += _host_Connected;
                    _host.MessageSent += _host_MessageSent;
                    _host.MessageReceived += _host_MessageReceived;
                    break;
                case MODE.Client:
                    _client = new ActiveSocket_1vs1(Encoding.UTF8, "127.0.0.1", 30000);
                    _client.Connected += _client_Connected;
                    _client.MessageSent += _client_MessageSent;
                    _client.MessageReceived += _client_MessageReceived;
                    _client.ThrowException += _client_ThrowException;
                    break;
                default:
                    break;
            }
        }
        public void Begin()
        {
            switch (_mode)
            {
                case MODE.Host:
                    _host.PORT = 30000;
                    _host?.Begin();
                    break;
                case MODE.Client:
                    _client.IP = "127.0.0.1";
                    _client.PORT = 30000;
                    _client?.Begin();
                    break;
                default:
                    break;
            }
        }
        public void Dispose()
        {
            if (_host != null)
            {
                _host.Dispose();
                _host = null;
            }
            if (_client != null)
            {
                _client.Dispose();
                _client = null;
            }
        }
        public void Send(string data)
        {
            switch (_mode)
            {
                case MODE.Host:
                    _host?.Send(data);
                    break;
                case MODE.Client:
                    _client?.Send(data);
                    break;
                default:
                    break;
            }
        }

        private void _client_Connected(object s, bool connected)
        {
            OnConnected(connected);
        }
        private void _client_MessageSent(object s, string message)
        {
            OnMessageSent(message);
        }
        private void _client_MessageReceived(object s, string message)
        {
            OnMessageReceived(message);
        }
        private void _client_ThrowException(object s, Exception ex)
        {
            Debugs.Get.TLocalSocket.Info(ex.ToJson());
        }

        private void _host_Connected(object s, bool connected)
        {
            OnConnected(connected);
        }
        private void _host_MessageSent(object s, string message)
        {
            OnMessageSent(message);
        }
        private void _host_MessageReceived(object s, string message)
        {
            OnMessageReceived(message);
        }
    }
}
