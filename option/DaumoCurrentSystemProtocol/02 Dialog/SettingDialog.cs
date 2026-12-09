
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

namespace DaumoEcMonitorHeaters
{
    public partial class SettingDialog : Form
    {
        public SettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            txtIP.Text = CFG.Get.IP;
            numPort.Value = CFG.Get.Port;
            numRequestCycle.Value = CFG.Get.RequestCycle;
            numDataCount.Value = CFG.Get.DataCount;
            chkShowUI.Checked = CFG.Get.ShowUI;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            var res = new MsgBox2("TSM", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (res.ShowDialog2(this) == TsmLangs.No)
            {
                return;
            }

            CFG.Get.IP = txtIP.Text;
            CFG.Get.Port = (int)numPort.Value;
            CFG.Get.RequestCycle = (int)numRequestCycle.Value;
            CFG.Get.DataCount = (int)numDataCount.Value;
            CFG.Get.ShowUI = chkShowUI.Checked;
            CFG.Set();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
