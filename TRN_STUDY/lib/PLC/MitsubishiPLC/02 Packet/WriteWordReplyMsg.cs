using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace MitsubishiPLC
{
    public class WriteWordReplyMsg
    {
        public string SubHeader = "D000";
        public string NetNo = "00";
        public string PlcNo = "FF";
        public string IONo = "03FF";
        public string StateNo = "00";
        public string DataLength = "000C";
        public string EndCode = "0000";

        public string Data;

        public WriteWordReplyMsg(string msg)
        {
            if (04 <= msg.Length) SubHeader = msg.Substring(0, 4);
            if (06 <= msg.Length) NetNo = msg.Substring(4, 2);
            if (08 <= msg.Length) PlcNo = msg.Substring(6, 2);
            if (12 <= msg.Length) IONo = msg.Substring(8, 4);
            if (14 <= msg.Length) StateNo = msg.Substring(12, 2);
            if (18 <= msg.Length) DataLength = msg.Substring(14, 4);
            if (22 <= msg.Length) EndCode = msg.Substring(18, 4);

            if (22 < msg.Length) Data = msg.Substring(22, msg.Length - 22);
        }

        public List<int> GetWords()
        {
            var values = new List<int>();

            if (Data.Length % 4 == 0)
            {
                for (int i = 0; i < Data.Length; i += 4)
                {
                    values.Add(Data.Substring(i, 4).HexToInt16());
                }
            }

            return values;
        }
    }
}
