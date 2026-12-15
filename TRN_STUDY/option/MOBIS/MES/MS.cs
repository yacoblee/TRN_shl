using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MOBIS.MES
{
    public class MS
    {
        public static string GetMessage()
        {
            var sv = SV.Get();
            var msg = new List<string>();

            msg.Add(sv.MessageID);
            msg.Add("");
            msg.Add("MS");
            msg.Add(sv.FactoryID);
            msg.Add(sv.LineID);
            msg.Add(sv.OperID);
            msg.Add($"{DateTime.Now:yyyyMMddHHmmss}");
            msg.Add("1");
            msg.Add(sv.EquipmentID1);
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add($"{PV.Get().ProcessMode}\\{PV.Get().ProcessState}");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");

            var sb = new StringBuilder();
            for (int i = 0; i < msg.Count; i++) {
                sb.Append(msg[i] + "/");
            }

            return sb.ToString().RemoveLast();
        }
    }
}
