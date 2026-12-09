using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EZGemPlusCS;

namespace GEM2_STANDARD
{
    public class GetList : IDisposable
    {
        public CEZGemPlusLib Gem { get; protected set; }
        public int MsgId { get; protected set; }
        public int ListCount { get; protected set; }

        public GetList(CEZGemPlusLib gem, int msgId)
        {
            Gem = gem;
            MsgId = msgId;

            ListCount = Gem.GetListItemOpen(MsgId);
        }

        public void Dispose()
        {
            Gem.GetListItemClose(MsgId);
        }
    }
}
