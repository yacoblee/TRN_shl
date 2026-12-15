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

namespace STD_TSM
{
    public partial class SettingsDialog : Form
    {
        public SettingsDialog(bool isOneLane)
        {
            InitializeComponent();

            // 260224 jdh
            groupBox4.Visible = !isOneLane;
            // 261125 lkb 제품배출 허용시간 입력값 제한
            numProductExitTimeout.TextChanged += numProductExitTimeout_TextChanged;
        }

        // 261125 lkb 제품배출 허용시간
        public int ProductExitTimeout
        {
            get { return (int)numProductExitTimeout.Value; }
        }


        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            chkUseBarcodeScanner.Checked = SV.Get.UseBarcodeScanner;
            chkUseAutoPcbInputControl.Checked = SV.Get.UseAutoInputControl;
            chkUseAutoJobchange.Checked = SV.Get.UseAutoJobChange;
            chkUseSaveInputLog.Checked = SV.Get.UseSaveInputLog;

            txtBarcodeDigitNumber.Decimal = SV.Get.BarcodeDigitNumber;

            txtIP1.Text = SV.Get.IPs[0];
            txtIP2.Text = SV.Get.IPs[1];
            numPort1.Value = SV.Get.Ports[0];
            numPort2.Value = SV.Get.Ports[1];
            numScanInterval1.Value = SV.Get.ScanIntervals[0];
            numScanInterval2.Value = SV.Get.ScanIntervals[1];

            // 261125 lkb 제품배출 허용시간
            numProductExitTimeout.Value = SV.Get.ProductExitTimeout;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            var res = new MsgBox2("TSM Reflow", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (res.ShowDialog2(this) == TsmLangs.No)
            {
                return;
            }

            SV.Get.UseBarcodeScanner = chkUseBarcodeScanner.Checked;
            SV.Get.UseAutoInputControl = chkUseAutoPcbInputControl.Checked;
            SV.Get.UseAutoJobChange = chkUseAutoJobchange.Checked;
            SV.Get.UseSaveInputLog = chkUseSaveInputLog.Checked;
            SV.Get.BarcodeDigitNumber = txtBarcodeDigitNumber.Decimal;

            SV.Get.IPs[0] = txtIP1.Text;
            SV.Get.IPs[1] = txtIP2.Text;
            SV.Get.Ports[0] = (int)numPort1.Value;
            SV.Get.Ports[1] = (int)numPort2.Value;
            SV.Get.ScanIntervals[0] = (int)numScanInterval1.Value;
            SV.Get.ScanIntervals[1] = (int)numScanInterval2.Value;

            SV.Set();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // 261125 lkb 제품배출 허용시간 최대값 제한
        private void numProductExitTimeout_TextChanged(object sender, EventArgs e)
        {
            decimal value;

            if (!decimal.TryParse(numProductExitTimeout.Text, out value))
                return;

            if (value > numProductExitTimeout.Maximum)
            {
                numProductExitTimeout.Value = numProductExitTimeout.Maximum;
                numProductExitTimeout.Text = numProductExitTimeout.Maximum.ToString("0");

                MessageBox.Show(
                    "The maximum setting value is 6553 sec.",
                    "TSM Reflow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
