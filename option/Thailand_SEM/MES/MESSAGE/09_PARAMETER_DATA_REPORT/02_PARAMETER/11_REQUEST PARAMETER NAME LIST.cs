using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRoot( "message" )]
    public class REQUEST_PARAMETER_NAME_LIST
    {
        //public class Header
        //{
        //    public string messagename = "REQUEST_PARAMETER_NAME_LIST";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
        }

        public Header header = new Header("REQUEST_PARAMETER_NAME_LIST");
        public Body body = new Body();
    }
}
