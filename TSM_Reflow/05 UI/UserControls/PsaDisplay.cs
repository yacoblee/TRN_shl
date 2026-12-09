using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow;
using TsmReference;

namespace TSM_Reflow.SubPanel
{
    public partial class PsaValveDisplay : UserControl
    {
        private int valveStatus = -1;

        public PsaValveDisplay()
        {
            InitializeComponent();
        }

        public void SetPSATankSwingTime( int v )
        {
            labelPSASwingTime.Text = v.ToString();
        }

        public void SetValve( int v )
        {
            if( valveStatus != v )
            {
                Valve1.FillColor = REF.IsOn( v, REF.B12 ) ? Color.Red : Color.DarkSlateGray;
                label1.ForeColor = REF.IsOn( v, REF.B12 ) ? Color.Red : Color.Black;
                Valve3.FillColor = REF.IsOn( v, REF.B14 ) ? Color.Red : Color.DarkSlateGray;
                label3.ForeColor = REF.IsOn( v, REF.B14 ) ? Color.Red : Color.Black;
                Valve5.FillColor = REF.IsOn( v, REF.B08 ) ? Color.Red : Color.DarkSlateGray;
                label5.ForeColor = REF.IsOn( v, REF.B08 ) ? Color.Red : Color.Black;
                Valve6.FillColor = REF.IsOn( v, REF.B09 ) ? Color.Red : Color.DarkSlateGray;
                label6.ForeColor = REF.IsOn( v, REF.B09 ) ? Color.Red : Color.Black;
                Valve7.FillColor = REF.IsOn( v, REF.B10 ) ? Color.Red : Color.DarkSlateGray;
                label7.ForeColor = REF.IsOn( v, REF.B10 ) ? Color.Red : Color.Black;
                Valve9.FillColor = REF.IsOn( v, REF.B02 ) ? Color.Red : Color.DarkSlateGray;
                label9.ForeColor = REF.IsOn( v, REF.B02 ) ? Color.Red : Color.Black;
                Valve11.FillColor = REF.IsOn( v, REF.B04 ) ? Color.Red : Color.DarkSlateGray;
                label11.ForeColor = REF.IsOn( v, REF.B04 ) ? Color.Red : Color.Black;
                Valve13.FillColor = REF.IsOn( v, REF.B06 ) ? Color.Red : Color.DarkSlateGray;
                label13.ForeColor = REF.IsOn( v, REF.B06 ) ? Color.Red : Color.Black;

                valveStatus = v;
            }
        }
    }
}
