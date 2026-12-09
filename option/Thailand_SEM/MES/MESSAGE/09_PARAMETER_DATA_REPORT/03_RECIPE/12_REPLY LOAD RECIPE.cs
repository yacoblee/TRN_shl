using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_LOAD_RECIPE
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_LOAD_RECIPE";
        //}

        public class Body
        {
            public string LOTNAME;
            public string PRODUCTID;
            public string RECIPEID;
        }

        //public class Return
        //{
        //    public string returncode;
        //    public string returnmessage;
        //}

        public Header header = new Header("REPLY_LOAD_RECIPE");
        public Body body = new Body();
        public Return @return = new Return();
    }
}
