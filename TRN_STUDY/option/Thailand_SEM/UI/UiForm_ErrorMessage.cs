using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SEMThailand
{
    public partial class UiForm_ErrorMessage : Form
    {
        public UiForm_ErrorMessage( string message )
        {
            InitializeComponent();
            uiTxtErrMsgDisp.Text = message;
        }

        private void uiOkButton_Click( object sender, EventArgs e )
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
