using System;
using System.Drawing;
using System.Windows.Forms;


using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class AlarmLevelControl : UserControl
    {

        private bool newAlarm;

        public AlarmLevelControl()
        {
            InitializeComponent();
        }

        public void SetCbxLevelEnabled(bool comboEnabled)
        {
            if (comboLevel != null)
            {
                comboLevel.Enabled = comboEnabled;
            }
        }

        public void SetAlarm(bool comboEnabled, bool visiblePop, Alarm alarm, bool newAlarm)
        {
            InitCombo();
            this.newAlarm = newAlarm;
            labelTitle.Text = alarm.Title;

            Values(
                GetSelectedIndex(alarm.Level),
                REF.IsOn(alarm.Lamp, newAlarm ? Main.NEW_LAMP_Y : Main.LAMP_Y),
                REF.IsOn(alarm.Lamp, newAlarm ? Main.NEW_LAMP_G : Main.LAMP_G),
                REF.IsOn(alarm.Lamp, newAlarm ? Main.NEW_LAMP_R : Main.LAMP_R),
                alarm.SMEMA,
                alarm.POP);

            buttonPop.Visible = visiblePop;
            comboLevel.Enabled = comboEnabled;

            if (!visiblePop)
            {
                this.Width = 1032;
            }
        }

        public void Values(int index, bool yellow, bool green, bool red, bool smema, bool pop)
        {
            comboLevel.SelectedIndex = index;
            checkYellow.Checked = yellow;
            checkGreen.Checked = green;
            checkRed.Checked = red;
            SMEMA = smema;
            POP = pop;
        }

        private int GetSelectedIndex(int v)
        {
            if (REF.IsOn(v, newAlarm ? Main.NEW_NOTIFY : Main.NOTIFY))
                return 1;
            if (REF.IsOn(v, newAlarm ? Main.NEW_WARNING : Main.WARNING))
                return 2;
            if (REF.IsOn(v, newAlarm ? Main.NEW_CIRTICAL : Main.CIRTICAL))
                return 3;
            if (REF.IsOn(v, newAlarm ? Main.NEW_CIRTICAL_A : Main.CIRTICAL_A))
                return 4;
            return 0;
        }

        private int GetComboSelectValue(int v)
        {
            if (v == 0) return newAlarm ? 0 : Main.DISABLED;
            if (v == 1) return newAlarm ? Main.NEW_NOTIFY : Main.NOTIFY;
            if (v == 2) return newAlarm ? Main.NEW_WARNING : Main.WARNING;
            if (v == 3) return newAlarm ? Main.NEW_CIRTICAL : Main.CIRTICAL;
            if (v == 4) return newAlarm ? Main.NEW_CIRTICAL_A : Main.CIRTICAL_A;
            return 0;
        }

        private void InitCombo()
        {
            comboLevel.Items.Add(Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_DISABLE);
            comboLevel.Items.Add(Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_NOTIFY);
            comboLevel.Items.Add(Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_WARNING);
            comboLevel.Items.Add(Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_CRITICAL_WARNING);
            comboLevel.Items.Add(Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_CRITICAL_ALARM);
        }

        private void buttonSmema_Click(object sender, EventArgs e)
        {
            SMEMA = !buttonSmema.ButtonChecked;
        }

        public bool SMEMA
        {
            get
            {
                return buttonSmema.ButtonChecked;
            }
            set
            {
                //if (buttonSmema.Enabled) {
                buttonSmema.ButtonChecked = value;
                buttonSmema.ButtonText = buttonSmema.ButtonChecked ? "ON" : "OFF";
                //}
            }
        }

        private void buttonPop_Click(object sender, EventArgs e)
        {
            POP = !buttonPop.ButtonChecked;
        }

        public bool POP
        {
            get
            {
                return buttonPop.ButtonChecked;
            }
            set
            {
                //if (buttonPop.Enabled) {
                buttonPop.ButtonChecked = value;
                buttonPop.ButtonText = buttonPop.ButtonChecked ? "ON" : "OFF";
                //}
            }
        }

        public string GetLevelValues(int others)
        {
            int v = GetComboSelectValue(comboLevel.SelectedIndex);

            if (checkYellow.Checked)
                v += newAlarm ? Main.NEW_LAMP_Y : Main.LAMP_Y;

            if (checkGreen.Checked)
                v += newAlarm ? Main.NEW_LAMP_G : Main.LAMP_G;

            if (checkRed.Checked)
                v += newAlarm ? Main.NEW_LAMP_R : Main.LAMP_R;

            return string.Format("{0:X4}", v + others);
        }

        public string GetSmemaValues()
        {
            return string.Format("{0:X4}", buttonSmema.ButtonChecked ? 1 : 0);
        }

        private static Color LevelColor(int index)
        {
            if (index == 1) return Color.LightGreen;
            if (index == 2) return Color.Yellow;
            if (index == 3) return Color.Orange;
            if (index == 4) return Color.Red;
            return SystemColors.ButtonFace;
        }

        private void comboLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelTitle.BackColor = LevelColor(comboLevel.SelectedIndex);
            labelM.Visible = comboLevel.SelectedIndex > 0;
            labelB.Visible = comboLevel.SelectedIndex > 1;
            labelH.Visible = comboLevel.SelectedIndex > 2;
            labelC.Visible = comboLevel.SelectedIndex > 3;
        }

        public int GetNewLevelValues()
        {
            return GetComboSelectValue(comboLevel.SelectedIndex);
        }

        public int GetNewLampValues()
        {
            int v = 0;
            if (checkYellow.Checked)
                v += newAlarm ? Main.NEW_LAMP_Y : Main.LAMP_Y;
            if (checkGreen.Checked)
                v += newAlarm ? Main.NEW_LAMP_G : Main.LAMP_G;
            if (checkRed.Checked)
                v += newAlarm ? Main.NEW_LAMP_R : Main.LAMP_R;
            return v;
        }

        #region Alarms4

        public string GetLevelValueOfAlarms4()
        {
            int v = GetComboSelectValue(comboLevel.SelectedIndex);

            if (checkYellow.Checked)
                v = v.SetBit(8);

            if (checkGreen.Checked)
                v = v.SetBit(9);

            if (checkRed.Checked)
                v = v.SetBit(10);

            if (POP)
            {
                v = v.SetBit(14);
            }

            if (SMEMA)
            {
                v = v.SetBit(15);
            }

            return v.ToHex();
        }

        #endregion

    }
}
