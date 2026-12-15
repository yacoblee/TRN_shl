using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace PJELEC.SettingDialog
{
    public partial class BcdSettingDialog : Form
    {
        public event TEvent Applied;
        protected virtual void OnApplied()
        {
            Applied?.BeginInvoke( this, null, new AsyncCallback(AppliedCallback), null);
        }
        private void AppliedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public BcdSettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            CbxPortName.Items.AddRange( System.IO.Ports.SerialPort.GetPortNames() );

            groupBox1.Enabled = chkUseScanner.Checked = SV.Get.ScannerEnabled;
            CbxPortName.Text = SV.Get.ScannerPortName;
            CbxBaudrate.Text = SV.Get.ScannerBaudrate;
            CbxDataBits.Text = SV.Get.ScannerDataBits;
            CbxStopBits.Text = SV.Get.ScannerStopBits.ToString();
            CbxParity.Text = SV.Get.ScannerParity.ToString();
            TxtScannerDelayTime.Value = SV.Get.ScannerDelayTime;
        }

        private void btnAccept_Click( object sender, EventArgs e )
        {
            if( string.IsNullOrEmpty( CbxPortName.Text ) ||
                string.IsNullOrEmpty( CbxBaudrate.Text ) ||
                string.IsNullOrEmpty( CbxParity.Text ) ||
                string.IsNullOrEmpty( CbxDataBits.Text ) ||
                string.IsNullOrEmpty( CbxStopBits.Text ) )
            {
                MessageBox.Show( "내용이 비어 있습니다. 다시 확인해주십시요.", "TSM Reflow", MessageBoxButtons.OK, MessageBoxIcon.Error );
                return;
            }

            var result = MessageBox.Show( "적용하시겠습니까?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Question );

            if( result == DialogResult.No )
                return;

            SV.Get.ScannerEnabled = chkUseScanner.Checked;
            SV.Get.ScannerPortName = CbxPortName.Text;
            SV.Get.ScannerBaudrate = CbxBaudrate.Text;
            SV.Get.ScannerDataBits = CbxDataBits.Text;
            Enum.TryParse( CbxStopBits.Text, out System.IO.Ports.StopBits stopbits );
            SV.Get.ScannerStopBits = stopbits;
            Enum.TryParse( CbxParity.Text, out System.IO.Ports.Parity parity );
            SV.Get.ScannerParity = parity;
            SV.Get.ScannerDelayTime = TxtScannerDelayTime.Value;
            SV.Set();

            OnApplied();

            DialogResult = DialogResult.OK;
        }

        private void chkUseScanner_CheckedChanged( object sender, EventArgs e )
        {
            groupBox1.Enabled = chkUseScanner.Checked;
        }
    }
}
