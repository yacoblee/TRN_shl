using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TSM_Reflow
{
    public class Command
    {
        public const byte READ_HEADER = 0;
        public const byte WRITE_HEADER = 1;
        public const byte WRITE_TIME_HEADER = 2;

        public const string READ_DATA_AREA_HEADER = "RD";
        public const string WRITE_DATA_AREA_HEADER = "WD";

        public byte Mode;
        public int StartAddress;
        public int count;
        public string value;
        private string Commands;

        public Command( byte rw, int startAddress, int count, string value )
        {
            this.Mode = rw;
            this.StartAddress = startAddress;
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
            if( Commands.Equals( String.Empty ) ) {
                Commands = setCommand();
            }
            return Commands;
        }
        private string setCommand()
        {
            if( Mode == READ_HEADER ) {
                return $"@01{READ_DATA_AREA_HEADER}{StartAddress:0000}{count:0000}";
            }
            else if( Mode == WRITE_TIME_HEADER ) {
                value = String.Format( "{0:mmssddHHyyMM}", DateTime.Now );
                value += String.Format( "{0:0000}", getDay( DateTime.Now.DayOfWeek ) );
                return $"@01{WRITE_DATA_AREA_HEADER}{StartAddress:0000}{value}";
            }
            return $"@01WD{StartAddress:0000}{value}";
        }
    }
}
