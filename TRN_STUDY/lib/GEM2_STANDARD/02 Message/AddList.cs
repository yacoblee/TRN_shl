using EZGemPlusCS;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace GEM2_STANDARD
{
    public class AddList : IDisposable
    {
        public CEZGemPlusLib _gem { get; protected set; }
        private int _msgId;

        public AddList(CEZGemPlusLib gem, int msgId)
        {
            _gem = gem;
            _msgId = msgId;

            _gem.OpenListItem(_msgId);
        }

        public void Dispose()
        {
            _gem.CloseListItem(_msgId);
        }
    }
}
