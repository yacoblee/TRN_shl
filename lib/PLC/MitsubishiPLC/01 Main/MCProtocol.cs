using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using TsmReference;
using TsmTCP.Standard;



namespace MitsubishiPLC
{
    /// <summary>
    /// plc = new MCProtocol.MCProtocol();
    /// plc.AddReadWordMessage("D*", 1000, 13);
    /// plc.StartNew();
    /// 
    /// plc.Dispose();
    /// plc = null;
    /// </summary>
    public class MCProtocol
    {
        public enum WR { RD, WD }

        public bool Connected { get; set; } = false;
        public Exception Error { get; set; }
        public string IP { get; set; } = "192.168.1.20";
        public int Port { get; set; } = 6000;
        public int NetworkNo { get; set; } = 1;
        public int PlcNo { get; set; } = 1;
        public int CpuTime { get; set; } = 10;

        public event TEvent<bool> ConnectedChanged;
        public event TEvent<string, int, string> DataReceived;
        public event TEvent<Exception> ErrorChanged;

        protected virtual void OnConnectedChanged(bool connected)
        {
            if (Connected != connected)
            {
                Connected = connected;
                ConnectedChanged?.Invoke(this, connected);
            }
        }
        protected virtual void OnErrorChanged(Exception error)
        {
            if (Error != error)
            {
                Error = error;
                ErrorChanged?.Invoke(this, error);
            }
        }
        protected virtual void OnDataReceived(string code, int address, string value)
        {
            DataReceived?.Invoke(this, code, address, value);
        }

        private ActiveSocket_1vs1 _Socket;

        private System.Timers.Timer _RetryTimer;
        private System.Timers.Timer _SendMessageTimer;

        private List<ReadWordMsg> _ReadMessages;
        private int _ReadIndex;

        private Queue<ISendMsg> _WriteMessages;

        private ISendMsg _SendingMessage;

        public MCProtocol()
        {
            Debugs.Get.MCProtocol.Info("[Start]");

            _ReadIndex = 0;
            _ReadMessages = new List<ReadWordMsg>();

            _WriteMessages = new Queue<ISendMsg>();
        }
        public void Dispose()
        {
            Debugs.Get.MCProtocol.Info("[End]");

            DisposeSendMessageTimer();

            DisposeRetryTimer();

            DisposeSocket();
        }
        public void Start()
        {
            Debugs.Get.MCProtocol?.Info("[Start New]");

            InitializeSendMessageTimer();

            InitializeRetryTimer();

            StartSocket();
        }

        public void AddMonitoringReadWordMessage(string code = "R*", int address = 0, int count = 1)
        {
            if (_ReadMessages == null)
            {
                _ReadMessages = new List<ReadWordMsg>();
            }
            _ReadMessages.Add(new ReadWordMsg()
            {
                NetworkNo = NetworkNo.ToHex(2),
                PlcNo = PlcNo.ToHex(2),
                IONo = "03FF",
                StationNo = "00",
                CpuTime = CpuTime.ToString("0000"),

                SubCommand = "0000",
                DeviceCode = code,
                DeviceAddress = address.ToString("000000"),
                DeviceCount = count.ToHex(),
            });
        }
        public void AddWriteWordMessage(WR wr = WR.WD, string code = "R*", int address = 0, int count = 1, string data = "0000")
        {
            if (_WriteMessages == null)
            {
                _WriteMessages = new Queue<ISendMsg>();
            }
            if (wr == WR.WD)
            {
                _WriteMessages.Enqueue(new WriteWordMsg()
                {
                    NetworkNo = NetworkNo.ToHex(2),
                    PlcNo = PlcNo.ToHex(2),
                    IONo = "03FF",
                    StationNo = "00",
                    CpuTime = CpuTime.ToString("0000"),

                    SubCommand = "0000",
                    DeviceCode = code,
                    DeviceAddress = address.ToString("000000"),
                    DeviceCount = count.ToHex(),
                    Data = data,
                });
            }
            else if (wr == WR.RD)
            {
                _ReadMessages.Add(new ReadWordMsg()
                {
                    NetworkNo = NetworkNo.ToHex(2),
                    PlcNo = PlcNo.ToHex(2),
                    IONo = "03FF",
                    StationNo = "00",
                    CpuTime = CpuTime.ToString("0000"),

                    SubCommand = "0000",
                    DeviceCode = code,
                    DeviceAddress = address.ToString("000000"),
                    DeviceCount = count.ToHex(),
                });
            }
        }

        private void InitializeSendMessageTimer()
        {
            // 260723 jdh
            Debugs.Get.MCProtocol?.Info();

            DisposeSendMessageTimer();

            _SendMessageTimer = new System.Timers.Timer(100);
            _SendMessageTimer.AutoReset = false;
            _SendMessageTimer.Elapsed += SendMessageTimer_Elapsed;
        }
        private void DisposeSendMessageTimer()
        {
            // 260723 jdh
            Debugs.Get.MCProtocol?.Info();

            if (_SendMessageTimer != null)
            {
                // 260723 jdh
                if (_SendMessageTimer.Enabled) { _SendMessageTimer.Stop(); }

                _SendMessageTimer.Dispose();
                _SendMessageTimer = null;
            }
        }
        private void SendMessageTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            SendMessage();
        }

        private void InitializeRetryTimer()
        {
            // 260723 jdh
            Debugs.Get.MCProtocol?.Info();

            DisposeRetryTimer();

            _RetryTimer = new System.Timers.Timer(1000);
            _RetryTimer.Elapsed += RetryTimer_Elapsed;
        }
        private void DisposeRetryTimer()
        {
            // 260723 jdh
            Debugs.Get.MCProtocol?.Info();

            if (_RetryTimer != null)
            {
                // 260723 jdh
                if (_RetryTimer.Enabled) { _RetryTimer.Stop(); }

                _RetryTimer.Dispose();
                _RetryTimer = null;
            }
        }
        private void RetryTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (_SendingMessage != null && _SendingMessage.Get() != null)
            {
                // 260723 jdh
                if (_Socket != null && _Socket.IsConnected)
                {
                    _Socket?.Send(_SendingMessage.Get());
                    Debugs.Get.MCProtocol?.Info(new { sendingMessage = _SendingMessage.Get(), sendingMessageInfo = _SendingMessage.ToJson() });
                }
            }
        }

        private void StartSocket()
        {
            // 260723 jdh
            Debugs.Get.MCProtocol?.Info("StartSocket Start");

            DisposeSocket();

            _Socket = new ActiveSocket_1vs1();
            _Socket.EncodingType = Encoding.ASCII;
            _Socket.IP = IP;
            _Socket.PORT = Port;
            _Socket.STX = "";
            _Socket.ETX = "";
            _Socket.Connected += Socket_Connected;
            _Socket.MessageReceived += Socket_MessageReceived;
            _Socket.ThrowException += Socket_ThrowException;
            _Socket.Begin();

            // 260723 jdh
            Debugs.Get.MCProtocol?.Info("StartSocket End");
        }
        private void DisposeSocket()
        {
            // 260723 jdh
            Debugs.Get.MCProtocol?.Info();

            if (_Socket != null)
            {
                // 260723 jdh
                _Socket.MessageReceived -= Socket_MessageReceived;
                _Socket.Connected -= Socket_Connected;
                _Socket.ThrowException -= Socket_ThrowException;

                _Socket.Dispose();
                _Socket = null;
            }
        }
        private void Socket_Connected(object s, bool connected)
        {
            SetConnected(connected);
        }
        private void Socket_MessageReceived(object s, string message)
        {
            ReceiveMessage(message);
        }
        private void Socket_ThrowException(object s, Exception e1)
        {
            Debugs.Get.MCProtocol.Error($"[ERROR] {e1.Message}\r\n{e1.StackTrace}");
            SetError(e1);
        }

        private void SetConnected(bool connected)
        {
            Debugs.Get.MCProtocol?.Info(new { connected });

            if (connected)
            {
                Array.Clear(PV.Get.DM, 0, PV.Get.DM.Length);
                Array.Clear(PV.Get.RM, 0, PV.Get.RM.Length);

                _SendingMessage = null;

                _SendMessageTimer?.Start();
            }
            else
            {
                _RetryTimer?.Stop();
                _SendMessageTimer?.Stop();
            }

            OnConnectedChanged(connected);
        }
        private void SetError(Exception ex)
        {
            OnErrorChanged(ex);
        }
        private void SendMessage()
        {
            if (!Connected)
            {
                return;
            }

            if (_WriteMessages != null && 0 < _WriteMessages.Count)
            {
                _SendingMessage = _WriteMessages.Dequeue();
            }
            else
            {
                if (_ReadMessages != null && _ReadMessages.Count != 0)
                {
                    if (_ReadIndex >= _ReadMessages.Count)
                    {
                        _ReadIndex = 0;
                    }
                    _SendingMessage = _ReadMessages[_ReadIndex++];
                }
            }

            if (_SendingMessage != null && _SendingMessage.Get() != null)
            {
                _Socket?.Send(_SendingMessage.Get());
                Debugs.Get.MCProtocol?.Info(new { sendingMessage = _SendingMessage.Get(), sendingMessageInfo = _SendingMessage.ToJson() });
            }

            _RetryTimer?.Start();
        }
        private void ReceiveMessage(string message)
        {
            _RetryTimer?.Stop();
            Debugs.Get.MCProtocol.Info(message);

            try
            {
                if (_SendingMessage != null)
                {
                    switch (_SendingMessage.Command)
                    {
                        case "0401":
                            {
                                var reply = new ReadWordReplyMsg(message);
                                Debugs.Get.MCProtocol.Info(new { RD = reply.ToJson() });
                                if (reply.EndCode == "0000")
                                {
                                    // success.
                                    var code = _SendingMessage.DeviceCode;
                                    var address = _SendingMessage.DeviceAddress.ToInt();
                                    var count = _SendingMessage.DeviceCount.HexToInt();

                                    SetData(code, address, reply.Data);
                                }
                                else
                                {
                                    // error.
                                    Debugs.Get.MCProtocol.Error($"EndCode: {reply.EndCode}, Data: {reply.Data}");
                                }
                            }
                            break;
                        case "1401":
                            {
                                var reply = new WriteWordReplyMsg(message);
                                Debugs.Get.MCProtocol.Info(new { WD = reply.ToJson() });
                                if (reply.EndCode == "0000")
                                {
                                    //var code = _SendingMessage.DeviceCode;
                                    //var address = _SendingMessage.DeviceAddress.ToInt();
                                    //var data = _SendingMessage.Data;

                                    //SetData(code, address, data);
                                }
                                else
                                {
                                    Debugs.Get.MCProtocol.Error($"EndCode: {reply.EndCode}, Data: {reply.Data}");
                                    // Write 실패에 따른 3초 재시도 3회.
                                    _RetryTimer?.Start();
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                SetError(ex);
            }
            finally
            {
                // 260723 jdh MMI 꺼지는 부분 수정 _RetryTimer != null 추가
                if (_RetryTimer != null && !_RetryTimer.Enabled)
                {
                    _SendMessageTimer?.Start();
                }
            }
        }
        private void SetData(string code, int address, string value)
        {
            Debugs.Get.MCProtocol.Info(new { code, address, value });
            switch (code)
            {
                case "D*":
                    PV.Get.DM[address] = value;
                    break;

                case "R*":
                    PV.Get.RM[address] = value;
                    break;

                default:
                    break;
            }

            OnDataReceived(code, address, value);
        }

    }
}
