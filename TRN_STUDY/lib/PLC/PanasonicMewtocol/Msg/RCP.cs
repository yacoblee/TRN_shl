using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace PanasonicMewtocolEthernet.Msg
{
    /// <summary>
    /// 접점 에리어 리드(복수점)
    /// </summary>
    public class RCP
    {
        public int ID;
        public List<string> AddressList;

        public RCP(int id = 1)
        {
            ID = id;
            AddressList = new List<string>();
        }

        public void AddAddress(params string[] address)
        {
            for (int i = 0; i < address.Length && i < 8; i++)
            {
                AddressList.Add(address[i]);
            }
        }

        public string GetMessage()
        {
            var msg = $"%{ID:00}#RCP{AddressList.Count}";

            foreach (var addr in AddressList)
            {
                msg += $"{addr}";
            }

            return msg;
        }

        public Dictionary<string, int> GetValue(string msgWithoutBCC)
        {
            var data = msgWithoutBCC.RemoveFirst(6);
            var values = new Dictionary<string, int>();

            for (int i = 0; i < data.Length; i++)
            {
                values.Add(AddressList[i], data[i].ToInt());
            }

            return values;
        }
    }
}
