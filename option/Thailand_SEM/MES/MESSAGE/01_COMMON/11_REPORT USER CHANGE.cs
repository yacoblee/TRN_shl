using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPORT_USER_CHANGE
    {
        //public class Header
        //{
        //    public string messagename = "REPORT_USER_CHANGE";
        //}

        public class Body
        {
            /// <summary>
            /// 시간
            /// </summary>
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            /// <summary>
            /// 설비 코드
            /// </summary>
            public string EQUIOPMENTID;
            /// <summary>
            /// IP 주소
            /// </summary>
            public string IPADDRESS;
            /// <summary>
            /// 작업자 사번
            /// </summary>
            public string USERID;
            /// <summary>
            /// RMS 사용 여부(시스템 제어 레벨) - OFFLINE / TRACKIN / RMS
            /// </summary>
            public string EESMODE;
        }

        public Header header = new Header("REPORT_USER_CHANGE");
        public Body body = new Body();
    }

}
