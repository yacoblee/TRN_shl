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
    public partial class MesSettingDialog : Form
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

        public MesSettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            groupBox1.Enabled = chkUseMes.Checked = SV.Get.MesEnabled;
            txtPort.Text = SV.Get.MesPort;
            txtEqid.Text = SV.Get.MesEQUIP_ID;
            TxtNoResponseWaitTime.Value = SV.Get.NoResponseWaitTime;
        }

        private void chkUseMes_CheckedChanged( object sender, EventArgs e )
        {
            groupBox1.Enabled = chkUseMes.Checked;
        }

        private void btnAccept_Click( object sender, EventArgs e )
        {
            if( string.IsNullOrEmpty( txtPort.Text ) || string.IsNullOrEmpty( txtEqid.Text ) )
            {
                MessageBox.Show( "내용이 비어 있습니다. 다시 확인해주십시요.", "TSM Reflow", MessageBoxButtons.OK, MessageBoxIcon.Error );
                return;
            }

            var result = MessageBox.Show( "적용하시겠습니까?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Question );

            if( result == DialogResult.No )
                return;

            SV.Get.MesEnabled = chkUseMes.Checked;
            SV.Get.MesPort = txtPort.Text;
            SV.Get.MesEQUIP_ID = txtEqid.Text;
            SV.Get.NoResponseWaitTime = TxtNoResponseWaitTime.Value;
            SV.Set();

            OnApplied();

            DialogResult = DialogResult.OK;
        }
    }
}
