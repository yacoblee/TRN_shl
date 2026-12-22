using System;
using System.Drawing;
using System.Windows.Forms;
using TsmReference;


namespace TSM_Reflow
{
    /// <summary>
    /// 적색 글자의 유지 보수 메시지 팝업창.
    /// </summary>
    public partial class EnerySleepModeDialog : Form
    {
        public int SelectedEnergyPercent { get; private set; }
        private int[] energyPercentes = new int[] { 20, 40, 60};
        public bool isN2Block =true;
        public EnerySleepModeDialog()
        {
            InitializeComponent();

            this.labelTopTitle.Text = Langs.Enery_Sleep_Mode_Title;
            this.buttonOK.Text = Langs.BUTTON_APPLY;
            this.buttonCancel.Text = Langs.BUTTON_CANCEL;
            this.buttonPasswordModify.Text = Langs.Energy_SaveMode_Modifiy_Text;
            this.labelPassowrd.Text = Langs.Energy_SaveMode_Password_Text + " :";

            SelectedEnergyPercent = energyPercentes[0];
            this.radioButton_Temp_percent1.Text = energyPercentes[0].ToString() + " %";
            this.radioButton_Temp_percent2.Text = energyPercentes[1].ToString() + " %";
            this.radioButton_Temp_percent3.Text = energyPercentes[2].ToString() + " %";
            this.radioButton_Temp_percent1.Checked = true;
            if (PREF.Get().SetAirMode)
            {
                this.radioButton_N2_On.Checked = false;
                this.radioButton_N2_Off.Checked = true;
            }
            else 
            {
                this.radioButton_N2_Off.Checked = false ;
                this.radioButton_N2_On.Checked = true;

            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if(DialogResult.OK != MessageBox.Show(Langs.Energy_Sleep_Run_Message, "TSM Reflow", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
            {
                return;
            }
            if (radioButton_Temp_percent1.Checked)
            {
                SelectedEnergyPercent = energyPercentes[0];
            }
            else if (radioButton_Temp_percent2.Checked)
            {
                SelectedEnergyPercent = energyPercentes[1];
            }
            else if (radioButton_Temp_percent3.Checked)
            {
                SelectedEnergyPercent = energyPercentes[2];
            }
            else
            {
                SelectedEnergyPercent = energyPercentes[0];
            }

            if (radioButton_N2_On.Checked)
            {
                isN2Block = true;
            }else if (radioButton_N2_Off.Checked)
            {
                isN2Block = false;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void buttonPasswordModify_Click(object sender, EventArgs e)
        {
            if(textBoxPassword.Text == "" || textBoxPassword.Text == null)
            {
                return;
            }

            PREF2.Get.energySleepModePassword = textBoxPassword.Text;
            PREF2.Set();
        }

        private void radioButton_N2_On_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_N2_On.Checked && PREF.Get().SetAirMode)
            {
                radioButton_N2_On.Checked = false;
                radioButton_N2_Off.Checked = true;
            }
        }
    }
}
    