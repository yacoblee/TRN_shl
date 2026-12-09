using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitClient
{
    public class SubMaterialInfo
    {
        public string LotID { get; set; } = "";

        public string ProcessID { get; set; } = "";

        /// <summary>
        /// Sub Marerial Lot Type
        ///  1 = PPG
        ///  2 = CU-Foil Filter
        ///  3 = DF
        ///  4 = SR
        ///  >4 = Reserved
        /// 
        /// 자재보충 시나리오에 따른 'Sub Material Verfication Request' 시
        /// <MLOTID>, <MLOTSEQ>, <MLOTPN> 정보만 입력함.
        /// 
        /// 착공 시나리오에 따른 'Sub Material Verfication Request' 시에는
        /// 모든 정보를 입력함.
        /// </summary>
        public byte MLotType { get; set; }

        public string Layer { get; set; } = "";

        public string MLotId { get; set; } = "";

        public string MLotSeq { get; set; } = "";

        public string MLotPn { get; set; } = "";

        public string MLotName { get; set; } = "";

        public string MLotRemark { get; set; } = "";

        public string MLotNote { get; set; } = "";
    }
}
