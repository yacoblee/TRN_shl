using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Net.Sockets;
using TsmReference;

namespace TSM_Reflow.opt.LGE
{
    public class LGEMessageFormat
    {
        private const char STX = (char)0x02;
        private int length; // 8 bytes.
        private int systemByte = 0; // 4 bytes.
        private const int type = 1; // 1 bytes.
        private IMessage message;
        private const char ETX = (char)0x03;


        public int Length {
            set {
                length = value;
            }
        }
        public int SystemByte {
            set {
                systemByte = value;
            }
        }


        public LGEMessageFormat() {
            length = 0;
            systemByte = 0;
        }

        public void SetMessage(IMessage msg) {
            message = msg;
            if (systemByte > 9999)
                systemByte = 1;
            else
                systemByte++;
        }

        public string ToMessage() {
            string msg = message != null ? message.ToMessage() : string.Empty;
            this.length = msg.Length;

            StringBuilder sb = new StringBuilder();
            sb.Append( STX );
            sb.Append( length.ToString( "D8" ) );
            sb.Append( systemByte.ToString( "D4" ) );
            sb.Append( type.InRange(0, 1) ? type.ToString() : "1" );
            sb.Append( msg );
            sb.Append( ETX );

            return sb.ToString();
        }
    }

    public class StartEqpPGM : IMessage
    {
        //
        // Do NOT change the field order.
        //
        /// <summary>
        /// PC name.
        /// </summary>
        public string SENDCN;
        /// <summary>
        /// The equipment type. This value was getting from UI.
        /// </summary>
        public string EQP_TYPE; 
        /// <summary>
        /// The equipment ID. This value was getting from UI.
        /// </summary>
        public string EQP_ID;
        /// <summary>
        /// The operating start time of the equipment.
        /// </summary>
        public string TIMESTAMP; 
        /// <summary>
        /// PC IP
        /// </summary>
        public string PC_CODE; 
        /// <summary>
        /// 0: Heart beat, 1: Common message.
        /// </summary>
        public string STATUS; 

        public string ToMessage() {
            StringBuilder sb = new StringBuilder();

            Type type = this.GetType();
            FieldInfo[] infos = type.GetFields();
            foreach (var item in infos) {
                sb.Append( item.Name );
                sb.Append( "=" );
                sb.Append(item.GetValue( this ));
                sb.Append( "&" );
            }
            sb.Remove( sb.Length - 1, 1 );

            return sb.ToString();
        }
    }

    public class ResultMNEStatus : IMessage
    {
        private IMessage msg;
        /// <summary>
        /// Alarm code.
        /// </summary>
        public string ALARM_LIST;
        /// <summary>
        /// Line information.
        /// </summary>
        public string LINE;

        public ResultMNEStatus(IMessage msg) {
            this.msg = msg;
        }

        public string ToMessage(){
            StringBuilder sb = new StringBuilder();
            
            sb.Append(msg.ToMessage());
            sb.Append( "&ALARM_LIST=" );
            sb.Append( ALARM_LIST );
            sb.Append( "&LINE=" );
            sb.Append( LINE );

            return sb.ToString();
        }
    }

    public interface IMessage
    {
        string ToMessage();
    }
}
