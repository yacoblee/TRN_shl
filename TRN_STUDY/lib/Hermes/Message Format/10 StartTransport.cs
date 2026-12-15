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
    public class StartTransport : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string BoardId;
        public float? ConveyorSpeed;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("StartTransport");
            {
                wr.WriteAttributeString("BoardId", BoardId);
                if (ConveyorSpeed != null) wr.WriteAttributeString("ConveyorSpeed", ConveyorSpeed.ToString());
            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "StartTransport")
                {
                    BoardId = rd.GetAttribute("BoardId", "");
                    ConveyorSpeed = rd.GetAttribute("ConveyorSpeed", "").ToFloat();
                }
            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }

}
