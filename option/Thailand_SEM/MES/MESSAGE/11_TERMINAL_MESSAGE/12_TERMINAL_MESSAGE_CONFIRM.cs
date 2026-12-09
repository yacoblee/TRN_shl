using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class TERMINAL_MESSAGE_CONFIRM
    {
        //public class Header
        //{
        //    public string messagename = "TERMINAL_MESSAGE_CONFIRM";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string HOSTMESSAGE;
        }

        //public class Return
        //{
        //    public string returncode;
        //    public string returnmessage;
        //}

        public Header header = new Header("TERMINAL_MESSAGE_CONFIRM");
        public Body body = new Body();
        public Return @return = new Return();
    }
}
