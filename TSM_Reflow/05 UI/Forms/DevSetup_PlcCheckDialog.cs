using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.Dialog
{
    public partial class uiDlg_DevSetup_PlcCheck : Form
    {
        public class ApplyEventArgs : EventArgs
        {
            public bool usePlcCheck = false;
            public bool useLogSaveWhenInputPCB = false;

            public ApplyEventArgs(bool plcCheck, bool useLogSaveWhenInputPcb)
            {
                this.usePlcCheck = plcCheck;
                this.useLogSaveWhenInputPCB = useLogSaveWhenInputPcb;
            }
        }

        public event EventHandler<ApplyEventArgs> Apply = null;

        public uiDlg_DevSetup_PlcCheck(bool plcCheck, bool saveLog)
        {
            InitializeComponent();

            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.TopMost = true;

            uiCbx_PlcCheck_Init(plcCheck);
            uiCbx_SaveLog_Init(saveLog);
        }

        public void ChangeLanguage() { }

        protected void OnApply()
        {
            if (Apply == null)
                return;
            Apply(this, new ApplyEventArgs(uiCbx_PlcCheck.Checked, uiCbx_SaveLog.Checked));
        }

        void uiBtn_Apply_Click(object sender, EventArgs e)
        {
            OnApply();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        void uiCbx_PlcCheck_Init(bool usePlcCheck)
        {
            uiCbx_PlcCheck.Dock = DockStyle.Fill;
            uiCbx_PlcCheck.Title = "PLC Check";
            uiCbx_PlcCheck.SubTitle = "Use";
            uiCbx_PlcCheck.Checked = usePlcCheck;
        }

        void uiCbx_SaveLog_Init(bool useSaveLog)
        {
            uiCbx_SaveLog.Dock = DockStyle.Fill;
            uiCbx_SaveLog.Title = "Save log when input PCB";
            uiCbx_SaveLog.SubTitle = "Use";
            uiCbx_SaveLog.Checked = useSaveLog;
        }
    }
}
