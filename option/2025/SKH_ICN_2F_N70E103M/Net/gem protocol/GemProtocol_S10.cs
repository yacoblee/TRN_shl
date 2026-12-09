using GEM2;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SKH_ICN_2F_N70E103M
{
    partial class GemProtocol
    {
        protected override void OnS10F5Received(int id, short wbit, int length)
        {
            short tid = default;
            string text = default;
            var msg = new StringBuilder();

            GetLOpen(id);
            {
                tid = GetB(id);
                msg.AppendLine($"TID = {tid}");
                var cnt = GetLOpen(id);
                {
                    for (int i = 0; i < cnt; i++)
                    {
                        text = GetA(id);
                        msg.AppendLine(text);
                    }
                }
                GetLClose(id);
            }
            GetLClose(id);

            Debugs.Get.SKHICN2.Info(new { tid, text });

            MsgBox2.Show(_rf.MainForm, "S10F5 : Terminal Message", msg.ToString(), TsmLangs.OK);

            SendS10F6(id, ACK10.AcceptedForDisplay);
        }

        private void SendS10F6(int id, ACK10 ack)
        {
            var rid = ReplyMsg(id);

            AddB(rid, (byte)ack);

            SendMsg(rid);

            Debugs.Get.SKHICN2.Info(new { ack });
        }
    }
}
