using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class MSG_REQUEST_LINK_TEST
    {
        //public class Header
        //{
        //    public string messagename = "REQUEST_LINK_TEST";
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
            public string EQUIPMENTID;
            /// <summary>
            /// IP 주소
            /// </summary>
            public string IPADDRESS;
        }

        public Header header = new Header("REQUEST_LINK_TEST");
        public Body body = new Body();
    }

}
