using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace LgitClient
{
    public class CtData
    {
        /// <summary>
        /// | 1 = Offline Change Request
        /// | 2 = Loaded Lot ID Report
        /// | 3 = Process Program Selected Report 
        /// | 4 = Sub Material Verification Request
        /// | 5 = Sub Material Data Request
        /// | 6 = SPEC Info Request
        /// | 7 = Lot End Data Request
        /// </summary>
        public string CtTimeoutData { get; set; }

        /// <summary>
        /// SxxFyy ex)S2F49
        /// </summary>
        public string Mexp { get; set; }

        /// <summary>
        /// START
        /// CANCEL
        /// PERMIT
        /// </summary>
        public string Edid { get; set; }

        public LotInfo Lot { get; set; }

        public string ControlState { get; set; }

        public string Code { get; set; }

        public string Text { get; set; }

        public string Order { get; set; }
    }
}
