using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace PJELEC
{
    namespace RW_BC_READ_RPT
    {
        public class MESSAGE : IXmlSerializable
        {
            //HEADER
            public readonly string MSG_ID = "RW_BC_READ_RPT";
            public string EQUIP_ID { get; set; }
            public string DATE { get; set; }

            //DATA
            public string BARCODE { get; set; }
            public string TOP_TEMP01 { get; set; }
            public string BOT_TEMP01 { get; set; }
            public string TOP_TEMP02 { get; set; }
            public string BOT_TEMP02 { get; set; }
            public string TOP_TEMP03 { get; set; }
            public string BOT_TEMP03 { get; set; }
            public string TOP_TEMP04 { get; set; }
            public string BOT_TEMP04 { get; set; }
            public string TOP_TEMP05 { get; set; }
            public string BOT_TEMP05 { get; set; }
            public string TOP_TEMP06 { get; set; }
            public string BOT_TEMP06 { get; set; }
            public string TOP_TEMP07 { get; set; }
            public string BOT_TEMP07 { get; set; }
            public string TOP_TEMP08 { get; set; }
            public string BOT_TEMP08 { get; set; }
            public string TOP_TEMP09 { get; set; }
            public string BOT_TEMP09 { get; set; }
            public string TOP_TEMP10 { get; set; }
            public string BOT_TEMP10 { get; set; }
            public string CONVEYER_SPEED { get; set; }
            public string O2 { get; set; }
            public string HEAT_TOP { get; set; }
            public string HEAT_BOT { get; set; }
            public string COOL { get; set; }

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
                writer.WriteElementString( "BARCODE", BARCODE );
                writer.WriteElementString( "TOP_TEMP01", TOP_TEMP01 );
                writer.WriteElementString( "BOT_TEMP01", BOT_TEMP01 );
                writer.WriteElementString( "TOP_TEMP02", TOP_TEMP02 );
                writer.WriteElementString( "BOT_TEMP02", BOT_TEMP02 );
                writer.WriteElementString( "TOP_TEMP03", TOP_TEMP03 );
                writer.WriteElementString( "BOT_TEMP03", BOT_TEMP03 );
                writer.WriteElementString( "TOP_TEMP04", TOP_TEMP04 );
                writer.WriteElementString( "BOT_TEMP04", BOT_TEMP04 );
                writer.WriteElementString( "TOP_TEMP05", TOP_TEMP05 );
                writer.WriteElementString( "BOT_TEMP05", BOT_TEMP05 );
                writer.WriteElementString( "TOP_TEMP06", TOP_TEMP06 );
                writer.WriteElementString( "BOT_TEMP06", BOT_TEMP06 );
                writer.WriteElementString( "TOP_TEMP07", TOP_TEMP07 );
                writer.WriteElementString( "BOT_TEMP07", BOT_TEMP07 );
                writer.WriteElementString( "TOP_TEMP08", TOP_TEMP08 );
                writer.WriteElementString( "BOT_TEMP08", BOT_TEMP08 );
                writer.WriteElementString( "TOP_TEMP09", TOP_TEMP09 );
                writer.WriteElementString( "BOT_TEMP09", BOT_TEMP09 );
                writer.WriteElementString( "TOP_TEMP10", TOP_TEMP10 );
                writer.WriteElementString( "BOT_TEMP10", BOT_TEMP10 );
                writer.WriteElementString( "CONVEYER_SPEED", CONVEYER_SPEED );
                writer.WriteElementString( "O2", O2 );
                writer.WriteElementString( "HEAT_TOP", HEAT_TOP );
                writer.WriteElementString( "HEAT_BOT", HEAT_BOT );
                writer.WriteElementString( "COOL", COOL );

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
                BARCODE = reader.ReadElementContentAsString( "BARCODE", "" );
                TOP_TEMP01 = reader.ReadElementContentAsString( "TOP_TEMP01", "" );
                BOT_TEMP01 = reader.ReadElementContentAsString( "BOT_TEMP01", "" );
                TOP_TEMP02 = reader.ReadElementContentAsString( "TOP_TEMP02", "" );
                BOT_TEMP02 = reader.ReadElementContentAsString( "BOT_TEMP02", "" );
                TOP_TEMP03 = reader.ReadElementContentAsString( "TOP_TEMP03", "" );
                BOT_TEMP03 = reader.ReadElementContentAsString( "BOT_TEMP03", "" );
                TOP_TEMP04 = reader.ReadElementContentAsString( "TOP_TEMP04", "" );
                BOT_TEMP04 = reader.ReadElementContentAsString( "BOT_TEMP04", "" );
                TOP_TEMP05 = reader.ReadElementContentAsString( "TOP_TEMP05", "" );
                BOT_TEMP05 = reader.ReadElementContentAsString( "BOT_TEMP05", "" );
                TOP_TEMP06 = reader.ReadElementContentAsString( "TOP_TEMP06", "" );
                BOT_TEMP06 = reader.ReadElementContentAsString( "BOT_TEMP06", "" );
                TOP_TEMP07 = reader.ReadElementContentAsString( "TOP_TEMP07", "" );
                BOT_TEMP07 = reader.ReadElementContentAsString( "BOT_TEMP07", "" );
                TOP_TEMP08 = reader.ReadElementContentAsString( "TOP_TEMP08", "" );
                BOT_TEMP08 = reader.ReadElementContentAsString( "BOT_TEMP08", "" );
                TOP_TEMP09 = reader.ReadElementContentAsString( "TOP_TEMP09", "" );
                BOT_TEMP09 = reader.ReadElementContentAsString( "BOT_TEMP09", "" );
                TOP_TEMP10 = reader.ReadElementContentAsString( "TOP_TEMP10", "" );
                BOT_TEMP10 = reader.ReadElementContentAsString( "BOT_TEMP10", "" );

                CONVEYER_SPEED = reader.ReadElementContentAsString( "CONVEYER_SPEED", "" );
                O2 = reader.ReadElementContentAsString( "O2", "" );
                HEAT_TOP = reader.ReadElementContentAsString( "HEAT_TOP", "" );
                HEAT_BOT = reader.ReadElementContentAsString( "HEAT_BOT", "" );
                COOL = reader.ReadElementContentAsString( "COOL", "" );
                reader.ReadEndElement();
            }
        }
    }

    namespace RW_BC_READ_RPL
    {
        public class MESSAGE : IXmlSerializable
        {
            //HEADER
            public readonly string MSG_ID = "RW_BC_READ_RPL";
            public string EQUIP_ID { get; set; }
            public string DATE { get; set; }

            //DATA
            public string REPLY { get; set; }
            public string REPLY_CODE { get; set; }
            public string REPLY_TEXT { get; set; }
            public string INTERLOCK { get; set; }
            public string BARCODE { get; set; }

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
                writer.WriteElementString( "BARCODE", BARCODE );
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
                BARCODE = reader.ReadElementContentAsString( "BARCODE", "" );
                reader.ReadEndElement();
            }
        }
    }
}
