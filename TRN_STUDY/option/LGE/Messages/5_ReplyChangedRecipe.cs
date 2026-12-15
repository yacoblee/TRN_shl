using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LGE.Messages
{
    public class ReplyChangedRecipe
    {
        private string _reply;
        private string _requestno;
        private string _result;
        private string _recipeold;
        private string _recipenew;
        private string _changetype;
        private string _line;
        private string _lane;
        private string _workface;

        public ReplyChangedRecipe( string requestno, bool result, string recipeold, string recipenew, bool auto )
        {
            _reply = "STATUSRESULT2";
            _requestno = requestno;
            _result = result ? "OK" : "NG";
            _recipeold = recipeold;
            _recipenew = recipenew;
            _changetype = auto ? "AUTO" : "MANUAL";
            _line = SVAL.Get().Line;
            _lane = SVAL.Get().Lane;
            _workface = SVAL.Get().Workface;
        }

        public string Get()
        {
            var msg =
                $"SEND={_reply}" +
                $",REQUESTNO={_requestno}" +
                $",RESULT={_result}" +
                $",RECIPEOLD={_recipeold}" +
                $",RECIPENEW={_recipenew}" +
                $",CHANGETYPE={_changetype}" +
                $",LINE={_line}" +
                $",LANE={_lane}" +
                $",WORKFACE={_workface}";

            return msg;
        }
    }
}
