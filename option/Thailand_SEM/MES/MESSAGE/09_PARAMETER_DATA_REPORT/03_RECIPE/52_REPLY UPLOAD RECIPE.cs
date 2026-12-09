using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_UPLOAD_RECIPE
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_UPLOAD_RECIPE";
        //}

        public class Body
        {
            public string RECIPEID;
            public string RECIPEPARAMETERNAME;
            public string RECIPEPARAMETERVALUE;
        }

        //public class Return
        //{
        //    public string returncode = "0";
        //    public string returnmessage = " ";
        //}

        public Header header = new Header("REPLY_UPLOAD_RECIPE");
        public Body body = new Body();
        public Return @return = new Return();
    }
}
