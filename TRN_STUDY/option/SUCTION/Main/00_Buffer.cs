using System;
using System.Text;
using System.Net.Sockets;

namespace RTSMProtocol
{
    public class MsgBuffer
    {
        public MsgBuffer( Socket s, int size )
        {
            socket = s;
            buffer = new byte[size];
            Array.Clear( buffer, 0, buffer.Length );
        }
        public MsgBuffer( Socket s, string msg )
        {
            socket = s;
            buffer = Encoding.ASCII.GetBytes( msg.Replace( "\0", "" ) );
            //buffer = Encoding.GetEncoding("iso-8859-1").GetBytes( msg );
        }

        public string Message
        {
            get
            {
                //return Encoding.GetEncoding( "iso-8859-1" ).GetString( buffer );
                return Encoding.ASCII.GetString( buffer ).Replace( "\0", "" );
                //return tmp.Replace( "\0", string.Empty );
            }
        }

        private byte[] buffer;
        public byte[] Buffer
        {
            get
            {
                return buffer;
            }
            set
            {
                buffer = value;
            }
        }

        private Socket socket;
        public Socket WorkingSocket
        {
            get
            {
                return socket;
            }
            set
            {
                socket = value;
            }
        }
    }
}
