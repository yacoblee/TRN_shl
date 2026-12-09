using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace NamkangControls
{
    public class NSocketClient
    {
        private Socket client;
        private Thread th;
        private string program_name;
        public bool showedMMI;

        public NSocketClient ( string name, bool showedMMI )
        {
            this.program_name = name;
            this.showedMMI = showedMMI;
        }

        public delegate void ClientReadHandler ( string message );
        public event ClientReadHandler ClientRead;
        protected void OnClientRead ( string message )
        {
            if ( ClientRead != null ) ClientRead( message );
        }

        public delegate void ClientConnectionHandler ( bool b );
        public event ClientConnectionHandler ClientConnection;
        protected void OnClientConnection ( bool b )
        {
            if ( ClientConnection != null ) ClientConnection( b );
        }

        public bool Start ()
        {
            if ( !IsConnecting )
            {
                try
                {
                    IPEndPoint ipep = new IPEndPoint( IPAddress.Parse( "127.0.0.1" ), NSocketUtils.SOCKET_PORT );
                    client = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp );
                    client.BeginConnect( ipep, new AsyncCallback( ConnectCallback ), client );
                }
                catch ( Exception  )
                {
                }
            }
            return false;
        }

        private bool IsConnecting;


        public void ConnectCallback ( IAsyncResult ar )
        {
            IsConnecting = true;
            try
            {
                client = (Socket) ar.AsyncState;
                client.EndConnect( ar );
                OnClientConnection( true );

                th = new Thread( new ThreadStart( Receive ) );
                th.IsBackground = true;
                th.Start();

                Send( NSocketUtils.PROGRAM_NAME + program_name );
                if ( showedMMI )
                {
                    SendNavigator1();
                }
            }
            catch ( ArgumentException er )
            { // Some Times occured
                Console.WriteLine( "ConnectCallBack Error : " + er.ToString() );
            }
            catch ( Exception  )
            {
            }
            IsConnecting = false;
            showedMMI = false;
        }

        public bool IsConnected ()
        {
            return client != null && client.Connected && th != null && th.IsAlive;
        }

        public void SendNavigator ()
        {
            Send( NSocketUtils.SHOW_NAVIGATOR );
        }

        public void SendNavigator1 ()
        {
            Send( NSocketUtils.SHOW_NAVIGATOR + "1" );
        }

        public void Close ()
        {
            try
            {
                if ( client != null )
                {
                    if ( client.Connected )
                    {
                        client.Shutdown( SocketShutdown.Both );
                        client.Close();
                    }
                    if ( th.IsAlive )
                        th.Abort();
                }
            }
            catch ( Exception  )
            {
            }
        }

        public void SendRTPMSpecError ( bool error )
        {
            Send( NSocketUtils.RTPM_SPEC_ERROR + ( error ? "1" : "0" ) );
        }

        public void SendRPPMSpecError ( bool error )
        {
            Send( NSocketUtils.RPPM_SPEC_ERROR + ( error ? "1" : "0" ) );
        }

        public void SendClose ()
        {
            Send( NSocketUtils.CLIENT_BYE );
        }


        /// <summary>
        /// 접속된 상대방 데이터 수신
        /// </summary>  
        public void Receive ()
        {
            try
            {
                while ( client != null && client.Connected )
                {
                    byte[] data = this.ReceiveData();
                    if ( data != null )
                    {
                        string msg = Encoding.Default.GetString( data );
                        OnClientRead( msg );
                    }
                }
            }
            catch ( Exception ex )
            {// When Server(MMI) Disposed occurred
                Console.WriteLine( "error : ex" + ex.ToString() );
            }
        }


        /// <summary>
        /// 접속한 상대방에 데이터 전송
        /// </summary>
        /// <param name="msg">전송할 문자열</param>
        public void Send ( string msg )
        {
            try
            {
                if ( client.Connected )
                {
                    byte[] data = Encoding.Default.GetBytes( msg );
                    this.SendData( data );
                }
                else
                {
                    Console.WriteLine( "SendData error" );
                    //this.wnd.Add_MSG("메시지 전송 실패!");
                }
            }
            catch ( Exception ex )
            {
                Console.WriteLine( "SendData : " + ex );
                //this.wnd.Add_MSG(ex.Message);
            }
        }


        /// <summary>
        /// 데이터 전송
        /// </summary>
        /// <param name="data">전송할 데이터</param>
        private void SendData ( byte[] data )
        {
            try
            {
                int total = 0;
                int size = data.Length;
                int left_data = size;
                int send_data = 0;

                // 전송할 실제 데이터의 크기 전달
                byte[] data_size = new byte[4];
                data_size = BitConverter.GetBytes( size );
                send_data = this.client.Send( data_size );

                // 실제 데이터 전송
                while ( total < size )
                {
                    send_data = this.client.Send( data, total, left_data, SocketFlags.None );
                    total += send_data;
                    left_data -= send_data;
                }
            }
            catch ( Exception ex )
            {
                Console.WriteLine( "SendData : " + ex );
                //this.wnd.Add_MSG(ex.Message);
            }
        }


        /// <summary>
        /// 데이터 수신
        /// </summary>		
        /// <returns>수신한 데이터 배열</returns>
        private byte[] ReceiveData ()
        {
            try
            {
                int total = 0;
                int size = 0;
                int left_data = 0;
                int recv_data = 0;

                // 수신할 데이터 크기 알아내기   
                byte[] data_size = new byte[4];
                recv_data = this.client.Receive( data_size, 0, 4, SocketFlags.None );
                size = BitConverter.ToInt32( data_size, 0 );
                left_data = size;

                byte[] data = new byte[size];
                // 서버에서 전송한 실제 데이터 수신
                while ( total < size )
                {
                    recv_data = this.client.Receive( data, total, left_data, SocketFlags.None );
                    if ( recv_data == 0 ) break;
                    total += recv_data;
                    left_data -= recv_data;
                }
                return data;
            }
            catch ( Exception  )
            {
                //this.wnd.Add_MSG(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// 자신의 아이피 알아내기
        /// </summary>
        /// <returns></returns>
        public string Get_MyIP ()
        {
            IPHostEntry host = Dns.GetHostEntry( Dns.GetHostName() );
            string myip = host.AddressList[0].ToString();
            return myip;
        }
    }
}
