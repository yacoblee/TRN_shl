using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitClient
{
    public class IdleReasonInfo
    {
        public string EioSeq { get; set; } = "";

        public string IdleReasonCode { get; set; } = "";
        public string IdleStartTime { get; set; } = "";
        public string IdleEndTime { get; set; } = "";
        public string IdleNote { get; set; } = "";
    }
}
