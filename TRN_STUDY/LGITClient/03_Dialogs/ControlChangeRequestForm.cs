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
    public partial class ControlChangeRequestForm : Form
    {
        public string ReasonCode { get; private set; }

        public string ReasonText { get; private set; }

        public ControlChangeRequestForm(Dictionary<string, string> reasons)
        {
            InitializeComponent();

            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            txtID.Text = Pv.Get.OperatorId;

            var converted = reasons.Select(x => $"{x.Key} : {x.Value}").ToArray();

            cmbReason.Items.AddRange(converted);
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            var dlg = new MsgBox("확인", "진행하시겠습니까?", "예", "아니요");
            dlg.ShowDialog();
            if (dlg.Result == MsgBoxResult.B1)
            {
                var splited = cmbReason.Text.Split(':').Select(x => x.Trim()).ToArray();
                if (splited?.Length == 2)
                {
                    ReasonCode = splited[0];
                    ReasonText = splited[1];
                }
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnCancel1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
