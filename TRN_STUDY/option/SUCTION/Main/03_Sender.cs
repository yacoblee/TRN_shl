using System;
using System.Net.Sockets;
using TsmReference;

namespace RTSMProtocol
{
    public class Sender {
        public event TEvent<string> Sent;
        public event TEvent<string> Closed;
        public Socket WorkingSocket {
            set {
                _socket = value;

            }
        }

        private Socket _socket;

        public void Stop() {
            _socket = null;
        }
        protected void OnClosed()
        {
            if (Closed != null)
                Closed( this, _socket.RemoteEndPoint.ToString() );
        }

        // Sending Process.
        public void Send(string msg) {
            if (_socket == null)
                return;
            try {
                MsgBuffer buffer = new MsgBuffer( _socket, msg );
                _socket.BeginSend( buffer.Buffer, 0, buffer.Buffer.Length, SocketFlags.None, new AsyncCallback( SendCallback ), buffer );
            } catch (SocketException se) {
            } catch (ObjectDisposedException ode) {
            }
        }

        private void SendCallback(IAsyncResult ar) {
            try {
                MsgBuffer buffer = ar.AsyncState as MsgBuffer;
                int sentBytes = buffer.WorkingSocket.EndSend( ar );
                OnSent( buffer.Message );
            } catch (SocketException se) {
                OnClosed();
            } catch (ObjectDisposedException ode) {
                OnClosed();
            } catch (Exception ex) {
                OnClosed();
            }
        }

        protected void OnSent(string msg) {
            if (Sent != null) {
                Sent( this, msg );
            }
        }

    }
}
