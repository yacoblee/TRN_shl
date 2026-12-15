using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using TsmReference;
using TsmReference.Interfaces;
using TsmTCP.Standard;

namespace ScannerMatrix
{
    public class MatrixSocket : IScanner
    {
        public event TEvent<bool> PortOpened;
        public event TEvent<string> MessageReceived;
        public event TEvent<string> MessageSent;

        //private readonly NLogger4 MatrixSocketLogger = new NLogger4( "SCANNER" );

        private ActiveSocket_1vs1 socket;
        private readonly string _ip;
        private readonly string _port;
        private readonly string _header;
        private readonly string _terminator;

        public MatrixSocket( string ip, string port, string header = "\x2", string terminator = "\x3" )
        {
            _ip = ip;
            _port = port;
            _header = header;
            _terminator = terminator;
        }

        public void Init()
        {
            if( socket == null )
            {
                socket = new ActiveSocket_1vs1( _ip, _port.ToInt() );
                socket.STX = _header;
                socket.ETX = _terminator;
                socket.Connected += Socket_Connected;
                socket.MessageReceived += Socket_MessageReceived;
            }
        }

        public void Dispose()
        {
            if( socket != null )
            {
                socket.Dispose();
                socket = null;
            }

            TEVENT.Unsubscribe(ref PortOpened);
            TEVENT.Unsubscribe(ref MessageReceived);
            TEVENT.Unsubscribe(ref MessageSent);
        }

        public void StartNew()
        {
            socket?.Begin();
        }

        public void DoScan()
        {
            var cmd = "ON";
            socket?.Send( cmd );
            MessageSent?.BeginInvoke( this, cmd, new AsyncCallback(MessageSentCallback), null);
            //MatrixSocketLogger.Info( $"[S] {cmd}" );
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


        private void Socket_Connected( object s, bool linked )
        {
            PortOpened?.BeginInvoke( this, linked, new AsyncCallback(PortOpenedCallback), null);
            //MatrixSocketLogger.Info( $"{(linked ? "[CONNECTED]" : "[DISCONNECTED]")}" );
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

        private void Socket_MessageReceived( object s, string msg )
        {
            if( string.IsNullOrEmpty( msg ) )
                return;

            MessageReceived?.BeginInvoke( this, msg, new AsyncCallback(MessageReceivedCallback), null);
            //MatrixSocketLogger.Info( $"[R] {msg}" );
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
    }
}
