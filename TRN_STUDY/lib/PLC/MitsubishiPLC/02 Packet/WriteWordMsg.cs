using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace MitsubishiPLC
{
    public class WriteWordMsg : ISendMsg
    {
        public string SubHeader { get; set; } = "5000";
        public string NetworkNo { get; set; } = "00";
        public string PlcNo { get; set; } = "FF";
        public string IONo { get; set; } = "03FF";
        public string StationNo { get; set; } = "00";
        public string DataLength { get; set; } = "0018";

        public string CpuTime { get; set; } = "000A";

        public string Command { get; set; } = "1401";
        public string SubCommand { get; set; } = "0000";
        public string DeviceCode { get; set; } = "R*";
        public string DeviceAddress { get; set; } = "000000";
        public string DeviceCount { get; set; } = "000A";
        public string Data { get; set; } = "0000";

        public string Get()
        {
            DataLength = (CpuTime.Length + Command.Length + SubCommand.Length + DeviceCode.Length + DeviceAddress.Length + DeviceCount.Length + Data.Length).ToHex();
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
                DeviceCount +
                Data;
        }
    }
}
