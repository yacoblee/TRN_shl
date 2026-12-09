using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRoot( "message" )]
    public class REPORT_PV_PARAMETER
    {
        //public class Header
        //{
        //    public string messagename = "REPORT_PV_PARAMETER";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string LOTNAME;
            public string RECIPEID;
            public string PRODUCTID;
            public string STEP;
            public string USERID;
            public ParameterList PARAMETERLIST = new ParameterList();
        }

        public class ParameterList : IXmlSerializable
        {
            private List<SVID> parameterList = new List<SVID>();

            public void SetParameterList( List<SVID> parameterList )
            {
                this.parameterList = parameterList;
            }

            public XmlSchema GetSchema()
            {
                return null; // 항상 null 리턴 (Reserved)
            }

            public void WriteXml( XmlWriter writer )
            {
                if( parameterList == null )
                    return;

                foreach( var prm in parameterList )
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
        //    public string returncode = "0";
        //    public string returnmessage = " ";
        //}

        public Header header = new Header("REPORT_PV_PARAMETER");
        public Body body = new Body();
        public Return @return = new Return("0","");

        public void SetParameterList( List<SVID> parameterList )
        {
            body.PARAMETERLIST.SetParameterList( parameterList );
        }
    }
}
