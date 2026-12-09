using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public class ALID
    {
        public string ID { get; set; }
        public string GRADE { get; set; }
        public string MESSAGE { get; set; }
        public bool IsAlarmed { get; set; }

        public ALID() { }
        public ALID( string id, string grade, string message )
        {
            ID = id;
            GRADE = grade;
            MESSAGE = message;
            IsAlarmed = false;
        }
    }
}
