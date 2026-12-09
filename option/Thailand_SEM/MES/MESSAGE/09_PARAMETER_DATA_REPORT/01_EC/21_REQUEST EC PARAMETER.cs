using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRoot( "message" )]
    public class REQUEST_EC_PARAMETER
    {
        //public class Header
        //{
        //    public string messagename = "REQUEST_EC_PARAMETER";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            [XmlArrayItemAttribute("ECNAME")]
            public List<string> ECNAMELIST = new List<string>();
        }

        public Header header = new Header("REQUEST_EC_PARAMETER");
        public Body body = new Body();
    }
}
