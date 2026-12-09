using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Collections;
using System.Runtime.InteropServices;

namespace NamkangControls
{
    public class NSocketServer
    {
        Socket server;
        Thread th;
        ClientGroup cgroup;

        public bool showedRTPMs;
        public bool showedRPPMs;
        public bool NavigatorMode;

        private String currentJobName = "";
        private bool useSECSGEM;

        private bool _open;

        public NSocketServer(bool showedRTPMs, bool showedRPPMs, bool NavigatorMode)
        {
            this.showedRTPMs = showedRTPMs;
            this.showedRPPMs = showedRPPMs;
            this.NavigatorMode = NavigatorMode;
        }

        public delegate void ServerReadHandler(string message, string name);
        public event ServerReadHandler ServerRead;
        protected void OnServerRead(string message, string name)
        {
            if (ServerRead != null)
                ServerRead(message, name);
        }

        public String SetCurrentJobName
        {
            get
            {
                return currentJobName;
            }
            set
            {
                if (string.IsNullOrEmpty(currentJobName) || !currentJobName.ToUpper().Equals(value.ToUpper()))
                {
                    currentJobName = value;
                    SendJobName();
                }
            }
        }

        public bool SetUseSECSGEM
        {
            get
            {
                return useSECSGEM;
            }
            set
            {
                useSECSGEM = value;
                SendSECSGEM(useSECSGEM);
            }
        }

        //public bool ReflowStandby { get; set; } = false;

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

        public void Close()
        {
            try
            {
                //SendReflowReady(false);
                SendMain();

                if (cgroup != null)
                {
                    cgroup.Dispose();
                }
                if (th != null && th.IsAlive)
                {
                    //th.Abort();
                    th.Join(1000); // 160511, Change by KMH
                    th = null;
                }
                if (server != null)
                {
                    server.Shutdown(SocketShutdown.Both);
                    server.Close();
                    server = null;
                }
            }
            catch (Exception)
            {
                if (server != null)
                {
                    server.Close();
                    server = null;
                }
            }
        }

        public void AcceptClient()
        {
            try
            {
                IPEndPoint ipep = new IPEndPoint(IPAddress.Any, NSocketUtils.SOCKET_PORT);
                server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                server.Bind(ipep);
                server.Listen(20);

                _open = server.IsBound;

                while (true)
                {
                    Socket client = server.Accept();
                    cgroup.CheckConnection();
                    if (client.Connected)
                    {
                        Client obj = new Client(client, this);
                        cgroup.AddMember(obj);

                        //SendReflowReady(ReflowStandby);
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        public void WriteCVS(float v)
        {
            BroadCast(NSocketUtils.CONVEYOR_SPEED + v.ToString());
        }

        public void WriteRearCVS(float v)
        {
            BroadCast(NSocketUtils.REAR_CONVEYOR_SPEED + v.ToString());
        }

        public void BroadcastN2PV(float value)
        {
            BroadCast(NSocketUtils.N2_PPM + value.ToString());
        }

        public void WriteCurrentPPM(string value)
        {
            BroadCast(NSocketUtils.CURRENT_PPM + value);
        }

        public void WriteTotalPPM(string value)
        {
            BroadCast(NSocketUtils.TOTAL_PPM + value);
        }

        public void WriteTemps(string temps)
        {
            BroadCast(NSocketUtils.TEMP + temps);
        }

        public void WriteSVTemps(string temps)
        {
            BroadCast(NSocketUtils.SV_TEMP + temps);
        }

        public void WriteBottomTemps(string temps)
        {
            BroadCast(NSocketUtils.TEMP_BOTTOM + temps);
        }

        public void WritePCBIN(int i)
        {
            BroadCast(NSocketUtils.PCB_IN + i);
        }

        public void WritePCBOUT(int i)
        {
            BroadCast(NSocketUtils.PCB_OUT + i);
        }

        public void SendNavigator()
        {
            BroadCast(NSocketUtils.SHOW_NAVIGATOR);
        }

        public void SendMain()
        {
            BroadCast(NSocketUtils.SHOW_MAIN);
        }

        private void SendJobName()
        {
            BroadCast(NSocketUtils.JOB_NAME + currentJobName);
        }

        public void SendSECSGEM(bool use)
        {
            BroadCast(NSocketUtils.SECS_GEM + (use ? "1" : "0"));
        }

        public void SendBarcode(string barcode)
        {
            BroadCast(NSocketUtils.BARCODE + barcode);
        }

        public void SendCloseRTPM()
        {
            BroadCast(NSocketUtils.RTPM_CLOSE);
        }

        public void SendCloseRPPM()
        {
            BroadCast(NSocketUtils.RPPM_CLOSE);
        }

        //public void SendReflowReady( bool reflowReady )
        //{
        //    BroadCast( NSocketUtils.REFLOW_READY + reflowReady.ToString() );
        //}


        public bool BroadCast(string msg)
        {
            if (cgroup != null)
            {
                return cgroup.BroadCast(msg);
            }
            return false;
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

        // 260727 jdh
        public List<string> GetClientName()
        {
            return cgroup.GetClientName();
        }
        // 260727 jdh
        public void CheckConnection()
        {
            cgroup.CheckConnection();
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
            NSocketServer server;

            public Client(Socket client, NSocketServer server)
            {
                this.client = client;
                this.server = server;

                //IPEndPoint ip = (IPEndPoint)this.client.RemoteEndPoint;
                //this.client_ip = ip.Address.ToString();

                try
                {
                    th = new Thread(new ThreadStart(Receive));
                    th.IsBackground = true;
                    th.Start();
                }
                catch (Exception)
                {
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
                catch (Exception)
                {
                }
            }

            public void Receive()
            {
                try
                {
                    while (client != null && client.Connected)
                    {
                        byte[] data = this.ReceiveData();
                        string msg = Encoding.Default.GetString(data).Trim();
                        if (msg != null)
                        {
                            Console.WriteLine("Program Name : " + msg);
                            if (msg.Equals(NSocketUtils.JOB_NAME))
                            {
                                Send(NSocketUtils.JOB_NAME + server.SetCurrentJobName);
                            }
                            else if (msg.StartsWith(NSocketUtils.PROGRAM_NAME))
                            {
                                if (client_name == null)
                                {
                                    client_name = msg.Substring(NSocketUtils.PROGRAM_NAME.Length);
                                    //Console.WriteLine("Program Name : " + client_name + " :" + server.showedRPPMs + " : " + server.showedRTPMs);
                                    //server.cgroup.CheckConnection();
                                    Send(NSocketUtils.SECS_GEM + (server.SetUseSECSGEM ? "1" : "0"));
                                    if (server.showedRTPMs || server.showedRPPMs)
                                    { //Client에서 접속되면 이름을 전송함. MMI보다 다른 프로그램이 먼저 실행되었을 때,
                                        if (server.NavigatorMode)
                                        {
                                            server.SendNavigator();
                                        }
                                        if (server.showedRTPMs && client_name.Equals(NSocketUtils.TSM_RTPMS_NAME))
                                        {
                                            server.showedRTPMs = false;
                                        }
                                        if (server.showedRPPMs && client_name.Equals(NSocketUtils.TSM_RPPMS_NAME))
                                        {
                                            server.showedRPPMs = false;
                                        }
                                    }
                                }
                            }
                            else if (msg.StartsWith(NSocketUtils.CLIENT_BYE))
                            {
                                server.OnServerRead(NSocketUtils.SHOW_MAIN, client_name);
                                //Console.WriteLine("CLIENT_BYE : " + client_name + " :" + server.cgroup.Length);
                                server.cgroup.DeleteMember(client_name);
                            }
                            else if (msg.StartsWith(NSocketUtils.SHOW_NAVIGATOR))
                            {
                                server.OnServerRead(msg, client_name);
                                server.cgroup.CheckConnection();
                                if (server.NavigatorMode)
                                {
                                    if (server.BroadCastExcept(NSocketUtils.SHOW_NAVIGATOR, client_name))
                                    {
                                    }
                                }
                            }
                            else
                            {
                                server.OnServerRead(msg, client_name);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Dispose();
                    Console.WriteLine("check error : " + ex);
                }
            }

            public void Send(string msg)
            {
                try
                {
                    if (client.Connected)
                    {
                        byte[] data = Encoding.Default.GetBytes(msg);
                        this.SendData(data);
                    }
                    else
                    {
                        Console.WriteLine("Send : " + client_name);
                    }
                }
                catch (Exception)
                {
                }
            }

            public void SendData(byte[] data)
            {
                try
                {
                    int total = 0;
                    int size = data.Length;
                    int left_data = size;
                    int send_data = 0;

                    byte[] data_size = new byte[4];
                    data_size = BitConverter.GetBytes(size);
                    send_data = this.client.Send(data_size);

                    while (total < size)
                    {
                        send_data = this.client.Send(data, total, left_data, SocketFlags.None);
                        total += send_data;
                        left_data -= send_data;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("SendData : " + client_name + " :" + ex);
                }
            }

            private byte[] ReceiveData()
            {
                try
                {
                    int total = 0;
                    int size = 0;
                    int left_data = 0;
                    int recv_data = 0;

                    byte[] data_size = new byte[4];
                    recv_data = this.client.Receive(data_size, 0, 4, SocketFlags.None);
                    size = BitConverter.ToInt32(data_size, 0);
                    left_data = size;

                    byte[] data = new byte[size];

                    while (total < size)
                    {
                        recv_data = this.client.Receive(data, total, left_data, 0);
                        if (recv_data == 0)
                        {
                            break;
                        }
                        total += recv_data;
                        left_data -= recv_data;
                    }

                    return data;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ReceiveData : " + client_name + " :" + ex);
                    return null;
                }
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

            public void DeleteMember(string name)
            {
                int index = 0;
                foreach (Client obj in member)
                {
                    // 260727 jdh
                    if (name != null && obj.Client_Name.Equals(name))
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

            public bool BroadCast(string msg)
            {
                try
                {
                    lock (member)
                    {
                        foreach (Client obj in member)
                        {
                            if (obj.Connect)
                                obj.Send(msg);
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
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
                            Console.WriteLine(i + " : " + obj.Client_Name + "[" + obj.Connect + "]");
                            if (!obj.Connect || !(obj.Client_Name == NSocketUtils.TSM_RTPMS_NAME || obj.Client_Name == NSocketUtils.TSM_RPPMS_NAME))
                            {
                                member.Remove(obj);
                            }
                            else
                            {
                                //Console.WriteLine(i + " : " + obj.Client_Name + "[" + obj.Connect + "]");
                            }
                        }
                    }
                    // Console.WriteLine("-------------Information---------------");

                }
                catch
                {

                }
            }

            // 260727 jdh
            public List<string> GetClientName()
            {
                List<string> list = new List<string>();
                try
                {
                    lock (member)
                    {
                        for (int i = member.Count - 1; i >= 0; i--)
                        {
                            Client obj = (Client)member[i];
                            list.Add(obj.Client_Name);
                        }
                    }
                }
                catch
                {

                }
                return list;
            }

        }
    }
}
