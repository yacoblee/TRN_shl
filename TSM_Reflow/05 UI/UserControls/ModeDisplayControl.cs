using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow;

namespace TSM_Reflow.SubPanel
{
    public partial class ModeDisplayControl : UserControl
    {
        //private Image images = global::TSM_Reflow.Properties.Resources.conyeor;

        public ModeDisplayControl()
        {
            SetStyle( ControlStyles.AllPaintingInWmPaint, true );
            SetStyle( ControlStyles.UserPaint, true );
            SetStyle( ControlStyles.OptimizedDoubleBuffer, true );
            this.UpdateStyles();

            InitializeComponent();

            LblFmsTmpMnts_Initial();
        }

        public void SetTimeText( string s )
        {
            lblTime.Text = s;
        }

        public void SetImage( Image image )
        {
            SetImage( image, null );
        }

        public void SetImage( Image image, string text )
        {
            this.panel1.BackgroundImage = image;
            lblRunState.Text = text ?? "";
        }

        public void SetTimeBackColor( Color c )
        {
            lblTime.BackColor = c;
        }

        public void SetTimeForeColor( Color c )
        {
            lblTime.ForeColor = c;
        }
    }
}
