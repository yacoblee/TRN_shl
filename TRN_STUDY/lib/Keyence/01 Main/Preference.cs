using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TsmReference;

namespace KeyenceIOEthernet
{
    public class Preference
    {
        #region Base
        private static string _filePath = @"Keyence.pref";
        private static object _lock = new object();
        private static Preference _pref;

        public static Preference Get()
        {
            if( _pref == null )
            {
                lock( _lock )
                {
                    JSON.FrJsonFile( out _pref, _filePath );
                    if( _pref == null )
                        _pref = new Preference();
                }
            }
            return _pref;
        }

        public static void Set()
        {
            if( _pref == null )
            {
                _pref = new Preference();
            }
            JSON.ToJsonFile( _pref, _filePath );
        } 
        #endregion

        public Preference()
        {

        }

        public int Port { get; set; }
    }
}
