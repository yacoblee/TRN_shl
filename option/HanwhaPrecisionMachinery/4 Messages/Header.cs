using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class Header
    {
        public string KEYID { get; set; }

        public string COMMANDTYPE { get; set; }

        public string MSG { get; set; }
    }

    public enum MsgType
    {
        CONNECTION_LOGIN,
        EQP_INFO,
        CONNECTION_CHECK,
        EQP_STATUS,
        RECIPE_LIST,
        RECIPE_CHANGE,
        RECIPE_CHANGE_STATUS,
        BARCODE_READ,

    }
}
