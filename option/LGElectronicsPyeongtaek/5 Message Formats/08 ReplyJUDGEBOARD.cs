using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

using static TsmReference.MsgBox2;

namespace LGEPyeongTaek
{
    [XmlRoot("SWITCH")]
    public class ReplyJUDGEBOARD : IXmlSerializable
    {
        public string ID { get; set; } = "S6F16";

        public string NAME { get; set; } = "JUDGEBOARD";

        public string JUDGEPID { get; set; } = " ";

        public string REQUESTNO { get; set; } = " ";

        public string LINE { get; set; } = " ";

        public string LANE { get; set; } = " ";

        public string WORKPLACE { get; set; } = " ";

        public string MCTYPE { get; set; } = " ";

        public string JUDGERESULT { get; set; } = " ";

        public string ERRORMESSAGE { get; set; } = " ";


        public XmlSchema GetSchema()
        {
            return null;
        }

        public void WriteXml(XmlWriter writer)
        {
            writer.WriteAttributeString("ID", ID);
            writer.WriteAttributeString("NAME", NAME);

            writer.WriteElementString("JUDGEPID", JUDGEPID);
            writer.WriteElementString("REQUESTNO", REQUESTNO);
            writer.WriteElementString("LINE", LINE);
            writer.WriteElementString("LANE", LANE);
            writer.WriteElementString("WORKPLACE", WORKPLACE);
            writer.WriteElementString("MCTYPE", MCTYPE);
            writer.WriteElementString("JUDGERESULT", JUDGERESULT);
            writer.WriteElementString("ERRORMESSAGE", ERRORMESSAGE);
        }

        public void ReadXml(XmlReader reader)
        {
            reader.MoveToContent();
            ID = reader.GetAttribute("ID");
            NAME = reader.GetAttribute("NAME");
            reader.Read();
            JUDGEPID = reader.ReadElementContentAsString("JUDGEPID", "");
            REQUESTNO = reader.ReadElementContentAsString("REQUESTNO", "");
            LINE = reader.ReadElementContentAsString("LINE", "");
            LANE = reader.ReadElementContentAsString("LANE", "");
            WORKPLACE = reader.ReadElementContentAsString("WORKPLACE", "");
            MCTYPE = reader.ReadElementContentAsString("MCTYPE", "");
            JUDGERESULT = reader.ReadElementContentAsString("JUDGERESULT", "");
            ERRORMESSAGE = reader.ReadElementContentAsString("ERRORMESSAGE", "");
        }
    }
}
