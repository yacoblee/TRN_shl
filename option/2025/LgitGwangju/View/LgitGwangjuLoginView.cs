using LgitGwangju.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;


namespace LgitGwangju.View
{
    public partial class LgitGwangjuLoginView : Form
    {
        private LgitGwangjuMesModel _model;

        public string Password { get; set; } = "0000";

        public LgitGwangjuLoginView(LgitGwangjuMesModel model)
        {
            InitializeComponent();

            _model = model;
            Password = model.Password;

            UpdateUiPasswordIncorrect(false);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (TxtPassword.Text == Password)
            {
                UpdateUiPasswordIncorrect(false);
                DialogResult = DialogResult.OK;
            }
            else
            {
                UpdateUiPasswordIncorrect(true);
            }
        }

        private void UpdateUiPasswordIncorrect(bool isIncorrect)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiPasswordIncorrect(isIncorrect); }));
                    return;
                }
                if (isIncorrect)
                {
                    // 비밀번호 틀렸을 경우
                    lblPasswordIncorrect.Visible = true;
                    this.Height = 157;
                    btnOk.Location = new System.Drawing.Point(16, 70);
                    btnCancel.Location = new System.Drawing.Point(132, 70);
                }
                else
                {
                    // 비밀번호 정상인 경우
                    lblPasswordIncorrect.Visible = false;
                    this.Height = 134;
                    btnOk.Location = new System.Drawing.Point(16, 47);
                    btnCancel.Location = new System.Drawing.Point(132, 47);
                }
            }
            catch (Exception) { }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

    }
}
