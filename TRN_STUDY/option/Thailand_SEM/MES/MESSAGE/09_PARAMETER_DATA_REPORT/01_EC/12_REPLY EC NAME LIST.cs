using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_EC_NAME_LIST
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_EC_NAME_LIST";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string LOTNAME;
            public string RECIPEID;
            public string USERID;
            [XmlArrayItemAttribute("ECNAME")]
            public List<string> ECNAMELIST = new List<string>();
        }

        //public class Return
        //{
        //    public string returncode;
        //    public string returnmessage;
        //}

        public Header header = new Header("REPLY_EC_NAME_LIST");
        public Body body = new Body();
        public Return @return = new Return("0", "");

        public void SetEcNameList( ECIDS ecids )
        {
            if( ecids == null || ecids.ECIDs == null )
                return;

            body.ECNAMELIST.Clear();
            foreach( var ecid in ecids.ECIDs.Values )
            {
                body.ECNAMELIST.Add( ecid.NAME );
            }
        }
    }
}
