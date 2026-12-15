using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SKHynix
{
    public class SV
    {
        #region Static
        private static SV _status;
        private static object _Lock = new object();
        private static string _FilePath = @"Settings\SKHYNIX.CFG";

        public static SV Get()
        {
            if( _status == null )
            {
                lock( _Lock )
                {
                    if( System.IO.File.Exists( _FilePath ) )
                    {
                        JSON.FrJsonFile( out _status, _FilePath );
                    }
                    else
                    {
                        _status = new SV();
                    }
                }
            }
            return _status;
        }

        public static void Set()
        {
            if( _status == null )
            {
                lock( _Lock )
                {
                    _status = new SV();
                }
            }
            JSON.ToJsonFile( _status, _FilePath );
        }
        #endregion

        enum RUN_MODE { UNKNOWN = 0, AUTO, MANUAL, AUTOSTOP, STOP, BYPASS, CLEAN, }
        public int RunMode { get; set; } = 0;
        enum EQP_STAT { UNKNOWN = 0, READY, IDLE, RUN, STOP, }
        public int EQStatus { get; set; } = 0;
        enum ALARM { NONE = 0, ABNORMAL, }
        public int AlarmStatus { get; set; } = 0;
        enum LOGIN { LOGOUT = 0, LOGIN, }
        public int LoginStatus { get; set; } = 0;

        // FOR BRCD
        private bool _useADC = false;
        public bool UseADC
        {
            get
            {
                return _useADC;
            }

            set
            {
                _useADC = value;
            }
        }
        public string EQPID { get; set; } = "";
        public string BARCODE { get; set; } = "";
        public string PGMID { get; set; } = "";
    }
}
