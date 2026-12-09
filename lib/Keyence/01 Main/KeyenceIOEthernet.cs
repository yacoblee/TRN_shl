using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using TsmReference;
using System.Timers;
using System.Runtime.Remoting.Messaging;

namespace KeyenceIOEthernet
{
    public class KeyenceIOEthernet
    {
        //private readonly NLogger<KeyenceSocket> KeyenceSocketLogger = NLogger<KeyenceSocket>.GetLogger("Keyence");

        public int ID { private set; get; }
        public string IP { get; set; } = "192.168.100.101";
        public int PORT { get; set; } = 9004;   // listening port
        public event TEvent<bool> Connected;
        public event TEvent<string> DataReceived;
        public event TEvent ErrorReceived;

        private bool _isConnected = false;
        private const int READER_COUNT = 10;    // number of readers can be connected
        private const int RECV_DATA_MAX = 10240;
        private string _oldBarcode = null;
        private TSocket_1vs1 _socket;

        public KeyenceIOEthernet( int id = 0, string ip = "192.168.100.101", int port = 9004 )
        {
            //KeyenceSocketLogger.Info( "[START]" );
            ID = id;
            IP = ip;
            PORT = port;
        }

        public void InitializeAndStart()
        {
            //KeyenceSocketLogger.Info( $"[OPEN] Port : {PORT}" );
            InitializeSocket();
        }

        public void Dispose()
        {
            //KeyenceSocketLogger.Info( $"[CLOSE] Port : {PORT}" );
            DisposeSocket();

            TEVENT.Unsubscribe( ref Connected );
            TEVENT.Unsubscribe( ref DataReceived );
            TEVENT.Unsubscribe( ref ErrorReceived );
        }

        public void ResetBarcode()
        {
            _oldBarcode = "";
        }

        private bool IsAlarm( string data )
        {
            if( data.ToUpper().StartsWith( "ERROR" ) )
                return true;
            return false;
        }

        protected virtual void OnAlarm( string data )
        {
            //KeyenceSocketLogger.Info( $"[RCV] Alarm : {data}" );
            ErrorReceived?.Invoke( this );
        }

        protected virtual void OnDataReceived( string data )
        {
            //KeyenceSocketLogger.Info( $"[RCV] Data : {data}" );
            DataReceived?.Invoke( this, data );
        }

        private void InitializeSocket()
        {
            if( _socket == null )
            {
                _socket = new TSocket_1vs1( TSocket_1vs1.MODE.CLIENT, IP, PORT );
                _socket.Accepted += Socket_Accepted;
                _socket.Connected += Socket_Connected;
                _socket.Closed += Socket_Closed;
                _socket.DataReceived += Socket_DataReceived;
                _socket.Start();
            }
        }

        private void DisposeSocket()
        {
            if( _socket != null )
            {
                _socket.Accepted -= Socket_Accepted;
                _socket.Connected -= Socket_Connected;
                _socket.Closed -= Socket_Closed;
                _socket.DataReceived -= Socket_DataReceived;
                _socket.Stop();
                _socket.Dispose();
                _socket = null;
            }
        }

        private void Socket_DataReceived( object s, string addr, byte[] val )
        {
            var data = Encoding.GetEncoding("Shift_JIS").GetString(val);
            data = data.Replace( "\0", "" );
            if( data.EndsWith( "\r" ) )
                data = data.RemoveLast();
            if( _oldBarcode != data )
            {
                _oldBarcode = data;

                if( IsAlarm( data ) )
                {
                    OnAlarm( data );
                }
                else
                {
                    OnDataReceived( data );
                }
            }
        }

        private void Socket_Accepted( object s, string ip )
        {
            // 키엔스 스캐너는 바코드를 리딩할 경우에만 접속하여 데이터를 넘겨주고 끊는다.
            //KeyenceSocketLogger.Info( $"[CONNECT] IP : {ip}" );
            OnConnected(true);
        }

        private void OnConnected(bool connected)
        {
            Connected?.BeginInvoke(this, connected, new AsyncCallback(ConnectedCallback), null);
        }
        private void ConnectedCallback(IAsyncResult ar)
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

        private void Socket_Connected( object s, string ip )
        {
            //KeyenceSocketLogger.Info( $"[CONNECT] IP : {ip}" );
            OnConnected(true);
        }


        private void Socket_Closed( object s, string ip )
        {
            // 키엔스 스캐너는 클라이언트 속성인 경우 바코드를 리딩할 경우에만 접속하여 데이터를 넘겨주고 끊는다.
            //KeyenceSocketLogger.Info( $"[CLOSE] IP : {ip}" );
            OnConnected(false);
            DisposeSocket();
            InitializeSocket();
        }
    }
}
