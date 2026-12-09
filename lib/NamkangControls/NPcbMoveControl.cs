using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace NamkangControls
{
    public partial class NPcbMoveControl : UserControl
    {
        /// <summary>
        /// y size of the pcb icons.
        /// </summary>
        private static int OFFSET_Y = 13;
        /// <summary>
        /// x size of the pcb icons.
        /// </summary>
        private static int OFFSET_X = 20;

        private DateTime m_StartDateTime = DateTime.Now;
        private List<Label> labels;
        /// <summary>
        /// pcb icons들의 현재 위치.
        /// </summary>
        private List<float> distances;
        private List<int> laneNumbers;
        private bool isLeftRight;
        private Image image;
        private int ConveyorSpeed = 0;//mm/min
        private int ConveyorLength = 0; //mm
        private int offsetLength = 0;//mm

        public bool IsReversed
        {
            get => !isLeftRight;
            set
            {
                if( isLeftRight != !value )
                {
                    isLeftRight = !value;

                    for( int i = 0; i < labels?.Count; i++ )
                    {
                        distances[i] = Width - distances[i];
                    }
                }
            }
        }

        public delegate void PcbOutHandler( string hostid, int laneNumber );
        public event PcbOutHandler PcbOutByLaneNumber;
        protected void OnPcbOut( string hostid, int laneNumber )
        {
            if( PcbOutByLaneNumber != null )
                PcbOutByLaneNumber( hostid, laneNumber );
        }


        public NPcbMoveControl( bool isLeftRight, Image image )
        {
            InitializeComponent();
            this.image = image;
            this.isLeftRight = isLeftRight;
            this.Disposed += new EventHandler( NPcbMoveControl_Disposed );
        }
        public NPcbMoveControl( bool isLeftRight, Image image, bool isOther )
        {
            InitializeComponent();
            if( isOther )
            {
                OFFSET_Y = 5;
                OFFSET_X = 10;
                this.Size = new Size( 148, 6 );
            }
            this.image = image;
            this.isLeftRight = isLeftRight;
            this.Disposed += new EventHandler( NPcbMoveControl_Disposed );
        }


        void NPcbMoveControl_Disposed( object sender, EventArgs e )
        {
            ClearPcb();
        }


        public int SetConveyorLength
        {
            get
            {
                return ConveyorLength;
            }
            set
            {
                ConveyorLength = value;
            }
        }
        public int SetConveyorSpeed
        {
            get
            {
                return ConveyorSpeed;
            }
            set
            {
                ConveyorSpeed = value;
            }
        }
        public int SetOffsetLength
        {
            get
            {
                return offsetLength;
            }
            set
            {
                offsetLength = value;
            }
        }
        public void SetWidth( int w )
        {
            int oldw = this.Width;
            this.Width = w;
            int neww = this.Width;

            if( labels != null )
            {
                for( int i = labels.Count - 1; i >= 0; i-- )
                {
                    distances[i] = ( distances[i] * neww ) / ( (float)oldw );
                }
            }
        }


        public bool ExistPcbInReflow()
        {
            return labels != null && labels.Count > 0;
        }
        public int GetPcbCount()
        {
            return labels != null ? labels.Count : 0;
        }
        private Label GetPcbLabel()
        {
            Label ret = new Label();
            ret.Image = this.image;
            ret.Location = new System.Drawing.Point( ( isLeftRight ? -OFFSET_X : this.Width + OFFSET_X ), 0 );
            ret.Margin = new System.Windows.Forms.Padding( 0 );
            ret.Size = new System.Drawing.Size( OFFSET_X, OFFSET_Y );
            return ret;
        }


        public void ClearPcb()
        {
            timer1.Enabled = false;
            if( labels != null )
            {
                for( int i = labels.Count - 1; i >= 0; i-- )
                {
                    labels[i].Dispose();
                }
                labels.Clear();
                labels = null;
            }
            if( distances != null )
            {
                distances.Clear();
                distances = null;
            }
        }
        public void RemovePcb()
        {
            /*
            if (labels != null) {
              if (labels.Count > 0) {
                this.Controls.Remove(labels[0]);
                labels[0].Dispose();
                labels.RemoveAt(0);
                distances.RemoveAt(0);
              }
            }*/
        }


        public Label AddPcb()
        {
            return AddPcb( 0 );
        }
        public Label AddPcb( int lanenumber )
        {
            if( ConveyorSpeed > 0 )
            {
                if( offsetLength > 0 )
                {
                    System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                    int interval = offsetLength * 60 / ConveyorSpeed * 1000;
                    t.Interval = ( interval > 0 ) ? interval : 1;
                    t.Tick += delegate
                    {
                        t.Enabled = false;
                        PcbLabelAdd( lanenumber );
                    };
                    t.Enabled = true;
                }
                else
                {
                    return PcbLabelAdd( lanenumber );
                }
            }
            return null;
        }
        private Label PcbLabelAdd( int lanenumber )
        {
            if( !timer1.Enabled )
            {
                Start();
            }
            if( labels == null )
            {
                labels = new List<Label>();
                distances = new List<float>();
                laneNumbers = new List<int>();
            }
            Label l = GetPcbLabel();
            labels.Add( l );
            distances.Add( isLeftRight ? -OFFSET_X : this.Width + OFFSET_X );
            laneNumbers.Add( lanenumber );
            this.Controls.Add( l );
            return l;
        }

        public void Start()
        {
            m_StartDateTime = DateTime.Now;
            timer1.Enabled = true;
        }
        private void timer1_Tick( object sender, EventArgs e )
        {
            if( ConveyorSpeed > 0 && ConveyorLength > 0 )
            {
                DateTime now = DateTime.Now;
                float passedMSec = (float)now.Subtract(m_StartDateTime).TotalMilliseconds / 100f;//시작 이후 진행된 시간의 크기
                try
                {
                    for( int i = labels.Count - 1; i >= 0; i-- )
                    {
                        labels[i].Location = new Point( (int)distances[i], 0 );
                        if( isLeftRight )
                        {
                            distances[i] += passedMSec * ( ( ConveyorSpeed / 600f ) ) * ( (float)this.Width / (float)ConveyorLength );

                            if( (int)distances[i] > this.Width )
                            {
                                string hostid = labels[i].Text;
                                int laneNumber = 0;
                                try
                                {
                                    laneNumber = laneNumbers[i];
                                    Label l = labels[i];
                                    this.Controls.Remove( l );
                                    labels.RemoveAt( i );
                                    distances.RemoveAt( i );
                                    laneNumbers.RemoveAt( i );
                                    l.Dispose();
                                    l = null;
                                }
                                catch
                                {
                                }

                                OnPcbOut( hostid, laneNumber );
                            }
                        }
                        else
                        {
                            distances[i] -= passedMSec * ( ( ConveyorSpeed / 600f ) ) * ( (float)this.Width / (float)ConveyorLength );

                            if( (int)distances[i] < -OFFSET_X )
                            {
                                var hostid = labels[i].Text;
                                var laneNumber = 0;
                                try
                                {
                                    Label l = labels[i];
                                    laneNumber = laneNumbers[i];
                                    this.Controls.Remove( l );
                                    labels.RemoveAt( i );
                                    distances.RemoveAt( i );
                                    laneNumbers.RemoveAt( i );
                                    l.Dispose();
                                    l = null;
                                }
                                catch
                                {
                                }

                                OnPcbOut( hostid, laneNumber );
                            }
                        }
                    }
                }
                catch( Exception e1 )
                {
                    Console.WriteLine( e1.ToString() );
                }
                m_StartDateTime = now;
            }
        }
    }
}
