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
    public partial class IdCheckDialog : Form
    {
        private readonly Dictionary<string, string> _UserData;

        public IdCheckDialog(Dictionary<string, string> userData)
        {
            InitializeComponent();

            _UserData = userData;
        }

        protected override void OnShown(EventArgs e)
        {
            TxtID.Focus();

            base.OnShown(e);
        }

        private void BtnAccept_Click(object sender, EventArgs e)
        {
            if (TxtID.Text.IsNullOrEmpty())
            {
                MsgBox2.ShowDialog(this, "Error", TsmLangs.Error01, TsmLangs.OK);
                return;
            }
            if (TxtPW.Text.IsNullOrEmpty())
            {
                MsgBox2.ShowDialog(this, "Error", TsmLangs.Error02, TsmLangs.OK);
                return;
            }
            if (!_UserData.ContainsKey(TxtID.Text))
            {
                MsgBox2.ShowDialog(this, "Error", TsmLangs.Error03, TsmLangs.OK);
                return;
            }
            if (_UserData[TxtID.Text] != TxtPW.Text)
            {
                MsgBox2.ShowDialog(this, "Error", TsmLangs.Error04, TsmLangs.OK);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
