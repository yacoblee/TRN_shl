using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPORT_EQUIPMENT_STATE
    {
        //public class Header
        //{
        //    public string messagename = "REPORT_EQUIPMENT_STATE";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string LOTNAME;
            public string EQUIPMENTSTATE;
            public string PRODUCTIONTYPE;
            public string PRODUCTID;
            public string USERID;
            public string EESMODE;
        }

        public Header header = new Header("REPORT_EQUIPMENT_STATE");
        public Body body = new Body();
    }

}
