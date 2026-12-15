using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmReference.Interfaces;
using System.Net.Sockets;
using System.Net;
using System.Timers;
using System.Windows.Forms;

namespace TSM_Reflow.opt.LGE
{
    public class TProtocol : IProtocol, IObserver3
    {
        //private readonly NLogger<TProtocol> LgeMesLogger = NLogger<TProtocol>.GetLogger("MES_LGE");

        //===============================================

        public static string GetAlarmCode(int idx)
        {
            if (idx == 50)
            {
                return string.Format("{0}", 0);
            }
            else if (idx == 32 || idx == 33)
            {
                return string.Format("{0}", idx);
            }
            else
            {
                return string.Format("{0}", idx + 1);
            }

        }


        //===============================================
        private ISubject3 m_subject;

        public void Update(ISubject3 s)
        {
            Subject sub = (Subject)s;
            bool isAlarmOccurred = sub.IsAlarmOccur;
            bool isStandbyChanged = sub.IsStandby;
            string occurredAlarmCode = sub.ALCD;

            opt.LGE.StatusData data = new opt.LGE.StatusData();
            data.alarm = isAlarmOccurred ? occurredAlarmCode : string.Empty;
            data.MODE = isAlarmOccurred ? opt.LGE.StatusData.STAT.EQP_ERROR :
                        isStandbyChanged ? opt.LGE.StatusData.STAT.Working :
                        opt.LGE.StatusData.STAT.IDLE;

            Send_ResultMNEStatus(data as StatusData);
        }

        //===============================================
        private LGEMessageFormat m_message = new LGEMessageFormat();

        //===============================================
        private const string m_cfgPath = @"LGE.xml";
        private TSocket m_sock;
        private Socket m_acceptSocket;
        private AsyncCallback m_acceptCallback;

        //===============================================
        public event TEvent<bool> Connected;
        protected virtual void OnConnected(bool conn)
        {
            if (Connected != null)
            {
                Connected(this, conn);
            }
        }

        private System.Windows.Forms.Timer m_acceptTimer = new System.Windows.Forms.Timer();

        //===============================================
        public TProtocol(ISubject1 sub, ISubject3 sub3)
        {
            // Register Observer.
            m_subject = sub3;
            m_subject.AddObserver(this);

            
            // An callback function of the accept socket has been registered.
            m_acceptCallback = new AsyncCallback(AcceptCallback);

            // the accept timer has been setted.
            m_acceptTimer = new System.Windows.Forms.Timer();
            m_acceptTimer.Interval = 1000;
            m_acceptTimer.Tick += m_acceptTimer_Tick;
        }

        void m_acceptTimer_Tick(object sender, EventArgs e)
        {
            RestartAcceptPhase();
        }

        //===============================================
        public void Start()
        {
            //LgeMesLogger.Info("[LGE] START.");

            m_acceptTimer.Start();

            Console.WriteLine("[LGE] The protocol have started.");
        }

        public void Stop()
        {
            Console.WriteLine("[LGE] END.");

            if (m_acceptTimer != null && m_acceptTimer.Enabled == true)
            {
                m_acceptTimer.Stop();
            }

            if (m_subject.IsNotNull())
            {
                m_subject.DelObserver(this);
            }

            //if (m_replyWaitingTimer != null) {
            //    m_replyWaitingTimer.Elapsed -= m_replyWaitingTimer_Elapsed;
            //    m_replyWaitingTimer.Stop();
            //}

            if (m_acceptSocket != null)
            {
                m_acceptSocket.Close();
            }

            if (m_sock != null)
            {
                m_sock.Close();
            }

            Console.WriteLine("[LGE] The protocol have ended.");
        }

        //===============================================
        public void SetConfig(object cfg)
        {
            //LgeMesLogger.Info("[LGE] the configuration changed.");
            RestartAcceptPhase();
        }

        public object GetConfig()
        {
            return null;
        }

        //===============================================
        private void Accept()
        {
            if (m_acceptSocket != null)
            {
                m_acceptSocket.BeginAccept(m_acceptCallback, m_acceptSocket);
            }
        }

        private void RestartAcceptPhase()
        {
            try
            {
                Console.WriteLine("[LGE] Begin Listening");
                if (m_acceptSocket != null)
                {
                    if (m_acceptSocket.Connected)
                    {
                        m_acceptSocket.Shutdown(SocketShutdown.Both);
                    }
                    m_acceptSocket.Close();
                    m_acceptSocket.Dispose();
                    m_acceptSocket = null;
                }

                m_acceptSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
                //m_acceptSocket.Listen(10);
                //m_acceptSocket.BeginAccept(m_acceptCallback, m_acceptSocket);
            }
            catch
            {
                return;
            }
        }

        private void CloseSocket(Socket socket)
        {
            if (socket == null)
                return;

            if (socket.Connected)
                socket.Shutdown(SocketShutdown.Both);

            socket.Close();
        }

        private void AcceptCallback(IAsyncResult ar)
        {
            try
            {
                Console.WriteLine("[LGE] AcceptCallback");

                Socket listener = (Socket)ar.AsyncState;
                Socket handler = listener.EndAccept( ar );

                ActionAfterAccepted(handler);
            }
            catch
            {
                return;
            }
        }

        private void ActionAfterAccepted(Socket handler)
        {
            OnConnected(true);

            if (m_sock != null)
                m_sock.Close();

            m_sock = new TSocket(handler);
            m_sock.Connected += m_sock_Connected;
            m_sock.Received += m_sock_Received;
            m_sock.Sent += m_sock_Sent;
            m_sock.Receive();

            Send_StartEqpPGM();
        }

        #region Message handlers

        //private void SendHeartBeat() {
        //    m_message.SetMessage( null );
        //    m_sock.Send( m_message.ToMessage() );
        //}

        private void Send_StartEqpPGM()
        {
            if (m_message == null || m_sock == null)
                return;

            //LgeMesLogger.Info($"[LGE] a message, StartEqpPGM, has been made.\r\n{msg.ToMessage()}");

            m_sock.Send(m_message.ToMessage());
        }

        private void Send_ResultMNEStatus(StatusData data)
        {
            if (data == null || m_message == null || m_sock == null)
                return;

            // the message has been send.
            m_sock.Send(m_message.ToMessage());
        }

        private string ExtractSendcn(string src)
        {
            string dst = src;

            // remove 
            dst = src.Substring(13, src.Length - 15);

            // split into each item.
            string[] res = dst.Split( '&' );

            // split into name and value;
            string[] vals = res[0].Split( '=' );

            return vals[1];
        }

        private void MessageHandler(string msg)
        {
            if (msg.IsNull())
                return;

            //m_message.SetMessage( null );
            //if (m_message.ToMessage() == msg) {
            //    m_replyState = true;
            //}

        }

        #endregion

        // m_sock's event handlers.
        private void m_sock_Connected(object s, bool conn)
        {
            if (conn)
            {
                //LgeMesLogger.Info("[LGE] Connected.");
                OnConnected(true);
            }
            else
            {
                //LgeMesLogger.Info("[LGE] Disconnected.");
                OnConnected(false);
            }
        }

        private void m_sock_Received(object s, string message)
        {
            //LgeMesLogger.Info($"[LGE] Received ---> {message}");
            MessageHandler(message as string);
        }

        private void m_sock_Sent(object s, string message)
        {
            //LgeMesLogger.Info($"[LGE] Sent ---> {message}");
        }
    }
}
