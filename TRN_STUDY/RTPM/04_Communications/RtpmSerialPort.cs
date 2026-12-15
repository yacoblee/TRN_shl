using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Collections;

namespace RTPM
{
    public partial class RtpmSerialPort : SerialPort
    {
        private const char ENQ = (char) 0x05;
        private const char EOT = (char) 0x04;

        public System.Timers.Timer _receivedAfterTimer;
        public System.Timers.Timer _sendedAfterTimer;

        private string InputData = String.Empty;
        public int tempCount = 1;
        public int tempCountOther = 1;
        public int channelCount = 1;
        public int channelStartAddress = 1;
        public int errorCount = 0;
        public bool isDuals;

        private List<string> cmds;
        private List<string> writeCommands = new List<string>();
        private int _readCommandsIndex;
        private int _writeCommandsIndex;
        private int currentChannel = 0;

        private int willWriteAddress;
        private string willWriteData;
        private int willWriteCount;

        public int setTempCount
        {
            get
            {
                return tempCount;
            }
            set
            {
                tempCount = value;
            }
        }

        public int setTempCountOther
        {
            get
            {
                return tempCountOther;
            }
            set
            {
                tempCountOther = value;
            }
        }

        public int setChannelCount
        {
            get
            {
                return channelCount;
            }
            set
            {
                channelCount = value;
            }
        }

        public int setChannelStartAddress
        {
            get
            {
                return channelStartAddress;
            }
            set
            {
                channelStartAddress = value;
            }
        }


        public delegate void ChangeAddressHandler ( int address, string data );
        
        public event ChangeAddressHandler Receive;
        
        protected void OnReceive ( int address, string data )
        {
            if ( Receive != null ) Receive( address, data );
        }
        
        public delegate void ChangeSingleDataHandler ( string data );
        
        public event ChangeSingleDataHandler ReceiveSingleData;
        
        protected void OnReceiveSingle ( string data )
        {
            if ( ReceiveSingleData != null ) ReceiveSingleData( data );
        }

        public delegate void CommunicationHandler ( bool error );
        
        public event CommunicationHandler Error;
        
        protected void OnError ( bool error )
        {
            if ( Error != null )
            {
                Error( error );
            }
        }

        public RtpmSerialPort ()
        {

            this._receivedAfterTimer = new System.Timers.Timer();
            this._receivedAfterTimer.Enabled = false;
            this._receivedAfterTimer.Interval = 500;
            this._receivedAfterTimer.Elapsed += new System.Timers.ElapsedEventHandler( this.SendTimeTick );

            this._sendedAfterTimer = new System.Timers.Timer();
            this._sendedAfterTimer.Enabled = false;
            this._sendedAfterTimer.Interval = 700;
            this._sendedAfterTimer.Elapsed += new System.Timers.ElapsedEventHandler( this.SendTimeTick );

            this.BaudRate = 38400;
            this.Parity = System.IO.Ports.Parity.None;
            this.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler( this.PortDataReceived );
        }

        public void Start ( string port, int tempcount, int tempcountOther, int channelcount, int startNumber, bool isDuals )
        {
            this.tempCount = tempcount;
            this.tempCountOther = tempcountOther;
            this.channelCount = channelcount;
            this.channelStartAddress = startNumber;
            this.isDuals = isDuals;
            this.errorCount = 0;
            if ( !this.PortName.Equals( port ) )
            {
                if ( IsOpen )
                {
                    DiscardInBuffer();
                    DiscardOutBuffer();
                    System.Threading.Tasks.Task.Factory.StartNew(() => Close())?.Wait();
                }
                this.PortName = port;
            }

            if ( cmds != null )
            {
                cmds.Clear();
            }
            Send();
        }

        private bool Connection ()
        {
            try
            {
                Open();
            }
            catch
            {
                return false;
            }
            return true;
        }

        private void SendTimeTick ( object sender, EventArgs e )
        {
            Send();
        }

        private void Send ()
        {
            if ( !IsOpen )
            {
                Connection();
            }

            if ( IsOpen )
            {
                if ( _writeCommandsIndex >= writeCommands.Count )
                {
                    writeCommands.Clear();
                    _writeCommandsIndex = 0;
                }
                else
                {
                    WriteToSerial( writeCommands[_writeCommandsIndex] );
                    _writeCommandsIndex++;
                }

                if ( IsEmptyWriteCommands() )
                {
                    if ( cmds == null || cmds.Count == 0 )
                    {
                        if ( cmds == null )
                        {
                            cmds = new List<string>();
                        }
                        cmds.Add( GetReadMessage( new int[] { 51, 52, 53, 54, 130 } ) );
                        cmds.Add( GetReadMessage( 301, tempCount ) );
                        if ( channelCount == 2 )
                        {
                            cmds.Add( GetReadMessage( 401, tempCountOther ) );
                        }
                    }
                    if ( _readCommandsIndex >= cmds.Count )
                    {
                        _readCommandsIndex = 0;
                    }
                    //WriteToSerial();

                    WriteToSerial( cmds[_readCommandsIndex] );
                }
            }
            else
            {
                OnError( true );
            }
        }
        
        public void WriteToSerial ( string msg )
        {
            if ( IsOpen && msg.Length > 0 )
            {
                if ( msg.Equals( willWriteData ) )
                {
                    errorCount++;
                    //Console.WriteLine(errorCount);
                    if ( errorCount == 3 )
                    {
                        //ConnectionStatus(true, "No Respone Error");
                        OnError( true );
                    }
                }
                //willWriteAddress = add;
                willWriteData = msg;
                //willWriteCount = count;
                try
                {
                    WriteLine( msg );
                    //Console.WriteLine("SEND:" + msg);
                    TimerStart( true );
                }
                catch ( Exception  )
                {
                    //ConnectionStatus(true, "Send Error" + e.ToString());
                    return;
                }
            }
        }

        private void TimerStart ( bool sendAfterStart )
        {
            if ( _receivedAfterTimer != null )
            {
                _receivedAfterTimer.Enabled = sendAfterStart ? false : true;
            }
            if ( _sendedAfterTimer != null )
            {
                _sendedAfterTimer.Enabled = sendAfterStart ? true : false;
            }
        }

        public void WriteToSerialDebug ()
        {
            //string message = (char) 0x05 + "00" + "R" + "SS" + "01" + "08" + "%MW00301" + (char) 0x04;    =====> Read
            string message = (char) 0x05 + "00" + "W" + "SS" + "01" + "08" + "%DW00301" + "0400" + (char) 0x04;// ====> Write
            //string message = (char)0x05 + "00" + "R" + "SB" + "08" + "%MW00301" + "03" + (char)0x04;
            //string message = GetContinuityReadMessage(startaddress, count);
            Console.WriteLine( "Write Message [NSerial PLC] => " + message );
            if ( IsOpen && message.Length > 0 )
            {
                string wm = message;// + GetCheckSumHexString(message);
                try
                {
                    WriteLine( wm );
                    //Console.Write(msgs, 0, 20);
                    //Write(msgs, 0, 20);
                }
                catch ( Exception e )
                {
                    Console.WriteLine( "NSerial Write Error : " + e.ToString() );
                    return;
                }
            }
        }

        private bool IsEmptyWriteCommands ()
        {
            return writeCommands.Count == 0;
        }

        private string GetReadMessage ( int address, int readcount )
        {
            string startmsg = "%DW" + string.Format( "{0:D5}", address );
            return ENQ + "00" + "RSB" + string.Format( "{0:X2}", startmsg.Length ) + startmsg + string.Format( "{0:X2}", readcount ) + EOT;
        }

        private string GetReadMessage ( int[] address )
        {
            string message = ENQ + "00" + "RSS" + string.Format( "{0:X2}", address.Length );
            string startmsg = "";
            for ( int i = 0; i < address.Length; i++ )
            {
                startmsg = "%DW" + string.Format( "{0:D5}", address[i] );
                message += string.Format( "{0:X2}", startmsg.Length ) + startmsg;
            }
            message += EOT;
            return message;
        }

        public void GetWriteMessage ( int[] address, string[] value )
        {
            if ( address != null && value != null )
            {
                string message = ENQ + "00" + "WSS" + string.Format( "{0:X2}", address.Length );
                string startmsg = "";
                for ( int i = 0; i < address.Length; i++ )
                {
                    startmsg = "%DW" + string.Format( "{0:D5}", address[i] );
                    message += string.Format( "{0:X2}", startmsg.Length ) + startmsg + value[i];
                }
                message += EOT;

                if ( !writeCommands.Contains( message ) )
                {
                    writeCommands.Add( message );
                }
            }
        }

        private string GetCheckSumHexString ( string message )
        {
            if ( message.Length > 0 )
            {
                char[] c = message.ToCharArray();
                int bcc = Convert.ToInt32( c[0] );
                for ( int i = 1; i < c.Length; i++ )
                {
                    bcc ^= Convert.ToInt32( c[i] );
                }
                return String.Format( "{0:X2}", bcc );
            }
            return "";
        }

        private void PortDataReceived ( object sender, SerialDataReceivedEventArgs e )
        {
            string Input = ReadExisting();
            errorCount = 0;
            if ( Input != string.Empty )
            {

                if ( Input.IndexOf( (char) 0x06 ) >= 0 )
                {
                    InputData = "";
                }
                InputData += Input;
            }

            if ( InputData.IndexOf( (char) 0x03 ) >= 0 )
            {
                if ( willWriteData.IndexOf( "RSB" ) >= 0 )
                {
                    //Console.WriteLine("Recieve Data [NSerial PLC] => " + InputData);
                    InputData = InputData.Substring( 1 );
                    InputData = InputData.Substring( 0, InputData.Length - 1 );
                    InputData = InputData.Substring( 9 );
                    string ret = "";
                    if ( InputData.Length % 4 == 0 )
                    {
                        for ( int i = 0; i < InputData.Length; i += 4 )
                        {
                            ret += ( string.IsNullOrEmpty( ret ) ? "" : "," ) + InputData.Substring( i, 4 );
                        }
                    }
                    //Console.WriteLine("1:" + ret);
                    if ( willWriteData.IndexOf( "00301" ) >= 0 )
                    { // channel 1
                        OnReceive( channelStartAddress, ret );
                    }
                    else if ( willWriteData.IndexOf( "00401" ) >= 0 )
                    { //channel 2
                        OnReceive( channelStartAddress + 1, ret );
                    }
                }
                else if ( willWriteData.IndexOf( "RSS" ) >= 0 )
                {
                    try
                    {
                        string currentMessage = cmds[_readCommandsIndex].Substring( 10 ); // ACK00RSS0508 ==> 8
                        Console.WriteLine( currentMessage );
                        currentMessage = currentMessage.Substring( 0, currentMessage.Length - 1 );
                        string[] cmsg = currentMessage.Split( new string[] { "08", "%DW" }, StringSplitOptions.RemoveEmptyEntries );
                        InputData = InputData.Substring( 1 );
                        InputData = InputData.Substring( 0, InputData.Length - 1 );
                        InputData = InputData.Substring( 9 );
                        string ss = string.Empty;
                        int st = 0;
                        for ( int a = 0; a < InputData.Length; a++ )
                        {
                            if ( st <= 4 )
                            {
                                ss += InputData[a] + ( st == 3 ? "," : "" );
                            }
                            else if ( st == 6 )
                            {
                                st = 0;
                            }
                            st++;
                        }
                        Console.WriteLine( "inputdata : " + ss );
                        if ( !string.IsNullOrEmpty( ss ) )
                        {
                            string[] datas = ss.Split( new string[] { "," }, StringSplitOptions.RemoveEmptyEntries );
                            if ( datas.Length == cmsg.Length )
                            {
                                for ( int i = 0; i < datas.Length; i++ )
                                {
                                    string msg = cmsg[i];
                                    string value = datas[i];
                                    if ( msg.IndexOf( "00130" ) >= 0 )
                                    { // 컨베이어 속도
                                        //Console.WriteLine("check speed ---> " + ttt);
                                        //OnReceiveSingle(NamkangControls.NSocketUtils.CONVEYOR_SPEED + ttt.ToString());
                                        Console.WriteLine( "                        check 컨베이어 속도 : " + value );
                                        OnReceiveSingle( NamkangControls.NSocketUtils.CONVEYOR_SPEED_PLC + (int) Convert.ToInt32( value, 16 ) );
                                        OnReceiveSingle( NamkangControls.NSocketUtils.REAR_CONVEYOR_SPEED_PLC + (int) Convert.ToInt32( value, 16 ) );
                                    }
                                    else if ( msg.IndexOf( "00051" ) >= 0 )
                                    { // 입구1 카운트
                                        //Console.WriteLine("check in count ---> " + vvv);
                                        //OnReceiveSingle(NamkangControls.NSocketUtils.PCB_IN + vvv.ToString());
                                        Console.WriteLine( "                        check 입구 1 : " + value );
                                        OnReceiveSingle( NamkangControls.NSocketUtils.PCB_IN + (int) Convert.ToInt32( value, 16 ) + "_1" );
                                    }
                                    else if ( msg.IndexOf( "00052" ) >= 0 )
                                    { // 출구1 카운트
                                        //Console.WriteLine("check out count ---> " + sss);
                                        //OnReceiveSingle(NamkangControls.NSocketUtils.PCB_OUT + sss.ToString());
                                        Console.WriteLine( "                        check 출구 1 : " + value );
                                        OnReceiveSingle( NamkangControls.NSocketUtils.PCB_OUT + (int) Convert.ToInt32( value, 16 ) + "_1" );
                                    }
                                    else if ( msg.IndexOf( "00053" ) >= 0 )
                                    { // 출구2
                                        Console.WriteLine( "                        check 입구 2 : " + value );
                                        OnReceiveSingle( NamkangControls.NSocketUtils.PCB_IN + (int) Convert.ToInt32( value, 16 ) + "_2" );
                                    }
                                    else if ( msg.IndexOf( "00054" ) >= 0 )
                                    { // 출구1
                                        Console.WriteLine( "                        check 출구 2 : " + value );
                                        OnReceiveSingle( NamkangControls.NSocketUtils.PCB_OUT + (int) Convert.ToInt32( value, 16 ) + "_2" );
                                    }
                                }
                            }
                        }
                    }
                    catch ( Exception ee )
                    {
                        Console.WriteLine( ee.Message );
                        Console.WriteLine( ee.StackTrace );
                    }

                }
                _readCommandsIndex++;
                TimerStart( false );
            }
        }

        public void TimerStop ()
        {
            if ( _receivedAfterTimer != null )
            {
                _receivedAfterTimer.Enabled = false;
            }
            if ( _sendedAfterTimer != null )
            {
                _sendedAfterTimer.Enabled = false;
            }
        }

        public void TimerStart ()
        {
            TimerStart( true );
        }

        public void ChangeInformation ( int tempCount, int tempCountOther, int channelCount, int channelStartAddress )
        {
            setTempCount = tempCount;
            setTempCountOther = tempCountOther;
            setChannelCount = channelCount;
            setChannelStartAddress = channelStartAddress;
            if ( cmds != null )
            {
                cmds.Clear();
            }

        }

    }
}
