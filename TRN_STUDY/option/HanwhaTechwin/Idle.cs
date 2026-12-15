using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaTechwin
{
    public partial class IDLE
    {
        int _idle_time;

        /// <summary>
        /// 유휴 시간 (분)
        /// </summary>
        public int IDLE_TIME {
            get {
                return _idle_time;
            }

            set {
                _idle_time = value;
            }
        }
    }
}
