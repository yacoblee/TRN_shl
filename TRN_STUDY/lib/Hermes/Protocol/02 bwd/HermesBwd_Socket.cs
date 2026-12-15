using HermesLib.Forms;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

using TsmTCP;
using TsmTCP.Standard;

namespace HermesLib
{
    public partial class HermesBwd
    {
        private void StartSocket()
        {
            _log.Info($"[OPEN SOCKET]\r\n" +
                $"CheckAliveTimeout = {_cfg.CheckAliveTimeout}\r\n" +
                $"Port = {_cfg.Port}\r\n");

            lock (_checkAliveTimeoutLocker)
            {
                _checkAliveTimeout = new System.Timers.Timer(_cfg.CheckAliveTimeout * 1000);
                _checkAliveTimeout.AutoReset = false;
                _checkAliveTimeout.Elapsed += _checkAliveTimeout_Elapsed;
            }

            lock (_checkAliveSendTimerLocker)
            {
                _checkAliveSendTimer = new System.Timers.Timer(_cfg.CheckAliveInterval * 10000);
                _checkAliveSendTimer.Elapsed += _checkAliveSendTimer_Elapsed;
            }

            _socket = new PassiveSocket_1vs1()
            {
                EncodingType = Encoding.Default,
                PORT = _cfg.Port,
                STX = "<Hermes",
                ETX = "</Hermes>",
            };
            _socket.Connected += _socket_Connected;
            _socket.MessageReceived += _socket_MessageReceived;
            _socket.MessageSent += _socket_MessageSent;
            _socket.ThrowException += _socket_ThrowException;

            _socket.Begin();
        }



        private void StopSocket()
        {
            _log.Info($"[CONNECTED] false");
            OnConnectedChanged(false);

            lock (_checkAliveTimeoutLocker)
            {
                if (_checkAliveTimeout != null)
                {
                    _checkAliveTimeout.Stop();
                    _checkAliveTimeout.Elapsed -= _checkAliveTimeout_Elapsed;
                    _checkAliveTimeout.Dispose();
                    _checkAliveTimeout = null;
                }
            }

            lock (_checkAliveSendTimerLocker)
            {
                if (_checkAliveSendTimer != null)
                {
                    _checkAliveSendTimer.Stop();
                    _checkAliveSendTimer.Elapsed -= _checkAliveSendTimer_Elapsed;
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

        public void Send(IHermesMsg xml)
        {
            if (!IsConnected)
                return;

            var msg = xml.ToMessage().Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
            _socket?.Send(msg.Replace(_socket.STX, "").Replace(_socket.ETX, ""));
            if (!msg.Contains("CheckAlive"))
                _log.Info($"[SEND] {msg}");
        }

        // socket

        private void _socket_ThrowException(object s, Exception ex)
        {
            _errorLog.Error(ex);
        }

        private void _socket_MessageSent(object s, string msg)
        {
            //_logger.Info($"[S] {msg}");
        }

        private void _socket_MessageReceived(object s, string msg)
        {
            OnMessageReceived(_socket.STX + msg + _socket.ETX);
        }

        private void _socket_Connected(object s, bool connected)
        {
            _log.Info($"[CONNECTED] {connected}");
            if (connected)
            {
                OnConnectedChanged(true);
                lock (_checkAliveSendTimerLocker)
                {
                    _checkAliveSendTimer.Start();
                }
            }
            else
            {
                OnConnectedChanged(false);
                OnBwdMachineReadyChanged(false);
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
    }
}
