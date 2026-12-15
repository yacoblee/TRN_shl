using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TPlc
{
    public class TPlc
    {
        private IRF rf;

        public TPlc(IRF rf)
        {
            this.rf = rf;
        }
    }
}
