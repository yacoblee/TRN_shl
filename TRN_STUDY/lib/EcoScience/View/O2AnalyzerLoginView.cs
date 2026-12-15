using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EcoScience.Languages;
using EcoScience.Model;
using TsmReference;

namespace EcoScience.View
{
    public partial class O2AnalyzerLoginView : Form
    {
        private O2Analyzer _o2Analyzer;

        public string Password { get; set; } = "1111";

        public O2AnalyzerLoginView(O2Analyzer o2Analyzer)
        {
            InitializeComponent();

            _o2Analyzer = o2Analyzer;

            InitializeLanguages();

            UpdateUiPasswordIncorrect(false);
        }

        private void InitializeLanguages()
        {
            if (Langs.Culture != _o2Analyzer.Culture) { Langs.Culture = _o2Analyzer.Culture; }

            this.Text = Langs.Password;

            lblPasswordIncorrect.Text = Langs.PasswordIncorrect;
            lblPassword.Text = Langs.Password;

            btnOk.Text = Langs.OK;
            btnCancel.Text = Langs.Cancel;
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
