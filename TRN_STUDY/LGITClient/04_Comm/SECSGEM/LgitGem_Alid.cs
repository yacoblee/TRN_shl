using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;

using TsmReference;
using GEM2;
using EZGemPlusCS;
using System.Xml.Linq;
using static LgitClient.LotIDReadingForm;
using System.Diagnostics;
using System.Security.Cryptography;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms.VisualStyles;
using System.Reflection.Emit;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Data.SqlTypes;

namespace LgitClient
{
    public partial class LgitGem
    {
        private void InitializeALID()
        {
            ResetALID();

            AddALID(9000, "PLC Communication Timeout");
            AddALID(9001, "Emergency Stop");
            AddALID(9002, "Conveyor Speed Error");
            AddALID(9003, "Conveyor Width Limit Error");
            AddALID(9004, "Anti Conveyor Width Limit Error");
            AddALID(9005, "Overload Alarm_Inverter Relay/Overload Circuit Breaker(OCR) Run");
            AddALID(9006, "PCB Drop Error");
            AddALID(9007, "PCB Stop Error");
            AddALID(9008, "Temperature Upper Limit Error");
            AddALID(9009, "Temperature Lower Limit Error");
            AddALID(9010, "CA Sensor Error");
            AddALID(9011, "High Temperature Error");
            AddALID(9012, "Overheat Alarm_Blower Motor Overheat Sensor");
            AddALID(9013, "Cover Open Error");
            AddALID(9014, "PCB Drop Time over");
            AddALID(9015, "Temperature Upper Limit Time over");
            AddALID(9016, "Fire Alarm Error (X000)");
            AddALID(9017, "Low N2 Pressure");
            AddALID(9018, "Low Air Pressure");
            AddALID(9019, "PPM Error");
            AddALID(9020, "Safty Controller Error (X010)");
            AddALID(9021, "Exhaust Stop Error");
            AddALID(9022, "RPPM Spec Out");
            AddALID(9023, "Conveyor Width Tolerance Over");
            AddALID(9024, "RS485C Error");
            AddALID(9025, "Inverter Alarm_Upper/Lower Limit");
            AddALID(9026, "RTPM Spec Out");
            AddALID(9027, "N2 Flowrate Error");
            AddALID(9028, "Temperature Upper Warning");
            AddALID(9029, "Temperature Lower Warning");
            AddALID(9030, "Chain Oil Lower Limit Error (X012)N2 Block Error (over 5 minutes)");
            AddALID(9031, "Black Out (X205)N2 Supply Error (over 30 minutes)");
            AddALID(9032, "O2 Analyzer Flowrate Error (X510)Chiller ErrorO2 Analyzer Error (under 300 mV)");
            AddALID(9033, "Motor Stop Error");
            AddALID(9034, "Scanner Error");
            AddALID(9035, "[SSMD] No PGM exists");
            AddALID(9036, "[SSMD] ADC Host Error");
            AddALID(9037, "Anti-conveyor Width Tolerance Error");
            AddALID(9038, "Anti-conveyor Width Limit Error");
            AddALID(9039, "Suction Tolerance Over");
            AddALID(9040, "[RPMS] COM Error");
            AddALID(9041, "[RPMS] RPM Error");
            AddALID(9042, "MES Disconnection | [PJ] MES COM Timeout Error");
            AddALID(9043, "[SK] 1L Barcode Error | RTPM Disconnection");
            AddALID(9044, "[SK] 2L Barcode Error | FMS Temp Error");
            AddALID(9045, "[SK] 3L Barcode Error");
            AddALID(9046, "[SK] 4L Barcode Error");
            AddALID(9047, "[SK] 1L Scanner Error");
            AddALID(9048, "[SK] 2L Scanner Error");
            AddALID(9049, "[SK] 3L Scanner Error");
            AddALID(9050, "[SK] 4L Scanner Error");
            AddALID(9051, "Door Cooling Fan Error (X312)");
            AddALID(9052, "Door Lock Error (X313)");
            AddALID(9053, "Temp Rising Timeout");
            AddALID(9054, "D1258.03");
            AddALID(9055, "D1258.04");
            AddALID(9056, "D1258.05");
            AddALID(9057, "D1258.06");
            AddALID(9058, "D1258.07");
            AddALID(9059, "D1258.08");
            AddALID(9060, "D1258.09");
            AddALID(9061, "D1258.10");
            AddALID(9062, "D1258.11");
            AddALID(9063, "D1258.12");
            AddALID(9064, "D1258.13");
            AddALID(9065, "D1258.14");
            AddALID(9066, "D1258.15");
        }
    }
}
