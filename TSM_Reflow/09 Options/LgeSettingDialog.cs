using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.opt.LGE
{
    public partial class LgeSettingDialog : Form
    {
        public LgeSettingDialog(Config cfg) {
            InitializeComponent();

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.ControlBox = false;

            uiIpTbx.Mode = TSM_Reflow.Controls.TInputTextbox.MODE.IP;
            uiPortTbx.Mode = TSM_Reflow.Controls.TInputTextbox.MODE.OnlyNumber;

            uiIpTbx.Value = cfg.SvrIp;
            uiPortTbx.Value = cfg.SvrPort.ToString();
            uiPcNameTbx.Value = cfg.PcName;
            uiEqpType.Value = cfg.EqType;
            uiEqpName.Value = cfg.EqId;
            uiLine.Value = cfg.Line.ToString();
        }

        private void uiApplyBtn_Click(object sender, EventArgs e) {
            OnApply( 
                uiIpTbx.Value, 
                Convert.ToInt32( uiPortTbx.Value ), 
                uiPcNameTbx.Value,
                uiEqpType.Value,
                uiEqpName.Value,
                Convert.ToInt32(uiLine.Value));
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        public event TEvent Apply;
        protected void OnApply(params object[] args) {
            if (Apply == null)
                return;
            Apply( this, args[0], args[1], args[2], args[3], args[4], args[5] );
            
        }
    }

    
}
