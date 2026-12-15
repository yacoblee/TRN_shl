using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public partial class REF
    {
        public static string JOB_FILE_EXTENSION = ".tsm";

        public const int B00 = 0x0001;
        public const int B01 = 0x0002;
        public const int B02 = 0x0004;
        public const int B03 = 0x0008;
        public const int B04 = 0x0010;
        public const int B05 = 0x0020;
        public const int B06 = 0x0040;
        public const int B07 = 0x0080;
        public const int B08 = 0x0100;
        public const int B09 = 0x0200;
        public const int B10 = 0x0400;
        public const int B11 = 0x0800;
        public const int B12 = 0x1000;
        public const int B13 = 0x2000;
        public const int B14 = 0x4000;
        public const int B15 = 0x8000;

        public static int[] CONVEYOR_SPEED_VALUES = { B12, B14 };
        //public static int N2_VALUES = A13;
        public static int[] BLOWER_VALUES = { B00, B01, B02, B03, B04 };

        public static int SetOn( int value, int target )
        {
            if( !IsOn( value, target ) )
            {
                value += target;
            }
            return value;
        }

        public static int SetOff( int value, int target )
        {
            if( IsOn( value, target ) )
            {
                value -= target;
            }
            return value;
        }

        public static bool IsOn( int value, int target )
        {
            return (value & target) == target;
        }
    }
}
