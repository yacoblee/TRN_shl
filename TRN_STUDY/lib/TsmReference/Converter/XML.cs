using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace TsmReference
{
    public class XML
    {
        public static void ToFile<T>( string filePath, T data ) where T : class
        {
            if( data == null )
                return;

            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add( "", "" );
            XmlSerializer xmlSerializer = new XmlSerializer( typeof( T ), "" );

            using( StreamWriter wr = new StreamWriter( filePath ) )
            {
                xmlSerializer.Serialize( wr, data, ns );
            }
        }

        public static T FromFile<T>( string filePath ) where T : class
        {
            if( !File.Exists( filePath ) )
                return null;

            T cfg;
            XmlSerializer xmlSerializer = new XmlSerializer( typeof( T ) );
            using( StreamReader sr = new StreamReader( filePath ) )
            {
                cfg = xmlSerializer.Deserialize( sr ) as T;
            }
            return cfg;
        }

        public static string ToString<T>( T data ) where T : class
        {
            var sw = new System.IO.StringWriter();

            var xsn = new XmlSerializerNamespaces();
            xsn.Add( "", "" );

            var serializer = new XmlSerializer( typeof( T ), "" );
            serializer.Serialize( sw, data, xsn );

            return sw.ToString();
        }

        public static T ToClass<T>( string xmlText ) where T : class
        {
            var stream1 = new System.IO.StringReader(xmlText);
            //var euckrCodePage = 51949;
            //var byteArray = Encoding.GetEncoding(euckrCodePage).GetBytes( xmlText );
            //var stream1 = new MemoryStream( byteArray );

            var serializer = new XmlSerializer(typeof( T ));

            return serializer.Deserialize( stream1 ) as T;
        }

        public static string ToStringWithoutNewLine<T>( T data ) where T : class
        {
            var settings = new XmlWriterSettings();
            settings.NewLineHandling = NewLineHandling.None;
            settings.Indent = false;

            var sw = new System.IO.StringWriter();
            sw.NewLine = "";

            var xw = XmlWriter.Create(sw, settings);

            var xsn = new XmlSerializerNamespaces();
            xsn.Add( "", "" );

            var serializer = new XmlSerializer( typeof( T ), "" );
            serializer.Serialize( xw, data, xsn );

            return sw.ToString();
        }

        public static T ToClassWithoutNewLine<T>( string xmlText ) where T : class
        {
            var sr = new System.IO.StringReader(xmlText);
            var serializer = new XmlSerializer(typeof( T ));

            return serializer.Deserialize( sr ) as T;
        }
    }
}
