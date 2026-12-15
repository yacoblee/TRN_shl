using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.NetworkInformation;

namespace TsmReference
{
    public static class SocketReference
    {
        public static bool CheckPortAvailable( int port )
        {
            IPGlobalProperties igp = IPGlobalProperties.GetIPGlobalProperties();
            TcpConnectionInformation[] tcis = igp.GetActiveTcpConnections();

            foreach( TcpConnectionInformation tci in tcis )
            {
                if( tci.LocalEndPoint.Port == port )
                {
                    return false;
                }
            }

            return true;
        }

        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach( var ip in host.AddressList )
            {
                if( ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork )
                {
                    return ip.ToString();
                }
            }
            throw new Exception( "Local IP Address Not Found!" );
        }

        public static string GetLocalIPAddress( string name )
        {
            foreach( NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces() )
            {
                if( ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet )
                {
                    if( ni.Name.StartsWith( name.Trim() ) )
                    {
                        foreach( UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses )
                        {
                            if( ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork )
                            {
                                return ip.Address.ToString();
                            }
                        }
                    }
                }
            }
            return "";
        }
    }
}
