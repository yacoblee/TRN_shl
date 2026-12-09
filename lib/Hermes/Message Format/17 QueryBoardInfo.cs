using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Schema;
using System.Xml;
using System.Xml.Serialization;

using TsmReference;

namespace HermesLib
{
    [XmlRoot("Hermes")]
    public class QueryBoardInfo : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string TopBarcode;
        public string BottomBarcode;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("QueryBoardInfo");
            {
                if (TopBarcode.IsNotNullOrEmpty()) wr.WriteAttributeString("TopBarcode", TopBarcode);
                if (BottomBarcode.IsNotNullOrEmpty()) wr.WriteAttributeString("BottomBarcode", BottomBarcode);

            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "QueryBoardInfo")
                {
                    TopBarcode = rd.GetAttribute("TopBarcode", "");
                    BottomBarcode = rd.GetAttribute("BottomBarcode", "");

                }
            }

        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }
}
