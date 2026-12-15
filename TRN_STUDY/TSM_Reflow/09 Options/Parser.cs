using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TSM_Reflow.opt.LGE
{
    public interface IParser
    {
        void Parse(string msg);
    }

    public class StartMLSvrPGM : IParser
    {
        public string SENDCN;
        public string TIMESTAMP;
        public string PC_CODE;
        public string STATUS;

        public void Parse(string msg) {
            string[] splits = msg.Split( '&' );
            foreach (var item in splits) {
                string[] values = item.Split( '=' );
                switch (values[0]) {
                case "SENDCN":
                    SENDCN = values[1];
                    break;
                case "TIMESTAMP":
                    TIMESTAMP = values[1];
                    break;
                case "PC_CODE":
                    PC_CODE = values[1];
                    break;
                case "STATUS":
                    STATUS = values[1];
                    break;
                }
            }
        }
    }
}
