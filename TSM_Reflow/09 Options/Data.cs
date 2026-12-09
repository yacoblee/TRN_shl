using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.Reflection;

namespace INFAC
{
    [XmlRoot(ElementName = "SMD_INTERFACE")]
    public class PreCheck
    {
        public PreCheckData row;

        public override string ToString()
        {
            if (row != null) {
                return row.ToString();
            }
            return base.ToString();
        }
    }

    public class PreCheckData
    {
        public string PROCESS { get; set; }
        public string BARCODE_NO { get; set; }

        public override string ToString()
        {
            PropertyInfo[] properies = typeof(PreCheckData).GetProperties();

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < properies.Length; i++) {
                sb.AppendLine(string.Format("{0} = {1}", properies[i].Name,  properies[i].GetValue(this, null)));
            }

            return sb.ToString();
        }
    }

    [XmlRoot(ElementName = "SMD_INTERFACE")]
    public class ReflowData
    {
        public Data row;

        public override string ToString()
        {
            if (row != null) {
                return row.ToString();
            }
            return base.ToString();
        }
    }

    public class Data
    {
        public string RETURN_VALUE { get; set; }
        public string WORK_DATE { get; set; }
        public string USER_LEVEL { get; set; }
        public string USER_ID { get; set; }
        public string FILE_NAME { get; set; }
        public string BARCODE_NO { get; set; }
        public string RUN_STATUS { get; set; }

        public string ACC_PWR { get; set; }
        public string CURR_PWR { get; set; }

        public string ACC_FLOW { get; set; }
        public string CURR_FLOW { get; set; }

        public string UNIT { get; set; }
        public string AIR { get; set; }
        public string NAIR { get; set; }

        public string TUIP_QTY { get; set; }
        public string WORK_QTY { get; set; }
        public string REFLOW_STOP { get; set; }

        public string BLOW1 { get; set; }
        public string BLOW2 { get; set; }
        public string BLOW3 { get; set; }
        public string BLOW4 { get; set; }
        public string BLOW5 { get; set; }

        public string CV_SPEED1 { get; set; }
        public string CV_SPEED2 { get; set; }
        public string CV_WIDTH1 { get; set; }
        public string CV_WIDTH2 { get; set; }

        public string ZT_SET01 { get; set; }
        public string ZT_CURR01 { get; set; }
        public string ZB_SET01 { get; set; }
        public string ZB_CURR01 { get; set; }

        public string ZT_SET02 { get; set; }
        public string ZT_CURR02 { get; set; }
        public string ZB_SET02 { get; set; }
        public string ZB_CURR02 { get; set; }

        public string ZT_SET03 { get; set; }
        public string ZT_CURR03 { get; set; }
        public string ZB_SET03 { get; set; }
        public string ZB_CURR03 { get; set; }

        public string ZT_SET04 { get; set; }
        public string ZT_CURR04 { get; set; }
        public string ZB_SET04 { get; set; }
        public string ZB_CURR04 { get; set; }

        public string ZT_SET05 { get; set; }
        public string ZT_CURR05 { get; set; }
        public string ZB_SET05 { get; set; }
        public string ZB_CURR05 { get; set; }

        public string ZT_SET06 { get; set; }
        public string ZT_CURR06 { get; set; }
        public string ZB_SET06 { get; set; }
        public string ZB_CURR06 { get; set; }

        public string ZT_SET07 { get; set; }
        public string ZT_CURR07 { get; set; }
        public string ZB_SET07 { get; set; }
        public string ZB_CURR07 { get; set; }

        public string ZT_SET08 { get; set; }
        public string ZT_CURR08 { get; set; }
        public string ZB_SET08 { get; set; }
        public string ZB_CURR08 { get; set; }

        public string ZT_SET09 { get; set; }
        public string ZT_CURR09 { get; set; }
        public string ZB_SET09 { get; set; }
        public string ZB_CURR09 { get; set; }

        public string ZT_SET10 { get; set; }
        public string ZT_CURR10 { get; set; }
        public string ZB_SET10 { get; set; }
        public string ZB_CURR10 { get; set; }

        public string ZT_SET11 { get; set; }
        public string ZT_CURR11 { get; set; }
        public string ZB_SET11 { get; set; }
        public string ZB_CURR11 { get; set; }

        public string ZT_SET12 { get; set; }
        public string ZT_CURR12 { get; set; }
        public string ZB_SET12 { get; set; }
        public string ZB_CURR12 { get; set; }

        public string ZT_SET13 { get; set; }
        public string ZT_CURR13 { get; set; }
        public string ZB_SET13 { get; set; }
        public string ZB_CURR13 { get; set; }

        public string ZT_SET14 { get; set; }
        public string ZT_CURR14 { get; set; }
        public string ZB_SET14 { get; set; }
        public string ZB_CURR14 { get; set; }

        public string ZT_SET15 { get; set; }
        public string ZT_CURR15 { get; set; }
        public string ZB_SET15 { get; set; }
        public string ZB_CURR15 { get; set; }

        public string ZT_SET16 { get; set; }
        public string ZT_CURR16 { get; set; }
        public string ZB_SET16 { get; set; }
        public string ZB_CURR16 { get; set; }

        public string FRONT_SET { get; set; }
        public string FRONT_CURR { get; set; }

        public string COOL_SET01 { get; set; }
        public string COOL_CURR01 { get; set; }
        public string COOL_SET02 { get; set; }
        public string COOL_CURR02 { get; set; }
        public string COOL_SET03 { get; set; }
        public string COOL_CURR03 { get; set; }
        public string COOL_SET04 { get; set; }
        public string COOL_CURR04 { get; set; }
        public string COOL_SET05 { get; set; }
        public string COOL_CURR05 { get; set; }

        public string GUBUN { get; set; }

        public Data() {
            string na = "NA";

            PropertyInfo[] properties = typeof(Data).GetProperties();
            for (int i = 0; i < properties.Length; i++) {
                properties[i].SetValue(this, na, null);
            }
        }

        public override string ToString()
        {
            PropertyInfo[] properies = typeof(Data).GetProperties();

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < properies.Length; i++) {
                sb.AppendLine(string.Format("{0} = {1}", properies[i].Name,  properies[i].GetValue(this, null)));
            }

            return sb.ToString();
        }
    }
}
