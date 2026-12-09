using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference
{
    public partial class PasswordDialog : Form
    {
        private string _password;

        public PasswordDialog(string password)
        {
            InitializeComponent();

            _password = password;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            txtValue.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtValue.Text != _password)
            {
                MsgBox2.ShowDialog(this, "PASSWORD", "Password is invalid.", "OK");

                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
