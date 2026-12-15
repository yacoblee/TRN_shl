using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;

namespace NamkangControls
{
    public partial class NNumberUpDown : NumericUpDown
    {
        public NNumberUpDown()
        {
            InitializeComponent();
        }

        protected override void OnMouseWheel( MouseEventArgs e )
        {
            decimal v = this.Value;
            v = v + (e.Delta > 0 ? Increment : -Increment);
            if( this.Maximum <= v )
            {
                v = this.Maximum;
            }
            else if( this.Minimum >= v )
            {
                v = this.Minimum;
            }
            this.Value = v;
            //Don't call base.OnMouseWheel(e)     
        }
    }
}
