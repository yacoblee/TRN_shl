using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace DaewooElec
{
    public partial class SettingDialog : Form
    {
        public event TEvent DoRestart;

        public SettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            txtMesIP.Text = SV.Get().ServerIP;
            txtMesPort.Text = SV.Get().ServerPort.ToString();
            txtDirPath.Text = SV.Get().DirPath;
            txtEqid.Text = SV.Get().EQID;
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            SV.Get().ServerIP = txtMesIP.Text;
            SV.Get().ServerPort = txtMesPort.Text.ToInt();
            SV.Get().DirPath = txtDirPath.Text;
            SV.Get().EQID = txtEqid.Text;
            SV.Set();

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
