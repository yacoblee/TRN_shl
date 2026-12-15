using LgitClient.BCR_250520;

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

namespace LgitClient
{
    public partial class ComsBcrSettingDialog : Form
    {
        public ComsBcrSettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            ChkBCRUsed.Checked = CoMSBCRCfg.Get.UseBCR;
            TxtIPAddress.Text = CoMSBCRCfg.Get.IPAddress;
            NumPortNo.Value = CoMSBCRCfg.Get.PortNo;
            NumNetNo.Value = CoMSBCRCfg.Get.NetworkNo;
            NumPlcNo.Value = CoMSBCRCfg.Get.PlcNo;
            NumCpuTime.Value = CoMSBCRCfg.Get.CpuTime;
        }

        private void BtnAccept_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Confirm", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No, TsmLangs.Cancel);

            if (result == TsmLangs.No)
            {
                DialogResult = DialogResult.No;
                Close();
            }
            else if (result == TsmLangs.Cancel)
            {
                return;
            }

            CoMSBCRCfg.Get.UseBCR = ChkBCRUsed.Checked;
            CoMSBCRCfg.Get.IPAddress = TxtIPAddress.Text;
            CoMSBCRCfg.Get.PortNo = (int)NumPortNo.Value;
            CoMSBCRCfg.Get.NetworkNo = (int)NumNetNo.Value;
            CoMSBCRCfg.Get.PlcNo = (int)NumPlcNo.Value;
            CoMSBCRCfg.Get.CpuTime = (int)NumCpuTime.Value;

            CoMSBCRCfg.Set();

            Debugs.Get.LgitGmBCR.Info(new { ComsBcrCfg = CoMSBCRCfg.Get.ToJson() });

            DialogResult = DialogResult.Yes;
            Close();
        }

        private void BtnShowLog_Click(object sender, EventArgs e)
        {
            Debugs.Get.LgitGmBCR.ShowLog();
        }
    }
}
