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

namespace DaumoEcMonitorMotors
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
            numMotorCount.Value = CFG.Get.CountMotor;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            var res = MsgBox2.ShowDialog(this, "TSM", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (res == TsmLangs.No)
            {
                return;
            }

            CFG.Get.IP = txtIP.Text;
            CFG.Get.Port = (int)numPort.Value;
            CFG.Get.RequestCycle = (int)numRequestCycle.Value;
            CFG.Get.CountMotor = (int)numMotorCount.Value;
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
