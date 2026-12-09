using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using TsmReference;

namespace TsmTCP.Standard
{
    public class PassiveSocket_1vs1
    {
        private bool IsConnected = false;
        //private CancellationTokenSource _receiveCancelToken;
        private Socket _listenSocket;
        private Socket _socket;
        private object _listenLocker = new object();
        private System.Timers.Timer _listenTimer;

        #region Events
        public event TEvent<bool> Connected;
        public event TEvent<string> MessageReceived;
        public event TEvent<string> MessageSent;
        public event TEvent<Exception> ThrowException;

        private void OnThrowException(Exception ex)
        {
            ThrowException?.Invoke(this, ex);
        }

        private void OnConnected(bool connected)
        {
            if (IsConnected != connected)
            {
                IsConnected = connected;
                Connected?.Invoke(null, connected);
            }
        }

        private void OnMessageReceived(string msg)
        {
            MessageReceived?.BeginInvoke(this, msg, new AsyncCallback(MessageReceivedCallback), null);
        }

        private void MessageReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
                var caller = result?.AsyncDelegate as TEvent<string>;
                caller?.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }

        protected virtual void OnMessageSent(string message)
        {
            MessageSent?.BeginInvoke(this, message, new AsyncCallback(MessageSentCallback), null);
        }

        private void MessageSentCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
                var caller = result.AsyncDelegate as TEvent<string>;
                caller?.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }
        #endregion

        public Encoding EncodingType { get; set; } = Encoding.ASCII;
        public int PORT { get; set; } = 9090;
        public string STX { get; set; } = "\x02";//((char)0x02).ToString();
        public string ETX { get; set; } = "\x03";//((char)0x03).ToString();

        private class StateObject
        {
            public const int BufferSize = 1024;

            public byte[] Buffer = new byte[BufferSize];

            public Socket WorkSocket;

            public StringBuilder Sb = new StringBuilder();
        }

        public PassiveSocket_1vs1()
        {
            IsConnected = false;

            ListenTimer_Initial();
        }
        public PassiveSocket_1vs1(int port = 9090)
        {
            EncodingType = Encoding.ASCII;
            PORT = port;
            IsConnected = false;

            ListenTimer_Initial();
        }
        public PassiveSocket_1vs1(Encoding encoding, int port = 9090)
        {
            EncodingType = encoding;
            PORT = port;
            IsConnected = false;

            ListenTimer_Initial();
        }
        public void Dispose()
        {
            try
            {
                ListenTimer_Dispose();
                ListenSocket_Dispose();
                Socket_Dispose();

                TEVENT.Unsubscribe(ref Connected);
                TEVENT.Unsubscribe(ref MessageReceived);
                TEVENT.Unsubscribe(ref MessageSent);
                TEVENT.Unsubscribe(ref ThrowException);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }
        public void Begin()
        {
            ListenTimer_Start();
        }
        public void Send(string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message))
                    return;
                if (_socket == null)
                    return;

                var msg = STX + message + ETX;
                var buffer = EncodingType.GetBytes(msg);
                var so = new StateObject();
                so.WorkSocket = _socket;
                so.Sb.Append(msg);
                _socket?.BeginSend(buffer, 0, buffer.Length, SocketFlags.None, new AsyncCallback(SendCallback), so);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(false);
                ListenTimer_Start();
            }
        }
        private void SendCallback(IAsyncResult ar)
        {
            try
            {
                // Retrieve the socket from the state object.  
                StateObject so = (StateObject)ar.AsyncState;

                // Complete sending the data to the remote device.  
                int bytesSent = so.WorkSocket.EndSend(ar);

                OnMessageSent(so.Sb.ToString());
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }

        private void ListenTimer_Initial()
        {
            try
            {
                if (_listenTimer == null)
                {
                    lock (_listenLocker)
                    {
                        _listenTimer = new System.Timers.Timer();
                        _listenTimer.Interval = 3000;
                        _listenTimer.AutoReset = false;
                        _listenTimer.Elapsed += ListenTimer_Elapsed;
                    }
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }
        private void ListenTimer_Dispose()
        {
            try
            {
                if (_listenTimer != null)
                {
                    lock (_listenLocker)
                    {
                        _listenTimer.Stop();

                        _listenTimer.Elapsed -= ListenTimer_Elapsed;
                        _listenTimer.Dispose();
                        _listenTimer = null;
                    }
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
            finally
            {
                lock (_listenLocker)
                {
                    _listenTimer = null; 
                }
            }
        }
        private void ListenTimer_Elapsed(object s, EventArgs ea)
        {
            Socket_Dispose();
            ListenSocket_Dispose();
            ListenSocket_Initial();
        }
        private void ListenTimer_Start()
        {
            try
            {
                if (_listenTimer != null)
                {
                    lock (_listenLocker)
                    {
                        if (_listenTimer.Enabled)
                            _listenTimer.Stop();
                        _listenTimer.AutoReset = false;
                        _listenTimer.Interval = 3000;
                        _listenTimer.Start(); 
                    }
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }

        private void ListenSocket_Initial()
        {
            try
            {
                if (_listenSocket == null)
                {
                    _listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
                    _listenSocket.Bind(new IPEndPoint(IPAddress.Any, PORT));
                    _listenSocket.Listen(100);
                    _listenSocket.BeginAccept(new AsyncCallback(BeginAccept_AsyncCallback), _listenSocket);
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                ListenTimer_Start();
            }
        }
        private void ListenSocket_Dispose()
        {
            try
            {
                if (_listenSocket != null)
                {
                    if (_listenSocket.Connected)
                    { _listenSocket.Shutdown(SocketShutdown.Both); }
                    _listenSocket.Close();
                    _listenSocket.Dispose();
                    _listenSocket = null;
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
            finally
            {
                _listenSocket = null;
            }
        }
        private void BeginAccept_AsyncCallback(IAsyncResult s)
        {
            try
            {
                _listenSocket = (Socket)s.AsyncState;
                if (_listenSocket != null)
                {
                    if (_socket != null)
                    {
                        if (_socket.Connected)
                        {
                            _socket.Shutdown(SocketShutdown.Both);
                        }
                        _socket.Close();
                        _socket.Dispose();
                        _socket = null;
                    }
                    OnThrowException(new Exception("기존 연결을 끊고, 새로운 연결을 사용합니다."));
                    OnConnected(false); // 기존 연결 끊고 새로 붙은 소켓을 사용한다.
                }
                if (_listenSocket != null)
                {
                    _socket = _listenSocket.EndAccept(s);
                    if (_socket != null)
                    {
                        OnConnected(true);

                        #region Set KeepAlive
                        int size = sizeof(UInt32);
                        UInt32 on = 1;
                        UInt32 keepAliveInterval = 10000;   // Send a packet once every 10 seconds.
                        UInt32 retryInterval = 1000;        // If no response, resend every second.
                        byte[] inArray = new byte[size * 3];
                        Array.Copy(BitConverter.GetBytes(on), 0, inArray, 0, size);
                        Array.Copy(BitConverter.GetBytes(keepAliveInterval), 0, inArray, size, size);
                        Array.Copy(BitConverter.GetBytes(retryInterval), 0, inArray, size * 2, size);

                        _socket.IOControl(IOControlCode.KeepAliveValues, inArray, null);
                        #endregion

                        Receive();  
                    }
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(false);
                ListenTimer_Start();
            }
        }

        private void Socket_Dispose()
        {
            try
            {
                if (_socket != null)
                {
                    if (_socket.Connected)
                    {
                        _socket.Shutdown(SocketShutdown.Both);
                    }
                    _socket.Close();
                    _socket.Dispose();
                    _socket = null;
                }
                OnThrowException(new Exception("연결을 종료합니다. [Dispose]"));
                OnConnected(false);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
            finally
            {
                _socket = null;
            }
        }
        private void Receive()
        {
            try
            {
                var so = new StateObject();
                so.WorkSocket = _socket;
                _socket?.BeginReceive(so.Buffer, 0, StateObject.BufferSize, SocketFlags.None, new AsyncCallback(ReceiveCallback), so);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(false);
                ListenTimer_Start();
            }
        }
        private void ReceiveCallback(IAsyncResult ar)
        {
            try
            {
                var state = ar.AsyncState as StateObject;
                var handler = state.WorkSocket;
                var rcvCnt = state.WorkSocket.EndReceive(ar);

                // Link Test
                var part1 = handler.Poll(1000, SelectMode.SelectRead);
                var part2 = (handler.Available == 0);

                if (!(part1 && part2))
                {
                    if (rcvCnt > 0)
                    {
                        var message = EncodingType.GetString(state.Buffer, 0, rcvCnt);
                        state.Sb.Append(message);
                    }

                    string content = state.Sb.ToString();
                    if (!string.IsNullOrEmpty(content) && content.Contains(STX) && content.Contains(ETX))
                    {
                        var substrList = SplitString(ref content, STX, ETX);
                        if (substrList?.Count > 0)
                        {
                            for (int i = 0; i < substrList?.Count; i++)
                            {
                                if (!string.IsNullOrEmpty(substrList[i]))
                                {
                                    OnMessageReceived(substrList[i]);
                                }
                            }
                            state.Sb.Clear();
                            state.Sb.Append(content);
                        }
                        else
                        {
                            state.Sb.Clear();
                            OnMessageReceived(content);
                        }
                    }
                    Array.Clear(state.Buffer, 0, StateObject.BufferSize);
                    handler?.BeginReceive(state.Buffer, 0, StateObject.BufferSize, SocketFlags.None, new AsyncCallback(ReceiveCallback), state);
                }
                else
                {
                    OnThrowException(new Exception("상대편에서 연결을 종료했습니다."));
                    OnConnected(false);
                    ListenTimer_Start();
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(false);
                ListenTimer_Start();
            }
        }
        private List<string> SplitString(ref string src, string stx, string etx)
        {
            try
            {
                if (stx == null)
                    return null;
                if (etx == null)
                    return null;
                if (string.IsNullOrEmpty(src))
                    return null;

                var list = new List<string>();

                while (src.Length > 0)
                {
                    var sti = src.IndexOf(stx);
                    var eti = src.IndexOf(etx);
                    var stiLast = sti + stx.Length;
                    var etiLast = eti + etx.Length;

                    if (sti > -1 && eti > -1 && sti < eti)
                    {
                        var substr = src.Substring(stiLast, eti - stiLast);
                        list.Add(substr);

                        src = src.Remove(0, etiLast);
                    }
                    else break;
                }

                return list;
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                return null;
            }
        }
    }
}
