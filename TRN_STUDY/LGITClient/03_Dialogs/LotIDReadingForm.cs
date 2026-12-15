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
    public partial class LotIDReadingForm : Form
    {
        public string LotId { get; private set; }

        public byte LotRunningType { get; private set; }

        public int PQ { get; private set; }

        public string RecipeId { get; private set; }

        private Main _main;

        public LotIDReadingForm(Main main, string lotId = "")
        {
            InitializeComponent();
            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            _main = main;

            txtLotId.Text = lotId;

            txtLotId.Focus();

            cbbRecipeId.Items.AddRange(Pv.Get.GetJobNameList().ToArray());
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            LotId = txtLotId.Text;
            switch (cbbLotRunningType.SelectedIndex)
            {
                case 0: LotRunningType = 0; break;
                case 1: LotRunningType = 1; break;
                case 2: LotRunningType = 3; break;
                default: 
                    LotRunningType = 1; 
                    break;
            }
            PQ = txtPq.Text.ToInt();
            RecipeId = cbbRecipeId.Text;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
