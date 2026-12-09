using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCProtocol
{
    public class ReadMsg
    {
        public string SubHeader = "5000";
        public string NetworkNo = "00";
        public string PlcNo = "FF";
        public string IONo = "03FF";
        public string StateNo = "00";
        public string DataLength = "0018";

        public string CpuTime = "000A";
        public string Command = "0401";
        public string SubCommand = "0000";

        public string DeviceCode = "D*";
        public string DeviceAddress = "000000";
        public string DeviceCount = "000A";

        public string Get()
        {
            return
                SubHeader +
                NetworkNo +
                PlcNo +
                IONo +
                StateNo +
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
