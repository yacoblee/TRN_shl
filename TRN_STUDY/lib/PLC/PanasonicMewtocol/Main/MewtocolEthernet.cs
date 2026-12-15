using PanasonicMewtocolEthernet.Msg;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

using TsmTCP;
using TsmTCP.Standard;

namespace PanasonicMewtocolEthernet
{
    public class MewtocolEthernet
    {
        #region Events
        public event TEvent<bool> Connected;
        private bool _connected;
        protected virtual void OnConnected(bool connected)
        {
            if (_connected != connected)
            {
                _connected = connected;
                Connected?.Invoke(this, connected);
            }
        }

        public event TEvent<string, int> DataReceived;
        protected virtual void OnDataReceived(string address, int value)
        {
            DataReceived?.Invoke(this, address, value);
        }

        public event TEvent<string> DataSent;
        protected virtual void OnDataSent(string msg)
        {
            DataSent?.Invoke(this, msg);
        }

        public event TEvent<bool> ResponseTimeoutOccurred;
        private bool _responseTimeoutOccurred;
        protected virtual void OnTimeout(bool timeoutOccurred)
        {
            if (_responseTimeoutOccurred != timeoutOccurred)
            {
                _responseTimeoutOccurred = timeoutOccurred;
                ResponseTimeoutOccurred?.Invoke(this, timeoutOccurred);
            }
        }

        public event TEvent<Exception> ExceptionThrown;
        private Exception _exceptionThrown;
        protected virtual void OnExceptionThrown(Exception ex)
        {
            if (_exceptionThrown != ex)
            {
                _exceptionThrown = ex;
                ExceptionThrown?.Invoke(this, ex);
            }
        }
        #endregion

        #region Variables

        private ActiveSocket_1vs1 _socket;
        private System.Timers.Timer ResponseTimeoutTimer;

        private List<dynamic> ReadMessageList;
        private Queue<dynamic> WriteMessageQue;
        private dynamic CurSendMsg;
        private int CurReadIndex;
        private bool _isCurWriteMsg;

        #endregion

        public int ID { get; set; } = 1;
        public string IP { get; set; }
        public int PORT { get; set; }

        public MewtocolEthernet(int id, string ip, int port)
        {
            ID = id;
            IP = ip;
            PORT = port;

            ReadMessageList = new List<dynamic>();
            WriteMessageQue = new Queue<dynamic>();

            if (ResponseTimeoutTimer == null)
            {
                ResponseTimeoutTimer = new System.Timers.Timer(3000);
                ResponseTimeoutTimer.AutoReset = false;
                ResponseTimeoutTimer.Elapsed += ResponseTimeoutTimer_Elapsed; 
            }
        }

        public void Dispose()
        {
            StopSocket();
            OnConnected(false);

            if (ResponseTimeoutTimer != null)
            {
                ResponseTimeoutTimer.Elapsed -= ResponseTimeoutTimer_Elapsed;
                ResponseTimeoutTimer.Dispose();
                ResponseTimeoutTimer = null;
            }

            TEVENT.Unsubscribe(ref Connected);
            TEVENT.Unsubscribe(ref DataReceived);
            TEVENT.Unsubscribe(ref DataSent);
            TEVENT.Unsubscribe(ref ExceptionThrown);
            TEVENT.Unsubscribe(ref ResponseTimeoutOccurred);
        }

        public void Start()
        {
            ResponseTimeoutTimer?.Stop();
            CurSendMsg = null;
            CurReadIndex = 0;
            _isCurWriteMsg = false;
            WriteMessageQue.Clear();

            StartSocket();
        }

        public void AddRD(string address, int count)
        {
            var code = address.TakeFirst();
            int addr = address.RemoveFirst().ToInt();
            var rd = new RD(ID);

            for (int i = 0; i < count; i++)
            {
                rd.AddAddress($"{code}{addr + i:00000}");
            }

            ReadMessageList.Add(rd);
        }

        public void AddRCP(params string[] address)
        {
            var rcp = new RCP(ID);

            for (int i = 0; i < address.Length; i++)
            {
                rcp.AddAddress(address[i]);
            }

            ReadMessageList.Add(rcp);
        }

        public void AddWCP(string address, int value)
        {
            var wcp = new WCP(ID);
            wcp.AddAddress(address, value);
            WriteMessageQue.Enqueue(wcp);
        }

        public void AddWD(string address, int value)
        {
            var wd = new WD(ID);
            wd.AddAddress(address, value);
            WriteMessageQue.Enqueue(wd);
        }

        private void StartSocket()
        {
            if (_socket == null)
            {
                _socket = new ActiveSocket_1vs1()
                {
                    IP = IP,
                    PORT = PORT,
                    STX = "",
                    ETX = "\r",
                };
                _socket.Connected += Socket_Connected;
                _socket.MessageReceived += Socket_MessageReceived;
                _socket.MessageSent += Socket_MessageSent;
                _socket.ThrowException += Socket_ThrowException;

                _socket.Begin();
            }
        }

        private void StopSocket()
        {
            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }
        }

        private void Socket_Connected(object s, bool connected)
        {
            OnConnected(connected);

            if (connected)
            {
                SendSequence();
            }
        }

        private void Socket_MessageReceived(object s, string msg)
        {
            ReceiveSequence(msg);
        }

        private void Socket_MessageSent(object s, string msg)
        {
            OnDataSent(msg);
        }

        private void Socket_ThrowException(object s, Exception ex)
        {
            OnExceptionThrown(ex);
        }

        private void SendMessage(dynamic msg)
        {
            _socket?.Send(msg.GetMessage() + GetBCC(msg.GetMessage()));
        }

        private void SendSequence()
        {
            // 1) 타임아웃으로 인한 SendSeqeunce가 호출되면 실행된다.
            if (CurSendMsg != null)
            {
                SendMessage(CurSendMsg);
                return;
            }
            // 2) Write 메시지가 있으면 먼저 보낸다.
            if (WriteMessageQue?.Count > 0)
            {
                CurSendMsg = WriteMessageQue.Dequeue();
                _isCurWriteMsg = true;
                SendMessage(CurSendMsg);
                return;
            }
            if (ReadMessageList?.Count > 0)
            {
                // 3) 선행 조건이 만족하지 않으면 Read 메시지를 보낸다.
                CurSendMsg = ReadMessageList[CurReadIndex];
                _isCurWriteMsg = false;
                SendMessage(CurSendMsg);
            }

            // 4) 응답 타임 아웃 시작.
            ResponseTimeoutTimer?.Start();
        }

        private void ReceiveSequence(string msg)
        {
            try
            {
                // 1) 응답 타임 아웃 정지.
                ResponseTimeoutTimer?.Stop();

                // 2) 응답 타임 아웃 상태 해제.
                OnTimeout(false);

                // 3) Write 명령이 아니면 Read Index를 증가시킨다.
                if (!_isCurWriteMsg)
                {
                    CurReadIndex++;
                    if (CurReadIndex >= ReadMessageList.Count)
                    {
                        CurReadIndex = 0;
                    }
                }

               

                // 4) BCC 확인.
                var msgWithoutBcc = msg.RemoveLast(2);
                var bcc = msg.TakeLast(2);
                if (bcc != GetBCC(msgWithoutBcc))
                {
                    throw new Exception("BCC error.");
                }

                // 5) 메시지 분석
                var responseCode = msg[3];
                if (responseCode == '$')
                {
                    var cmd = msg.Substring(4, 2);
                    Dictionary<string, int> vals = null;
                    switch (cmd)
                    {
                        case "RC":
                            if (CurSendMsg is RCP)
                            {
                                vals = CurSendMsg.GetValue(msgWithoutBcc);
                            }
                            break;

                        case "RD":
                            if (CurSendMsg is RD)
                            {
                                vals = CurSendMsg.GetValue(msgWithoutBcc);
                            }
                            break;

                        case "WC":
                            if (CurSendMsg is WCP)
                            {
                                vals = CurSendMsg.GetValue();
                            }
                            break;

                        case "WD":
                            if (CurSendMsg is WD)
                            {
                                vals = CurSendMsg.GetValue();
                            }
                            break;

                        default:
                            break;
                    }
                    // 6) 데이터 전달.
                    for (int i = 0; i < vals?.Count; i++)
                    {
                        var val = vals.ElementAt(i);
                        OnDataReceived(val.Key, val.Value);
                    }

                    // 7) 메시지 응답 성공 시 CurSendMsg 초기화.
                    CurSendMsg = null;
                }
                else
                {
                    throw new Exception($"[PLC Response Error Code] 0x{msgWithoutBcc.RemoveFirst(4)}");
                }
            }
            catch (Exception ex)
            {
                OnExceptionThrown(ex);
            }
            finally
            {
                // 7) Send Sequence 재시작.
                SendSequence();
            }
        }

        private void RestartSequence()
        {
            StopSocket();
            OnConnected(false);


            Start();
        }

        private string GetBCC(string msg)
        {
            return Encoding.ASCII.GetBytes(msg).Aggregate((x, y) => (byte)(x ^ y)).ToHex();
        }

        private void ResponseTimeoutTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            OnTimeout(true);

            RestartSequence();
        }

    }
}
