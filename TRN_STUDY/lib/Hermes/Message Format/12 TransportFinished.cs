using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

using TsmReference;

namespace HermesLib
{
    [XmlRoot("Hermes")]
    public class TransportFinished : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public TransferStates TransferState;
        public string BoardId;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("TransportFinished");
            {
                wr.WriteAttributeString("TransferState", TransferState.ToIntStr());
                wr.WriteAttributeString("BoardId", BoardId);

            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "TransportFinished")
                {
                    TransferState = rd.GetAttribute("TransferState", "").ToEnum<TransferStates>();
                    BoardId = rd.GetAttribute("BoardId", "");
                }
            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }
}
