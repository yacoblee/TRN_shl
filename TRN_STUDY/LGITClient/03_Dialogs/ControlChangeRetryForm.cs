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
    public partial class ControlChangeRetryForm : Form
    {
        public string OperatorID { get => txtOperatorID.Text; set => txtOperatorID.Text = value; }

        public string ReasonCode { get; private set; }

        public string ReasonText { get; private set; }

        public ControlChangeRetryForm(Dictionary<string, string> reasons, string resultCode, string resultText)
        {
            InitializeComponent();

            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            label1.Text = $"Control State 변경 불가 사유 표시 !!! (Code = {resultCode}, Text = {resultText})";

            var converted = reasons.Select(x => $"{x.Key} : {x.Value}").ToArray();

            cmbReasonText.Items.AddRange(converted);
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            var splited = cmbReasonText.Text.Split(':').Select(x => x.Trim()).ToArray();
            if (splited?.Length == 2)
            {
                ReasonCode = splited[0];
                ReasonText = splited[1];

                DialogResult = DialogResult.Retry;
                Close();
            }
            else
            {
                var dlg = new MsgBox("ERROR", "Reason Text 선택이 잘못 되었습니다.", "OK");
                dlg.ShowDialog();
            }
        }

        private void btnCancel1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
