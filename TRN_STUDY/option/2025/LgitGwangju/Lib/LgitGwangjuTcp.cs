using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LgitGwangju.Lib
{
    // 260130 jdh
    public class LgitGwangjuTcp : IDisposable
    {
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> LogOccurred;
        public event EventHandler<LgitGwangjuAlarm> AlarmOccurred;
        public event EventHandler<byte[]> DataReceived;

        private readonly LgitGwangjuServer _server;
        private readonly LgitGwangjuClient _client;

        public bool IsPassiveMode { get; set; } = true;
        public bool IsStarted => IsPassiveMode ? _server.IsStarted : _client.IsStarted;
        public bool IsConnected => IsPassiveMode ? _server.IsConnected : _client.IsConnected;
        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        public int Port { get; set; } = 5000;
        public int ReconnectInterval { get; set; } = 1;
        private TaskCompletionSource<byte[]> _responseTcs;


        public LgitGwangjuTcp()
        {
            // Server
            _server = new LgitGwangjuServer();
            _server.StartStateChanged += OnStartStateChanged;
            _server.ConnectStateChanged += OnConnectStateChanged;
            _server.LogOccurred += OnLogOccurred;
            _server.AlarmOccurred += OnAlarmOccurred;
            _server.DataReceived += OnDataReceived;

            // Client
            _client = new LgitGwangjuClient();
            _client.StartStateChanged += OnStartStateChanged;
            _client.ConnectStateChanged += OnConnectStateChanged;
            _client.LogOccurred += OnLogOccurred;
            _client.AlarmOccurred += OnAlarmOccurred;
            _client.DataReceived += OnDataReceived;
        }
        public void Dispose()
        {
            // Server Dispose
            if (_server != null)
            {
                _server.Stop();
                _server.StartStateChanged -= OnStartStateChanged;
                _server.ConnectStateChanged -= OnConnectStateChanged;
                _server.LogOccurred -= OnLogOccurred;
                _server.AlarmOccurred -= OnAlarmOccurred;
                _server.DataReceived -= OnDataReceived;
            }

            // Client Dispose
            if (_client != null)
            {
                _client.Stop();
                _client.StartStateChanged -= OnStartStateChanged;
                _client.ConnectStateChanged -= OnConnectStateChanged;
                _client.LogOccurred -= OnLogOccurred;
                _client.AlarmOccurred -= OnAlarmOccurred;
                _client.DataReceived -= OnDataReceived;
            }
        }

        private void OnStartStateChanged(object sender, EventArgs e)
        {
            StartStateChanged?.Invoke(this, e);
        }
        private void OnConnectStateChanged(object sender, EventArgs e)
        {
            ConnectStateChanged?.Invoke(this, e);
        }
        private void OnLogOccurred(object sender, string e)
        {
            LogOccurred?.Invoke(this, e);
        }
        private void OnAlarmOccurred(object sender, LgitGwangjuAlarm e)
        {
            AlarmOccurred?.Invoke(this, e);
        }
        private void OnDataReceived(object sender, byte[] e)
        {
            _responseTcs?.TrySetResult(e);
            DataReceived?.Invoke(this, e);
        }
        public void Start()
        {
            if (IsPassiveMode)
            {
                if (_client.IsStarted) { _client.Stop(); }

                if (!IsStarted)
                {
                    _server.Ip = Ip;
                    _server.Port = Port;
                    _server.Start();
                }
                else { _server.Stop(); }
            }
            else
            {
                if (_server.IsStarted) { _server.Stop(); }

                if (!IsStarted)
                {
                    _client.Ip = Ip;
                    _client.Port = Port;
                    _client.ReconnectInterval = ReconnectInterval;
                    _client.Start();
                }
                else { _client.Stop(); }
            }
        }
        public void Send(string msg)
        {
            Send(Encoding.UTF8.GetBytes(msg));
        }
        public void Send(byte[] data)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    if (IsPassiveMode) { await _server.Send(data); }
                    else { await _client.Send(data); }
                }
                catch (Exception ex)
                {
                    AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpClientSendError, ex.Message));
                }
            });
        }
    }


    public class LgitGwangjuServer
    {
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> LogOccurred;
        public event EventHandler<LgitGwangjuAlarm> AlarmOccurred;
        public event EventHandler<byte[]> DataReceived;



        public bool IsStarted { get; set; } = false;
        public bool IsConnected { get; set; } = false;
        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        public int Port { get; set; } = 5000;
        private TcpClient _client;
        private TcpListener _server;
        private CancellationTokenSource _cts;
        private readonly object _clientLock = new object();



        public LgitGwangjuServer() { }



        public void Start()
        {
            if (IsStarted) { return; }

            try
            {
                _cts = new CancellationTokenSource();
                _server = new TcpListener(Ip, Port);
                _server.Start();

                IsStarted = true;
                StartStateChanged?.Invoke(this, EventArgs.Empty);
                LogOccurred?.Invoke(this, $"Passive Mode Start.");

                _ = Task.Run(() => Connect(_cts.Token));
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpServerStartError, $"TCP Server Start Error: {ex.Message}"));
                Stop();
            }
        }
        private async Task Connect(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var client = await _server.AcceptTcpClientAsync().ConfigureAwait(false);

                    lock (_clientLock)
                    {
                        if (_client != null)
                        {
                            client.Close();
                            continue;
                        }

                        _client = client;
                    }
                    IsConnected = true;
                    ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                    LogOccurred?.Invoke(this, "TCP Server Connected.");

                    _ = Task.Run(() => TcpDataReceived(client, token), token);
                }
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpServerConnectError, $"TCP Server Connect Error: {ex.Message}"));
            }
        }
        public void Stop()
        {
            try
            {
                if (!IsStarted) { return; }

                _cts?.Cancel();

                lock (_clientLock)
                {
                    if (_client != null)
                    {
                        try { _client.Close(); } catch { }
                        _client = null;
                    }

                    IsConnected = false;
                    ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                }

                _server?.Stop();
                _server = null;
                IsStarted = false;
                StartStateChanged?.Invoke(this, EventArgs.Empty);
                LogOccurred?.Invoke(this, $"Passive Mode Stop.");
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpServerStopError, $"TCP Server Stop Error: {ex.Message}"));
            }
        }
        public async Task Send(byte[] data)
        {
            TcpClient client;

            lock (_clientLock) { client = _client; }

            if (client == null || !client.Connected) { return; }

            try { await client.GetStream().WriteAsync(data, 0, data.Length); }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpServerSendError, $"TCP Server Send Error: {ex.Message}"));
            }
        }
        private async Task TcpDataReceived(TcpClient client, CancellationToken token)
        {
            try
            {
                using (client)
                {
                    using (NetworkStream ns = client.GetStream())
                    {
                        byte[] buffer = new byte[1024];

                        while (!token.IsCancellationRequested)
                        {
                            int bytesRead = await ns.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false);
                            if (bytesRead == 0) { break; }

                            byte[] receivedData = new byte[bytesRead];
                            Array.Copy(buffer, receivedData, bytesRead);
                            DataReceived?.Invoke(this, receivedData);
                        }
                    }
                }
            }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpServerReceivedError, $"TCP Server Data Received Error: {ex.Message}"));
            }
            finally
            {
                lock (_clientLock)
                {
                    if (_client == client) { _client = null; }

                    if (IsConnected)
                    {
                        // 클라이언트 연결 종료
                        IsConnected = false;
                        ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                        LogOccurred?.Invoke(this, "TCP Server Disconnected.");
                    }
                }
            }
        }
    }


    public class LgitGwangjuClient
    {
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> LogOccurred;
        public event EventHandler<LgitGwangjuAlarm> AlarmOccurred;
        public event EventHandler<byte[]> DataReceived;



        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        public int Port { get; set; } = 5000;
        public int ReconnectInterval { get; set; } = 1;
        private TcpClient _client;
        private NetworkStream _stream;
        private CancellationTokenSource _cts;
        public bool IsStarted { get; set; } = false;
        public bool IsConnected { get; set; } = false;

        public LgitGwangjuClient() { }

        public void Start()
        {
            if (IsStarted) { return; }

            try
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = new CancellationTokenSource();
                IsStarted = true;
                StartStateChanged?.Invoke(this, EventArgs.Empty);
                LogOccurred?.Invoke(this, $"Active Mode Start.");

                _ = Task.Run(() => Connect(_cts.Token));
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpClientStartError, $"TCP Client Start Error: {ex.Message}"));
            }
        }
        private async Task Connect(CancellationToken token)
        {
            while (IsStarted && !token.IsCancellationRequested)
            {
                try
                {
                    LogOccurred?.Invoke(this, "TCP Client Connecting...");

                    _client = new TcpClient();
                    await _client.ConnectAsync(Ip, Port).ConfigureAwait(false);

                    if (token.IsCancellationRequested) { break; }

                    // 연결 성공
                    _stream = _client.GetStream();
                    IsConnected = true;
                    ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                    LogOccurred?.Invoke(this, "TCP Client Connected.");

                    await TcpDataReceived(token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) { }
                catch (SocketException) { }
                catch (Exception ex)
                {
                    AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpClientConnectError, $"TCP Client Connect Error: {ex.Message}"));
                }
                finally
                {
                    Disconnect();
                }

                // Interval 이후 재시도
                await Task.Delay(ReconnectInterval * 1000, token).ConfigureAwait(false);
            }
        }

        public void Stop()
        {
            try
            {
                if (!IsStarted) return;

                try { _cts?.Cancel(); } catch { }

                Disconnect();

                IsStarted = false;
                StartStateChanged?.Invoke(this, EventArgs.Empty);

                LogOccurred?.Invoke(this, $"Active Mode Stop.");
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpClientStopError, $"TCP Client Stop Error: {ex.Message}"));
            }
        }
        private void Disconnect()
        {
            try
            {
                if (!IsConnected) { return; }

                IsConnected = false;
                ConnectStateChanged?.Invoke(this, EventArgs.Empty);

                try { _client?.Close(); } catch { }
                try { _stream?.Close(); } catch { }

                _stream = null;
                _client = null;

                LogOccurred?.Invoke(this, "TCP Client Disconnected.");
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpClientDisconnectError, $"TCP Client Disconnect Error: {ex.Message}"));
            }
        }
        public async Task Send(byte[] data)
        {
            if (!IsConnected || _stream == null) { return; }

            try
            {
                await _stream.WriteAsync(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpClientSendError, $"TCP Client Send Error: {ex.Message}"));
            }
        }
        private async Task TcpDataReceived(CancellationToken token)
        {
            try
            {
                byte[] buffer = new byte[1024];

                while (!token.IsCancellationRequested)
                {
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (bytesRead == 0) break;

                    byte[] receivedData = new byte[bytesRead];
                    Array.Copy(buffer, receivedData, bytesRead);
                    DataReceived?.Invoke(this, receivedData);
                }
            }
            catch (IOException) { }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpClientReceivedError, $"TCP Client Receive Error: {ex.Message}"));
            }
        }
    }

    public enum LgitGwangjuAlarmInfo
    {
        None,
        TcpServerStartError,
        TcpServerStopError,
        TcpServerConnectError,
        TcpServerSendError,
        TcpServerReceivedError,
        TcpClientStartError,
        TcpClientStopError,
        TcpClientConnectError,
        TcpClientDisconnectError,
        TcpClientSendError,
        TcpClientReceivedError,
        TcpTimeoutError,
        MesNotConnected,

        MesCommandSendError,
        MesConnectError,
        MesDisconnectError,
        MesDataSaveError,
        MesDataLoadError,
        MesActionIdCheckFail,
        MesMessageIdCheckFail,
        MesBizRuleCheckFail,
        MesGroupLotIdCheckFail,
        MesModelIdIsNg,
        MesModelIdCheckFail,
        MesSideCheckFail,
        MesIssueCodeCheckFail,
        MesRecipeIdCheckFail,
        MesRecipeFileCheckFail,
        ParsingRecipeDataFail
    }

    public class LgitMgs113
    {
        public string PpBodyCount { get; set; }
        public string PpBody { get; set; }
        public bool IsRecipeOpen { get; set; }

        public LgitMgs113(string ppBodyCount, string ppBody, bool isRecipeOpen)
        {
            PpBodyCount = ppBodyCount;
            PpBody = ppBody;
            IsRecipeOpen = isRecipeOpen;
        }
    }

    public class LgitGwangjuAlarm
    {
        public LgitGwangjuAlarmInfo AlarmInfo { get; set; } = LgitGwangjuAlarmInfo.None;
        public string Message { get; set; } = "";

        public bool IsRecipeOpen { get; set; } = false;

        public LgitGwangjuAlarm(LgitGwangjuAlarmInfo alarmInfo, string message, bool isRecipeOpen = false)
        {
            AlarmInfo = alarmInfo;
            Message = message;
            IsRecipeOpen = isRecipeOpen;
        }
    }
}
