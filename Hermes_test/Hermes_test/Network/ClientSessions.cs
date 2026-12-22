using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Hermes_test.Network
{
    public class ClientSessions
    {

        public TcpClient Client { get; private set; }
        public NetworkStream Stream { get; private set; }
        public string RemoteName { get; private set; }
        public StringBuilder RxBuffer { get; } = new StringBuilder();
        public Thread RecvThread { get; set; }



        public ClientSessions(TcpClient client){

            Client = client;
            Stream = Client.GetStream();
            RemoteName = client.Client.RemoteEndPoint.ToString();            
        }

        public void Close()
        {
            try { Stream.Close(); } catch { }
            try { Client.Close(); } catch { }
        }



    }
}
