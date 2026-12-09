using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LgitClient
{
    public partial class LotCancelForm : Form
    {
        public string CancelCode { get; private set; }

        public string CancelText { get; private set; }

        private Dictionary<string, string> _cancelCodes;

        private LotInfo _lotInfo;

        private bool _isDisplay;

        private ToolTip _tooltip1;

        public LotCancelForm(LotInfo info, Dictionary<string, string> cancelCodes, bool isDisplay = true)
        {
            InitializeComponent();

            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            _lotInfo = info;
            _cancelCodes = cancelCodes;
            _isDisplay = isDisplay;

            _tooltip1 = new ToolTip();
            _tooltip1.SetToolTip(cbbLotType, "0 = Normal Lot, 1 = Test Lot, 3 = Dummy Lot");

            if (_isDisplay)
            {
                button1.Text = "Retry";
                button2.Text = "Cancel";

                txtLotID.ReadOnly = true;
                cbbLotType.Enabled = false;
                txtPQ.ReadOnly = true;
                cbbRecipeId.Enabled = false;
                cbbCancelCode.Enabled = false;
                txtCancelText.ReadOnly = true;

                if(info != null)
                {
                    txtLotID.Text = info.LotId;
                    cbbLotType.Text = info.LotRunningType.ToString();
                    txtPQ.Text = info.ProcessingQty.ToString();
                    cbbRecipeId.Text = info.RecipeId;
                    cbbCancelCode.Text = info.CancelCode;
                    txtCancelText.Text = info.CancelText;
                }
            }
            else
            {
                button1.Text = "Cancel";
                button2.Text = "Close";

                txtLotID.ReadOnly = true;
                txtLotID.Text = info.LotId;

                cbbLotType.Enabled = false;
                cbbLotType.Text = info.LotRunningType.ToString();

                txtPQ.ReadOnly = true;
                txtPQ.Text = info.ProcessingQty.ToString();

                cbbRecipeId.Enabled = false;
                cbbRecipeId.Text = info.RecipeId;

                cbbCancelCode.Items.AddRange(cancelCodes.Keys.ToArray());
                cbbCancelCode.SelectedIndex = -1;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_isDisplay)
            {
                DialogResult = DialogResult.Retry;
            }
            else
            {
                if (string.IsNullOrEmpty(cbbCancelCode.Text) || cbbCancelCode.SelectedIndex == -1)
                {
                    MessageBox.Show("Cancel 사유 코드가 선택되지 않았습니다. 선택 후 Cancel 버튼을 눌러주십시요.", "LGIT Client", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _lotInfo.CancelCode = CancelCode = cbbCancelCode.Text;
                _lotInfo.CancelText = CancelText = txtCancelText.Text;
            
                DialogResult = DialogResult.Cancel;
            }

            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_isDisplay)
            {
                DialogResult = DialogResult.Cancel;
            }
            else
            {
                DialogResult = DialogResult.OK;
            }
            Close();
        }

        private void cbbCancelCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_cancelCodes.ContainsKey(cbbCancelCode.Text))
            {
                MessageBox.Show("선택한 Cancel Code가 잘못되었습니다. 재선택해주십시요.", "LGIT Client", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtCancelText.Text = _cancelCodes[cbbCancelCode.Text];
        }
    }
}
