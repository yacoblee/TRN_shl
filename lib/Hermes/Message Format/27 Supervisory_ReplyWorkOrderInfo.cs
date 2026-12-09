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
    public class ReplyWorkOrderInfo : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string  WorkOrderId;
        public string  BatchId;
        public Statuses Status;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("ReplyWorkOrderInfo");
            {
                wr.WriteAttributeString("WorkOrderId", WorkOrderId);
                if (BatchId.IsNullOrEmpty()) wr.WriteAttributeString("BatchId", BatchId);
                wr.WriteAttributeString("Status", Status.ToIntStr());
            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "ReplyWorkOrderInfo")
                {
                    WorkOrderId = rd.GetAttribute("WorkOrderId", "");
                    BatchId = rd.GetAttribute("BatchId", "");
                    Status = rd.GetAttribute("Status", "").ToEnum<Statuses>();
                }
            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }
}
