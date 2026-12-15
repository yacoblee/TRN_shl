using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace PanasonicMewtocolEthernet.Msg
{
    /// <summary>
    /// 접점 에리어 라이트(복수)
    /// Y, R, L
    /// </summary>
    public class WCP
    {
        public int Id;

        public Dictionary<string, int> AddressList;

        public WCP(int id = 1)
        {
            Id = id;
            AddressList = new Dictionary<string, int>();
        }

        /// <summary>
        /// 총 8개까지 가능.
        /// </summary>
        public void AddAddress(string address, int value)
        {
            if (AddressList.Count > 8)
            {
                return;
            }
            AddressList.Add(address, value);
        }

        public string GetMessage()
        {
            var msg = $"%{Id:00}#WCP{AddressList.Count}";

            foreach (var addr in AddressList)
            {
                msg += $"{addr.Key}{addr.Value}";
            }

            return msg;
        }

        public Dictionary<string, int> GetValue()
        {
            return AddressList;
        }
    }
}
