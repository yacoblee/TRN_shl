using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRoot( "message" )]
    public class REQUEST_LOAD_RECIPE
    {
        //public class Header
        //{
        //    public string messagename = "REQUEST_LOAD_RECIPE";
        //}

        public class Body
        {
            public string LOTNAME;
            public string PRODUCTID;
            public string RECIPEID;
        }

        public Header header = new Header("REQUEST_LOAD_RECIPE");
        public Body body = new Body();
    }
}
