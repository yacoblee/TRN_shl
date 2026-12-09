using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitClient
{
    public class LotInfo
    {
        public LotState LotState { get; set; } = default;

        public DateTime StartTime { get; set; } = default;

        public DateTime EndTime { get; set; } = default;

        // 260716 jdh
        public string EqpId { get; set; } = "";

        // 260716 jdh
        public string EqpName { get; set; } = "";

        public string LotId { get; set; } = "";

        /// <summary>
        /// 0 : Normal Lot
        /// 1 : Test Lot
        /// 3 : Dummy Lot
        /// </summary>
        public byte LotRunningType { get; set; } = default;

        public string ProductId { get; set; } = "";

        public string RecipeId { get; set; } = "";

        public string ProcessId { get; set; } = "";

        public byte ProcessSeq { get; set; } = default;

        // 260710 jdh -> 0설정해두었음
        public int WipSeq { get; set; } = 0;

        /// <summary>
        /// 총 수량
        /// </summary>
        public int TotalQty { get; set; } = default;

        /// <summary>
        /// 작업 수량
        /// </summary>
        public int ProcessingQty { get; set; } = default;

        /// <summary>
        /// Processing Start Order
        /// 1 = Host 
        /// 2 = Operator 
        /// >2 = Reserve
        /// </summary>
        public byte StartOrder { get; set; } = default;

        /// <summary>
        /// | Processing Start Flag (Lot Start 시 Control State)
        /// | 1 = Equipment Offline
        /// | 2 = Attempt Online
        /// | 3 = Host Offline
        /// | 4 = Online Local
        /// | 5 = Online Remote
        /// </summary>
        public byte StartFlag { get; set; } = default;

        /// <summary>
        /// [User Lot confirmed result]
        /// | 0 = NG
        /// | 1 = OK
        /// </summary>
        public byte UserLotConfirmedResult { get; set; } = default;

        /// <summary>
        /// End Flag
        ///  0 = Normal End(TQ= PQ)
        ///  1 = Abnormal End(TQ≠PQ)
        ///  >1 = Reserve
        ///  : N-Box
        /// </summary>
        public byte EndFlag => (byte)(TotalQty == ProcessingQty ? 0 : 1);

        /// <summary>
        /// Lot Split Flag (Press 설비로 분할 투입 여부)
        ///     N = No(Default) : 분할 투입 안함
        ///     Y = Yes : 분할 투입함
        ///     X = 분할 투입 설정하지 않음(Auto Layup이 Offline일 경우)
        ///     : N-Box
        /// </summary>
        public string LotSplit { get; set; } = "";

        public Dictionary<string, string> CpValues { get; set; } = new Dictionary<string, string>();

        public string UnitQty { get; set; } = "";

        /// <summary>
        /// Delete Order
        /// 1 = Host 
        /// 2 = Operator 
        /// >2 = Reserve
        /// </summary>
        public byte DeleteOrder { get; set; } = default;

        /// <summary>
        /// Processing Qty Change Order
        /// 1 = Host 
        /// 2 = Operator 
        /// >2 = Reserve
        /// </summary>
        public byte PqChangeOrder { get; set; } = default;

        public string CancelCode { get; set; } = "";

        public string CancelText { get; set; } = "";

        /// <summary>
        /// Cancel Order Type
        /// 1 = Host 
        /// 2 = Operator 
        /// >2 = Reserve
        /// </summary>
        public byte CancelOrder { get; set; } = default;

        public string PauseCode { get; set; } = "";

        public string PauseText { get; set; } = "";

        /// <summary>
        /// Pause Order Type
        /// 1 = Host 
        /// 2 = Operator 
        /// >2 = Reserve
        /// </summary>
        public byte PauseOrder { get; set; } = default;

        /// <summary>
        /// Resume Order Type
        /// 1 = Host 
        /// 2 = Operator 
        /// >2 = Reserve
        /// </summary>
        public byte ResumeOrder { get; set; } = default;

        public string AbortCode { get; set; } = "";

        public string AbortText { get; set; } = "";

        /// <summary>
        /// Abort Order Type
        /// 1 = Host 
        /// 2 = Operator 
        /// >2 = Reserve
        /// </summary>
        public byte AbortOrder { get; set; } = default;

        public Dictionary<string, string> SpecInfo { get; set; } = new Dictionary<string, string>();

        // 260716 jdh
        public Dictionary<string, string> SubMtrlInfo { get; set; } = new Dictionary<string, string>();
    }
}
