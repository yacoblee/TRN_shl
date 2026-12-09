using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using TsmTCP;
using TsmReference;
using TsmReference.Interfaces;

namespace TSM_Reflow.opt.TMS
{
    public class TcpLinkerContainer
    {
        private bool _isFore;
        private string _ipAddress;
        private int _port;
        private TcpClient _client;
        private CancellationTokenSource _cancelToken;

        public bool IsFore
        {
            get
            {
                return _isFore;
            }

            set
            {
                _isFore = value;
            }
        }

        public string IpAddress
        {
            get
            {
                return _ipAddress;
            }

            set
            {
                _ipAddress = value;
            }
        }

        public int Port
        {
            get
            {
                return _port;
            }

            set
            {
                _port = value;
            }
        }

        public TcpClient Client
        {
            get
            {
                return _client;
            }

            set
            {
                _client = value;
            }
        }

        public CancellationTokenSource CancelToken
        {
            get
            {
                return _cancelToken;
            }

            set
            {
                _cancelToken = value;
            }
        }

        public TcpLinkerContainer(TcpClient client, string ip, int port)
        {
            Client = client;
            IpAddress = ip;
            Port = port;
        }
    }
}
