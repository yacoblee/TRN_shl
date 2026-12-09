using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_RECIPE_BODY
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_RECIPE_BODY";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string LOTNAME;
            public string RECIPEID;
            public string USERID;
            public RecipeBodyList RECIPEBODYLIST = new RecipeBodyList();
        }

        //public class Return
        //{
        //    public string returncode = "0";
        //    public string returnmessage = " ";
        //}

        public Header header = new Header("REPLY_RECIPE_BODY");
        public Body body = new Body();
        public Return @return = new Return();

        public void SetRecipeBodyList(RecipeBodyList recipebodylist)
        {
            body.RECIPEBODYLIST = recipebodylist;
        }
    }

    //public class RecipeBodyList
    //{
    //}
}
