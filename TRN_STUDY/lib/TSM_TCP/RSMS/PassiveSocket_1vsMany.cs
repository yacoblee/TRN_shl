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
    public class PassiveSocket_1vsMany : IDisposable
    {
        private bool _disposed = false;
        private bool _connected = false;
        private CancellationTokenSource _receiveCancelToken;
        private Socket _listenSocket;
        private Socket _socket;
        private int _port;
        private System.Timers.Timer _listenTimer;

        public event TEvent<bool> Connected;
        public event TEvent<string> MessageReceived;

        public int PORT { get => _port; set => _port = value; }

        public PassiveSocket_1vsMany()
        {
            _port = 9090;
            _disposed = false;
            _connected = false;
        }
        public void Initialize()
        {
            DisposeListenTimer();
            InitializeListenTimer();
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
                DisposeListenTimer();
                InitializeListenTimer();
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;
            if (disposing)
            {
                TEVENT.Unsubscribe(ref Connected);
                TEVENT.Unsubscribe(ref MessageReceived);

                DisposeListenTimer();
                DisposeListenSocket();
                DisposeSocket();
            }
            _disposed = true;
        }

        private void InitializeListenTimer()
        {
            try
            {
                if (_listenTimer == null)
                {
                    _listenTimer = new System.Timers.Timer(1000);
                    _listenTimer.AutoReset = false;
                    _listenTimer.Elapsed += ListenTimer_Elapsed;
                    _listenTimer.Start();
                }
            }
            catch (Exception)
            {
                DisposeListenTimer();
                InitializeListenTimer();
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
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                _listenTimer = null;
            }
        }
        private void ListenTimer_Elapsed(object s, EventArgs ea)
        {
            DisposeSocket();
            DisposeListenSocket();
            InitializeListenSocket();
        }

        private void InitializeListenSocket()
        {
            try
            {
                if (_listenSocket == null)
                {
                    _listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
                    _listenSocket.Bind(new IPEndPoint(IPAddress.Any, _port));
                    _listenSocket.Listen(100);
                    _listenSocket.BeginAccept(new AsyncCallback(BeginAccept_AsyncCallback), _listenSocket);
                }
            }
            catch (Exception)
            {
                DisposeListenTimer();
                InitializeListenTimer();
            }
        }
        private void DisposeListenSocket()
        {
            try
            {
                if (_listenSocket != null)
                {
                    _listenSocket.Close();
                    _listenSocket.Dispose();
                }
            }
            catch (Exception)
            {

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
                _socket = _listenSocket.EndAccept(s);

                Receive();

                OnConnected(true);
            }
            catch (Exception)
            {
                OnConnected(false);
                DisposeListenTimer();
                InitializeListenTimer();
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
            catch (Exception)
            {

            }
            finally
            {
                _socket = null;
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
                        DisposeListenTimer();
                        InitializeListenTimer();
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
                DisposeListenTimer();
                InitializeListenTimer();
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
