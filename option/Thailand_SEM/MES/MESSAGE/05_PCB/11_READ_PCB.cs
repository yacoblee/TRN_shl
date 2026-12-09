using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class READ_PCB
    {
        //public class Header
        //{
        //    public string messagename = "READ_PCB";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string USERID;
            public string EESMODE;
            public string LOTNAME;
        }

        public Header header = new Header("READ_PCB");
        public Body body = new Body();
    }

}
