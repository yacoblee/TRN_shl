using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using TsmReference;

namespace PJELEC
{
    public class SV
    {
        #region STATIC
        private static readonly object locker = new object();
        private static readonly string filePath = @"Settings\PJELEC.dat";

        private static SV sv;

        public static SV Get
        {
            get
            {
                if( sv == null )
                {
                    lock( locker )
                    {
                        JSON.FrJsonFile( out sv, filePath );
                        if( sv == null )
                        {
                            sv = new SV();
                        }
                    }
                }

                return sv;
            }
        }

        public static void Set()
        {
            if( sv != null )
            {
                lock( locker )
                {
                    JSON.ToJsonFile( sv, filePath );
                }
            }
        }
        #endregion

        public bool MesEnabled { get; set; } = false;
        public string MesPort { get; set; } = "5000";
        public string MesEQUIP_ID { get; set; } = "EQUIPID";
        public decimal NoResponseWaitTime { get; set; } = 60;

        public bool ScannerEnabled { get; set; } = false;
        //public string ScannerIP { get; set; } = "192.168.0.1";
        //public string ScannerPort { get; set; } = "11000";

        public string ScannerPortName { get; set; }
        public string ScannerBaudrate { get; set; } = "19200";
        public string ScannerDataBits { get; set; } = "8";
        public StopBits ScannerStopBits { get; set; } = StopBits.One;
        public Parity ScannerParity { get; set; } = Parity.None;

        public decimal ScannerDelayTime { get; set; } = 3;
    }
}
