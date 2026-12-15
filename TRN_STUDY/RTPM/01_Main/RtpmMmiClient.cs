using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

using NamkangControls;
using System.Globalization;

namespace RTPM
{
    public class RtpmMmiClient
    {
        // 2026-09-16 ssy: 기존 MMI 명령과 4바이트 길이 + 본문 형식은 유지한다.
        // 자동 실행 순서가 달라도 다시 연결할 수 있도록 연결 시도/수신 스레드를 세션별로 관리한다.
        private const int ConnectTimeoutMilliseconds = 10000;
        private const int ReceivePollMilliseconds = 1000;
        private const int FrameTimeoutMilliseconds = 30000;
        private const int SendTimeoutMilliseconds = 5000;
        private const int MaximumFrameLength = 4 * 1024 * 1024;

        private sealed class Connection
        {
            internal readonly Socket Socket;
            internal readonly object SendLock = new object();
            internal Timer ConnectTimer;
            internal Thread ReceiveThread;
            internal bool Connected;
            internal bool Closed;
            internal int ReceiveStarted;
            internal int LastTelemetry;
            internal bool HasTelemetry;
            internal bool FrontSpeed;
            internal bool RearSpeed;
            internal readonly long Id;

            internal Connection(Socket socket, long id) { Socket = socket; Id = id; }
        }

        private readonly object connectionLock = new object();
        private readonly object notificationLock = new object();
        private readonly string program_name;
        private readonly int port;
        private Connection connection;
        private long generation;
        private int silentFailures;
        private int nextAttempt;
        private bool retryScheduled;

        public long SessionId { get { lock (connectionLock) return generation; } }
        public bool HasTelemetry { get { lock (connectionLock) return connection != null && connection.HasTelemetry && connection.Connected; } }
        public bool HasFrontSpeed { get { lock (connectionLock) return connection != null && connection.FrontSpeed && connection.Connected; } }
        public bool HasRearSpeed { get { lock (connectionLock) return connection != null && connection.RearSpeed && connection.Connected; } }
        public bool showedMMI;

        public RtpmMmiClient(string name, bool showedMMI)
            : this(name, showedMMI, NSocketUtils.SOCKET_PORT)
        {
        }

        internal RtpmMmiClient(string name, bool showedMMI, int port)
        {
            if (port < IPEndPoint.MinPort || port > IPEndPoint.MaxPort)
                throw new ArgumentOutOfRangeException("port");
            program_name = name;
            this.showedMMI = showedMMI;
            this.port = port;
        }

        public delegate void ClientReadHandler(string message);
        public event ClientReadHandler ClientRead;
        public event Action<long, string> SessionRead;
        protected void OnClientRead(string message)
        {
            var handler = ClientRead;
            if (handler != null) handler(message);
        }

        public delegate void ClientConnectionHandler(bool b);
        public event ClientConnectionHandler ClientConnection;
        protected void OnClientConnection(bool b)
        {
            var handler = ClientConnection;
            if (handler != null) handler(b);
        }

        public bool Start()
        {
            Connection pending = null;
            try
            {
                lock (connectionLock)
                {
                    // 비동기 콜백이 오기 전에도 연결 시도를 등록하여 중복 접속을 막는다.
                    if (connection != null || (retryScheduled && unchecked(Environment.TickCount - nextAttempt) < 0)) return false;

                    var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    pending = new Connection(socket, ++generation);
                    connection = pending;
                    socket.NoDelay = true;
                    socket.ReceiveTimeout = ReceivePollMilliseconds;
                    socket.SendTimeout = SendTimeoutMilliseconds;
                    var timedConnection = pending;
                    pending.ConnectTimer = new Timer(_ => Disconnect(timedConnection, true), null,
                        ConnectTimeoutMilliseconds, Timeout.Infinite);
                }

                pending.Socket.BeginConnect(new IPEndPoint(IPAddress.Loopback, port), ConnectCallback, pending);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Socket connect: " + ex.Message);
                if (pending != null) Disconnect(pending);
            }

            // 기존 Start 반환값은 유지하며, 연결 완료 여부는 IsConnected로 확인한다.
            return false;
        }

        public void ConnectCallback(IAsyncResult ar)
        {
            var current = ar.AsyncState as Connection;
            if (current == null) return;

            try
            {
                current.Socket.EndConnect(ar);
                if (!IsCurrent(current)) return;

                // 다른 송신 함수가 호출되기 전에 기존 PROGRAM_NAME 등록을 먼저 보낸다.
                SendFrame(current, Encoding.Default.GetBytes(NSocketUtils.PROGRAM_NAME + program_name));
                if (showedMMI)
                    SendFrame(current, Encoding.Default.GetBytes(NSocketUtils.SHOW_NAVIGATOR + "1"));

                lock (connectionLock)
                {
                    if (connection != current || current.Closed) return;

                    current.Connected = true;
                    current.LastTelemetry = Environment.TickCount;
                    showedMMI = false;
                    current.ConnectTimer.Dispose();
                    current.ConnectTimer = null;
                    current.ReceiveThread = new Thread(() => Receive(current));
                    current.ReceiveThread.IsBackground = true;
                    current.ReceiveThread.Start();
                }

                NotifyConnection(current, true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Socket connect callback: " + ex.Message);
                Disconnect(current);
            }
        }

        public bool IsConnected()
        {
            lock (connectionLock)
                return connection != null && connection.Connected && !connection.Closed;
        }

        public void SendNavigator() { Send(NSocketUtils.SHOW_NAVIGATOR); }
        public void SendNavigator1() { Send(NSocketUtils.SHOW_NAVIGATOR + "1"); }

        public void Close()
        {
            Connection current;
            lock (connectionLock) current = connection;
            if (current != null) Disconnect(current);
        }

        public void SendRTPMSpecError(bool error)
        {
            Send(NSocketUtils.RTPM_SPEC_ERROR + (error ? "1" : "0"));
        }

        public void SendRPPMSpecError(bool error)
        {
            Send(NSocketUtils.RPPM_SPEC_ERROR + (error ? "1" : "0"));
        }

        public void SendClose()
        {
            Send(NSocketUtils.CLIENT_BYE);
            Close();
        }

        /// <summary>
        /// 접속된 상대방 데이터 수신
        /// </summary>
        public void Receive()
        {
            Connection current;
            lock (connectionLock) current = connection;
            if (current != null && IsReady(current)) Receive(current);
        }

        private void Receive(Connection current)
        {
            // 기존 외부 호출부에서 Receive를 호출해도 같은 소켓을 두 스레드가 읽지 않게 한다.
            if (Interlocked.CompareExchange(ref current.ReceiveStarted, 1, 0) != 0) return;

            try
            {
                while (IsCurrent(current))
                {
                    int? frameStarted = null;
                    // 수신할 데이터 크기 알아내기: TCP에서 나뉘어 도착해도 4바이트를 모두 읽는다.
                    var header = new byte[4];
                    if (!ReceiveExactly(current, header, ref frameStarted)) break;

                    int length = BitConverter.ToInt32(header, 0);
                    if (length < 0 || length > MaximumFrameLength)
                        throw new IOException("Invalid socket frame length: " + length);

                    var data = new byte[length];
                    // 서버에서 전송한 실제 데이터 수신
                    if (!ReceiveExactly(current, data, ref frameStarted)) break;

                    if (IsCurrent(current))
                    {
                        string message = Encoding.Default.GetString(data);
                        RecordTelemetry(current, message);
                        if (IsCurrent(current))
                        {
                            var sessionHandler = SessionRead;
                            if (sessionHandler != null) sessionHandler(current.Id, message);
                            OnClientRead(message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (IsCurrent(current)) Console.WriteLine("Socket receive: " + ex.Message);
            }
            finally
            {
                Disconnect(current);
            }
        }

        private void RecordTelemetry(Connection current, string message)
        {
            int separator = message.IndexOf('/');
            if (separator < 0) return;
            string command = message.Substring(0, separator);
            string payload = message.Substring(separator + 1);
            bool front = command == "CVS", rear = command == "REAR_CVS";
            bool numeric = front || rear || command == "CVS_PLC" || command == "REAR_CVS_PLC"
                || command == "TEMP" || command == "SV_TEMP" || command == "BOTTOM_TEMP"
                || command == "PPM" || command == "CPPM" || command == "TPPM"
                || command == "PCBIN" || command == "PCBOUT";
            if (!numeric || payload.Length == 0) return;
            bool temperature = command == "TEMP" || command == "SV_TEMP" || command == "BOTTOM_TEMP";
            if (temperature)
            {
                // MMI 온도 방송은 구분자 없는 4자리 HEX 배열이다.
                if (payload.Length % 4 != 0) return;
                for (int offset = 0; offset < payload.Length; offset += 4)
                {
                    ushort temperatureValue;
                    if (!ushort.TryParse(payload.Substring(offset, 4), NumberStyles.HexNumber,
                        CultureInfo.InvariantCulture, out temperatureValue)) return;
                }
            }
            string[] values = temperature ? new string[0] : payload.Split(new[] { '_' });
            foreach (string value in values)
            {
                double number;
                if (!double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out number)
                    || double.IsNaN(number) || double.IsInfinity(number)) return;
            }
            if ((front || rear) && values.Length != 1) return;
            lock (connectionLock)
            {
                if (connection != current || current.Closed) return;
                current.LastTelemetry = Environment.TickCount;
                current.HasTelemetry = true;
                current.FrontSpeed |= front;
                current.RearSpeed |= rear;
                silentFailures = 0;
            }
        }

        private bool ReceiveExactly(Connection current, byte[] buffer, ref int? frameStarted)
        {
            int total = 0;
            while (total < buffer.Length)
            {
                if (!IsCurrent(current)) return false;
                bool silent;
                lock (connectionLock)
                {
                    silent = connection == current && unchecked(Environment.TickCount - current.LastTelemetry) >= 10000;
                    if (silent) silentFailures++;
                }
                if (silent)
                {
                    // 등록 누락/제거 후 TCP만 남기는 구형 MMI도 제한된 주기로 재등록한다.
                    Disconnect(current, abortive: true);
                    return false;
                }
                if (frameStarted.HasValue &&
                    unchecked(Environment.TickCount - frameStarted.Value) >= FrameTimeoutMilliseconds)
                    throw new IOException("Socket frame receive timed out.");

                try
                {
                    int received = current.Socket.Receive(buffer, total, buffer.Length - total, SocketFlags.None);
                    if (received == 0) return false;
                    if (!frameStarted.HasValue) frameStarted = Environment.TickCount;
                    total += received;
                }
                catch (SocketException ex)
                {
                    if (ex.SocketErrorCode != SocketError.TimedOut && ex.SocketErrorCode != SocketError.WouldBlock)
                        throw;
                    // 컨베이어 정지(속도 0)와 송신이 없는 대기는 정상 상태다.
                    // 일부만 받은 프레임에만 제한 시간을 적용하며, 대기 중에도 Close를 확인한다.
                    // 프레임 제한과 별도로 위의 유효 방송 watchdog은 무응답 10초에 적용된다.
                }
            }
            return true;
        }

        /// <summary>
        /// 접속한 상대방에 데이터 전송
        /// </summary>
        /// <param name="msg">전송할 문자열</param>
        public void Send(string msg)
        {
            if (msg == null) return;
            Connection current;
            lock (connectionLock) current = connection;
            if (current == null || !IsReady(current)) return;

            try
            {
                var data = Encoding.Default.GetBytes(msg);
                if (data.Length > MaximumFrameLength)
                    throw new IOException("Socket message exceeds maximum frame length.");
                SendFrame(current, data);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Socket send: " + ex.Message);
                Disconnect(current);
            }
        }

        /// <summary>
        /// 데이터 전송. 기존 SendData의 길이 헤더/본문 순서를 유지한다.
        /// </summary>
        /// <param name="current">전송할 연결 세션</param>
        /// <param name="data">전송할 데이터</param>
        private void SendFrame(Connection current, byte[] data)
        {
            lock (current.SendLock)
            {
                if (!IsCurrent(current)) throw new IOException("Socket connection is closed.");
                // 동시에 송신해도 서로 다른 메시지의 길이 헤더와 본문이 섞이지 않게 한다.
                int started = Environment.TickCount;
                // 전송할 실제 데이터의 크기 전달
                SendExactly(current.Socket, BitConverter.GetBytes(data.Length), started);
                // 실제 데이터 전송
                SendExactly(current.Socket, data, started);
            }
        }

        private static void SendExactly(Socket socket, byte[] data, int started)
        {
            int total = 0;
            while (total < data.Length)
            {
                int remaining = SendTimeoutMilliseconds - unchecked(Environment.TickCount - started);
                if (remaining <= 0) throw new IOException("Socket frame send timed out.");
                socket.SendTimeout = remaining;
                int sent = socket.Send(data, total, data.Length - total, SocketFlags.None);
                if (sent == 0) throw new EndOfStreamException("Socket closed while sending a frame.");
                total += sent;
            }
        }

        private bool IsCurrent(Connection current)
        {
            lock (connectionLock)
                return connection == current && !current.Closed;
        }

        private bool IsReady(Connection current)
        {
            lock (connectionLock)
                return connection == current && current.Connected && !current.Closed;
        }

        private void Disconnect(Connection current, bool connectingOnly = false, bool abortive = false)
        {
            bool notify;
            Timer connectTimer;
            lock (connectionLock)
            {
                if (current.Closed || (connectingOnly && current.Connected)) return;

                current.Closed = true;
                current.Connected = false;
                connectTimer = current.ConnectTimer;
                current.ConnectTimer = null;
                notify = connection == current;
                if (notify)
                {
                    connection = null;
                    ++generation;
                    retryScheduled = true;
                    nextAttempt = unchecked(Environment.TickCount + (silentFailures >= 3 ? 30000 : 1000));
                }
            }

            if (connectTimer != null) connectTimer.Dispose();
            if (abortive)
            {
                // 구형 MMI는 FIN의 0바이트 수신을 반복할 수 있어 무응답 복구만 RST로 종료한다.
                // Shutdown을 먼저 호출하면 FIN이 전달되므로 이 경로에서는 생략한다.
                try { current.Socket.LingerState = new LingerOption(true, 0); }
                catch (Exception) { }
            }
            else
            {
                try { current.Socket.Shutdown(SocketShutdown.Both); }
                catch (Exception) { }
            }
            try { current.Socket.Close(); }
            catch (Exception) { }

            // 해당 세션의 소켓만 닫아 수신 대기를 해제한다. 이전 콜백이 새 연결을 끊지 않게 한다.
            if (notify) NotifyConnection(current, false);
        }

        private void NotifyConnection(Connection current, bool connected)
        {
            lock (notificationLock)
            {
                lock (connectionLock)
                {
                    if (connected ? connection != current || !current.Connected || current.Closed : connection != null)
                        return;
                }

                try { OnClientConnection(connected); }
                catch (Exception ex) { Console.WriteLine("Socket connection notification: " + ex.Message); }
            }
        }

        /// <summary>
        /// 자신의 아이피 알아내기
        /// </summary>
        /// <returns>호스트의 첫 번째 IP 주소</returns>
        public string Get_MyIP()
        {
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
            return host.AddressList[0].ToString();
        }
    }
}
