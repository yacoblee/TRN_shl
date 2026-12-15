using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace KyungSin2
{
    public class SV
    {
        #region Static
        private static readonly object Locker = new object();
        private static readonly string FilePath = @"Settings\KyungSin.json";
        private static SV Sv;

        public static SV Get
        {
            get
            {
                if( Sv == null )
                {
                    lock( Locker )
                    {
                        JSON.FrJsonFile( out Sv, FilePath );
                        if( Sv == null )
                            Sv = new SV();
                    }
                }
                return Sv;
            }
        }

        public static void Set()
        {
            if( Sv != null )
            {
                lock( Locker )
                {
                    JSON.ToJsonFile( Sv, FilePath );
                }
            }
        }
        #endregion

        public bool UseScanner { get; set; } = false;

        public bool UseInputLog { get; set; } = false;

        public bool UseRecipeCheck { get; set; } = false;

        public List<string[]> BarcodeInfos { get; set; } = new List<string[]>();
    }
}
