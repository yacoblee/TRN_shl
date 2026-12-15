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

namespace SE_FDC_LSC
{
    public partial class SettingDialog : Form
    {
        public event TEvent<string> Accepted;
        protected virtual void OnAccepted()
        {
            Accepted?.BeginInvoke( this, Path, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<string>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        public string Path { get => txtPath.Text; set => txtPath.Text = value; }

        public SettingDialog()
        {
            InitializeComponent();
        }

        private void btnAccept_Click( object sender, EventArgs e )
        {
            var dr = MessageBox.Show( "설정을 적용하시겠습니까?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Question );
            if( dr == DialogResult.No )
                return;

            OnAccepted();

            DialogResult = DialogResult.OK;
        }
    }
}
