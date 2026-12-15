using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MOBIS.MES
{
    /// <summary>
    /// Alarm Occurred/Clear Notify Message.
    /// </summary>
    public class MA
    {
        public static string GetAlarmMessage(string alcd)
        {
            var sv = SV.Get();
            var msg = new List<string>();

            msg.Add(sv.MessageID);
            msg.Add("");
            msg.Add("MA");
            msg.Add(sv.FactoryID);
            msg.Add(sv.LineID);
            msg.Add(sv.OperID);
            msg.Add($"{DateTime.Now:yyyyMMddHHmmss}");
            msg.Add("S");
            msg.Add(sv.EquipmentID1);
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add(alcd);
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

        public static string GetClearMessage(string alcd)
        {
            var sv = SV.Get();
            var msg = new List<string>();

            msg.Add(sv.MessageID);
            msg.Add("");
            msg.Add("MA");
            msg.Add(sv.FactoryID);
            msg.Add(sv.LineID);
            msg.Add(sv.OperID);
            msg.Add($"{DateTime.Now:yyyyMMddHHmmss}");
            msg.Add("C");
            msg.Add(sv.EquipmentID1);
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add(alcd);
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
