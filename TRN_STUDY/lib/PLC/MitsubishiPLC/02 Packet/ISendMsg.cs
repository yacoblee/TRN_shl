using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MitsubishiPLC
{
    interface ISendMsg
    {
        string SubHeader { get; }
        string NetworkNo { get; }
        string PlcNo { get; }
        string IONo { get; }
        string StationNo { get; }
        string DataLength { get; }

        string CpuTime { get; }

        string Command { get; }
        string SubCommand { get; }
        string DeviceCode { get; }
        string DeviceAddress { get; }
        string DeviceCount { get; }
        string Data { get; }

        string Get();
    }
}
