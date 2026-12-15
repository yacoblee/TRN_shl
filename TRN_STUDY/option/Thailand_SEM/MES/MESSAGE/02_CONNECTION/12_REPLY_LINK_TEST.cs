using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_LINK_TEST
    {
        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID = "";
            public string IPADDRESS = "";
        }

        public Header header = new Header("REPLY_LINK_TEST");
        public Body body = new Body();
        public Return @return = new Return();
    }
}
