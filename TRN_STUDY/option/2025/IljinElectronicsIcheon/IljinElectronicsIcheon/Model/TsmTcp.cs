using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Model
{
    // 260129 jdh

    /// <summary>
    /// <para>TcpServer + TcpClient 통합</para>
    /// <para>타임아웃, 메세지 송수신</para>
    /// </summary>
    public class TsmTcp : IDisposable
    {
        /// <summary>
        /// Server Listen 상태 변경시 이벤트 발생
        /// </summary>
        public event EventHandler StartStateChanged;
        /// <summary>
        /// Server Connect 상태 변경시 이벤트 발생
        /// </summary>
        public event EventHandler ConnectStateChanged;
        /// <summary>
        /// 로그 발생시 이벤트 발생
        /// </summary>
        public event EventHandler<string> LogOccurred;
        /// <summary>
        /// 알람 발생시 이벤트 발생
        /// </summary>
        public event EventHandler<TsmTcpAlarm> AlarmOccurred;
        /// <summary>
        /// Data Received시 이벤트 발생
        /// </summary>
        public event EventHandler<byte[]> DataReceived;


        /// <summary>
        /// 서버 객체
        /// </summary>
        private readonly TsmServer _server;
        /// <summary>
        /// 클라이언트 객체
        /// </summary>
        private readonly TsmClient _client;

        /// <summary>
        /// Passive Mode: Server 연결, Active Mode: Client 연결
        /// </summary>
        public bool IsPassiveMode { get; set; } = true;
        /// <summary>
        /// 서버 또는 클라이언트의 Start 여부
        /// </summary>
        public bool IsStarted => IsPassiveMode ? _server.IsStarted : _client.IsStarted;
        /// <summary>
        /// 서버 또는 클라이언트의 Connect 여부
        /// </summary>
        public bool IsConnected => IsPassiveMode ? _server.IsConnected : _client.IsConnected;
        /// <summary>
        /// 연결에 사용할 IP 주소
        /// </summary>
        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        /// <summary>
        /// 연결에 사용할 Port 주소
        /// </summary>
        public int Port { get; set; } = 5000;
        /// <summary>
        /// 클라이언트 연결에 사용할 연결 재시도 간격 (s)
        /// </summary>
        public int ReconnectInterval { get; set; } = 1;
        /// <summary>
        /// 응답이 없을경우 타임아웃 발생(ms), 재송신 횟수를 넘으면 알람 발생
        /// </summary>
        public int Timeout { get; set; } = 100;
        /// <summary>
        /// Timeout이 발생하면 재송신을 몇번할지 설정
        /// </summary>
        public int ResendCount { get; set; } = 2;
        /// <summary>
        /// 응답 체크 객체
        /// </summary>
        private TaskCompletionSource<byte[]> _responseTcs;
        /// <summary>
        /// Lock Object
        /// </summary>
        private readonly object _sendLock = new object();


        /// <summary>
        /// 생성자
        /// </summary>
        public TsmTcp()
        {
            // Server
            _server = new TsmServer();
            _server.StartStateChanged += OnStartStateChanged;
            _server.ConnectStateChanged += OnConnectStateChanged;
            _server.LogOccurred += OnLogOccurred;
            _server.AlarmOccurred += OnAlarmOccurred;
            _server.DataReceived += OnDataReceived;

            // Client
            _client = new TsmClient();
            _client.StartStateChanged += OnStartStateChanged;
            _client.ConnectStateChanged += OnConnectStateChanged;
            _client.LogOccurred += OnLogOccurred;
            _client.AlarmOccurred += OnAlarmOccurred;
            _client.DataReceived += OnDataReceived;
        }
        /// <summary>
        /// Dispose
        /// </summary>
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


        /// <summary>
        /// Start 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnStartStateChanged(object sender, EventArgs e)
        {
            StartStateChanged?.Invoke(this, e);
        }
        /// <summary>
        /// Connect 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnConnectStateChanged(object sender, EventArgs e)
        {
            ConnectStateChanged?.Invoke(this, e);
        }
        /// <summary>
        /// Log 발생 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnLogOccurred(object sender, string e)
        {
            LogOccurred?.Invoke(this, e);
        }
        /// <summary>
        /// 알람 발생 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnAlarmOccurred(object sender, TsmTcpAlarm e)
        {
            AlarmOccurred?.Invoke(this, e);
        }
        /// <summary>
        /// Data Received 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDataReceived(object sender, byte[] e)
        {
            _responseTcs?.TrySetResult(e);
            DataReceived?.Invoke(this, e);
        }

        /// <summary>
        /// Start
        /// </summary>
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
        /// <summary>
        /// 메세지 Send
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public async Task Send(string msg)
        {
            await Send(Encoding.UTF8.GetBytes(msg));
        }
        public async Task<byte[]> Send(byte[] data)
        {
            for (int i = 0; i <= ResendCount; i++)
            {
                lock (_sendLock)
                {
                    _responseTcs = new TaskCompletionSource<byte[]>();
                }

                if (IsPassiveMode) { await _server.Send(data); }
                else { await _client.Send(data); }

                var completedTask = await Task.WhenAny(
                    _responseTcs.Task,
                    Task.Delay(Timeout)
                );

                if (completedTask == _responseTcs.Task)
                {
                    // 응답 수신 성공
                    return await _responseTcs.Task;
                }

                // Timeout 발생
                LogOccurred?.Invoke(this, $"Retry ({i + 1})");

                if (i == ResendCount)
                {
                    AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpTimeoutError, "Tcp Timeout Error"));
                }
            }

            return null;
        }
    }



    /// <summary>
    /// <para>TcpServer</para>
    /// <para>연결/연결해제 및 데이터 송수신</para>
    /// </summary>
    public class TsmServer
    {
        /// <summary>
        /// Server Listen 상태 변경시 이벤트 발생
        /// </summary>
        public event EventHandler StartStateChanged;
        /// <summary>
        /// Server Connect 상태 변경시 이벤트 발생
        /// </summary>
        public event EventHandler ConnectStateChanged;
        /// <summary>
        /// 로그 발생시 이벤트 발생
        /// </summary>
        public event EventHandler<string> LogOccurred;
        /// <summary>
        /// 알람 발생시 이벤트 발생
        /// </summary>
        public event EventHandler<TsmTcpAlarm> AlarmOccurred;
        /// <summary>
        /// Data Received시 이벤트 발생
        /// </summary>
        public event EventHandler<byte[]> DataReceived;



        /// <summary>
        /// 클라이언트 연결 대기중 여부
        /// </summary>
        public bool IsStarted { get; set; } = false;
        /// <summary>
        /// 클라이언트 연결 성공 여부
        /// </summary>
        public bool IsConnected { get; set; } = false;
        /// <summary>
        /// 서버 IP
        /// </summary>
        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        /// <summary>
        /// 서버 Port
        /// </summary>
        public int Port { get; set; } = 5000;
        /// <summary>
        /// 연결에 사용되는 클라이언트 객체 (1:1 연결)
        /// </summary>
        private TcpClient _client;
        /// <summary>
        /// 서버 객체
        /// </summary>
        private TcpListener _server;
        /// <summary>
        /// 종료 토큰
        /// </summary>
        private CancellationTokenSource _cts;
        /// <summary>
        /// Lock Object
        /// </summary>
        private readonly object _clientLock = new object();



        /// <summary>
        /// 생성자
        /// </summary>
        public TsmServer() { }



        /// <summary>
        /// TcpListener Start
        /// </summary>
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
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpServerStartError, $"TCP Server Start Error: {ex.Message}"));
                Stop();
            }
        }
        /// <summary>
        /// 클라이언트 연결 대기
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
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
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpServerConnectError, $"TCP Server Connect Error: {ex.Message}"));
            }
        }
        /// <summary>
        /// TcpListener Stop
        /// </summary>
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
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpServerStopError, $"TCP Server Stop Error: {ex.Message}"));
            }
        }
        /// <summary>
        /// 메세지 Send
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task Send(byte[] data)
        {
            TcpClient client;

            lock (_clientLock) { client = _client; }

            if (client == null || !client.Connected) { return; }

            try { await client.GetStream().WriteAsync(data, 0, data.Length); }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpServerSendError, $"TCP Server Send Error: {ex.Message}"));
            }
        }
        /// <summary>
        /// 메세지 Receive
        /// </summary>
        /// <param name="client"></param>
        /// <param name="token"></param>
        /// <returns></returns>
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
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpServerReceivedError, $"TCP Server Data Received Error: {ex.Message}"));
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



    /// <summary>
    /// <para>TcpClient</para>
    /// <para>연결/연결해제 및 데이터 송수신</para>
    /// </summary>
    public class TsmClient
    {
        /// <summary>
        /// Server Listen 상태 변경시 이벤트 발생
        /// </summary>
        public event EventHandler StartStateChanged;
        /// <summary>
        /// Server Connect 상태 변경시 이벤트 발생
        /// </summary>
        public event EventHandler ConnectStateChanged;
        /// <summary>
        /// 로그 발생시 이벤트 발생
        /// </summary>
        public event EventHandler<string> LogOccurred;
        /// <summary>
        /// 알람 발생시 이벤트 발생
        /// </summary>
        public event EventHandler<TsmTcpAlarm> AlarmOccurred;
        /// <summary>
        /// Data Received시 이벤트 발생
        /// </summary>
        public event EventHandler<byte[]> DataReceived;



        /// <summary>
        /// 클라이언트 IP
        /// </summary>
        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        /// <summary>
        /// 클라이언트 Port
        /// </summary>
        public int Port { get; set; } = 5000;
        /// <summary>
        /// 서버 연결에 실패하였을 경우 Interval(s) 이후 연결 재시도
        /// </summary>
        public int ReconnectInterval { get; set; } = 1;
        /// <summary>
        /// 클라이언트 객체
        /// </summary>
        private TcpClient _client;
        /// <summary>
        /// 서버와 통신에 사용되는 객체
        /// </summary>
        private NetworkStream _stream;
        /// <summary>
        /// 종료 토큰
        /// </summary>
        private CancellationTokenSource _cts;
        /// <summary>
        /// 서버에 연결 시도중 여부
        /// </summary>
        public bool IsStarted { get; set; } = false;
        /// <summary>
        /// 서버에 연결 성공 여부
        /// </summary>
        public bool IsConnected { get; set; } = false;



        /// <summary>
        /// 생성자
        /// </summary>
        public TsmClient() { }



        /// <summary>
        /// 서버에 연결 시도 시작
        /// </summary>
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
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpClientStartError, $"TCP Client Start Error: {ex.Message}"));
            }
        }

        /// <summary>
        /// 서버에 주기적으로 연결 시도
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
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
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpClientConnectError, $"TCP Client Connect Error: {ex.Message}"));
                }
                finally
                {
                    Disconnect();
                }

                // Interval 이후 재시도
                await Task.Delay(ReconnectInterval * 1000, token).ConfigureAwait(false);
            }
        }
        /// <summary>
        /// 서버에 연결 시도 종료
        /// </summary>
        public void Stop()
        {
            try
            {
                if (!IsStarted) return;

                _cts?.Cancel();
                Disconnect();

                IsStarted = false;
                StartStateChanged?.Invoke(this, EventArgs.Empty);

                LogOccurred?.Invoke(this, $"Active Mode Stop.");
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpClientStopError, $"TCP Client Stop Error: {ex.Message}"));
            }
        }
        /// <summary>
        /// 서버와 연결 해제
        /// </summary>
        private void Disconnect()
        {
            try
            {
                if (!IsConnected) { return; }

                IsConnected = false;
                ConnectStateChanged?.Invoke(this, EventArgs.Empty);

                try { _stream?.Close(); } catch { }
                try { _client?.Close(); } catch { }

                _stream = null;
                _client = null;

                LogOccurred?.Invoke(this, "TCP Client Disconnected.");
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpClientDisconnectError, $"TCP Client Disconnect Error: {ex.Message}"));
            }
        }
        /// <summary>
        /// 메세지 Send
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task Send(byte[] data)
        {
            if (!IsConnected || _stream == null) { return; }

            try
            {
                await _stream.WriteAsync(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpClientSendError, $"TCP Client Send Error: {ex.Message}"));
            }
        }
        /// <summary>
        /// 메세지 Receive
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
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
                AlarmOccurred?.Invoke(this, new TsmTcpAlarm(TsmTcpAlarmInfo.TcpServerReceivedError, $"TCP Client Receive Error: {ex.Message}"));
            }
        }
    }



    /// <summary>
    /// Tcp 알람 종류
    /// </summary>
    public enum TsmTcpAlarmInfo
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
        TcpTimeoutError
    }



    /// <summary>
    /// Tcp 알람 객체
    /// </summary>
    public class TsmTcpAlarm
    {
        /// <summary>
        /// 발생한 알람 종류
        /// </summary>
        public TsmTcpAlarmInfo AlarmInfo { get; set; } = TsmTcpAlarmInfo.None;
        /// <summary>
        /// 알람 메세지
        /// </summary>
        public string Message { get; set; } = "";

        /// <summary>
        /// 생성자
        /// </summary>
        /// <param name="alarmInfo"></param>
        /// <param name="message"></param>
        public TsmTcpAlarm(TsmTcpAlarmInfo alarmInfo, string message)
        {
            AlarmInfo = alarmInfo;
            Message = message;
        }
    }
}
