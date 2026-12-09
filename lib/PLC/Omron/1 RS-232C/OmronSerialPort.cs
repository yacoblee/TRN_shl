using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmSerialPort;
using System.Timers;
using System.IO.Ports;
using System.Threading.Tasks;

namespace Omron
{
    public class OmronSerialPort
    {
        #region EVENTS

        public event TEvent<bool> PortOpenedChanged;
        public event TEvent<bool> ConnectedChanged;
        public event TEvent<int, int> DataReceived;
        public event TEvent<string> DataSent;

        protected virtual void OnPortOpenedChanged(bool open)
        {
            if(_isOpen != open)
            {
                _isOpen = open;
                PortOpenedChanged?.Invoke(this, open);

                if(open)
                {
                    requestPacketIdx = 0;
                    RequestTimer_Start(RequestInterval_ms);
                }
            }
        }
        
        protected virtual void OnConnectedChanged(bool connected)
        {
            if (_IsConnected != connected)
            {
                ConnectedChanged?.Invoke(this, connected);
                _IsConnected = connected;
            }
        }
        
        protected virtual void OnDataReceived(int address, int value)
        {
            DataReceived?.BeginInvoke(this, address, value, new AsyncCallback(DataReceivedCallback), null);
        }
        
        private void DataReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
                var caller = result.AsyncDelegate as TEvent<int, int>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Logs.Get.OmronPort2.Error(ex);
                throw ex;
            }
        }

        protected virtual void OnDataSent(string data)
        {
            DataSent?.BeginInvoke(this, data, new AsyncCallback(DataSentCallback), null);
        }
        
        private void DataSentCallback(IAsyncResult ar)
        {
            var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
            var caller = result?.AsyncDelegate as TEvent<string>;
            caller?.EndInvoke(ar);
        }

        #endregion

        #region Fields

        private bool? _isOpen = null;
        private bool? _IsConnected = null;

        private TsmSerialPort.TSerialPort plcPort;

        private Timer _ConnectedCheckTimer;
        private Timer MsgSendTimer;
        private Timer RequestTimer;

        private List<MessageFormat> requestPackets;
        private int requestPacketIdx;
        private int requestAddress;
        private int requestCount;

        private Queue<MessageFormat> commandPackets;
        private MessageFormat commandPacket;

        public string PortName { get; set; }
        public int BaudRate { get; set; } = 19200;
        public Parity Parity { get; set; } = Parity.Even;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;

        public string STX { get; set; } = "@01";
        public string ETX { get; set; } = "*\r";

        public int RequestInterval_ms { get; set; }
        public int TimeoutInterval_ms { get; set; }

        #endregion

        public OmronSerialPort()
        {
            requestPackets = new List<MessageFormat>();
            commandPackets = new Queue<MessageFormat>();

            ConnectedCheckTimer_Initial();
            MsgSendTimer_Initial();
            RequestTimer_Initial();

            InitializePlcPort();
        }
        public void Dispose()
        {
            ConnectedCheckTimer_Dispose();
            MsgSendTimer_Dispose();
            RequestTimer_Dispose();

            DisposePlcPort();

            TEVENT.Unsubscribe(ref PortOpenedChanged);
            TEVENT.Unsubscribe(ref ConnectedChanged);
            TEVENT.Unsubscribe(ref DataReceived);
            TEVENT.Unsubscribe(ref DataSent);
        }

        public void BeginConnection()
        {
            try
            {
                if (plcPort != null)
                {
                    plcPort.PortName = PortName;
                    plcPort.BaudRate = BaudRate;
                    plcPort.DataBits = DataBits;
                    plcPort.StopBits = StopBits;
                    plcPort.Parity = Parity;

                    plcPort.Head = STX;
                    plcPort.Tail = ETX;

                    plcPort.Start();
                }
            }
            catch (Exception ex)
            {

            }
        }
        public void EndConnection()
        {
            try
            {
                _ConnectedCheckTimer?.Stop();
                RequestTimer?.Stop();
                MsgSendTimer?.Stop();

                plcPort?.Stop();
            }
            catch(Exception ex)
            {
                
            }
        }
        
        public void AddRequest(int address, int count)
        {
            requestPackets?.Add(new MessageFormat(0x00, address, count));
        }
        public void AddCommand(int address, string value)
        {
            commandPackets?.Enqueue(new MessageFormat(0x01, address, 1, value));
        }


        private void SendMessage()
        {
            try
            {
                if(commandPackets?.Count > 0)
                {
                    if(commandPacket == null)
                        commandPacket = commandPackets?.Dequeue();

                    var message = commandPacket?.GetMessage();
                    message += MessageFormat.GetCheckSumHexString(STX + message);
                    plcPort?.Send(message);
                }
                else
                {
                    requestAddress = requestPackets[requestPacketIdx].startAddress;
                    requestCount = requestPackets[requestPacketIdx].count;

                    var message = requestPackets[requestPacketIdx].GetMessage();
                    message += MessageFormat.GetCheckSumHexString(STX + message);
                    plcPort?.Send(message);
                }
            }
            catch(Exception ex)
            {
                
            }
            finally
            {
                ConnectedCheckTimer_Start(TimeoutInterval_ms);
            }
        }
        
        private void ReadMessage(string message)
        {
            try
            {
                _ConnectedCheckTimer?.Stop();
                OnConnectedChanged(true);

                if (string.IsNullOrEmpty(message))
                    return;

                var removedChecksum = message.Length > 2 ? string.Concat( message.Take( message.Length - 2 ) ) : "";
                var checksum = message.Length > 2 ? string.Concat( message.Skip( message.Length - 2 ) ) : "";

                if(removedChecksum.Length == (requestCount * 4 + 4))
                {
                    if(MessageFormat.GetCheckSumHexString(STX + removedChecksum) == checksum)
                    {
                        var values = string.Concat( removedChecksum.Skip( 4 ) );

                        for(int i = 0, j = 0; i < values?.Length; i += 4, j++)
                        {
                            var address = requestAddress + j;
                            var value = string.Concat( values.Skip( i ).Take( 4 ) ).HexToInt();
                            OnDataReceived(address, value);
                        }
                    }
                }

                requestPacketIdx++;
            }
            catch(Exception ex)
            {
                Logs.Get.OmronPort2.Error(ex);
                throw ex;
            }
            finally
            {
                if(requestPacketIdx >= requestPackets?.Count)
                {
                    requestPacketIdx = 0;
                    RequestTimer_Start(RequestInterval_ms);
                }
                else
                {
                    MsgSendTimer_Start(300);
                }
            }
        }

        private void InitializePlcPort()
        {
            if(plcPort == null)
            {
                plcPort = new TsmSerialPort.TSerialPort();

                plcPort.PortOpened += PlcPort_PortOpened;
                plcPort.Received += PlcPort_Received;
                plcPort.Sent += PlcPort_Sent;
            }
        }
        private void DisposePlcPort()
        {
            try
            {
                if(plcPort != null)
                {
                    plcPort.Stop();
                    plcPort.Dispose();
                    plcPort = null;
                }
            }
            catch(Exception ex)
            {
                Logs.Get.OmronPort2.Error(ex);
                throw ex;
            }
        }
        private void PlcPort_PortOpened(object s, bool opened)
        {
            OnPortOpenedChanged(opened);
        }
        private void PlcPort_Sent(object s, string message)
        {
            OnDataSent(message);
            
        }
        private void PlcPort_Received(object s, string message)
        {
            try
            {
                if(message.StartsWith("RD"))
                {
                    ReadMessage(message);
                }
                else if(message.StartsWith("WD0052"))
                {
                    commandPacket = null;
                }
            }
            catch(Exception ex)
            {
                
            }
        }

        private void RequestTimer_Initial()
        {
            if(RequestTimer == null)
            {
                RequestTimer = new Timer();
                RequestTimer.AutoReset = false;
                RequestTimer.Elapsed += RequestTimer_Elapsed;
            }
        }
        private void RequestTimer_Dispose()
        {
            if(RequestTimer != null)
            {
                RequestTimer.Stop();
                RequestTimer.Elapsed -= RequestTimer_Elapsed;
                RequestTimer.Dispose();
                RequestTimer = null;
            }
        }
        private void RequestTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            SendMessage();
        }
        private void RequestTimer_Start(int interval)
        {
            if(RequestTimer != null)
            {
                RequestTimer.Interval = interval;
                RequestTimer.Start();
            }
        }

        private void MsgSendTimer_Initial()
        {
            if(MsgSendTimer == null)
            {
                MsgSendTimer = new Timer();
                MsgSendTimer.AutoReset = false;
                MsgSendTimer.Elapsed += MsgSendTimer_Elapsed;
            }
        }
        private void MsgSendTimer_Dispose()
        {
            if(MsgSendTimer != null)
            {
                MsgSendTimer.Stop();
                MsgSendTimer.Elapsed -= MsgSendTimer_Elapsed;
                MsgSendTimer.Dispose();
                MsgSendTimer = null;
            }
        }
        private void MsgSendTimer_Elapsed(object s, ElapsedEventArgs e)
        {
            SendMessage();
        }
        private void MsgSendTimer_Start(int interval)
        {
            if(MsgSendTimer != null)
            {
                MsgSendTimer.Interval = interval;
                MsgSendTimer.Start();
            }
        }

        private void ConnectedCheckTimer_Initial()
        {
            if(_ConnectedCheckTimer == null)
            {
                _ConnectedCheckTimer = new Timer();
                _ConnectedCheckTimer.AutoReset = false;
                _ConnectedCheckTimer.Elapsed += ConnectedCheckTimer_Elapsed;
            }
        }
        private void ConnectedCheckTimer_Dispose()
        {
            if(_ConnectedCheckTimer != null)
            {
                _ConnectedCheckTimer.Stop();
                _ConnectedCheckTimer.Elapsed -= ConnectedCheckTimer_Elapsed;
                _ConnectedCheckTimer.Dispose();
                _ConnectedCheckTimer = null;
            }
        }
        private void ConnectedCheckTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            OnConnectedChanged(false);
            plcPort?.DiscardBuffer();
            SendMessage();
        }
        private void ConnectedCheckTimer_Start(int interval)
        {
            if(_ConnectedCheckTimer != null)
            {
                _ConnectedCheckTimer.Interval = interval;
                _ConnectedCheckTimer.Start();
            }
        }
    }
}
