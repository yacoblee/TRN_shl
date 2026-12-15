using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;

namespace TSM_Reflow.STF
{
	class ParseMessage
	{
		

		public static string CombineMessage( string okSign )
		{
			// IP 주소를 반환한다.
			IPHostEntry ipHost = Dns.GetHostEntry( Dns.GetHostName() );
			string myIP = string.Empty;
			for (int i = 0; i < ipHost.AddressList.Length; i++) {
				// IPv4 주소를 찾아서 myIP 변수에 대입한다.
				if (ipHost.AddressList[i].AddressFamily == AddressFamily.InterNetwork) {
					myIP = ipHost.AddressList[i].ToString();
					break;
				}

			}

			//string STX = Convert.ToString( (char)0x02 );
			//string ETX = Convert.ToString( (char) 0x03 );
			string STX = Convert.ToString( (char) 0x02 );
			string ETX = Convert.ToString( (char) 0x03 );
			return STX + myIP + "^" + okSign + ETX;
		}

		public static string ExtractModelName( string receivedData )
		{
			receivedData = RemoveHeadAndTail( receivedData );
			string[] values = receivedData.Split( '^' );

			return values[2];
		}

		private static string RemoveHeadAndTail( string receivedData )
		{
			string STX = Convert.ToString( (char) 0x02 );
			string ETX = Convert.ToString( (char) 0x03 );
			receivedData = receivedData.Replace( STX, "" );
			receivedData = receivedData.Replace( ETX, "" );
			return receivedData;
		}

		

		public static string TransLogMessage( string receivedData )
		{
			if (receivedData == null || receivedData == string.Empty) return "";

			string logMessage = string.Empty;

			receivedData = RemoveHeadAndTail( receivedData );
			string[] values = receivedData.Split( '^' );
			int i = 1;
			for (i = 1; i < values.Length - 1; i++)
			{
				logMessage += values[i];
				logMessage += ",";
			}
			logMessage += values[i];

			return logMessage;
		}

		public static bool IsIdentifyMessage(string message)
		{
			string STX = Convert.ToString( (char) 0x02 );
			string ETX = Convert.ToString( (char) 0x03 );
			return message.StartsWith( STX ) && message.EndsWith( ETX );
		}

		public static bool IsIdentifyServeIP( string message, string serverIp )
		{
			string removedMessage = RemoveHeadAndTail( message );
			string[] parameters = removedMessage.Split( '^' );
			string receivedServerIp = parameters[0];

			return receivedServerIp.Equals( serverIp );
		}
	}
}
