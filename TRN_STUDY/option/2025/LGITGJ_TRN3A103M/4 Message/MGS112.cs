using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace LGITGJ_TRN3A103M._4_Message
{
    public class MGS112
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

        public string this[int index] => _data[index];

        private string[] _data = new string[26];

        public bool ParseMsg(string[] split)
        {
            try
            {
                for (int i = 0; i < _data.Length; i++)
                {
                    _data[i] = split[i].Trim();
                }

                return true;
            }
            catch (Exception ex)
            {
                Debugs.Get.LGITGJ.Error(ex);
                return false;
            }
        }

    }
}
