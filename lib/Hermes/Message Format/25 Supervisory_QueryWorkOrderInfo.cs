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
    public class QueryWorkOrderInfo : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string MachineId;

        public string QueryId;
        public string MagazineId;
        public int?   SlotId;
        public string Barcode;
        public string WorkOrderId;
        public string BatchId;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("QueryWorkOrderInfo");
            {
                wr.WriteAttributeString("MachineId", MachineId);

                if (QueryId.IsNullOrEmpty()) wr.WriteAttributeString("QueryId", QueryId);
                if (MagazineId.IsNullOrEmpty()) wr.WriteAttributeString("MagazineId", MagazineId);
                if (SlotId != null) wr.WriteAttributeString("SlotId", SlotId.ToString());
                if (Barcode.IsNullOrEmpty()) wr.WriteAttributeString("Barcode", Barcode);
                if (WorkOrderId.IsNullOrEmpty()) wr.WriteAttributeString("WorkOrderId", WorkOrderId);
                if (BatchId.IsNullOrEmpty()) wr.WriteAttributeString("BatchId", BatchId);
            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "QueryWorkOrderInfo")
                {
                    QueryId = rd.GetAttribute("QueryId", "");
                    MachineId = rd.GetAttribute("MachineId", "");
                    MagazineId = rd.GetAttribute("MagazineId", "");
                    SlotId = rd.GetAttribute("SlotId", "").ToInt();
                    Barcode = rd.GetAttribute("Barcode", "");
                    WorkOrderId = rd.GetAttribute("WorkOrderId", "");
                    BatchId = rd.GetAttribute("BatchId", "");
                }
            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }
}
