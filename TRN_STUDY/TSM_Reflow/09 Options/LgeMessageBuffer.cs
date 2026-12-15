using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;

namespace TSM_Reflow.opt.LGE
{
    public class LGEMessageBuffer
    {
        public LGEMessageBuffer(Socket s, int size) {
            socket = s;
            buffer = new byte[size];
        }
        public LGEMessageBuffer(Socket s, string msg) {
            socket = s;
            //buffer = Encoding.ASCII.GetBytes( msg );
            buffer = Encoding.GetEncoding("iso-8859-1").GetBytes( msg );
        }

        public string Message {
            get {
                return Encoding.GetEncoding( "iso-8859-1" ).GetString( buffer );
                //return tmp.Replace( "\0", string.Empty );
            }
        }

        private byte[] buffer;
        public byte[] Buffer {
            get {
                return buffer;
            }
            set {
                buffer = value;
            }
        }

        private Socket socket;
        public Socket WorkingSocket {
            get {
                return socket;
            }
            set {
                socket = value;
            }
        }

    }
}
