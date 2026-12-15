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
    public class SendWorkOrderInfo : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string           QueryId;
        public string           WorkOrderId;
        public string           BatchId;
        public string           BoardId;
        public string           BoardCreatedBy;
        public FailedBoards?    FailedBoard;
        public string           ProductTypeId;
        public FlippedBoards?   FlippedBoard;
        public string           TopBarcode;
        public string           BottomBarcode;
        public float?           Length;
        public float?           Width;
        public float?           Thickness;
        public float?           ConveyorSpeed;
        public float?           TopClearanceHeight;
        public float?           BottomClearanceHeight;
        public float?           Weight;
        public int?             Route;

        public SB SubBoards;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("SendWorkOrderInfo");
            {
                if (QueryId.IsNullOrEmpty()) wr.WriteAttributeString("QueryId", QueryId);
                if (WorkOrderId.IsNullOrEmpty()) wr.WriteAttributeString("WorkOrderId", WorkOrderId);
                if (BatchId.IsNullOrEmpty()) wr.WriteAttributeString("BatchId", BatchId);
                if (BoardId.IsNullOrEmpty()) wr.WriteAttributeString("BoardId", BoardId);
                if (BoardCreatedBy.IsNullOrEmpty()) wr.WriteAttributeString("BoardCreatedBy", BoardCreatedBy);
                if (FailedBoard != null) wr.WriteAttributeString("FailedBoard", FailedBoard.ToIntStr());
                if (ProductTypeId.IsNullOrEmpty()) wr.WriteAttributeString("ProductTypeId", ProductTypeId);
                if (FlippedBoard != null) wr.WriteAttributeString("FlippedBoard", FlippedBoard.ToIntStr());
                if (TopBarcode.IsNullOrEmpty()) wr.WriteAttributeString("TopBarcode", TopBarcode);
                if (BottomBarcode.IsNullOrEmpty()) wr.WriteAttributeString("BottomBarcode", BottomBarcode);
                if (Length != null) wr.WriteAttributeString("Length", Length.ToString());
                if (Width != null) wr.WriteAttributeString("Width", Width.ToString());
                if (Thickness != null) wr.WriteAttributeString("Thickness", Thickness.ToString());
                if (ConveyorSpeed != null) wr.WriteAttributeString("ConveyorSpeed", ConveyorSpeed.ToString());
                if (TopClearanceHeight != null) wr.WriteAttributeString("TopClearanceHeight", TopClearanceHeight.ToString());
                if (BottomClearanceHeight != null) wr.WriteAttributeString("BottomClearanceHeight", BottomClearanceHeight.ToString());
                if (Weight != null) wr.WriteAttributeString("Weight", Weight.ToString());
                if (Route != null) wr.WriteAttributeString("Route", Route.ToString());

                if (SubBoards != null)
                {
                    wr.WriteStartElement("SubBoards");
                    {
                        wr.WriteAttributeString("Pos", SubBoards.Pos.ToString());
                        if (SubBoards.Bc.IsNotNullOrEmpty()) wr.WriteAttributeString("Bc", SubBoards.Bc);
                        wr.WriteAttributeString("St", SubBoards.St.ToIntStr());
                    }
                    wr.WriteEndElement();
                }

            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "SendWorkOrderInfo")
                {
                    QueryId = rd.GetAttribute("QueryId", "");
                    WorkOrderId = rd.GetAttribute("WorkOrderId", "");
                    BatchId = rd.GetAttribute("BatchId", "");
                    BoardId = rd.GetAttribute("BoardId", "");
                    BoardCreatedBy = rd.GetAttribute("BoardCreatedBy", "");
                    FailedBoard = rd.GetAttribute("FailedBoard", "")?.ToEnum<FailedBoards>();
                    ProductTypeId = rd.GetAttribute("ProductTypeId", "");
                    FlippedBoard = rd.GetAttribute("FlippedBoard", "")?.ToEnum<FlippedBoards>();
                    TopBarcode = rd.GetAttribute("TopBarcode", "");
                    BottomBarcode = rd.GetAttribute("BottomBarcode", "");
                    Length = rd.GetAttribute("Length", "").ToFloat();
                    Width = rd.GetAttribute("Width", "").ToFloat();
                    Thickness = rd.GetAttribute("Thickness", "").ToFloat();
                    ConveyorSpeed = rd.GetAttribute("ConveyorSpeed", "").ToFloat();
                    TopClearanceHeight = rd.GetAttribute("TopClearanceHeight", "").ToFloat();
                    BottomClearanceHeight = rd.GetAttribute("BottomClearanceHeight", "").ToFloat();
                    Weight = rd.GetAttribute("Weight", "").ToFloat();
                    Route = rd.GetAttribute("Route", "").ToInt();
                }
                else if (rd.Name == "SubBoards")
                {
                    SubBoards = new SB()
                    {
                        Pos = rd.GetAttribute("Pos", "").ToInt(),
                        Bc = rd.GetAttribute("Bc", ""),
                        St = rd.GetAttribute("St", "").ToEnum<Sts>(),
                    };
                }
            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }
}