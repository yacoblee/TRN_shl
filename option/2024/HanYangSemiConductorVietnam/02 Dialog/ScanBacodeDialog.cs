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
    public partial class ScanBacodeDialog : Form
    {
        public string Barcode => TxtBarcode.Text;

        public ScanBacodeDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            TxtBarcode.Focus();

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

            Logs.Get.HanYangSC.Info($"Scan barcode : {TxtBarcode.Text}");

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
