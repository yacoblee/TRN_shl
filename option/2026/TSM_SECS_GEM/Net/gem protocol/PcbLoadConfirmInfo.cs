using GEM2_STANDARD;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// Host가 S2F41 PCB_LOAD_CONFIRM으로 내려주는 PCB 투입 승인 정보이다.
    /// </summary>
    public class PcbLoadConfirmInfo
    {
        /// <summary>
        /// 투입 승인 결과이다. T는 승인, R은 레시피 변경 후 재스캔, F는 거부를 의미한다.
        /// </summary>
        public string ConfirmFlag { get; set; }
        
        /// <summary>
        /// Host가 승인 또는 거부한 PCB ID이다.
        /// </summary>
        public string PcbId { get; set; }

        /// <summary>
        /// PCB가 속한 Lot ID이다.
        /// </summary>
        public string LotId { get; set; }

        /// <summary>
        /// 작업자 또는 Host 운용 ID이다.
        /// </summary>
        public string OperId { get; set; }

        /// <summary>
        /// 제품 ID이다.
        /// </summary>
        public string ProdId { get; set; }

        /// <summary>
        /// Host가 요구하거나 확인한 레시피명이다.
        /// </summary>
        public string RecipeName { get; set; }

        /// <summary>
        /// Host가 지정한 Lane 번호이다.
        /// </summary>
        public string LaneNo { get; set; }

        /// <summary>
        /// Host가 전달한 승인/거부 사유 메시지이다.
        /// </summary>
        public string ConfirmMsg { get; set; }
    }
}
