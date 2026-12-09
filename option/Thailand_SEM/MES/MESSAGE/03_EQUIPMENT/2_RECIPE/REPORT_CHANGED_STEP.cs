using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPORT_CHANGED_STEP
    {
        //public class Header
        //{
        //    public string messagename = "REPORT_CHANGED_STEP";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string RECIPEID;
            public string USERID;
            public string EESMODE;
            public string STEP;
            public RecipeBodyList RECIPEBODYLIST = new RecipeBodyList();
        }


        public Header header = new Header("REPORT_CHANGED_STEP");
        public Body body = new Body();
    }

    public class RecipeBodyList : IXmlSerializable
    {
        private List<string> nameList = new List<string>();
        private List<string> valueList = new List<string>();

        public void SetRecipeBodyList( List<string> nameList, List<string> valueList )
        {
            this.nameList = nameList;
            this.valueList = valueList;
        }

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml( XmlWriter writer )
        {
            if( nameList?.Count == valueList?.Count )
            {
                for( int i = 0; i < nameList?.Count; i++ )
                {
                    writer.WriteElementString( nameList[i], valueList[i] );
                }
            }
        }

        public void ReadXml( XmlReader reader )
        {
            reader.MoveToContent();
            reader.Read();
        }
    }
}
