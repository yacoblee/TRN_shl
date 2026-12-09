using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace MitsubishiPLC
{
    public class ReadWordReplyMsg
    {
        public string SubHeader = "D000";
        public string NetNo = "00";
        public string PlcNo = "FF";
        public string IONo = "03FF";
        public string StateNo = "00";
        public string DataLength = "000C";
        public string EndCode = "0000";

        public string Data;

        public ReadWordReplyMsg(string msg)
        {
            SubHeader = msg.Substring(0, 4);
            NetNo = msg.Substring(4, 2);
            PlcNo = msg.Substring(6, 2);
            IONo = msg.Substring(8, 4);
            StateNo = msg.Substring(12, 2);
            DataLength = msg.Substring(14, 4);
            EndCode = msg.Substring(18, 4);

            Data = msg.Substring(22, msg.Length - 22);
        }

        public List<string> GetWords()
        {
            var values = new List<string>();

            if (Data.Length % 4 == 0)
            {
                for (int i = 0; i < Data.Length; i += 4)
                {
                    values.Add(Data.Substring(i, 4));
                }
            }

            return values;
        }

    }
}
