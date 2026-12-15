using HermesLib;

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
    /// <summary>
    /// 제품이 투입 완료되고 앞 장비에 "StopTransport" 메시지를 보낸 후 바로 Supervisory System에 "BoardArrived" 메시지를 보낸다.
    /// </summary>
    [XmlRoot("Hermes")]
    public class BoardArrived : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string         MachineId;
        public int            UpstreamLaneId;
        public BoardTransfers BoardTransfer;
        public string         BoardId;
        public string         BoardIdCreatedBy;
        public FailedBoards   FailedBoard;
        public FlippedBoards  FlippedBoard;

        public string  UpstreamInterfaceId;
        public string  MagazineId;
        public int?    SlotId;
        public string  ProductTypeId;
        public string  TopBarcode;
        public string  BottomBarcode;
        public float?  Length;
        public float?  Width;
        public float?  Thickness;
        public float?  ConveyorSpeed;
        public float?  TopClearanceHeight;
        public float?  BottomClearanceHeight;
        public float?  Weight;
        public string  WorkOrderId;
        public string  BatchId;
        public int?    Route;
        public Actions? Action;

        public SB SubBoards;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("BoardArrived");
            {
                wr.WriteAttributeString("MachineId", MachineId);
                wr.WriteAttributeString("UpstreamLaneId", UpstreamLaneId.ToString());
                wr.WriteAttributeString("BoardTransfer", BoardTransfer.ToIntStr());
                wr.WriteAttributeString("BoardId", BoardId);
                wr.WriteAttributeString("BoardIdCreatedBy", BoardIdCreatedBy);
                wr.WriteAttributeString("FailedBoard", FailedBoard.ToIntStr());
                wr.WriteAttributeString("FlippedBoard", FlippedBoard.ToIntStr());

                if (UpstreamInterfaceId.IsNullOrEmpty()) wr.WriteAttributeString("UpstreamInterfaceId", UpstreamInterfaceId);
                if (MagazineId.IsNullOrEmpty()) wr.WriteAttributeString("MagazineId", MagazineId);
                if (SlotId != null) wr.WriteAttributeString("SlotId", SlotId.ToString());
                if (ProductTypeId.IsNullOrEmpty()) wr.WriteAttributeString("ProductTypeId", ProductTypeId);
                if (TopBarcode.IsNullOrEmpty()) wr.WriteAttributeString("TopBarcode", TopBarcode);
                if (BottomBarcode.IsNullOrEmpty()) wr.WriteAttributeString("BottomBarcode", BottomBarcode);
                if (Length != null) wr.WriteAttributeString("Length", Length.ToString());
                if (Width != null) wr.WriteAttributeString("Width", Width.ToString());
                if (Thickness != null) wr.WriteAttributeString("Thickness", Thickness.ToString());
                if (ConveyorSpeed != null) wr.WriteAttributeString("ConveyorSpeed", ConveyorSpeed.ToString());
                if (TopClearanceHeight != null) wr.WriteAttributeString("TopClearanceHeight", TopClearanceHeight.ToString());
                if (BottomClearanceHeight != null) wr.WriteAttributeString("BottomClearanceHeight", BottomClearanceHeight.ToString());
                if (Weight != null) wr.WriteAttributeString("Weight", Weight.ToString());
                if (WorkOrderId.IsNullOrEmpty()) wr.WriteAttributeString("WorkOrderId", WorkOrderId);
                if (BatchId.IsNullOrEmpty()) wr.WriteAttributeString("BatchId", BatchId);
                if (Route != null) wr.WriteAttributeString("Route", Route.ToString());
                if (Action != null) wr.WriteAttributeString("Action", Action.ToIntStr());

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
                if (rd.Name == "BoardArrived")
                {
                    MachineId = rd.GetAttribute("MachineId", "");
                    UpstreamLaneId = rd.GetAttribute("UpstreamLaneId", "").ToInt();
                    UpstreamInterfaceId = rd.GetAttribute("UpstreamInterfaceId", "");
                    MagazineId = rd.GetAttribute("MagazineId", "");
                    SlotId = rd.GetAttribute("SlotId", "").ToInt();

                    BoardTransfer = rd.GetAttribute("BoardTransfer", "").ToEnum<BoardTransfers>();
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
                    Action = rd.GetAttribute("Action", "")?.ToEnum<Actions>();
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
