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

namespace Bomare
{
    public partial class SettingsDialog : Form
    {
        public SettingsDialog()
        {
            Console.WriteLine("SettingsDialog");
            InitializeComponent();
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
    }
}
