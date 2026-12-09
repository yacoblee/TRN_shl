using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Timers;
using System.Threading;

namespace TSM_Reflow.STF
{
	class STF_Client
	{
        //private readonly TsmReference.NLogger<STF_Client> StfClientLogger = TsmReference.NLogger<STF_Client>.GetLogger("STF_Client");

		public class AsyncObject
		{
			public Byte[] _Buffer;
			public Socket _WorkingSocket;
			public AsyncObject( int bufferSize ) {
				this._Buffer = new Byte[bufferSize];
			}
		}

		private Socket _ClientSocket = null;
		private string _IP = "192.168.32.130";

		public string IP {
			get {
				return _IP;
			}
			set {
				_IP = value;
			}
		}
		private int _Port = 7301;

		public int Port {
			get {
				return _Port;
			}
			set {
				_Port = value;
			}
		}

		public bool _Connected = false;

		private AsyncCallback _Receivehandler;
		private AsyncCallback _SendingHandler;

		private System.Timers.Timer m_connectionTimer;

		public bool IsConnecting {
			get {
				return _ClientSocket.Connected;
			}
		}

		public STF_Client( string ip, int port ) {
			_IP = ip;
			_Port = port;

			_Receivehandler = new AsyncCallback( ReceiveCallback );
			_SendingHandler = new AsyncCallback( SendCallback );

			m_connectionTimer = new System.Timers.Timer();
			m_connectionTimer.Interval = 1000;
			m_connectionTimer.Elapsed += new ElapsedEventHandler( ConnectionTimer_Elapsed );
		}

		public void Close() {
			m_connectionTimer.Stop();
			m_connectionTimer.Close();
			m_connectionTimer.Dispose();

			_ClientSocket.Close();
			_ClientSocket = null;
		}

		public void ConnectToServer() {

			if (IP == null || IP == string.Empty || Port <= 0 || _Connected == true) return;

			if (_ClientSocket == null) {
				_ClientSocket = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP );
			}
			else {
				_ClientSocket.Close();
				_ClientSocket = new Socket( AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP );
			}

			//StfClientLogger.Info( "Connecting..." );
			_Connected = false;
			Connect();
			m_connectionTimer.Start();
		}

		private void ConnectCallback( IAsyncResult ar ) {
			try {
				_ClientSocket = (Socket) ar.AsyncState;
				_ClientSocket.EndConnect( ar );
				//Console.WriteLine( "Connected..." );
				//StfClientLogger.InfoFormat( "Socket connected to {0}", _ClientSocket.RemoteEndPoint.ToString() );

				if (_Connected == false) {
					_Connected = true;
					OnConnected();
				}
				
				Receive();
			}
			catch (Exception er) {
				//Console.WriteLine( "NOT connected..." );
				if (_Connected == true) {
					_Connected = false;
					OnDisconnected();
				}

				//StfClientLogger.Error( er );
			}
		}

		private void Connect() {
			//Console.WriteLine( "Connecting..." );
			//logger.Info( "### Connecting ###" );
			IPEndPoint ipep = new IPEndPoint( IPAddress.Parse( IP ), Port );
			if (_ClientSocket != null) {
				try {
					_ClientSocket.BeginConnect( ipep, new AsyncCallback( ConnectCallback ), _ClientSocket );
				}
				catch {
					return;
				}
			}
		}

		private void Receive() {
			//Console.WriteLine( "Receiving..." );
			//logger.Info( "### Receiving ###" );

			AsyncObject ao = new AsyncObject( 4096 );
			ao._WorkingSocket = _ClientSocket;

			if (_ClientSocket != null) {
				try {
					_ClientSocket.BeginReceive( ao._Buffer, 0, ao._Buffer.Length, SocketFlags.None, ReceiveCallback, ao );
				}
				catch {
					return;
				}
			}
		}

		private void ReceiveCallback( IAsyncResult ar ) {
			AsyncObject ao = (AsyncObject) ar.AsyncState;

			int recvBytes;

			try {
				recvBytes = ao._WorkingSocket.EndReceive( ar );
				//Console.WriteLine( "Received!!!" );
				//logger.Info( "### Received ###" );
			}
			catch (Exception e) {
				//Console.WriteLine( "NOT received..." );
				//StfClientLogger.Error( e );
				Receive();
				return;
			}

			if (recvBytes > 0) {
				Byte[] msgByte = new Byte[recvBytes];
				Array.Copy( ao._Buffer, msgByte, recvBytes );

				string message = Encoding.UTF8.GetString( msgByte );

				//StfClientLogger.InfoFormat( "Message was received from STF server!!! >>> {0}", message );

				if (ParseMessage.IsIdentifyMessage( message ) /*&& ParseMessage.IsIdentifyServeIP( message, IP )*/) {
					OnReceived( message );
				}
			}

			Receive();
		}

		public void Send( string message ) {
			//logger.Info( "### Sending ###" );

			AsyncObject ao = new AsyncObject( 1 );

			ao._Buffer = Encoding.UTF8.GetBytes( message );

			ao._WorkingSocket = _ClientSocket;

			if (_ClientSocket != null) {
				try {
					_ClientSocket.BeginSend( ao._Buffer, 0, ao._Buffer.Length, SocketFlags.None, SendCallback, ao );
				}
				catch {
					return;
				}
			}
		}

		private void SendCallback( IAsyncResult ar ) {
			// 넘겨진 추가 정보를 가져옵니다.
			AsyncObject ao = (AsyncObject) ar.AsyncState;

			// 보낸 바이트 수를 저장할 변수 선언
			int sentBytes;

			try {
				// 자료를 전송하고, 전송한 바이트를 가져옵니다.
				sentBytes = ao._WorkingSocket.EndSend( ar );
			}
			catch (Exception ex) {
				//StfClientLogger.Error( $"자료 송신 도중 오류 발생! 메세지: {ex.Message}" );
				return;
			}

			// identify sent message.
			if (sentBytes > 0) {
				Byte[] msgByte = new Byte[sentBytes];
				Array.Copy( ao._Buffer, msgByte, sentBytes );

				//StfClientLogger.InfoFormat( "메세지 보냄: {0}", Encoding.UTF8.GetString( msgByte ) );
			}
		}

		public delegate void ReceivedEvent( string receivedData );
		public event ReceivedEvent ReceivedHandler;
		public void OnReceived( string receivedData ) {
			if (ReceivedHandler != null)
				ReceivedHandler( receivedData );
		}

		public delegate void ConnectedEventHandler();
		public event ConnectedEventHandler Connected;
		public void OnConnected() {
			if (Connected != null) {
				Connected();
			}
		}

		public delegate void DisconnectedEventHandler();
		public event DisconnectedEventHandler Disconnected;
		public void OnDisconnected() {
			if (Disconnected != null) {
				Disconnected();
			}
		}

		private void ConnectionTimer_Elapsed( object sender, ElapsedEventArgs e ) {
			if (_ClientSocket.Connected == false) {
				m_connectionTimer.Stop();
				if (_Connected == true) {
					_Connected = false;
					OnDisconnected();
				}
				ConnectToServer();
			}
		}
	}

}
