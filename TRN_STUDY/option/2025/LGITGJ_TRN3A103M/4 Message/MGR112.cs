using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LGITGJ_TRN3A103M._4_Message
{
    public class MGR112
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
            IssueCode,
            IssueReason,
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

        private string[] _data = new string[26];

        public string GetMsg(string modelId, string recipeId, int issueCode, int issueReason)
        {
            var now = DateTime.Now;

            _data[(int)ID.ActionID] = "[RMSRE";
            _data[(int)ID.MassageID] = "MGR112";
            _data[(int)ID.OnOffMode] = "ON";
            _data[(int)ID.EventTime] = $"{now:yyyyMMddHHmmss.FFF}";
            
            _data[(int)ID.ProcCode] = "EIF";
            _data[(int)ID.EqpSegment] = "";
            _data[(int)ID.EqpCode] = "EIF";
            _data[(int)ID.Port] = "";
            _data[(int)ID.IDType] = "FID";
            _data[(int)ID.DataID] = "";
            
            _data[(int)ID.ModelID] = $"{modelId}";
            _data[(int)ID.Phase] = "";
            _data[(int)ID.Side] = "";
            _data[(int)ID.PPID] = $"{recipeId}";
            _data[(int)ID.IssueCode] = $"{issueCode}";
            _data[(int)ID.IssueReason] = $"{issueReason}";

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
