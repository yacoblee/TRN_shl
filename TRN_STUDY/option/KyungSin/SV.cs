using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace KyungSin
{
    public class SV
    {
        #region base
        static SV _sv;
        static object _lock = new object();
        static readonly string _path = @"Settings\KyungSinSetting.json";

        public static SV Get()
        {
            if( _sv == null ) {
                lock( _lock ) {
                    JSON.FrJsonFile( out _sv, _path );
                    if( _sv == null ) {
                        _sv = new SV();
                    }
                }
            }
            return _sv;
        }

        public static void Set()
        {
            if( _sv == null ) {
                _sv = new SV();
            }
            JSON.ToJsonFile( _sv, _path );
        }
        #endregion

        public bool BarcodeUsed { get; set; } = false;
        public bool InputLogUsed { get; set; } = false;
        public string ComPort { get; set; } = "COM1";
    }
}
