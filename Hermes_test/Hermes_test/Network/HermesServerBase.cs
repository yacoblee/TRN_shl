using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Timers;
//using System.Threading.Tasks; // System.Threading은 지우고 Tasks만 유지

namespace Hermes_test.Network
{
    // TCP 서버 통신 용도

    
    public class HermesServerBase : IDisposable
    {

        private List<ClientSessions> _sessions = new List<ClientSessions>();
        private readonly object _sessionLock = new object();


        private TcpClient _tcpClient;
        private NetworkStream _stream;
        
        private TcpListener _tcpListener;

        private Timer _timer;
        private StringBuilder _rxBuffer = new StringBuilder();

        private System.Threading.Thread _acceptThread;
        private System.Threading.Thread _recvThread ;


        public bool IsRunning { get; private set; }
        public bool IsConnected { get; private set; }


        public event Action<string> OnLog;
        public event Action<bool, string> OnConnectionChanged;

        private int _port;


        public HermesServerBase()
        {

        }

        public void Start( int port)
        {
            if (IsRunning) return;

            _port = port;
            IsRunning = true;

            _tcpListener = new TcpListener(IPAddress.Any, port);
            _tcpListener.Start();

            _timer = new Timer(1000);
            _timer.Elapsed += _timer_Elapsed;
            _timer.AutoReset = true;
            _timer.Start();

            WriteLog($" 서버 시작 {_port} 대기중 ");
        

            _acceptThread = new System.Threading.Thread( () => {AcceptLoop();});
            _acceptThread.IsBackground = true;
            _acceptThread.Start();


        }

        private void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            
            
        
        
        }

        public void Stop()
        {
            if (!IsRunning) return;
            try
            {
                if(_timer != null)
                {
                    _timer.Stop();
                    _timer.Dispose();
                    _timer = null;

                }

                CloseClient("서버 정지 요청");

                if (_tcpListener != null)
                {
                    _tcpListener?.Stop();
                    _tcpListener = null;
                    IsRunning = false;
                }
            }
            catch
            {

            }


            if(_acceptThread != null)
            {
                if (_acceptThread.IsAlive && System.Threading.Thread.CurrentThread != _acceptThread)
                {
                    _acceptThread.Join(500);
                }
                _acceptThread = null;

            }
        }


        private void AcceptLoop()
        {
               
            TcpListener tcpListener = _tcpListener;

            while (IsRunning)
            {
                TcpClient incoming;
                try {
                    
                    incoming = _tcpListener.AcceptTcpClient();

                }
                catch (Exception e)
                {
                    if (!IsRunning) break;

                    continue;
                    CloseClient($"Server Error : {e.ToString()}");
                }

                    

                _stream = _tcpClient.GetStream();
                
                ClientSessions session = null;
                try
                {


                    session = new ClientSessions(incoming);

                    lock (_sessionLock) { _sessions.Add(session);}

                    WriteLog($"클라이언트 접속됨 ({session.RemoteName}) / 현재 {ClientCount}대");

                    _rxBuffer.Clear();


                    IsConnected = true;
                    string clientIp = incoming.Client.RemoteEndPoint.ToString();
                    WriteLog($"클라이언트 접속됨 ({clientIp})");



                    _recvThread = new System.Threading.Thread(ReceiveLoop);
                    _recvThread.IsBackground = true;
                    _recvThread.Start();



                } catch(Exception e)
                {
                    if (!IsRunning) break;
                    
                    
                    CloseClient($"Server Error : {e.ToString()}");
                }
            }
        }

         public void ReceiveLoop()
        {
            byte[] buffer = new byte[4096];
            while (IsConnected && IsRunning)
            {



                
            }
        }

        public int ClientCount
        {
            get { lock (_sessionLock) { return _sessions.Count; } }
        }

        protected void CloseClient(string reason)
        {
            if (!IsConnected && _tcpClient == null) return;

            if (_stream != null) {_stream.Close(); _stream = null; }
            if (_tcpClient != null) { _tcpClient.Close(); _tcpClient = null; }

            if (_recvThread != null)
            {
                if (_recvThread.IsAlive && System.Threading.Thread.CurrentThread != _recvThread)
                {
                    _recvThread.Join(500);
                }
                _recvThread = null;
            }



            WriteLog($"연결 해제 : {reason}");
        }

        public void WriteLog(string message) {
            if (OnLog != null) { 
                OnLog($"{DateTime.Now:HH:mm:ss} :  {message}\r\n"); 
            }
        }


        public void Dispose()
        {


            

        }


    }
}
