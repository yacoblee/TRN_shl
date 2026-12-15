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

namespace TsmStandard.HandScannerJobChange
{
    public partial class HandScannerSettingDialog : Form
    {
        public HandScannerSettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            cmbPortName.Items.Clear();
            cmbPortName.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames());
            cmbPortName.SelectedItem = HandScannerSV.Get.PortName;

            cmbBoudrate.SelectedItem = HandScannerSV.Get.Boudrate;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Would you like to apply this settings?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No)
                return;

            HandScannerSV.Get.PortName = cmbPortName.SelectedItem.ToString();
            HandScannerSV.Get.Boudrate = (int)cmbBoudrate.SelectedItem;
            HandScannerSV.Set();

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
