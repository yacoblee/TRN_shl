using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPORT_MODIFIED_RECIPE
    {
        //public class Header
        //{
        //    public string messagename = "REPORT_MODIFIED_RECIPE";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string RECIPEID;
            public string USERID;
            public string EESMODE;
            public RecipeBodyList RECIPEBODYLIST = new RecipeBodyList();
        }

        public Header header = new Header("REPORT_MODIFIED_RECIPE");
        public Body body = new Body();
    }

}
