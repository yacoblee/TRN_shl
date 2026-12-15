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
    public class Command : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        /// <summary>
        /// 0: command undefined -> discard
        /// 1: lock input conveyor
        /// 2: unlock input conveyor
        /// 3: request pause
        /// 4: confirm pause
        /// 5: resume operation
        /// 6~999: reserved for future use
        /// 1000~: customer defined commands
        /// </summary>
        public int CommandNo;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("Command");
            {
                wr.WriteAttributeString("Command", CommandNo.ToString());
            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "Command")
                {
                    CommandNo = rd.GetAttribute("Command", "").ToInt();
                }
            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }
}
