using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Timers;
using TsmReference;
using TsmReference.Interfaces;
using TsmSerialPort;
using System.Runtime.Remoting.Messaging;

namespace BannerScanner
{
    public class BannerSerialPort : IScanner
    {
        //private readonly NLogger<BannerSerialPort> BannerSerialPortLogger = NLogger<BannerSerialPort>.GetLogger( "Banner" );

        public event TEvent<bool> PortOpened;
        public event TEvent<string> MessageReceived;
        public event TEvent<string> MessageSent;

        private readonly object sendingLocker = new object();
        private TsmSerialPort.TSerialPort tSerialPort;
        private Timer timeoutTimer;

        private int msgSequence = 0;
        private bool goNextCommand = false;

        private readonly string _portName;
        private readonly int _baudRate = 19200;
        private readonly Parity _parity = Parity.Even;
        private readonly int _dataBits = 8;
        private readonly StopBits _stopBits = StopBits.One;

        private readonly string _header;
        private readonly string _terminator;

        public BannerSerialPort(string portName, int baudrate = 19200, Parity parity = Parity.Even, int databits = 8, StopBits stopbits = StopBits.One, string header = "", string terminator = "\r\n")
        {
            _portName = portName;
            _baudRate = baudrate;
            _parity = parity;
            _dataBits = databits;
            _stopBits = stopbits;

            _header = header;
            _terminator = terminator;
        }

        public void Init()
        {
            if (tSerialPort == null)
            {
                tSerialPort = new TsmSerialPort.TSerialPort(_header, _terminator);
                tSerialPort.PortOpened += SerialPort_PortOpened;
                tSerialPort.Received += SerialPort_Received;
                tSerialPort.Sent += SerialPort_Sent;
            }
            if (timeoutTimer == null)
            {
                timeoutTimer = new Timer(3000);
                timeoutTimer.AutoReset = false;
                timeoutTimer.Elapsed += TimeoutTimer_Elapsed;
            }
        }

        public void Dispose()
        {
            Stop();

            if (timeoutTimer != null)
            {
                timeoutTimer.Stop();
                timeoutTimer.Dispose();
                timeoutTimer = null;
            }
            if (tSerialPort != null)
            {
                tSerialPort.Dispose();
                tSerialPort = null;
            }

            TEVENT.Unsubscribe(ref PortOpened);
            TEVENT.Unsubscribe(ref MessageReceived);
            TEVENT.Unsubscribe(ref MessageSent);
        }

        public void StartNew()
        {
            tSerialPort?.Start(_portName, _baudRate, _dataBits, _stopBits, _parity);
        }

        public void Stop()
        {
            tSerialPort?.Stop();
            System.Threading.Thread.Sleep(500);
        }

        public async void DoScan()
        {
            await Task.Factory.StartNew(() =>
           {
               lock (sendingLocker)
               {
                   M1_IssueTriggerCommand();
                   while (!goNextCommand)
                   {
                       System.Threading.Thread.Sleep(100);
                        //BannerSerialPortLogger.Info( "Waiting M1 Reply" );
                    }
                   goNextCommand = false;
               }
           });

            await Task.Factory.StartNew(() =>
           {
               lock (sendingLocker)
               {
                   M2_CheckInspectionPassed();
                   while (!goNextCommand)
                   {
                       System.Threading.Thread.Sleep(100);
                   }
                   goNextCommand = false;
               }
           });


            await Task.Factory.StartNew(() =>
           {
               lock (sendingLocker)
               {
                   M3_GetBarcodeData();
                   while (!goNextCommand)
                   {
                       System.Threading.Thread.Sleep(100);
                   }
                   goNextCommand = false;
               }
           });
        }



        private void TimeoutTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            //BannerSerialPortLogger.Info( "[Timeout]" );

            msgSequence = 0;
            goNextCommand = false;

            Stop();
            StartNew();
        }

        private void SerialPort_Sent(object s, string msg)
        {
            //BannerSerialPortLogger.Info( $"[S] {msg}" );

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
            try
            {
                if (string.IsNullOrEmpty(msg))
                    return;

                //BannerSerialPortLogger.Info( $"[R] {msg}" );

                switch (msgSequence)
                {
                    case 0:
                        if (msg.StartsWith("OK"))
                        {
                            timeoutTimer?.Stop();

                            msgSequence++;
                            goNextCommand = true;
                        }
                        break;

                    case 1:
                        if (msg.StartsWith("OK"))
                        {
                            timeoutTimer?.Stop();

                            msgSequence++;
                        }
                        break;

                    case 2:
                        if (msg.StartsWith("Pass"))
                        {
                            timeoutTimer?.Stop();

                            msgSequence++;
                            goNextCommand = true;
                        }
                        else if (msg.StartsWith("Fail"))
                        {
                            timeoutTimer?.Stop();
                        }
                        else if (msg.StartsWith("Idle"))
                        {
                            timeoutTimer?.Stop();
                        }
                        break;

                    case 3:
                        if (msg.StartsWith("OK"))
                        {
                            timeoutTimer?.Stop();

                            msgSequence++;
                        }
                        break;

                    case 4:
                        if (msg.StartsWith("\""))
                        {
                            timeoutTimer?.Stop();

                            msgSequence = 0;
                            var msg1 = msg.RemoveFirst().RemoveLast();
                            OnMessageReceived(msg1);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                //BannerSerialPortLogger.Error( ex );
            }
        }

        private void OnMessageReceived(string msg1)
        {
            MessageReceived?.BeginInvoke(this, msg1, new AsyncCallback(MessageReceivedCallback), null);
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
            if (!opened)
            {
                msgSequence = 0;
                goNextCommand = false;
            }

            var msg = opened ? "[OPEN]" : "[CLOSE]";
            //BannerSerialPortLogger.Info( $"{msg}" );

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


        private void M1_IssueTriggerCommand()
        {
            tSerialPort?.Send("do trigger");
            //BannerSerialPortLogger.Info( "[S] do trigger" );

            timeoutTimer?.Start();
        }

        private void M2_CheckInspectionPassed()
        {
            tSerialPort?.Send("get inspection status");
            //BannerSerialPortLogger.Info( "[S] get inspection status" );

            timeoutTimer?.Start();
        }

        private void M3_GetBarcodeData()
        {
            tSerialPort?.Send("get bcr_result data");
            //BannerSerialPortLogger.Info( "[S] get bcr_result data" );

            timeoutTimer?.Start();
        }
    }
}
