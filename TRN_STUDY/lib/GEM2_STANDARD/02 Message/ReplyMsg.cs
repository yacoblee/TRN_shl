using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EZGemPlusCS;

namespace GEM2_STANDARD
{
    public class ReplyMsg : IDisposable
    {
        public CEZGemPlusLib Gem { get; protected set; }
        public int ReplyId { get; protected set; }

        public ReplyMsg(CEZGemPlusLib gem, int msgId)
        {
            Gem = gem;
            ReplyId = Gem.CreateReplyMsg(msgId);
        }

        public void Dispose()
        {
            Gem.SendMsg(ReplyId);
        }
    }
}
