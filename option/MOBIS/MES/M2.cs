using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MOBIS.MES
{
    public class M2
    {
        private void SetMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            var splited = message.Split('/');

            if (splited.Length != 24)
                return;

            if (splited[0] != SV.Get().MessageID)
                return;

            if (splited[2] != "M2")
                return;

            if (splited[3] != SV.Get().FactoryID)
                return;

            if (splited[4] != SV.Get().LineID)
                return;

            if (splited[5] != SV.Get().OperID)
                return;

            if (splited[7] != "1")
                return;

            if (splited[8] != SV.Get().EquipmentID1)
                return;

            if (splited[9] != "1")
                return;

            //if (splited[12] != "0")
            //    return;

            //if (splited[13] != "1")
            //    return;

            var prod = splited[15];
            var mes_result = splited[16];
            var udf1 = splited[17] == "BOT" ? true : false;
            var mes_code = splited[22];
            var mes_msg = splited[23];


        }
    }
}
