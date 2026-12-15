using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LGITGJ_TRN3A103M._4_Message
{
    public class MGRDNM
    {
        public enum ID
        {
            ActionID = 0,
            MessageID,
            OnOffMode,
            EventTime,
            ProcCode,
            EqpSeg,
            EqpCode,
            Port,
            IDType,
            DataID,
            ModelID,
            BizRuleName,
            InputParameter,
            OutputDataSetName,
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

        public string GetMsg(string lotId)
        {
            var now = DateTime.Now;
            
            _data[(int)ID.ActionID] = "[DNMRE";
            _data[(int)ID.MessageID] = "MGRDNM";
            _data[(int)ID.OnOffMode] = "ON";
            _data[(int)ID.EventTime] = $"{now:yyyyMMddHHmmss.FFF}";
            _data[(int)ID.ProcCode] = "EIF";
            _data[(int)ID.EqpSeg] = "";
            _data[(int)ID.EqpCode] = "EIF";
            _data[(int)ID.Port] = "X1";
            _data[(int)ID.IDType] = "FID";
            _data[(int)ID.DataID] = "";
            _data[(int)ID.ModelID] = "";
            _data[(int)ID.BizRuleName] = "CUS_SEL_PROD_BY_GROUPLOT_AC";
            _data[(int)ID.InputParameter] = $"(RQSTDT)MODLID=QC;GROUPPLOT={lotId};PROCID=@PROCID";
            _data[(int)ID.OutputDataSetName] = "OUTDATA";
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
