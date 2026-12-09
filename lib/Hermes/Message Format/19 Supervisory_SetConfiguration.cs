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
    public class SetConfiguration : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string MachineId;
        public int? SupervisorySystemPort;
        public UpstreamConfiguration UpstreamConfigurations;
        public DownstreamConfiguration DownstreamConfigurations;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("SetConfiguration");
            {
                wr.WriteAttributeString("MachineId", MachineId);
                if (SupervisorySystemPort != null) wr.WriteAttributeString("SupervisorySystemPort", SupervisorySystemPort.ToString());

                wr.WriteStartElement("UpstreamConfigurations");
                {
                    var cfg = UpstreamConfigurations;
                    if (cfg == null) cfg = new UpstreamConfiguration();

                    wr.WriteAttributeString("UpstreamLaneId", cfg.UpstreamLaneId.ToString());
                    if(cfg.UpstreamInterfaceId.IsNotNullOrEmpty()) wr.WriteAttributeString("UpstreamInterfaceId", cfg.UpstreamInterfaceId);
                    wr.WriteAttributeString("HostAddress", cfg.HostAddress);
                    wr.WriteAttributeString("Port", cfg.Port.ToString());
                }
                wr.WriteEndElement();

                wr.WriteStartElement("DownstreamConfigurations");
                {
                    var cfg = DownstreamConfigurations;
                    if (cfg == null) cfg = new DownstreamConfiguration();

                    wr.WriteAttributeString("DownstreamLaneId", cfg.DownstreamLaneId.ToString());
                    if(cfg.DownstreamInterfaceId.IsNotNullOrEmpty()) wr.WriteAttributeString("DownstreamInterfaceId", cfg.DownstreamInterfaceId);
                    if(cfg.ClientAddress.IsNotNullOrEmpty()) wr.WriteAttributeString("ClientAddress", cfg.ClientAddress);
                    wr.WriteAttributeString("Port", cfg.Port.ToString());
                }
                wr.WriteEndElement();
            }
            wr.WriteEndElement();
        }

        public void ReadXml(XmlReader rd)
        {
            Timestamp = rd.GetAttribute("Timestamp", "").ToDateTime("yyyy-MM-ddTHH:mm:ss.fff");

            while (rd.Read())
            {
                if (rd.Name == "CurrentConfiguration")
                {
                    MachineId = rd.GetAttribute("MachineId", "");
                    SupervisorySystemPort = rd.GetAttribute("SupervisorySystemPort", "").ToInt();
                }
                else if (rd.Name == "UpstreamConfigurations")
                {
                    UpstreamConfigurations = new UpstreamConfiguration()
                    {
                        UpstreamLaneId = rd.GetAttribute("UpstreamLaneId", "").ToInt(),
                        UpstreamInterfaceId = rd.GetAttribute("UpstreamInterfaceId", ""),
                        HostAddress = rd.GetAttribute("HostAddress", ""),
                        Port = rd.GetAttribute("Port", "").ToInt(),
                    };
                }
                else if (rd.Name == "DownstreamConfigurations")
                {
                    DownstreamConfigurations = new DownstreamConfiguration()
                    {
                        DownstreamLaneId = rd.GetAttribute("DownstreamLaneId", "").ToInt(),
                        DownstreamInterfaceId = rd.GetAttribute("DownstreamInterfaceId", ""),
                        ClientAddress = rd.GetAttribute("ClientAddress", ""),
                        Port = rd.GetAttribute("Port", "").ToInt(),
                    };
                }
            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }

    public class UpstreamConfiguration
    {
        public int UpstreamLaneId;
        public string UpstreamInterfaceId; // optional
        public string HostAddress;
        public int Port;

        public UpstreamConfiguration() { }

        public UpstreamConfiguration(int UpstreamLaneId, string HostAddress, int Port)
        {
            this.UpstreamLaneId = UpstreamLaneId;
            this.HostAddress = HostAddress;
            this.Port = Port;
        }
    }

    public class DownstreamConfiguration
    {
        public int DownstreamLaneId;
        public string DownstreamInterfaceId;// optional
        public string ClientAddress;        // optional
        public int Port;

        public DownstreamConfiguration() { }
        public DownstreamConfiguration(int DownstreamLaneId, int Port)
        {
            this.DownstreamLaneId = DownstreamLaneId;
            this.Port = Port;
        }
    }
}
