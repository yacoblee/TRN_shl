using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Timers;
using System.Runtime.Remoting.Messaging;

namespace TsmReference
{
    /// <summary>
    /// 메시지를 전송하고 응답 대기 3초 경과 시 타임아웃 발생하고 메시지를 재전송한다.
    /// </summary>
    public class TSerialPort
    {
        public event TEvent<bool> PortOpened;
        public event TEvent<object> DataReceived;
        public event TEvent<object> DataSent;
        public event TEvent<bool> Connected;


        protected virtual void OnPortOpened(bool isOpen)
        {
            if (port == null)
                return;

            if (this.IsOpen != isOpen)
            {
                this.IsOpen = isOpen;
                PortOpened?.BeginInvoke(this, isOpen, new AsyncCallback((ar) =>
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
                }), null);
            }
        }

        protected virtual void OnDataReceived(object data)
        {
            if (data == null)
                return;
            DataReceived?.BeginInvoke(this, data, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<object>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        protected virtual void OnDataSent(object data)
        {
            if (data == null)
                return;
            DataSent?.BeginInvoke(this, data, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<object>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        protected virtual void OnConnected(bool connected)
        {
            if (IsConnected != connected)
            {
                IsConnected = connected;
                Connected?.BeginInvoke(this, connected, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent<bool>;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
            }
        }


        public bool IsConnected { get; set; } = false;

        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 19200;
        public int DataBits { get; set; } = 8;
        public Parity Parity { get; set; } = Parity.None;
        public StopBits StopBits { get; set; } = StopBits.One;

        public string Head { get; set; } = ((char)0x02).ToString();
        public string Tail { get; set; } = ((char)0x03).ToString();

        public byte Head2 { get; set; } = 0x02;
        public byte Tail2 { get; set; } = 0x03;

        public int TimeoutInterval { get; set; } = 3000;

        public bool IsOpen { get; set; }

        private SerialPort port;
        private System.Timers.Timer timeoutTimer;

        private List<byte> readBuffer = new List<byte>();
        private byte[] presentBytes;

        public TSerialPort()
        {
            port = new SerialPort();
            port.DataReceived += SerialPort_DataReceived;

            timeoutTimer = new System.Timers.Timer();
            timeoutTimer.AutoReset = false;
            timeoutTimer.Elapsed += TimeoutTimer_Elapsed;

            OnPortOpened(false);
        }

        private void TimeoutTimer_Start()
        {
            try
            {
                if (timeoutTimer != null)
                {
                    timeoutTimer.Interval = TimeoutInterval;
                    timeoutTimer.Start();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void TimeoutTimer_Stop()
        {
            timeoutTimer?.Stop();
        }

        private void TimeoutTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            OnConnected(false);

            if (presentBytes != null && presentBytes.Length > 0)
            {
                Send(presentBytes);
            }
        }

        public void Dispose()
        {
            if (timeoutTimer != null)
            {
                TimeoutTimer_Stop();
                timeoutTimer.Elapsed -= TimeoutTimer_Elapsed;
                timeoutTimer.Dispose();
                timeoutTimer = null;
            }

            if (port != null)
            {
                Stop();
                port.DataReceived -= SerialPort_DataReceived;
                port.Dispose();
                port = null;
            }

            TEVENT.Unsubscribe(ref PortOpened);
            TEVENT.Unsubscribe(ref DataReceived);
            TEVENT.Unsubscribe(ref DataSent);
            TEVENT.Unsubscribe(ref Connected);
        }

        public void Start()
        {
            try
            {
                OnConnected(false);

                if (port != null)
                {
                    port.PortName = PortName;
                    port.BaudRate = BaudRate;
                    port.DataBits = DataBits;
                    port.StopBits = StopBits;
                    port.Parity = Parity;
                    port.Open();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Stop()
        {
            try
            {
                if (port == null)
                    return;

                if (port.IsOpen)
                {
                    port.DiscardInBuffer();
                    port.DiscardOutBuffer();
                }
                Task.Factory.StartNew(() => port?.Close()).Wait();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Send(byte[] bytes)
        {
            if (port == null || bytes == null || bytes.Length <= 0)
                return;

            try
            {
                if (port.IsOpen)
                {
                    presentBytes = bytes;

                    var data = new List<byte>();
                    data.Add(Head2);
                    data.AddRange(bytes);
                    data.Add(Tail2);

                    var data2 = data.ToArray();

                    port?.Write(data2, 0, data2.Length);
                    OnDataSent(bytes);

                    TimeoutTimer_Start();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                TimeoutTimer_Stop();
                OnConnected(true);

                var port = sender as SerialPort;
                if (port == null || port.BytesToRead < 1)
                    return;
                var bytes = new byte[port.BytesToRead];
                port.Read(bytes, 0, bytes.Length);
                readBuffer.AddRange(bytes);

                var content = readBuffer;
                if (content != null && content.Contains(Head2) && content.Contains(Tail2))
                {
                    var splited = SplitString(ref content, Head2, Tail2);
                    if (splited?.Count > 0)
                    {
                        for (int i = 0; i < splited?.Count; i++)
                        {
                            if (splited[i] != null)
                                OnDataReceived(splited[i]);
                        }
                        if (content.Count > 0 && content[0] == Head2)
                            readBuffer = content;
                        else
                            readBuffer.Clear();
                    }
                    else
                    {
                        if (content.Count > 0 && content[0] == Head2)
                            readBuffer = content;
                        else
                            readBuffer.Clear();
                        TimeoutTimer_Start();
                    }
                }
                else
                {
                    if (content.Count > 0 && content[0] == Head2)
                        readBuffer = content;
                    else
                        readBuffer.Clear();
                    TimeoutTimer_Start();
                }
            }
            catch (Exception ex)
            {
                readBuffer.Clear();
                throw ex;
            }
        }

        private List<byte[]> SplitString(ref List<byte> src, byte stx, byte etx)
        {
            try
            {
                if (src == null)
                    return null;

                var list = new List<byte[]>();

                while (src.Count > 0)
                {
                    var sti = src.IndexOf(stx);
                    var eti = src.IndexOf(etx);
                    var stiLast = sti + 1;
                    var etiLast = eti + 1;

                    if (sti > -1 && eti > -1 && sti < eti)
                    {
                        var substr = src.Skip(stiLast).Take(eti - stiLast).ToArray();
                        list.Add(substr);

                        src = src.Skip(etiLast).ToList();
                    }
                    else break;
                }

                return list;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
