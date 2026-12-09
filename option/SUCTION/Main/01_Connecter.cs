using System;
using System.Timers;
using System.Net;
using System.Net.Sockets;
using TsmReference;

namespace RTSMProtocol
{
    public class Connecter
    {
        public string Name { get; set; }
        public Socket ConnectedSocket { get { return _clientSocket; } }

        public enum SocketMode { ACTIVE, PASSIVE }

        public event TEvent<Socket> Connected;

        SocketMode _mode = SocketMode.ACTIVE;
        Timer _connectTimer = new Timer( 1000 );
        Socket _socket;
        Socket _clientSocket;
        string _ip = "0.0.0.0";
        int _port = -1;

        public Connecter( SocketMode mode )
        {
            _mode = mode;
            _connectTimer = new Timer( 1000 );
            _connectTimer.Elapsed += _connectTimer_Elapsed;
        }

        public void SetOption( string ip, int port )
        {
            if( !_ip.Equals( ip ) )
            {
                _ip = ip;
            }

            if( _port != port )
            {
                _port = port;
            }
        }


        public void Start()
        {
            switch( _mode )
            {
                case SocketMode.ACTIVE:
                    {
                        if( _connectTimer != null )
                        {
                            _connectTimer.Start();
                        }
                    }
                    break;
                case SocketMode.PASSIVE:
                    Accept();
                    break;
            }
        }

        public void Stop()
        {
            if( _connectTimer != null )
            {
                _connectTimer.Stop();
            }

            try
            {
                if( _mode == SocketMode.ACTIVE )
                {
                    if( _clientSocket != null )
                    {
                        if( _clientSocket.Connected )
                            _clientSocket.Shutdown( SocketShutdown.Both );
                        _clientSocket.Close();
                        _clientSocket = null;
                    }
                }
                else
                {
                    if( _socket != null )
                    {
                        if( _socket.Connected )
                            _socket.Shutdown( SocketShutdown.Both );
                        _socket.Close();
                        _socket = null;
                    }

                    if( _clientSocket != null )
                    {
                        if( _clientSocket.Connected )
                            _clientSocket.Shutdown( SocketShutdown.Both );
                        _clientSocket.Close();
                        _clientSocket = null;
                    }
                }
            }
            catch( Exception )
            {
                // 한번도 연결되지 않은 상태에서 Disconnect()을 호출하면 SocketException 발생.
            }
        }

        void _connectTimer_Elapsed( object sender, ElapsedEventArgs e )
        {
            Connect();
        }

        void Connect()
        {
            try
            {
                if( _ip == "0.0.0.0" | _port == 0 )
                    return;
                if( _clientSocket == null )
                {
                    _clientSocket = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP );
                }
                _clientSocket.BeginConnect( new IPEndPoint( IPAddress.Parse( _ip ), _port ), ConnectCallback, _clientSocket );
            }
            catch( SocketException se )
            {
                return;
            }
            catch( ObjectDisposedException ode )
            {
                return;
            }
            catch( Exception ex )
            {
                return;
            }
        }

        void ConnectCallback( IAsyncResult ar )
        {
            try
            {
                Socket socket = ar.AsyncState as Socket;
                socket.EndConnect( ar );

                _connectTimer.Stop();

                OnConnected( socket );
            }
            catch( SocketException se )
            {
                return;
            }
            catch( ObjectDisposedException ode )
            {
                return;
            }
            catch( Exception ex )
            {
                return;
            }
        }

        void Accept()
        {
            try
            {
                if( _socket == null )
                {
                    _socket = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP );
                    _socket.Bind( new IPEndPoint( IPAddress.Any, _port ) );
                    _socket.Listen( 10 );
                }
                _socket.BeginAccept( new AsyncCallback( AcceptCallback ), _socket );

            }
            catch( SocketException se )
            {
                return;
            }
            catch( ObjectDisposedException ode )
            {
                return;
            }
            catch( Exception ex )
            {
                return;
            }
        }

        void AcceptCallback( IAsyncResult ar )
        {
            try
            {
                Socket asock = (Socket)ar.AsyncState;
                Socket clientSocket = asock.EndAccept( ar );

                _clientSocket = clientSocket;

                OnConnected( _clientSocket );

                string[] ipAndPort = _clientSocket.RemoteEndPoint.ToString().Split( ':' ); //ex) 127.0.0.1:9999
                string ip = ipAndPort[0];
            }
            catch( SocketException se )
            {
                return;
            }
            catch( ObjectDisposedException ode )
            {
                return;
            }
            catch( Exception ex )
            {
                return;
            }
        }

        protected void OnConnected( Socket socket )
        {
            if( Connected != null )
                Connected( this, socket );
        }
    }
}
