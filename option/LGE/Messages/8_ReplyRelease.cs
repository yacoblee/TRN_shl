using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LGE.Messages
{
    public class ReplyRelease
    {
        string _reply;
        string _requestno;
        string _result;
        string _ngdesc;
        string _line;
        string _lane;
        string _workface;

        public ReplyRelease(string requestno, bool result, string ngdesc)
        {
            _reply = "Release";
            _requestno = requestno;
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
                $",RESULT={_result}" +
                $",NGDESC={_ngdesc}" +
                $",LINE={_line}" +
                $",LANE={_lane}" +
                $",WORKFACE={_workface}";

            return msg;
        }
    }
}
