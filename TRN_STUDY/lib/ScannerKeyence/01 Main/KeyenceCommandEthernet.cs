using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmReference.Interfaces;
using TsmTCP.Standard;

namespace KeyenceCommandEthernet
{
    public class KeyenceCommandEthernet : IScanner
    {
        //private readonly NLogger<KeyenceSocket> KeyenceSocketLogger = NLogger<KeyenceSocket>.GetLogger( "Keyence" );

        public event TEvent<bool>   Connected;
        public event TEvent<string> MessageReceived;
        public event TEvent<string> MessageSent;

        private ActiveSocket_1vs1 socket;
        private readonly string _ip;
        private readonly string _port;
        private readonly string _header;
        private readonly string _terminator;

        public int ID { get; set; }
        public string IP => _ip;
        public string Port => _port;

        public KeyenceCommandEthernet(int id, string ip, string port, string header = "", string terminator = "\r" )
        {
            ID = id;
            _ip = ip;
            _port = port;
            _header = header;
            _terminator = terminator;
        }

        public void Dispose()
        {
            TEVENT.Unsubscribe(ref Connected);
            TEVENT.Unsubscribe(ref MessageReceived);
            TEVENT.Unsubscribe(ref MessageSent);
        }

        public void BeginSocket()
        {
            if (socket == null) {
                socket = new ActiveSocket_1vs1(_ip, _port.ToInt());
                socket.STX = _header;
                socket.ETX = _terminator;
                socket.Connected += Socket_Connected;
                socket.MessageReceived += Socket_MessageReceived;
            }
            socket?.Begin();
        }

        public void EndSocket()
        {
            if (socket != null)
            {
                socket.Dispose();
                socket = null;
            }
        }

        public void DoScan()
        {
            var cmd = "LON";
            socket?.Send( cmd );
            MessageSent?.Invoke( this, cmd);
        }


        private void Socket_Connected( object s, bool linked )
        {
            Connected?.Invoke( this, linked);
        }

        private void Socket_MessageReceived( object s, string msg )
        {
            if( string.IsNullOrEmpty( msg ) )
                return;

            MessageReceived?.Invoke( this, msg);
        }

    }
}
