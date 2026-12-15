using System;
using System.Net.Sockets;
using TsmReference;

namespace RTSMProtocol
{
    public class Receiver
    {
        public event TEvent<string> Received;
        public event TEvent<string> Closed;
        public Socket WorkingSocket {
            set {
                _socket = value;
                _ipPort = _socket.RemoteEndPoint.ToString().Trim();
            }
        }

        private Socket _socket;
        private string _ipPort;
        private bool _stop = true;
        
        //========================================
        public void Start()
        {
            _stop = false;
            Receive();

        }
        private void Receive() {
            if (_stop)
                return;

            try {
                MsgBuffer buffer = new MsgBuffer( _socket, 1024 );
                _socket.BeginReceive( buffer.Buffer, 0, buffer.Buffer.Length, SocketFlags.None, new AsyncCallback( ReceiveCallback ), buffer );
            }
            catch (SocketException se) {
                if (se.ErrorCode == 10054) {
                    OnClosed();
                    return;
                }
                Receive();
            }
            catch (ObjectDisposedException ode) {
                OnClosed();
            }
        }
        private void ReceiveCallback(IAsyncResult ar) {
            if (_stop)
                return;

            try {
                MsgBuffer buffer = ar.AsyncState as MsgBuffer;
                int recvBytes = buffer.WorkingSocket.EndReceive( ar );
                if (recvBytes <= 0)
                {
                    OnClosed();
                    return;
                }
                if (recvBytes > 0) {
                    OnReceived( buffer.Message );
                }
                Receive();
            }
            catch (SocketException se) {
                if (se.ErrorCode == 10054) {
                    OnClosed();
                    return;
                }
                Receive();
            }
            catch (ObjectDisposedException ode) {
                OnClosed();
            }
        }
        protected void OnReceived(string msg) {
            if (_stop)
                return;

            if (Received != null) {
                Received( this, msg );
            }
        }

        public void Stop()
        {
            _stop = true;
            _socket = null;

        }

        protected void OnClosed()
        {
            if (Closed != null) {
                Closed( this, _ipPort );
            }
        }

    }
}
