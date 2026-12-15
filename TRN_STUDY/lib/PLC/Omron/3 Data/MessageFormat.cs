using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Omron
{
    public class MessageFormat
    {
        public const byte READ_HEADER = 0;
        public const byte WRITE_HEADER = 1;
        public const byte WRITE_TIME_HEADER = 2;

        public byte rw;
        public int startAddress;
        public int count;
        public string value;
        private string Commands;

        public MessageFormat( byte rw, int startAddress, int count, string value = null )
        {
            this.rw = rw;
            this.startAddress = startAddress;
            this.count = count;
            this.value = value;
            this.Commands = String.Empty;
        }

        private int getDay( DayOfWeek dow )
        {
            if( dow.Equals( DayOfWeek.Sunday ) )
                return 0;
            if( dow.Equals( DayOfWeek.Monday ) )
                return 1;
            if( dow.Equals( DayOfWeek.Tuesday ) )
                return 2;
            if( dow.Equals( DayOfWeek.Wednesday ) )
                return 3;
            if( dow.Equals( DayOfWeek.Thursday ) )
                return 4;
            if( dow.Equals( DayOfWeek.Friday ) )
                return 5;
            return 6;
        }

        public string getCommand()
        {
            if( Commands.Equals( String.Empty ) )
            {
                Commands = setCommand();
            }
            return Commands;
        }

        private string setCommand()
        {
            if( rw == READ_HEADER )
            {
                return $"RD{startAddress:0000}{count:0000}";
            }
            else if( rw == WRITE_TIME_HEADER )
            {
                value = String.Format( "{0:mmssddHHyyMM}", DateTime.Now );
                value += String.Format( "{0:0000}", getDay( DateTime.Now.DayOfWeek ) );
                return $"WD{startAddress:0000}{value}";
            }
            return $"WD{startAddress:0000}{value}";
        }

        public string GetMessage()
        {
            var add = startAddress;
            var msg = getCommand();
            var cnt = count;

            return msg;
        }

        public static string GetCheckSumHexString( string message )
        {
            if( message.Length > 0 )
            {
                char[] c = message.ToCharArray();
                int bcc = Convert.ToInt32( c[0] );
                for( int i = 1; i < c.Length; i++ )
                {
                    bcc ^= Convert.ToInt32( c[i] );
                }
                return String.Format( "{0:X2}", bcc );
            }
            return "";
        }
    }
}
