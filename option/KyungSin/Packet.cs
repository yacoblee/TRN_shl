using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KyungSin
{
    public class Packet
    {
        public bool IsResponse { get; set; } = false;
        public bool IsError { get; set; } = false;

        string msg;

        public Packet( string message )
        {
            msg = message;

            var type = message.Substring( 2, 1 );

            if( type == "$" )
                IsResponse = true;
            else if( type == "!" )
                IsError = true;
        }

        public string GetData()
        {
            var type = msg.Substring( 2, 1 );

            if( type == "$" && msg.Length > 15 * 4 )
            {
                return msg.Substring( 5, 15 * 4 );//.Remove( msg.Length - 3, 2 ).Remove( 0, 5 );
            }
            //else if( type == "!" ) {
            //    return msg.Remove( msg.Length - 3, 2 ).Remove( 0, 3 );
            //}
            else
            {
                return null;
            }
        }

        public static string Parse( string packet )
        {
            var type = packet.Substring( 2, 1 );

            if( type == "$" )
            {
                return packet.Remove( packet.Length - 3, 2 ).Remove( 0, 5 );
            }
            else if( type == "!" )
            {
                return packet.Remove( packet.Length - 3, 2 ).Remove( 0, 3 );
            }
            else
            {
                return null;
            }
        }

        public static string RD( int stAd, int edAd )
        {
            return $"01#RDD{stAd:00000}{edAd:00000}**";
        }

        public static string WD( int stAd, int edAd, string hex )
        {
            return $"01#WDD{stAd:00000}{edAd:00000}{hex}**";
        }

        public static string WCS( int stAd, bool on )
        {
            var data = on ? 1 : 0;
            return $"01#WCSR{stAd:0000}{data}**";
        }
    }
}
