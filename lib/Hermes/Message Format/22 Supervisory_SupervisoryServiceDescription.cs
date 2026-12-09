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
    public class SupervisoryServiceDescription : IXmlSerializable, IHermesMsg
    {
        public DateTime Timestamp = DateTime.Now;

        public string SystemId;
        public string Version;

        public SupervisoryFeature SupportedFeatures;

        public XmlSchema GetSchema()
        {
            return null; // 항상 null 리턴 (Reserved)
        }

        public void WriteXml(XmlWriter wr)
        {
            wr.WriteAttributeString("Timestamp", Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fff"));

            wr.WriteStartElement("SupervisoryServiceDescription");
            {
                wr.WriteAttributeString("SystemId", SystemId);
                wr.WriteAttributeString("Version", Version);

                wr.WriteStartElement("SupportedFeatures");
                {
                    if (SupportedFeatures == null) SupportedFeatures = new SupervisoryFeature();

                    if (SupportedFeatures.FeatureConfiguration) wr.WriteElementString("FeatureConfiguration", null);
                    if (SupportedFeatures.FeatureCheckAliveResponse) wr.WriteElementString("FeatureCheckAliveResponse", null);
                    if (SupportedFeatures.FeatureBoardTracking) wr.WriteElementString("FeatureBoardTracking", null);
                    if (SupportedFeatures.FeatureQueryWorkOrderInfo) wr.WriteElementString("FeatureQueryWorkOrderInfo", null);
                    if (SupportedFeatures.FeatureSendWorkOrderInfo) wr.WriteElementString("FeatureSendWorkOrderInfo", null);
                    if (SupportedFeatures.FeatureReplyWorkOrderInfo) wr.WriteElementString("FeatureReplyWorkOrderInfo", null);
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
                if (rd.Name == "SupervisoryServiceDescription")
                {
                    SystemId = rd.GetAttribute("SystemId", "");
                    Version = rd.GetAttribute("Version", "");
                }
                else if (rd.Name == "SupportedFeatures")
                {
                    string FeatureConfiguration = null;
                    string FeatureCheckAliveResponse = null;
                    string FeatureBoardTracking = null;
                    string FeatureQueryWorkOrderInfo = null;
                    string FeatureSendWorkOrderInfo = null;
                    string FeatureReplyWorkOrderInfo = null;
                    while (rd.Read())
                    {
                        if (rd.Name == "FeatureConfiguration")
                        {
                            FeatureConfiguration = rd.Value;
                        }
                        else if (rd.Name == "FeatureCheckAliveResponse")
                        {
                            FeatureCheckAliveResponse = rd.Value;
                        }
                        else if (rd.Name == "FeatureBoardTracking")
                        {
                            FeatureBoardTracking = rd.Value;
                        }
                        else if (rd.Name == "FeatureQueryWorkOrderInfo")
                        {
                            FeatureQueryWorkOrderInfo = rd.Value;
                        }
                        else if (rd.Name == "FeatureSendWorkOrderInfo")
                        {
                            FeatureSendWorkOrderInfo = rd.Value;
                        }
                        else if (rd.Name == "FeatureReplyWorkOrderInfo")
                        {
                            FeatureReplyWorkOrderInfo = rd.Value;
                        }
                        else if (rd.NodeType == XmlNodeType.EndElement && rd.Name == "SupportedFeatures")
                        {
                            break;
                        }
                    }

                    SupportedFeatures = new SupervisoryFeature()
                    {
                        FeatureConfiguration = FeatureConfiguration != null,
                        FeatureCheckAliveResponse = FeatureCheckAliveResponse != null,
                        FeatureBoardTracking = FeatureBoardTracking != null,
                        FeatureQueryWorkOrderInfo = FeatureQueryWorkOrderInfo != null,
                        FeatureSendWorkOrderInfo = FeatureSendWorkOrderInfo != null,
                        FeatureReplyWorkOrderInfo = FeatureReplyWorkOrderInfo != null,
                    };
                }

            }
        }

        public string ToMessage()
        {
            return XML.ToString(this);
        }
    }

    public class SupervisoryFeature
    {
        public bool FeatureConfiguration;
        public bool FeatureCheckAliveResponse;
        public bool FeatureBoardTracking;
        public bool FeatureQueryWorkOrderInfo;
        public bool FeatureSendWorkOrderInfo;
        public bool FeatureReplyWorkOrderInfo;
    }
}
