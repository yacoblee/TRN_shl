using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EunilInterface.Settings
{
    public class EunilCommunicationSettings
    {
        public bool Enabled { get; set; } = false;

        public bool AutoConnect { get; set; } = true;

        public string PortName { get; set; } = "COM1";

        public int BaudRate { get; set; } = 19200;

        public Parity Parity { get; set; } = Parity.Odd;

        public int DataBits { get; set; } = 8;

        public StopBits StopBits { get; set; } = StopBits.One;

        public int ResponseTimeoutMilliseconds { get; set; } = 2000;

        public int MaxRetryCount { get; set; } = 5;

        public int ReconnectIntervalMilliseconds { get; set; } = 5000;
    }
}
