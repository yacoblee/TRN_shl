using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using TsmReference;
using TsmReference.Interfaces;
using TsmSerialPort;
using System.Runtime.Remoting.Messaging;

namespace MicroscanScanner
{
    public class MicroscanSerialPort : IScanner
    {
        public event TEvent<bool>   PortOpened;
        public event TEvent<string> MessageReceived;
        public event TEvent<string> MessageSent;

        //private readonly NLogger<MicroscanSerialPort> MicroscanSerialPortLogger = NLogger<MicroscanSerialPort>.GetLogger( "Microscan" );

        private TsmSerialPort.TSerialPort tSerialPort;

        private readonly string _portName;
        private readonly int _baudRate = 19200;
        private readonly Parity _parity = Parity.Even;
        private readonly int _dataBits = 8;
        private readonly StopBits _stopBits = StopBits.One;

        private readonly string _header;
        private readonly string _terminator;

        public MicroscanSerialPort( string portName, int baudrate = 19200, Parity parity = Parity.Even, int databits = 8, StopBits stopbits = StopBits.One, string header = "", string terminator = "\r" )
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
            if( tSerialPort == null )
            {
                tSerialPort = new TsmSerialPort.TSerialPort( _header, _terminator );
                tSerialPort.PortOpened += SerialPort_PortOpened;
                tSerialPort.Received += SerialPort_Received;
                tSerialPort.Sent += SerialPort_Sent;
            }
        }

        public void Dispose()
        {
            Stop();

            if( tSerialPort != null )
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
            tSerialPort?.Start( _portName, _baudRate, _dataBits, _stopBits, _parity );
        }

        public void Stop()
        {
            tSerialPort?.Stop();
        }

        public void DoScan()
        {
            tSerialPort?.Send( "<S>" );
        }


        private void SerialPort_Sent( object s, string msg )
        {
            //MicroscanSerialPortLogger.Info( $"[S] {msg}" );

            MessageSent?.BeginInvoke( this, msg, new AsyncCallback(MessageSentCallback), null);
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

        private void SerialPort_Received( object s, string msg )
        {
            if( string.IsNullOrEmpty( msg ) )
                return;

            //MicroscanSerialPortLogger.Info( $"[R] {msg}" );

            MessageReceived?.BeginInvoke( this, msg, new AsyncCallback(MessageReceivedCallback), null);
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

        private void SerialPort_PortOpened( object s, bool opened )
        {
            var msg = opened ? "[OPEN]" : "[CLOSE]";
            //MicroscanSerialPortLogger.Info( $"{msg}" );

            PortOpened?.BeginInvoke( this, opened, new AsyncCallback(PortOpenedCallback), null);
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
    }
}
