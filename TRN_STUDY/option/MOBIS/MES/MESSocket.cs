using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;
using TsmTCP.Standard;
using TsmReference;

namespace MOBIS.MES
{
    public class MESSocket
    {
        public event TEvent<bool> Connected;
        public event TEvent<string> Received;
        public event TEvent<string> Sent;
        public event TEvent T3Timeout;

        public enum MSG_TYPE { M1, M2, M3, M4, MA_S, MA_C, MS }
        public SOCKET_TYPE SocketType { get; set; }
        public string IPAddress { get; set; }
        public int Port { get; set; }

        private ActiveSocket_1vs1 _ActiveSocket;
        private PassiveSocket_1vs1 _PassiveSocket;
        private Timer _T3TimeoutTimer;

        public bool IsConnect { get; private set; }

        public MESSocket(SOCKET_TYPE socketType = SOCKET_TYPE.ACTIVE, string ip = "", int port = 0)
        {
            SocketType = socketType;
            IPAddress = ip;
            Port = port;
        }

        public void Initialize()
        {
            InitializeT3TimoutTimer();
            InitializeSockets();
        }

        public void Dispose()
        {
            DisposeT3TimeoutTimer();
            DisposeSockets();
            DisposeEvents();
        }

        private void DisposeSockets()
        {
            if (_ActiveSocket != null)
            {
                _ActiveSocket.Dispose();
                _ActiveSocket = null;
            }

            if (_PassiveSocket != null)
            {
                _PassiveSocket.Dispose();
                _PassiveSocket = null;
            }
        }

        private void DisposeEvents()
        {
            TEVENT.Unsubscribe(ref T3Timeout);
            TEVENT.Unsubscribe(ref Connected);
            TEVENT.Unsubscribe(ref Received);
            TEVENT.Unsubscribe(ref Sent);
        }

        private void InitializeSockets()
        {
            if (SocketType == SOCKET_TYPE.ACTIVE)
            {
                if (_ActiveSocket == null)
                {
                    _ActiveSocket = new ActiveSocket_1vs1(IPAddress, Port);
                    _ActiveSocket.Connected += (s, connected) => OnConnected(connected);
                    _ActiveSocket.MessageReceived += OnReceived;
                    _ActiveSocket.Begin();
                }
            }
            else
            {
                if (_PassiveSocket == null)
                {
                    _PassiveSocket = new PassiveSocket_1vs1(Port);
                    _PassiveSocket.Connected += (s, connected) => OnConnected(connected);
                    _PassiveSocket.MessageReceived += OnReceived;
                    _PassiveSocket.Begin();
                }
            }
        }

        private void OnConnected(bool connected)
        {
            IsConnect = connected;
            Connected?.Invoke(this, connected);
        }

        private void InitializeT3TimoutTimer()
        {
            if (_T3TimeoutTimer == null)
            {
                _T3TimeoutTimer = new Timer((SV.Get().T3.ToInt() + 2) * 1000);
                _T3TimeoutTimer.AutoReset = false;
                _T3TimeoutTimer.Elapsed += (s, e) =>
                {
                    T3Timeout?.Invoke(this);
                };
            }
        }

        private void DisposeT3TimeoutTimer()
        {
            if (_T3TimeoutTimer != null)
            {
                _T3TimeoutTimer.Stop();
                _T3TimeoutTimer.Dispose();
                _T3TimeoutTimer = null;
            }
        }

        //

        private void OnReceived(object s, string message)
        {
            var data = message.Split('/');

            if (data[2].StartsWith("M2") || data[2].StartsWith("M4"))
            {
                _T3TimeoutTimer?.Stop();
            }

            Received?.Invoke(this, message);
        }

        public void Send(MSG_TYPE type, string barcode = "", float cycleTime = 0f, string alarmCode = "")
        {
            //if (!IsConnect) return;

            switch (type)
            {
            case MSG_TYPE.M1:
                Send(M1.GetMessage(barcode));
                _T3TimeoutTimer?.Start();
                break;

            case MSG_TYPE.M3:
                Send(M3.GetMessage(barcode, cycleTime));
                _T3TimeoutTimer?.Start();
                break;

            case MSG_TYPE.MA_S:
                System.Threading.Tasks.Task.Delay(300);
                Send(MA.GetAlarmMessage(alarmCode));
                break;

            case MSG_TYPE.MA_C:
                System.Threading.Tasks.Task.Delay(300);
                Send(MA.GetClearMessage(alarmCode));
                break;

            case MSG_TYPE.MS:
                Send(MS.GetMessage());
                break;

            default: break;
            }
        }

        private void Send(string message)
        {
            _ActiveSocket?.Send(message);
            _PassiveSocket?.Send(message);
            Sent?.Invoke(this, message);
        }
    }
}
