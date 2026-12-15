using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace SEMThailand.MESSAGE
{
    [XmlRootAttribute( "message" )]
    public class REPLY_ALARM_LIST
    {
        //public class Header
        //{
        //    public string messagename = "REPLY_ALARM_LIST";
        //}

        public class Body
        {
            public string TIMESTAMP = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            public string EQUIPMENTID;
            public string IPADDRESS;
            public string LOTNAME;
            public string RECIPEID;
            public string USERID;
            public List<A> ALARMLIST = new List<A>();
        }

        //public class Return
        //{
        //    public string returncode;
        //    public string returnmessage;
        //}

        public Header header = new Header("REPLY_ALARM_LIST");
        public Body body = new Body();
        public Return @return = new Return();

        public void SetAlarmList( ALIDS alids )
        {
            if( alids?.ALIDs?.Values == null )
                return;

            foreach( var alid in alids.ALIDs.Values )
            {
                body.ALARMLIST.Add( new A() { ID = alid.ID, GRADE = alid.GRADE, MESSAGE = alid.GRADE } );
            }
        }
    }

    public class A
    {
        public string ID;
        public string GRADE;
        public string MESSAGE;
    }
}
