using GEM2;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SkHynixIcheon
{
    public class PcbLoadConfirmInfo
    {
        public string ConfirmFlag { get; set; }
        
        public string PcbId { get; set; }

        public string LotId { get; set; }

        public string OperId { get; set; }

        public string ProdId { get; set; }

        public string RecipeName { get; set; }

        public string ConfirmMsg { get; set; }
    }
}
