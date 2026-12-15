using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TsmStandard.BarcodeSystem
{
    public partial class SettingsDialog : Form
    {
        public event TEvent Applied;

        public SettingsDialog()
        {
            InitializeComponent();
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            uiChk_UseScanner.Checked = CFG.Get().UseScanner;
            uiChk_UseInputEventLog.Checked = CFG.Get().UseInputEventLog;
            uiChk_UseOutputEventLog.Checked = CFG.Get().UseOutputEventLog;
            uiChk_UseAutoPcbControl.Checked = CFG.Get().UseAutoPcbControl;
            uiChk_UseAutoJobChange.Checked = CFG.Get().UseAutoJobChange;

            uiTxtScannerIP.Text = CFG.Get().ScannerIP;
            uiTxtScannerPort.Text = CFG.Get().ScannerPort.ToString();
            uiTxtBarcodeStartIndex.Text = CFG.Get().BcdStartIndex.ToString();
            uiTxtBarcodeLength.Text = CFG.Get().BcdLength.ToString();
            uiTxtJobChangeStartIndex.Text = CFG.Get().JobStartIndex.ToString();

            txtScanIntervalSec.Text = CFG.Get().ScanIntervalSec.ToString();
        }

        private void uiChk_UseAutoPcbControl_CheckedChanged( object sender, EventArgs e )
        {
            uiGbx_UseAutoPcbControl.Enabled = uiChk_UseAutoPcbControl.Checked;
        }

        private void uiChk_UseAutoJobChange_CheckedChanged( object sender, EventArgs e )
        {
            uiGbx_UseAutoJobChange.Enabled = uiChk_UseAutoJobChange.Checked;
        }

        //private void ui2Button1_Button1Clicked( object sender, EventArgs e )
        //{
        //    SV.Get().UseScanner = uiChk_UseScanner.Checked;
        //    SV.Get().UseInputEventLog = uiChk_UseInputEventLog.Checked;
        //    SV.Get().UseOutputEventLog = uiChk_UseOutputEventLog.Checked;
        //    SV.Get().UseAutoPcbControl = uiChk_UseAutoPcbControl.Checked; 
        //    SV.Get().UseAutoJobChange = uiChk_UseAutoJobChange.Checked;

        //    SV.Get().ScannerIP = uiTxtScannerIP.Text;
        //    SV.Get().ScannerPort = uiTxtScannerPort.Text.ToInt();
        //    SV.Get().BcdStartIndex = uiTxtBarcodeStartIndex.Text.ToInt();
        //    SV.Get().BcdLength = uiTxtBarcodeLength.Text.ToInt();
        //    SV.Get().JobStartIndex = uiTxtJobChangeStartIndex.Text.ToInt();

        //    DialogResult = DialogResult.OK;
        //    Close();
        //}

        //private void ui2Button1_Button2Clicked( object sender, EventArgs e )
        //{
        //    DialogResult = DialogResult.Cancel;
        //    Close();
        //}

        private void btnOK_Click( object sender, EventArgs e )
        {
            CFG.Get().UseScanner = uiChk_UseScanner.Checked;
            CFG.Get().UseInputEventLog = uiChk_UseInputEventLog.Checked;
            CFG.Get().UseOutputEventLog = uiChk_UseOutputEventLog.Checked;
            CFG.Get().UseAutoPcbControl = uiChk_UseAutoPcbControl.Checked;
            CFG.Get().UseAutoJobChange = uiChk_UseAutoJobChange.Checked;

            CFG.Get().ScannerIP = uiTxtScannerIP.Text;
            CFG.Get().ScannerPort = uiTxtScannerPort.Text.ToInt();
            CFG.Get().BcdStartIndex = uiTxtBarcodeStartIndex.Text.ToInt();
            CFG.Get().BcdLength = uiTxtBarcodeLength.Text.ToInt();
            CFG.Get().JobStartIndex = uiTxtJobChangeStartIndex.Text.ToInt();

            CFG.Get().ScanIntervalSec = txtScanIntervalSec.Text.ToInt();

            CFG.Set();

            Applied?.Invoke( this );

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCANCEL_Click( object sender, EventArgs e )
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
