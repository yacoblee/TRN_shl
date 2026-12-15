using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DeokilDIA.Lib
{
    public sealed class DeokilDisconnectEventArgs : EventArgs
    {
        public bool IsGracefulEof { get; }
        public DeokilDisconnectEventArgs(bool isGracefulEof)
        {
            IsGracefulEof = isGracefulEof;
        }
    }

    public enum DeokilTcpGuardedSendOutcome
    {
        NotStarted = 0,
        Succeeded = 1,
        WriteFailedUnknown = 2
    }

    // 260130 jdh
    public class DeokilTcp : IDisposable
    {
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> LogOccurred;
        public event EventHandler<DeokilAlarm> AlarmOccurred;
        public event EventHandler<byte[]> DataReceived;

        private readonly DeokilServer _server;
        private readonly DeokilClient _client;
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
        private int _isPassiveMode = 1;
        private long _connectionEpoch;

        public bool IsPassiveMode
        {
            get { return Volatile.Read(ref _isPassiveMode) != 0; }
            set
            {
                int next = value ? 1 : 0;
                if (Interlocked.Exchange(ref _isPassiveMode, next) != next)
                {
                    Interlocked.Increment(ref _connectionEpoch);
                }
            }
        }
        public bool IsStarted => IsPassiveMode ? _server.IsStarted : _client.IsStarted;
        public bool IsConnected => IsPassiveMode ? _server.IsConnected : _client.IsConnected;
        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        public int Port { get; set; } = 5000;
        public int ReconnectInterval { get; set; } = 1;
        public long ConnectionEpoch => Interlocked.Read(ref _connectionEpoch);


        public DeokilTcp()
        {
            // Server
            _server = new DeokilServer();
            _server.StartStateChanged += OnStartStateChanged;
            _server.ConnectStateChanged += OnConnectStateChanged;
            _server.LogOccurred += OnLogOccurred;
            _server.AlarmOccurred += OnAlarmOccurred;
            _server.DataReceived += OnDataReceived;

            // Client
            _client = new DeokilClient();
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
            Interlocked.Increment(ref _connectionEpoch);
            ConnectStateChanged?.Invoke(this, e);
        }
        private void OnLogOccurred(object sender, string e)
        {
            LogOccurred?.Invoke(this, e);
        }
        private void OnAlarmOccurred(object sender, DeokilAlarm e)
        {
            AlarmOccurred?.Invoke(this, e);
        }
        private void OnDataReceived(object sender, byte[] e)
        {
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
            Send(data, null);
        }

        public void Send(byte[] data, Action<bool> completed)
        {
            _ = Task.Run(async () =>
            {
                await _sendLock.WaitAsync().ConfigureAwait(false);
                bool sent = false;
                try
                {
                    sent = IsPassiveMode
                        ? await _server.Send(data).ConfigureAwait(false)
                        : await _client.Send(data).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpClientSendError, ex.Message));
                }
                finally
                {
                    _sendLock.Release();
                    try { completed?.Invoke(sent); }
                    catch (Exception) { }
                }
            });
        }

        // 연결 세대가 바뀐 뒤 오래된 스캐너 명령이 새 TCP 세션으로 전송되는 것을 막는다.
        // 일반 MES 송신 경로는 기존 Send를 그대로 사용한다.
        public void SendGuarded(byte[] data, long expectedConnectionEpoch, Action<bool> completed)
        {
            SendGuardedDetailed(data, expectedConnectionEpoch, null, outcome =>
            {
                completed?.Invoke(outcome == DeokilTcpGuardedSendOutcome.Succeeded);
            });
        }

        public void SendGuardedDetailed(byte[] data, long expectedConnectionEpoch,
            Action writeStarted, Action<DeokilTcpGuardedSendOutcome> completed)
        {
            // 호출부가 MES queue lock을 보유한 상태에서도 transport state lock과
            // 역순환하지 않도록 실제 전송은 별도 작업에서 시작한다.
            _ = Task.Run(() => SendGuardedDetailedAsync(
                data, expectedConnectionEpoch, writeStarted, completed));
        }

        private async Task SendGuardedDetailedAsync(byte[] data, long expectedConnectionEpoch,
            Action writeStarted, Action<DeokilTcpGuardedSendOutcome> completed)
        {
            await _sendLock.WaitAsync().ConfigureAwait(false);
            DeokilTcpGuardedSendOutcome outcome = DeokilTcpGuardedSendOutcome.NotStarted;
            bool writeHasStarted = false;
            bool expectedPassiveMode = IsPassiveMode;
            Action guardedWriteStarted = () =>
            {
                if (expectedConnectionEpoch != ConnectionEpoch ||
                    expectedPassiveMode != IsPassiveMode)
                {
                    throw new OperationCanceledException("TCP session changed before write started.");
                }
                writeStarted?.Invoke();
                writeHasStarted = true;
            };
            try
            {
                if (expectedConnectionEpoch == ConnectionEpoch)
                {
                    long transportEpoch = expectedPassiveMode
                        ? _server.ConnectionEpoch
                        : _client.ConnectionEpoch;
                    outcome = expectedPassiveMode
                        ? await _server.SendGuardedDetailed(data, transportEpoch, guardedWriteStarted)
                            .ConfigureAwait(false)
                        : await _client.SendGuardedDetailed(data, transportEpoch, guardedWriteStarted)
                            .ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (!writeHasStarted)
            {
                // A request invalidated while queued has not touched the wire.
                outcome = DeokilTcpGuardedSendOutcome.NotStarted;
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpClientSendError, ex.Message));
                outcome = writeHasStarted
                    ? DeokilTcpGuardedSendOutcome.WriteFailedUnknown
                    : DeokilTcpGuardedSendOutcome.NotStarted;
            }
            finally
            {
                _sendLock.Release();
                try { completed?.Invoke(outcome); }
                catch (Exception) { }
            }
        }
    }


    public class DeokilServer
    {
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> LogOccurred;
        public event EventHandler<DeokilAlarm> AlarmOccurred;
        public event EventHandler<byte[]> DataReceived;



        public bool IsStarted { get; set; } = false;
        public bool IsConnected { get; set; } = false;
        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        public int Port { get; set; } = 5000;
        private TcpClient _client;
        private TcpListener _server;
        private CancellationTokenSource _cts;
        private readonly object _clientLock = new object();
        private long _connectionEpoch;

        public long ConnectionEpoch => Interlocked.Read(ref _connectionEpoch);



        public DeokilServer() { }



        public void Start()
        {
            CancellationTokenSource runCts = null;
            TcpListener listener = null;
            try
            {
                lock (_clientLock)
                {
                    if (IsStarted) { return; }
                    if (Ip == null) { throw new InvalidOperationException("TCP Server IP is not configured."); }

                    runCts = new CancellationTokenSource();
                    listener = new TcpListener(Ip, Port);
                    listener.Start();
                    _cts = runCts;
                    _server = listener;
                    IsStarted = true;
                    StartStateChanged?.Invoke(this, EventArgs.Empty);
                }
                LogOccurred?.Invoke(this, $"Passive Mode Start.");

                _ = Task.Run(() => Connect(listener, runCts));
            }
            catch (Exception ex)
            {
                lock (_clientLock)
                {
                    if (_server == listener) { _server = null; }
                    if (_cts == runCts) { _cts = null; }
                    IsStarted = false;
                }
                try { listener?.Stop(); } catch { }
                try { runCts?.Dispose(); } catch { }
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpServerStartError, $"TCP Server Start Error: {ex.Message}"));
            }
        }
        private async Task Connect(TcpListener listener, CancellationTokenSource runCts)
        {
            try
            {
                CancellationToken token = runCts.Token;
                while (!token.IsCancellationRequested)
                {
                    // Start에서 만든 listener를 캡처한다. Stop/재시작이 _server 필드를
                    // 교체하거나 null로 만들어도 이전 accept loop가 새 세션을 건드리지 않는다.
                    Task<TcpClient> acceptTask;
                    lock (_clientLock)
                    {
                        if (IsServerRunCancelledOrStaleLocked(listener, runCts)) { break; }
                        // Stop이 listener를 닫기 전에 BeginAccept가 시작되도록 같은 lock에서
                        // Task를 만든다. 정상 Stop 시 pending accept는 ODE로 종료된다.
                        acceptTask = listener.AcceptTcpClientAsync();
                    }
                    var client = await acceptTask.ConfigureAwait(false);

                    bool accepted = false;
                    lock (_clientLock)
                    {
                        // Stop과 Accept가 겹친 경우 닫힌 세션을 다시 Connected로
                        // 올리지 않는다. 연결 상태와 이벤트 순서도 같은 lock으로
                        // 직렬화하여 per-read 세션 경계를 보존한다.
                        if (token.IsCancellationRequested || !IsStarted ||
                            !ReferenceEquals(_server, listener) || !ReferenceEquals(_cts, runCts) ||
                            _client != null)
                        {
                            client.Close();
                            continue;
                        }

                        _client = client;
                        Interlocked.Increment(ref _connectionEpoch);
                        IsConnected = true;
                        ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                        accepted = _client == client && IsConnected;
                    }

                    if (!accepted)
                    {
                        try { client.Close(); } catch { }
                        continue;
                    }

                    LogOccurred?.Invoke(this, "TCP Server Connected.");
                    _ = Task.Run(() => TcpDataReceived(client, token), token);
                }
            }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) { }
            catch (SocketException)
            {
                lock (_clientLock)
                {
                    if (!IsServerRunCancelledOrStaleLocked(listener, runCts))
                    {
                        AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpServerConnectError,
                            "TCP Server Accept Error."));
                    }
                }
            }
            catch (Exception ex)
            {
                lock (_clientLock)
                {
                    if (!IsServerRunCancelledOrStaleLocked(listener, runCts))
                    {
                        AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpServerConnectError,
                            $"TCP Server Connect Error: {ex.Message}"));
                    }
                }
            }
            finally
            {
                try { runCts.Dispose(); } catch { }
            }
        }

        private bool IsServerRunCancelledOrStaleLocked(TcpListener listener, CancellationTokenSource runCts)
        {
            return runCts == null || runCts.IsCancellationRequested || !IsStarted ||
                !ReferenceEquals(_server, listener) || !ReferenceEquals(_cts, runCts);
        }
        public void Stop()
        {
            try
            {
                CancellationTokenSource runCts;
                TcpListener listener;
                TcpClient client;
                lock (_clientLock)
                {
                    if (!IsStarted && _server == null && _client == null) { return; }

                    runCts = _cts;
                    listener = _server;
                    client = _client;
                    _cts = null;
                    _server = null;
                    _client = null;
                    try { runCts?.Cancel(); } catch { }

                    if (IsConnected) { Interlocked.Increment(ref _connectionEpoch); }
                    IsConnected = false;
                    ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                    IsStarted = false;
                    StartStateChanged?.Invoke(this, EventArgs.Empty);
                }

                try { client?.Close(); } catch { }
                try { listener?.Stop(); } catch { }
                LogOccurred?.Invoke(this, $"Passive Mode Stop.");
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpServerStopError, $"TCP Server Stop Error: {ex.Message}"));
            }
        }
        public async Task<bool> Send(byte[] data)
        {
            TcpClient client;

            lock (_clientLock) { client = _client; }

            if (client == null || !client.Connected) { return false; }

            try
            {
                await client.GetStream().WriteAsync(data, 0, data.Length).ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpServerSendError, $"TCP Server Send Error: {ex.Message}"));
                return false;
            }
        }
        public async Task<DeokilTcpGuardedSendOutcome> SendGuardedDetailed(
            byte[] data, long expectedConnectionEpoch, Action writeStarted)
        {
            NetworkStream stream;
            lock (_clientLock)
            {
                if (!IsConnected || expectedConnectionEpoch != ConnectionEpoch ||
                    _client == null || !_client.Connected)
                {
                    return DeokilTcpGuardedSendOutcome.NotStarted;
                }

                try
                {
                    stream = _client.GetStream();
                }
                catch (Exception)
                {
                    return DeokilTcpGuardedSendOutcome.NotStarted;
                }

                // 세션/stream 검사를 마친 같은 lock 안에서 실제 WriteAsync 직전 상태를
                // 기록한다. 이 시점 전 연결 해제는 안전하게 재시도할 수 있다.
                writeStarted?.Invoke();
            }

            try
            {
                await stream.WriteAsync(data, 0, data.Length).ConfigureAwait(false);
                return DeokilTcpGuardedSendOutcome.Succeeded;
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpServerSendError,
                    $"TCP Server Send Error: {ex.Message}"));
                return DeokilTcpGuardedSendOutcome.WriteFailedUnknown;
            }
        }
        private async Task TcpDataReceived(TcpClient client, CancellationToken token)
        {
            bool gracefulEof = false;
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
                            if (bytesRead == 0)
                            {
                                gracefulEof = !token.IsCancellationRequested;
                                break;
                            }

                            byte[] receivedData = new byte[bytesRead];
                            Array.Copy(buffer, receivedData, bytesRead);
                            lock (_clientLock)
                            {
                                if (_client != client || !IsConnected) { return; }
                                // per-read EOF/새 Accept보다 현재 세션 데이터가 먼저
                                // 처리되도록 연결 상태와 같은 lock에서 전달한다.
                                DataReceived?.Invoke(this, receivedData);
                            }
                        }
                    }
                }
            }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpServerReceivedError, $"TCP Server Data Received Error: {ex.Message}"));
            }
            finally
            {
                lock (_clientLock)
                {
                    // 이전 per-read 세션의 finally가 이미 수락된 새 client 상태를
                    // 끊김으로 덮어쓰지 않도록 현재 client일 때만 상태를 내린다.
                    if (_client == client)
                    {
                        _client = null;
                        if (IsConnected)
                        {
                            Interlocked.Increment(ref _connectionEpoch);
                            IsConnected = false;
                            // 새 per-read client가 Accept되기 전에 이전 세션의
                            // Disconnect 이벤트까지 전달해 EOF flush 순서를 보장한다.
                            ConnectStateChanged?.Invoke(this, new DeokilDisconnectEventArgs(gracefulEof));
                            LogOccurred?.Invoke(this, "TCP Server Disconnected.");
                        }
                    }
                }
            }
        }
    }


    public class DeokilClient
    {
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> LogOccurred;
        public event EventHandler<DeokilAlarm> AlarmOccurred;
        public event EventHandler<byte[]> DataReceived;



        public IPAddress Ip { get; set; } = IPAddress.Parse("127.0.0.1");
        public int Port { get; set; } = 5000;
        public int ReconnectInterval { get; set; } = 1;
        private TcpClient _client;
        private NetworkStream _stream;
        private CancellationTokenSource _cts;
        private readonly object _stateLock = new object();
        private long _connectionEpoch;
        public bool IsStarted { get; set; } = false;
        public bool IsConnected { get; set; } = false;
        public long ConnectionEpoch => Interlocked.Read(ref _connectionEpoch);

        public DeokilClient() { }

        public void Start()
        {
            try
            {
                CancellationTokenSource runCts;
                lock (_stateLock)
                {
                    if (IsStarted) { return; }

                    _cts?.Cancel();
                    _cts?.Dispose();
                    _cts = new CancellationTokenSource();
                    runCts = _cts;
                    IsStarted = true;
                    StartStateChanged?.Invoke(this, EventArgs.Empty);
                }
                LogOccurred?.Invoke(this, $"Active Mode Start.");

                _ = Task.Run(() => Connect(runCts));
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpClientStartError, $"TCP Client Start Error: {ex.Message}"));
            }
        }
        private async Task Connect(CancellationTokenSource runCts)
        {
            try
            {
                CancellationToken token = runCts.Token;
                while (IsCurrentRun(runCts))
                {
                    TcpClient client = null;
                    NetworkStream stream = null;
                    try
                    {
                        LogOccurred?.Invoke(this, "TCP Client Connecting...");

                        client = new TcpClient();
                        Task connectTask;
                        lock (_stateLock)
                        {
                            if (!IsCurrentRunLocked(runCts)) { break; }
                            _client = client;
                            _stream = null;

                            // .NET Framework TcpClient는 Close와 ConnectAsync 시작 또는
                            // 완료(EndConnect)가 겹치면 NullReferenceException을 던질 수 있다.
                            // 시작 전 경합은 같은 lock에서 Task를 만들어 제거하고, 연결 중
                            // client는 Stop에서 닫지 않은 채 이 Task의 finally에서 정리한다.
                            if (Ip == null) { throw new InvalidOperationException("TCP Client IP is not configured."); }
                            connectTask = client.ConnectAsync(Ip, Port);
                        }

                        await connectTask.ConfigureAwait(false);

                        bool connected = false;
                        lock (_stateLock)
                        {
                            if (IsCurrentRunLocked(runCts) && _client == client)
                            {
                                stream = client.GetStream();
                                Interlocked.Increment(ref _connectionEpoch);
                                _stream = stream;
                                IsConnected = true;
                                ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                                connected = _client == client && _stream == stream && IsConnected;
                            }
                        }
                        if (!connected) { break; }

                        LogOccurred?.Invoke(this, "TCP Client Connected.");
                        await TcpDataReceived(runCts, client, stream).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) { }
                    catch (SocketException) { }
                    catch (Exception ex)
                    {
                        if (IsCurrentClient(runCts, client))
                        {
                            AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpClientConnectError, $"TCP Client Connect Error: {ex.Message}"));
                        }
                    }
                    finally
                    {
                        Disconnect(client);
                    }

                    if (!IsCurrentRun(runCts)) { break; }
                    try
                    {
                        // Interval 이후 재시도
                        await Task.Delay(ReconnectInterval * 1000, token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) { break; }
                }
            }
            finally
            {
                // Stop은 실행 중인 Connect/Delay가 token을 더 이상 사용하지 않을 때까지
                // CTS를 Dispose하지 않는다.
                try { runCts.Dispose(); } catch { }
            }
        }

        public void Stop()
        {
            try
            {
                CancellationTokenSource runCts;
                TcpClient client;
                NetworkStream stream;
                bool closeClientImmediately;
                lock (_stateLock)
                {
                    if (!IsStarted) { return; }

                    IsStarted = false;
                    runCts = _cts;
                    _cts = null;
                    try { runCts?.Cancel(); } catch { }

                    client = _client;
                    stream = _stream;
                    closeClientImmediately = stream != null;
                    _client = null;
                    _stream = null;
                    if (IsConnected)
                    {
                        Interlocked.Increment(ref _connectionEpoch);
                        IsConnected = false;
                        ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                    }
                    StartStateChanged?.Invoke(this, EventArgs.Empty);
                }

                try { stream?.Close(); } catch { }
                // ConnectAsync/EndConnect 진행 중 client를 Close하면 .NET Framework 내부에서
                // NullReferenceException이 발생한다. 연결 완료 후 Connect.finally가 닫는다.
                if (closeClientImmediately)
                {
                    try { client?.Close(); } catch { }
                }

                LogOccurred?.Invoke(this, $"Active Mode Stop.");
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpClientStopError, $"TCP Client Stop Error: {ex.Message}"));
            }
        }
        private void Disconnect(TcpClient expectedClient)
        {
            try
            {
                NetworkStream stream = null;
                bool disconnected = false;
                lock (_stateLock)
                {
                    if (expectedClient != null && _client == expectedClient)
                    {
                        stream = _stream;
                        _stream = null;
                        _client = null;
                        if (IsConnected)
                        {
                            Interlocked.Increment(ref _connectionEpoch);
                            IsConnected = false;
                            ConnectStateChanged?.Invoke(this, EventArgs.Empty);
                            disconnected = true;
                        }
                    }
                }

                try { stream?.Close(); } catch { }
                try { expectedClient?.Close(); } catch { }
                if (disconnected) { LogOccurred?.Invoke(this, "TCP Client Disconnected."); }
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpClientDisconnectError, $"TCP Client Disconnect Error: {ex.Message}"));
            }
        }
        public async Task<bool> Send(byte[] data)
        {
            NetworkStream stream;
            lock (_stateLock)
            {
                stream = IsConnected ? _stream : null;
            }
            if (stream == null) { return false; }

            try
            {
                // 현재 세션 stream을 고정해 재접속된 새 세션으로 오래된 명령이 넘어가지 않게 한다.
                await stream.WriteAsync(data, 0, data.Length).ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpClientSendError, $"TCP Client Send Error: {ex.Message}"));
                return false;
            }
        }
        public async Task<bool> SendGuarded(byte[] data, long expectedConnectionEpoch)
        {
            DeokilTcpGuardedSendOutcome outcome = await SendGuardedDetailed(
                data, expectedConnectionEpoch, null).ConfigureAwait(false);
            return outcome == DeokilTcpGuardedSendOutcome.Succeeded;
        }
        public async Task<DeokilTcpGuardedSendOutcome> SendGuardedDetailed(
            byte[] data, long expectedConnectionEpoch, Action writeStarted)
        {
            // stream을 먼저 캡처하고 세대를 다시 검사한다. 이후 재접속이 발생해도
            // 이 명령은 캡처한 이전 stream에만 쓰므로 새 PCB 세션으로 넘어가지 않는다.
            NetworkStream stream;
            lock (_stateLock)
            {
                stream = IsConnected && expectedConnectionEpoch == ConnectionEpoch ? _stream : null;
                if (stream == null) { return DeokilTcpGuardedSendOutcome.NotStarted; }

                // 연결 상태와 같은 lock 안에서 실제 WriteAsync 직전 상태를 기록한다.
                writeStarted?.Invoke();
            }

            try
            {
                await stream.WriteAsync(data, 0, data.Length).ConfigureAwait(false);
                return DeokilTcpGuardedSendOutcome.Succeeded;
            }
            catch (Exception)
            {
                // 호출 모델이 요청/연결 세대를 확인한 뒤 현재 요청에 대해서만 알람을 발생시킨다.
                return DeokilTcpGuardedSendOutcome.WriteFailedUnknown;
            }
        }
        private async Task TcpDataReceived(CancellationTokenSource runCts, TcpClient client, NetworkStream stream)
        {
            try
            {
                byte[] buffer = new byte[1024];
                CancellationToken token = runCts.Token;

                while (!token.IsCancellationRequested)
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false);
                    if (bytesRead == 0) break;

                    byte[] receivedData = new byte[bytesRead];
                    Array.Copy(buffer, receivedData, bytesRead);
                    lock (_stateLock)
                    {
                        if (!IsCurrentRunLocked(runCts) || _client != client || _stream != stream || !IsConnected)
                        {
                            return;
                        }
                        // Data 이벤트가 끝난 뒤에만 Stop/재접속이 상태를 바꾸도록 해
                        // 이전 세션 프레임이 새 세대로 넘어가는 것을 막는다.
                        DataReceived?.Invoke(this, receivedData);
                    }
                }
            }
            catch (IOException) { }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                if (IsCurrentClient(runCts, client))
                {
                    AlarmOccurred?.Invoke(this, new DeokilAlarm(DeokilAlarmInfo.TcpClientReceivedError, $"TCP Client Receive Error: {ex.Message}"));
                }
            }
        }

        private bool IsCurrentRun(CancellationTokenSource runCts)
        {
            lock (_stateLock) { return IsCurrentRunLocked(runCts); }
        }

        private bool IsCurrentRunLocked(CancellationTokenSource runCts)
        {
            return IsStarted && runCts != null && ReferenceEquals(_cts, runCts) && !runCts.IsCancellationRequested;
        }

        private bool IsCurrentClient(CancellationTokenSource runCts, TcpClient client)
        {
            lock (_stateLock)
            {
                return IsCurrentRunLocked(runCts) && client != null && _client == client;
            }
        }
    }



    public enum DeokilAlarmInfo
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
        BarcodeReadError,
        XMLSaveError,
        MesNotConnected,
        DimesPacketError,
        DimesResponseError
    }



    public class DeokilAlarm
    {
        public DeokilAlarmInfo AlarmInfo { get; set; } = DeokilAlarmInfo.None;
        public string Message { get; set; } = "";

        public DeokilAlarm(DeokilAlarmInfo alarmInfo, string message)
        {
            AlarmInfo = alarmInfo;
            Message = message;
        }
    }
}



