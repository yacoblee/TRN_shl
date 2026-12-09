using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.IO;

namespace INFAC
{
    public class XmlMaker
    {
        public static void ToXml<TClass>(TClass src, string filePath) where TClass : class {
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(TClass), "");
            using (StreamWriter wr = new StreamWriter(filePath)) {
                xmlSerializer.Serialize(wr, src, ns);
            }
        }

        public static string FromXml(string filePath) {
            if (!System.IO.File.Exists(filePath)) return null;

            XmlDocument doc = new XmlDocument();

            doc.Load(filePath);

            return doc.InnerXml;
        }
    }
}
