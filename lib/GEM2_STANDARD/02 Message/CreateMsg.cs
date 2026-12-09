using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EZGemPlusCS;

namespace GEM2_STANDARD
{
    public class CreateMsg : IDisposable
    {
        public CEZGemPlusLib Gem { get; protected set; }
        public int MsgId { get; protected set; }

        public CreateMsg(CEZGemPlusLib gem, short stream, short function, bool wbit)
        {
            Gem = gem;

            MsgId = Gem.CreateMsg(stream, function, (short) (wbit ? 1 : 0));
        }

        public void Dispose()
        {
            Gem.SendMsg(MsgId);
        }
    }
}
