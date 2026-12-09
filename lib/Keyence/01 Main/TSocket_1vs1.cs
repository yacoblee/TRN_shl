using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Timers;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace KeyenceIOEthernet
{
    public partial class TSocket_1vs1
    {
        //private readonly NLogger<TSocket_1vs1> TSocket1vs1Logger = NLogger<TSocket_1vs1>.GetLogger(@"Keyence");

        public enum MODE { SERVER, CLIENT }
        private MODE _mode;
        private string _ip;
        private int _port;

        private Socket _listenSocket;
        private Socket _connectSocket;

        private System.Timers.Timer listenTimer;
        private System.Timers.Timer connectTimer;
        private System.Timers.Timer receiveTimer;

        public event TEvent<string> Closed;
        public event TEvent<string> Accepted;
        public event TEvent<string> Connected;
        public event TEvent<string, byte[]> DataReceived;
        public event TEvent<string, byte[]> DataSent;

        public TSocket_1vs1( MODE mode, string ip, int port )
        {
            _mode = mode;
            _ip = ip;
            _port = port;
        }

        public void Start()
        {
            try
            {
                if( _mode == MODE.CLIENT )
                {
                    // Fix a sequence below.
                    InitializeConnectSocket();
                    InitializeConnectTimer();
                }
                else if( _mode == MODE.SERVER )
                {
                    // Fix a sequence below.
                    InitializeListenSocket();
                    InitializeListenTimer();
                }
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
            }
        }

        public void Stop()
        {
            try
            {
                DisposeListenTimer();
                DisposeConnectTimer();
                DisposeReceiveTimer();

                DisposeListenSocket();
                DisposeConnectSocket();

                OnClosed();
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
            }
        }

        private void OnClosed()
        {
            Closed?.BeginInvoke( this, _ip, new AsyncCallback((ar) =>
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

        #region Listen

        private void InitializeListenTimer()
        {
            if( listenTimer == null )
            {
                listenTimer = new System.Timers.Timer( 1000 );
                listenTimer.Elapsed += ListenTimer_Elapsed;
                listenTimer.Start();
            }
        }

        private void DisposeListenTimer()
        {
            if( listenTimer != null )
            {
                listenTimer.Stop();
                listenTimer.Dispose();
                listenTimer = null;
            }
        }

        private void InitializeListenSocket()
        {
            if( _listenSocket == null )
            {
                _listenSocket = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP );
                _listenSocket.Bind( new IPEndPoint( IPAddress.Any, _port ) );
                _listenSocket.Listen( 10 );
            }
        }

        private void DisposeListenSocket()
        {
            if( _listenSocket != null )
            {
                if( _listenSocket.Connected )
                    _listenSocket.Shutdown( SocketShutdown.Both );
                _listenSocket.Close();
                _listenSocket.Dispose();
                _listenSocket = null;
            }
        }

        private void ListenTimer_Elapsed( object sender, ElapsedEventArgs e )
        {
            try
            {
                _listenSocket?.BeginAccept( AcceptCallback, _listenSocket );
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
                listenTimer?.Start();
            }
        }

        private void AcceptCallback( IAsyncResult ar )
        {
            try
            {
                if( ar == null )
                    return;

                var listen = ar.AsyncState as Socket;
                if( listen == null )
                    return;

                DisposeConnectSocket();
                _connectSocket = listen.EndAccept( ar );
                _connectSocket.SetSocketOption( SocketOptionLevel.Socket, SocketOptionName.KeepAlive, 1000 );
                _ip = _connectSocket.RemoteEndPoint.ToString().Split( ':' )[0];
                OnAccepted();
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
                listenTimer?.Start();
            }
        }

        protected virtual void OnAccepted()
        {
            try
            {
                Accepted?.BeginInvoke( this, GetRemoteIP( _connectSocket ), new AsyncCallback((ar) =>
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
                DisposeReceiveTimer();
                InitializeReceiveTimer();
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error(ex);
                listenTimer?.Start();
            }
        }

        #endregion

        #region Connect

        private void InitializeConnectSocket()
        {
            if( _connectSocket == null )
            {
                _connectSocket = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP );
            }
        }

        private void DisposeConnectSocket()
        {
            if( _connectSocket != null )
            {
                if( _connectSocket.Connected )
                    _connectSocket.Shutdown( SocketShutdown.Both );
                _connectSocket.Close();
                _connectSocket.Dispose();
                _connectSocket = null;
            }
        }

        private void InitializeConnectTimer()
        {
            if( connectTimer == null )
            {
                connectTimer = new System.Timers.Timer( 1000 );
                connectTimer.AutoReset = false;
                connectTimer.Elapsed += _connectTimer_Elapsed;
                connectTimer.Start();
            }
        }

        private void DisposeConnectTimer()
        {
            if( connectTimer != null )
            {
                connectTimer.Stop();
                connectTimer.Dispose();
                connectTimer = null;
            }
        }

        private void _connectTimer_Elapsed( object sender, ElapsedEventArgs e )
        {
            try
            {
                _connectSocket?.BeginConnect( new IPEndPoint( IPAddress.Parse( _ip ), _port ), ConnectCallback, _connectSocket );
            }
            catch( Exception ex0 )
            {
                //TSocket1vs1Logger.Error( ex0 );
                connectTimer?.Start();
            }
        }

        private void ConnectCallback( IAsyncResult ar )
        {
            try
            {
                var client = ar.AsyncState as Socket;
                client.EndConnect( ar );
                OnConnected( client );
            }
            catch( Exception ex0 )
            {
                //TSocket1vs1Logger.Error( ex0 );
                connectTimer?.Start();
            }
        }

        protected virtual void OnConnected( Socket client )
        {
            try
            {
                Connected?.BeginInvoke( this, GetRemoteIP( client ), new AsyncCallback((ar) =>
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
                DisposeReceiveTimer();
                InitializeReceiveTimer();
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error(ex);
                connectTimer?.Start();
            }
        }

        #endregion

        #region Receive

        private void InitializeReceiveTimer()
        {
            if( receiveTimer == null )
            {
                receiveTimer = new System.Timers.Timer( 100 );
                receiveTimer.AutoReset = false;
                receiveTimer.Elapsed += ReceiveTimer_Elapsed;
                receiveTimer.Start();
            }
        }

        private void DisposeReceiveTimer()
        {
            if( receiveTimer != null )
            {
                receiveTimer.Stop();
                receiveTimer.Dispose();
                receiveTimer = null;
            }
        }

        private void ReceiveTimer_Elapsed( object sender, ElapsedEventArgs e )
        {
            try
            {
                var buffer = new TMsgBuffer(_connectSocket, 4096);
                _connectSocket?.BeginReceive( buffer.Data, 0, buffer.Data.Length, SocketFlags.None, ReceiveCallback, buffer );
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error(ex);
                receiveTimer?.Start();
            }
        }

        private void ReceiveCallback( IAsyncResult ar )
        {
            try
            {
                var buffer = ar.AsyncState as TMsgBuffer;
                var socket = buffer.WorkingSocket;
                var something = socket.EndReceive( ar );
                if( something == 0 )
                {
                    OnClosed();
                    return;
                }

                var data = buffer.Data;
                OnReceived( socket, data );
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
                receiveTimer?.Start();
            }
        }

        protected virtual void OnReceived( Socket socket, byte[] data )
        {
            try
            {
                DataReceived?.BeginInvoke( this, GetRemoteIP( socket ), data, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent<string, byte[]>;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
                receiveTimer?.Start();
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
                receiveTimer?.Start();
            }
        }

        #endregion

        #region Send

        public void Send( byte[] msg )
        {
            try
            {
                var buffer = new TMsgBuffer(_connectSocket, msg);
                _connectSocket.BeginSend( buffer.Data, 0, buffer.Data.Length, SocketFlags.None, SendCallback, buffer );
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
            }
        }

        private void SendCallback( IAsyncResult ar )
        {
            try
            {
                var buffer = ar.AsyncState as TMsgBuffer;
                var socket = buffer.WorkingSocket;
                var data = buffer.Data;
                socket.EndSend( ar );
                OnSent( socket, data );
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
            }
        }

        protected virtual void OnSent( Socket socket, byte[] data )
        {
            try
            {
                DataSent?.BeginInvoke( this, GetRemoteIP( socket ), data, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent<string, byte[]>;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
            }
            catch( Exception ex )
            {
                //TSocket1vs1Logger.Error( ex );
            }
        }

        #endregion

        private string GetRemoteIP( Socket socket )
        {
            return socket.RemoteEndPoint.ToString().Split( ':' )[0];
        }
    }

    public partial class TSocket_1vs1 : IDisposable
    {
        private bool _disposed = false;

        ~TSocket_1vs1()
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
            if( _disposed ) return;
            if( disposing )
            {
                Stop();

                TEVENT.Unsubscribe( ref Accepted );
                TEVENT.Unsubscribe( ref Connected );
                TEVENT.Unsubscribe( ref DataReceived );
                TEVENT.Unsubscribe( ref DataSent );
            }
            _disposed = true;
        }
    }

    public class TMsgBuffer
    {
        public Socket WorkingSocket { get; set; }
        public byte[] Data { get; set; }

        public TMsgBuffer( Socket socket, int size )
        {
            WorkingSocket = socket;
            Data = new byte[size];
        }

        public TMsgBuffer( Socket socket, byte[] data )
        {
            WorkingSocket = socket;
            Data = data;
        }
    }
}
