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
    public partial class LgitGwangjuGroupLotIdInputView : Form
    {
        public string GroupLotId { get; set; } = "";

        public LgitGwangjuGroupLotIdInputView()
        {
            InitializeComponent();

            //TxtGroupLotId.Text = "000E1A250806300-2104";
        }

        private void GroupLotIdInputView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            GroupLotId = TxtGroupLotId.Text;
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            GroupLotId = "";
            DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
