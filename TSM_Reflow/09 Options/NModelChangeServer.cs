using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Collections;

namespace TSM_Reflow.SSMC
{
    public class NModelChangeServer
    {
        public enum Mode { MInfo, MVer, MModel, MSize, MWait, MChange, MStatus, MStop, MPause, MRun, MMatch, MMode, MIncom };

        //public const string MModel = "MModel^";
        //public const string MWait = "MWait^";
        //public const string MChange = "MChange^";
        //public const string MStatus = "MStatus^";
        //public const string MMatch = "MMatch^";
        //public const string MSize = "MSize^";
        //public const string MIncom = "MIncom^";

        //public const string MInfo = "MInfo^";
        //public const string MVer = "MVer^";
        //public const string MStop = "MStop^";
        //public const string MPause = "MPause^";
        //public const string MRun = "MRun^";
        //public const string MMode = "MMode";

        public enum MWait_Status { Working = 1, Wait, CheckUser, Error };
        public enum MStatus_Result { Changing = 0, Working = 1, Ready = 2, UserConfirm = 3, Error = 4 };
        public enum MChange_Result { Changing = 0, Success = 1, Failed = 2, UserConfirm = 3, Error = 4 };
        public enum MStop_Result { Success = 1, Fail = 2, CheckUser = 3, Error = 4 };

        public enum MPause_Result { Success = 1, Fail, CheckUser, Error };

        public enum MRun_Result { Success = 1, Fail, CheckUser, Error };

        public enum MMode_Mode { DispScr = 1, SkipScr };
        public enum MMode_Result { Success = 1, Fail, CheckUser, Error };

        public const string LaneSingle = "1";
        public const string LaneDual = "2";

        public const string MODEL_SP_FRONT = "F";
        public const string MODEL_SP_REAR = "R";
        public const string MODEL_SP_TOTAL = "T";

        public const string MODEL_INCOM_CTRL_STOP = "S";
        public const string MODEL_INCOM_CTRL_PASS = "P";

        public const string MODEL_RESULT_INCOM_SUCCESS = "1";
        public const string MODEL_RESULT_INCOM_FAILE = "2";
        public const string MODEL_RESULT_STATUS_WORKING = "1";
        public const string MODEL_RESULT_STATUS_WAITING = "2";
        public const string MODEL_RESULT_CHANGE_CHANGING = "0";
        public const string MODEL_RESULT_CHANGE_SUCCESS = "1";
        public const string MODEL_RESULT_CHANGE_FAILED = "2";
        public const string MODEL_RESULT_CONFIRM = "3";
        public const string MODEL_RESULT_ERROR = "4";

        public const int SOCKET_PORT_MODEL_CHANGE = 7682;

        public const char STX = (char)0x02;
        public const char ETX = (char)0x03;

        public int Port = 7682;

        Socket server;
        Thread th;
        ClientGroup cgroup;

        private bool open;

        public NModelChangeServer(int port)
        {
            this.Port = port;
        }

        public delegate void ReciveHandler(string message);
        public event ReciveHandler Recive;
        protected void OnReciveMessage(string message)
        {
            if (Recive != null)
                Recive(message);
        }

        public delegate void ConnectionHandler(bool b);
        public event ConnectionHandler Connection;
        
        protected void OnConnection()
        {
            if (Connection != null)
            {
                //Console.WriteLine(HasClient());
                Connection(HasClient());
            }
        }

        public delegate void ServerRunHandler(bool b, string s);
        public event ServerRunHandler ServerRunStatus;
        
        protected void OnServerRunStatus(bool b, string s)
        {
            if (ServerRunStatus != null)
            {
                ServerRunStatus(b, s);
            }
        }

        //==================================================

        public void Start()
        {
            try
            {
                cgroup = new ClientGroup();
                th = new Thread(new ThreadStart(AcceptClient));
                th.IsBackground = true;
                th.Start();
            }
            catch (Exception)
            {
            }
        }
        
        public void ChangePort(int port)
        {
            if (port > 0)
            {
                Port = port;
            }
            if (open)
            {
                Close();
            }
            Start();
        }
        
        public void Close()
        {
            try
            {
                if (cgroup != null)
                {
                    cgroup.ClearMember();
                    cgroup.Dispose();
                }

                if (th != null && th.IsAlive)
                {
                    th.Abort();
                    th = null;
                }

                if (server != null)
                {
                    server.Shutdown(SocketShutdown.Both);
                    server.Close();
                    server = null;
                    open = false;
                }

            }
            catch (Exception)
            {
                server.Close();
                server = null;
                open = false;
            }
        }
        
        public void AcceptClient()
        {
            try
            {
                IPEndPoint ipep = new IPEndPoint(IPAddress.Any, Port);
                server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                server.Bind(ipep);
                server.Listen(20);
                OnServerRunStatus(true, "");
                open = server.IsBound;
                while (true)
                {
                    Socket client = server.Accept();
                    cgroup.CheckConnection();
                    if (client.Connected)
                    {
                        Client obj = new Client(client, this);
                        cgroup.AddMember(obj);
                        obj.StartRecieve();
                    }
                    OnConnection();
                }
            }
            catch (SocketException scke)
            {
                open = false;
                OnServerRunStatus(false, scke.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("예외 : " + ex.Message + " : " + ex.StackTrace);
            }
        }

        public bool IsServerOpen()
        {
            return open;
        }

        //==================================================

        public string BroadcastInfo(string Name, int LaneNum)
        {
            string retVal = MakePacket(Mode.MInfo, Name, LaneNum);
            return BroadCast(retVal);
        }

        public string BroadcastVer(string lane)
        {
            string retVal = MakePacket(Mode.MVer, lane, "2.6.1");
            return BroadCast(retVal);
        }

        public string BroadCastModel(string lane, string sp, string model)
        {
            string retVal = MakePacket(Mode.MModel, lane, sp, model);
            return BroadCast(retVal);
        }

        public string BoradcastModel_Dual(string lane, string sp, string[] models)
        {
            string result = models[0] + "," + models[1];
            string retVal = MakePacket(Mode.MModel, lane, sp, result);
            return BroadCast(retVal);
        }

        public string BroadcastMSize(string lane, string sp, string model, float width)
        {
            //string message = MSize + lane.ToString() + "^" + sp + "^" + msg + "^" + width;
            string retVal = MakePacket(Mode.MSize, lane, sp, model, width);
            return BroadCast(retVal);
        }

        public string BroadcastSize_Dual(string lane, string msg, string sp, float[] cvw)
        {
            string result1 = msg + "," + msg;
            string result2 = cvw[0] + "," + cvw[1];
            string retVal = MakePacket(Mode.MSize, lane, sp, result1, result2);
            return BroadCast(retVal);
        }

        public string BroadcastMWait(string lane, string sp, int status, string time)
        {
            string msg = MakePacket(Mode.MWait, lane, sp, status, time);
            return BroadCast(msg);
        }

        public string BroadcastChange(string lane, string sp, string result)
        {
            string msg = MakePacket(Mode.MChange, lane, sp, result);
            return BroadCast(msg);
        }
        
        public string BroadCastStatus(string lane, string sp, string result)
        {
            string retMsg = MakePacket(Mode.MStatus, lane, sp, result);
            return BroadCast(retMsg);
        }

        public string BroadcastMStop(string lane, string sp, int result)
        {
            string msg = MakePacket(Mode.MStop, lane, sp, result);
            return BroadCast(msg);
        }

        public string BroadcastMPause(string lane, string sp, string result)
        {
            string msg = MakePacket(Mode.MPause, lane, sp, result);
            return BroadCast(msg);
        }

        public string BroadcastMRun(string lane, string sp, int result)
        {
            string msg = MakePacket(Mode.MRun, lane, sp, result);
            return BroadCast(msg);
        }

        public string BroadcastMMatch(string lane, string sp, int cnt, string info)
        {
            string msg = MakePacket(Mode.MMatch, lane, sp, cnt, info);
            return BroadCast(msg);
        }

        public string BroadcastMMode(string lane, string sp, string mode, string result)
        {
            string msg = MakePacket(Mode.MMode, lane, sp, mode, result);
            return BroadCast(msg);
        }

        //==================================================

        private string MakePacket(params object[] args)
        {
            StringBuilder sb = new StringBuilder();
            foreach (object str in args)
            {
                sb.Append(str.ToString());
                sb.Append("^");
            }
            sb.Remove(sb.Length - 1, 1);

            return sb.ToString();
        }
        
        public string BroadCast(string msg)
        {
            return cgroup.BroadCast(msg);
        }
        
        public bool BroadCast(string msg, string ips)
        {
            return cgroup.BroadCast(msg, ips);
        }
        
        public bool BroadCastExcept(string msg, string exceptname)
        {
            return cgroup.BroadCastExcept(msg, exceptname);
        }

        public void DeleteClient(string ip)
        {
            cgroup.DeleteMember(ip);
        }
        
        public bool HasClient()
        {
            //Console.WriteLine("check client1 : " + cgroup.Length);
            cgroup.CheckConnection();
            //Console.WriteLine("check client : " + cgroup.Length);
            return cgroup.Length > 0;
        }

        public delegate void Send_Message(object sender);       //메세지 방송용 delegate(함수 포인터와 비슷)
        
        public delegate void Close_Message(object sender);      //Client 접속을 해제하는 delegate

        class Client
        {
            public event Send_Message Send_All;
            public event Close_Message Close_MSG;

            Socket client;
            Thread th;
            string client_name;
            NModelChangeServer server;

            public Client(Socket client, NModelChangeServer server)
            {
                this.client = client;
                this.server = server;

                IPEndPoint ip = (IPEndPoint)this.client.RemoteEndPoint;
                client_name = ip.Address.ToString();
            }

            public void StartRecieve()
            {
                try
                {
                    th = new Thread(new ThreadStart(Receive));
                    th.IsBackground = true;
                    th.Start();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("error1:" + ex.ToString());
                }
            }

            public bool Connect
            {
                get
                {
                    return this.client.Connected;
                }
            }

            public string Client_Name
            {
                get
                {
                    return client_name;
                }
            }

            public void Dispose()
            {
                try
                {
                    if (th.IsAlive)
                        th.Abort();
                    this.client.Close();
                }
                catch (Exception )
                {
                }
            }

            public void Receive()
            {
                try
                {
                    while (client != null && client.Connected)
                    {
                        string msg = this.ReceiveData().Trim();
                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (server != null)
                            {
                                server.OnReciveMessage(msg);
                            }
                            //OnClientRead(msg.Trim());
                        }
                    }
                }
                catch (Exception )
                {
                    if (client != null)
                    {
                        client.Disconnect(true);
                        client.Close();
                    }
                }
                finally
                {
                    //Console.WriteLine("check finally: " + server.HasClient());
                    server.OnConnection();
                }
            }

            public void Send(string msg)
            {
                try
                {
                    if (client.Connected)
                    {
                        byte[] data = Encoding.Default.GetBytes(STX + msg + ETX);
                        this.SendData(data);
                    }
                    else
                    {
                    }
                }
                catch (Exception )
                {
                }
            }

            private void SendData(byte[] data)
            {
                try
                {
                    //Console.WriteLine(data.Length + " :" + data[data.Length-1]);
                    this.client.Send(data, data.Length, SocketFlags.None);
                }
                catch (Exception )
                {
                    //this.wnd.Add_MSG(ex.Message);
                }
            }

            private string ReceiveData()
            {
                try
                {
                    byte[] data = new byte[1024];

                    int length = this.client.Receive(data, data.Length, SocketFlags.None);
                    if (length > 0)
                    {
                        return Encoding.Default.GetString(data, 0, length);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("check : " + ex.ToString());
                    throw new Exception("Client Closed");
                }
                return null;
            }
        }

        class ClientGroup
        {
            Queue msg_queue = null;
            ArrayList member = null;

            public ClientGroup()
            {
                msg_queue = new Queue();
                member = new ArrayList();
            }

            public void Dispose()
            {
                foreach (Client obj in member)
                {
                    obj.Dispose();
                }
            }

            public int Length
            {
                get
                {
                    return member.Count;
                }
            }

            public bool CheckExist(string name)
            {
                int index = 0;
                foreach (Client obj in member)
                {
                    if (!obj.Connect)
                    {
                        obj.Dispose();
                        member.RemoveAt(index);
                    }
                    else if (obj.Client_Name.Equals(name))
                    {
                        return true;
                    }
                    index++;
                }
                return false;
            }

            public void AddMember(Client client)
            {
                client.Send_All += new Send_Message(Send_All);
                client.Close_MSG += new Close_Message(Close_MSG);
                member.Add(client);
            }

            public void ClearMember()
            {
                member.Clear();
            }

            public void DeleteMember(string name)
            {
                int index = 0;
                foreach (Client obj in member)
                {
                    if (obj.Client_Name.Equals(name))
                    {
                        obj.Dispose();
                        //Console.WriteLine("check deleteMember : ");
                        member.RemoveAt(index);
                    }
                    index++;
                }
            }

            public string Dequeue()
            {
                lock (msg_queue)
                {
                    if (msg_queue.Count != 0)
                    {
                        return msg_queue.Dequeue().ToString().Trim();
                    }
                    else
                    {
                        return null;
                    }
                }
            }

            public void Send_All(object sender)
            {
                string msg = Dequeue();
                foreach (Client obj in member)
                {
                    if (sender != obj)
                        obj.Send(msg);
                }
            }

            public void Close_MSG(object sender)
            {
                string msg = Dequeue();
                this.DeleteMember(msg);
            }

            public string BroadCast(string msg)
            {
                try
                {
                    lock (member)
                    {
                        foreach (Client obj in member)
                        {
                            if (obj.Connect)
                            {
                                Console.WriteLine("SEND --> " + msg);
                                obj.Send(msg);
                            }
                        }
                    }
                    return "[SEND]\t" + msg;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Client BroadCast lock");
                    return "[BroadCast Exception]\t" + e.Message;
                }
            }

            public bool BroadCastExcept(string msg, string exceptName)
            {
                try
                {
                    lock (member)
                    {
                        foreach (Client obj in member)
                        {
                            if (!obj.Client_Name.Equals(exceptName) && obj.Connect)
                            {
                                obj.Send(msg);
                            }
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public bool BroadCast(string msg, string names)
            {
                try
                {
                    string[] name = names.Split(';');
                    for (int i = 0; i < name.Length; i++)
                    {
                        lock (member)
                        {
                            foreach (Client obj in member)
                            {
                                if ((obj.Client_Name.Equals(name[i]) && (obj.Connect)))
                                {
                                    obj.Send(msg);
                                    Console.WriteLine("SEND => " + msg);
                                }
                            }
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public void CheckConnection()
            {
                try
                {
                    //Console.WriteLine("Information");
                    lock (member)
                    {
                        for (int i = member.Count - 1; i >= 0; i--)
                        {
                            Client obj = (Client)member[i];
                            if (!obj.Connect)
                            {
                                member.Remove(obj);
                            }
                        }
                    }
                    // Console.WriteLine("-------------Information---------------");

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message + " : " + e.StackTrace);
                }
            }
        }
    }
}
