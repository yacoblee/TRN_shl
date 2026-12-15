using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_START_PCB
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_START_PCB";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string USERID;
            public string LOTNAME;
        }

        //public class Return
        //{
        //    public string returncode;
        //    public string returnmessage;
        //}

        public Header header = new Header("REPLY_START_PCB");
        public Body body = new Body();
        public Return @return = new Return();
    }
}
