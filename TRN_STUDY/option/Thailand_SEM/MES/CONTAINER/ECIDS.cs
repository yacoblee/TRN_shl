using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public class ECIDS
    {
        protected static ECIDS _ECIDS;
        protected static object _Lock = new object();
        protected static string _FilePath = @".\SEMT\ECID.json";

        public static ECIDS Get()
        {
            if( _ECIDS == null )
            {
                lock( _Lock )
                {
                    if( System.IO.File.Exists( _FilePath ) )
                    {
                        JSON.FrJsonFile( out _ECIDS, _FilePath );
                    }
                    else
                    {
                        _ECIDS = new ECIDS();
                    }
                }
            }
            return _ECIDS;
        }

        public static void Set()
        {
            lock( _Lock )
            {
                if( _ECIDS == null )
                {
                    _ECIDS = new ECIDS();
                }
                JSON.ToJsonFile( _ECIDS, _FilePath );
            }

        }

        public Dictionary<string, ECID> ECIDs;

        public ECIDS()
        {
            ECIDs = new Dictionary<string, ECID>();
        }
    }
}
