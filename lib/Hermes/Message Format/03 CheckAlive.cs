using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;

using TsmReference;

namespace HermesLib
{
    [XmlRoot("Hermes")]
    public class CheckAlive : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public CheckAliveType? Type;
        public string Id;

        public string ToMessage()
        {
            return XML.ToString(this);
        }

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("CheckAlive");
            {
                if (Type != null)
                {
                    wr.WriteAttributeString("Type", Type.ToIntStr());
                }
                if (Id.IsNotNullOrEmpty())
                {
                    wr.WriteAttributeString("Id", Id);
                }
            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "CheckAlive")
                {
                    Type = rd.GetAttribute("Type")?.ToEnum<CheckAliveType>();
                    Id = rd.GetAttribute("Id");
                }
            }
        }
    }
}
