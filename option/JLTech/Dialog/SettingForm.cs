using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using Microsoft.WindowsAPICodePack.Dialogs;

using TsmReference;

namespace JLTech.Dialog
{
    public partial class SettingForm : Form
    {
        public bool IsSettingChanged { get; set; } = false;

        public SettingForm()
        {
            InitializeComponent();

            SetData();
        }

        private void SetData()
        {
            chkScannerEnabled.Checked = DAT.Get.ScannerEnabled;
            txtScannerIP.Text = DAT.Get.ScannerIP;
            numScannerPort.Value = DAT.Get.ScannerPort;
            numScanIntervalSec.Value = DAT.Get.ScannerScanInterval;
            txtLogDirPath.Text = DAT.Get.LogDirPath;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Would you like to apply this settings?", "TSM", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No)
            {
                return;
            }

            if (DAT.Get.ScannerEnabled != chkScannerEnabled.Checked
               || DAT.Get.ScannerIP != txtScannerIP.Text
               || DAT.Get.ScannerPort != (ushort)numScannerPort.Value
               || DAT.Get.ScannerScanInterval != (ushort)numScanIntervalSec.Value
               || DAT.Get.LogDirPath != txtLogDirPath.Text)
            {
                IsSettingChanged = true;
            }

            DAT.Get.ScannerEnabled = chkScannerEnabled.Checked;
            DAT.Get.ScannerIP = txtScannerIP.Text;
            DAT.Get.ScannerPort = (ushort)numScannerPort.Value;
            DAT.Get.ScannerScanInterval = (ushort)numScanIntervalSec.Value;
            DAT.Get.LogDirPath = txtLogDirPath.Text;
            DAT.Set();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnFileSearch_Click(object sender, EventArgs e)
        {
            var dlg = new CommonOpenFileDialog();
            dlg.IsFolderPicker = true;
            if (dlg.ShowDialog() == CommonFileDialogResult.Ok)
            {
                txtLogDirPath.Text = dlg.FileName;

            }
        }
    }
}
