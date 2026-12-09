using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public partial class SV
    {
        private static string filepath = @"Settings\SEM_SettingValues.dat";
        private static object locker = new object();
        private static SV sv;

        public static SV Get()
        {
            if( sv == null )
            {
                lock( locker )
                {
                    JSON.FrJsonFile( out sv, filepath );
                    if( sv == null )
                    {
                        sv = new SV();
                        Set();
                    }
                }
            }
            return sv;
        }

        public static void Set()
        {
            if( sv != null )
            {
                lock( locker )
                {
                    JSON.ToJsonFile( sv, filepath );
                }
            }
        }
    }

    /// <summary>
    /// SETTING VALUES IN UI.
    /// </summary>
    public partial class SV
    {
        public enum EES { OFFLINE, TRACKIN, RMS }

        public enum PRODTYPE { MASS = 0, TEST }

        //--------------------------------------------------

        public string NET_NAME { get; set; } = "MES";

        public bool UseMES { get; set; } = true;

        public int PORT { get; set; } = 7000;

        public string EQUIPMENTID { get; set; } = "";

        public string IPADDRESS { get; set; } = "";

        public EES EESMODE { get; set; } = EES.OFFLINE;

        public PRODTYPE PRODUCTIONTYPE { get; set; } = PRODTYPE.MASS;

        public string STEP { get; set; } = "1";

    }
}
