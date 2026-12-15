using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace KeyenceHandScanner
{
    public class Config
    {
        private static object _lock = new object();
        private static string _filePath = @"KeyenceHandScanner.cfg";
        private static Config _cfg;
        public static Config Get()
        {
            if( _cfg == null )
            {
                lock( _lock )
                {
                    JSON.FrJsonFile( out _cfg, _filePath );
                    if( _cfg == null )
                        _cfg = new Config();
                }
            }
            return _cfg;
        }
        public static void Set()
        {
            if( _cfg == null )
            {
                _cfg = new Config();
            }
            JSON.ToJsonFile( _cfg, _filePath );
        }

        public string Header { get; set; } = "";
        public string Terminater { get; set; } = "\r";
        public string Port { get; set; } = "COM1";
        public int Boudrate { get; set; } = 115200;
    }
}
