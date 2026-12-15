using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitClient
{
    public class OperatorCallInfo
    {
        /// <summary>
        /// Operator Call Type
        /// 0 : Inform Only(화면 표시만 함)
        /// 1 = 화면 표시, Signal / Buzzer 동작
        /// </summary>
        public byte CallType { get; set; } = default;

        public string OpcallCode { get; set; } = "";

        public string OpcallText { get; set; } = "";
    }
}
