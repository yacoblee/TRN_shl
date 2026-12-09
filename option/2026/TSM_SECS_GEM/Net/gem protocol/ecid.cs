using GEM2_STANDARD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// TsmStandardSecsGem 장비가 Host에 제공하는 ECID 목록이다.
    /// 값은 SECS_GEM_Communication.docx Appendix E를 기준으로 고정한다.
    /// </summary>
    public enum Ecid
    {
        [Ecid(3001, "TCP Port", "", "U2", 5000)] TcpPort = 3001,
        [Ecid(3002, "Device ID", "", "U1", 0)] DeviceId = 3002,
        [Ecid(3003, "T3 Timeout", "sec", "U1", 45)] T3Timeout = 3003,
        [Ecid(3005, "T5 Timeout", "sec", "U1", 10)] T5Timeout = 3005,
        [Ecid(3006, "T6 Timeout", "sec", "U1", 5)] T6Timeout = 3006,
        [Ecid(3007, "T7 Timeout", "sec", "U1", 10)] T7Timeout = 3007,
        [Ecid(3008, "T8 Timeout", "sec", "U1", 5)] T8Timeout = 3008,
        [Ecid(3009, "LinkTestInterval", "sec", "U1", 60)] LinkTestInterval = 3009,
        [Ecid(3010, "RetryLimit", "", "U1", 3)] RetryLimit = 3010,
        [Ecid(3011, "IP Address", "", "A", "127.0.0.1")] IpAddress = 3011,
        [Ecid(3012, "Connection Mode", "", "A", "Passive")] ConnectionMode = 3012,
        [Ecid(3103, "ConveyorSpeedUnit", "", "A", "mm/min")] ConveyorSpeedUnit = 3103,
        [Ecid(3104, "N2PPMUpperLimit", "ppm", "U4", 0)] N2PPMUpperLimit = 3104,
        [Ecid(3105, "N2PPMLowerLimit", "ppm", "U4", 0)] N2PPMLowerLimit = 3105,
        [Ecid(3106, "TraceSamplePeriod", "hhmmss", "A", "000001")] TraceSamplePeriod = 3106,

        /// <summary>
        /// 기존 코드 경로와 호환하기 위한 별칭이다.
        /// </summary>
        TraceSamplingPeriod = TraceSamplePeriod,
        TraceDuration = TraceSamplePeriod,
        RequireRecipeVerification = TraceSamplePeriod,
    }
}
