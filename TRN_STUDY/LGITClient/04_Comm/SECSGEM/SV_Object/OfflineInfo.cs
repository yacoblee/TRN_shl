using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitClient
{
    public class OfflineInfo
    {
        public string PreviousControlState { get; set; }

        public string CurrentControlState { get; set; }

        public string ControlStateChangeReasonCode { get; set; }

        public string ControlStateChangeReasonText { get; set; }

        public string ControlStateChangeOrder { get; set; }
    }
}
