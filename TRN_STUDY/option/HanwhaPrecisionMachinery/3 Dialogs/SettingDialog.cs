using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace HanwhaPrecisionMachinery._3_Dialogs
{
    public partial class SettingDialog : Form
    {
        public bool IsSettingsChanged { get; set; }

        public SettingDialog()
        {
            InitializeComponent();
            cmbLane.Items.Add("Front");
            cmbLane.Items.Add("Rear");

            chkIsTwin.Checked = SV.Get.IsTwin;
            numPort.Value = SV.Get.Port;
            cmbLane.SelectedItem = SV.Get.Lane == LaneType.Front ? "Front" : "Rear";
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var dr = MessageBox.Show("Would you like to apply?", "TSM", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
                return;

            var port = (int)numPort.Value;
            var lane = cmbLane.SelectedItem.ToString() == "Front" ? LaneType.Front : LaneType.Rear;
            var twin = chkIsTwin.Checked;

            if (SV.Get.Port != port ||
                SV.Get.Lane != lane ||
                SV.Get.IsTwin != twin)
                IsSettingsChanged = true;

            SV.Get.Port = port;
            SV.Get.Lane = lane;
            SV.Get.IsTwin = twin;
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
