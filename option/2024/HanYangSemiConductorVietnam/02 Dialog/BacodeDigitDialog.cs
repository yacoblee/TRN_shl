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

namespace HanYangSemiConductorVietnam._02_Dialog
{
    public partial class BacodeDigitDialog : Form
    {
        // 261002 jdh

        public BacodeDigitDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            ChkUseBarcodePrefixComparison.Text = Langs.UseBarcodePrefixComparison;

            ChkUseBarcodePrefixComparison.Checked = HanYangConfig.Get.UseDigit;
            NumBarcodeDigit.Value = HanYangConfig.Get.Digit;

            CenterToParent();

            base.OnShown(e);
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "TSM", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                return;
            }

            HanYangConfig.Get.UseDigit = ChkUseBarcodePrefixComparison.Checked;
            HanYangConfig.Get.Digit = (int)NumBarcodeDigit.Value;
            HanYangConfig.Set();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
