using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class SET_PV_PARAMETER
    {
        //public class Header
        //{
        //    public string messagename = "SET_PV_PARAMETER";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string TRID;
            public string INTERVAL;
            [XmlArrayItemAttribute("PVNAME")]
            public List<string> PVNAMELIST = new List<string>();
        }

        public Header header = new Header("SET_PV_PARAMETER");
        public Body body = new Body();
    }
}
