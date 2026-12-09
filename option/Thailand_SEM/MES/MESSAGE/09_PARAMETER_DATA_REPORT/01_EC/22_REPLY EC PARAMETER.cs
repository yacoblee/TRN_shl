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
    public class REPLY_EC_PARAMETER
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_EC_PARAMETER";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string LOTNAME;
            public string RECIPEID;
            public string USERID;
            public EcValueList ECVALUELIST = new EcValueList();
        }

        public class EcValueList : IXmlSerializable
        {
            private List<ECID> ecValueList = new List<ECID>();

            public void SetEcValueList( List<ECID> ecValueList )
            {
                this.ecValueList = ecValueList;
            }

            public XmlSchema GetSchema()
            {
                return null; // 항상 null 리턴 (Reserved)
            }

            public void WriteXml( XmlWriter writer )
            {
                foreach( var prm in ecValueList )
                {
                    writer.WriteElementString( prm.NAME, prm.VALUE );
                }
            }

            public void ReadXml( XmlReader reader )
            {
                reader.MoveToContent();
                reader.Read();
            }
        }

        //public class Return
        //{
        //    public string returncode;
        //    public string returnmessage;
        //}

        public Header header = new Header("REPLY_EC_PARAMETER");
        public Body body = new Body();
        public Return @return = new Return();

        public void SetEcValueList( List<ECID> ecValueList )
        {
            body.ECVALUELIST.SetEcValueList( ecValueList );
        }
    }
}
