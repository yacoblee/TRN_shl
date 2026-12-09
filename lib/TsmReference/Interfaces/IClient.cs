using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference.Interfaces
{
    public interface IClient
    {
        string IP { get; set; }
        int Port { get; set; }

        void Start();
        void Stop();
        
        event TEvent Sent;
        event TEvent Received;
        event TEvent Connected;
    }
}
