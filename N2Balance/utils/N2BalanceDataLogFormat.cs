using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace N2Balance.Utils
{
    public static class N2BalanceDataLogFormat
    {
        public static readonly string[] Headers =
         {
            "DateTime",
            "N2Supply",
            "N2Pressure",
            "FrontFlowRateSV",
            "FrontFlowRatePV",
            "ExitFlowRateSV",
            "ExitFlowRatePV",
            "O2AnalyzerPosition",
            "O2Concentration",
            "O2Unit"
        };

        public static string Header
        {
            get
            {
                return string.Join(",", Headers);
            }
        }
    }
}
