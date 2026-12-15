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
    public class ActiveSocket_1vs1
    {
        private object _connectTimerLocker = new object();
        private System.Timers.Timer _connectTimer;
        private Socket _socket;
        private string _ip;
        private int _port;

        public bool IsConnected { get; private set; }

        private class StateObject
        {
            public const int BufferSize = 1024;

            public byte[] Buffer = new byte[BufferSize];

            public Socket WorkSocket;

            public StringBuilder Sb = new StringBuilder();
        }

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
                Connected?.Invoke(this, connected);
            }
        }

        private void OnMessageReceived(string message)
        {
            MessageReceived?.BeginInvoke(this, message, new AsyncCallback(MessageReceivedCallback), null);
        }
        private void MessageReceivedCallback(IAsyncResult ar)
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

        protected virtual void OnMessageSent(string message)
        {
            MessageSent?.BeginInvoke(this, message, new AsyncCallback(MessageSentCallback), null);
        }
        private void MessageSentCallback(IAsyncResult ar)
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
        #endregion

        public Encoding EncodingType { get; set; } = Encoding.Default;
        public string IP { get => _ip; set => _ip = value; }
        public int PORT { get => _port; set => _port = value; }
        public string STX { get; set; } = "\x02";// ((char)0x02).ToString();
        public string ETX { get; set; } = "\x03";// ((char)0x03).ToString();

        public ActiveSocket_1vs1(string ip = "127.0.0.1", int port = 9090)
        {
            EncodingType = Encoding.Default;
            _ip = ip;
            _port = port;
            IsConnected = false;

            InitializeConnectTimer();
        }
        public ActiveSocket_1vs1(string ip = "127.0.0.1", int port = 9090, string stx = "\x02", string etx = "\x03")
        {
            EncodingType = Encoding.Default;
            _ip = ip;
            _port = port;
            IsConnected = false;
            STX = stx;
            ETX = etx;

            InitializeConnectTimer();
        }
        public ActiveSocket_1vs1(Encoding encoding, string ip = "127.0.0.1", int port = 9090)
        {
            EncodingType = encoding;
            _ip = ip;
            _port = port;

            IsConnected = false;

            InitializeConnectTimer();
        }
        public ActiveSocket_1vs1()
        {
            IsConnected = false;

            InitializeConnectTimer();
        }

        public void Dispose()
        {
            try
            {
                lock (_connectTimerLocker)
                {
                    _connectTimer?.Stop();
                }

                DisposeClientSocket();

                OnConnected(false);

                DisposeConnectTimer();
                DisposeClientSocket();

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
            OnConnected(false);
            lock (_connectTimerLocker)
            {
                _connectTimer?.Start();
            }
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
                //OnConnected(false);
                //ConnectTimer_Start();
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

        public async void Send(byte[] data)
        {
            try
            {
                if (!(_socket?.Connected ?? false))
                    return;

                if (data == null || data.Length < 1)
                    return;

                await Task.Factory.FromAsync(_socket.BeginSend(data, 0, data.Length, SocketFlags.None, null, _socket), _socket.EndSend);
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(false);
                lock (_connectTimerLocker)
                {
                    _connectTimer?.Start();
                }
            }
        }



        private void InitializeConnectTimer()
        {
            try
            {
                if (_connectTimer == null)
                {
                    lock (_connectTimerLocker)
                    {
                        _connectTimer = new System.Timers.Timer();
                        _connectTimer.Interval = 3000;
                        _connectTimer.AutoReset = false;
                        _connectTimer.Elapsed += ConnectTimer_Elapsed;
                    }
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }
        private void DisposeConnectTimer()
        {
            try
            {
                if (_connectTimer != null)
                {
                    lock (_connectTimerLocker)
                    {
                        _connectTimer.Stop();
                        _connectTimer.Elapsed -= ConnectTimer_Elapsed;
                        _connectTimer.Dispose();
                        _connectTimer = null;
                    }
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }
        private void ConnectTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                DisposeClientSocket();

                InitializeClientSocket();
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }


        private void InitializeClientSocket()
        {
            try
            {
                if (string.IsNullOrEmpty(_ip))
                    return;
                if (_port <= 0)
                    return;

                if (_socket == null)
                {
                    var ipep = new IPEndPoint(IPAddress.Parse(_ip), _port);

                    // (1) 소켓 생성
                    _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                    // (2) 비동시 접속 시작
                    _socket.BeginConnect(ipep, new AsyncCallback(BeginConnect_AsyncCallback), _socket);
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(false);
                lock (_connectTimerLocker) _connectTimer?.Start();
            }
        }
        private void DisposeClientSocket()
        {
            try
            {
                if (_socket != null)
                {
                    _socket.Close();
                    _socket.Dispose();
                    _socket = null;
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
            }
        }
        private void BeginConnect_AsyncCallback(IAsyncResult s)
        {
            try
            {
                _socket = (Socket)s.AsyncState;
                _socket.EndConnect(s);

                OnConnected(true);
                Receive();
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(false);
                lock (_connectTimerLocker) _connectTimer?.Start();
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
                lock (_connectTimerLocker) _connectTimer?.Start();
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
                    OnConnected(false);
                    lock (_connectTimerLocker) _connectTimer?.Start();
                }
            }
            catch (Exception ex)
            {
                OnThrowException(ex);
                OnConnected(false);
                lock (_connectTimerLocker)
                    _connectTimer?.Start();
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
