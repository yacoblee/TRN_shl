using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference.Interfaces
{
    public interface IServer
    {
        int Port { get; set; }

        void Open();
        void Close();
        
        event TEvent Sent;
        event TEvent Received;
        event TEvent Connected;
    }
}
