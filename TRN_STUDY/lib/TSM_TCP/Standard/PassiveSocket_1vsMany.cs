using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace TsmTCP.Standard
{
    public class PassiveSocket_1vsMany
    {
        private bool IsConnected = false;
        //private CancellationTokenSource _receiveCancelToken;
        private Socket _listenSocket;
        private Dictionary<string, Socket> _clientSockets;
        private System.Timers.Timer _listenTimer;

        #region Events
        public event TEvent<string, bool> Connected;
        public event TEvent<string, string> MessageReceived;
        public event TEvent<string, string> MessageSent;
        public event TEvent<Exception> ThrowException;

        private void OnThrowException(Exception ex)
        {
            ThrowException?.Invoke(this, ex);
        }

        private void OnConnected(string address, bool connected)
        {
            if (IsConnected != connected)
            {
                IsConnected = connected;

                if (!IsConnected)
                {
                    _clientSockets?.TryRemove(address);
                }

                Connected?.Invoke(this, address, connected);
            }
        }

        private void OnMessageReceived(string address, string msg)
        {
            MessageReceived?.BeginInvoke(this, address, msg, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<string, string>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        private void OnMessageSent(string address, string message)
        {
            MessageSent?.BeginInvoke(this, address, message, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<string, string>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        #endregion

        public Encoding EncodingType { get; set; } = Encoding.ASCII;
        public int PORT { get; set; } = 9090;
        public string STX { get; set; } = ((char)0x02).ToString();
        public string ETX { get; set; } = ((char)0x03).ToString();

        private class StateObject
        {
            public const int BufferSize = 1024;

            public byte[] Buffer = new byte[BufferSize];

            public Socket WorkSocket;

            public StringBuilder Sb = new StringBuilder();
        }

        public PassiveSocket_1vsMany()
        {
            _clientSockets = new Dictionary<string, Socket>();

            IsConnected = false;


        }

        public PassiveSocket_1vsMany(int port = 9090)
        {
            _clientSockets = new Dictionary<string, Socket>();

            PORT = port;
            IsConnected = false;

            
        }

        public PassiveSocket_1vsMany(Encoding encoding, int port = 9090)
        {
            _clientSockets = new Dictionary<string, Socket>();

            EncodingType = encoding;
            PORT = port;
            IsConnected = false;

        }

        public void Dispose()
        {
            try
            {
                DisposeListenTimer();
                DisposeListenSocket();
                DisposeClientSockets();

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

        public void Start()
        {
            InitializeListenSocket();
            InitializeListenTimer();

            _listenTimer?.Start();
        }

        public void Send(string ip, int port, string message)
        {
            var key = $"{ip}:{port}";
            try
            {
                if (string.IsNullOrEmpty(message))
                    return;
                if (_clientSockets == null)
                    return;
                if (!_clientSockets.ContainsKey(key))
                    return;

                var msg = STX + message + ETX;
                var buffer = EncodingType.GetBytes(msg);

                var so = new StateObject();
                so.WorkSocket = _clientSockets[key];
                so.Sb.Append(msg);

                _clientSockets[key]?.BeginSend(buffer, 0, buffer.Length, SocketFlags.None, new AsyncCallback(SendCallback), so);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(key, false);
                //_listenTimer?.Start();
            }
        }
        
        public void SendAll(string message)
        {
            string key = "Unknown";
            try
            {
                if (string.IsNullOrEmpty(message))
                    return;

                for (int i = 0; i < _clientSockets?.Count; i++)
                {
                    var msg = STX + message + ETX;
                    var buffer = EncodingType.GetBytes(msg);

                    key = _clientSockets.ElementAt(i).Key;
                    var socket = _clientSockets.ElementAt(i).Value;
                    
                    var so = new StateObject();
                    so.WorkSocket = socket;
                    so.Sb.Append(msg);

                    socket?.BeginSend(buffer, 0, buffer.Length, SocketFlags.None, new AsyncCallback(SendCallback), so);
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(key, false);
                //_listenTimer?.Start();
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
                var address = $"{so.WorkSocket.GetRemoteIP()}:{so.WorkSocket.GetRemotePort()}";

                OnMessageSent(address, so.Sb.ToString());
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }

        // Listen

        private void InitializeListenTimer()
        {
            try
            {
                if (_listenTimer == null)
                {
                    _listenTimer = new System.Timers.Timer();
                    _listenTimer.Elapsed += ListenTimer_Elapsed;
                    _listenTimer.Interval = 3000;
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }

        private void DisposeListenTimer()
        {
            try
            {
                if (_listenTimer != null)
                {
                    _listenTimer.Stop();
                    _listenTimer.Elapsed -= ListenTimer_Elapsed;
                    _listenTimer.Dispose();
                    _listenTimer = null;
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }

        private void ListenTimer_Elapsed(object s, EventArgs ea)
        {
            // (4) 비동기 소켓 액셉트
            _listenSocket?.BeginAccept(new AsyncCallback(BeginAccept_AsyncCallback), _listenSocket);
        }

        private void InitializeListenSocket()
        {
            try
            {
                if (_listenSocket == null)
                {
                    // (1) 소켓 객체 생성
                    _listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);

                    // (2) 포트에 바인드
                    _listenSocket.Bind(new IPEndPoint(IPAddress.Any, PORT));

                    // (3) 포트 리스닝 시작
                    _listenSocket.Listen(100);
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                //_listenTimer?.Start();
            }
        }

        private void DisposeListenSocket()
        {
            try
            {
                if (_listenSocket != null)
                {
                    if (_listenSocket.Connected)
                    {
                        _listenSocket.Shutdown(SocketShutdown.Both);
                    }
                    _listenSocket.Close();
                    _listenSocket.Dispose();
                    _listenSocket = null;
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }

        private void BeginAccept_AsyncCallback(IAsyncResult s)
        {
            var address = "";
            try
            {
                _listenSocket = (Socket)s.AsyncState;
                var clientSocket = _listenSocket.EndAccept(s);
                address = $"{clientSocket.GetRemoteIP()}:{clientSocket.GetRemotePort()}";

                // 연결되어 있던 소켓이라면 기존 삭제
                //if (_clientSockets?.ContainsKey(address) == true)
                //{
                //    //var removedSocket = _clientSockets[address];
                //    //if (removedSocket != null)
                //    //{
                //    //    if (removedSocket.Connected)
                //    //    {
                //    //        removedSocket.Shutdown(SocketShutdown.Both);
                //    //    }
                //    //    removedSocket.Close();
                //    //    removedSocket.Dispose();
                //    //    removedSocket = null;
                //    //}
                //    _clientSockets.Remove(address);
                //    OnConnected(address, false);
                //}
                // 연결된 소켓 추가.
                _clientSockets?.TrySet(address, clientSocket);
                OnConnected(address, true);

                #region Set KeepAlive
                int size = sizeof(UInt32);
                UInt32 on = 1;
                UInt32 keepAliveInterval = 10000;   // Send a packet once every 10 seconds.
                UInt32 retryInterval = 1000;        // If no response, resend every second.
                byte[] inArray = new byte[size * 3];
                Array.Copy(BitConverter.GetBytes(on), 0, inArray, 0, size);
                Array.Copy(BitConverter.GetBytes(keepAliveInterval), 0, inArray, size, size);
                Array.Copy(BitConverter.GetBytes(retryInterval), 0, inArray, size * 2, size);

                _clientSockets[address].IOControl(IOControlCode.KeepAliveValues, inArray, null);
                #endregion

                Receive(address);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(address, false);
                //_listenTimer?.Start();
            }
        }

        private void DisposeClientSockets()
        {
            try
            {
                for (int i = 0; i < _clientSockets?.Count; i++)
                {
                    var address = _clientSockets.ElementAt(i).Key;
                    var socket = _clientSockets.ElementAt(i).Value;
                    if (socket != null)
                    {
                        if (socket.Connected)
                        {
                            socket.Shutdown(SocketShutdown.Both);
                        }
                        socket.Close();
                        socket.Dispose();
                        socket = null;
                    }
                    OnConnected(address, false);
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }

        private void Receive(string address)
        {
            try
            {
                var so = new StateObject();
                so.WorkSocket = _clientSockets[address];

                if (_clientSockets?.ContainsKey(address) == true)
                {
                    _clientSockets[address]?.BeginReceive(so.Buffer, 0, StateObject.BufferSize, SocketFlags.None, new AsyncCallback(ReceiveCallback), so);
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(address, false);
                //_listenTimer?.Start();
            }
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            string address = "";
            try
            {
                var state = ar.AsyncState as StateObject;
                var handler = state.WorkSocket;
                var rcvCnt = state.WorkSocket.EndReceive(ar);
                address = $"{handler.GetRemoteIP()}:{handler.GetRemotePort()}";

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
                                    OnMessageReceived(address, substrList[i]);
                                }
                            }
                            state.Sb.Clear();
                            state.Sb.Append(content);
                        }
                        else
                        {
                            state.Sb.Clear();
                            OnMessageReceived(address, content);
                        }
                    }
                    Array.Clear(state.Buffer, 0, StateObject.BufferSize);
                    handler?.BeginReceive(state.Buffer, 0, StateObject.BufferSize, SocketFlags.None, new AsyncCallback(ReceiveCallback), state);
                }
                else
                {
                    OnConnected(address, false);
                    //_listenTimer?.Start();
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(address, false);
                //_listenTimer?.Start();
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
