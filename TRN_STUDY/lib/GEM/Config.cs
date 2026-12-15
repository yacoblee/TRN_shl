using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace TSM_Reflow.SEM.GEM
{
    public class GemCfg
    {
        private static GemCfg _cfg;

        private GemCfg() { }

        public static GemCfg Get()
        {
            if (_cfg == null)
            {
                lock (typeof( GemCfg ))
                    _cfg = new GemCfg();
            }
            return _cfg;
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

        public string EQID = "";
        public string MDLN = "Reflow03";
        public string SoftRev = "V 2.4";
        public string Mode = "PASSIVE";
        public string IP = "127.0.0.1";
        public int Port = 5000;
        public int DeviceID = 0;
        public int T3 = 45;
        public int T5 = 5;
        public int T6 = 6;
        public int T7 = 7;
        public int T8 = 8;
        public int LinkInterval = 30;
        public int Retry = 3;
        public string ModelType = "72";
        public int DefaultCommState = 1;
        public DEFAULT DefaultControlState = DEFAULT.ONLINE_REMOTE;
        public int CommRequestTimeout = 5;
        public int TimeFormat = 16;
        public int IdleTime;

        public bool SpoolEnabled = false;
        public uint MaxSpoolSize = 1000;
        public uint MaxSpoolTransmit = 0;
        public bool SpoolOverwrite = false;


        public static void Save(string filePath)
        {
            TXmlManager.ToFile<GemCfg>( filePath, _cfg );
        }

        public static void Load(string filePath)
        {
            _cfg = TXmlManager.FromFile<GemCfg>( filePath );
        }

        //public void Load()
        //{
        //    Config cfg = TXmlManager.FromFile<Config>( @"GEM.xml" );
        //    Mode = cfg.Mode;
        //    IP = cfg.IP;
        //    Port = cfg.Port;
        //    DeviceID = cfg.DeviceID;
        //    T3 = cfg.T3;
        //    T5 = cfg.T5;
        //    T6 = cfg.T6;
        //    T7 = cfg.T7;
        //    T8 = cfg.T8;
        //    LinkInterval = cfg.LinkInterval;
        //    Retry = cfg.Retry;
        //    ModelType = cfg.ModelType;
        //    ModelName = cfg.ModelName;
        //    DefaultCommState = cfg.DefaultCommState;
        //    DefaultControlState = cfg.DefaultControlState;
        //    CommRequestTimeout = cfg.CommRequestTimeout;
        //    SoftRev = cfg.SoftRev;
        //    TimeFormat = cfg.TimeFormat;
        //    IdleTime = cfg.IdleTime;
        //    SpoolInfo = cfg.SpoolInfo;
        //}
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
