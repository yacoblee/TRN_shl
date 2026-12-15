using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LGE.Messages
{
    public class ReplyHeartbeat
    {
        string _send;
        string _requestno;
        string _line;
        string _lane;
        string _workface;

        public ReplyHeartbeat()
        {
            _send = "HEARTBEAT";
            _requestno = DateTime.Now.ToString( "yyyyMMddHHmmss" );
            _line = SVAL.Get().Line;
            _lane = SVAL.Get().Lane;
            _workface = SVAL.Get().Workface;
        }

        public string Get()
        {
            var msg =
                $"REPLY={_send}" +
                $",REQUESTNO={_requestno}" +
                $",LINE={_line}" +
                $",LANE={_lane}" +
                $",WORKFACE={_workface}";

            return msg;
        }
    }
}
