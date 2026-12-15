using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REQUEST_RECIPE_BODY
    {
        //public class Header
        //{
        //    public string messagename = "REQUEST_RECIPE_BODY";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string RECIPEID;
        }

        public Header header = new Header("REQUEST_RECIPE_BODY");
        public Body body = new Body();
    }
}
