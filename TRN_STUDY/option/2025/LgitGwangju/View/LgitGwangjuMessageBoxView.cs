using LgitGwangju.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LgitGwangju.View
{
    public partial class LgitGwangjuMessageBoxView : Form
    {
        // ShowDialog로 사용
        public LgitGwangjuMessageBoxView(string message)
        {
            InitializeComponent();
            lblMessage.Text = message;
        }

        private void GroupLotIdInputView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
