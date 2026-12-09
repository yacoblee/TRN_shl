using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LGITGJ_TRN3A103M._4_Message
{
    public class MGR001
    {
        public enum ID
        {
            ActionID,
            MassageID,
            OnOffMode,
            EventTime,
            ProcessCode,
            EquipmentSegment,
            EquipmentCode,
            Port,
            IDType,
            DataID,
            ModelID,
            Quantity,
            Unit,
            SelfProcess,
            StartEndProcess,
            ATTRIBUTE01,
            ATTRIBUTE02,
            ATTRIBUTE03,
            ATTRIBUTE04,
            ATTRIBUTE05,
            ATTRIBUTE06,
            ATTRIBUTE07,
            ATTRIBUTE08,
            ATTRIBUTE09,
            ATTRIBUTE10,
        }

        public enum IDType
        {
            PSN,
            FID,
            PID,
            LOT,
            SUB,
            IMEI,
            MEID,
            USN,
            MAC, 
            MTRL,
            RUN, 
            BOX, 
        }

        private string[] _data = new string[25];

        public string GetMsg(string procCode, string eqpCode, IDType type, string dataId)
        {
            var now = DateTime.Now;

            _data[(int)ID.ActionID] = "[LOTRE";
            _data[(int)ID.MassageID] = "MGR001";
            _data[(int)ID.OnOffMode] = "ON";
            _data[(int)ID.EventTime] = $"{now:yyyyMMddHHmmss.FFF}";
            
            _data[(int)ID.ProcessCode]      = $"{procCode}";
            _data[(int)ID.EquipmentSegment] = "";
            _data[(int)ID.EquipmentCode]    = $"{eqpCode}";
            _data[(int)ID.Port]             = "";
            _data[(int)ID.IDType]           = $"{type}";
            _data[(int)ID.DataID]           = $"{dataId}";

            _data[(int)ID.ModelID]          = "";
            _data[(int)ID.Quantity]         = "";
            _data[(int)ID.Unit]             = "";
            _data[(int)ID.SelfProcess]      = "";
            _data[(int)ID.StartEndProcess]  = "";
            
            _data[(int)ID.ATTRIBUTE01] = "";
            _data[(int)ID.ATTRIBUTE02] = "";
            _data[(int)ID.ATTRIBUTE03] = "";
            _data[(int)ID.ATTRIBUTE04] = "";
            _data[(int)ID.ATTRIBUTE05] = "";
            _data[(int)ID.ATTRIBUTE06] = "";
            _data[(int)ID.ATTRIBUTE07] = "";
            _data[(int)ID.ATTRIBUTE08] = "";
            _data[(int)ID.ATTRIBUTE09] = "";
            _data[(int)ID.ATTRIBUTE10] = "]";

            return string.Join("|", _data);
        }
    }
}
