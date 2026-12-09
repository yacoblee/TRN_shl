using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;
using GEM2;

namespace SkHynixIcheon
{
    public enum Rcmd
    {
        [StringValue("START")] Start,
        [StringValue("CONTROL_MODE")] ControlMode,
        [StringValue("PCB_LOAD_CONFIRM")] PcbLoadConfirm,
        [StringValue("PP_SELECT")] PpSelect,
    }
}
