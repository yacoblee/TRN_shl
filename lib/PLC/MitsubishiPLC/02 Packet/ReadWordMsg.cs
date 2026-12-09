using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MitsubishiPLC
{
    public class ReadWordMsg : ISendMsg
    {
        public string SubHeader { get; set; } = "5000";
        public string NetworkNo { get; set; } = "00";
        public string PlcNo { get; set; } = "FF";
        public string IONo { get; set; } = "03FF";
        public string StationNo { get; set; } = "00";
        public string DataLength { get; set; } = "0018";

        public string CpuTime { get; set; } = "000A";
        public string Command { get; set; } = "0401";
        public string SubCommand { get; set; } = "0000";

        public string DeviceCode { get; set; } = "D*";
        public string DeviceAddress { get; set; } = "000000";
        public string DeviceCount { get; set; } = "000A";
        public string Data { get; set; }

        public string Get()
        {
            return
                SubHeader +
                NetworkNo +
                PlcNo +
                IONo +
                StationNo +
                DataLength +
                CpuTime +
                Command +
                SubCommand +
                DeviceCode +
                DeviceAddress +
                DeviceCount;
        }
    }
}
