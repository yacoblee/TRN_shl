using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using HSMS;
using System.Threading.Tasks;

namespace SKHynix
{
    public partial class SKHynix_MES
    {
        private void CheckEqMode()
        {
            if (SVID_GetValue(1023) != PV.Get().EqpState.ToString())
            {
                SVID_SetValue(1023, PV.Get().EqpState);

                SendEvent(CEID.EqpChange);

                EqModeChanged?.Invoke(this, PV.Get().EqpState.ToString());
            }
        }
    }
}
