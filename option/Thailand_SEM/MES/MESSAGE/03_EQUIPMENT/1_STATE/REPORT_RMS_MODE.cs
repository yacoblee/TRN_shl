using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRoot( "message" )]
    public class REPORT_RMS_MODE
    {
        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string USERID;
            public string EESMODE;
        }

        public Header header = new Header("REPORT_RMS_MODE");
        public Body body = new Body();
    }
}
