using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace LGE
{
    public partial class SVAL
    {
        private static object getlocker = new object();
        private static object setlocker = new object();
        private static string filePath = "Settings\\LGE.ini";
        private static SVAL sval;

        public static SVAL Get()
        {
            if( sval == null )
            {
                lock( getlocker )
                {
                    JSON.FrJsonFile( out sval, filePath );
                    if( sval == null )
                        sval = new SVAL();
                }
            }
            return sval;
        }

        public static void Set()
        {
            if( sval != null )
            {
                lock( setlocker )
                    JSON.ToJsonFile( sval, filePath );
            }
        }
    }

    public partial class SVAL
    {
        public string IP { get; set; } = "127.0.0.1";
        public int PORT { get; set; } = 9999;

        public int AliveInterval { get; set; } = 3000;

        public int TimeoutInterval { get; set; } = 3000;

        public string Line { get; set; }

        public string Lane { get; set; }

        public string Workface { get; set; }

        public string RecipeDirPath { get; set; }
    }
}
