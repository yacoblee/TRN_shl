using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using TsmReference;
using TsmReference.Interfaces;
using TsmSerialPort;
using System.Runtime.Remoting.Messaging;

namespace CognexScanner
{
    public class CognexSerialPort
    {
        public event TEvent<bool> PortOpened;
        public event TEvent<string> MessageReceived;
        public event TEvent<string> MessageSent;

        public event TEvent<bool> Disconnected;
        protected virtual void OnDisconnected(bool disconnected)
        {
            if (IsDisconnected != disconnected)
            {
                IsDisconnected = disconnected;
                Disconnected?.Invoke(this, disconnected);
            }
        }
        public bool IsDisconnected { get; set; } = true;



        private TsmSerialPort.TSerialPort tSerialPort;

        private System.Timers.Timer disconnectedTimer;

        private int _baudRate = 115200;
        private Parity _parity = Parity.None;
        private int _dataBits = 8;
        private StopBits _stopBits = StopBits.One;

        private string _header;
        private string _terminator;

        public string PortName { get; set; }

        public bool IsPortOpened { get; set; }

        public CognexSerialPort(string portName, int baudrate = 115200, Parity parity = Parity.None, int databits = 8, StopBits stopbits = StopBits.One, string header = "", string terminator = "\r\n")
        {
            PortName = portName;
            _baudRate = baudrate;
            _parity = parity;
            _dataBits = databits;
            _stopBits = stopbits;

            _header = header;
            _terminator = terminator;
        }

        public void Dispose()
        {
            Stop();

            TEVENT.Unsubscribe(ref PortOpened);
            TEVENT.Unsubscribe(ref MessageReceived);
            TEVENT.Unsubscribe(ref MessageSent);
            TEVENT.Unsubscribe(ref Disconnected);
        }

        public void Start()
        {
            InitializeDisconnectedTimer();

            if (tSerialPort == null)
            {
                tSerialPort = new TsmSerialPort.TSerialPort(_header, _terminator);

                tSerialPort.PortOpened += SerialPort_PortOpened;
                tSerialPort.Received += SerialPort_Received;
                tSerialPort.Sent += SerialPort_Sent;
            }

            tSerialPort?.Start(PortName, _baudRate, _dataBits, _stopBits, _parity);
        }

        public void Stop()
        {
            DisposeDisconnectedTimer();

            if (tSerialPort != null)
            {
                tSerialPort.Stop();

                tSerialPort.PortOpened -= SerialPort_PortOpened;
                tSerialPort.Received -= SerialPort_Received;
                tSerialPort.Sent -= SerialPort_Sent;

                tSerialPort.Dispose();
                tSerialPort = null;
            }
        }

        public void DoScan()
        {
            tSerialPort?.Send("+");
        }

        private void SerialPort_Sent(object s, string msg)
        {
            OnMessageSent(msg);

            disconnectedTimer?.Start();
        }

        private void OnMessageSent(string msg)
        {
            MessageSent?.BeginInvoke(this, msg, new AsyncCallback(MessageSentCallback), null);
        }
        private void MessageSentCallback(IAsyncResult ar)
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
        }

        private void SerialPort_Received(object s, string msg)
        {
            if (string.IsNullOrEmpty(msg))
                return;

            disconnectedTimer?.Stop();
            OnDisconnected(false);

            if (msg != "+")
            {
                OnMessageReceived(msg);
            }
        }

        private void OnMessageReceived(string msg)
        {
            MessageReceived?.BeginInvoke(this, msg, new AsyncCallback(MessageReceivedCallback), null);
        }
        private void MessageReceivedCallback(IAsyncResult ar)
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
        }

        private void SerialPort_PortOpened(object s, bool opened)
        {
            var msg = opened ? "[OPEN]" : "[CLOSE]";

            IsPortOpened = opened;

            OnPortOpened(opened);
        }

        private void OnPortOpened(bool opened)
        {
            PortOpened?.BeginInvoke(this, opened, new AsyncCallback(PortOpenedCallback), null);
        }
        private void PortOpenedCallback(IAsyncResult ar)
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
        }

        private void InitializeDisconnectedTimer()
        {
            if (disconnectedTimer == null)
            {
                disconnectedTimer = new System.Timers.Timer();

                disconnectedTimer.AutoReset = false;
                disconnectedTimer.Interval = 3000;
                disconnectedTimer.Elapsed += DisconnectedTimer_Elapsed;
            }
        }

        private void DisposeDisconnectedTimer()
        {
            if (disconnectedTimer != null)
            {
                disconnectedTimer.Stop();

                disconnectedTimer.Elapsed -= DisconnectedTimer_Elapsed;
                disconnectedTimer.Dispose();
                disconnectedTimer = null;
            }
        }

        private void DisconnectedTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            OnDisconnected(true);
        }

    }
}
