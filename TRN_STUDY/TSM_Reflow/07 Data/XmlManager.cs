using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml.Serialization;

namespace TSM_Reflow
{
    public class XmlManager
    {
        private string _path;

        public XmlManager(string path)
        {
            _path = path;
        }

        public void ToFile<TClass>(TClass data) where TClass : class
        {
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");
            XmlSerializer xml = new XmlSerializer(typeof(TClass), "");
            using (StreamWriter wr = new StreamWriter(_path))
            {
                xml.Serialize(wr, data, ns);
            }
        }

        public TClass FromFile<TClass>() where TClass : class
        {
            if (!System.IO.File.Exists(_path)) return null;

            TClass ret;
            XmlSerializer xml = new XmlSerializer(typeof(TClass));
            using (StreamReader sr = new StreamReader(_path))
            {
                ret = xml.Deserialize(sr) as TClass;
            }
            return ret;
        }
    }

    public class XmlManager2
    {
        public static void ToFile<T>(string filePath, T data) where T : class
        {
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T), "");

            using (StreamWriter wr = new StreamWriter(filePath))
            {
                xmlSerializer.Serialize(wr, data, ns);
            }
        }

        public static T FromFile<T>(string filePath) where T : class
        {
            if (!System.IO.File.Exists(filePath))
                return null;

            T cfg;
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            using (StreamReader sr = new StreamReader(filePath))
            {
                cfg = xmlSerializer.Deserialize(sr) as T;
            }
            return cfg;
        }
    }
}
