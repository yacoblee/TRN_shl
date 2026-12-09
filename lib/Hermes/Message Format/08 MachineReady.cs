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
    public class MachineReady : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public FailedBoards     FailedBoard;
        public string           ForecastId;
        public string           BoardId;
        public string           ProductTypeId;
        public FlippedBoards?   FlippedBoard;
        public float?           Length;
        public float?           Width;
        public float?           Thickness;
        public float?           ConveyorSpeed;
        public float?           TopClearanceHeight;
        public float?           BottomClearanceHeight;
        public float?           Weight;
        public string           WorkOrderId;
        public string           BatchId;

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

            wr.WriteStartElement("MachineReady");
            {
                wr.WriteAttributeString("FailedBoard", FailedBoard.ToIntStr());
                if (ForecastId.IsNotNullOrEmpty()) wr.WriteAttributeString("ForecastId", ForecastId);
                if (BoardId.IsNotNullOrEmpty()) wr.WriteAttributeString("BoardId", BoardId);
                if (ProductTypeId.IsNotNullOrEmpty()) wr.WriteAttributeString("ProductTypeId", ProductTypeId);
                if (FlippedBoard != null) wr.WriteAttributeString("FlippedBoard", FlippedBoard.ToIntStr());

                if (Length != null) wr.WriteAttributeString("Length", Length.ToString());
                if (Width != null) wr.WriteAttributeString("Width", Width.ToString());
                if (Thickness != null) wr.WriteAttributeString("Thickness", Thickness.ToString());
                if (ConveyorSpeed != null) wr.WriteAttributeString("ConveyorSpeed", ConveyorSpeed.ToString());
                if (TopClearanceHeight != null) wr.WriteAttributeString("TopClearanceHeight", TopClearanceHeight.ToString());
                if (BottomClearanceHeight != null) wr.WriteAttributeString("BottomClearanceHeight", BottomClearanceHeight.ToString());
                if (Weight != null) wr.WriteAttributeString("Weight", Weight.ToString());

                if (WorkOrderId.IsNotNullOrEmpty()) wr.WriteAttributeString("WorkOrderId", WorkOrderId);
                if (BatchId.IsNotNullOrEmpty()) wr.WriteAttributeString("BatchId", BatchId);

            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "MachineReady")
                {
                    FailedBoard = rd.GetAttribute("FailedBoard", "").ToEnum<FailedBoards>();

                    // option
                    ForecastId = rd.GetAttribute("ForecastId", "");
                    BoardId = rd.GetAttribute("BoardId", "");
                    ProductTypeId = rd.GetAttribute("ProductTypeId", "");
                    FlippedBoard = rd.GetAttribute("FlippedBoard", "")?.ToEnum<FlippedBoards>();

                    Length = rd.GetAttribute("Length", "").ToFloat();
                    Width = rd.GetAttribute("Width", "").ToFloat();
                    Thickness = rd.GetAttribute("Thickness", "").ToFloat();
                    ConveyorSpeed = rd.GetAttribute("ConveyorSpeed", "").ToFloat();
                    TopClearanceHeight = rd.GetAttribute("TopClearanceHeight", "").ToFloat();
                    BottomClearanceHeight = rd.GetAttribute("BottomClearanceHeight", "").ToFloat();
                    Weight = rd.GetAttribute("Weight", "").ToFloat();

                    WorkOrderId = rd.GetAttribute("WorkOrderId", "");
                    BatchId = rd.GetAttribute("BatchId", "");

                }
            }
        }
    }
}
