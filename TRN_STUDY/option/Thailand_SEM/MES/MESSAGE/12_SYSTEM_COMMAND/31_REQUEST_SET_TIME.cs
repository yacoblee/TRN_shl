using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REQUEST_SET_TIME
    {
        //public class Header
        //{
        //    public string messagename = "REQUEST_SET_TIME";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string APPLICATIONID;
            public string EQUIPMENTID;
            public string SETTIME;
        }

        public Header header = new Header("REQUEST_SET_TIME");
        public Body body = new Body();
    }
}
