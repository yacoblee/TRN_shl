using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace HSMS
{
    public class Preference
    {
        private static Preference _cfg;

        private static object _Lock = new object();

        public static Preference Get()
        {
            if( _cfg == null )
            {
                lock( _Lock )
                {
                    Load( @"HSMS.json" );
                    if( _cfg == null )
                        _cfg = new Preference();
                }
            }
            return _cfg;
        }

        public static void Set()
        {
            Save( @"HSMS.json" );
        }

        private static void Save( string filePath )
        {
            JSON.ToJsonFile( _cfg, filePath );
        }

        private static void Load( string filePath )
        {
            JSON.FrJsonFile( out _cfg, filePath );
        }

        public enum CONTROL
        {
            UNKOWN = 0,
            OFFLINE = 1,
            LOCAL = 2,
            REMOTE = 3,
        }

        public enum DEFAULT
        {
            OFFLINE = 0,
            HOST_OFFLINE = 1,
            ONLINE_LOCAL = 2,
            ONLINE_REMOTE = 3,
        }

        //public string EQID = "";
        public string ModelName = "";
        public string SoftRev = "V 2.4";
        public string Mode = "ACTIVE";
        public string IP = "127.0.0.1";
        public int Port = 5000;
        public int DeviceID = 0;
        public int T3 = 45;
        public int T5 = 5;
        public int T6 = 6;
        public int T7 = 7;
        public int T8 = 8;
        public int LinkTestInterval = 30;
        public bool PassiveMode = false;
        public int EstablishCommRetryTimer = 60;
        public int Retry = 3;
        public string ModelType = "72";
        public int DefaultCommState = 1;
        public DEFAULT DefaultControlState = DEFAULT.ONLINE_REMOTE;
        public int CommRequestTimeout = 5;
        public int TimeFormat = 16;
        public int IdleTime;

        public int MaxSpoolSize = 1000;
        public int MaxSpoolTransmit = 0;
        public bool SpoolEnabled = false;
        public bool SpoolOverwrite = false;

        public string LogFilePath = @"LOG\GEM.LOG";
        public int LogRetention = 30;

        public string FormatFileName = "FORMAT.SML";
        public int FormatCheckUse = 1;
    }

    public class _spoolinfo_
    {

    };

    public class PortInfo
    {
        public bool m_bJOBSTART = false;
        public string m_strRCMD = "";
        public string m_strPPID = "";
    }
}
