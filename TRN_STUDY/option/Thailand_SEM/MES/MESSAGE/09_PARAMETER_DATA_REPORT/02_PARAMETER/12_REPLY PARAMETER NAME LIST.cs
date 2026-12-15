using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_PARAMETER_NAME_LIST
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_PARAMETER_NAME_LIST";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string LOTNAME;
            public string RECIPEID;
            public string USERID;
            public List<P> NAMELIST = new List<P>();
        }

        //public class Return
        //{
        //    public string returncode;
        //    public string returnmessage;
        //}

        public Header header = new Header("REPLY_PARAMETER_NAME_LIST");
        public Body body = new Body();
        public Return @return = new Return();

        public void SetNameList( SVIDS svids )
        {
            if( svids == null || svids.SVIDs == null )
                return;

            foreach( var svid in svids.SVIDs.Values )
            {
                body.NAMELIST.Add( new P( svid.NAME, svid.LCL, svid.UCL, svid.UNIT, svid.CLASS ) );
            }
        }
    }

    public class P
    {
        public string NAME;
        public string LSL;
        public string USL;
        public string UNIT;
        public string CLASS;

        public P() { }

        public P( string name, string lcl, string ucl, string unit, string @class )
        {
            NAME = name;
            LSL = lcl;
            USL = ucl;
            UNIT = unit;
            CLASS = @class;
        }
    }
}
