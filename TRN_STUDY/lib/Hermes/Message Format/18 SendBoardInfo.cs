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
    public class SendBoardInfo : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string BoardId;
        public string BoardIdCreatedBy;
        public FailedBoards FailedBoard;
        public FlippedBoards FlippedBoard;
        public string TopBarcode;
        public string BottomBarcode;

        public string ProductTypeId;
        public float? Length;
        public float? Width;
        public float? Thickness;
        public float? TopClearanceHeight;
        public float? BottomClearanceHeight;
        public string WorkOrderId;
        public string BatchId;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("SendBoardInfo");
            {
                wr.WriteAttributeString("BoardId", BoardId);
                wr.WriteAttributeString("BoardIdCreatedBy", BoardIdCreatedBy);
                wr.WriteAttributeString("FailedBoard", FailedBoard.ToIntStr());
                wr.WriteAttributeString("FlippedBoard", FlippedBoard.ToIntStr());
                wr.WriteAttributeString("TopBarcode", TopBarcode);
                wr.WriteAttributeString("BottomBarcode", BottomBarcode);

                if (ProductTypeId.IsNullOrEmpty()) wr.WriteAttributeString("ProductTypeId", ProductTypeId);
                if (Length != null) wr.WriteAttributeString("Length", Length.ToString());
                if (Width != null) wr.WriteAttributeString("Width", Width.ToString());
                if (Thickness != null) wr.WriteAttributeString("Thickness", Thickness.ToString());
                if (TopClearanceHeight != null) wr.WriteAttributeString("TopClearanceHeight", TopClearanceHeight.ToString());
                if (BottomClearanceHeight != null) wr.WriteAttributeString("BottomClearanceHeight", BottomClearanceHeight.ToString());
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
                if (rd.Name == "SendBoardInfo")
                {
                    BoardId = rd.GetAttribute("BoardId", "");
                    BoardIdCreatedBy = rd.GetAttribute("BoardIdCreatedBy", "");
                    FailedBoard = rd.GetAttribute("FailedBoard", "").ToEnum<FailedBoards>();
                    FlippedBoard = rd.GetAttribute("FlippedBoard", "").ToEnum<FlippedBoards>();
                    TopBarcode = rd.GetAttribute("TopBarcode", "");
                    BottomBarcode = rd.GetAttribute("BottomBarcode", "");

                    ProductTypeId = rd.GetAttribute("ProductTypeId", "");
                    Length = rd.GetAttribute("Length", "").ToFloat();
                    Width = rd.GetAttribute("Width", "").ToFloat();
                    Thickness = rd.GetAttribute("Thickness", "").ToFloat();
                    TopClearanceHeight = rd.GetAttribute("TopClearanceHeight", "").ToFloat();
                    BottomClearanceHeight = rd.GetAttribute("BottomClearanceHeight", "").ToFloat();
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
