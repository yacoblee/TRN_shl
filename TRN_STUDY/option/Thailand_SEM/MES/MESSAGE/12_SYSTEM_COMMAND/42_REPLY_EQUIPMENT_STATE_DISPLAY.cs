using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRoot( "message" )]
    public class REPLY_EQUIPMENT_STATE_DISPLAY
    {
        public class Header
        {
            public string transactionid;
            public readonly string messagename = "REPLY_EQUIPMENT_STATE_DISPLAY";
        }
        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string APPLICATIONID;
            public string EQUIPMENTID;
            public string EQUIPMENTSTATEDISPLAY;
            public string USERID;
        }

        public Header header = new Header();
        public Body body = new Body();
        public Return @return = new Return();
    }
}
