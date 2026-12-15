using System;
using System.Windows.Forms;

namespace MovingPsa.View
{
    public partial class MovingPsaLoginView : Form
    {
        private readonly Func<string, string> _textProvider;

        public string Password { get; set; } = "1111";

        public MovingPsaLoginView(Func<string, string> textProvider)
        {
            _textProvider = textProvider;
            InitializeComponent();
            ApplyLanguage();
            UpdateUiPasswordIncorrect(false);
        }

        private string T(string key, string fallback)
        {
            return MovingPsaText.Get(_textProvider, key, fallback);
        }

        private void ApplyLanguage()
        {
            Text = T("MPSA_PASSWORD", "Password");
            LblPassword.Text = T("MPSA_PASSWORD", "Password");
            LblPasswordIncorrect.Text = T("MPSA_PASSWORD_INCORRECT", "The password is incorrect.");
            BtnOk.Text = T("BUTTON_OK", "OK");
            BtnCancel.Text = T("BUTTON_CANCEL", "Cancel");
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (TxtPassword.Text == Password)
            {
                UpdateUiPasswordIncorrect(false);
                DialogResult = DialogResult.OK;
                return;
            }

            UpdateUiPasswordIncorrect(true);
            TxtPassword.Focus();
            TxtPassword.SelectAll();
        }

        private void UpdateUiPasswordIncorrect(bool isIncorrect)
        {
            LblPasswordIncorrect.Visible = isIncorrect;
            Height = isIncorrect ? 157 : 134;
            BtnOk.Location = isIncorrect
                ? new System.Drawing.Point(16, 70)
                : new System.Drawing.Point(16, 47);
            BtnCancel.Location = isIncorrect
                ? new System.Drawing.Point(132, 70)
                : new System.Drawing.Point(132, 47);
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
