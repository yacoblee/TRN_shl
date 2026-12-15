using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace SKHynix
{
    public partial class UiForm_DummyQuantity : Form
    {
        public int SubQuantity { get; private set; }

        public UiForm_DummyQuantity()
        {
            InitializeComponent();
        }

        private void uiBtn_OK_Click( object sender, EventArgs e )
        {
            if( !string.IsNullOrEmpty( uiTxt_SubQuantity.Text ) )
            {
                SubQuantity = uiTxt_SubQuantity.Text.ToInt();
            }
            DialogResult = DialogResult.OK;
        }

        protected override bool ProcessCmdKey( ref Message msg, Keys keyData )
        {
            switch( keyData )
            {
                case Keys.Enter:
                    uiBtn_OK_Click( uiBtn_OK, null );
                    break;
            }

            return base.ProcessCmdKey( ref msg, keyData );
        }
    }
}
