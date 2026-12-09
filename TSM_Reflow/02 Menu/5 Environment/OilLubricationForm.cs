using System;
using System.Windows.Forms;

using TSM_Reflow.Controls;

using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class OilLubricationForm : Form
    {
        private Main main;
        private bool byTimer;

        private Timer t;
        private int tryCount;

        public OilLubricationForm(Main main)
        {
            InitializeComponent();
            this.main = main;
        }

        private void DisposeAll()
        {
            if (t != null)
            {
                t.Dispose();
                t = null;
            }
        }

        public void notifyToView(bool timer)
        {
            this.byTimer = timer;
            uiTbx_LubriIntervalSV.SetMin = PREF.Get().SetLubricationTimes[0];
            uiTbx_LubriIntervalSV.SetMax = PREF.Get().SetLubricationTimes[1];
            uiTbx_LubriIntervalSV.SetValue(main.LubricationSettingTime);
            uiChk_Lubri_Now.Checked = PREF.Get().SetNowLubication;
            buttonOK.Enabled = !uiTbx_LubriIntervalSV.HasError;

            tryCount = 0;
            if (t == null)
            {
                t = new Timer();
                t.Interval = 500;
                t.Tick += delegate
                {
                    if (tryCount == 2 || main._plcPort.IsEmptyWriteCommands())
                    {
                        t.Enabled = false;
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        tryCount++;
                    }
                };
            }
            t.Enabled = false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    ApplySetting();
                    return true;
                }
                if (keyData == (Keys.Escape))
                {
                    CancelSetting();
                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    Main.ShowDialog_Help(5);
                }
            }
            return ret;
        }

        private void uiBtn_CancelSetting_Click(object sender, EventArgs e)
        {
            CancelSetting();
        }

        private void CancelSetting()
        {
            if (byTimer)
            {
                int exef1 = PV.Get.D40_Switch;
                exef1 = REF.SetOn(exef1, REF.B05);
                string on = String.Format("{0:X4}", exef1);
                exef1 = REF.SetOff(exef1, REF.B05);
                string off = String.Format("{0:X4}", exef1);
                main._plcPort.Write(new int[]
                {
                    (int)DM.D40_SWITCH,
                    (int)DM.D40_SWITCH
                }, new string[]
                {
                    on,
                    off
                });
            }
            this.DialogResult = DialogResult.Cancel;
        }

        private void uiBtn_ApplySetting_Click(object sender, EventArgs e)
        {
            ApplySetting();
        }

        private void ApplySetting()
        {
            if (!buttonOK.Enabled)
            {
                return;
            }
            PREF.Get().SetNowLubication = uiChk_Lubri_Now.Checked;
            PREF.Set(); // lkb 261111 pref 저장 추가
            bool conveyorrun = false;
            string conveyorValue = "";
            if (!REF.IsOn(main.D36_Switch, REF.B12))
            {
                string message = Langs.MESSAGE_CONVEYOR_DOES_NOT_WORK_CONVEYOR_TO_OPERATE;
                if (DialogResult.OK == MessageBox.Show(message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                {
                    int ret = main.D36_Switch;
                    ret = REF.SetOn(ret, REF.B12);
                    conveyorrun = true;
                    conveyorValue = ret.ToHex();
                }
                else
                {
                    MessageBox.Show(Langs.MESSAGE_LUBRICATION_IS_NOT_TO_STOP_THE_CONVEYOR, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                    this.DialogResult = DialogResult.Cancel;
                }
            }
            //////////////////////////////////////////////////
            if (conveyorrun)
            {
                main._plcPort.Write(DM.D36PowerSwitches, conveyorValue);
            }

            main._plcPort.Write((int)DM.D152_SV_OIL_SUPPLY_TIME, uiTbx_LubriIntervalSV.GetIntValue().ToHex(4), true);

            var bitNo = uiChk_Lubri_Now.Checked ? REF.D40.B04_LUBRIC_AUTO_TOGGLE_SWITCH : REF.D40.B05_LUBRIC_STOP_TOGGLE_SWITCH;
            main._plcPort.Write(DM.D40_SWITCH, PV.Get.D40_Switch.SetBit(bitNo));
            main._plcPort.Write(DM.D40_SWITCH, PV.Get.D40_Switch.ResetBit(bitNo));
            //////////////////////////////////////////////////////
            t.Enabled = true;
        }

        private void uiTxt_LubriSetTime_KeyUp(object sender, KeyEventArgs e)
        {
            buttonOK.Enabled = !uiTbx_LubriIntervalSV.HasError;
        }

        private void LubricationDialog_Shown(object sender, EventArgs e)
        {
            this.Text = Langs.LUBRICATION;

            label_Lubrication_Lubrication.Text = Langs.LUBRICATION_SETTING;
            label_Lubrication_LubricationLimitTime.Text = "[" + PREF.Get().SetLubricationTimes[0] +
                                                          " ~ " + PREF.Get().SetLubricationTimes[1] +
                                                          " " + Langs.LUBRICATION_HOUR + "]";
            uiChk_Lubri_Now.Text = Langs.LUBRICATION_NOW;

            buttonOK.Text = Langs.BUTTON_OK;
            buttonCancel.Text = Langs.BUTTON_CANCEL;
            buttonDefault.Text = Langs.ALARM_LELVEL_SETUP_DEFALUT;
        }

        private void uiBtn_SetDefault_Click(object sender, EventArgs e)
        {
            uiTbx_LubriIntervalSV.SetValue(PREF.Get().SetLubricationTimes[2]);
            buttonOK.Enabled = !uiTbx_LubriIntervalSV.HasError;
        }
    }
}
