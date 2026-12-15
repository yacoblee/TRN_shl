using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public interface IDataManager
    {
        /// <summary>
        /// add the buffer to update the data.
        /// </summary>
        /// <param name="data"></param>
        void AddData(object data);

        /// <summary>
        /// update the reflow data received from the equipment.
        /// </summary>
        /// <param name="data"></param>
        void UpdateData(object data);

        /// <summary>
        /// select the reflow data according to the key(IP address).
        /// </summary>
        /// <param name="key"></param>
        void SelectData(string key);

        /// <summary>
        /// remove the buffer according to the key(IP address).
        /// </summary>
        /// <param name="key"></param>
        void RemoveData(string key);
    }
}
