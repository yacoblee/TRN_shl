using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Timers;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace TsmSerialPort
{
    /// <summary>
    /// 문제가 생기면 포트를 끊고 5초 후에 포트를 다시 연다.
    /// 무조건 최신 데이터만 받고 수신 버퍼를 초기화한다.
    /// </summary>
    public class TSerialPort1 : IDisposable
    {
        #region Events

        public event TEvent<string> Received;
        protected virtual void OnReceived( string msg )
        {
            Received?.BeginInvoke( this, msg, new AsyncCallback((ar) =>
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
            //tserialPort1Logger?.Info( $"Received => {msg}" );
        }

        public event TEvent<string> Sent;
        protected void OnSent( string msg )
        {
            Sent?.BeginInvoke( this, msg, new AsyncCallback((ar) =>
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
            //tserialPort1Logger?.Info( $"Sent => {msg}" );
        }

        public event TEvent<bool> PortOpened;
        protected virtual void OnPortOpened( bool isOpen )
        {
            if( IsOpen != isOpen )
            {
                IsOpen = isOpen;

                PortOpened?.BeginInvoke( this, IsOpen, new AsyncCallback((ar) =>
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
                //tserialPort1Logger?.Info( $"PortOpened => {IsOpen}" );
            }
        }

        #endregion

        #region Private Variables
        private int ReopenInterval;
        private SerialPort _SerialPort;
        private string ReceiveBuffer;
        private System.Timers.Timer OpenCheckTimer;
        private System.Timers.Timer ReopenTimer;
        #endregion

        public string Head { get; set; } = "";
        public string Tail { get; set; } = "";
        public bool IsOpen { get; private set; } = false;

        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 19200;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;
        public Parity Parity { get; set; } = Parity.Even;

        public TSerialPort1( string head, string tail, int reopenInterval = 5000/*, NLogger4 log = null*/ )
        {
            Head = head;
            Tail = tail;
            ReopenInterval = reopenInterval;
            //if(log != null)
            //{
                //tserialPort1Logger = log;
            //}
            //else
            //{
                //tserialPort1Logger = new NLogger4("TSerialPort");
            //}
        }

        private void OpenCheckTimer_Elapsed( object sender, ElapsedEventArgs e )
        {
            if( _SerialPort?.IsOpen == true )
            {
                OnPortOpened( true );
            }
            else
            {
                OnPortOpened( false );

                if( ReopenTimer == null )
                {
                    ReopenTimer = new System.Timers.Timer( ReopenInterval );
                    ReopenTimer.AutoReset = false;
                    ReopenTimer.Elapsed += ReopenTimer_Elapsed;
                }
                ReopenTimer.Start();
            }
        }

        private void ReopenTimer_Elapsed( object sender, ElapsedEventArgs e )
        {
            Stop();
            Start( PortName, BaudRate, DataBits, StopBits, Parity );
        }

        public void Start( string portName, int baudRate = 19200, int dataBits = 8, StopBits stopBits = StopBits.One, Parity parity = Parity.Even )
        {
            if( string.IsNullOrEmpty( portName ) )
                return;

            PortName = portName;
            BaudRate = baudRate;
            DataBits = dataBits;
            StopBits = stopBits;
            Parity = parity;

            Stop();

            if( _SerialPort == null )
            {
                _SerialPort = new SerialPort( PortName, BaudRate, Parity, DataBits, StopBits );
                _SerialPort.DataReceived += _SerialPort_DataReceived;
            }

            try
            {
                _SerialPort.Open();
            }
            catch( Exception  )
            {
                //tserialPort1Logger?.Error( ex );
            }

            if( OpenCheckTimer == null )
            {
                OpenCheckTimer = new System.Timers.Timer( 1000 );
                OpenCheckTimer.Elapsed += OpenCheckTimer_Elapsed;
                OpenCheckTimer.Start();
            }
        }

        public void Stop()
        {
            if( OpenCheckTimer != null )
            {
                OpenCheckTimer.Stop();
                OpenCheckTimer.Elapsed -= OpenCheckTimer_Elapsed;
                OpenCheckTimer.Dispose();
                OpenCheckTimer = null;
            }

            if( _SerialPort != null )
            {
                if(_SerialPort.IsOpen)
                {
                    _SerialPort.DiscardInBuffer();
                    _SerialPort.DiscardOutBuffer();
                    Task.Factory.StartNew(()=>_SerialPort?.Close())?.Wait();
                }
                OnPortOpened( false );

                _SerialPort.DataReceived -= _SerialPort_DataReceived;
                _SerialPort.Dispose();
                _SerialPort = null;
            }
        }

        public void Send( string message )
        {
            if( string.IsNullOrEmpty( message ) )
                return;

            if( _SerialPort?.IsOpen == true )
            {
                var msg = Head + message + Tail;
                _SerialPort?.Write( msg );
                OnSent( msg );
            }
        }

        private void _SerialPort_DataReceived( object sender, SerialDataReceivedEventArgs e )
        {
            try
            {
                ReceiveBuffer += _SerialPort.ReadExisting();
                //tserialPort1Logger?.Info( $"ReceiveBuffer => {ReceiveBuffer}" );

                var isHeadNull = string.IsNullOrEmpty( Head );
                var isTailNull = string.IsNullOrEmpty( Tail );

                if( string.IsNullOrEmpty( ReceiveBuffer ) )
                    return;

                var data = "";
                while (true)
                {
                    var stxIdx = ReceiveBuffer.IndexOf(Head);
                    var etxIdx = ReceiveBuffer.IndexOf(Tail);

                    var headExists = isHeadNull ? true : stxIdx > -1;
                    var tailExists = isTailNull ? true : etxIdx > -1;

                    if (headExists && tailExists)
                    {
                        data = ReceiveBuffer.Substring(Head, Tail);
                        ReceiveBuffer = ReceiveBuffer.Remove(Head, Tail);
                    }
                    else
                    {
                        ReceiveBuffer = "";
                        break;
                    }
                }
                
                OnReceived(data);
            }
            catch( Exception ex )
            {
                //tserialPort1Logger?.Error( ex );
            }
        }

        #region Finalize & Dispose
        bool _Disposed = false;

        ~TSerialPort1()
        {
            Dispose( false );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected void Dispose( bool disposing )
        {
            if( _Disposed )
                return;

            if( disposing )
            {
                // Managed
                Stop();
            }
            // Unmanaged
            TEVENT.Unsubscribe( ref Received );
            TEVENT.Unsubscribe( ref Sent );
            TEVENT.Unsubscribe( ref PortOpened );

            _Disposed = true;
        }
        #endregion
    }
}
