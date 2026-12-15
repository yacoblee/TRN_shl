using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LGE.Messages
{
    public class ReplyInterlock
    {
        string _reply;
        string _requestno;
        string _type;
        string _result;
        string _ngdesc;
        string _line;
        string _lane;
        string _workface;

        public ReplyInterlock(string requestno, string type, bool result, string ngdesc)
        {
            _reply = "INTERLOCK";
            _requestno = requestno;
            _type = type;
            _result = result ? "OK" : "NG";
            _ngdesc = ngdesc;
            _line = SVAL.Get().Line;
            _lane = SVAL.Get().Lane;
            _workface = SVAL.Get().Workface;
        }

        public string Get()
        {
            var msg =
                $"REPLY={_reply}" +
                $",REQUESTNO={_requestno}" +
                $",TYPE={_type}" +
                $",RESULT={_result}" +
                $",NGDESC={_ngdesc}" +
                $",LINE={_line}" +
                $",LANE={_lane}" +
                $",WORKFACE={_workface}";

            return msg;
        }
    }
}
