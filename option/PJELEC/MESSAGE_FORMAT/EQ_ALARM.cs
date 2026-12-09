using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace PJELEC
{
    namespace EQ_ALARM_RPT
    {
        public class MESSAGE : IXmlSerializable
        {
            //HEADER
            public readonly string MSG_ID = "EQ_ALARM_RPT";
            public string EQUIP_ID { get; set; }
            public string DATE { get; set; }

            //DATA
            /// <summary>
            /// S: SET, R: RESET
            /// </summary>
            public string STEP { get; set; }
            public string ALARM_ID { get; set; }
            public string ALARM_MSG { get; set; }

            public XmlSchema GetSchema()
            {
                return null;
            }

            public void WriteXml( XmlWriter writer )
            {
                writer.WriteStartElement( "HEADER" );
                writer.WriteElementString( "MSG_ID", MSG_ID );
                writer.WriteElementString( "EQUIP_ID", EQUIP_ID );
                writer.WriteElementString( "DATE", DATE );
                writer.WriteEndElement();

                writer.WriteStartElement( "DATA" );
                writer.WriteElementString( "STEP", STEP );
                writer.WriteElementString( "ALARM_ID", ALARM_ID );
                writer.WriteElementString( "ALARM_MSG", ALARM_MSG );
                writer.WriteEndElement();
            }

            public void ReadXml( XmlReader reader )
            {
                reader.MoveToContent();
                reader.Read();

                reader.ReadStartElement( "HEADER" );
                reader.ReadElementContentAsString( "MSG_ID", "" );
                EQUIP_ID = reader.ReadElementContentAsString( "EQUIP_ID", "" );
                DATE = reader.ReadElementContentAsString( "DATE", "" );
                reader.ReadEndElement();

                reader.ReadStartElement( "DATA" );
                STEP = reader.ReadElementContentAsString( "STEP", "" );
                ALARM_ID = reader.ReadElementContentAsString( "ALARM_ID", "" );
                ALARM_MSG = reader.ReadElementContentAsString( "ALARM_MSG", "" );
                reader.ReadEndElement();
            }
        }
    }

    namespace EQ_ALARM_RPL
    {
        public class MESSAGE : IXmlSerializable
        {
            //HEADER
            public readonly string MSG_ID = "EQ_ALARM_RPL";
            public string EQUIP_ID { get; set; }
            public string DATE { get; set; }

            //DATA
            public string REPLY { get; set; }
            public string REPLY_CODE { get; set; }
            public string REPLY_TEXT { get; set; }
            public string INTERLOCK { get; set; }

            public XmlSchema GetSchema()
            {
                return null;
            }

            public void WriteXml( XmlWriter writer )
            {
                writer.WriteStartElement( "HEADER" );
                writer.WriteElementString( "MSG_ID", MSG_ID );
                writer.WriteElementString( "EQUIP_ID", EQUIP_ID );
                writer.WriteElementString( "DATE", DATE );
                writer.WriteEndElement();

                writer.WriteStartElement( "DATA" );
                writer.WriteElementString( "REPLY", REPLY );
                writer.WriteElementString( "REPLY_CODE", REPLY_CODE );
                writer.WriteElementString( "REPLY_TEXT", REPLY_TEXT );
                writer.WriteElementString( "INTERLOCK", INTERLOCK );
                writer.WriteEndElement();
            }

            public void ReadXml( XmlReader reader )
            {
                reader.MoveToContent();
                reader.Read();

                reader.ReadStartElement( "HEADER" );
                reader.ReadElementContentAsString( "MSG_ID", "" );
                EQUIP_ID = reader.ReadElementContentAsString( "EQUIP_ID", "" );
                DATE = reader.ReadElementContentAsString( "DATE", "" );
                reader.ReadEndElement();

                reader.ReadStartElement( "DATA" );
                REPLY = reader.ReadElementContentAsString( "REPLY", "" );
                REPLY_CODE = reader.ReadElementContentAsString( "REPLY_CODE", "" );
                REPLY_TEXT = reader.ReadElementContentAsString( "REPLY_TEXT", "" );
                INTERLOCK = reader.ReadElementContentAsString( "INTERLOCK", "" );
                reader.ReadEndElement();
            }
        }
    }
}
