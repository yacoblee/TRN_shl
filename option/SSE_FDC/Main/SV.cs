using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SE_FDC_LSC
{
    public class SV
    {
        #region static
        private static readonly object locker = new object();
        private static readonly string filePath = "Settings\\SE_FDC_V2.dat";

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
                            sv = new SV();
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

        public string ParmiFilePath { get; set; } = @"\\192.168.0.1\D:\BoatLotData\LotInfo.ini";

        public string LocalDataPath => @"ParmiData";

        public string ReadData { get; set; }

        public string HeaderRegex { get; set; } = @"\[\w*\]";
        public string LotidRegex { get; set; } = @"LOTID=\w*\.*\w*";
        public string PartidRegex { get; set; } = @"PARTID=\w*\.*\-*\w*\-*\w*";
        public string LotTypeRegex { get; set; } = @"LOT_TYPE=\w*";
        public string StepSeqRegex { get; set; } = @"STEP_SEQ=\w*\-*\w*";
        public string QtyRegex { get; set; } = @"QTY=\w*";

        public string Header { get; set; }
        public string Lotid { get; set; }
        public string Partid { get; set; }
        public string LotType { get; set; }
        public string StepSeq { get; set; }
        public string Qty { get; set; }
    }
}
