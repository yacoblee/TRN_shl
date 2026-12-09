using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class TERMINAL_MESSAGE_SEND
    {
        //public class Header
        //{
        //    public string messagename = "TERMINAL_MESSAGE_SEND";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string HOSTMESSAGE;
        }

        public Header header = new Header("TERMINAL_MESSAGE_SEND");
        public Body body = new Body();
    }
}
