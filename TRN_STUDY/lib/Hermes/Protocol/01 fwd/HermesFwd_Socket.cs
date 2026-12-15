using HermesLib.Forms;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

using TsmTCP;
using TsmTCP.Standard;

namespace HermesLib
{
    public partial class HermesFwd
    {
        private void StartSocket()
        {
            _log.Info($"[OPEN SOCKET]\r\n" +
                $"CheckAliveInterval = {_cfg.CheckAliveInterval}\r\n" +
                $"CheckAliveTimeout = {_cfg.CheckAliveTimeout}\r\n" +
                $"IP = {_cfg.IP}\r\n" +
                $"Port = {_cfg.Port}\r\n");

            lock (_checkAliveSendTimerLocker)
            {
                if (_checkAliveSendTimer == null)
                {
                    _checkAliveSendTimer = new System.Timers.Timer(_cfg.CheckAliveInterval * 1000);
                    _checkAliveSendTimer.Elapsed += CheckAliveSendTimer_Elapsed;
                }
            }
            lock (_checkAliveTimeoutLocker)
            {
                if (_checkAliveTimeout == null)
                {
                    _checkAliveTimeout = new System.Timers.Timer(_cfg.CheckAliveTimeout * 1000);
                    _checkAliveTimeout.AutoReset = false;
                    _checkAliveTimeout.Elapsed += CheckAliveTimeout_Elapsed;
                }
            }
            if (_socket == null)
            {
                _socket = new ActiveSocket_1vs1();
                _socket.IP = _cfg.IP;
                _socket.PORT = _cfg.Port;
                _socket.EncodingType = Encoding.Default;
                _socket.STX = "<Hermes";
                _socket.ETX = "</Hermes>";

                _socket.Connected += ForwardSocket_Connected;
                _socket.MessageReceived += ForwardSocket_MessageReceived;
                _socket.MessageSent += ForwardSocket_MessageSent;
                _socket.ThrowException += ForwardSocket_ThrowException;

                _socket.Begin();
            }
        }

        private void StopSocket()
        {
            IsEstablished = false;
            _log.Info($"[CONNECTED] false");
            OnConnectedChanged(false);

            lock (_checkAliveTimeoutLocker)
            {
                if (_checkAliveTimeout != null)
                {
                    _checkAliveTimeout.Stop();
                    _checkAliveTimeout.Elapsed -= CheckAliveTimeout_Elapsed;
                    _checkAliveTimeout.Dispose();
                    _checkAliveTimeout = null;
                }
            }
            lock (_checkAliveSendTimerLocker)
            {
                if (_checkAliveSendTimer != null)
                {
                    _checkAliveSendTimer.Stop();
                    _checkAliveSendTimer.Elapsed -= CheckAliveSendTimer_Elapsed;
                    _checkAliveSendTimer.Dispose();
                    _checkAliveSendTimer = null;
                }
            }
            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }
            _log.Info("[CLOSE SOCKET]");
        }

        //-------------------------------------------------------------------------

        public void Send(IHermesMsg xml)
        {
            if (!IsConnected)
                return;

            var msg = xml.ToMessage().Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
            _socket?.Send(msg.Replace(_socket.STX, "").Replace(_socket.ETX, ""));
            if (!msg.Contains("CheckAlive"))
                _log.Info($"[SEND] {msg}");
        }

        //-------------------------------------------------------------------------

        private void ForwardSocket_Connected(object s, bool connected)
        {
            _log.Info($"[CONNECTED] {connected}");

            if (connected)
            {
                OnConnectedChanged(true);
                SendServiceDescription();


                lock (_checkAliveSendTimerLocker)
                {
                    _checkAliveSendTimer.Start();
                }
            }
            else
            {
                IsEstablished = false;
                OnConnectedChanged(false);
                OnMachineReadyChanged(false);
                IsBoardAvailable = false;
                IsTransporting = false;
                StopTimerStartTransportWaiting();

                lock (_checkAliveTimeoutLocker)
                {
                    _checkAliveTimeout?.Stop();
                }
                lock (_checkAliveSendTimerLocker)
                {
                    _checkAliveSendTimer?.Stop();
                }
            }
        }

        private void ForwardSocket_MessageReceived(object s, string msg)
        {
            OnMessageReceived(_socket.STX + msg + _socket.ETX);
        }

        private void ForwardSocket_MessageSent(object s, string msg)
        {
            //_logger.Info($"[S] {msg}");
        }

        private void ForwardSocket_ThrowException(object s, Exception ex)
        {
            _errorLog.Error(ex);
        }
    }
}
