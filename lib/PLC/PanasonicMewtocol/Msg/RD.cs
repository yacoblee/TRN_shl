using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace PanasonicMewtocolEthernet.Msg
{
    public class RD
    {
        public int Id;
        private List<string> AddrList;

        public RD(int id = 1)
        {
            Id = id;
            AddrList = new List<string>();
        }

        public void AddAddress(string addr)
        {
            AddrList.Add(addr);
        }

        public string GetMessage()
        {
            var msg = $"%{Id:00}#RD{AddrList.First()}{AddrList.Last().RemoveFirst()}";

            return msg;
        }

        public Dictionary<string, int> GetValue(string msg)
        {
            var split = msg.RemoveFirst(6).SplitCount(4);
            var values = new Dictionary<string, int>();

            for (int i = 0; i < AddrList?.Count; i++)
            {
                values.Add(AddrList[i], split[i].ChangeHexPos().HexToInt());
            }

            return values;
        }
    }
}
