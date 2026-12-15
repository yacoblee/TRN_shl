using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using TsmReference;

namespace TsmTCP.RSMS
{
    public class ActiveSocket_1vsMany : IDisposable
    {
        private bool _disposed = false;
        private System.Timers.Timer _connectTimer;
        private bool _connected;
        private Socket _socket;
        private string _ip;
        private int _port;
        private CancellationTokenSource _receiveCancelToken;

        public event TEvent<bool> Connected;
        public event TEvent<string> MessageReceived;

        public string IP { get => _ip; set => _ip = value; }
        public int PORT { get => _port; set => _port = value; }

        public ActiveSocket_1vsMany()
        {
            _ip = "127.0.0.1";
            _port = 9090;
            _disposed = false;
            _connected = false;
        }
        public void Initialize()
        {
            DisposeConnectTimer();
            InitializeConnectTimer();
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        public async void Send(string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message))
                    return;
                var buffer = Encoding.ASCII.GetBytes(message);
                await Task.Factory.FromAsync(_socket.BeginSend(buffer, 0, buffer.Length, SocketFlags.None, null, _socket), _socket.EndSend);
            }
            catch (Exception)
            {
                Connected?.Invoke(null, false);
                DisposeConnectTimer();
                InitializeConnectTimer();
            }
        }

        protected void Dispose(bool disposing)
        {
            if (_disposed)
                return;
            if (disposing)
            {
                TEVENT.Unsubscribe(ref Connected);
                TEVENT.Unsubscribe(ref MessageReceived);

                _receiveCancelToken?.Cancel();
                DisposeConnectTimer();
                DisposeSocket();
            }
            _disposed = true;
        }

        private void InitializeConnectTimer()
        {
            try
            {
                if (_connectTimer == null)
                {
                    _connectTimer = new System.Timers.Timer(1000);
                    _connectTimer.AutoReset = false;
                    _connectTimer.Elapsed += _connectTimer_Elapsed;
                    _connectTimer.Start();
                }
            }
            catch (Exception)
            {
                DisposeConnectTimer();
                InitializeConnectTimer();
            }
        }
        private void DisposeConnectTimer()
        {
            try
            {
                if (_connectTimer != null)
                {
                    _connectTimer.Stop();
                    _connectTimer.Elapsed -= _connectTimer_Elapsed;
                    _connectTimer.Dispose();
                }
            }
            catch (Exception) { }
            finally { _connectTimer = null; }
        }
        private void _connectTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            DisposeSocket();
            InitializeSocket();
        }
        private void InitializeSocket()
        {
            try
            {
                if (string.IsNullOrEmpty(_ip) || _port <= 0)
                    return;

                if (_socket == null)
                {
                    var ipep = new IPEndPoint(IPAddress.Parse(_ip), _port);
                    _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    _socket.BeginConnect(ipep, new AsyncCallback(BeginConnect_AsyncCallback), _socket);
                }
            }
            catch (Exception)
            {
                OnConnected(false);
                DisposeConnectTimer();
                InitializeConnectTimer();
            }
        }
        private void DisposeSocket()
        {
            try
            {
                if (_socket != null)
                {
                    _socket.Close();
                    _socket.Dispose();
                }
            }
            catch (Exception) { }
            finally { _socket = null; }
        }
        private void BeginConnect_AsyncCallback(IAsyncResult s)
        {
            try
            {
                _socket = (Socket)s.AsyncState;
                _socket.EndConnect(s);

                Receive();

                OnConnected(true);
            }
            catch (Exception)
            {
                OnConnected(false);
                DisposeConnectTimer();
                InitializeConnectTimer();
            }
        }
        private async void Receive()
        {
            try
            {
                _receiveCancelToken = new CancellationTokenSource();
                var messageStack = new StringBuilder();
                while (!_receiveCancelToken.IsCancellationRequested)
                {
                    var buffer = new byte[1024];
                    var rcvCnt = await Task.Factory.FromAsync(_socket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, null, _socket), _socket.EndReceive);
                    // Link Test
                    var part1 = _socket.Poll(1000, SelectMode.SelectRead);
                    var part2 = _socket.Available == 0;
                    var disconnected = part1 && part2;
                    if( disconnected )
                    {
                        _receiveCancelToken?.Cancel();
                        OnConnected( false );
                        DisposeConnectTimer();
                        InitializeConnectTimer();
                        return;
                    }

                    if (rcvCnt > 0)
                    {
                        var message = Encoding.ASCII.GetString(buffer, 0, rcvCnt);
                        messageStack.Append(message);
                    }
                    if (rcvCnt < 1024 || (rcvCnt == 1024 && messageStack.ToString().EndsWith("}")))
                    {
                        if (messageStack.Length > 0)
                        {
                            MessageReceived?.Invoke(null, messageStack.ToString());
                            messageStack.Clear();
                        }
                    }
                }
            }
            catch (Exception)
            {
                _receiveCancelToken?.Cancel();
                OnConnected(false);
                DisposeConnectTimer();
                InitializeConnectTimer();
            }
        }

        private void OnConnected(bool connected)
        {
            if (_connected != connected)
            {
                _connected = connected;
                Connected?.Invoke(null, connected);
            }
        }
    }
}
