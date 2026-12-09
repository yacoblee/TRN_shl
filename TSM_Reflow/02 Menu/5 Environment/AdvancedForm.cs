using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Windows.Forms;

using TSM_Reflow.Controls;

using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class AdvancedForm : Form
    {
        public event TEvent Applied;
        public event Action BtnEditSleep1Clicked;
        public event Action BtnEditSleep2Clicked;

        private const int VOLTAGE_FACTOR = 400;
        private const int PALS_MAX = 590;
        private Main main;

        private Timer closeTimer;
        private int closeCount;

        private bool _isTcCalibReady = false;
        private bool _isN2CalibReady = false;

        private bool IsReadyCalibration;

        /**************************************************************************/

        public AdvancedForm(Main main)
        {
            InitializeComponent();

            this.main = main;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                //if( keyData == (Keys.Enter) )
                //{
                //    ApplySetting();
                //    return true;
                //}
                //if( keyData == (Keys.Escape) )
                //{
                //    this.Close();
                //    this.Dispose();
                //    return true;
                //}
                //else if( keyData == (Keys.F1) )
                //{
                //    Main.ShowDialog_Help( 5 );
                //}
            }
            return ret;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            InitializeUI(main);

            InitializeCloseTimer(main);

            LblDistancePerRotation.Visible = PREF2.Get.NewPcbDropSettingsUsed;
            TxtDistancePerRotation.Visible = PREF2.Get.NewPcbDropSettingsUsed;
            Label28.Visible = PREF2.Get.NewPcbDropSettingsUsed;

            LblPulsePerRotation.Visible = PREF2.Get.NewPcbDropSettingsUsed;
            TxtPulsePerRotation.Visible = PREF2.Get.NewPcbDropSettingsUsed;
            Label27.Visible = PREF2.Get.NewPcbDropSettingsUsed;

            // 261008 jdh 삼성전자 온양 흡입형 리플로우 설정창에서 순차기동 옵션 설정 못하게 하는 기능 추가
            customPanel3.Enabled = !PREF2.Get.LockSequentialStartupSetting;
        }

        private void FrmAdvancedSettings_Shown(object sender, EventArgs e)
        {
            #region Set Languages
            this.Text = Langs.MENU_ENVIRONMENT_ADVANCE;

            label_Setup_TabN2Air_Info_N2BlockTime.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_AIR_INFO_N2_BLOCK_TIME;
            uiChkUseN2Block.Text = Langs.USE;
            TabControl_Advance_AutoStopTime.Text = Langs.ADVANCE_AUTO_STOP_TIME + " / " + Langs.ADVANCE_PARTIAL + " / " + Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_AIR_INFO_N2_BLOCK_TIME;
            TabControl_Advance_ReservStart.Text = Langs.ADVANCE_RESERV;
            TabControl_Advance_HeaterStop.Text = Langs.ADVANCE_HEATER_STOP;
            TabControl_Advance_DropOffsetEtc.Text = Langs.ADVANCE_DROP_OFFSET_OTHERS;

            label_Advance_TabAutoStopTime_AutoStopTime.Text = Langs.ADVANCE_AUTO_STOP_TIME;
            label_Advance_TabAutoStopTime_Notice.Text = Langs.ADVANCE_AUTO_STOP_TIME_NOTICE;
            label_Advance_TabAutoStopTime_Partial.Text = Langs.ADVANCE_PARTIAL;
            label_Advance_TabAutoStopTime_Partial_Partial.Text = Langs.ADVANCE_PARTIAL;
            checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Text = Langs.USE;
            label_Advance_TabAutoStopTime_Partial_PartialStep.Text = Langs.ADVANCE_PARTIAL_STEP_SELECTE;
            button_Advance_TabAutoStopTime_Partial_ChangePartial.Text = Langs.ADVANCE_PARTIAL_BUTTON_CHANGE;

            label_Advance_TabReservStart_ReservStart.Text = Langs.ADVANCE_RESERV;
            label_Advance_TabReservStart_DayOfWeek.Text = Langs.ADVANCE_RESERV_WEEK;
            label_Advance_TabReservStart_Time.Text = Langs.ADVANCE_RESERV_TIME;
            button_Advance_TabReservStart_Sunday.Text = Langs.ADVANCE_RESERV_SUNDAY;
            button_Advance_TabReservStart_Monday.Text = Langs.ADVANCE_RESERV_MONDAY;
            button_Advance_TabReservStart_Tuesday.Text = Langs.ADVANCE_RESERV_TUESDAY;
            button_Advance_TabReservStart_Wednesday.Text = Langs.ADVANCE_RESERV_WEDNESDAY;
            button_Advance_TabReservStart_Thursday.Text = Langs.ADVANCE_RESERV_THURSDAY;
            button_Advance_TabReservStart_Friday.Text = Langs.ADVANCE_RESERV_FRIDAY;
            button_Advance_TabReservStart_Saterday.Text = Langs.ADVANCE_RESERV_SATURDAY;
            label_Advance_TabReservStart_Notice.Text = Langs.ADVANCE_RESERV_NOTICE;

            label_TabHeaterStop_HeaterStopSetting.Text = Langs.ADVANCE_HEATER_STOP;
            label_TabHeaterStop_PcbDropTime.Text = Langs.ADVANCE_HEATER_STOP_PCB_DROP_TIME;
            label_TabHeaterStop_HeaterStopSetting_Notice.Text = Langs.ADVANCE_HEATER_STOP_PCB_DROP_TIME_NOTICE;
            label_TabHeaterStop_TempLimitTime.Text = Langs.ADVANCE_HEATER_STOP_TEMP_LIMIT_TIME;
            label_TabHeaterStop_TempLimitTime_Notice.Text = Langs.ADVANCE_HEATER_STOP_TEMP_LIMIT_TIME_NOTICE;


            label_Advance_DropOffsetEtc_SensorPeriod.Text = Langs.ADVANCE_DROP_OFFSET_OTHERS_SENSOR_PERIOD_SETTING;

            LblConveyorLength.Text = Langs.LblConveyorLength;
            LblDistancePerRotation.Text = Langs.LblDistancePerRotation;
            LblPulsePerRotation.Text = Langs.LblPulsePerRotation;

            LblCvwSettings.Text = Langs.LblCvwSettings;

            LblCvwOffset.Text = Langs.LblCvwOffset;
            LblCvwTolerance.Text = Langs.LblCvwTolerance;

            LblAcwOffset.Text = Langs.LblAcwOffset;
            LblAcwTolerance.Text = Langs.LblAcwTolerance;

            label_Advance_DropOffsetEtc_OtherSetting.Text = Langs.ADVANCE_DROP_OFFSET_OTHERS_SETTING;
            label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.Text = Langs.ADVANCE_DROP_OFFSET_OTHERS_SETTING_CVBUZZER;
            checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Text = Langs.USE;
            label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.Text = Langs.ADVANCE_DROP_OFFSET_OTHERS_SETTING_COVERBUZZER;
            label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Text = Langs.USE;

            label7.Text = Langs.ADVANCE_QUICK_CHARGE;
            checkQuickCharge.Text = Langs.USE;

            LblStabilizationTime.Text = Langs.STABILIZATION_TIME;
            ChkUseStabilizationTime.Text = Langs.USE;

            labelAutoLogout.Text = Langs.AUTO_LOGOUT_TIME_SETTING;

            btnAccept.Text = Langs.BUTTON_OK;
            btnCancel.Text = Langs.BUTTON_CANCEL;

            tabPage1.Text = Langs.ADVANCE_CALIBRATION;
            uiBtnTCCalibStart.Text = Langs.ADVANCE_START;
            uiBtnTCCalibStop.Text = Langs.ADVANCE_STOP;
            uiBtnN2CalibStart.Text = Langs.ADVANCE_START;
            uiBtnN2CalibStop.Text = Langs.ADVANCE_STOP;
            label8.Text = Langs.ADVANCE_TEMPERATURE;
            label5.Text = Langs.ADVANCE_N2;

            //labelCalibrationNotice.Text = "준비중입니다. 잠시만 기다리시기 바랍니다.";
            labelCalibrationNotice1.Text = Langs.MESSAGE_NOTE_OXYGEN_AND_THERMOMETER_CALIBRATION_CONCURRENT_OPERATIONS + " " + Langs.MESSAGE_PLEASE_COMPLETE_OR_STOP_BY_AFTER_WORK_ONE_DEVICE;
            LblTemperatureStabilizationDelayCheckTime.Text = Langs.LblTemperatureStabilizationDelayCheckTime;
            #endregion

            SetLanguage_SleepMode();
            RPMS_SetLanguage();
            HO_SetLanguage();

            UpdateUI_SleepMode();
            RPMS_InitUI();
            RPMS_UpdateUI();
            HO_UpdateUI();

            HideTabSleepMode(!PREF2.Get.SleepModeEnabled);
            RPMS_HideTab(!PREF2.Get.UseRPMS);
            HO_HideTab(!PREF2.Get.HO_Enabled);

            TxtStandbyDelayCheckTime.Decimal = PREF2.Get.TemperatureStabilizationDelayCheckTimeMinutes;

            // TabSMEMA
            NumActiveDurationOfBwdBA0.Value = PREF2.Get.ActiveDurationsOfBwdBA[0];
            NumActiveDurationOfBwdBA1.Value = PREF2.Get.ActiveDurationsOfBwdBA[1];
            NumActiveDurationOfBwdBA2.Value = PREF2.Get.ActiveDurationsOfBwdBA[2];
            NumActiveDurationOfBwdBA3.Value = PREF2.Get.ActiveDurationsOfBwdBA[3];
        }

        /**************************************************************************/

        private void FocusLost(object sender, EventArgs e)
        {
            var box = (TextBox)sender;
            box.Text = TimeToIntString(box.Text);
        }

        private void BtnAccept_Click(object sender, EventArgs e)
        {
            if (PREF2.Get.IsSamsungMedison && SamsungMedison.CFG.Get.Enabled)
            {
                if (!PREF.Get().Users.ContainsKey("Manager"))
                {
                    MsgBox2.ShowDialog(this, "Error", Langs.ThereIsNoID, TsmLangs.OK);
                    return;
                }
                var dlg = new IdCheckDialog(PREF.Get().Users["Manager"]);
                var res = dlg.ShowDialog(this);
                if (res == DialogResult.Cancel)
                {
                    return;
                }
            }

            if (!ApplySettings_SleepMode())
                return;

            RPMS_ApplySettings();
            HO_ApplySettings();
            ApplySetting();

            PREF2.Get.TemperatureStabilizationDelayCheckTimeMinutes = TxtStandbyDelayCheckTime.Decimal.ToInt();
            PREF2.Set();
        }

        private void uiBtn_SundayOn_Click(object sender, EventArgs e)
        {
            textSUN.ReadOnly = !textSUN.ReadOnly;
            button_Advance_TabReservStart_Sunday.BackColor = textSUN.ReadOnly ? Color.Gray : Color.Green;
        }

        private void uiBtn_MondayOn_Click(object sender, EventArgs e)
        {
            textMON.ReadOnly = !textMON.ReadOnly;
            button_Advance_TabReservStart_Monday.BackColor = textMON.ReadOnly ? Color.Gray : Color.Green;
        }

        private void uiBtn_TuesdayOn_Click(object sender, EventArgs e)
        {
            textTUE.ReadOnly = !textTUE.ReadOnly;
            button_Advance_TabReservStart_Tuesday.BackColor = textTUE.ReadOnly ? Color.Gray : Color.Green;
        }

        private void uiBtn_WednesdayOn_Click(object sender, EventArgs e)
        {
            textWED.ReadOnly = !textWED.ReadOnly;
            button_Advance_TabReservStart_Wednesday.BackColor = textWED.ReadOnly ? Color.Gray : Color.Green;
        }

        private void uiBtn_ThursdayOn_Click(object sender, EventArgs e)
        {
            textTHU.ReadOnly = !textTHU.ReadOnly;
            button_Advance_TabReservStart_Thursday.BackColor = textTHU.ReadOnly ? Color.Gray : Color.Green;
        }

        private void uiBtn_FridayOn_Click(object sender, EventArgs e)
        {
            textFRI.ReadOnly = !textFRI.ReadOnly;
            button_Advance_TabReservStart_Friday.BackColor = textFRI.ReadOnly ? Color.Gray : Color.Green;
        }

        private void uiBtn_SaturdayOn_Click(object sender, EventArgs e)
        {
            textSAT.ReadOnly = !textSAT.ReadOnly;
            button_Advance_TabReservStart_Saterday.BackColor = textSAT.ReadOnly ? Color.Gray : Color.Green;
        }

        private void radioPDT_CheckedChanged(object sender, EventArgs e)
        {
            textPcbDropTime.ReadOnly = !radioPDTOn.Checked;
        }

        private void radioTLT_CheckedChanged(object sender, EventArgs e)
        {
            textTempLimitTime.ReadOnly = !radioTLTOn.Checked;
        }

        private void Text_KeyUp(object sender, KeyEventArgs e)
        {
            //SetApplyButtonEnabled();
        }

        private void checkPartial_CheckedChanged(object sender, EventArgs e)
        {
            combobox_Advance_TabAutoStopTime_Partial_PartialStep.Enabled = checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Checked;
            //comboPartial.SelectedIndex = Preference.Get().SetCurrentHeaterStep;
        }

        private void btnHeaterStep_Click(object sender, EventArgs e)
        {
            main.ShowPreferenceDialog(ConfigurationDialog.VISIBLE_HEATER_STEP);
        }

        private void InitializeCloseTimer(Main main)
        {
            closeTimer = new Timer();
            closeTimer.Interval = 500;
            closeTimer.Enabled = false;
            closeTimer.Tick += delegate
            {
                if (main._plcPort.IsEmptyWriteCommands())
                {
                    closeTimer.Enabled = false;
                    closeTimer.Dispose();
                    closeTimer = null;

                    main.AutoLogoutTimer_Start();
                    main.AutoSaveSettings();

                    OnApplied();

                    this.Close();
                    this.Dispose();
                }
                else
                {
                    closeCount++;
                }
            };
        }

        private void OnApplied()
        {
            Applied?.BeginInvoke(this, null, new AsyncCallback(AppliedCallback), null);
        }

        private void AppliedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void InitializeUI(Main main)
        {
            /*
                        int on = Utils.SetOff(main.exeFlag1, Utils.A00);
                        on = Utils.SetOff(on, Utils.A01);
                        on = Utils.SetOff(on, Utils.A02);
                        on = Utils.SetOff(on, Utils.A03);
                        main.nserial.OtherWriteActions(new int[] { (int)Utils.COMM_VALUE.gwExeFlag1, (int)Utils.COMM_VALUE.gwExeFlag1 },
                                                              new string[] { String.Format("{0:X4}", on), String.Format("{0:X4}", on) });
                         * */
            uiTxtN2BlockTime.SetMax = 60;
            uiTxtN2BlockTime.SetValue(PV.Get.D261N2BlockingTime/*this.main.N2BlockingTime */);

            this.button_Advance_TabReservStart_Thursday.BackColor = System.Drawing.Color.Green;
            this.button_Advance_TabReservStart_Thursday.ForeColor = System.Drawing.SystemColors.ButtonFace;

            int val = main.weekDayOn;
            textSUN.ReadOnly = !REF.IsOn(val, REF.B00);
            textMON.ReadOnly = !REF.IsOn(val, REF.B01);
            textTUE.ReadOnly = !REF.IsOn(val, REF.B02);
            textWED.ReadOnly = !REF.IsOn(val, REF.B03);
            textTHU.ReadOnly = !REF.IsOn(val, REF.B04);
            textFRI.ReadOnly = !REF.IsOn(val, REF.B05);
            textSAT.ReadOnly = !REF.IsOn(val, REF.B06);

            button_Advance_TabReservStart_Sunday.BackColor = textSUN.ReadOnly ? Color.Gray : Color.Green;
            button_Advance_TabReservStart_Monday.BackColor = textMON.ReadOnly ? Color.Gray : Color.Green;
            button_Advance_TabReservStart_Tuesday.BackColor = textTUE.ReadOnly ? Color.Gray : Color.Green;
            button_Advance_TabReservStart_Wednesday.BackColor = textWED.ReadOnly ? Color.Gray : Color.Green;
            button_Advance_TabReservStart_Thursday.BackColor = textTHU.ReadOnly ? Color.Gray : Color.Green;
            button_Advance_TabReservStart_Friday.BackColor = textFRI.ReadOnly ? Color.Gray : Color.Green;
            button_Advance_TabReservStart_Saterday.BackColor = textSAT.ReadOnly ? Color.Gray : Color.Green;

            textSUN.Text = IntToTimeString(main.weekOnTimes[0]);
            textMON.Text = IntToTimeString(main.weekOnTimes[1]);
            textTUE.Text = IntToTimeString(main.weekOnTimes[2]);
            textWED.Text = IntToTimeString(main.weekOnTimes[3]);
            textTHU.Text = IntToTimeString(main.weekOnTimes[4]);
            textFRI.Text = IntToTimeString(main.weekOnTimes[5]);
            textSAT.Text = IntToTimeString(main.weekOnTimes[6]);

            textAutoStopTime.SetValue(PREF.Get().SetASTime);

            combobox_Advance_TabAutoStopTime_Partial_PartialStep.Items.Clear();
            combobox_Advance_TabAutoStopTime_Partial_PartialStep.Items.Add(Langs.ADVANCE_PARTIAL_COMBO_2STEP);
            combobox_Advance_TabAutoStopTime_Partial_PartialStep.Items.Add(Langs.ADVANCE_PARTIAL_COMBO_3STEP);

            checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Checked = REF.IsOn(main._d42, REF.B05);
            combobox_Advance_TabAutoStopTime_Partial_PartialStep.Enabled = checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Checked;
            combobox_Advance_TabAutoStopTime_Partial_PartialStep.SelectedIndex = PREF.Get().SetCurrentHeaterStep;



            //checkScanner.Checked = main.UseBarcode; //PLC Memory

            label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Checked = !REF.IsOn(main._d42, REF.B03);
            checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Checked = !REF.IsOn(main._d42, REF.B02);
            radioTLTOn.Checked = !REF.IsOn(main._d42, REF.B01);
            radioPDTOn.Checked = !REF.IsOn(main._d42, REF.B00);
            radioTLTOff.Checked = !radioTLTOn.Checked;
            radioPDTOff.Checked = !radioPDTOn.Checked;

            textPcbDropTime.ReadOnly = !radioPDTOn.Checked;

            textPcbDropTime.SetValue(main._heaterStopTimeAfterPcbDrop);
            textTempLimitTime.SetValue(main._heaterStopTimeAfterTmpErr);

            txtCvwOffset.SetDecimal(PV.Get.CvwOffset);
            txtCvwTolerance.SetDecimal(PV.Get.D159CvwTolerance);

            txtAcwOffsetValue.SetDecimal(PV.Get.AcwOffset);
            txtAcwToleranceValue.SetDecimal(PV.Get.AcwTolerance);

            TxtConveyorLength.SetValue(main._conveyorLength);
            TxtPulsePerRotation.SetValue((double)PREF2.Get.Encoder_PulsePerRotation);
            TxtDistancePerRotation.SetValue((double)PREF2.Get.Encoder_DistancePerRotation);

            textAutoLogOut.SetValue(PREF.Get().SetAutoLogoutTime);

            button_Advance_TabAutoStopTime_Partial_ChangePartial.Visible = main.IsManagerLogined();

            SetEnabledCalibrationButtons();

            pnlN2BlockTimeSettings.Visible = !PREF.Get().SetAirMode;
            if (pnlN2BlockTimeSettings.Visible)
            {
                uiChkUseN2Block.Checked = PREF.Get().UseN2Block;
                uiTxtN2BlockTime.Enabled = PREF.Get().UseN2Block;
                if (!PREF.Get().UseN2Block)
                {
                    uiTxtN2BlockTime.SetValue(0);
                }
            }

            var isQuickCharge = !PREF.Get().SetAirMode && PREF.Get().SetShowQuickCharge;
            pnlN2QuickChargeSettings.Visible = isQuickCharge;
            if (isQuickCharge)
            {
                checkQuickCharge.Checked = PREF.Get().SetN2QuickCharge;
            }

            ChkUseStabilizationTime.Checked = PREF.Get().UseStabilizationTime;
            NumStabilizationTime.Enabled = ChkUseStabilizationTime.Checked;
            NumStabilizationTime.Value = PREF.Get().StabilizationTime;


            LblAcwOffset.Visible = PREF.Get().IsDualAcwEnabled;
            txtAcwOffsetValue.Visible = PREF.Get().IsDualAcwEnabled;
            uiAcwOffsetUnit.Visible = PREF.Get().IsDualAcwEnabled;

            LblAcwTolerance.Visible = PREF.Get().IsDualAcwEnabled;
            txtAcwToleranceValue.Visible = PREF.Get().IsDualAcwEnabled;
            uiAcwToleranceUnit.Visible = PREF.Get().IsDualAcwEnabled;
        }

        public void SetEnabledCalibrationButtons()
        {
            InitializeButtons_Calibration();

            if (PV.Get.IsTCCalibStart || PV.Get.IsTCCalibrating || _isTcCalibReady)
            {
                uiBtnTCCalibStart.BackColor = Color.Lime;
                uiBtnTCCalibStart.Enabled = false;
                uiPnlN2Calib.Enabled = false;
            }
            else if (PV.Get.IsTCCalibStop || !PV.Get.IsTCCalibrating)
            {
                uiBtnTCCalibStop.BackColor = Color.Lime;
                uiBtnTCCalibStop.Enabled = false;
            }
            if (PV.Get.IsN2CalibStart || PV.Get.IsN2Calibrating || _isN2CalibReady)
            {
                uiBtnN2CalibStart.BackColor = Color.Lime;
                uiBtnN2CalibStart.Enabled = false;
                uiPnlTCCalib.Enabled = false;
            }
            else if (PV.Get.IsN2CalibStop || !PV.Get.IsN2Calibrating)
            {
                uiBtnN2CalibStop.BackColor = Color.Lime;
                uiBtnN2CalibStop.Enabled = false;
            }
        }

        private void InitializeButtons_Calibration()
        {
            uiPnlTCCalib.Enabled = true;
            uiPnlN2Calib.Enabled = true;

            uiBtnTCCalibStart.Enabled = true;
            uiBtnTCCalibStop.Enabled = true;
            uiBtnN2CalibStart.Enabled = true;
            uiBtnN2CalibStop.Enabled = true;

            uiBtnTCCalibStart.BackColor = Color.Transparent;
            uiBtnTCCalibStop.BackColor = Color.Transparent;
            uiBtnN2CalibStart.BackColor = Color.Transparent;
            uiBtnN2CalibStop.BackColor = Color.Transparent;
        }

        private string IntToTimeString(int v)
        {
            string ret = String.Format("{0:X4}", v);
            return ret.Substring(0, 2) + ":" + ret.Substring(2);
        }

        private string TimeToIntString(string v)
        {
            v = v.Replace(":", "");
            if (v.Length == 4)
            {
                string hour = v.Substring(0, 2);
                string time = v.Substring(2);
                try
                {
                    if (Convert.ToInt32(hour) >= 24)
                    {
                        hour = "23";
                    }
                    if (Convert.ToInt32(time) >= 60)
                    {
                        time = "59";
                    }
                    return hour + ":" + time;
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
            return "00:00";
        }

        private string GetSelFlagValue()
        {
            int v = main._d42;
            //v = REF.SetOnOff( !radioPDTOn.Checked, v, REF.A00 );
            //v = REF.SetOnOff( !radioTLTOn.Checked, v, REF.A01 );
            //v = REF.SetOnOff( !checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Checked, v, REF.A02 );
            //v = REF.SetOnOff( !label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Checked, v, REF.A03 );
            //v = REF.SetOnOff( checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Checked, v, REF.A05 );

            v = !radioPDTOn.Checked ? v.SetBit(0) : v.ResetBit(0);
            v = !radioTLTOn.Checked ? v.SetBit(1) : v.ResetBit(1);
            v = !checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Checked ? v.SetBit(2) : v.ResetBit(2);
            v = !label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Checked ? v.SetBit(3) : v.ResetBit(3);
            v = checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Checked ? v.SetBit(5) : v.ResetBit(5);
            return v.ToHex();// String.Format( "{0:X4}", v );
        }

        private bool SetApplyButtonEnabled()
        {
            if (textAutoStopTime.HasError)
            {
                tabControl.SelectedTab = TabControl_Advance_AutoStopTime;
                return false;
            }
            if (textPcbDropTime.HasError)
            {
                tabControl.SelectedTab = TabControl_Advance_HeaterStop;
                return false;
            }
            if (textTempLimitTime.HasError)
            {
                tabControl.SelectedTab = TabControl_Advance_HeaterStop;
                return false;
            }
            if (txtCvwOffset.HasError)
            {
                tabControl.SelectedTab = TabControl_Advance_DropOffsetEtc;
                return false;
            }
            if (txtCvwTolerance.HasError)
            {
                tabControl.SelectedTab = TabControl_Advance_DropOffsetEtc;
                return false;
            }
            if (PREF.Get().AcwUsed)
            {
                if (txtAcwOffsetValue.HasError || txtAcwToleranceValue.HasError)
                {
                    tabControl.SelectedTab = TabControl_Advance_DropOffsetEtc;
                    return false;
                }
            }
            if (TxtConveyorLength.HasError)
            {
                tabControl.SelectedTab = TabControl_Advance_DropOffsetEtc;
                return false;
            }
            if (TxtPulsePerRotation.HasError)
            {
                tabControl.SelectedTab = TabControl_Advance_DropOffsetEtc;
                return false;
            }
            if (TxtDistancePerRotation.HasError)
            {
                tabControl.SelectedTab = TabControl_Advance_DropOffsetEtc;
                return false;
            }

            return true;
        }

        public string GetWeekTimeValue()
        {
            int val = 0x0000;
            if (!textSUN.ReadOnly)
                val += REF.B00;// 0x0001;
            if (!textMON.ReadOnly)
                val += REF.B01;//0x0002;
            if (!textTUE.ReadOnly)
                val += REF.B02;//0x0004;
            if (!textWED.ReadOnly)
                val += REF.B03;//0x0008;
            if (!textTHU.ReadOnly)
                val += REF.B04;//0x0010;
            if (!textFRI.ReadOnly)
                val += REF.B05;//0x0020;
            if (!textSAT.ReadOnly)
                val += REF.B06;//0x0040;
            string ret = String.Format("{0:X4}", val);
            ret += textSUN.Text.Replace(":", "");
            ret += textMON.Text.Replace(":", "");
            ret += textTUE.Text.Replace(":", "");
            ret += textWED.Text.Replace(":", "");
            ret += textTHU.Text.Replace(":", "");
            ret += textFRI.Text.Replace(":", "");
            ret += textSAT.Text.Replace(":", "");

            return ret;
        }

        private void ApplySetting()
        {
            PREF.Get().UseN2Block = uiChkUseN2Block.Checked;

            PREF.Get().UseStabilizationTime = ChkUseStabilizationTime.Checked;
            PREF.Get().StabilizationTime = (int)NumStabilizationTime.Value;

            if (SetApplyButtonEnabled())
            {
                PREF.Get().SetASTime = textAutoStopTime.GetIntValue();
                PREF.Get().SetAutoLogoutTime = textAutoLogOut.GetIntValue();
                PREF.Get().SetCurrentHeaterStep = combobox_Advance_TabAutoStopTime_Partial_PartialStep.SelectedIndex;
                PREF.Get().SetN2QuickCharge = checkQuickCharge.Checked;
                PREF.Set();

                PREF2.Get.ConveyorLength = TxtConveyorLength.GetIntValue();
                PREF2.Get.Encoder_DistancePerRotation = (decimal)TxtDistancePerRotation.GetFloat();
                PREF2.Get.Encoder_PulsePerRotation = (decimal)TxtPulsePerRotation.GetFloat();
                PREF2.Get.ActiveDurationsOfBwdBA[0] = NumActiveDurationOfBwdBA0.Value;
                PREF2.Get.ActiveDurationsOfBwdBA[1] = NumActiveDurationOfBwdBA1.Value;
                PREF2.Get.ActiveDurationsOfBwdBA[2] = NumActiveDurationOfBwdBA2.Value;
                PREF2.Get.ActiveDurationsOfBwdBA[3] = NumActiveDurationOfBwdBA3.Value;
                PREF2.Set();

                var plc = new Dictionary<DM, string>();
                plc.Add(DM.D42_SWITCH, GetSelFlagValue());
                plc.Add(DM.D156_SV_HEATER_STOP_TIME_PCB_DROP, textPcbDropTime.GetIntValue().ToHex());
                plc.Add(DM.D157_SV_HEATER_STOP_TIME_HIGH_TMP, textTempLimitTime.GetIntValue().ToHex());
                plc.Add(DM.D158_SV_CVW_OFFSET, ((short)(txtCvwOffset.GetFloat() * 10)).ToHex());
                plc.Add(DM.D159_SV_CvwTolerance, (txtCvwTolerance.GetFloat() * 10).ToHex());
                //plc.Add(REF.PLC.D151_SV_PcbDropPosition, PREF2.Get.PcbDropPosition.ToHex());
                plc.Add(DM.D172_SV_WEEKLY_TIMER_SWITCH_FLAG, GetWeekTimeValue());
                plc.Add(DM.D261_SV_N2_BLOCK_TIME, PREF.Get().UseN2Block ? (uiTxtN2BlockTime.GetIntValue() * 600).ToHex() : "0000");
                if (PREF.Get().IsDualAcwEnabled)
                {
                    plc.Add(DM.D8206_ACW_OFFSET, (txtAcwOffsetValue.GetFloat() * 10).ToHex());
                    plc.Add(DM.D8290_ACW_TOLERANCE, (txtAcwToleranceValue.GetFloat() * 10).ToHex());
                }

                plc.Add(DM.D153_SV_CONVEYOR_LENGTH, PREF2.Get.ConveyorLength.ToHex());
                plc.Add(DM.D151_SV_PcbDropPosition, 500.ToHex());
                if (PREF2.Get.NewPcbDropSettingsUsed)
                {
                    plc.Add(DM.D1153_SV_PulsePerBit, PREF2.Get.PulsePerBit.ToHex());
                    //plc.Add(REF.PLC.D5001_ConveyorSpeedPulse, ComputeConveyorSpeedPulse());
                }
                plc.Add(DM.D1256_ConveyorLengthApplyButton, "0001");

                plc.Add(DM.D670_ActiveDurationOfBwdBA0, (PREF2.Get.ActiveDurationsOfBwdBA[0] * 10m).ToHex());
                plc.Add(DM.D671_ActiveDurationOfBwdBA1, (PREF2.Get.ActiveDurationsOfBwdBA[1] * 10m).ToHex());
                plc.Add(DM.D672_ActiveDurationOfBwdBA2, (PREF2.Get.ActiveDurationsOfBwdBA[2] * 10m).ToHex());
                plc.Add(DM.D673_ActiveDurationOfBwdBA3, (PREF2.Get.ActiveDurationsOfBwdBA[3] * 10m).ToHex());

                main._plcPort.Write(plc);

                Cursor = Cursors.WaitCursor;
                btnAccept.Text = Langs.TRANSFERRING_DATA;
                btnAccept.ForeColor = Color.Red;
                btnAccept.Click -= BtnAccept_Click;

                closeCount = 0;
                closeTimer.Enabled = true;
            }
            else
            {
                MessageBox.Show(Langs.MESSAGE_SET_VALUE_IS_INCORRECT_PLEASE_RE_ENTER, "TSM_Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string ComputeConveyorSpeedPulse()
        {
            var mmPerRot = PREF2.Get.Encoder_DistancePerRotation; // 엔코더 1회전 당 컨베이어 이동 거리
            var rotPerM = 1000m / mmPerRot; // 1미터 당 회전수
            var pulseRotPerM = rotPerM * PREF2.Get.Encoder_PulsePerRotation; // 1미터 당 펄스 수
            var pulseRotPerMSec = pulseRotPerM / 60m; // 1초 당 펄스 수
            var result = pulseRotPerMSec / 2m; // 0.5초 당 펄스 수
            var rounded = (int)Math.Round(result, 0);
            if (!rounded.InBoundary(0, 9999))
                rounded = 82;

            return rounded.ToString("0000");
        }

        private void ReadyCalibration()
        {
            Timer timer = new Timer();
            int timercount = 0;
            timer.Interval = 500;
            timer.Enabled = false;
            timer.Tick += delegate
            {
                if (timercount == 20 || PV.Get.IsTCCalibrating || PV.Get.IsN2Calibrating)
                {
                    uiLblCalibrationNotice.Visible = false;
                    uiBtnTCCalibStart.Cursor = Cursors.Default;
                    uiBtnN2CalibStart.Cursor = Cursors.Default;
                    IsReadyCalibration = false;
                    _isTcCalibReady = false;
                    _isN2CalibReady = false;
                    timer.Stop();
                }
                else
                {
                    uiLblCalibrationNotice.Text = Langs.MESSAGE_IS_GETTING_READY_TO_START_THE_CALIBRATION_REMINDING_TIME + " " + ((20 - timercount) / 2) + "sec";
                    timercount++;
                }
            };
            IsReadyCalibration = true;
            uiLblCalibrationNotice.Text = Langs.MESSAGE_IS_GETTING_READY_TO_START_THE_CALIBRATION_REMINDING_TIME + " 10sec";
            uiLblCalibrationNotice.Visible = true;
            uiBtnTCCalibStart.Cursor = Cursors.WaitCursor;
            uiBtnN2CalibStart.Cursor = Cursors.WaitCursor;
            timer.Start();
        }

        // ===== TC Calibration

        private void uiBtn_TCCalibStart_Click(object sender, EventArgs e)
        {
            if (PV.Get.IsTCCalibrating || PV.Get.IsN2Calibrating || IsReadyCalibration)
            {
                NotifyCalibrationActivated();
            }
            else
            {
                main._plcPort.Write(DM.D40_SWITCH, PV.Get.D40_Switch.SetBit(REF.D40.B00_TC_CALIB_AUTO_SWITCH).ResetBit(REF.D40.B01_TC_CALIB_STOP_SWITCH));
                _isTcCalibReady = true;
                ReadyCalibration();
            }
        }

        private void uiBtn_TCCalibStop_Click(object sender, EventArgs e)
        {
            main.ShouldTcCalibrationStop = true;
            main._plcPort.Write(DM.D40_SWITCH, PV.Get.D40_Switch.SetBit(REF.D40.B01_TC_CALIB_STOP_SWITCH).ResetBit(REF.D40.B00_TC_CALIB_AUTO_SWITCH));
        }

        // ===== N2 Calibration

        private void uiBtn_N2CalibStart_Click(object sender, EventArgs e)
        {
            if (PV.Get.IsTCCalibrating || PV.Get.IsN2Calibrating || IsReadyCalibration)
            {
                NotifyCalibrationActivated();
            }
            else
            {
                main._plcPort.Write(DM.D40_SWITCH, PV.Get.D40_Switch.SetBit(REF.D40.B02_O2_CALIB_AUTO_SWITCH).ResetBit(REF.D40.B03_O2_CALIB_STOP_SWITCH));
                _isN2CalibReady = true;
                ReadyCalibration();
            }
        }

        private void uiBtn_N2CalibStop_Click(object sender, EventArgs e)
        {
            main.ShouldNcCalibrationStop = true;
            main._plcPort.Write(DM.D40_SWITCH, PV.Get.D40_Switch.SetBit(REF.D40.B03_O2_CALIB_STOP_SWITCH).ResetBit(REF.D40.B02_O2_CALIB_AUTO_SWITCH));
        }

        private void NotifyCalibrationActivated()
        {
            MessageBox.Show(Langs.MESSAGE_NOTE_OXYGEN_AND_THERMOMETER_CALIBRATION_CONCURRENT_OPERATIONS + "\r\n" + Langs.MESSAGE_PLEASE_COMPLETE_OR_STOP_BY_AFTER_WORK_ONE_DEVICE, "TSM_Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void uiChkUseN2Block_Click(object sender, EventArgs e)
        {
            if (uiChkUseN2Block.Checked)
            {
                uiTxtN2BlockTime.Enabled = true;
            }
            else
            {
                uiTxtN2BlockTime.SetValue(0);
                uiTxtN2BlockTime.Enabled = false;
            }

        }

        private void BtnEditSleep1Recipe_Click(object sender, EventArgs e)
        {
            BtnEditSleep1Clicked?.Invoke();
        }

        private void BtnEditSleep2Recipe_Click(object sender, EventArgs e)
        {
            BtnEditSleep2Clicked?.Invoke();
        }

        private void ChkUseStabilizationTime_Click(object sender, EventArgs e)
        {
            if (ChkUseStabilizationTime.Checked)
            {
                NumStabilizationTime.Enabled = true;
            }
            else
            {
                NumStabilizationTime.Enabled = false;
            }

        }
    }
}
