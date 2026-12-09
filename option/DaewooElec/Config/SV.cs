using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace DaewooElec
{
    public class SV
    {
        private static readonly object locker = new object();
        private static readonly string filePath = @"Settings\daewoo_elec.dat";
        private static SV sv;

        public static SV Get()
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

        public static void Set()
        {
            if( sv != null )
            {
                JSON.ToJsonFile( sv, filePath );
            }
        }

        public string DirPath { get; set; } = @"C:\MES2";
        
        public string EQID { get; set; } = "100";

        public string ServerIP { get; set; } = "127.0.0.1";
        public int ServerPort { get; set; } = 9000;
    }
}
