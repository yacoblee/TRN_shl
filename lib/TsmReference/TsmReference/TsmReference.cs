using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Windows.Forms;

namespace TsmReference
{
    [Flags]
    public enum Lane
    {
        Lane1 = 1 << 0,
        Lane2 = 1 << 1,
        Lane3 = 1 << 2,
        Lane4 = 1 << 3,

        All = int.MaxValue,
    }

    public enum REFLOW_MODE { NONE = 0, AUTO, MANUAL, AUTOSTOP, STOP, BYPASS, CLEAN }

    public enum USER_LEVEL { NA, MANAGER, OPERATOR, OPERATOR_EX }

    public enum ALARM_LEVEL
    {
        DISABLE, 
        LV1, 
        LV2, 
        LV3, 
        LV4,
        ECT,
    }

    [Flags]
    public enum TOWER_LAMP
    {
        NONE = 0,
        R = 1 << 0,
        Y = 1 << 1,
        G = 1 << 2,
    }

    public enum CVS_UNIT { MM, CM, M, INCH }

    public enum BMS_UNIT { HZ, RPM }

    public enum PPM_UNIT { PPM, PERCENT }

    public enum BcdSysType { NONE = 0, MES, PLC }

    public class Utils
    {
        public const string LocalIP = "127.0.0.1";
        public const int LocalPort = 9999;
        public const string SqlServerName = @"-PC\TSMSQLSERVER";

        // Language
        public const string FONT_KO = "맑은 고딕";
        public const string FONT_KO_BOLD = "맑은 고딕 ExtraBold";
        public const string FONT_EN = "Verdana";

        public static bool RangeIn(int value, int max, int min)
        {
            return value > min ? value < max ? true : false : false;
        }

        public static bool RangeIn(double value, double max, double min)
        {
            return value > min ? value < max ? true : false : false;
        }
    }

    public class TsmMessage
    {
        public string IP { get; set; }
        public string Message { get; set; }
    }

    public class IpPort
    {
        public string IP { get; set; }
        public int Port { get; set; }
    }

    

    public class PCBInfo
    {
        public string Barcode { get; set; }

        public int LaneNo { get; set; }

        public bool Error { get; set; }

        public DateTime LoadedTime { get; set; }

        public DateTime UnloadedTime { get; set; }

        public double UnloadingRemainingTime { get; set; }

        public dynamic BoardInfo { get; set; }

        public TimeSpan ElapsedTime => UnloadedTime - LoadedTime;

        public int InputCount { get; set; }

        public PCBInfo ToCopy()
        {
            return new PCBInfo
            {
                Barcode =         this.Barcode,
                LaneNo =          this.LaneNo,
                Error =           this.Error,
                LoadedTime =      this.LoadedTime,
                UnloadedTime =    this.UnloadedTime,
                UnloadingRemainingTime =   this.UnloadingRemainingTime,
                BoardInfo =       this.BoardInfo,
                InputCount =      this.InputCount,
            };
        }

        public float GetElapsedTime()
        {
            return (int)DateTime.Now.Subtract(LoadedTime).TotalSeconds;
        }
    }
}
