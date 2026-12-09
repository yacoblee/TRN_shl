using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace SKH_ICN_2F_N70E103M
{
    public partial class SettingsDialog : Form
    {
        public SettingsDialog()
        {
            Debugs.Get.SKHICN2.Info();

            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            Debugs.Get.SKHICN2.Info();

            Text = TsmLangs.Settings;

            btnOK.Text = TsmLangs.OK;
            btnCancel.Text = TsmLangs.Cancel;

            numDeviceId.Int = CFG.Get.DeviceID;
            txtIP.IPAddress = CFG.Get.IP;
            numPort.Int = CFG.Get.Port;

            cmbCommType.SelectedIndex = CFG.Get.PassiveMode ? 1 : 0;
            txtModelName.Text = CFG.Get.ModelName;
            txtSoftRev.Text = CFG.Get.SoftRev;
            numT3.Int = CFG.Get.T3;
            numT5.Int = CFG.Get.T5;
            numT6.Int = CFG.Get.T6;
            numT7.Int = CFG.Get.T7;
            numT8.Int = CFG.Get.T8;
            numRetryCount.Int = CFG.Get.RetryCount;
            numLinkTestInterval.Int = CFG.Get.LinkTestInterval;
            cmbTimeFormat.SelectedIndex = CFG.Get.TimeFormat;

            ctrEdgePcIp.IPAddress = CFG.Get.EdgePcAddress.IP;
            numEdgePcPort.Int = CFG.Get.EdgePcAddress.Port;
            txtEqpIdValue.Text = CFG.Get.EqpId;
            numTimeoutCount.Int = CFG.Get.TimeoutCountOfRequest05;

            // 260526 jdh
            chkPassWhenOffline.Checked = CFG.Get.PassWhenOffline;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            var res = MsgBox2.ShowDialog(this, "Apply", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (res == TsmLangs.No)
                return;

            CFG.Get.DeviceID = numDeviceId.Int;
            CFG.Get.IP = txtIP.IPAddress;
            CFG.Get.Port = numPort.Int;

            CFG.Get.PassiveMode = cmbCommType.SelectedIndex == 0 ? false : true;
            CFG.Get.ModelName = txtModelName.Text;
            CFG.Get.SoftRev = txtSoftRev.Text;
            CFG.Get.T3 = numT3.Int;
            CFG.Get.T5 = numT5.Int;
            CFG.Get.T6 = numT6.Int;
            CFG.Get.T7 = numT7.Int;
            CFG.Get.T8 = numT8.Int;
            CFG.Get.RetryCount = numRetryCount.Int;
            CFG.Get.LinkTestInterval = numLinkTestInterval.Int;
            CFG.Get.TimeFormat = cmbTimeFormat.SelectedIndex;

            CFG.Get.EdgePcAddress.IP = ctrEdgePcIp.IPAddress;
            CFG.Get.EdgePcAddress.Port = numEdgePcPort.Int;
            CFG.Get.EqpId = txtEqpIdValue.Text;
            CFG.Get.TimeoutCountOfRequest05 = numTimeoutCount.Int;

            // 260526 jdh
            CFG.Get.PassWhenOffline = chkPassWhenOffline.Checked;

            CFG.Set();

            Debugs.Get.SKHICN2.Info(new { cfg = CFG.Get.ToJson() });

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Debugs.Get.SKHICN2.Info();

            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
