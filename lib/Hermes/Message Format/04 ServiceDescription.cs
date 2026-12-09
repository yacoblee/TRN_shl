using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Schema;
using System.Xml;
using System.Xml.Serialization;

using TsmReference;
using System.Xml.Linq;

namespace HermesLib
{
    [XmlRoot("Hermes")]
    public class ServiceDescription : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string MachineId;
        public int LaneId;
        public string InterfaceId;
        public string Version;
        public Feature SupportedFeatures;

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

            wr.WriteStartElement("ServiceDescription");
            {
                wr.WriteAttributeString("MachineId", MachineId);
                wr.WriteAttributeString("LaneId", LaneId.ToString());
                if (InterfaceId.IsNotNullOrEmpty()) wr.WriteAttributeString("InterfaceId", InterfaceId);
                wr.WriteAttributeString("Version", Version);

                wr.WriteStartElement("SupportedFeatures");
                {
                    var sf = SupportedFeatures;
                    if (sf.FeatureCheckAliveResponse) wr.WriteElementString("FeatureCheckAliveResponse", "");
                    if (sf.FeatureBoardForecast) wr.WriteElementString("FeatureBoardForecast", "");
                    if (sf.FeatureQueryBoardInfo) wr.WriteElementString("FeatureQueryBoardInfo", "");
                    if (sf.FeatureSendBoardInfo) wr.WriteElementString("FeatureSendBoardInfo", "");
                    if (sf.FeatureCommand) wr.WriteElementString("FeatureCommand", "");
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
                if (rd.Name == "ServiceDescription")
                {
                    MachineId = rd.GetAttribute("MachineId", "");
                    LaneId = rd.GetAttribute("LaneId", "").ToInt();
                    InterfaceId = rd.GetAttribute("InterfaceId", "");
                    Version = rd.GetAttribute("Version", "");
                }
                else if (rd.Name == "SupportedFeatures")
                {
                    string FeatureCheckAliveResponse =null;
                    string FeatureBoardForecast =     null;
                    string FeatureQueryBoardInfo =    null;
                    string FeatureSendBoardInfo =     null;
                    string FeatureCommand = null;
                    while (rd.Read())
                    {
                        if(rd.Name == "FeatureCheckAliveResponse")
                        {
                            FeatureCheckAliveResponse = rd.Value;
                        }
                        else if(rd.Name == "FeatureBoardForecast")
                        {
                            FeatureBoardForecast = rd.Value;
                        }
                        else if (rd.Name == "FeatureQueryBoardInfo")
                        {
                            FeatureQueryBoardInfo = rd.Value;
                        }
                        else if (rd.Name == "FeatureSendBoardInfo")
                        {
                            FeatureSendBoardInfo = rd.Value;
                        }
                        else if (rd.Name == "FeatureCommand")
                        {
                            FeatureCommand = rd.Value;
                        }
                        else if(rd.NodeType == XmlNodeType.EndElement && rd.Name == "SupportedFeatures")
                        {
                            break;
                        }
                    }
                    //rd.Read();
                    //var FeatureCheckAliveResponse       = rd.ReadElementContentAsString("FeatureCheckAliveResponse", "") != null;
                    //var FeatureBoardForecast            = rd.ReadElementContentAsString("FeatureBoardForecast", "") != null;
                    //var FeatureQueryBoardInfo           = rd.ReadElementContentAsString("FeatureQueryBoardInfo", "") != null;
                    //var FeatureSendBoardInfo            = rd.ReadElementContentAsString("FeatureSendBoardInfo", "") != null;
                    //var FeatureCommand                  = rd.ReadElementContentAsString("FeatureCommand", "") != null;
                    SupportedFeatures = new Feature()
                    {
                        FeatureCheckAliveResponse = FeatureCheckAliveResponse != null,
                        FeatureBoardForecast = FeatureBoardForecast != null,
                        FeatureQueryBoardInfo = FeatureQueryBoardInfo != null,
                        FeatureSendBoardInfo = FeatureSendBoardInfo != null,
                        FeatureCommand = FeatureCommand != null,
                    };
                }
            }
        }
    }

    public class Feature
    {
        public bool FeatureCheckAliveResponse;
        public bool FeatureBoardForecast;
        public bool FeatureQueryBoardInfo;
        public bool FeatureSendBoardInfo;
        public bool FeatureCommand;
    }
}
