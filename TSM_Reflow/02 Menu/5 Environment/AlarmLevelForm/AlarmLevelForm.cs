using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TSM_Reflow.Controls;
using TsmReference;
using System.Linq;

namespace TSM_Reflow.Environment
{
    public partial class AlarmLevelForm : Form
    {
        #region Events

        public event TEvent Applied;
        public event TEvent AlarmSettingChanged;

        #endregion

        #region Fields

        private static readonly int ALARM_COUNT = 22;
        private static readonly int OLD_ALARM_COUNT = 19;
        private static readonly int COUNT_NEW_ALARM_SETTINGS = 5;
        private readonly int IDX_NEW_ALARM_SETTINGS = 22;

        private bool _useEntZone = true;
        private bool _UseCoolZone = true;
        //private int closeCount;

        private Main _Main;
        //private Timer closeTimer;
        private AlarmLevelControl[] uiAlarmSettings;// = new AlarmLevelControl[ALARM_COUNT + 16 + 16];

        public bool UseEntZone
        {
            set
            {
                _useEntZone = value;
            }
        }

        public bool UseCoolZone
        {
            set
            {
                _UseCoolZone = value;
            }
        }

        protected int UpTmpWrn
        {
            get
            {
                int res = int.TryParse(uiTbx_UpTmpWrn.Text, out res) ? res : 10;
                return res;
            }
        }

        protected int LoTmpWrn
        {
            get
            {
                int res = int.TryParse(uiTbx_LoTmpWrn.Text, out res) ? res : 10;
                return res;
            }
        }


        #endregion

        public AlarmLevelForm(Main main)
        {
            InitializeComponent();

            _Main = main;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            Initialize();
        }

        #region Event Handlers

        private void Initialize()
        {
            // 261107 jdh 알람5 추가
            uiAlarmSettings = new AlarmLevelControl[ALARM_COUNT + (PREF2.Get.UseAlarmLevels2 ? 12 : 0) + 16 + 16 + 16];
            //uiAlarmSettings = new AlarmLevelControl[ALARM_COUNT + (PREF2.Get.UseAlarmLevels2 ? 12 : 0) + 16 + 16];

            InitializeGUI(_Main);

            InitializeData(_Main);

            //InitializeCloseTimer(_Main);

            ShowEachTmpErr(PREF.Get().useEachTmpAlarm);
            ShowEachTmpWrn(PREF.Get().useEachTmpAlarm);

            DeployEachTmpWrn();

            uiUpperLimit.ShowEnt = _useEntZone;
            uiLowerLimit.ShowEnt = _useEntZone;

            uiUpperLimit.ShowCool = _UseCoolZone;
            uiLowerLimit.ShowCool = _UseCoolZone;

            uiLowerLimit.ShowExit = PREF2.Get.UseExitZone;
            uiUpperLimit.ShowExit = PREF2.Get.UseExitZone;


        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            ChangeLanguage();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    Apply();
                    return true;
                }
                if (keyData == (Keys.Escape))
                {
                    this.Close();
                    this.Dispose();
                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    Main.ShowDialog_Help(5);
                }
            }
            return ret;
        }

        private void uiBtn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void uiBtn_Apply_Click(object sender, EventArgs e)
        {
            Apply();
        }

        private void uiBtn_Default_Click(object sender, EventArgs e)
        {
            textCVsHi.SetValue(10);
            textCVsLo.SetValue(10);

            uiTbx_UpTmpErr.SetValue(10);
            uiTbx_LoTmpErr.SetValue(10);

            uiUpperLimit[0] = "5";
            uiUpperLimit[1] = "5";
            uiUpperLimit[2] = "5";
            uiUpperLimit[3] = "5";

            uiLowerLimit[0] = "5";
            uiLowerLimit[1] = "5";
            uiLowerLimit[2] = "5";
            uiLowerLimit[3] = "5";

            textOXYUpper.SetValue(999);
            textOXYLower.SetValue(999);

            textInvHi.SetValue(100);
            textInvLo.SetValue(100);

            uiTxt_PcbDropTime.SetValue(0);

            if (PREF.Get().UseLegacySecsGem)
            {
                uiAlarmSettings[0].Values(4, false, false, true, false, false);
                uiAlarmSettings[1].Values(2, true, false, false, false, false);
                uiAlarmSettings[2].Values(0, false, false, false, false, false);
                uiAlarmSettings[3].Values(2, true, false, false, false, false);
                uiAlarmSettings[4].Values(0, false, false, false, false, false);
                uiAlarmSettings[5].Values(2, true, false, false, false, false);
                uiAlarmSettings[6].Values(2, true, false, true, false, false);
                uiAlarmSettings[7].Values(2, true, false, false, false, false);
                uiAlarmSettings[8].Values(2, true, false, true, false, false);
                uiAlarmSettings[9].Values(2, true, false, false, false, false);
                uiAlarmSettings[10].Values(2, true, false, false, false, false);
                uiAlarmSettings[11].Values(2, true, false, false, false, false);
                uiAlarmSettings[12].Values(3, true, false, true, false, false);
                uiAlarmSettings[13].Values(2, true, false, false, false, false);
                uiAlarmSettings[14].Values(2, true, false, false, false, false);
                uiAlarmSettings[15].Values(2, true, false, false, false, false);
                uiAlarmSettings[16].Values(2, true, false, true, false, false);
                uiAlarmSettings[17].Values(2, true, false, false, false, false);
                uiAlarmSettings[18].Values(0, false, false, false, false, false);

                uiAlarmSettings[Main.RPPM_ERROR].Values(0, false, false, false, false, false);
                uiAlarmSettings[Main.MOTOR_STOP_ERROR].Values(0, false, false, false, false, false);
                uiAlarmSettings[Main.SCANNER_ERROR].Values(0, false, false, false, false, false);

                for (int i = 0; i < COUNT_NEW_ALARM_SETTINGS; i++)
                {
                    uiAlarmSettings[22 + i].Values(0, false, false, false, false, false);
                }

                uiTxt_PcbStopSv.SetValue(50);
            }
            else
            {
                uiAlarmSettings[00].Values(4, false, false, true, false, false);
                uiAlarmSettings[01].Values(1, true, false, false, false, false);
                uiAlarmSettings[02].Values(3, false, false, true, false, false);
                uiAlarmSettings[03].Values(3, false, false, true, false, false);
                uiAlarmSettings[04].Values(1, true, false, false, false, false);
                uiAlarmSettings[05].Values(1, true, false, false, false, false);
                uiAlarmSettings[06].Values(2, false, false, true, false, false);
                uiAlarmSettings[07].Values(1, true, false, false, false, false);
                uiAlarmSettings[08].Values(2, false, false, true, false, false);
                uiAlarmSettings[09].Values(1, true, false, false, false, false);
                uiAlarmSettings[10].Values(2, false, false, true, false, false);
                uiAlarmSettings[11].Values(3, false, false, true, false, false);
                uiAlarmSettings[12].Values(3, false, false, true, false, false);
                uiAlarmSettings[13].Values(1, true, false, false, false, false);
                uiAlarmSettings[14].Values(1, true, false, false, false, false);
                uiAlarmSettings[15].Values(0, false, false, true, false, false);
                uiAlarmSettings[16].Values(3, false, false, true, false, false);
                uiAlarmSettings[17].Values(0, false, false, true, false, false);
                uiAlarmSettings[18].Values(0, false, false, true, false, false);

                uiAlarmSettings[19].Values(0, false, false, true, false, false);
                uiAlarmSettings[20].Values(0, false, false, true, false, false);
                uiAlarmSettings[21].Values(0, false, false, true, false, false);

                for (int i = 0; i < COUNT_NEW_ALARM_SETTINGS; i++)
                {
                    uiAlarmSettings[22 + i].Values(0, false, false, true, false, false);
                }

                uiTxt_PcbStopSv.SetValue(30);
            }

            SetDefaultAlarmLevels2();
            SetDefaultOfAlarms3();
            SetDefaultOfAlarms4();
            SetDefaultOfAlarms5();
        }

        private void uiLbl_SMEMA_Click(object sender, EventArgs e)
        {
            bool isSmemaUse = !uiAlarmSettings[0].SMEMA;

            for (int i = 0; i < uiAlarmSettings.Length; i++)
            {
                uiAlarmSettings[i].SMEMA = isSmemaUse;
            }
        }

        private void uiLbl_POP_Click(object sender, EventArgs e)
        {
            bool isPopUse = !uiAlarmSettings[0].POP;

            for (int i = 0; i < uiAlarmSettings.Length; i++)
            {
                uiAlarmSettings[i].POP = isPopUse;
            }
        }

        #endregion

        private void InitializeGUI(Main main)
        {
            uiAlarmSettings[0] = alarmControl1;
            uiAlarmSettings[1] = alarmControl2;
            uiAlarmSettings[2] = alarmControl3;
            uiAlarmSettings[3] = alarmControl4;
            uiAlarmSettings[4] = alarmControl5;
            uiAlarmSettings[5] = alarmControl6;
            uiAlarmSettings[6] = alarmControl7;
            uiAlarmSettings[7] = alarmControl8;
            uiAlarmSettings[8] = alarmControl9;
            uiAlarmSettings[9] = alarmControl10;
            uiAlarmSettings[10] = alarmControl11;
            uiAlarmSettings[11] = alarmControl12; //Inverter overheat
            uiAlarmSettings[12] = alarmControl13;
            uiAlarmSettings[13] = alarmControl14;
            uiAlarmSettings[14] = alarmControl15;
            uiAlarmSettings[15] = alarmControl16;
            uiAlarmSettings[16] = alarmControl17;
            uiAlarmSettings[17] = alarmControl18;
            uiAlarmSettings[18] = alarmControl19;

            bool comboEnabled = !PREF.Get().UseLegacySecsGem;
            for (int i = 0; i < 19; i++)
            {
                uiAlarmSettings[i].SetAlarm(comboEnabled, PREF.Get().SetUseScanner, main.AlarmLevels[i], false);
            }

            uiAlarmSettings[19] = alarmControl20;
            uiAlarmSettings[20] = alarmControl21;
            uiAlarmSettings[21] = alarmControl22;
            for (int i = 19; i < 19 + 3; i++)
            {
                uiAlarmSettings[i].SetAlarm(comboEnabled, PREF.Get().SetUseScanner, main.AlarmLevels[i], true);
            }

            if (PREF2.Get.IsSsOyFlipChipFdc1_Std || PREF2.Get.IsSsOyFlipChipFdc1_Sct || PREF2.Get.IsSsOyFlipChipFdc2_Std || PREF2.Get.IsSsOyFlipChipFdc2_Sct)
            {
                uiAlarmSettings[11].SetCbxLevelEnabled(true);
            }
            else
            {
                // 블로우모터 오버히트 알람이 히터는 안꺼지고 블로우만 꺼져서
                // 레벨 설정을 중대경고(히터정지)로 고정시키고
                // 변경을 못하게 하기 위해 콤보박스를 비활성화시켰다.
                uiAlarmSettings[11].SetCbxLevelEnabled(false);
            }

            txtPcbWaitTime.Value = PV.Get.PcbInputWaitTime_Sec;

            InitializeAlarmLevels2(main, comboEnabled);
            InitializeAlarms3(main, comboEnabled);
            InitializeAlarms4(main, comboEnabled);

            // 261107 jdh 알람5 추가
            InitializeAlarms5(main, comboEnabled);

            //온도 안정화 지연 에러 경고
            //uiAlarmSettings[40].Values(2, false, false, true, false, false);
        }

        private void InitializeData(Main main)
        {
            Data.Temperature1 t1 = Data.Temperature1.Get();

            uiTbx_UpTmpErr.Text = t1.UpError.ToString();
            uiTbx_LoTmpErr.Text = t1.LoError.ToString();

            uiTbx_LoTmpWrn.Text = t1.LoWarning.ToString();
            uiTbx_UpTmpWrn.Text = t1.UpWarning.ToString();

            // --------------------------------------------------

            //Data.Temperature2 t2 = Data.Temperature2.Get();

            //uiUpperLimit[0] = t2.UpWarning[0].ToString();
            //uiUpperLimit[1] = t2.UpWarning[PREF.Get().IdxEntryZone].ToString();
            //uiUpperLimit[2] = t2.UpWarning[PREF.Get().IdxCoolZone].ToString();

            //uiLowerLimit[0] = t2.LoWarning[0].ToString();
            //uiLowerLimit[1] = t2.LoWarning[PREF.Get().IdxEntryZone].ToString();
            //uiLowerLimit[2] = t2.LoWarning[PREF.Get().IdxCoolZone].ToString();

            //uiUpperLimit[3] = t2.UpWarning[PREF2.Get.ExitZoneIndex].ToString();
            //uiLowerLimit[3] = t2.LoWarning[PREF2.Get.ExitZoneIndex].ToString();

            uiUpperLimit[0] = WD.Get.TmpWrnUcls[0].ToString();
            uiUpperLimit[1] = WD.Get.TmpWrnUcls[PREF.Get().IdxEntryZone].ToString();
            uiUpperLimit[2] = WD.Get.TmpWrnUcls[PREF.Get().IdxCoolZone].ToString();

            uiLowerLimit[0] = WD.Get.TmpWrnLcls[0].ToString();
            uiLowerLimit[1] = WD.Get.TmpWrnLcls[PREF.Get().IdxEntryZone].ToString();
            uiLowerLimit[2] = WD.Get.TmpWrnLcls[PREF.Get().IdxCoolZone].ToString();

            if (PREF2.Get.UseExitZone)
            {
                uiUpperLimit[3] = WD.Get.TmpWrnUcls[PREF2.Get.IndexExitZone].ToString();
                uiLowerLimit[3] = WD.Get.TmpWrnLcls[PREF2.Get.IndexExitZone].ToString();
            }

            // --------------------------------------------------

            textCVsHi.Text = main.ConveyorSpeedLimits[0].ToString();
            textCVsLo.Text = main.ConveyorSpeedLimits[1].ToString();

            textOXYUpper.Text = $"{main.AirLimits[0]}";
            textOXYLower.Text = $"{main.AirLimits[1]}";

            textInvHi.Text = main.InvertLimits[0].ToString();
            textInvLo.Text = main.InvertLimits[1].ToString();

            uiTxt_PcbDropTime.SetValue(PV.Get.D1300PcbDropErrorDelayTime);

            uiTxt_PcbStopSv.SetMin = PREF.Get().SetPcbStopLowerLimit;
            uiTxt_PcbStopSv.SetMax = PREF.Get().SetPcbStopUpperLimit;
            uiTxt_PcbStopSv.SetValue(PV.Get.D286PcbStopErrorCheckTime);

            LblPopItem.Visible = PREF.Get().SetUseScanner;
        }

        private void ChangeLanguage()
        {
            this.Text = Langs.MENU_ENVIRONMENT_ALARM_LEVEL_SETUP;

            LblAlarmItem.Text = Langs.ALARM_LELVEL_SETUP_ALARM;
            LblLevelItem.Text = Langs.ALARM_LELVEL_SETUP_LEVEL;
            LblLampItem.Text = Langs.ALARM_LELVEL_SETUP_LAMP;
            lblOptionColumn.Text = Langs.ALARM_LELVEL_SETUP_OPTION;
            LblStatusItem.Text = Langs.ALARM_LELVEL_SETUP_STATUS;

            uiGbx_statusLegend.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND;

            labelLevel1.Text = Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_DISABLE;
            labelLevel2.Text = Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_NOTIFY;
            labelLevel3.Text = Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_WARNING;
            labelLevel4.Text = Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_CRITICAL_WARNING;
            labelLevel5.Text = Langs.ALARM_LEVEL_SETUP_LEVEL_ITEMS_CRITICAL_ALARM;

            labelShowMessage1.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_SHOW_MESSAGE;
            labelShowMessage2.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_SHOW_MESSAGE;
            labelShowMessage3.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_SHOW_MESSAGE;
            labelShowMessage4.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_SHOW_MESSAGE;

            labelBuzzer1.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_BUZZER;
            labelBuzzer2.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_BUZZER;
            labelBuzzer3.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_BUZZER;

            labelHeaterStop1.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_HEATER_STOP;
            labelHeaterStop2.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_HEATER_STOP;

            labelConveyorStop.Text = Langs.ALARM_LELVEL_SETUP_STATUS_LEGEND_CONVEYOR_STOP;

            label27.Text = Langs.ALARM_LELVEL_SETUP_HIGH;
            label28.Text = Langs.ALARM_LELVEL_SETUP_LOW;
            label30.Text = Langs.ALARM_LELVEL_SETUP_HIGH;
            label29.Text = Langs.ALARM_LELVEL_SETUP_LOW;
            label32.Text = Langs.ALARM_LELVEL_SETUP_HIGH;
            label31.Text = Langs.ALARM_LELVEL_SETUP_LOW;

            label1.Text = Langs.PCB_DROP_DELAY_TIME;
            uiBtn_default.Text = Langs.ALARM_LELVEL_SETUP_DEFALUT;
            uiBtn_apply.Text = Langs.BUTTON_OK;
            uiBtn_cancel.Text = Langs.BUTTON_CANCEL;
            LblSmemaITem.Text = Langs.ALARM_LELVEL_SETUP_SMEMA;

            uiUpperLimit.SetNames(Langs.TmpWarnHeat, Langs.TmpWarnEnt, Langs.TmpWarnCool, Langs.TmpWarnExit);
            uiLowerLimit.SetNames(Langs.TmpWarnHeat, Langs.TmpWarnEnt, Langs.TmpWarnCool, Langs.TmpWarnExit);
        }

        private void Apply()
        {
            if (uiTxt_PcbDropTime.HasError)
            {
                MessageBox.Show(Langs.MESSAGE_SET_VALUE_IS_INCORRECT_PLEASE_RE_ENTER, "TSM_Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                uiTxt_PcbDropTime.Focus();
                uiTxt_PcbDropTime.SelectAll();
                return;
            }
            if (uiTxt_PcbStopSv.HasError)
            {
                MessageBox.Show(Langs.MESSAGE_SET_VALUE_IS_INCORRECT_PLEASE_RE_ENTER, "TSM_Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                uiTxt_PcbStopSv.Focus();
                uiTxt_PcbStopSv.SelectAll();
                return;
            }

            // remove. 190326. kmh.
            //var v232 = PREF.Get().useTmpWithDecimalPoint ?
            //    (uiTbx_UpTmpErr.Text.ToInt() * 10).ToHex() + (uiTbx_LoTmpErr.Text.ToInt() * 10).ToHex() :
            //    uiTbx_UpTmpErr.Text.ToInt().ToHex() + uiTbx_LoTmpErr.Text.ToInt().ToHex();
            var v166 = textInvHi.Text.ToInt().ToHex() + textInvLo.Text.ToInt().ToHex() + (textCVsHi.Text.ToDouble() * 10).ToHex() + (textCVsLo.Text.ToDouble() * 10).ToHex();
            var v149 = PREF.Get().OPT_UseFloatPointForN2 ?
                PREF2.Get.OPT_UseYokokawaN2Controller ?
                textOXYUpper.Text.ToInt().ToHex() + textOXYLower.Text.ToInt().ToHex() :
                (textOXYUpper.Text.ToFloat() * 10f).ToHex() + (textOXYLower.Text.ToFloat() * 10f).ToHex() :
                textOXYUpper.Text.ToInt().ToHex() + textOXYLower.Text.ToInt().ToHex();
            //var alarmChanged = PV.Get.D39Writeonly.SetBit(1);
            var alarmChanged = PLC.Get[DM.D39_SettingChanged].SetBit(1);

            var levels = GetAlarmLevels();
            var smema = SetAlarmSettings_SMEMA();

            PV.Get.PcbInputWaitTime_Sec = (int)txtPcbWaitTime.Value;
            var d1242 = PV.Get.PcbInputWaitTime_Sec.ToHex();

            SetAlarmSettings_POP();

            WriteToPLC(v166, v149, alarmChanged.ToHex(), levels, smema, d1242);



            StartClosingTimer();
        }

        private void StartClosingTimer()
        {
            Cursor = Cursors.WaitCursor;

            uiBtn_apply.Text = Langs.TRANSFERRING_DATA;
            uiBtn_apply.ForeColor = Color.Red;
            uiBtn_apply.Click -= uiBtn_Apply_Click;

            var count = 0;
            var timer = new System.Timers.Timer(500);
            timer.AutoReset = false;
            timer.Elapsed += (s, e) =>
            {
                if (_Main._plcPort.IsEmptyWriteCommands() || count > 20)
                {
                    Invoke(new Action(() =>
                    {
                        Applied?.Invoke(this);

                        AlarmSettingChanged?.Invoke(this);
                        _Main.AutoSaveSettings();

                        Close();
                        Dispose();
                    }));
                }
                else
                {
                    count++;
                    timer.Start();
                }
            };
            timer.Start();
        }

        private string GetAlarmLevels()
        {
            var levels = "";
            var others = 0;
            for (int i = 0; i < OLD_ALARM_COUNT; i++)
            {
                if (i == 13) others = uiAlarmSettings[Main.SCANNER_ERROR].GetNewLevelValues();         //스캐너에러 레벨
                else if (i == 14) others = uiAlarmSettings[Main.SCANNER_ERROR].GetNewLampValues();     //스캐너에러 경광등
                else if (i == 15) others = uiAlarmSettings[Main.RPPM_ERROR].GetNewLampValues();        //RPPM 경광등
                else if (i == 16) others = uiAlarmSettings[Main.MOTOR_STOP_ERROR].GetNewLampValues();  //모터정지 경광등
                else if (i == 17) others = uiAlarmSettings[Main.RPPM_ERROR].GetNewLevelValues();       //RPPM 에러 레벨
                else if (i == 18) others = uiAlarmSettings[Main.MOTOR_STOP_ERROR].GetNewLevelValues(); //모터정지 에러 레벨
                else others = 0;

                levels += uiAlarmSettings[Main.GetAlarmLevelIndex(i)].GetLevelValues(others);
            }

            return levels;
        }

        private string SetAlarmSettings_SMEMA()
        {
            var smema = "";
            for (int i = 0; i < ALARM_COUNT + COUNT_NEW_ALARM_SETTINGS; i++)
            {
                smema += uiAlarmSettings[i].GetSmemaValues();
            }

            return smema;
        }

        private void SetAlarmSettings_POP()
        {
            for (int i = 0; i < ALARM_COUNT + COUNT_NEW_ALARM_SETTINGS; i++)
            {
                _Main.SetPopEnabledOfAlarmLevelSettings(i, uiAlarmSettings[i].POP);
            }
        }

        private void WriteToPLC(string d166, string d149, string d39, string d180_19ch, string d5401, string d1242)
        {
            var d1300 = uiTxt_PcbDropTime.GetIntValue().ToHex();
            var d286 = uiTxt_PcbStopSv.GetIntValue().ToHex();

            var d1220 = GetAlarmLevels2();
            var d1303 = GetLevelsOfAlarms3();
            var d1259 = GetLevelsOfAlarms4();
            // 261107 jdh 알람5 추가
            var d1283 = GetLevelsOfAlarms5();

            // 261107 jdh 알람5 추가
            var plc = new Dictionary<DM, string>
            {
                { DM.D180_19CH_SV_ALARM_LV,            d180_19ch },
                { DM.D166_SV_AL_BMS_UPPER_LIMIT,       d166 },
                { DM.D149_SV_AL_N2_UPPER_LIMIT,        d149 },
                { DM.D1300_SV_DELAY_TIME_PCB_DROP,     d1300 },
                { DM.D404_SV_AL_O2Alarm1Set,           0x0001.ToHex() },
                { DM.D286_SV_DELAY_TIME_PCB_STOP,      d286 },
                { DM.D5401_22CH_SV_SMEMA_SETTING,      d5401 },
                { DM.D1242_PcbInputWaitTime,           d1242 },
                { DM.D1220_12CH_AlarmLevels2,          d1220 },
                { DM.D1303_16CH_AlarmLevels3,          d1303 },
                { DM.D1259_16CH_AlarmLevels4,          d1259 },
                { DM.D1283_16CH_AlarmLevels5,          d1283 },
            };


            Data.Temperature1 t1 = Data.Temperature1.Get();
            if (!PREF.Get().useEachTmpAlarm)
            {

                t1.LoError = Convert.ToInt32(uiTbx_LoTmpErr.Text);
                t1.UpError = Convert.ToInt32(uiTbx_UpTmpErr.Text);
                t1.LoWarning = LoTmpWrn;
                t1.UpWarning = UpTmpWrn;

                Data.DecimalPointable pointable = Data.DecimalPointable.Get();
                plc.Add(DM.D232_SV_AL_TMP_UPPER_ERROR, ((int)pointable.MultiplyTen(t1.UpError)).ToHex());
                plc.Add(DM.D233_SV_AL_TMP_LOWER_ERROR, ((int)pointable.MultiplyTen(t1.LoError)).ToHex());

                plc.Add(DM.D170_SV_AL_TMP_UPPER_WARNING, ((int)pointable.MultiplyTen(t1.UpWarning)).ToHex());
                plc.Add(DM.D171_SV_AL_TMP_LOWER_WARNING, ((int)pointable.MultiplyTen(t1.LoWarning)).ToHex());
                Debugs.Get.MMI.Info($"상한 온도 경고 범위 | {t1.UpWarning} || 하한 온도 경고 범위 | {t1.LoWarning}");
            }
            else
            {
                WD.Get.ClearTmpWrns();

                for (int idx = 0; idx < PREF.Get().NumHeatZone; idx++)
                {
                    WD.Get.TmpWrnLcls[idx] = uiLowerLimit[0].ToInt();
                    WD.Get.TmpWrnUcls[idx] = uiUpperLimit[0].ToInt();
                }
                if (PREF.Get().SetFrontZoneUse)
                {
                    WD.Get.TmpWrnLcls[PREF.Get().IdxEntryZone] = uiLowerLimit[1].ToInt();
                    WD.Get.TmpWrnUcls[PREF.Get().IdxEntryZone] = uiUpperLimit[1].ToInt();
                }
                if (PREF.Get().Options_OnlyUse1stCoolZone)
                {
                    WD.Get.TmpWrnLcls[PREF.Get().IdxCoolZone] = uiLowerLimit[2].ToInt();
                    WD.Get.TmpWrnUcls[PREF.Get().IdxCoolZone] = uiUpperLimit[2].ToInt();
                }
                else
                {
                    for (int idx = 0; idx < PREF.Get().NumCoolZone; idx++)
                    {
                        WD.Get.TmpWrnLcls[idx + PREF.Get().IdxCoolZone] = uiLowerLimit[2].ToInt();
                        WD.Get.TmpWrnUcls[idx + PREF.Get().IdxCoolZone] = uiUpperLimit[2].ToInt();
                    }
                }
                if (PREF2.Get.UseExitZone)
                {
                    WD.Get.TmpWrnLcls[PREF2.Get.IndexExitZone] = uiLowerLimit[3].ToInt();
                    WD.Get.TmpWrnUcls[PREF2.Get.IndexExitZone] = uiUpperLimit[3].ToInt();
                }


                var uclWrn = new float[32];
                var lclWrn = new float[32];
                for (int i = 0; i < 32; i++)
                {
                    uclWrn[i] = WD.Get.GetTmpWrnUcl4Plc(i);
                    lclWrn[i] = WD.Get.GetTmpWrnLcl4Plc(i);
                }

                var uclWrnList = uclWrn.Select(x => x.ToHex()).ToArray().Join("");
                var lclWrnList = lclWrn.Select(x => x.ToHex()).ToArray().Join("");

                plc.Add(DM.D2350_16CH_SV_TMP_UPPER_WARNING_EX, uclWrnList.Substring(00, 64));
                plc.Add(DM.D2366_16CH_SV_TMP_UPPER_WARNING_EX, uclWrnList.Substring(64, 64));

                plc.Add(DM.D2450_16CH_SV_TMP_LOWER_WARNING_EX, lclWrnList.Substring(00, 64));
                plc.Add(DM.D2466_16CH_SV_TMP_LOWER_WARNING_EX, lclWrnList.Substring(64, 64));

                Debugs.Get.MMI.Info(
                    $"온도 경고 범위 설정 변경." +
                    $"\r\n{uclWrn.ToJson()}" +
                    $"\r\n{lclWrn.ToJson()}");
            }
            _Main?._plcPort?.Write(plc);
            _Main?._plcPort?.Write(DM.D39_SettingChanged, d39);
            WD.Set();
        }

        private void ShowEachTmpErr(bool bShow)
        {
            uiTbx_LoTmpErr.Visible = !bShow;
            uiTbx_UpTmpErr.Visible = !bShow;

            uiLbl_UnitOfLoTmpErr.Visible = !bShow;
            uiLbl_UnitOfUpTmpErr.Visible = !bShow;
        }

        private void ShowEachTmpWrn(bool bShow)
        {
            uiTbx_LoTmpWrn.Visible = !bShow;
            uiTbx_UpTmpWrn.Visible = !bShow;

            uiLbl_UnitOfLoTmpWrn.Visible = !bShow;
            uiLbl_UnitOfUpTmpWrn.Visible = !bShow;

            uiUpperLimit.Visible = bShow;
            uiLowerLimit.Visible = bShow;
        }

        private void DeployEachTmpWrn()
        {
            uiUpperLimit.Location = uiTbx_UpTmpWrn.Location;
            uiLowerLimit.Location = uiTbx_LoTmpWrn.Location;
        }

        #region Alarm 2

        private void InitializeAlarmLevels2(Main main, bool comboEnabled)
        {
            if (PREF2.Get.UseAlarmLevels2)
            {
                for (int i = PV.Get.IndexAlarmLevels2; i < PV.Get.IndexAlarmLevels2 + 12; i++)
                {
                    uiAlarmSettings[i] = new AlarmLevelControl();
                    uiAlarmSettings[i].BorderStyle = BorderStyle.FixedSingle;
                    uiAlarmSettings[i].Margin = new Padding(0);
                    uiAlarmSettings[i].Name = $"alarmControl{i + 1}";
                    uiAlarmSettings[i].Padding = new Padding(1, 0, 1, 0);
                    uiAlarmSettings[i].POP = false;
                    uiAlarmSettings[i].Size = new Size(LblPopItem.Right - LblAlarmItem.Left, 28);
                    uiAlarmSettings[i].Location = new Point(uiAlarmSettings[i - 1].Left, uiAlarmSettings[i - 1].Bottom);
                    uiAlarmSettings[i].SMEMA = false;
                    uiAlarmSettings[i].TabIndex = 26 + i;

                    uiAlarmSettings[i].SetAlarm(comboEnabled, PREF.Get().SetUseScanner, main.AlarmLevels[i], false);

                    uiPnl_alarmLevelControls.Controls.Add(uiAlarmSettings[i]);
                }
            }
        }

        private void SetDefaultAlarmLevels2()
        {
            if (PREF2.Get.UseAlarmLevels2)
            {
                uiAlarmSettings[22].Values(3, false, false, true, false, false);
                uiAlarmSettings[23].Values(3, false, false, true, false, false);
                uiAlarmSettings[24].Values(3, false, false, true, false, false);
                uiAlarmSettings[25].Values(3, false, false, true, false, false);
                uiAlarmSettings[26].Values(2, false, false, true, false, false);
                uiAlarmSettings[27].Values(2, false, false, true, false, false);
                uiAlarmSettings[28].Values(3, false, false, true, false, false);
                uiAlarmSettings[29].Values(2, false, false, true, false, false);
                uiAlarmSettings[30].Values(2, false, false, true, false, false);
                uiAlarmSettings[31].Values(2, false, false, true, false, false);
                uiAlarmSettings[32].Values(3, false, false, true, false, false);
                uiAlarmSettings[33].Values(2, false, false, true, false, false);
            }
        }

        private string GetAlarmLevels2()
        {
            var d1220 = "";

            if (PREF2.Get.UseAlarmLevels2)
            {
                for (int i = PV.Get.IndexAlarmLevels2; i < PV.Get.IndexAlarmLevels2 + 12; i++)
                {
                    d1220 += uiAlarmSettings[i].GetLevelValueOfAlarms4();
                }
            }

            return d1220;
        }

        #endregion

        #region Alarm 3

        private void InitializeAlarms3(Main main, bool comboEnabled)
        {
            for (int i = PV.Get.IndexLevelsOfAlarms3; i < PV.Get.IndexLevelsOfAlarms3 + 16; i++)
            {
                uiAlarmSettings[i] = new AlarmLevelControl();
                uiAlarmSettings[i].BorderStyle = BorderStyle.FixedSingle;
                uiAlarmSettings[i].Margin = new Padding(0);
                uiAlarmSettings[i].Name = $"alarmControl{i + 1}";
                uiAlarmSettings[i].Padding = new Padding(1, 0, 1, 0);
                uiAlarmSettings[i].POP = false;
                uiAlarmSettings[i].Size = new Size(LblPopItem.Right - LblAlarmItem.Left, 28);
                uiAlarmSettings[i].Location = new Point(uiAlarmSettings[i - 1].Left, uiAlarmSettings[i - 1].Bottom);
                uiAlarmSettings[i].SMEMA = false;
                uiAlarmSettings[i].TabIndex = 26 + i;

                uiAlarmSettings[i].SetAlarm(comboEnabled, PREF.Get().SetUseScanner, main.AlarmLevels[i], false);

                uiPnl_alarmLevelControls.Controls.Add(uiAlarmSettings[i]);
            }
        }

        private void SetDefaultOfAlarms3()
        {
            for (int i = PV.Get.IndexLevelsOfAlarms3; i < PV.Get.IndexLevelsOfAlarms3 + 16; i++)
            {
                uiAlarmSettings[i].Values(0, false, false, true, false, false);
            }
        }

        private string GetLevelsOfAlarms3()
        {
            var d1303 = "";
            for (int i = PV.Get.IndexLevelsOfAlarms3; i < PV.Get.IndexLevelsOfAlarms3 + 16; i++)
            {
                d1303 += uiAlarmSettings[i].GetLevelValueOfAlarms4();
            }

            return d1303;
        }

        #endregion

        #region Alarms4

        private void InitializeAlarms4(Main main, bool comboEnabled)
        {
            // [ALARMS4]
            for (int i = PV.Get.IndexLevelsOfAlarms4; i < PV.Get.IndexLevelsOfAlarms4 + 16; i++)
            {
                uiAlarmSettings[i] = new AlarmLevelControl();
                uiAlarmSettings[i].BorderStyle = BorderStyle.FixedSingle;
                uiAlarmSettings[i].Margin = new Padding(0);
                uiAlarmSettings[i].Name = $"alarmControl{i + 1}";
                uiAlarmSettings[i].Padding = new Padding(1, 0, 1, 0);
                uiAlarmSettings[i].POP = false;
                uiAlarmSettings[i].Size = new Size(LblPopItem.Right - LblAlarmItem.Left, 28);
                uiAlarmSettings[i].Location = new Point(uiAlarmSettings[i - 1].Left, uiAlarmSettings[i - 1].Bottom);
                uiAlarmSettings[i].SMEMA = false;
                uiAlarmSettings[i].TabIndex = 26 + i;

                //if (i == 40)
                //    uiAlarmSettings[i].SetAlarm(comboEnabled, PREF.Get().SetUseScanner, main.AlarmLevels[i], false);
                //else
                //    uiAlarmSettings[i].SetAlarm(comboEnabled, PREF.Get().SetUseScanner, main.AlarmLevels[i], false);

                uiAlarmSettings[i].SetAlarm(comboEnabled, PREF.Get().SetUseScanner, main.AlarmLevels[i], false);

                uiPnl_alarmLevelControls.Controls.Add(uiAlarmSettings[i]);
            }
        }

        private void SetDefaultOfAlarms4()
        {
            for (int i = PV.Get.IndexLevelsOfAlarms4; i < PV.Get.IndexLevelsOfAlarms4 + 16; i++)
            {
                //온도 안정화 지연 에러 경고
                if (i == 40)
                    uiAlarmSettings[i].Values(2, false, false, true, false, false);
                else
                    uiAlarmSettings[i].Values(0, false, false, true, false, false);
            }
        }

        private string GetLevelsOfAlarms4()
        {
            var d1259 = "";
            for (int i = PV.Get.IndexLevelsOfAlarms4; i < PV.Get.IndexLevelsOfAlarms4 + 16; i++)
            {
                d1259 += uiAlarmSettings[i].GetLevelValueOfAlarms4();
            }

            return d1259;
        }

        #endregion


        #region Alarms5

        private void InitializeAlarms5(Main main, bool comboEnabled)
        {
            // [ALARMS4]
            for (int i = PV.Get.IndexLevelsOfAlarms5; i < PV.Get.IndexLevelsOfAlarms5 + 16; i++)
            {
                uiAlarmSettings[i] = new AlarmLevelControl();
                uiAlarmSettings[i].BorderStyle = BorderStyle.FixedSingle;
                uiAlarmSettings[i].Margin = new Padding(0);
                uiAlarmSettings[i].Name = $"alarmControl{i + 1}";
                uiAlarmSettings[i].Padding = new Padding(1, 0, 1, 0);
                uiAlarmSettings[i].POP = false;
                uiAlarmSettings[i].Size = new Size(LblPopItem.Right - LblAlarmItem.Left, 28);
                uiAlarmSettings[i].Location = new Point(uiAlarmSettings[i - 1].Left, uiAlarmSettings[i - 1].Bottom);
                uiAlarmSettings[i].SMEMA = false;
                uiAlarmSettings[i].TabIndex = 26 + i;

                uiAlarmSettings[i].SetAlarm(comboEnabled, PREF.Get().SetUseScanner, main.AlarmLevels[i], false);

                uiPnl_alarmLevelControls.Controls.Add(uiAlarmSettings[i]);
            }
        }

        private void SetDefaultOfAlarms5()
        {
            for (int i = PV.Get.IndexLevelsOfAlarms5; i < PV.Get.IndexLevelsOfAlarms5 + 16; i++)
            {
                uiAlarmSettings[i].Values(0, false, false, true, false, false);
            }
        }

        private string GetLevelsOfAlarms5()
        {
            var d1259 = "";
            for (int i = PV.Get.IndexLevelsOfAlarms5; i < PV.Get.IndexLevelsOfAlarms5 + 16; i++)
            {
                d1259 += uiAlarmSettings[i].GetLevelValueOfAlarms4();
            }

            return d1259;
        }

        #endregion
    }
}
