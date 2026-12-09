using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace Ajinextek._3_Dialog
{
    public partial class SettingDialog : Form
    {
        public bool SettingsChanged { get; set; }

        public SettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            txtIP.Text = SV.Get.IP;
            txtPort.Text = SV.Get.Port;
            txtServiceName.Text = SV.Get.ServiceName;
            txtUserID.Text = SV.Get.UserID;
            txtUserPW.Text = SV.Get.UserPW;
            txtEqCode.Text = SV.Get.EqCode;
            numInsertInterval.Value = SV.Get.InsertInterval;
            txtScannerIP.Text = SV.Get.ScannerIP;
            txtScannerPort.Text = SV.Get.ScannerPort;
            numScanInterval.Value = SV.Get.ScanInterval;
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            var dlg = MessageBox.Show("Would you like to save this settings?", "TSM", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.No)
                return;

            SettingsChanged |= SV.Get.IP != txtIP.Text;
            SettingsChanged |= SV.Get.Port != txtPort.Text;
            SettingsChanged |= SV.Get.ServiceName != txtServiceName.Text;
            SettingsChanged |= SV.Get.UserID != txtUserID.Text;
            SettingsChanged |= SV.Get.UserPW != txtUserPW.Text;
            SettingsChanged |= SV.Get.EqCode != txtEqCode.Text;
            SettingsChanged |= SV.Get.InsertInterval != (int)numInsertInterval.Value;
            SettingsChanged |= SV.Get.ScannerIP != txtScannerIP.Text;
            SettingsChanged |= SV.Get.ScannerPort != txtScannerPort.Text;
            SettingsChanged |= SV.Get.ScanInterval != (int)numScanInterval.Value;

            SV.Get.IP = txtIP.Text;
            SV.Get.Port = txtPort.Text;
            SV.Get.ServiceName = txtServiceName.Text;
            SV.Get.UserID = txtUserID.Text;
            SV.Get.UserPW = txtUserPW.Text;
            SV.Get.EqCode = txtEqCode.Text;
            SV.Get.InsertInterval = (int)numInsertInterval.Value;
            SV.Get.ScannerIP = txtScannerIP.Text;
            SV.Get.ScannerPort = txtScannerPort.Text;
            SV.Get.ScanInterval = (int)numScanInterval.Value;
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
