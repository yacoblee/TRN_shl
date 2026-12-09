using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace TsmTCP.Interface
{
    public interface ISocket
    {
        event TEvent Received;
        event TEvent Sent;
        event TEvent Connected;

        string IP { get; set; }

        int Port { get; set; }

        void Open();
        
        void Close();

        void Send(string msg);
    }
}
