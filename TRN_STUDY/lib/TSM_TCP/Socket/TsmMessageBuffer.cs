using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.Net.Sockets;

namespace TsmTCP
{
	public class TsmMessageBuffer
	{
		private byte[] m_buffer;

		public byte[] Buffer { get { return m_buffer; } }

		public string Message
		{
			get { 
				string tmp = Encoding.UTF8.GetString( m_buffer );
				return tmp.Replace("\0", string.Empty);
			}
			set { m_buffer = Encoding.UTF8.GetBytes( value ); }
		}
		
		private Socket m_workingSocket;

		public Socket WorkingSocket { get { return m_workingSocket; } }

		//public bool IsValidity { get { return ComputeValidity(); } }

		public TsmMessageBuffer (Socket workingSocket, int bufferSize)
		{
			m_workingSocket = workingSocket;
			m_buffer = new byte[bufferSize];
			Array.Clear( m_buffer, 0, m_buffer.Length );
		}

		public TsmMessageBuffer (Socket workingSocket, string message)
		{
			m_workingSocket = workingSocket;

			m_buffer = new byte[message.Length];
			Array.Clear( m_buffer, 0, m_buffer.Length );
			Message = message;
		}

		//public bool ComputeValidity ()
		//{
		//	string message = Message;

		//	if (message == null || message == string.Empty) {
		//		return false;
		//	}

		//	if (message.StartsWith( "{" ) && message.EndsWith( "}" )) {
		//		return true;
		//	}

		//	return false;
		//}
	}
}
