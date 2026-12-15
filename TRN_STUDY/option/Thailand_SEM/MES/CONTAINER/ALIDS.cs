using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public class ALIDS
    {
        protected static ALIDS _ALIDS;
        protected static object _Lock = new object();
        protected static string _FilePath = @".\SEMT\ALID.json";

        public static ALIDS Get()
        {
            if( _ALIDS == null )
            {
                lock( _Lock )
                {
                    if( System.IO.File.Exists( _FilePath ) )
                    {
                        JSON.FrJsonFile( out _ALIDS, _FilePath );
                    }
                    else
                    {
                        _ALIDS = new ALIDS();
                    }
                }
            }
            return _ALIDS;
        }
        public static void Set()
        {
            lock( _Lock )
            {
                if( _ALIDS == null )
                {
                    _ALIDS = new ALIDS();
                }
                JSON.ToJsonFile( _ALIDS, _FilePath );
            }
        }

        public Dictionary<string, ALID> ALIDs;

        private string[] defaultLevels = new string[51]
        {
            "A", "C", "B", "C", "B",
            "C", "C", "C", "C", "C",
            "B", "B", "B", "B", "B",
            "C", "C", "C", "C", "B",
            "C", "C", "C", "C", "B",
            "C", "C", "C", "C", "C",
            "B", "C", "C", "C", "C",
            "C", "C", "C", "C", "C",
            "C", "C", "C", "C", "C",
            "C", "C", "C", "C", "C",
            "C",
        };

        public ALIDS()
        {
            ALIDs = new Dictionary<string, ALID>();

            for( int i = 0; i < 51; i++ )
            {
                ALIDs.Add( $"{9000 + i}", new ALID( $"{9000 + i}", defaultLevels[i], "" ) );
            }
        }
    }
}
