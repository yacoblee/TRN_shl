using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPORT_ONLINE_STATE
    {
        //public class Header
        //{
        //    public string messagename = "REPORT_ONLINE_STATE";
        //}

        public class Body
        {
            /// <summary>
            /// 시간
            /// </summary>
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            /// <summary>
            /// 설비코드
            /// </summary>
            public string EQUIPMENTID;
            /// <summary>
            /// IP주소
            /// </summary>
            public string IPADDRESS;
            /// <summary>
            /// ONLINE/OFFLINE
            /// </summary>
            public string ONLINESTATE;
            /// <summary>
            /// IDLE/RUN/STOP/SUDDENSTOP
            /// </summary>
            public string EQUIPMENTSTATE;
            /// <summary>
            /// 0: 양산, 1: 시양산
            /// </summary>
            public string PRODUCTIONTYPE;
            /// <summary>
            /// 유저아이디
            /// </summary>
            public string USERID;
            /// <summary>
            /// RMS 사용 여부(시스템 제어 레벨) - OFFLINE / TRACKIN / RMS
            /// </summary>
            public string EESMODE;
        }

        public Header header = new Header("REPORT_ONLINE_STATE");
        public Body body = new Body();
    }

}
