using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace LGEPyeongTaek
{
    [XmlRoot("SWITCH")]
    public class SendChangedRecipe : IXmlSerializable
    {
        public string ID { get; set; } = "S6F13";

        public string NAME { get; set; } = "CHANGEDRECIPE";

        public string REQUESTNO { get; set; } = " ";

        public string RECIPENAME { get; set; } = " ";

        public string LINE { get; set; } = " ";

        public string LANE { get; set; } = " ";

        public string WORKPLACE { get; set; } = " ";

        public string MCTYPE { get; set; } = "REFLOW";

        public string RESULT { get; set; } = " ";

        public string AUTOCHANGE { get; set; } = " ";

        public string ERRORMESSAGE { get; set; } = " ";


        public XmlSchema GetSchema()
        {
            return null;
        }

        public void WriteXml(XmlWriter writer)
        {
            writer.WriteAttributeString("ID", ID);
            writer.WriteAttributeString("NAME", NAME);

            writer.WriteElementString("REQUESTNO", REQUESTNO);
            writer.WriteElementString("RECIPENAME", RECIPENAME);
            writer.WriteElementString("LINE", LINE);
            writer.WriteElementString("LANE", LANE);
            writer.WriteElementString("WORKPLACE", WORKPLACE);
            writer.WriteElementString("MCTYPE", MCTYPE);
            writer.WriteElementString("RESULT", RESULT);
            writer.WriteElementString("AUTOCHANGE", AUTOCHANGE);
            writer.WriteElementString("ERRORMESSAGE", ERRORMESSAGE);
        }

        public void ReadXml(XmlReader reader)
        {
            reader.MoveToContent();
            ID = reader.GetAttribute("ID");
            NAME = reader.GetAttribute("NAME");
            reader.Read();
            REQUESTNO = reader.ReadElementContentAsString("REQUESTNO", "");
            RECIPENAME = reader.ReadElementContentAsString("RECIPENAME", "");
            LINE = reader.ReadElementContentAsString("LINE", "");
            LANE = reader.ReadElementContentAsString("LANE", "");
            WORKPLACE = reader.ReadElementContentAsString("WORKPLACE", "");
            MCTYPE = reader.ReadElementContentAsString("MCTYPE", "");
            RESULT = reader.ReadElementContentAsString("RESULT", "");
            AUTOCHANGE = reader.ReadElementContentAsString("AUTOCHANGE", "");
            ERRORMESSAGE = reader.ReadElementContentAsString("ERRORMESSAGE", "");
        }
    }
}
