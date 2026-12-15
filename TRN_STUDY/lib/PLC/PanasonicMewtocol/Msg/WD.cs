using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace PanasonicMewtocolEthernet.Msg
{
    public class WD
    {
        public int Id = 0;
        private Dictionary<string, int> AddressList;

        public WD(int id = 1)
        {
            Id = id;
            AddressList = new Dictionary<string, int>();
        }

        public void AddAddress(string address, int value)
        {
            AddressList.Add(address, value);
        }

        public string GetMessage()
        {
            var startAd = AddressList.First().Key;
            var endAd = AddressList.Last().Key;

            var msg = $"%{Id:00}#WD{startAd}{endAd.RemoveFirst()}";

            foreach (var addr in AddressList)
            {
                msg += addr.Value.ToHex().ChangeHexPos();
            }

            return msg;
        }

        public Dictionary<string, int> GetValue()
        {
            return AddressList;
        }
    }
}
