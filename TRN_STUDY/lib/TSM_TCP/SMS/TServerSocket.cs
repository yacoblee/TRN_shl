using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using TsmReference;

namespace TsmTCP
{
    // 프로그램 부하에 때문에 1초 타이머를 사용하여 Accepting을 calling한다.
    // This socket is operated by Start() and Stop().
    // Start() --> To include Closing socket and Initializing, Listening.
    // Stop()  --> To include Closing socket and diposing.
    // Public properties : only Port as integer.
    public class TServerSocket
    {
        public event EventHandler<AddressEventArgs> SocketOpened;
        public event EventHandler<AddressEventArgs> SocketClosed;
        public event EventHandler<AddressEventArgs> SocketAccepted;
        public event EventHandler<DataEventArgs> MsgReceived;
        public event EventHandler<DataEventArgs> MsgSent;

        public int Port {
            get { return _Port; }
            set { _Port = value; }
        }
        public bool UseKeepAlive {
            get { return _UseKeepAlive; }
            set {
                _UseKeepAlive = value;
                foreach( var sock in _ClientSockets.Values ) sock.UseKeepAlive = value;
            }
        }

        public TServerSocket( bool sendingClose = true, bool useKeepAlive = false )
        {
            _UseKeepAlive = useKeepAlive;
            SENDING_CLOSE = sendingClose;
            _ClientSockets = new Dictionary<string, TsmAsyncSocket>();

            _AcceptCallback = new AsyncCallback( AcceptCallback );

            //_AcceptTimer = new System.Timers.Timer();
            //_AcceptTimer.Interval = 1000;
            //_AcceptTimer.Elapsed += _AcceptTimer_Elapsed;
        }
        public TServerSocket( int port, bool sendingClose = true, bool useKeepAlive = false )
        {
            _UseKeepAlive = useKeepAlive;
            SENDING_CLOSE = sendingClose;
            _ClientSockets = new Dictionary<string, TsmAsyncSocket>();
            _Port = port;

            _AcceptCallback = new AsyncCallback( AcceptCallback );

            //_AcceptTimer = new System.Timers.Timer();
            //_AcceptTimer.Interval = 1000;
            //_AcceptTimer.Elapsed += _AcceptTimer_Elapsed;
        }

        public void Start()
        {
            if( !_Stoped ) {
                Stop();
            }

            if( _Port > 0 ) {
                OpenListener();
                //_AcceptTimer.Start();
                _AcceptTimer_Start();
            }
            _Stoped = false;
        }
        public void Stop()
        {
            TEVENT.Unsubscribe( ref SocketOpened );
            TEVENT.Unsubscribe( ref SocketClosed );
            TEVENT.Unsubscribe( ref SocketAccepted );

            TEVENT.Unsubscribe( ref MsgReceived );
            TEVENT.Unsubscribe( ref MsgSent );

            //_AcceptTimer.Stop();
            _AcceptTimer_Stop();
            CloseListener();
            CloseClients();
            _Stoped = true;
        }
        public void Close( string _ip )
        {
            CloseClient( _ip );
        }
        public void Update( int port )
        {
            //_AcceptTimer.Stop();
            _AcceptTimer_Stop();

            CloseListener();

            _Port = port;
            if( _Port > 0 ) {
                OpenListener();
                //_AcceptTimer.Start();
                _AcceptTimer_Start();
            }
        }
        public void SendAll( string _message )
        {
            if( _ClientSockets.Count < 1 )
                return;

            for( int i = 0; i < _ClientSockets.Count; i++ ) {
                _ClientSockets.ElementAt( i ).Value?.Send( _message );
            }
            //foreach (KeyValuePair<string, TsmAsyncSocket> socket in m_clientSockets)
            //{
            //	socket.Value.Send( _message );
            //}
        }
        public void Send( string _ip, string _message )
        {
            if( !_ClientSockets.ContainsKey( _ip ) ) {
                Console.WriteLine( "[ERROR | 없는 아이피 입니다] SEND | {0} | {1}", _ip, _message );
                return;
            }
            _ClientSockets[_ip].Send( _message );
        }

        #region PRIVATE

        private int _Port;
        private bool _Stoped = true;
        private bool SENDING_CLOSE = true;
        private Socket _ListenSocket;
        private System.Threading.Timer _AcceptTimer;
        private Dictionary<string,TsmAsyncSocket> _ClientSockets = null;
        private AsyncCallback _AcceptCallback;
        private bool _UseKeepAlive = false;

        private void _AcceptTimer_Start()
        {
            _AcceptTimer_Stop();

            _AcceptTimer = new Timer( _AcceptTimer_Callback );
            _AcceptTimer.Change( 1000, 1000 );
        }
        private void _AcceptTimer_Stop()
        {
            if( _AcceptTimer == null )
                return;
            _AcceptTimer.Dispose();
            _AcceptTimer = null;
        }
        private void _AcceptTimer_Callback( object state )
        {
            Accepting();
        }
        private void OpenListener()
        {
            try
            {
                _ListenSocket = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP );
                _ListenSocket.Bind( new IPEndPoint( IPAddress.Any, _Port ) );
                _ListenSocket.Listen( 100 );
            }
            catch( SocketException se )
            {
                Console.WriteLine( $"[TServerSocket] ErrorCode: {se.ErrorCode}" );
                Console.WriteLine( $"[TServerSocket] Message: {se.Message}" );
                Console.WriteLine( $"[TServerSocket] StackTrace: {se.StackTrace}" );
                Console.WriteLine( ">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>" );
            }
        }
        private void CloseListener()
        {
            if( _ListenSocket == null )
                return;

            if( _ListenSocket.Connected )
            {
                _ListenSocket.Shutdown( SocketShutdown.Both );
            }
            _ListenSocket.Close();
        }
        private void CloseClient( string ip )
        {
            if( _ClientSockets.ContainsKey( ip ) )
            {
                _ClientSockets[ip].StopSocket();
                _ClientSockets.Remove( ip );
            }
        }
        private void CloseClients()
        {
            for( int i = 0; i < _ClientSockets.Count; i++ )
            {
                _ClientSockets.ElementAt( i ).Value.StopSocket();
            }
            _ClientSockets.Clear();
        }
        private void Accepting()
        {
            try
            {
                _ListenSocket.BeginAccept( _AcceptCallback, _ListenSocket );
            }
            catch
            {
                return;
            }
        }
        private void AcceptCallback( IAsyncResult ar )
        {
            try
            {
                Socket asock;
                Socket clientSocket;

                asock = (Socket)ar.AsyncState;
                clientSocket = asock.EndAccept( ar );

                string[] ipAndPort = clientSocket.RemoteEndPoint.ToString().Split( ':' ); //ex) 127.0.0.1:9999
                string ip = ipAndPort[0];
                int port = ipAndPort[1].ToInt();

                // 중복 방지.
                if( _ClientSockets.ContainsKey( ip ) )
                {
                    //NLogger<TServerSocket>.GetLogger( "SMSMobile_client" ).InfoFormat( "Existed IP: {0}", ip );
                    _ClientSockets[ip].StopSocket();
                    _ClientSockets.Remove( ip );
                }

                //// 중복 방지.
                //if (m_clientSockets.ContainsKey(ip)) {
                //    for (int i =0; i < m_clientSockets.Count; i++ ) {
                //        TsmReference.TLogger<TServerSocket>.Get( "SMSMobile" ).Info( "Existed IP: {0}", m_clientSockets.ElementAt(i).Value.IP);
                //    }
                //    TsmReference.TLogger<TServerSocket>.Get("SMSMobile").Info("Accepted IP: {0}", ip);
                //    //return;
                //}

                var socket = OpenClient(clientSocket, _UseKeepAlive);

                if( _ClientSockets.ContainsKey( ip ) )
                {
                    _ClientSockets[ip] = socket;
                }
                else
                {
                    _ClientSockets.Add( ip, socket );
                }

                SocketAccepted?.Invoke( this, new AddressEventArgs( ip, ipAndPort[1].ToInt(), true ) );
            }
            catch
            {
                return;
            }
        }
        private TsmAsyncSocket OpenClient( Socket clientSocket, bool useKeepAlive = false )
        {
            TsmAsyncSocket socket = new TsmAsyncSocket(clientSocket, SENDING_CLOSE, useKeepAlive);

            socket.SocketConnected += ( s, e ) =>
            {
                SocketOpened?.Invoke( this, new AddressEventArgs( e.IP, e.Port, true ) );
            };

            socket.SocketClosed += ( s, e ) =>
            {
                SocketClosed?.Invoke( this, new AddressEventArgs( e.IP, e.Port, false ) );
                if( _ClientSockets.ContainsKey( e.IP ) ) _ClientSockets.Remove( e.IP );
            };

            socket.MsgSent += ( s, e ) =>
            {
                MsgSent?.Invoke( this, new DataEventArgs( e.IP, e.Msg ) );
            };

            socket.MsgReceived += ( s, e ) =>
            {
                MsgReceived?.Invoke( this, new DataEventArgs( e.IP, e.Msg ) );
            };

            socket.OpenSocket();

            return socket;
        } 

        #endregion
    }
}
