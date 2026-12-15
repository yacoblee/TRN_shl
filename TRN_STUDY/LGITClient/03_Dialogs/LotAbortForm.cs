using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace LgitClient
{
    public partial class LotAbortForm : Form
    {
        private LotInfo _lotInfo;
        private bool _byHost;

        public LotAbortForm(LotInfo lotInfo, bool byHost)
        {
            InitializeComponent();

            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            _lotInfo = lotInfo;
            _byHost = byHost;

            if (byHost)
            {
                pnlContents.Enabled = false;

                txtLotId.Text     = lotInfo.LotId;
                cbbRecipeId.Text  = lotInfo.RecipeId;
                cbbAbortCode.Text = lotInfo.AbortCode;
                txtAbortText.Text = lotInfo.AbortText;
            }
            else
            {
                txtLotId.ReadOnly = true;
                cbbRecipeId.Enabled = false;
                txtAbortText.ReadOnly = true;

                txtLotId.Text = lotInfo.LotId;
                
                cbbRecipeId.Text = lotInfo.RecipeId;

                cbbAbortCode.Items.AddRange(Pv.Get.SetcodeAbortReason.Keys.ToArray());
                cbbAbortCode.SelectedIndex = -1;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (_byHost)
            {
                _lotInfo.AbortCode = cbbAbortCode.Text;
                _lotInfo.AbortText = txtAbortText.Text;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cbbAbortCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtAbortText.Text = Pv.Get.SetcodeAbortReason.TryGet(cbbAbortCode.Text);
        }
    }
}
