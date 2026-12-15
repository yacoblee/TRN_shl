using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using TsmReference;

namespace MOBIS
{
    public enum SOCKET_TYPE { ACTIVE = 0, PASSIVE }
    public enum LANE_TYPE { SINGLE = 0, DUAL }

    public partial class SV
    {
        public bool MESEnabled { get; set; } = false;
        public bool UseEthernet { get; set; } = true;

        public string BarcodeIPAddress { get; set; }
        public string BarcodePort { get; set; }

        public string RS232C_PortName { get; set; } = "COM1";
        public int RS232C_BaudRate { get; set; } = 9600;
        public Parity RS232C_Parity { get; set; } = Parity.None;
        public int RS232C_DataBits { get; set; } = 8;
        public StopBits RS232C_StopBits { get; set; } = StopBits.One;

        public SOCKET_TYPE SocketType { get; set; } = SOCKET_TYPE.ACTIVE;
        public string IPAddress { get; set; }
        public string Port { get; set; }
        public string T3 { get; set; } = "10";
        public string MessageID { get; set; }
        public string FactoryID { get; set; }
        public string LineID { get; set; }
        public string OperID { get; set; }
        public LANE_TYPE LaneType { get; set; } = LANE_TYPE.SINGLE;
        public string EquipmentID1 { get; set; } = "F";
        public string EquipmentID2 { get; set; } = "R";
    }

    public partial class SV
    {
        //public event TEvent<SOCKET_TYPE> SocketTypeChanged;
        //public event TEvent SocketAddressChanged;
    }

    public partial class SV
    {
        private static object _lock = new object();
        private static SV _sv;
        private static readonly string _filePath = @"Settings\MOBIS.CFG";

        public static SV Get()
        {
            if (_sv == null) {
                lock (_lock) {
                    JSON.FrJsonFile(out _sv, _filePath);
                    if (_sv == null) _sv = new SV();
                }
            }
            return _sv;
        }

        public static void Set()
        {
            if (_sv == null) {
                _sv = new SV();
            }
            JSON.ToJsonFile(_sv, _filePath);
        }
    }
}
