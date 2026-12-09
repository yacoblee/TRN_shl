using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.Controls
{
    public partial class TCheckBox : UserControl
    {
        [Browsable(true)]
        public string Title
        {
            get
            {
                return uiLblTitle.Text;
            }
            set
            {
                uiLblTitle.Text = value;
            }
        }

        [Browsable(true)]
        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get
            {
                return uiCbx.Checked;
            }
            set
            {
                uiCbx.Checked = value;
            }
        }

        public TCheckBox()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Dock = DockStyle.Fill;
            this.Margin = new Padding(0);
        }

        private void uiCbx_CheckedChanged( object sender, EventArgs e )
        {
            CheckedChanged?.Invoke( this, e );
        }
    }
}
