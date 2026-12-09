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

namespace EcocabMexico
{
    public partial class SettingForm : Form
    {
        public SettingForm()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            chkAutoPcbControlEnabled.Checked = SV.Get.IsAutoPcbControlEnabled;
            chkAutoRecipeChangeEnabled.Checked = SV.Get.IsAutoRecipeChangeEnabled;
            txtScannerIP.Text = SV.Get.IP;
            txtScannerPort.Decimal = SV.Get.Port;
            txtScannerScanInterval.Decimal = SV.Get.ScanInterval;
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            var result = new MsgBox2("TSM", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (result.ShowDialog2(this) == TsmLangs.No)
            {
                return;
            }

            SV.Get.IsAutoPcbControlEnabled = chkAutoPcbControlEnabled.Checked;
            SV.Get.IsAutoRecipeChangeEnabled = chkAutoRecipeChangeEnabled.Checked;
            SV.Get.IP = txtScannerIP.Text;
            SV.Get.Port = txtScannerPort.Decimal;
            SV.Get.ScanInterval = txtScannerScanInterval.Decimal;
            SV.Set();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
