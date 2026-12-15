using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPORT_ALARM_DATA
    {
        //public class Header { public string messagename = "REPORT_ALARM_DATA"; }

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string ALARMCODE;
            public string ALARMID;
            public string ALARMMESSAGE;
            public string LOTNAME;
            public string PRODUCTID;
            public string USERID;
            public string EESMODE;
        }

        public Header header = new Header("REPORT_ALARM_DATA");
        public Body body = new Body();
    }
}
