using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REQUEST_UPLOAD_RECIPE
    {
        //public class Header
        //{
        //    public string messagename = "REQUEST_UPLOAD_RECIPE";
        //}

        public class Body
        {
            public string RECIPEID;
        }

        public Header header = new Header("REQUEST_UPLOAD_RECIPE");
        public Body body = new Body();
    }
}
