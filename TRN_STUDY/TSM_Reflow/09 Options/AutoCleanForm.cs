using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow
{
    public partial class AutoCleanForm : Form
    {
        public event Action ShowAcmEditRecipeDialog;
        private void OnShowAcmEditRecipeDialog()
        {
            ShowAcmEditRecipeDialog?.BeginInvoke(new AsyncCallback(ShowAcmEditRecipeDialogCallback), null);
        }
        private void ShowAcmEditRecipeDialogCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as Action;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public AutoCleanForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            TxtAcmUptime.Text = SecToTime(AutoCleanSettings.Get.WakeupTime_sec);
            switch (AutoCleanSettings.Get.ModeAfterCleaning)
            {
                case AutoCleanSettings.ModeAfterCleanOption.AutoRun: AcmRdoChangeAutoRunMode.Checked = true; break;
                case AutoCleanSettings.ModeAfterCleanOption.AutoStop: AcmRdoChangeAutoStopMode.Checked = true; break;
                case AutoCleanSettings.ModeAfterCleanOption.ManualRun: AcmRdoChangeManualRunMode.Checked = true; break;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Text = Langs.AutoCleanSettings;
            AcmLblOption.Text = Langs.AcmLblOption;
            AcmLblUptime.Text = Langs.AcmLblUptime;
            AcmGrpModeAfterCleaning.Text = Langs.AcmGrpModeAfterCleaning;
            AcmRdoChangeAutoStopMode.Text = Langs.AcmRdoChangeAutoStopMode;
            AcmRdoChangeAutoRunMode.Text = Langs.AcmRdoChangeAutoRunMode;
            AcmRdoChangeManualRunMode.Text = Langs.AcmRdoChangeManualRunMode;
            BtnAcmEditRecipe.Text = Langs.EDIT;
            BtnApply.Text = Langs.Apply;
            BtnCancel.Text = Langs.Cancel;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Enter)
            {
                BtnAccept_Click(null, null);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void BtnAcmEditRecipe_Click(object sender, EventArgs e)
        {
            OnShowAcmEditRecipeDialog();
        }

        private void BtnAccept_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(Langs.WouldYouLikeToApply, Langs.AutoCleanSettings, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
                return;

            if (TxtAcmUptime.BackColor == Color.Pink)
            {
                MessageBox.Show($"{Langs.AcmLblUptime} {Langs.MessageBox_AcmSetAgain}");
                return;
            }

            AutoCleanSettings.Get.WakeupTime_sec = TimeToSec(TxtAcmUptime.Text);

            if (AcmRdoChangeAutoStopMode.Checked)
            {
                AutoCleanSettings.Get.ModeAfterCleaning = AutoCleanSettings.ModeAfterCleanOption.AutoStop;
            }
            else if (AcmRdoChangeAutoRunMode.Checked)
            {
                AutoCleanSettings.Get.ModeAfterCleaning = AutoCleanSettings.ModeAfterCleanOption.AutoRun;
            }
            else
            {
                AutoCleanSettings.Get.ModeAfterCleaning = AutoCleanSettings.ModeAfterCleanOption.ManualRun;
            }

            AutoCleanSettings.Set();

            DialogResult = DialogResult.OK;
        }

        private string SecToTime(int sec)
        {
            var time = TimeSpan.FromSeconds(sec);
            var h = time.Hours;
            var m = time.Minutes;
            var s = time.Seconds;
            var str = $"{h:00}{m:00}{s:00}";
            return str;
        }

        private int TimeToSec(string time)
        {
            if (string.IsNullOrEmpty(time))
                return 0;

            var sp = time.Split(':');
            if (sp.Length != 3)
                return 0;

            var hms = sp.Select(x => x.ToInt()).ToArray();
            var ts = TimeSpan.Parse($"{hms[0]:00}:{hms[1]:00}:{hms[2]:00}");

            return (int)ts.TotalSeconds;
        }

    }
}
