using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.Net.Sockets;
using System.Timers;
using System.Threading;

namespace TsmTCP
{
    public class TClientSocket
    {
        public event EventHandler<AddressEventArgs> SocketConnected;
        public event EventHandler<AddressEventArgs> SocketClosed;
        public event EventHandler<DataEventArgs> MsgReceived;
        public event EventHandler<DataEventArgs> MsgSent;

        public TClientSocket()
        {
            _clients = new Dictionary<string, TsmAsyncSocket>();
        }

        public void AddSocket( string _ip, int _port, bool sendingClose = true )
        {
            if( _clients == null )
                return;
            if( _clients.ContainsKey( _ip ) )
                return;

            _Port = _port;

            TsmAsyncSocket socket = new TsmAsyncSocket(_ip, _port, sendingClose);
            socket.SocketConnected += new EventHandler<AddressEventArgs>( TsmAsyncSocket_SocketConnected );
            socket.SocketClosed += new EventHandler<AddressEventArgs>( TsmAsyncSocket_SocketClosed );
            socket.MsgReceived += new EventHandler<DataEventArgs>( TsmAsyncSocket_MsgReceived );
            socket.MsgSent += new EventHandler<DataEventArgs>( TsmAsyncSocket_MsgSent );

            _clients.Add( _ip, socket );
        }
        public void Start()
        {
            for( int i = 0; i < _clients.Count; i++ )
            {
                _clients.ElementAt( i ).Value.StartSocket();
            }
        }
        public void Stop()
        {
            for( int i = 0; i < _clients.Count; i++ )
            {
                _clients.ElementAt( i ).Value.StopSocket();
            }
        }
        public void Connect( string ip )
        {
            if( _clients.ContainsKey( ip ) )
            {
                _clients[ip].StartSocket();
            }
        }
        public void Close( string _ip )
        {
            if( _clients.ContainsKey( _ip ) )
            {
                _clients[_ip].StopSocket();
            }
        }
        public void Dispose( string ip )
        {
            if( _clients.ContainsKey( ip ) )
            {
                _clients[ip].StopSocket();
                _clients.Remove( ip );
            }
        }
        public void SendAll( string message )
        {

            if( message == null || message == string.Empty )
                return;
            if( _clients == null || _clients.Count < 1 )
                return;


            foreach( KeyValuePair<string, TsmAsyncSocket> sock in _clients )
            {

                sock.Value.Send( message );
            }
        }
        public void Send( string ip, string message )
        {

            if( ip == null || message == null || ip == string.Empty || message == string.Empty || _clients.ContainsKey( ip ) == false )
                return;

            _clients[ip].Send( message );
        }
        public List<string> GetSocketInfo()
        {
            List<string> list = new List<string>();
            foreach( var value in _clients )
            {
                list.Add( value.Key + ":" + _Port.ToString() );
            }
            return list;
        }

        #region PRIVATE

        private Dictionary<string, TsmAsyncSocket> _clients;
        private int _Port;

        private void RemoveEvent( TsmAsyncSocket socket )
        {
            socket.SocketConnected -= TsmAsyncSocket_SocketConnected;
            socket.SocketClosed -= TsmAsyncSocket_SocketClosed;
            socket.MsgReceived -= TsmAsyncSocket_MsgReceived;
            socket.MsgSent -= TsmAsyncSocket_MsgSent;
            //socket.Connecting -= socket_Connecting;
        }
        private void TsmAsyncSocket_SocketConnected( object sender, AddressEventArgs e )
        {
            _clients[e.IP].OpenSocket();

            SocketConnected?.Invoke( this, new AddressEventArgs( e.IP, e.Port, true ) );
        }
        private void TsmAsyncSocket_SocketClosed( object sender, AddressEventArgs e )
        {
            SocketClosed?.Invoke( this, new AddressEventArgs( e.IP, e.Port, false ) );
        }
        private void TsmAsyncSocket_MsgReceived( object sender, DataEventArgs e )
        {
            MsgReceived?.Invoke( this, new DataEventArgs( e.IP, e.Msg ) );
        }
        private void TsmAsyncSocket_MsgSent( object sender, DataEventArgs e )
        {
            MsgSent?.Invoke( this, new DataEventArgs( e.IP, e.Msg ) );
        }

        #endregion

    }
}
