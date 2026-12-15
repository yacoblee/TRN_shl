using GEM2_STANDARD;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// TsmStandardSecsGem 장비가 Host에 보고하는 ALID 목록이다.
    /// 값은 SECS_GEM_Communication.docx Appendix F를 기준으로 고정한다.
    /// </summary>
    public enum Alid
    {
        [Alid(9000, "PLC Communication Timeout")] A9000 = 9000,
        [Alid(9001, "Emergency Stop")] A9001 = 9001,
        [Alid(9002, "Conveyor Speed Error")] A9002 = 9002,
        [Alid(9003, "Conveyor Width Limit Exceeded")] A9003 = 9003,
        [Alid(9004, "Anti-Conveyor Width Limit Exceeded")] A9004 = 9004,
        [Alid(9005, "Overload Alarm - Inverter Contact / Overload Circuit Breaker Operation")] A9005 = 9005,
        [Alid(9006, "PCB Drop Error")] A9006 = 9006,
        [Alid(9007, "PCB Stop Error")] A9007 = 9007,
        [Alid(9008, "Temperature High Limit Error")] A9008 = 9008,
        [Alid(9009, "Temperature Low Limit Error")] A9009 = 9009,
        [Alid(9010, "Temperature Sensor Error")] A9010 = 9010,
        [Alid(9011, "High Temperature Error")] A9011 = 9011,
        [Alid(9012, "BM / Motor Overheat Indicator Error")] A9012 = 9012,
        [Alid(9013, "Cover Open")] A9013 = 9013,
        [Alid(9014, "PCB Drop Time Over")] A9014 = 9014,
        [Alid(9015, "Temperature High Limit Time Over")] A9015 = 9015,
        [Alid(9016, "Fire Alarm Error")] A9016 = 9016,
        [Alid(9017, "Low Nitrogen Pressure")] A9017 = 9017,
        [Alid(9018, "Low Air Pressure")] A9018 = 9018,
        [Alid(9019, "PPM Error")] A9019 = 9019,
        [Alid(9020, "Safety Controller Error")] A9020 = 9020,
        [Alid(9021, "RPPM Spec Out")] A9021 = 9021,
        [Alid(9022, "Conveyor Width Allowed Range Exceeded")] A9022 = 9022,
        [Alid(9023, "RS485 Timeout")] A9023 = 9023,
        [Alid(9024, "Inverter Alarm - Upper/Lower Limit Exceeded")] A9024 = 9024,
        [Alid(9025, "RTPM Spec Out")] A9025 = 9025,
        [Alid(9026, "Nitrogen Flowrate Error")] A9026 = 9026,
        [Alid(9027, "Temperature High Warning")] A9027 = 9027,
        [Alid(9028, "Temperature Low Warning")] A9028 = 9028,
        [Alid(9029, "Chain Oil Low Limit Error")] A9029 = 9029,
        [Alid(9030, "Power Failure Error")] A9030 = 9030,
        [Alid(9031, "Motor Stop Error")] A9031 = 9031,
        [Alid(9032, "Scanner Error")] A9032 = 9032,
        [Alid(9033, "RPMS Communication Error")] A9033 = 9033,
        [Alid(9034, "RPMS RPM Error")] A9034 = 9034,
        [Alid(9035, "Lane 1 Barcode Error")] A9035 = 9035,
        [Alid(9036, "Lane 1 Scanner Error")] A9036 = 9036,
        [Alid(9037, "Cooling Fan Overheat Indicator Error")] A9037 = 9037,
        [Alid(9038, "Door Open Error")] A9038 = 9038,
        [Alid(9039, "Temperature Stabilization Timeout")] A9039 = 9039,
        [Alid(9040, "Transformer Overheat Error")] A9040 = 9040,
        [Alid(9041, "Hand Valve Pressure Error")] A9041 = 9041,
    }
}
