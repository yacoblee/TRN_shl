using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace LGITGJ_TRN3A103M._4_Message
{
    public class MGR113
    {
        public enum ID
        {
            ActionID,
            MassageID,
            OnOffMode,
            EventTime,
            ProcCode,
            EqpSegment,
            EqpCode,
            Port,
            IDType,
            DataID,
            ModelID,
            Phase,
            Side,
            PPID,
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

        private string[] _data = new string[24];

        public string GetMsg(/*bool onOffMOode, string procCode, */)
        {
            var now = DateTime.Now;

            _data[(int)ID.ActionID] = "[RMSRE";
            _data[(int)ID.MassageID] = "MGR113";
            _data[(int)ID.OnOffMode] = "ON";
            _data[(int)ID.EventTime] = $"{now:yyyyMMddHHmmss.FFF}";

            _data[(int)ID.ProcCode]         = "";
            _data[(int)ID.EqpSegment]       = "";
            _data[(int)ID.EqpCode]          = "";
            _data[(int)ID.Port]             = "";
            _data[(int)ID.IDType]           = "";
            
            _data[(int)ID.DataID]               = "";
            _data[(int)ID.ModelID]          = "";
            _data[(int)ID.Phase]            = "";
            _data[(int)ID.Side]             = "";
            _data[(int)ID.PPID]             = "";
            
            _data[(int)ID.ATTRIBUTE01]      = "";
            _data[(int)ID.ATTRIBUTE02]      = "";
            _data[(int)ID.ATTRIBUTE03]      = "";
            _data[(int)ID.ATTRIBUTE04]      = "";
            _data[(int)ID.ATTRIBUTE05]      = "";
            _data[(int)ID.ATTRIBUTE06]      = "";
            _data[(int)ID.ATTRIBUTE07]      = "";
            _data[(int)ID.ATTRIBUTE08]      = "";
            _data[(int)ID.ATTRIBUTE09]      = "";
            _data[(int)ID.ATTRIBUTE10]      = "]";


            return string.Join("|", _data);
        }
    }
}
