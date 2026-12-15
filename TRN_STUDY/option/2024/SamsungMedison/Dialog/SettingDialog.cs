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

namespace SamsungMedison
{
    public partial class SettingDialog : Form
    {
        public SettingDialog()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            chkEnabled.Checked = CFG.Get.Enabled;
            txtTotalCvw.Decimal = CFG.Get.TotalCvWidth;
            txtMinGapBetween1And2Lane.Decimal = CFG.Get.MinGapBetween1LaneAnd2Lane;
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            if (txtTotalCvw.IsRangeOut)
            {
                txtTotalCvw.Focus();
                return;
            }
            if (txtMinGapBetween1And2Lane.IsRangeOut)
            {
                txtMinGapBetween1And2Lane.Focus();
                return;
            }

            var res = MsgBox2.ShowDialog(this, "TSM", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (res == TsmLangs.No)
            {
                return;
            }

            CFG.Get.Enabled = chkEnabled.Checked;
            CFG.Get.TotalCvWidth = txtTotalCvw.Decimal;
            CFG.Get.MinGapBetween1LaneAnd2Lane = txtMinGapBetween1And2Lane.Decimal;
            CFG.Set();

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
