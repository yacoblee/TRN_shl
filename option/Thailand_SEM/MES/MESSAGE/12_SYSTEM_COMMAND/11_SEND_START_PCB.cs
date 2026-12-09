using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class SEND_START_PCB
    {
        //public class Header
        //{
        //    public string messagename = "SEND_START_PCB";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string USERID;
            public string PRODUCTID;
            public string SEGMENTID;
            public string CURRENTQTY;
            public string MARKINGCODE;
            public string LOTNAME;
            public string RESULT;
        }

        public Header header = new Header("SEND_START_PCB");
        public Body body = new Body();
    }
}
