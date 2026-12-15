using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitClient
{
    public class PanelProcessingInfo
    {
        public string LotID { get; set; }

        public byte LotRunningType { get; set; }

        public string ProductID { get; set; }

        public string RecipeID { get; set; }

        public string ProcessID { get; set; }

        public byte ProcessSeq { get; set; }

        public int TotalQty { get; set; }

        public int ProcessingQty { get; set; }

        // 1 = Host, 2 = Operator, 2< = Reserve. 
        public byte StartOrder { get; set; }
        
        // 1 = Equipment Offline, 2 = Attempt Online, 3 = Host Offline, 4 = Online Local, 5 = Online Remote.
        public byte StartFlag { get; set; }
        
        // 0 = NG, 1 = OK, 1< = Reserve.
        public byte UserLotConfirmedResult { get; set; }

        public byte EndFlag { get; set; }
        
        public List<SlotInfo> SlotInfos { get; set; } = new List<SlotInfo>();
    }

    public class SlotInfo
    {
        // 캐리어 투입/배출 순번.
        public byte SlotSeq { get; set; }

        // PANELID = 패널ID(리딩성공), FAIL = 패널ID(리딩실패), NOID = 미각인패널.
        public string PanelID { get; set; }
    }
}
