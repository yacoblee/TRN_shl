using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow.Controls;
using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class AdvancedForm
    {
        private void HideTabSleepMode(bool hide)
        {
            if (hide)
            {
                if (tabControl.Controls.Contains(tabSleepMode))
                {
                    SuspendLayout();
                    tabControl.Controls.Remove(tabSleepMode);
                    ResumeLayout();
                }
            }
            else
            {
                if (!tabControl.Controls.Contains(tabSleepMode))
                {
                    SuspendLayout();
                    tabControl.Controls.Add(tabSleepMode);
                    ResumeLayout();
                }
            }
        }

        private void SetLanguage_SleepMode()
        {
            tabSleepMode.Text = Langs.SleepMode;

            lblSleepModeLv1.Text = Langs.SleepModeLv1;
            lblSleepLv1Interval.Text = Langs.SleepModeInterval;
            chkSleepLv1Enabled.Text = Langs.USE;
            BtnEditSleep1Recipe.Text = Langs.EDIT;

            lblSleepModeLv2.Text = Langs.SleepModeLv2;
            lblSleepLv2Interval.Text = Langs.SleepModeInterval;
            chkSleepLv2Enabled.Text = Langs.USE;
            BtnEditSleep2Recipe.Text = Langs.EDIT;
        }

        private void UpdateUI_SleepMode()
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;

            chkSleepLv1Enabled.Checked = SleepModeSV.Get().SleepMode1_Enabled;
            txtSleepLv1Interval.Enabled = SleepModeSV.Get().SleepMode1_Enabled;

            txtSleepLv1Interval.Text = SecToTime(SleepModeSV.Get().SleepMode1_Interval);

            chkSleepLv2Enabled.Checked = SleepModeSV.Get().SleepMode2_Enabled;
            txtSleepLv2Interval.Enabled = SleepModeSV.Get().SleepMode2_Enabled;

            txtSleepLv2Interval.Text = SecToTime(SleepModeSV.Get().SleepMode2_Interval);

        }

        private bool ApplySettings_SleepMode()
        {
            if (!PREF2.Get.SleepModeEnabled)
                return true;

            if (txtSleepLv1Interval.BackColor == Color.Pink || txtSleepLv2Interval.BackColor == Color.Pink)
            {
                MessageBox.Show("슬립 모드의 시간이 잘못 설정되었습니다. 재설정해주십시요.");
                return false;
            }

            SleepModeSV.Get().SleepMode1_Enabled = chkSleepLv1Enabled.Checked;
            SleepModeSV.Get().SleepMode1_Interval = TimeToSec(txtSleepLv1Interval.Text);

            SleepModeSV.Get().SleepMode2_Enabled = chkSleepLv2Enabled.Checked;
            SleepModeSV.Get().SleepMode2_Interval = TimeToSec(txtSleepLv2Interval.Text);

            SleepModeSV.Set();

            return true;
        }



        private void chkSleepLv1Enabled_CheckedChanged(object sender, EventArgs e)
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;

            txtSleepLv1Interval.Enabled = chkSleepLv1Enabled.Checked;
            BtnEditSleep1Recipe.Enabled = chkSleepLv1Enabled.Checked;

            if (!chkSleepLv1Enabled.Checked)
                chkSleepLv2Enabled.Checked = chkSleepLv1Enabled.Checked;
        }

        private void chkSleepLv2Enabled_CheckedChanged(object sender, EventArgs e)
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;

            txtSleepLv2Interval.Enabled = chkSleepLv2Enabled.Checked;
            BtnEditSleep2Recipe.Enabled = chkSleepLv2Enabled.Checked;
        }

        private void txtSleepLv1Interval_TextChanged(object sender, EventArgs e)
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;

            txtSleepLv1Interval.BackColor = CheckTimeFormat(txtSleepLv1Interval.Text) ? SystemColors.Window : Color.Pink;
        }

        private void txtSleepLv2Interval_TextChanged(object sender, EventArgs e)
        {
            if (!PREF2.Get.SleepModeEnabled)
                return;

            txtSleepLv2Interval.BackColor = CheckTimeFormat(txtSleepLv2Interval.Text) ? SystemColors.Window : Color.Pink;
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

        private bool CheckTimeFormat(string time)
        {
            var sp = time.Split(':').Select(x => x.ToInt()).ToArray();

            if (!sp[0].InRange(0, 23))
                return false;

            if (!sp[1].InRange(0, 59))
                return false;

            if (!sp[2].InRange(0, 59))
                return false;

            if (sp[0] == 0 && sp[1] == 0 && sp[2] == 0)
                return false;

            return true;
        }

    }
}
