using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LGE.Messages
{
    public class ReplySwitchRecipe
    {
        string _reply;
        string _requestno;
        string _result;
        string _recipe;
        string _line;
        string _lane;
        string _workface;

        public ReplySwitchRecipe( string requestno, bool result, string recipe )
        {
            _reply = "SWITCHRECIPE";
            _requestno = requestno;
            _result = result ? "OK" : "NG";
            _recipe = recipe;
            _line = SVAL.Get().Line;
            _lane = SVAL.Get().Lane;
            _workface = SVAL.Get().Workface;
        }

        public string Get()
        {
            var msg =
                $"REPLY={_reply}" +
                $",REQUESTNO={_requestno}" +
                $",RESULT={_result}" +
                $",RECIPE={_recipe}" +
                $",LINE={_line}" +
                $",LANE={_lane}" +
                $",WORKFACE={_workface}";

            return msg;
        }
    }
}
