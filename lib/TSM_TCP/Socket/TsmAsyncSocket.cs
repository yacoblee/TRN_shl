using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Timers;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using TsmReference;

namespace TsmTCP
{
    public class TsmAsyncSocket
    {
        //private readonly NLogger<TsmAsyncSocket> TsmAsyncSocketLogger = NLogger<TsmAsyncSocket>.GetLogger(@"TsmTCP\TsmAsyncSocket");

        public event EventHandler<DataEventArgs> MsgReceived;
        public event EventHandler<DataEventArgs> MsgSent;
        public event EventHandler<AddressEventArgs> SocketConnected;
        public event EventHandler<AddressEventArgs> SocketClosed;

        public enum MODE { SERVER, CLIENT };
        public MODE Mode
        {
            get { return _mode; }
        }
        public bool IsStopState
        {
            get { return _stoped; }
        }
        public bool IsReceiveState
        {
            get { return _receiving; }
        }
        public string IP
        {
            get { return _ip; }
            set { _ip = value; }
        }
        public int PORT
        {
            get { return _port; }
            set { _port = value; }
        }
        public bool UseKeepAlive
        {
            get { return _UseKeepAlive; }
            set { _UseKeepAlive = value; }
        }

        private const int RECEIVE_SIZE = 4096;
        private const string closeMsg = "{Close}";
        private const string ackMsg = "{ACK}";
        private const string nackMsg = "{NACK}";
        private const string _keepAliveMsg = "{KeepAlive}";

        private MODE _mode = MODE.CLIENT;
        private bool _stoped = true;
        private bool _receiving = false;
        private string _ip;
        private int _port;
        private bool _UseKeepAlive = false;
        private Socket _Socket = null;
        private string oldSndMsg = string.Empty;
        private string currentSndMsg = string.Empty;
        private bool SENDING_CLOSE = true;
        private System.Threading.Timer _KeepAliveTimer;// = new System.Timers.Timer();
        private System.Threading.Timer _ConnectionTimer;// = new System.Timers.Timer();

        private string msgBuffer = string.Empty;

        public TsmAsyncSocket( bool useKeepAlive = false )
        {
            _UseKeepAlive = useKeepAlive;
            Initialize();
        }
        // FOR SERVER.
        public TsmAsyncSocket( Socket socket, bool sendingClose, bool useKeepAlive = false )
        {
            _UseKeepAlive = useKeepAlive;
            _mode = MODE.SERVER;
            // this do NOT send the "{Close}" message when the socket closing.
            SENDING_CLOSE = sendingClose;

            Initialize( socket );

            string[] ip = socket.RemoteEndPoint.ToString().Split( ':' );
            _ip = ip[0];
        }
        // FOR CLIENT.
        public TsmAsyncSocket( string ip, int port, bool sendingClose, bool useKeepAlive = false )
        {
            _UseKeepAlive = useKeepAlive;
            _mode = MODE.CLIENT;
            SENDING_CLOSE = sendingClose;

            Initialize();

            _ip = ip;
            _port = port;
        }

        public void OpenSocket()
        {
            _receiving = true;

            Receive();

            //_KeepAliveTimer?.Start();
            _KeepAliveTimer_Start();
        }
        public void StartSocket()
        {
            if( !_stoped )
                StopSocket();

            //_ConnectionTimer?.Start();
            _ConnectionTimer_Start();
            //_KeepAliveTimer?.Start();
            _KeepAliveTimer_Start();

            _stoped = false;
        }
        public void StopSocket()
        {
            //_ConnectionTimer?.Stop();
            _ConnectionTimer_Stop();
            //_KeepAliveTimer?.Stop();
            _KeepAliveTimer_Stop();

            _receiving = false;

            DisposeSocket();

            _stoped = true;
        }
        public void Send( string message )
        {
            if( string.IsNullOrEmpty( message ) )
                return;

            switch( message )
            {
                case closeMsg:
                    break;
                case _keepAliveMsg:
                    break;
                case ackMsg:
                    break;
                case nackMsg:
                    break;
                default:
                    this.oldSndMsg = this.currentSndMsg;
                    this.currentSndMsg = message;
                    break;
            }

            var ao = new TsmMessageBuffer( _Socket, message );
            //if( ao.IsValidity )
            {
                try
                {
                    if( _Socket.Connected )
                    {
                        if( ao.Buffer.Length < 1024 )
                        {
                            _Socket?.BeginSend( ao.Buffer, 0, ao.Buffer.Length, SocketFlags.None, new AsyncCallback( SendAsyncCallback ), ao );
                        }
                        else
                        {
                            int loop = ao.Buffer.Length / 1024;
                            int remain = ao.Buffer.Length % 1024;
                            int offset = 0;

                            for( int i = 0; i < loop; i++ )
                            {
                                _Socket?.BeginSend( ao.Buffer, offset, 1024, SocketFlags.None, new AsyncCallback( SendAsyncCallback ), ao );
                                offset += 1024;
                            }
                            if( remain > 0 )
                            {
                                _Socket?.BeginSend( ao.Buffer, offset, remain, SocketFlags.None, new AsyncCallback( SendAsyncCallback ), ao );
                            }
                        }
                    }
                    else
                    {
                        SocketErrorHandler();
                    }
                }
                catch( SocketException se )
                {
                    switch( se.SocketErrorCode )
                    {
                        case SocketError.ConnectionReset:
                            SocketErrorHandler();
                            break;

                        case SocketError.NotConnected:
                            //SocketErrorHandler();
                            break;

                        case SocketError.Disconnecting:
                            //SocketErrorHandler();
                            break;
                    }
                }
                catch( ObjectDisposedException )
                {
                    SocketErrorHandler();
                }
                catch( NullReferenceException )
                {
                    SocketErrorHandler();
                }
            }
        }

        private void Initialize( Socket socket = null )
        {
            _ip = string.Empty;
            _port = 0;

            _Socket = socket;

            //_ConnectionTimer.Interval = 1000;
            //_ConnectionTimer.Elapsed += ( s, e ) => { Connect(); };

            //_KeepAliveTimer.Interval = 3000;
            //_KeepAliveTimer.Elapsed += (s, e) => {
            //    //lock( _LockKeepAlive ) {
            //        if( !(_Socket?.Connected ?? false) )
            //            SocketErrorHandler();
            //        else {
            //            if( _UseKeepAlive ) Send( _keepAliveMsg );
            //        }
            //    //}
            //};
        }
        private void _ConnectionTimer_Start()
        {
            _ConnectionTimer_Stop();

            _ConnectionTimer = new System.Threading.Timer( _ConnectionTimer_Callback );
            _ConnectionTimer.Change( 1000, 1000 );
        }
        private void _ConnectionTimer_Stop()
        {
            if( _ConnectionTimer == null )
                return;
            _ConnectionTimer.Dispose();
            _ConnectionTimer = null;
        }
        private void _ConnectionTimer_Callback( object state )
        {
            Connect();
        }
        private void _KeepAliveTimer_Start()
        {
            _KeepAliveTimer_Stop();

            _KeepAliveTimer = new System.Threading.Timer( _KeepAliveTimer_Callback );
            _KeepAliveTimer.Change( 3000, 3000 );
        }
        private void _KeepAliveTimer_Stop()
        {
            if( _KeepAliveTimer == null )
                return;
            _KeepAliveTimer.Dispose();
            _KeepAliveTimer = null;
        }
        private void _KeepAliveTimer_Callback( object state )
        {
            if( !( _Socket?.Connected ?? false ) )
            {
                SocketErrorHandler();
            }
            else
            {
                if( _UseKeepAlive ) Send( _keepAliveMsg );
            }
        }
        private void DisposeSocket()
        {
            if( SENDING_CLOSE && ( _Socket?.Connected ?? false ) )
                Send( "{Close}" );

            if( _Socket?.Connected ?? false )
                _Socket?.Shutdown( SocketShutdown.Both );

            _Socket?.Close();
            _Socket?.Dispose();
            _Socket = null;

            SocketClosed?.Invoke( this, new AddressEventArgs( _ip, _port, false ) );
        }
        private void Connect()
        {
            try
            {
                _Socket = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP );

                IPEndPoint ipep = new IPEndPoint(IPAddress.Parse(_ip), _port);
                _Socket.BeginConnect( ipep, new AsyncCallback( ConnectAsyncCallback ), _Socket );
            }
            catch
            {
                return;
            }
        }
        private void ConnectAsyncCallback( IAsyncResult ar )
        {
            try
            {
                Socket socket = ar.AsyncState as Socket;
                socket.EndConnect( ar );

                //_ConnectionTimer.Stop();
                _ConnectionTimer_Stop();

                SocketConnected?.Invoke( this, new AddressEventArgs( _ip, _port, true ) );

                //_KeepAliveTimer.Start();
                _KeepAliveTimer_Start();
            }
            catch
            {
                return;
            }
        }
        private void Receive()
        {
            if( !_receiving )
                return;
            try
            {
                TsmMessageBuffer ao = new TsmMessageBuffer(_Socket, RECEIVE_SIZE);
                if( _Socket.Connected )
                    _Socket.BeginReceive( ao.Buffer, 0, ao.Buffer.Length, SocketFlags.None, new AsyncCallback( ReceiveAsyncCallback ), ao );
                else SocketErrorHandler();
            }
            catch( SocketException se )
            {
                switch( se.SocketErrorCode )
                {
                    case SocketError.ConnectionReset:
                        SocketErrorHandler();
                        break;

                    case SocketError.NotConnected:
                        //SocketErrorHandler();
                        break;

                    case SocketError.Disconnecting:
                        //SocketErrorHandler();
                        break;
                }
            }
            catch( ObjectDisposedException )
            {
                SocketErrorHandler();
            }
            catch( NullReferenceException )
            {
                SocketErrorHandler();
            }
        }

        private bool IsHeadTailCheck( string msg )
        {
            var message = msg;

            if( message == null || message == string.Empty )
            {
                return false;
            }

            if( message.StartsWith( "{" ) && ( message.IndexOf( '}' ) > 0 ) )
            {
                return true;
            }

            return false;
        }

        private void ReceiveAsyncCallback( IAsyncResult ar )
        {
            if( !_receiving )
                return;
            try
            {
                var ao = (TsmMessageBuffer)ar.AsyncState;

                // Link Test
                var part1 = ao.WorkingSocket.Poll(1000, SelectMode.SelectRead);
                var part2 = ao.WorkingSocket.Available == 0;
                var disconnected = part1 && part2;

                if( ao.WorkingSocket.Connected && !disconnected )
                {
                    int recvBytes = ao.WorkingSocket.EndReceive( ar );

                    msgBuffer += ao.Message;

                    if( !msgBuffer.StartsWith( "{" ) )
                    {
                        //TsmAsyncSocketLogger.Error( $"Message Buffer was invalid and clear: {msgBuffer}" );
                        msgBuffer = string.Empty;
                        //TsmAsyncSocketLogger.Error( "Message Buffer was clear." );
                    }

                    if( recvBytes > 0 )
                    {
                        while( IsHeadTailCheck( msgBuffer ) )
                        {
                            var length = msgBuffer.IndexOf('}') + 1;
                            if( length == msgBuffer.Length )
                            {
                                MsgReceived?.Invoke( this, new DataEventArgs( _ip, msgBuffer ) );
                                //TsmAsyncSocketLogger.Info( $"Sending a message was success: {msgBuffer}" );
                                msgBuffer = string.Empty;
                                //TsmAsyncSocketLogger.Info( "Message Buffer was clear." );
                            }
                            else
                            {
                                var subStr = msgBuffer.Remove( length );
                                msgBuffer = msgBuffer.Substring( length );

                                if( string.IsNullOrEmpty( subStr ) )
                                    continue;
                                var msg = subStr;
                                switch( msg )
                                {
                                    case closeMsg:
                                        SocketErrorHandler();
                                        return;
                                    case _keepAliveMsg:
                                        return;
                                    case ackMsg:
                                        break;
                                    case nackMsg:
                                        {
                                            if( string.IsNullOrEmpty( this.currentSndMsg ) )
                                                break;
                                            Send( this.currentSndMsg );
                                        }
                                        return;
                                    default:
                                        break;
                                }
                                MsgReceived?.Invoke( this, new DataEventArgs( _ip, subStr ) );
                                //TsmAsyncSocketLogger.Info( $"Sending a message was success 2: {subStr}" );
                            }
                        }
                    }


                    Receive();
                }
                else
                {
                    SocketErrorHandler();
                }
            }
            catch( SocketException se )
            {
                switch( se.SocketErrorCode )
                {
                    case SocketError.ConnectionReset:
                        SocketErrorHandler();
                        break;

                    case SocketError.NotConnected:
                        //SocketErrorHandler();
                        break;

                    case SocketError.Disconnecting:
                        //SocketErrorHandler();
                        break;
                }
            }
            catch( ObjectDisposedException )
            {
                SocketErrorHandler();
            }
            catch( NullReferenceException )
            {
                SocketErrorHandler();
            }
        }
        private void SendAsyncCallback( IAsyncResult ar )
        {
            try
            {
                TsmMessageBuffer ao = (TsmMessageBuffer) ar.AsyncState;
                if( ao.WorkingSocket.Connected )
                {
                    int sentBytes = ao.WorkingSocket.EndSend( ar );
                    if( sentBytes > 0 )
                    {
                        if( !ao.Message.Equals( _keepAliveMsg ) ) MsgSent?.Invoke( this, new DataEventArgs( _ip, ao.Message ) );
                    }
                }
                else SocketErrorHandler();
            }
            catch( SocketException se )
            {
                switch( se.SocketErrorCode )
                {
                    case SocketError.ConnectionReset:
                        SocketErrorHandler();
                        break;

                    case SocketError.NotConnected:
                        //SocketErrorHandler();
                        break;

                    case SocketError.Disconnecting:
                        //SocketErrorHandler();
                        break;
                }
            }
            catch( ObjectDisposedException )
            {
                SocketErrorHandler();
            }
            catch( NullReferenceException )
            {
                SocketErrorHandler();
            }
        }
        private void SocketErrorHandler()
        {
            switch( _mode )
            {
                case MODE.CLIENT:
                    //_KeepAliveTimer.Stop();
                    _KeepAliveTimer_Stop();
                    SocketClosed?.Invoke( this, new AddressEventArgs( _ip, _port, false ) );
                    //_ConnectionTimer.Start();
                    _ConnectionTimer_Start();
                    break;

                case MODE.SERVER:
                    //_KeepAliveTimer.Stop();
                    _KeepAliveTimer_Stop();
                    SocketClosed?.Invoke( this, new AddressEventArgs( _ip, _port, false ) );
                    break;
            }
        }
    }

    public class AddressEventArgs : EventArgs
    {
        public string IP { get; set; }

        public int Port { get; set; }

        public bool Connected { get; set; }

        public AddressEventArgs( string ip, int port, bool conn )
        {
            this.IP = ip;
            this.Port = port;
            this.Connected = conn;
        }
    }

    public class DataEventArgs : EventArgs
    {
        public string IP { get; set; }

        public string Msg { get; set; }

        public DataEventArgs( string ip, string msg )
        {
            this.IP = ip;
            this.Msg = msg;
        }
    }

}
