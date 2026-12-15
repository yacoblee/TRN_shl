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
    public class BoardAvailable : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string           BoardId;
        public string           BoardIdCreatedBy;
        public FailedBoards     FailedBoard;
        public FlippedBoards    FlippedBoard;

        public string ProductTypeId;
        public string TopBarcode;
        public string BottomBarcode;
        public float? Length;
        public float? Width;
        public float? Thickness;
        public float? ConveyorSpeed;
        public float? TopClearanceHeight;
        public float? BottomClearanceHeight;
        public float? Weight;
        public string WorkOrderId;
        public string BatchId;
        public int? Route;
        public int? Action;
        public SB SubBoards;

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

            wr.WriteStartElement("BoardAvailable");
            {
                wr.WriteAttributeString("BoardId", BoardId);
                wr.WriteAttributeString("BoardIdCreatedBy", BoardIdCreatedBy);
                wr.WriteAttributeString("FailedBoard", FailedBoard.ToIntStr());
                if (ProductTypeId.IsNotNullOrEmpty()) wr.WriteAttributeString("ProductTypeId", ProductTypeId);
                wr.WriteAttributeString("FlippedBoard", FlippedBoard.ToIntStr());
                if (TopBarcode.IsNotNullOrEmpty()) wr.WriteAttributeString("TopBarcode", TopBarcode);
                if (BottomBarcode.IsNotNullOrEmpty()) wr.WriteAttributeString("BottomBarcode", BottomBarcode);
                if (Length != null) wr.WriteAttributeString("Length", Length.ToString());
                if (Width != null) wr.WriteAttributeString("Width", Width.ToString());
                if (Thickness != null) wr.WriteAttributeString("Thickness", Thickness.ToString());
                if (ConveyorSpeed != null) wr.WriteAttributeString("ConveyorSpeed", ConveyorSpeed.ToString());
                if (TopClearanceHeight != null) wr.WriteAttributeString("TopClearanceHeight", TopClearanceHeight.ToString());
                if (BottomClearanceHeight != null) wr.WriteAttributeString("BottomClearanceHeight", BottomClearanceHeight.ToString());
                if (Weight != null) wr.WriteAttributeString("Weight", Weight.ToString());
                if (WorkOrderId.IsNotNullOrEmpty()) wr.WriteAttributeString("WorkOrderId", WorkOrderId);
                if (BatchId.IsNotNullOrEmpty()) wr.WriteAttributeString("BatchId", BatchId);
                if (Route != null) wr.WriteAttributeString("Route", Route.ToString());
                if (Action != null) wr.WriteAttributeString("Action", Action.ToString());

                if (SubBoards != null)
                {
                    wr.WriteStartElement("SubBoards");
                    {
                        wr.WriteAttributeString("Pos", SubBoards.Pos.ToString());
                        if(SubBoards.Bc != null) wr.WriteAttributeString("Bc", SubBoards.Bc);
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
                if (rd.Name == "BoardAvailable")
                {
                    BoardId = rd.GetAttribute("BoardId", "");
                    BoardIdCreatedBy = rd.GetAttribute("BoardIdCreatedBy", "");
                    FailedBoard = rd.GetAttribute("FailedBoard", "").ToEnum<FailedBoards>();
                    ProductTypeId = rd.GetAttribute("ProductTypeId", "");
                    FlippedBoard = rd.GetAttribute("FlippedBoard", "").ToEnum<FlippedBoards>();
                    TopBarcode = rd.GetAttribute("TopBarcode", "");
                    BottomBarcode = rd.GetAttribute("BottomBarcode", "");
                    Length = rd.GetAttribute("Length", "").ToFloat();
                    Width = rd.GetAttribute("Width", "").ToFloat();
                    Thickness = rd.GetAttribute("Thickness", "").ToFloat();
                    ConveyorSpeed = rd.GetAttribute("ConveyorSpeed", "").ToFloat();
                    TopClearanceHeight = rd.GetAttribute("TopClearanceHeight", "").ToFloat();
                    BottomClearanceHeight = rd.GetAttribute("BottomClearanceHeight", "").ToFloat();
                    Weight = rd.GetAttribute("Weight", "").ToFloat();
                    WorkOrderId = rd.GetAttribute("WorkOrderId", "");
                    BatchId = rd.GetAttribute("BatchId", "");
                    Route = rd.GetAttribute("Route", "").ToInt();
                    Action = rd.GetAttribute("Action", "").ToInt();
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
    }

    public class SB
    {
        public int Pos;
        public string Bc;
        public Sts St;
    }
}
