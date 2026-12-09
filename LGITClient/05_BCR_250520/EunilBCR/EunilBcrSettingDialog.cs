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
    public partial class EunilBcrSettingDialog : Form
    {
        public EunilBcrSettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            ChkBcrUsed.Checked  = EunilBCRCfg.Get.UseBCR;
            TxtIPAddress.Text   = EunilBCRCfg.Get.IPAddress;
            NumPortNo.Value     = EunilBCRCfg.Get.PortNo;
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

            EunilBCRCfg.Get.UseBCR      = ChkBcrUsed.Checked;
            EunilBCRCfg.Get.IPAddress   = TxtIPAddress.Text;
            EunilBCRCfg.Get.PortNo      = (int)NumPortNo.Value;

            EunilBCRCfg.Set();

            Debugs.Get.LgitGmBCR.Info(new { EunilBcrCfg = EunilBCRCfg.Get.ToJson() });

            DialogResult = DialogResult.Yes;
            Close();
        }

        private void BtnShowLog_Click(object sender, EventArgs e)
        {
            Debugs.Get.LgitGmBCR.ShowLog();
        }
    }
}
