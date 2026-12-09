using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmReference.Interfaces;
using System.Net.Sockets;
using System.Net;
using TsmTCP;

namespace TSM_Reflow.opt.LGE
{
    public class TSocket
    {
        public event TEvent<bool> Connected;
        protected virtual void OnConnected(bool conn) {
            if (Connected.IsNull()) return;
            Connected( this, conn );
        }

        public event TEvent<string> Received;
        protected virtual void OnReceived(string msg) {
            if (Received.IsNull()) return;
            Received( this, msg );
        }

        public event TEvent<string> Sent;
        protected virtual void OnSent(string msg) {
            if (Sent.IsNull()) return;
            Sent( this, msg );
        }

        //==================================================
        private Socket m_sock;

        //==================================================
        public TSocket(Socket sock) {
            m_sock = sock;

            //m_sock.SetSocketOption( SocketOptionLevel.IP, SocketOptionName.KeepAlive, 1000 );
        }

        public void Close() {
            if (m_sock != null) {
                if (m_sock.Connected) {
                    m_sock.Shutdown( SocketShutdown.Both );
                }
                m_sock.Close();
                m_sock = null;
            }
            OnConnected( false );
        }

        //==================================================
        public void Send(object message2) {
            if (m_sock == null)
                return;

            string message = (string)message2;

            LGEMessageBuffer buffer = new LGEMessageBuffer( m_sock, message );

            try {
                m_sock.BeginSend( buffer.Buffer, 0, buffer.Buffer.Length, SocketFlags.None, new AsyncCallback( SendCallback ), buffer );
            }
            catch (SocketException) {
                Close();
            }
        }

        private void SendCallback(IAsyncResult ar) {
            LGEMessageBuffer buffer = ar.AsyncState as LGEMessageBuffer;
            try {
                int sentBytes = buffer.WorkingSocket.EndSend( ar );
                OnSent( buffer.Message );
            }
            catch (SocketException) {

            }
            catch (ObjectDisposedException) {

            }
        }

        //==================================================
        public void Receive() {
            if (m_sock == null)
                return;

            LGEMessageBuffer buffer = new LGEMessageBuffer( m_sock, 1024 );
            try {
                m_sock.BeginReceive( buffer.Buffer, 0, buffer.Buffer.Length, SocketFlags.None, new AsyncCallback( ReceiveCallback ), buffer );
            }
            catch (SocketException) {
                Receive();
            }
            catch (ObjectDisposedException) {
                Close();
            }
        }

        private void ReceiveCallback(IAsyncResult ar) {
            try {
                LGEMessageBuffer buffer = ar.AsyncState as LGEMessageBuffer;
                int recvBytes = buffer.WorkingSocket.EndReceive( ar );
                if (recvBytes > 0) {
                    OnReceived( buffer.Message );
                }
                Receive();
            }
            catch (SocketException) {
                Receive();
            }
            catch (ObjectDisposedException) {
                Close();
            }
        }
    }
}
