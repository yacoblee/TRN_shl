using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LGE.Messages
{
    public class ReplyEqpStatus
    {
        private string _reply = "EQPSTATUS";
        private string _requestno;
        private string _line;
        private string _lane;
        private string _workface;
        private string _status;
        private string _type;

        public ReplyEqpStatus( string requestno, string status, string type )
        {
            _reply = "EQPSTATUS";
            _requestno = requestno;
            _line = SVAL.Get().Line;
            _lane = SVAL.Get().Lane;
            _workface = SVAL.Get().Workface;
            _status = status;
            _type = type;
        }

        public string Get()
        {
            var msg =
                $"REPLY={_reply}" +
                $",REQUESTNO={_requestno}" +
                $",LINE={_line}" +
                $",LANE={_lane}" +
                $",WORKFACE={_workface}" +
                $",STATUS={_status}" +
                $",TYPE={_type}";

            return msg;
        }
    }
}
