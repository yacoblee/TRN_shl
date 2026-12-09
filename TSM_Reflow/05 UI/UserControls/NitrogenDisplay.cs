using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using TsmReference;

namespace TSM_Reflow.SubPanel
{
    public partial class NitrogenMonitor : UserControl
    {
        #region Events
        public event TEvent<int> ChangedAirPV;
        protected virtual void OnChangedAirPV( int val )
        {
            if( ChangedAirPV == null )
                return;

            ChangedAirPV( this, val );
        }

        public event TEvent<int> ChangedAirSV;
        protected virtual void OnChangedAirSV( int val )
        {
            if( ChangedAirSV == null )
                return;

            ChangedAirSV( this, val );
        }

        public event EventHandler ModeChanged = null;
        protected virtual void OnModeChanged()
        {
            if( ModeChanged == null )
                return;
            ModeChanged( this, null );
        }

        public event Action ValueChanged;
        protected void OnValueChanged()
        {
            if( ValueChanged == null )
                return;

            ValueChanged();
        }

        //public event TEvent<string> AirModeChanged;
        //public event TEvent<string> AirUnitChanged;
        //public event TEvent<float> AirPVChanged;
        //public event TEvent<float> AirSVChanged;
        #endregion

        #region Variables
        private const int OFFSET = 1;

        public Label labelN2;
        private Label textAirCurrent;
        private Label textAirSetting;

        private bool N2Mode;

        private Main main;

        private String unitString = "";

        private bool isRun;
        #endregion

        public NitrogenMonitor( Main main, bool isN2Mode, bool isPPM )
        {
            InitializeComponent();
            this.main = main;
            this.N2Mode = isN2Mode;
            SetUnit( isPPM );
            SetN2();
        }

        protected override void OnVisibleChanged( EventArgs e )
        {
            base.OnVisibleChanged( e );
            OnModeChanged();
            //AirModeChanged?.Invoke( this, N2Mode ? "N2" : "O2" );
        }

        public void SetLabelText( string sec, string pv, string sv )
        {
            labelOvenPanelSec.Text = sec;
            labelOvenPanelPv.Text = pv;
            labelOvenPanelSv.Text = sv;
        }

        public void SetUnit( bool isPPM )
        {
            if( N2Mode )
            {
                panel1.BackgroundImage = isPPM ? global::TSM_Reflow.Properties.Resources.o2PPM :
                        global::TSM_Reflow.Properties.Resources.o2PER;
                unitString = isPPM ? "PPM" : "%";
            }
            else
            {
                panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.n2AIR;
                unitString = "";
            }
        }

        public string GetUnitString()
        {
            return unitString;
        }

        public void SetRun( bool b )
        {
            if( N2Mode )
            {
                isRun = b;
                labelN2.BackColor = b ? ConveyorMonitor.RUN_BCOLOR : ConveyorMonitor.STOP_BCOLOR;
                labelN2.ForeColor = b ? ConveyorMonitor.RUN_FCOLOR : ConveyorMonitor.STOP_FCOLOR;
            }
        }

        public int GetDefaultWidth()
        {
            if( N2Mode )
            {
                return labelOvenPanelSec.Width + panel1.Width;
            }
            return panel1.Width;
        }

        public int GetValueCount()
        {
            return N2Mode && labelN2 != null ? 1 : 0;
        }

        public void SetValue( string v )
        {
            string oldVal = textAirCurrent.Text;

            textAirCurrent.Text = v + " " + unitString;

            if( oldVal == textAirCurrent.Text )
                return;

            OnValueChanged();
            OnChangedAirPV( v.ToInt() );
            //AirPVChanged?.Invoke( this, v.ToInt() );
        }

        public void SetSettingValue( string v )
        {
            string oldVal = textAirSetting.Text;

            textAirSetting.Text = v + " " + unitString;

            if ( oldVal == textAirSetting.Text )
                return;

            OnValueChanged();
            OnChangedAirSV( v.ToInt() );
            //AirSVChanged?.Invoke( this, v.ToInt() );
        }

        private void SetN2()
        {
            panel2.Location = new Point( labelOvenPanelSec.Location.X + labelOvenPanelSec.Width, labelOvenPanelSec.Location.Y );
            panel3.Location = new Point( labelOvenPanelPv.Location.X + labelOvenPanelPv.Width, labelOvenPanelPv.Location.Y );
            panel4.Location = new Point( labelOvenPanelSv.Location.X + labelOvenPanelSv.Width, labelOvenPanelSv.Location.Y );

            //PREF2.Get
            //labelN2 = ConveyorMonitor.GetLabel( "N2 MODE", 0, panel1.Width, panel2.Height );
            labelN2 = ConveyorMonitor.GetLabel( PREF2.Get.N2ModeName, 0, panel1.Width, panel2.Height );
            textAirCurrent = ConveyorMonitor.GetVLabel( 0, panel1.Width, panel2.Height );
            textAirSetting = ConveyorMonitor.GetVLabel( 0, panel1.Width, panel2.Height );

            panel2.Controls.Add( labelN2 );
            panel3.Controls.Add( textAirCurrent );
            panel4.Controls.Add( textAirSetting );

            labelOvenPanelSec.Visible = N2Mode;
            labelOvenPanelPv.Visible = N2Mode;
            labelOvenPanelSv.Visible = N2Mode;
            panel2.Visible = N2Mode;
            panel3.Visible = N2Mode;
            panel4.Visible = N2Mode;
        }

        public void panel2_Resize( int w1 )
        {
            if( N2Mode )
            {

                int ww = w1;
                int s = ww - panel1.Width - labelOvenPanelSec.Width;
                panel2.Width = s + 10;
                panel3.Width = s + 10;
                panel4.Width = s + 10;

                panel2.Location = new Point( labelOvenPanelSec.Location.X + labelOvenPanelSec.Width, labelOvenPanelSec.Location.Y );
                panel3.Location = new Point( labelOvenPanelPv.Location.X + labelOvenPanelPv.Width, labelOvenPanelPv.Location.Y );
                panel4.Location = new Point( labelOvenPanelSv.Location.X + labelOvenPanelSv.Width, labelOvenPanelSv.Location.Y );
                ww = panel4.Location.X + panel4.Width;

                int panelWidth = panel2.Width;

                labelN2.Size = new Size( panelWidth, panel2.Height );
                textAirCurrent.Size = new Size( panelWidth, panel2.Height );
                textAirSetting.Size = new Size( panelWidth, panel2.Height );

                this.Width = ww + 5;
            }
            else
            {
                this.Width = w1 - 30;
            }
        }

        public bool IsN2Mode()
        {
            return N2Mode;
        }

        public bool ChangeN2Mode( bool isN2, bool isPPM )
        {
            if( isN2 != N2Mode )
            {
                N2Mode = isN2;

                labelOvenPanelSec.Visible = N2Mode;
                labelOvenPanelPv.Visible = N2Mode;
                labelOvenPanelSv.Visible = N2Mode;
                panel2.Visible = N2Mode;
                panel3.Visible = N2Mode;
                panel4.Visible = N2Mode;

                SetUnit( isPPM );
                //AirUnitChanged?.Invoke( this, isPPM ? "PPM" : "PERCENT" );

                OnModeChanged();
                //AirModeChanged?.Invoke( this, N2Mode ? "N2" : "O2" );

                return true;
            }
            OnModeChanged();
            //AirModeChanged?.Invoke( this, N2Mode ? "N2" : "O2" );

            return false;
        }

        public void SetOutOfRange( bool outOfRange )
        {
            if( labelN2 == null )
                return;
            if( !isRun )
                return;

            if( outOfRange )
            {
                labelN2.BackColor = ConveyorMonitor.ERR_BackColor;
                labelN2.ForeColor = ConveyorMonitor.ERR_ForeColor;
            }
            else
            {
                labelN2.BackColor = ConveyorMonitor.RUN_BCOLOR;
                labelN2.ForeColor = ConveyorMonitor.RUN_FCOLOR;
            }
        }
    }
}
