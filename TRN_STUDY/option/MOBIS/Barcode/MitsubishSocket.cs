using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using TsmReference;

namespace MOBIS.Barcode
{
    public class MitsubishSocket
    {
        //private readonly NLogger<MitsubishSocket> MitsubishSocketLogger = NLogger<MitsubishSocket>.GetLogger("MitsubishSocket");

        public enum Type { ASCII, Binary }

        private System.Timers.Timer _connectTimer;
        private bool _connected;
        private Socket _socket;
        private CancellationTokenSource _receiveCancelToken;

        public event TEvent<bool> Connected;
        public event TEvent<string> DataReceived;
        public event TEvent<string> DataSent;

        public Type MsgType { get; set; } = Type.Binary;
        public string IP { get; set; }
        public int PORT { get; set; }
        public bool IsConnected { get => _connected; }

        //enum DeviceCode { W = 0xB4, }

        private readonly int headerSize = 11;
        private int receiveBufferSize = 11 + 15 * 2;
        private int receiveBytesSize = 15;

        private bool disposing = false;

        //---

        public MitsubishSocket(Type type = Type.Binary, string ip = "127.0.0.1", int port = 7000)
        {
            //MitsubishSocketLogger.Info("Create");

            MsgType = type;
            IP = ip;
            PORT = port;
        }
        public void Initialize()
        {
            //MitsubishSocketLogger.Info("Initialize");

            disposing = false;

            DisposeConnectTimer();
            InitializeConnectTimer();
        }
        public void Dispose()
        {
            //MitsubishSocketLogger.Info("Dispose");

            disposing = true;

            DisposeConnectTimer();
            DisposeSocket();

            TEVENT.Unsubscribe(ref Connected);
            TEVENT.Unsubscribe(ref DataReceived);
            TEVENT.Unsubscribe(ref DataSent);
        }



        private void InitializeConnectTimer()
        {
            //MitsubishSocketLogger.Info("Initialize Connect Timer");
            try
            {
                if (_connectTimer == null)
                {
                    _connectTimer = new System.Timers.Timer(1000);
                    _connectTimer.AutoReset = false;
                    _connectTimer.Elapsed += ConnectTimer_Elapsed;
                    _connectTimer.Start();
                }
            }
            catch (Exception ex)
            {
                //MitsubishSocketLogger.Error(ex);
                if (!disposing)
                {
                    DisposeConnectTimer();
                    InitializeConnectTimer();
                }
            }
        }
        private void DisposeConnectTimer()
        {
            //MitsubishSocketLogger.Info("Dispose Connect Timer");
            try
            {
                if (_connectTimer != null)
                {
                    _connectTimer.Stop();
                    _connectTimer.Elapsed -= ConnectTimer_Elapsed;
                    _connectTimer.Dispose();
                    _connectTimer = null;
                }
            }
            catch (Exception ex)
            {
                //MitsubishSocketLogger.Error(ex);
            }
            finally
            {
                _connectTimer = null;
            }
        }
        private void ConnectTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!disposing)
            {
                DisposeSocket();
                InitializeSocket();
            }
        }



        private void InitializeSocket()
        {
            //MitsubishSocketLogger.Info("Initialize Socket");
            try
            {
                if (string.IsNullOrEmpty(IP) || PORT <= 0)
                    return;

                if (_socket == null)
                {
                    var ipep = new IPEndPoint(IPAddress.Parse(IP), PORT);
                    _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    _socket.BeginConnect(ipep, new AsyncCallback(BeginConnect_AsyncCallback), _socket);
                }
            }
            catch (Exception ex)
            {
                //MitsubishSocketLogger.Error(ex);
                OnConnected(false);
                if (!disposing)
                {
                    DisposeConnectTimer();
                    InitializeConnectTimer();
                }
            }
        }
        private void DisposeSocket()
        {
            //MitsubishSocketLogger.Info("Dispose Socket");
            try
            {
                if (_socket != null)
                {
                    _receiveCancelToken?.Cancel();
                    _socket.Close();
                    _socket.Dispose();
                    _socket = null;
                }
            }
            catch (Exception ex)
            {
                //MitsubishSocketLogger.Error(ex);
            }
            finally
            {
                _socket = null;
            }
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
            catch (Exception ex)
            {
                //MitsubishSocketLogger.Error(ex);
                OnConnected(false);
                if (!disposing)
                {
                    DisposeConnectTimer();
                    InitializeConnectTimer();
                }
            }
        }



        public async void Send(int address, int count)
        {
            //MitsubishSocketLogger.Info("Send()");
            try
            {
                if (MsgType == Type.Binary)
                {
                    this.receiveBytesSize = count * 2;
                    receiveBufferSize = headerSize + count * 2;
                    var data = GetBinary_ReadWords(address, count);

                    if (data == null || data.Length < 1)
                        return;

                    await Task.Factory.FromAsync(_socket.BeginSend(data, 0, data.Length, SocketFlags.None, null, _socket), _socket.EndSend);

                    var sndMsg = BitConverter.ToString(data);
                    OnDataSent(sndMsg);
                    //MitsubishSocketLogger.Info($"SD | Address = {address} | Count = {count} | Msg = {sndMsg}");
                }
                else if (MsgType == Type.ASCII)
                {

                }

            }
            catch (Exception ex)
            {
                //MitsubishSocketLogger.Error(ex);
                OnConnected(false);
                if (!disposing)
                {
                    DisposeConnectTimer();
                    InitializeConnectTimer();
                }
            }
        }
        private async void Receive()
        {
            //MitsubishSocketLogger.Info("Receive()");
            try
            {
                _receiveCancelToken = new CancellationTokenSource();

                //var messageStack = new StringBuilder();
                var rcvBufIdx = 0;
                var rcvBuf = new byte[receiveBufferSize];

                while (!_receiveCancelToken.IsCancellationRequested)
                {
                    if (MsgType == Type.Binary)
                    {
                        var buffer = new byte[1024];
                        var rcvCnt = await Task.Factory.FromAsync(_socket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, null, _socket), _socket.EndReceive);
                        if (rcvCnt > 0)
                        {
                            Array.Copy(buffer, 0, rcvBuf, rcvBufIdx, rcvCnt);
                            rcvBufIdx += rcvCnt;
                        }

                        // 종료코드가 0x0000이고, 
                        if (rcvBufIdx == receiveBufferSize && IsMsgValid(rcvBuf))
                        {
                            rcvBufIdx = 0;

                            //MitsubishSocketLogger.Info($"RD | Data = {BitConverter.ToString(rcvBuf)}");

                            var receiveBytes = new byte[receiveBytesSize];
                            Array.Copy(rcvBuf, headerSize, receiveBytes, 0, receiveBytesSize);

                            var data = Encoding.ASCII.GetString(receiveBytes);
                            DataReceived?.Invoke(this, data);
                            //MitsubishSocketLogger.Info($"RD | Barcode = {data}");
                        }
                    }
                    else if (MsgType == Type.ASCII)
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                //MitsubishSocketLogger.Error(ex);
                _receiveCancelToken?.Cancel();
                OnConnected(false);
                if (!disposing)
                {
                    DisposeConnectTimer();
                    InitializeConnectTimer();
                }
            }
        }



        private void OnConnected(bool connected)
        {
            if (_connected != connected)
            {
                _connected = connected;
                Connected?.Invoke(null, connected);
                //MitsubishSocketLogger.Info(connected ? "Connected" : "Disconnected");
            }
        }
        private void OnDataSent(string data)
        {
            DataSent?.Invoke(this, data);
        }



        private bool IsMsgValid(byte[] data)
        {
            //var byteSize  = (receiveByteSize + 2).ToHex().HexToBytes();
            return data[0] == 0xD0
                && data[1] == 0x00
                && data[2] == 0x00
                && data[3] == 0xFF
                && data[4] == 0xFF
                && data[5] == 0x03
                && data[6] == 0x00
                //&& data[7] == byteSize[0]
                //&& data[8] == byteSize[1]
                && data[9] == 0x00
                && data[10] == 0x00;
        }
        private byte[] GetBinary_ReadWords(int address, int count)
        {
            int i = 0;
            byte[] buffer = new byte[11 + 10];

            // header.

            buffer[i++] = 0x50; // Sub Header
            buffer[i++] = 0x00;

            buffer[i++] = 0x00; // N/W No.

            buffer[i++] = 0xFF; // PLC No.

            buffer[i++] = 0xFF;
            buffer[i++] = 0x03;

            buffer[i++] = 0x00; // Station No.

            buffer[i++] = 0x0C;
            buffer[i++] = 0x00;

            buffer[i++] = 0x10;
            buffer[i++] = 0x00;

            // commend

            buffer[i++] = 0x01; // command
            buffer[i++] = 0x04;

            buffer[i++] = 0x00; // sub command
            buffer[i++] = 0x00;

            var addressBytes = address.ToHex(6).HexsToBytes(); // Address
            buffer[i++] = addressBytes[0];//0x00;
            buffer[i++] = addressBytes[1];//0x00;
            buffer[i++] = addressBytes[2];//0x00;

            buffer[i++] = 0xB4;//0xA8; // Device Code

            var countBytes = count.ToHex().HexToBytes();
            buffer[i++] = countBytes[0];//0x0F;
            buffer[i++] = countBytes[1];//0x00;

            return buffer;
        }
    }
}
