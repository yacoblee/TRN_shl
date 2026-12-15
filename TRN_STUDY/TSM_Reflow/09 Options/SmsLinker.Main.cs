using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmReference.Interfaces;
using TsmTCP;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Runtime.Remoting.Messaging;

namespace TSM_Reflow.opt.RMS
{
    public partial class SmsLinker : IClient
    {
        //NLogger<SmsLinker> RmsLinkerLogger = NLogger<SmsLinker>.GetLogger("SmsLinker");

        public event TEvent Connected;
        public event TEvent Received;
        public event TEvent Sent;

        public string IP
        {
            get
            {
                return m_ip;
            }
            set
            {
                pref.IP = m_ip = value;
                XmlManager2.ToFile<RmsPreference>(@"rmsPref.xml", pref);
            }
        }
        public int Port
        {
            get
            {
                return m_port;
            }
            set
            {
                pref.Port = m_port = value;
                XmlManager2.ToFile<RmsPreference>(@"rmsPref.xml", pref);
            }
        }
        public bool IsConnected
        {
            get
            {
                return m_isConnected;
            }
            set
            {
                m_isConnected = value;
            }
        }

        RmsPreference pref;
        TClientSocket m_socket;
        string m_ip;
        int m_port;
        bool m_isConnected = false;

        public SmsLinker(ISubject1 sub)
        {
            this.pref = LoadPreference();
            m_ip = this.pref.IP;
            m_port = this.pref.Port;

            m_socket = new TClientSocket();
            m_socket.SocketConnected += OnConnected;
            m_socket.SocketClosed += OnClosed;
            m_socket.MsgReceived += OnReceived;
            m_socket.MsgSent += OnSent;
        }

        public void Start()
        {
            m_socket?.AddSocket(m_ip, m_port);
            m_socket?.Start();
        }

        public void Restart(int port = -1)
        {
            Stop();
            if(port != -1)
            {
                Port = port;
            }
            Start();
        }

        public void Stop()
        {
            m_socket?.Stop();
        }
        
        public void Send<T>(T data) where T : class
        {
            var packet = TPacket<T>.GetPacket( data );
            if(string.IsNullOrEmpty(packet))
                return;

            Task.Factory.StartNew(StartAsyncSendProcess, packet);
        }

        protected void OnSent(object sender, DataEventArgs e)
        {
            Sent?.Invoke(this, e.IP, e.Msg);

            //RmsLinkerLogger.InfoFormat( "[SMS] Sent to {0}: {1}", e.IP, e.Msg);
        }

        protected void OnReceived(object sender, DataEventArgs e)
        {
            //RmsLinkerLogger.InfoFormat("[SMS] Received from {0}: {1}", e.IP, e.Msg);

            var messageType = TPacket<THeader>.Parse(e.Msg);

            Received?.BeginInvoke( this, new object[] { messageType.Head, e.Msg }, new AsyncCallback(ReceivedCallback), null);

            //switch(messageType.Head)
            //{
            //    case THeader.Mode.Alarm:
            //        break;

            //    case THeader.Mode.Command:
            //        TCommand cmd = TPacket<TCommand>.Parse(e.Msg);
            //        Received.Invoke(this, cmd.Command, cmd.ModelName);
            //        break;

            //    case THeader.Mode.ReflowData:
            //        break;

            //    case THeader.Mode.RtpmData:
            //        break;

            //    case THeader.Mode.RppmData:
            //        break;

            //    case THeader.Mode.TProfilerData:
            //        break;

            //    case THeader.Mode.RecipeCreate:
            //        break;

            //    case THeader.Mode.RecipeModify:
            //        break;

            //    case THeader.Mode.RequestRecipeData:
            //        break;

            //    default:
            //        break;
            //}
        }
        private void ReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void OnConnected(object sender, AddressEventArgs e)
        {
            m_isConnected = true;
            Connected?.Invoke(this, true);

            //RmsLinkerLogger.InfoFormat("[SMS] Conneted: {0} : {1}", e.IP, e.Port);

        }

        protected void OnClosed(object sender, AddressEventArgs e)
        {
            m_isConnected = false;
            Connected?.Invoke(this, false);
        }

        void StartAsyncSendProcess(object o)
        {
            var packet = o as string;
            if(packet == null)
                return;

            m_socket?.SendAll(packet);
        }

        RmsPreference LoadPreference()
        {
            var pref = XML.FromFile<RmsPreference>(@"rmsPref.xml");
            if(pref == null)
                pref = new RmsPreference();

            return pref;
        }
        
    }
}
