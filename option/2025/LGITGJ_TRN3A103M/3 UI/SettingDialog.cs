using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LGITGJ_TRN3A103M._3_UI
{
    public partial class SettingDialog : Form
    {
        private readonly Font _defaultFont = new Font("나눔바른고딕", 12);

        public SettingDialog()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.None;
            ControlBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Font = _defaultFont;
            StartPosition = FormStartPosition.Manual;
            Text = "MES Settings";
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            UiScannerIP.Text = SV.Get.ScannerIP;
            UiScannerPort.Value = SV.Get.ScannerPort;

            UiMesIP.Text = SV.Get.MesIP;
            UiMesPort.Value = SV.Get.MesPort;
            UiMesConnectionTimeout.Value = SV.Get.MesConnectionTimeout;
            UiMesReplyTimeout.Value = SV.Get.MesReplyTimeout;

        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("", "Setting", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            SV.Get.ScannerIP = UiScannerIP.Text;
            SV.Get.ScannerPort = UiScannerPort.Value;

            SV.Get.MesIP = UiMesIP.Text;
            SV.Get.MesPort = UiMesPort.Value;
            SV.Get.MesConnectionTimeout = UiMesConnectionTimeout.Value;
            SV.Get.MesReplyTimeout = UiMesReplyTimeout.Value;

            SV.Set();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void UiBtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
