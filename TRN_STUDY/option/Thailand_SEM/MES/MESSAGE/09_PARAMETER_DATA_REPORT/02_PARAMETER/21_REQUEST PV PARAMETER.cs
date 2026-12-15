using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRoot( "message" )]
    public class REQUEST_PV_PARAMETER
    {
        //public class Header
        //{
        //    public string messagename = "REQUEST_PV_PARAMETER";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            [XmlArrayItem("PVNAME")]
            public List<string> PVNAMELIST = new List<string>();
        }

        public Header header = new Header("REQUEST_PV_PARAMETER");
        public Body body = new Body();
    }
}
