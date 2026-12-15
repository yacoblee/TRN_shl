using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CustomControls
{
    public partial class Ui2Button : UserControl
    {
        [Browsable( true )]
        public event EventHandler Button1Clicked;
        [Browsable( true )]
        public event EventHandler Button2Clicked;
        [Browsable( true )]
        public Color Button1ForeColor
        {
            get { return button1.ForeColor; }
            set { button1.ForeColor = value; }
        }
        [Browsable( true )]
        public Color Button2ForeColor
        {
            get { return button2.ForeColor; }
            set { button2.ForeColor = value; }
        }
        [Browsable( true )]
        public Color Button1BackColor
        {
            get { return button1.BackColor; }
            set { button1.BackColor = value; }
        }
        [Browsable( true )]
        public Color Button2BackColor
        {
            get { return button2.BackColor; }
            set { button2.BackColor = value; }
        }

        public Ui2Button()
        {
            InitializeComponent();
        }

        private void button1_Click( object sender, EventArgs e )
        {
            Button1Clicked?.Invoke( this, null );
        }

        private void button2_Click( object sender, EventArgs e )
        {
            Button2Clicked?.Invoke( this, null );
        }
    }
}
