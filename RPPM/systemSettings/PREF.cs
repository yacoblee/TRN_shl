using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace RPPM
{
    public partial class PREF
    {
        private static readonly object _getLocker = new object();
        private static readonly object _setLocker = new object();
        private static readonly string _FileName = "Rppm.pref";
        private static PREF _Pref;

        public static PREF Get()
        {
            if( _Pref == null )
            {
                lock( _getLocker )
                {
                    JSON.FrJsonFile( out _Pref, _FileName );
                    if( _Pref == null )
                    {
                        _Pref = new PREF();
                    }
                }
            }
            return _Pref;
        }

        public static void Set()
        {
            if( _Pref != null )
            {
                lock( _setLocker )
                {
                    JSON.ToJsonFile( _Pref, _FileName );
                }
            }
        }
    }

    public partial class PREF
    {
        public bool RightToLeft { get; set; } = false;

        public bool IsWafer { get; set; } = false;

        public bool UseDebugLog { get; set; }

    }
}
