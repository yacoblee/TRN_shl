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
    public partial class LotPauseForm : Form
    {
        private bool _byHost;
        private LotInfo _lotInfo;

        public LotPauseForm(LotInfo lotInfo, bool byHost)
        {
            InitializeComponent();
            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            _lotInfo = lotInfo;
            _byHost = byHost;

            txtLotId.Text = lotInfo.LotId;
            txtRecipeId.Text = lotInfo.RecipeId;
            if (byHost)
            {
                cbbPauseCode.Text = lotInfo.PauseCode;
                txtPauseText.Text = lotInfo.PauseText;
            }
            else
            {
                cbbPauseCode.Items.AddRange(Pv.Get.SetcodePauseReason.Keys.ToArray());
                cbbPauseCode.SelectedIndex = -1;
                txtPauseText.Text = "";
            }

            if (byHost)
            {
                txtLotId.ReadOnly     = true;
                txtRecipeId.ReadOnly  = true;
                cbbPauseCode.Enabled  = false;
                txtPauseText.ReadOnly = true;
            }
            else
            {
                txtLotId.ReadOnly     = true;
                txtRecipeId.ReadOnly  = true;
                cbbPauseCode.Enabled  = true;
                txtPauseText.ReadOnly = true;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!_byHost)
            {
                _lotInfo.PauseCode = cbbPauseCode.Text;
                _lotInfo.PauseText = txtPauseText.Text;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cbbPauseCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPauseText.Text = Pv.Get.SetcodePauseReason.TryGet(cbbPauseCode.Text);
        }
    }
}
