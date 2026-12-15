using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MOBIS.MES
{
    /// <summary>
    /// Process result message format.
    /// </summary>
    public class M3
    {
        public static string GetMessage(string brcd, float cycleTime)
        {
            var sv = SV.Get();
            var msg = new List<string>();

            msg.Add(sv.MessageID);
            msg.Add("");
            msg.Add("M3");
            msg.Add(sv.FactoryID);
            msg.Add(sv.LineID);
            msg.Add(sv.OperID);
            msg.Add($"{DateTime.Now:yyyyMMddHHmmss}");
            msg.Add("1");
            msg.Add(sv.EquipmentID1);
            msg.Add("1");
            msg.Add(brcd);
            msg.Add("");
            msg.Add("0");
            msg.Add("1");
            msg.Add($"{cycleTime:0.000}");
            msg.Add("");
            msg.Add("");
            msg.Add("");
            msg.Add(PV.Get().TraceAbilityData);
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
