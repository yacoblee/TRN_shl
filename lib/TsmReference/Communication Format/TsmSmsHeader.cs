using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System.Net;

namespace TsmReference
{
    [Serializable]
    public class THeader
    {
        public enum Mode
        {
            ReqPgmConn,
            CloseProgram,
            Alarm,
            Command,
            ReflowData,
            RtpmData,
            RppmData,
            TProfilerData,
            ModelList,

            RealTime,
            User,
            JobName,
            Barcode,
            Power,
            Flow,
            Air,
            PCB,
            BMS,
            CVS,
            CVW,
            HEAT,

            ClientConnStatus,
            AddAddrInfo,
            DelAddrInfo,

            RSMS_Alarm,
            RSMS_Recipe,

            // For Creating Recipe File.
            RequestedRecipeCreatingInfo,
            CreatingRecipeFile,
            CreatingRecipeFileRpy,

            // For Modifying Recipe File.
            RequestedRecipeFile,
            ModifyingRecipeFile,
            ModifyingRecipeFileRpy,

            ReflowSetting,
            ReflowSettingRpy,

            Notice,

            None,
        };

        public Mode Head = Mode.None;
        public string StartIP = "0.0.0.0";
        [DatabaseField( Name = "IP" )]
        public string EndIP { get; set; } = "0.0.0.0";

        public THeader()
        {
            StartIP = SocketReference.GetLocalIPAddress( "SMS" );
        }

        public THeader( Mode mode )
        {
            this.Head = mode;
            this.StartIP = SocketReference.GetLocalIPAddress( "SMS" );
        }

        public THeader( string remoteIP, Mode mode )
        {
            this.Head = mode;
            this.StartIP = SocketReference.GetLocalIPAddress( "SMS" );
            this.EndIP = remoteIP;
        }

        public THeader(Mode mode, string startIP, string endIP)
        {
            Head = mode;
            StartIP = startIP;
            EndIP = endIP;
        }

        public override string ToString()
        {
            return string.Format(
                "Head: {0}, ReceivedIP: {1}, SendingIP: {2}",
                Head.ToString(), EndIP, StartIP );
        }
    }
}
