using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace LGEPyeongTaek._3_Dialog
{
    public partial class SettingDialog : Form
    {
        public SettingDialog()
        {
            InitializeComponent();

            NumRecipeChangeTimeout.Controls[0].Visible = false;
            NumS6F14Timeout.Controls[0].Visible = false;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            TxtIpAddress.Text = SV.Get.IP;
            TxtPort.Text = SV.Get.Port.ToString();
            TxtLine.Text = SV.Get.Line;
            TxtLane.Text = SV.Get.Lane;
            if (CmbWorkplace.Items.Contains(SV.Get.WorkPlace)) {
                CmbWorkplace.SelectedItem = SV.Get.WorkPlace;
            } else {
                CmbWorkplace.SelectedIndex = 0;
            }
            ChkUseJobChange.Checked = SV.Get.UseJobChange;
            NumRecipeChangeTimeout.Value = SV.Get.S6F12_S6F13Timeout;
            NumS6F14Timeout.Value = SV.Get.S6F13_S6F14Timeout;
            NumCommunicationCheckIntervalSeconds.Value = SV.Get.CommunicationCheckIntervalSeconds;
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Would you like to save this settings?", "TSM", MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
                return;

            SV.Get.IP = TxtIpAddress.Text;
            SV.Get.Port = TxtPort.Text.ToInt();
            SV.Get.Line = TxtLine.Text;
            SV.Get.Lane = TxtLane.Text;
            SV.Get.WorkPlace = CmbWorkplace.SelectedItem as string;
            SV.Get.UseJobChange = ChkUseJobChange.Checked;
            SV.Get.S6F12_S6F13Timeout = NumRecipeChangeTimeout.Value.ToInt();
            SV.Get.S6F13_S6F14Timeout = NumS6F14Timeout.Value.ToInt();
            SV.Get.CommunicationCheckIntervalSeconds = NumCommunicationCheckIntervalSeconds.Value;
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
