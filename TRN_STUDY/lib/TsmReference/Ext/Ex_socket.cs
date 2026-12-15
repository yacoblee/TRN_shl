using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public static class Ex_socket
    {
        public static string GetRemoteIP(this Socket src)
        {
            var ipep = src.RemoteEndPoint as IPEndPoint;
            if (ipep != null)
            {
                return ipep.Address.ToString();
            }
            return null;
        }
        public static int GetRemotePort(this Socket src)
        {
            var ipep = src.RemoteEndPoint as IPEndPoint;
            if (ipep != null)
            {
                return ipep.Port;
            }
            return -1;
        }
        public static string GetMyIP(this Socket src)
        {
            var ipep = src.LocalEndPoint as IPEndPoint;
            if (ipep != null)
            {
                return ipep.Address.ToString();
            }
            return null;
        }
        public static int GetMyPort(this Socket src)
        {
            var ipep = src.LocalEndPoint as IPEndPoint;
            if (ipep != null)
            {
                return ipep.Port;
            }
            return -1;
        }
    }
}
