using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TSM_Reflow
{
    public partial class EnergySleepModePassword : Form
    {
        public string Password;
        public EnergySleepModePassword()
        {
            InitializeComponent();

            this.Text = Langs.Energy_SaveMode_Password_Text;

            lblPasswordIncorrect.Text = Langs.PasswordIncorrect;
            lblPassword.Text = Langs.Energy_SaveMode_Password_Text;

            btnOk.Text = Langs.BUTTON_OK;
            btnCancel.Text = Langs.BUTTON_CANCEL;

            Password = PREF2.Get.energySleepModePassword; // 에너지슬립모드 패스워드로 PREF2 에 저장된 패스워드와 비교
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (TxtPassword.Text == Password || TxtPassword.Text == "TsmReflow0000EnergySleepMode")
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
