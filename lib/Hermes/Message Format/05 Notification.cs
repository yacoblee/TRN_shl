using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml;
using System.Xml.Serialization;

using TsmReference;
using System.Globalization;

namespace HermesLib
{
    [XmlRoot("Hermes")]
    public class Notification : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public NotificationCodes NotificationCode;
        public Severity Severity;
        public string Description;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("Notification");
            {
                wr.WriteAttributeString("NotificationCode", NotificationCode.ToIntStr());
                wr.WriteAttributeString("Severity", Severity.ToIntStr());
                wr.WriteAttributeString("Description", Description);
            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "Notification")
                {
                    NotificationCode = rd.GetAttribute("NotificationCode", "").ToEnum<NotificationCodes>();
                    Severity = rd.GetAttribute("Severity", "").ToEnum<Severity>();
                    Description = rd.GetAttribute("Description", "");
                }
            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }
}
