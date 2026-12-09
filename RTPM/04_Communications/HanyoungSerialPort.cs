using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Collections;

namespace RTPM
{
    public partial class HanyoungSerialPort : SerialPort
    {
        public System.Windows.Forms.Timer timer;
        private string InputData = String.Empty;
        public int tempCount = 1;
        public int tempCountOther = 1;
        public int channelCount = 1;
        public int channelStartAddress = 1;
        public int errorCount = 0;
        public bool isDuals;

        public delegate void ChangeAddressHandler ( int address, string data );
        public event ChangeAddressHandler Receive;
        protected void OnReceive ( int address, string data )
        {
            if ( Receive != null ) Receive( address, data );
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

        public HanyoungSerialPort ()
        {
            this.timer = new System.Windows.Forms.Timer();
            this.timer.Enabled = false;
            this.timer.Interval = 800;
            //800;
            this.timer.Tick += new System.EventHandler( this.timer_Tick );

            this.BaudRate = 19200;
            this.Parity = System.IO.Ports.Parity.Even;
            this.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler( this.PortDataReceived );
        }

        public void TimerStart ()
        {
            if ( !timer.Enabled )
            {
                timer.Enabled = true;
            }
        }

        public void TimerStop ()
        {
            if ( timer.Enabled )
            {
                timer.Enabled = false;
            }
        }

        public void Start ( string port, int tempcount, int tempcountOther, int channelcount, int startNumber, bool isDuals )
        {
            if ( !timer.Enabled )
            {
                timer.Enabled = true;
            }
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
        }

        private bool Connection ()
        {
            try
            {
                Open();
            }
            catch ( Exception )
            {
                return false;
            }
            return true;
        }

        private void timer_Tick ( object sender, EventArgs e )
        {
            if ( !IsOpen )
            {
                Connection();
            }

            if ( IsOpen )
            {
                if ( channelCount <= currentChannel )
                {
                    currentChannel = 0;
                }
                WriteToSerial( channelStartAddress + currentChannel, currentChannel == 0 ? tempCount : tempCountOther );
                currentChannel++;

                errorCount++;
                if ( errorCount == 3 )
                {
                    OnError( true );
                }
            }
            else
            {
                OnError( true );
            }
        }

        private int currentChannel = 0;

        public void WriteToSerial ( int startaddress, int count )
        {
            //Console.WriteLine(startaddress);
            string message = String.Format( "{0:00}", startaddress ) + "DRS," + $"{count:00}" + "," + "0001";
            //Console.WriteLine("Write Message [NSerial] => " + message);
            if ( IsOpen && message.Length > 0 )
            {
                string wm = (char) 2 + message + "\r\n";
                try
                {
                    WriteLine( wm );
                }
                catch ( Exception e )
                {
                    Console.WriteLine( "NSerial Write Error : " + e.ToString() );
                    return;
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
            if ( Input != String.Empty )
            {
                if ( Input.IndexOf( (char) 2 ) >= 0 )
                {
                    InputData = "";
                }
                InputData += Input;
                //Console.WriteLine("Recive Data [NSerial] => " + Input);
                if ( InputData.IndexOf( "\r\n" ) >= 0 )
                {
                    int index1 = InputData.IndexOf( "DRS,OK" );
                    if ( index1 >= 0 )
                    {
                        int index2 = InputData.IndexOf( (char) 0x02 );
                        if ( index2 > 0 )
                        {
                            InputData = InputData.Substring( index2 );
                        }
                        CheckSum( InputData );
                    }
                }
            }
        }

        private void CheckSum ( string message )
        {
            int starindex = message.IndexOf( "\r\n" );

            if ( starindex >= 9 )
            {
                try
                {
                    //string checksum = message.Substring(starindex - 2, 2);
                    string msg = message.Substring( 1, starindex - 1 );
                    //SetText("\r\n2->" + message.Length + " : " + checksum + " : " + b);
                    //Console.WriteLine("--" + message);
                    //Console.WriteLine("++" + msg);
                    //Console.WriteLine("&&" + msg.Substring(9));
                    //if (GetCheckSumHexString(msg).Equals(checksum)) {
                    string address = message.Substring( 1, 2 );
                    ReceiveAddressData( address, msg.Substring( 9 ) );
                    //}
                }
                catch ( Exception e )
                {
                    Console.WriteLine( "Serial Error : " + e.ToString() );
                }
            }
            else
            {
                Console.WriteLine( "Serial Error : [" + message + "]" );
            }
        }

        private void ReceiveAddressData ( string address, string message )
        {
            errorCount = 0;
            int ad = 0;
            try
            {
                ad = Convert.ToInt32( address );
            }
            catch
            {
            }

            /*
            if (isDuals) {
              string[] stringArray = message.Split(',');
              int fcount = 0;
              int rcount = 0;
              for (int i = 0; i < stringArray.Length; i++) {
                if (ad == channelStartAddress) {
                  if (fronts.Count <= fcount) {
                    fronts.Add(stringArray[i]);
                  }
                  else {
                    fronts[fcount] = stringArray[i];
                  }
                  fcount++;
                }
                else {
                  if (rears.Count <= rcount) {
                    rears.Add(stringArray[i]);
                  }
                  else {
                    rears[rcount] = stringArray[i];
                  }
                  rcount++;
                }
              }
              OnReceive(ad, ad == channelStartAddress ? GetFronts() : GetRears());
            }
            else {
              OnReceive(ad, message);
            }
             * */
            OnReceive( ad, message );
            //Console.WriteLine(tempCount + " - " + tempCountOther + " - " + ad + " : " + channelStartAddress);
        }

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
    }
}
