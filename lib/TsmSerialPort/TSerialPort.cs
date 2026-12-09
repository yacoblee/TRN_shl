using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Timers;
using TsmReference;

namespace TsmSerialPort
{
    /// <summary>
    /// 문제가 생기면 포트를 끊고 5초 후에 포트를 다시 연다.
    /// </summary>
    public class TSerialPort : IDisposable
    {
        #region Events

        public event TEvent<string> Received;
        protected virtual void OnReceived(string msg)
        {
            Received?.Invoke(this, msg);
        }
        private void ReceivedCallback(IAsyncResult ar)
        {
            var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
            var caller = result?.AsyncDelegate as TEvent<string>;
            caller?.EndInvoke(ar);
        }

        public event TEvent<string> Sent;
        protected void OnSent(string msg)
        {
            Sent?.Invoke(this, msg);
        }
        private void SentCallback(IAsyncResult ar)
        {
            var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
            var caller = result?.AsyncDelegate as TEvent<string>;
            caller?.EndInvoke(ar);
        }

        public event TEvent<bool> PortOpened;
        protected virtual void OnPortOpened(bool isOpen)
        {
            if (IsOpen != isOpen)
            {
                IsOpen = isOpen;
                PortOpened?.Invoke(this, isOpen);
            }
        }
        private void PortOpenedCallback(IAsyncResult ar)
        {
            var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
            var caller = result?.AsyncDelegate as TEvent<bool>;
            caller?.EndInvoke(ar);
        }

        #endregion

        #region Private Variables
        private SerialPort _SerialPort;
        private string ReceiveBuffer;
        private System.Timers.Timer OpenCheckTimer;
        private System.Timers.Timer ReopenTimer;
        #endregion

        public string Head { get; set; } = "";
        public string Tail { get; set; } = "";
        public bool? IsOpen { get; private set; }

        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 19200;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;
        public Parity Parity { get; set; } = Parity.Even;

        public TSerialPort()
        {
            InitVariables();

            OpenCheckTimer_Initial();
            ReopenTimer_Initial();
            SerialPort_Initial();
        }
        public TSerialPort(string head, string tail, NLogger5 log = null)
        {
            InitVariables();

            Head = head;
            Tail = tail;

            OpenCheckTimer_Initial();
            ReopenTimer_Initial();
            SerialPort_Initial();
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void InitVariables()
        {
            IsOpen = null;
        }

        public void Start()
        {
            try
            {
                SerialPort_Open();
            }
            catch (Exception ex)
            {
                //throw ex;
            }
            finally
            {
                OpenCheckTimer_Start(1000);
            }
        }
        public void Start(string portName, int baudRate = 19200, int dataBits = 8, StopBits stopBits = StopBits.One, Parity parity = Parity.Even)
        {
            if (string.IsNullOrEmpty(portName))
                return;

            PortName = portName;
            BaudRate = baudRate;
            DataBits = dataBits;
            StopBits = stopBits;
            Parity = parity;

            try
            {
                SerialPort_Open();
            }
            catch (Exception ex)
            {
                //throw ex;
            }
            finally
            {
                OpenCheckTimer_Start(1000);
            }
        }
        public void Stop()
        {
            try
            {
                ReopenTimer?.Stop();
                OpenCheckTimer?.Stop();

                DiscardBuffer();
                Task.Factory.StartNew(() => _SerialPort?.Close())?.Wait();

                OnPortOpened(false);
            }
            catch (Exception ex)
            {
                //throw ex;
            }
        }

        public void DiscardBuffer()
        {
            try
            {
                if (_SerialPort?.IsOpen ?? false)
                {
                    _SerialPort.DiscardInBuffer();
                    _SerialPort.DiscardOutBuffer();
                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }
        }
        public void Send(string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            if (_SerialPort?.IsOpen == true)
            {
                var msg = Head + message + Tail;
                _SerialPort?.Write(msg);
                OnSent(msg);
            }
        }

        private void OpenCheckTimer_Initial()
        {
            if (OpenCheckTimer == null)
            {
                OpenCheckTimer = new System.Timers.Timer();
                OpenCheckTimer.Elapsed += OpenCheckTimer_Elapsed;
            }
        }
        private void OpenCheckTimer_Dispose()
        {
            if (OpenCheckTimer != null)
            {
                OpenCheckTimer.Stop();
                OpenCheckTimer.Elapsed -= OpenCheckTimer_Elapsed;
                OpenCheckTimer.Dispose();
                OpenCheckTimer = null;
            }
        }
        private void OpenCheckTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_SerialPort?.IsOpen == true)
            {
                OnPortOpened(true);
            }
            else
            {
                OnPortOpened(false);
                ReopenTimer_Start();
            }
        }
        private void OpenCheckTimer_Start(int interval)
        {
            if (OpenCheckTimer != null)
            {
                OpenCheckTimer.Interval = interval;
                OpenCheckTimer.Start();
            }
        }

        private void ReopenTimer_Initial()
        {
            if (ReopenTimer == null)
            {
                ReopenTimer = new System.Timers.Timer();
                ReopenTimer.AutoReset = false;
                ReopenTimer.Interval = 5000;
                ReopenTimer.Elapsed += ReopenTimer_Elapsed;
            }
        }
        private void ReopenTimer_Dispose()
        {
            if (ReopenTimer != null)
            {
                ReopenTimer.Stop();
                ReopenTimer.Elapsed -= ReopenTimer_Elapsed;
                ReopenTimer.Dispose();
                ReopenTimer = null;
            }
        }
        private void ReopenTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            Stop();

            Start(PortName, BaudRate, DataBits, StopBits, Parity);
        }
        private void ReopenTimer_Start()
        {
            if (ReopenTimer != null)
            {
                ReopenTimer.Enabled = true;
            }
        }

        private void SerialPort_Initial()
        {
            if (_SerialPort == null)
            {
                _SerialPort = new SerialPort();
                _SerialPort.DataReceived += SerialPort_DataReceived;
            }
        }
        private void SerialPort_Dispose()
        {
            if (_SerialPort != null)
            {
                if (_SerialPort.IsOpen)
                {
                    DiscardBuffer();
                    Task.Factory.StartNew(() => _SerialPort?.Close())?.Wait();
                    OnPortOpened(false);
                }

                _SerialPort.DataReceived -= SerialPort_DataReceived;
                _SerialPort.Dispose();
                _SerialPort = null;

            }
        }
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                ReceiveBuffer += _SerialPort.ReadExisting();

                var isHeaderNull = string.IsNullOrEmpty(Head);
                var isTerminaterNull = string.IsNullOrEmpty(Tail);

                if (string.IsNullOrEmpty(ReceiveBuffer))
                    return;

                var stxIdx = ReceiveBuffer.IndexOf(Head);
                var etxIdx = ReceiveBuffer.IndexOf(Tail);

                var headerExists = isHeaderNull ? true : stxIdx > -1;
                var terminaterExists = isTerminaterNull ? true : etxIdx > -1;

                if (headerExists && terminaterExists)
                {
                    var dst = ReceiveBuffer.Substring(Head, Tail);
                    ReceiveBuffer = ReceiveBuffer.Remove(Head, Tail);
                    OnReceived(dst);
                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }
        }
        private void SerialPort_Open()
        {
            if (_SerialPort != null)
            {
                _SerialPort.PortName = PortName;
                _SerialPort.BaudRate = BaudRate;
                _SerialPort.Parity = Parity;
                _SerialPort.DataBits = DataBits;
                _SerialPort.StopBits = StopBits;

                _SerialPort.Open();
            }
        }

        #region Finalize & Dispose
        bool _Disposed = false;

        ~TSerialPort()
        {
            Dispose(false);
        }

        protected void Dispose(bool disposing)
        {
            if (_Disposed)
                return;

            if (disposing)
            {
                // Managed
                ReopenTimer_Dispose();
                OpenCheckTimer_Dispose();
                SerialPort_Dispose();
            }
            // Unmanaged
            TEVENT.Unsubscribe(ref Received);
            TEVENT.Unsubscribe(ref Sent);
            TEVENT.Unsubscribe(ref PortOpened);

            _Disposed = true;
        }
        #endregion
    }
}
