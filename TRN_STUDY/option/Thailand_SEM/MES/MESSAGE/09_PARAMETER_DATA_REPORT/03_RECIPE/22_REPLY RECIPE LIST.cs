using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_RECIPE_LIST
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_RECIPE_LIST";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string LOTNAME;
            public string USERID;
            [XmlArrayItemAttribute("RECIPEID")]
            public List<string> RECIPELIST = new List<string>();
        }

        //public class Return
        //{
        //    public string returncode = "0";
        //    public string returnmessage = " ";
        //}

        public Header header = new Header("REPLY_RECIPE_LIST");
        public Body body = new Body();
        public Return @return = new Return();

        public void SetRecipeList( List<string> recipeList )
        {
            if( recipeList == null )
                return;

            if( body == null )
                body = new Body();

            body.RECIPELIST = recipeList;
        }
    }
}
