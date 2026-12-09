using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using NamkangControls;
using TSM_Reflow.File;
using TSM_Reflow.Controls;
using TSM_Reflow.SubPanel;
using TsmReference;
using System.Linq;
using System.Diagnostics;
using static TSM_Reflow.UI_Forms.IODisplay;
using System.Data.SqlTypes;

namespace TSM_Reflow.Setup
{
    public partial class ReflowSettingForm : Form
    {
        #region fields

        private const float VOLTAGE_FACTOR = 400f;

        private Label[] uiTopHeatZoneLabels;
        private Label[] uiBotHeatZoneLabels;
        private NTextBox[] TxtValHeatZones;
        private TextBox[] TxtUclHeatZones;
        private TextBox[] TxtLclHeatZones;

        private Label uiEntryZoneLabel;
        private NTextBox TxtValEntryZone;
        private TextBox TxtUclEntryZone;
        private TextBox TxtLclEntryZone;

        private Label[] uiCoolZoneLabels;
        private NTextBox[] TxtValCoolZones;
        private TextBox[] TxtUclCoolZones;
        private TextBox[] TxtLclCoolZones;

        private Label[] uiInverterLabels;
        private NTextBox[] TxtValBlowers;

        private Label[] uiConveyorSpeedLabels;
        private NTextBox[] TxtValCvss;

        private Label[] LblCvwNames;
        private TTextBox[] TxtCvwValues;

        private CheckBox[] uiAntiConveyorWidthEnabledCheck;
        private Label[] uiAntiConveyorWidthLabels;
        private NTextBox[] TxtValAcws;

        private PsaValveDisplay uiPsaValveDisplay;
        private Main _main;

        private int _heatZoneNo;
        private int _coolZoneNo;
        private int _entryZoneNo;
        private int _cleanZoneNo;
        private int _maxTempValue;
        private bool _isPsaEnabled;

        #endregion

        #region event

        public event TEvent<object> Applied;

        protected virtual void OnApplied()
        {
            Applied?.Invoke(this, null);
        }

        #endregion

        public ReflowSettingForm(Main main)
        {
            InitializeComponent();

            this._main = main;
            this._heatZoneNo = PREF.Get().SetZoneNo * 2;
            this._coolZoneNo = PREF.Get().SetCoolZoneUse ? PREF.Get().Options_OnlyUse1stCoolZone ? 1 : PREF.Get().SetCoolNo : 0;
            this._entryZoneNo = PREF.Get().SetFrontZoneUse ? 1 : 0;
            this._cleanZoneNo = _coolZoneNo + _entryZoneNo;
            if (this._cleanZoneNo > 0)
            {
                this._cleanZoneNo += 1; //blower 추가
            }
            this._maxTempValue = PREF.Get().SetTempMax;

            if (_entryZoneNo == 0)
            {
                pnlCoolZone.Location = pnlEntryZone.Location;
            }
            // Ver.6.4.6.0 (2015-12-17)
            InitializeTemperatureLimitText(_heatZoneNo, _coolZoneNo);
            // Ver.6.4.6.0 (2015-12-17)
            InitializeTempLimitTexts(main);

            InitializeHeatZoneLabels(); // Temp항목의 존 Label을 세팅하고 배치한다.
            InitializeHeatZoneTexts(); // Temp항목의 각 존에 해당하는 TextBox를 세팅하고 배치한다.

            InitializeEntryZoneLabel();
            InitializeEntryZoneText();

            InitializeCoolZoneLabels();
            InitializeCoolZoneTexts();

            InitializeInverterTexts();
            InitializeCoolInverterTexts();
            InitializeConveyorSpeedTexts();
            InitializeConveyorWidthTexts();
            InitializeAntiConveyorWidthControls();

            InitializeZoneAndCleanSettingPanels();

            uiN2ModeOptionRadio.Checked = PREF.Get().SetN2ModeOnly ? true : (!PREF.Get().SetAirMode && PV.Get.D39Readonly[9]);
            uiO2ModeOptionRadio.Checked = !uiN2ModeOptionRadio.Checked;
            uiO2ModeOptionRadio.Visible = !PREF.Get().SetN2ModeOnly;
            uiEmbeddedPsaOptionPanel1.Enabled = uiN2ModeOptionRadio.Checked;

            RdoPpmUnitOption.Checked = PV.Get.D39Readonly[11];
            RdoPercentUnitOption.Checked = !RdoPpmUnitOption.Checked;

            //float o2val = main.AirSv_Unconverted;
            //if( uiPercentUnitOptionRadio.Checked )
            //{
            //    o2val = o2val * 0.01f;
            //}
            TxtValAir.SetMin = RdoPercentUnitOption.Checked ? PREF.Get().SetPpmPercentLowerLimit : PREF.Get().SetPpmLowerLimit;
            TxtValAir.SetMax = RdoPercentUnitOption.Checked ? PREF.Get().SetPpmPercentUpperLimit : PREF.Get().SetPpmUpperLimit;
            TxtValAir.SetFloat = PREF.Get().OPT_UseFloatPointForN2 || RdoPercentUnitOption.Checked;
            TxtValAir.SetValue(PV.Get.AirSv/*o2val*/ );

            if (PREF.Get().SetAirMode)
            {
                //groupBox5.Visible = false;
                uiEmbeddedPsaOptionPanel1.Visible = false;
                //uiN2SupplyOptionPanel1.Visible = false;
                uiN2SettingPanel1.Visible = false;

                uiSmemaIntervalPanel1.Location = new Point(this.Width / 2 - uiSmemaIntervalPanel1.Width / 2, this.Height / 2 - uiSmemaIntervalPanel1.Height);
            }

            ///260914 lkb 풍산 산소농도제한값 제품투입 인터락 
            bool usePCBInterLock = PREF2.Get.IsPungsan;
            uiO2InterlockLabel.Visible = usePCBInterLock;
            uiO2InterlockDashLabel.Visible = usePCBInterLock;
            TxtValPcbInterlockUL.Visible = usePCBInterLock;
            TxtValPcbInterlockLL.Visible = usePCBInterLock;
            if (usePCBInterLock)
            {
                TxtValPcbInterlockUL.SetValue(PV.Get.ProductInputO2InterlockULValue);
                TxtValPcbInterlockLL.SetValue(PV.Get.ProductInputO2InterlockLLValue);
            }

            //textPcbStopSv.SetMin = Preference.Get().SetPcbStopLowerLimit;
            //textPcbStopSv.SetMax = Preference.Get().SetPcbStopUpperLimit;
            //textPcbStopSv.SetValue(this.main.PcbStopTime);
            //textPcbStopSv.Visible = checkbox_Setup_TabN2Air_Info_SelectMode_N2.Checked;
            //textPcbStopSv.KeyUp += new System.Windows.Forms.KeyEventHandler(this.text_KeyUp_Action);

            InitSmemaInterval();



            //textN2StopTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.text_KeyUp_Action);

            uiOnlyCool1On.Checked = PV.Get.D39Readonly[12];// REF.IsOn( this.uiMain.D39_Switch, REF.A12 );
            uiOnlyCool1On.Enabled = PREF.Get().SetCoolMotorOnOff;
            if (!PREF.Get().SetCoolMotorOnOff)
            {
                uiOnlyCool1On.Checked = false;
            }

            //label_Setup_TabBlowerFan_Blower.Text = Language.Language.getString("label_Setup_TabConveyor_CVS") + " (" + Preference.Get().GetBlowerUnitString() + ")";
            //label_Setup_TabConveyor_CVS.Text = Language.Language.getString("label_Setup_TabConveyor_CVS") + " (" + Preference.Get().GetCvsUnitString() + "/min)";
            //SetApplyButtonEnabled();

            //try
            //{
            //    labelCurrentVoltage.Text = ((float)main._D239PSAValveVoltage / VOLTAGE_FACTOR).ToString() + " V";
            //}
            //catch (Exception ex)
            //{
            //    Debugs.Get.MMI.Error(ex);
            //}

            InitializePSASettings();

            // 외부 PSA RS-485 설정 UI를 PSA 탭에 추가합니다.
            // ExternalPsa partial 파일(09 Options\ReflowSettingForm.ExternalPsa.cs)에서 구현되며,
            // 이미 초기화된 경우 _externalPsaUiInitialized 가드로 중복 추가를 방지합니다.
            InitializeExternalPsaSettingsUi();

            uiTxt_PcbSize.SetValue(PREF.Get().SetBoardXSize);
            uiTxt_CVS.Text = PV.Get.CvsSvConverted[0].ToString();
            ComputePcbStopTime();

            //int n2SpplyType = PREF.Get().SetN2SupplyType;
            //RdoN2SupplyNormal.Checked = n2SpplyType == PREF.N2_SUPPLY_NORMAL;
            //RdoN2SupplyControl.Checked = n2SpplyType == PREF.N2_SUPPLY_FLUX;

            //InitializeClosingTimer(main);

            uiTopHeatZoneNameText.Text = PREF.Get().SetZoneTopName;
            uiBotHeatZoneNameText.Text = PREF.Get().SetZoneBotName;
            uiEntryZoneNameText.Text = PREF.Get().SetZoneFrontName;
            uiCoolZoneNameText.Text = PREF.Get().SetZoneCoolName;
            uiN2ModeNameSet.Text = PREF2.Get.N2ModeName;

            ExitZoneName_Initialize();

            // N2 Setting.
            NotifyAirModeOptionChanged();
            NotifyPsaEnabledChanged();
            LoadSwingTime();
        }

        protected override void OnLoad(EventArgs e)
        {
            SetTempLimitEnabled(PREF.Get().useEachTmpAlarm);

            base.OnLoad(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    ApplySettings();
                    ApplyTempLimitSettings(); // 2016-05-20, v6.4.9.2
                    OnApplied();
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
                    Main.ShowDialog_Help(3);
                }
            }
            return ret;
        }

        protected override void OnShown(EventArgs e)
        {
            SetGlobalLanguage();

            LblExitZoneName.Visible = PREF2.Get.UseExitZone;
            TxtExitZoneName.Visible = PREF2.Get.UseExitZone;

            ExitZone_ChangeGlobalLanguage();

            if (PREF2.Get.IsSkHynixIcheon)
            {
                chkCvwApplyAll.Visible = PREF2.Get.CountCvw == 2;
                chkCvwApplyAll.Checked = true;
            }
            else
            {
                chkCvwApplyAll.Visible = false;
                chkCvwApplyAll.Checked = false;
            }

            uiUseConfirmationMessageForCvw.Checked = PREF2.Get.UseConfirmationMessageForCvw;
            uiUseConfirmationMessageForAcw.Checked = PREF2.Get.UseConfirmationMessageForAcw;

            base.OnShown(e);
        }

        private async void BtnApply_Click(object sender, EventArgs e)
        {
            if (PREF2.Get.IsSamsungCheonanAvpPlpTRN3A124SW)
            {
                using (var waitingForm = new WaitingForm(this))
                {
                    

                    // 현재 레시피 정보를 기반으로 변경된 정보를 업데이트하여 보고한다.
                    var jobData = JOB.LoadJob(PV.Get.JobFileName);
                    // TODO : jobData에 변경될 설정을 대입해야 한다.
                    SetChangingDataToJOB(ref jobData);
                                        var permission = await _main.SamsungCheonanAvp.AskPermissionToModifyRecipe(jobData);
                    if (permission.IsNull())
                    {
                        await MsgBox2.ShowDialogAsync(this, Application.ProductName, "송신 메세지를 2회 재시도했지만 실패했습니다. 로더와의 통신 상태를 확인해주십시요.", Langs.BUTTON_OK);
                        Logs.Get.SeAvp.Info("메세지를 3회 재시도 했지만 실패했습니다. 확인해주십시요.");
                        return;
                    }
                    else if (permission == true)
                    {
                        Logs.Get.SeAvp.Info("로더에서 설정 변경을 허락했습니다. 설정을 변경합니다.");
                    }
                    else
                    {
                        await MsgBox2.ShowDialogAsync(this, Application.ProductName, "로더에서 설정 변경을 거절하여 설정을 변경할 수 없습니다. 확인해주십시요.", Langs.BUTTON_OK);
                        Logs.Get.SeAvp.Info("설정을 변경할 수 없습니다. 서버에서 거절했습니다. 확인해주십시요.");
                        return;
                    }
                }
            }
            ///260914 lkb 풍산 산소농도 제품투입 인터락
            if (PREF2.Get.IsPungsan)
            {
                PV.Get.ProductInputO2InterlockULValue = (float)TxtValPcbInterlockUL.Decimal;
                PV.Get.ProductInputO2InterlockLLValue = (float)TxtValPcbInterlockLL.Decimal;
            }
            ApplySettings();
            ApplyTempLimitSettings(); // 2016-05-20, v6.4.9.2
            OnApplied();
        }

        private void SetChangingDataToJOB(ref JOB jobData)
        {
            for (int i = 0; i < PREF2.Get.CountHeatZone; i++)
            {
                jobData.Heaters[i] = (float)TxtValHeatZones[i].Decimal;
                jobData.UpperTmpErrs[i] = (int)TxtUclHeatZones[i].Text.TryToDeciaml();
                jobData.LowerTmpErrs[i] = (int)TxtLclHeatZones[i].Text.TryToDeciaml();
            }
            if (0 < PREF2.Get.CountEntryZone)
            {
                jobData.Heaters[PREF2.Get.IndexEntryZone] = (float)TxtValEntryZone.Decimal;
                jobData.UpperTmpErrs[PREF2.Get.IndexEntryZone] = (int)TxtUclEntryZone.Text.TryToDeciaml();
                jobData.LowerTmpErrs[PREF2.Get.IndexEntryZone] = (int)TxtLclEntryZone.Text.TryToDeciaml();
            }
            for (int i = 0; i < PREF2.Get.CountCoolZone; i++)
            {
                jobData.Heaters[PREF2.Get.IndexCoolZone + i] = (float)TxtValCoolZones[i].Decimal;
                jobData.UpperTmpErrs[PREF2.Get.IndexCoolZone + i] = (int)TxtUclCoolZones[i].Text.TryToDeciaml();
                jobData.LowerTmpErrs[PREF2.Get.IndexCoolZone + i] = (int)TxtLclCoolZones[i].Text.TryToDeciaml();
            }
            if (0 < PREF2.Get.CountExitZone)
            {
                jobData.Heaters[PREF2.Get.IndexExitZone] = (float)TxtValExitZone.Decimal;
                jobData.UpperTmpErrs[PREF2.Get.IndexExitZone] = (int)TxtUclExitZone.Text.TryToDeciaml();
                jobData.LowerTmpErrs[PREF2.Get.IndexExitZone] = (int)TxtLclExitZone.Text.TryToDeciaml();
            }

            for (int i = 0; i < PREF2.Get.CountBlower; i++)
            {
                jobData.Inverters[i] = (float)Math.Round(PV.Get.ConvertBmsUnitToHZ(TxtValBlowers[i].Decimal), 0);
            }

            for (int i = 0; i < PREF2.Get.CountCvs; i++)
            {
                jobData.CvSpeeds[i] = (float)Math.Round(PV.Get.ConvertCvsUnitToMM(TxtValCvss[i].Decimal), 1);
            }

            for (int i = 0; i < PREF2.Get.CountAcw; i++)
            {
                jobData.Acws[i] = (float)TxtValAcws[i].Decimal;
            }

            jobData.AirType = uiN2ModeOptionRadio.Checked ? JOB.AMODE.N2 : JOB.AMODE.O2;
            jobData.AirUnit = RdoPpmUnitOption.Checked ? JOB.AUNIT.PPM : JOB.AUNIT.PCT;
            jobData.AirValue = (float)TxtValAir.Decimal;
            jobData.SmemaInterval = TxtSmemaIntervalSec.GetIntValue();

        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Close();
            Dispose();
        }

        private void TxtPsaSwingTime_KeyUp(object sender, KeyEventArgs e)
        {
            SetTxtPSAVentTime(true);
        }

        private void BtnSetPsaDefault_Click(object sender, EventArgs e)
        {
            TxtBuiltInPSA_SwingTime.SetValue(65);
            TxtBuiltInPSA_VentTime.SetValue(59);
            TxtBuiltInPSA_VentDelayTime.SetValue(0);
            TxtBuiltInPSA_EqTime.SetValue(5);
            TxtBuiltInPSA_SwingDelayTime.SetValue(1);
            SetTxtPSAVentTime(false);
        }

        private void BtnStartPsaTest_Click(object sender, EventArgs e)
        {
            int v = _main._d35;
            if (!REF.IsOn(v, REF.B11))
            {
                if (DialogResult.OK != MessageBox.Show(Langs.MESSAGE_PSA_TO_OPERATE, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                {
                    return;
                }
                v += REF.B11;
            }

            if ((v & REF.B12) != REF.B12)
            {
                v += REF.B12;
            }
            else
            {
                v -= REF.B12;
            }
            _main._plcPort.Write((int)DM.D35_SWITCH, String.Format("{0:X4}", v));
            uiPsaTestButton.ForeColor = (v & REF.B12) == REF.B12 ? Color.Red : Color.Black;
        }

        private void ChkEnableEmbeddedPsa_CheckedChanged(object sender, EventArgs e)
        {
            ShowUI_AboutBuiltInPSA();
            LoadSwingTime();
        }

        private void BtnEmbeddedPsaSettingApply_Click(object sender, EventArgs e)
        {
            _main.ShowPreferenceDialog(ConfigurationDialog.VISIBLE_FLUX_VOLTAGE);

            InitializePSASettings();

            // 내장 PSA 설정이 갱신된 후 외부 PSA UI도 동일 탭에 노출되어 있는지 보장합니다.
            // _externalPsaUiInitialized 가드로 중복 생성은 일어나지 않습니다.
            InitializeExternalPsaSettingsUi();
        }

        private void CbbSelectedSetting_BuiltInPSA_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPSASetting();

            // 선택된 Eco PSA의 SwingTime을 실제 PSA SwingTime 입력값으로 반영
            LoadSwingTime();
        }

        private void RdoAirUnitOption_CheckedChanged(object sender, EventArgs e)
        {
            TxtValAir.SetMin = RdoPercentUnitOption.Checked ? PREF.Get().SetPpmPercentLowerLimit : PREF.Get().SetPpmLowerLimit;
            TxtValAir.SetMax = RdoPercentUnitOption.Checked ? PREF.Get().SetPpmPercentUpperLimit : PREF.Get().SetPpmUpperLimit;
            TxtValAir.SetFloat = PREF.Get().OPT_UseFloatPointForN2 || RdoPercentUnitOption.Checked;
            //SetApplyButtonEnabled();
        }

        private void RdoAirModeOption_CheckedChanged(object sender, EventArgs e)
        {
            NotifyAirModeOptionChanged();
        }

        private void TxtBoardX_TextChanged(object sender, EventArgs e)
        {
            ComputePcbStopTime();
        }

        private void BtnHeatZoneSettingAllApply_Click(object sender, EventArgs e)
        {
            int limitNum = int.TryParse(uiText_heatAllApply.Text, out limitNum) ? limitNum : 0;
            string limitString = limitNum.ToString();

            for (int idx = 0; idx < _heatZoneNo; idx++)
            {
                TxtUclHeatZones[idx].Text = limitString;
                TxtLclHeatZones[idx].Text = limitString;
            }

            TxtUclEntryZone.Text = limitString;
            TxtLclEntryZone.Text = limitString;
        }

        private void BtnCoolZoneSettingAllApply_Click(object sender, EventArgs e)
        {
            int limitNum = int.TryParse(uiText_coolAllApply.Text, out limitNum) ? limitNum : 0;
            string limitString = limitNum.ToString();

            for (int idx = 0; idx < _coolZoneNo; idx++)
            {
                TxtUclCoolZones[idx].Text = limitString;
                TxtLclCoolZones[idx].Text = limitString;
            }
        }

        private void BtnConveyorTest_Click(object sender, EventArgs e)
        {
            var value = PLC.Get[DM.D39_SettingChanged];

            if (TxtCvwValues.Length == 1)
            {
                if ((value & 0x0010) != 0x0010)
                {
                    value += 0x0010;

                    var address = new int[] { (int)DM.D282_SV_CVW1, (int)DM.D39_SettingChanged };
                    var values = new string[] { GetConveyorWidthHex(), value.ToHex() };

                    _main._plcPort.Write(address, values);
                }
            }
            else if (TxtCvwValues.Length == 2)
            {
                bool change = false;
                if ((value & 0x0010) != 0x0010)
                {
                    value += 0x0010;
                    change = true;
                }
                if ((value & 0x0040) != 0x0040)
                {
                    value += 0x0040;
                    change = true;
                }
                if (change)
                {
                    var address = new int[] { (int)DM.D282_SV_CVW1, (int)DM.D39_SettingChanged };
                    var values = new string[] { GetConveyorWidthHex(), value.ToHex() };

                    _main._plcPort.Write(address, values);
                }
            }
        }

        private void TxtCvwValues_KeyUP(object sender, EventArgs e)
        {
            for (var i = 0; i < TxtValAcws?.Length && i < TxtCvwValues?.Length; i++)
            {
                TxtValAcws[i].SetMax = TxtCvwValues[i].Float - 50.0f;
            }
        }

        private void TxtHeatZones_KeyUp(object sender, KeyEventArgs e)
        {
            var src = sender as NTextBox;
            var dst = Array.Find(TxtValHeatZones, x => x.TabIndex == src.TabIndex + 1);
            dst.SetValue(src.GetIntValue());
        }

        #region initialize

        private Label GetNewNameLabel()
        {
            return new Label()
            {
                Font = new Font("Gulim", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 70, 130, 180),
                TextAlign = ContentAlignment.BottomLeft,
            };
        }

        private void InitializeHeatZoneLabels()
        {
            int labelIndex = _heatZoneNo / 2;

            if (_heatZoneNo > 0)
            {
                uiTopHeatZoneLabels = new Label[labelIndex];
                uiBotHeatZoneLabels = new Label[labelIndex];

                int panelWidth = uiTopHeatZoneLabelsPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / (_heatZoneNo / 2)) - xoffset;

                if (!PREF.Get().SetDirectionLeftToRight)
                {
                    for (int i = 0; i < labelIndex - 1; i++)
                    {
                        xoffset += pieceWidth + 5;
                    }
                }

                var size = new Size(pieceWidth, uiTopHeatZoneLabelsPanel.Height);
                var gap = pieceWidth + 5;

                for (int i = 0; i < labelIndex; i++, xoffset = PREF.Get().SetDirectionLeftToRight ? xoffset + gap : xoffset - gap)
                {
                    var location = new Point(xoffset, 0);

                    uiTopHeatZoneLabels[i] = GetNewNameLabel();
                    uiTopHeatZoneLabels[i].Text = PREF.Get().SetZoneTopName + $"{i + 1}";
                    uiTopHeatZoneLabels[i].Size = size;
                    uiTopHeatZoneLabels[i].Location = location;

                    uiBotHeatZoneLabels[i] = GetNewNameLabel();
                    uiBotHeatZoneLabels[i].Text = PREF.Get().SetZoneBotName + $"{i + 1}";
                    uiBotHeatZoneLabels[i].Size = size;
                    uiBotHeatZoneLabels[i].Location = location;

                    uiTopHeatZoneLabelsPanel.Controls.Add(uiTopHeatZoneLabels[i]);
                    uiBotHeatZoneLabelsPanel.Controls.Add(uiBotHeatZoneLabels[i]);

                    
                }
                
            }
        }

        private void InitializeCoolZoneLabels()
        {
            if (_coolZoneNo > 0)
            {
                uiCoolZoneLabels = new Label[_coolZoneNo];

                int panelWidth = uiCoolZoneLabelsPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / _coolZoneNo) - xoffset;

                var size = new Size(pieceWidth, uiTopHeatZoneLabelsPanel.Height);
                var gap = pieceWidth + 5;

                for (int i = 0; i < _coolZoneNo; i++, xoffset += gap)
                {
                    uiCoolZoneLabels[i] = GetNewNameLabel();
                    uiCoolZoneLabels[i].Text = PREF.Get().SetZoneCoolName + $"{i + 1}";
                    uiCoolZoneLabels[i].Size = size;
                    uiCoolZoneLabels[i].Location = new Point(xoffset, 0);

                    uiCoolZoneLabelsPanel.Controls.Add(uiCoolZoneLabels[i]);
                }
            }
        }

        private void InitializeEntryZoneLabel()
        {
            if (_entryZoneNo > 0)
            {
                int panelWidth = uiEntryZoneLabelPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / _entryZoneNo) - xoffset;

                uiEntryZoneLabel = GetNewNameLabel();
                uiEntryZoneLabel.Text = PREF.Get().SetZoneFrontName;
                uiEntryZoneLabel.Size = new Size(pieceWidth, uiTopHeatZoneLabelsPanel.Height);
                uiEntryZoneLabel.Location = new Point(xoffset, 0);

                uiEntryZoneLabelPanel.Controls.Add(uiEntryZoneLabel);
            }
        }

        private void InitializeHeatZoneTexts()
        {
            if (_heatZoneNo > 0)
            {
                TxtValHeatZones = new NTextBox[_heatZoneNo];

                int panelWidth = uiTopHeatZoneLabelsPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / (_heatZoneNo / 2)) - xoffset;
                if (!PREF.Get().SetDirectionLeftToRight)
                {
                    for (int i = 0; i < _heatZoneNo - 1; i++)
                    {
                        if (i % 2 != 0)
                        {
                            xoffset += pieceWidth + 5;
                        }
                    }
                }

                var gap = pieceWidth + 5;

                for (int i = 0; i < _heatZoneNo; i++)
                {
                    bool isTop = i % 2 == 0;
                    float min = isTop ? PREF.Get().SetTempLowerTopLimit[i / 2] : PREF.Get().SetTempLowerBottomLimit[i / 2];
                    float max = isTop ? PREF.Get().SetTempUpperTopLimit[i / 2] : PREF.Get().SetTempUpperBottomLimit[i / 2];
                    int wvalue = PREF.Get().SetTopTempControlModel ? _main.SV_TMP[i / 2] : _main.SV_TMP[i];

                    TxtValHeatZones[i] = new NTextBox(wvalue, min, max, "℃", (i % 2 == 0 ? Langs.TOP : Langs.BOTTOM) + "Zone" + (i / 2 + 1).ToString());
                    TxtValHeatZones[i].Enabled = PREF.Get().SetTopTempControlModel ? isTop : true;
                    TxtValHeatZones[i].Size = new Size(pieceWidth, uiHeatZoneTextsPanel.Height);
                    TxtValHeatZones[i].Location = new Point(xoffset, isTop ? 0 : 38);
                    TxtValHeatZones[i].TabIndex = i;
                    TxtValHeatZones[i].SetFloat = PREF.Get().useTmpWithDecimalPoint;

                    if (isTop)
                    {
                        TxtValHeatZones[i].KeyUp += TxtHeatZones_KeyUp;

                        uiHeatZoneTextsPanel.Controls.Add(TxtValHeatZones[i]);
                    }
                    else
                    {
                        uiHeatZoneTextsPanel.Controls.Add(TxtValHeatZones[i]);

                        xoffset = PREF.Get().SetDirectionLeftToRight ? xoffset + gap : xoffset - gap;
                    }
                }
            }
        }

        private void InitializeCoolZoneTexts()
        {
            if (_coolZoneNo > 0)
            {
                TxtValCoolZones = new NTextBox[_coolZoneNo];

                int panelWidth = uiCoolZoneTextsPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / _coolZoneNo) - xoffset;

                int coolIndex = (PREF.Get().SetTopTempControlModel ? _heatZoneNo / 2 : _heatZoneNo) + (PREF.Get().SetFrontZoneUse ? 1 : 0);
                var gap = pieceWidth + 5;

                for (int i = 0; i < _coolZoneNo; i++, xoffset += gap)
                {
                    var v = PREF.Get().SetCoolZoneUse ? _main.SV_TMP[coolIndex + i] : 0f;
                    var min = (int)(PREF.Get().CoolingSettingLimits?.GetValue(2 * i + 0) ?? 0);
                    var max = (int)(PREF.Get().CoolingSettingLimits?.GetValue(2 * i + 1) ?? 350);

                    TxtValCoolZones[i] = new NTextBox(v, min, max, "℃", "Cool" + i.ToString());
                    TxtValCoolZones[i].Size = new Size(pieceWidth, uiHeatZoneTextsPanel.Height);
                    TxtValCoolZones[i].Location = new Point(xoffset, 0);
                    TxtValCoolZones[i].TabIndex = i;

                    uiCoolZoneTextsPanel.Controls.Add(TxtValCoolZones[i]);
                }
            }
        }

        private void InitializeEntryZoneText()
        {
            if (_entryZoneNo > 0)
            {
                int panelWidth = uiEntryZoneTextPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / _entryZoneNo) - xoffset;

                float min = (int)(PREF.Get().EntrySettingLimits?.GetValue(0) ?? 0);
                float max = (int)(PREF.Get().EntrySettingLimits?.GetValue(1) ?? 350);

                TxtValEntryZone = new NTextBox(_main.SV_TMP[PREF.Get().SetTopTempControlModel ? _heatZoneNo / 2 : _heatZoneNo], min, max, "℃", Langs.THERMOMETER_FRONT_ZONE);
                TxtValEntryZone.Size = new Size(pieceWidth, uiHeatZoneTextsPanel.Height);
                TxtValEntryZone.Location = new Point(xoffset, 0);
                TxtValEntryZone.TabIndex = 0;

                uiEntryZoneTextPanel.Controls.Add(TxtValEntryZone);
            }
        }

        private void InitializeInverterTexts()
        {
            if (Main.BMS_NAMES != null && Main.BMS_NAMES.Length != 0)
            {
                uiInverterLabels = new Label[Main.BMS_NAMES.Length];
                TxtValBlowers = new NTextBox[Main.BMS_NAMES.Length];

                int panelWidth = uiInverterLabelsPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / Main.BMS_NAMES.Length) - xoffset;

                var gap = pieceWidth + 5;

                for (int i = 0; i < Main.BMS_NAMES.Length; i++, xoffset += gap)
                {
                    var name = Main.BMS_NAMES[i];
                    var size = new Size(pieceWidth, uiInverterTextsPanel.Height);
                    var location = new Point(xoffset, 0);

                    uiInverterLabels[i] = GetNewNameLabel();
                    uiInverterLabels[i].Text = Main.BMS_NAMES[i];
                    uiInverterLabels[i].Size = size;
                    uiInverterLabels[i].Location = location;

                    var pv = (int)PV.Get.BmsSv[i];// uiMain.ConvertBmsUnit((int)SV.Get.BMS[i]);
                    var min = _main.ConvertBmsUnit(PREF.Get().SetFanLowerLimit[i] * 100);
                    var max = _main.ConvertBmsUnit(PREF.Get().SetFanUpperLimit[i] * 100);
                    var unit = PREF.Get().GetBlowerUnitString();

                    TxtValBlowers[i] = new NTextBox(pv, min, max, unit, name);
                    TxtValBlowers[i].Size = size;
                    TxtValBlowers[i].Location = location;

                    uiInverterLabelsPanel.Controls.Add(uiInverterLabels[i]);
                    uiInverterTextsPanel.Controls.Add(TxtValBlowers[i]);
                }
            }
        }

        private void InitializeCoolInverterTexts()
        {
            if (_coolZoneNo > 0)
            {
                /*
                int panelWidth = customPanel15.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / 1) - xoffset;

                textCoolBlowerFainInput = new NTextBox(0f, Preference.Get().SetFanLowerLimit[0], Preference.Get().SetFanUpperLimit[0], "Hz", "Cool Blower Fan");
                textCoolBlowerFainInput.Size = new Size(pieceWidth, customPanel20.Height);
                textCoolBlowerFainInput.Location = new Point(xoffset, 0);
                //textCoolBlowerFainInput.KeyUp += new System.Windows.Forms.KeyEventHandler(this.text_KeyUp_Action);

                textFMSInput = new NTextBox(0f, Preference.Get().SetFanLowerLimit[0], Preference.Get().SetFanUpperLimit[0], "Hz", "FMS");
                textFMSInput.Size = new Size(pieceWidth, customPanel20.Height);
                textFMSInput.Location = new Point(xoffset, 0);
                //textFMSInput.KeyUp += new System.Windows.Forms.KeyEventHandler(this.text_KeyUp_Action);

                customPanel15.Controls.Add(textCoolBlowerFainInput);
                customPanel16.Controls.Add(textFMSInput);

                xoffset += pieceWidth + 5;
                 * */
            }
        }

        private void InitializeConveyorSpeedTexts()
        {
            int cvsunit = PREF.Get().SetCvsUnit;

            if (Main.CVS_NAMES != null && Main.CVS_NAMES.Length > 0)
            {
                uiConveyorSpeedLabels = new Label[Main.CVS_NAMES.Length];
                TxtValCvss = new NTextBox[Main.CVS_NAMES.Length];

                var panelWidth = uiConveyorSpeedTextsPanel.Width;
                var xoffset = 5;
                var pieceWidth = (panelWidth / Main.CVS_NAMES.Length) - xoffset;
                var gap = pieceWidth + 5;

                for (int i = 0; i < Main.CVS_NAMES.Length; i++, xoffset += gap)
                {
                    var name = Main.CVS_NAMES[i];
                    var size = new Size(pieceWidth, uiConveyorSpeedTextsPanel.Height);
                    var location = new Point(xoffset, 0);

                    uiConveyorSpeedLabels[i] = new Label();
                    uiConveyorSpeedLabels[i].Text = name;
                    uiConveyorSpeedLabels[i].Size = size;
                    uiConveyorSpeedLabels[i].Location = location;

                    var pv = PV.Get.CvsSvConverted[i];
                    var min = _main.ConvertCvsFromMilimeter(PREF.Get().SetCvsLowerLimit[i] * 10);
                    var max = _main.ConvertCvsFromMilimeter(PREF.Get().SetCvsUpperLimit[i] * 10);
                    var unit = PREF.Get().GetCvsUnitString();
                    var digitNo = cvsunit == PREF.CVS_M ? 2 : 1;

                    TxtValCvss[i] = new NTextBox(i, pv, min, max, unit, name, true, digitNo);
                    TxtValCvss[i].Size = size;
                    TxtValCvss[i].Location = location;

                    uiConveyorSpeedLabelsPanel.Controls.Add(uiConveyorSpeedLabels[i]);
                    uiConveyorSpeedTextsPanel.Controls.Add(TxtValCvss[i]);
                }
            }


        }

        private void InitializeConveyorWidthTexts()
        {
            if (Main.CVW_NAMES != null && Main.CVW_NAMES.Length > 0)
            {
                tblCvwSvs.ColumnStyles.Clear();
                for (int i = 0; i < Main.CVW_NAMES.Length; i++)
                {
                    tblCvwSvs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
                }

                LblCvwNames = new Label[Main.CVW_NAMES.Length];
                for (int i = 0; i < LblCvwNames?.Length; i++)
                {
                    LblCvwNames[i] = new Label()
                    {
                        Text = Main.CVW_NAMES[i],
                        Dock = DockStyle.Fill,
                        Margin = new Padding(3, 0, 3, 0),
                    };

                    tblCvwSvs.Controls.Add(LblCvwNames[i], i, 0);
                }

                TxtCvwValues = new TTextBox[Main.CVW_NAMES.Length];
                for (int i = 0; i < TxtCvwValues?.Length; i++)
                {
                    TxtCvwValues[i] = new TTextBox(i, true, 1, "mm")
                    {
                        Dock = DockStyle.Fill,
                        Margin = new Padding(3, 0, 3, 0),
                    };
                    TxtCvwValues[i].Decimal = PV.Get.CvwSvs[i];
                    TxtCvwValues[i].LCL = (decimal)PREF.Get().SetCvwLowerLimit[i];
                    TxtCvwValues[i].UCL = (decimal)PREF.Get().SetCvwUpperLimit[i];
                    TxtCvwValues[i].KeyUp += TxtCvwValues_KeyUP;
                    if (PREF2.Get.IsSamsungMedison && SamsungMedison.CFG.Get.Enabled)
                    {
                        TxtCvwValues[i].KeyUp += TxtCvwValues_KeyUp2;
                    }
                    if (PREF2.Get.IsSkHynixIcheon)
                    {
                        TxtCvwValues[i].KeyUp += TxtCvwValues_KeyUp_SkHynixIcheon;
                    }

                    tblCvwSvs.Controls.Add(TxtCvwValues[i], i, 1);
                }
            }
            else
            {
                conveyorWidthPanel1.Visible = false;
            }
        }

        private void TxtCvwValues_KeyUp_SkHynixIcheon(object sender, KeyEventArgs e)
        {
            if (PREF2.Get.IsSkHynixIcheon && chkCvwApplyAll.Checked)
            {
                var txt = sender as TTextBox;
                if (TxtCvwValues != null &&
                    TxtCvwValues.Length >= 2 &&
                    TxtCvwValues[0] != null &&
                    TxtCvwValues[1] != null)
                {
                    if (txt.ID == 0)
                    {
                        TxtCvwValues[1].Int = TxtCvwValues[0].Int;
                    }
                    else
                    {
                        TxtCvwValues[0].Int = TxtCvwValues[1].Int;
                    }
                }
            }
        }

        private void InitializeCbbSelectedPSASetting(FluxOptionProperties[] settings)
        {
            CbbSelectedSetting_BuiltInPSA.Items.Clear();

            if (settings == null || settings.Length < 1)
                return;

            var chkException = true;

            foreach (var item in settings)
            {
                if (item.Use == true)
                {
                    chkException = false;
                    break;
                }
            }

            if (chkException == true)
            {
                return;
            }

            for (int i = 0; i < settings.Length; i++)
            {
                if (settings[i].Use)
                {
                    CbbSelectedSetting_BuiltInPSA.Items.Add($"{i + 1}_{PREF.Get().PSASettings[i].O2Level}");
                }
            }

            var index = PREF.Get().PSASettingIndex;

            if (!(0 <= index && index < settings.Length))
            {
                index = 0;
            }

            var ppm = settings[index].O2Level;

            CbbSelectedSetting_BuiltInPSA.SelectedItem = $"{index + 1}_{ppm}";
        }

        private void InitializeTempLimitTexts(TextBox[] arr)
        {
            if (arr == null)
                return;

            for (int idx = 0; idx < arr.Length; idx++)
            {
                arr[idx] = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(3), Text = "0" };
            }
        }

        private void InitializeTempLimitTexts(Main data)
        {
            var pref = PREF.Get();

            for (int i = 0; i < pref.NumHeatZone; i++)
            {
                TxtUclHeatZones[i].Text = data.RD2300_TmpErrUcl[i].ToString();
                TxtLclHeatZones[i].Text = data.RD2400_TmpErrLcl[i].ToString();
            }

            if (pref.SetFrontZoneUse)
            {
                TxtUclEntryZone.Text = data.RD2300_TmpErrUcl[pref.IdxEntryZone].ToString();
                TxtLclEntryZone.Text = data.RD2400_TmpErrLcl[pref.IdxEntryZone].ToString();
            }

            if (pref.SetCoolZoneUse)
            {
                if (PREF.Get().Options_OnlyUse1stCoolZone)
                {
                    TxtUclCoolZones[0].Text = data.RD2300_TmpErrUcl[pref.IdxCoolZone].ToString();
                    TxtLclCoolZones[0].Text = data.RD2400_TmpErrLcl[pref.IdxCoolZone].ToString();
                }
                else
                {
                    for (int i = 0; i < _coolZoneNo; i++)
                    {
                        TxtUclCoolZones[i].Text = data.RD2300_TmpErrUcl[pref.IdxCoolZone + i].ToString();
                        TxtLclCoolZones[i].Text = data.RD2400_TmpErrLcl[pref.IdxCoolZone + i].ToString();
                    }
                }
            }

            ExitZone_UpdateUI(data);
        }

        private void InitializeTempLimitControls()
        {
            // uiLabel_heatLimit1
            //uiLabel_heatLimit1.Text = "상한";
            //uiLabel_heatLimit1.Dock = DockStyle.Fill;
            //uiLabel_heatLimit1.AutoSize = false;
            //uiLabel_heatLimit1.TextAlign = ContentAlignment.MiddleLeft;
            //uiLabel_heatLimit1.Margin = new System.Windows.Forms.Padding(0);

            //uiLabel_heatLimit2
            //uiLabel_heatLimit2.Text = "하한";
            //uiLabel_heatLimit2.Dock = DockStyle.Fill;
            //uiLabel_heatLimit2.AutoSize = false;
            //uiLabel_heatLimit2.TextAlign = ContentAlignment.MiddleLeft;
            //uiLabel_heatLimit2.Margin = new System.Windows.Forms.Padding(0);

            // uiLabel_entryLimit1
            uiLabel_entryLimit1.Text = "상한";
            uiLabel_entryLimit1.Dock = DockStyle.Fill;
            uiLabel_entryLimit1.AutoSize = false;
            uiLabel_entryLimit1.TextAlign = ContentAlignment.MiddleLeft;
            uiLabel_entryLimit1.Margin = new System.Windows.Forms.Padding(0);

            // uiLabel_entryLimit2
            uiLabel_entryLimit2.Text = "하한";
            uiLabel_entryLimit2.Dock = DockStyle.Fill;
            uiLabel_entryLimit2.AutoSize = false;
            uiLabel_entryLimit2.TextAlign = ContentAlignment.MiddleLeft;
            uiLabel_entryLimit2.Margin = new System.Windows.Forms.Padding(0);

            // uiLabel_coolLimit1
            uiLabel_coolLimit1.Text = "상한";
            uiLabel_coolLimit1.Dock = DockStyle.Fill;
            uiLabel_coolLimit1.AutoSize = false;
            uiLabel_coolLimit1.TextAlign = ContentAlignment.MiddleLeft;
            uiLabel_coolLimit1.Margin = new System.Windows.Forms.Padding(0);

            // uiLabel_coolLimit2
            uiLabel_coolLimit2.Text = "하한";
            uiLabel_coolLimit2.Dock = DockStyle.Fill;
            uiLabel_coolLimit2.AutoSize = false;
            uiLabel_coolLimit2.TextAlign = ContentAlignment.MiddleLeft;
            uiLabel_coolLimit2.Margin = new System.Windows.Forms.Padding(0);

            // uiPanel_heatLimit1
            //uiPanel_heatLimit1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            //uiPanel_heatLimit1.ColumnStyles[0].SizeType = SizeType.Absolute;
            //uiPanel_heatLimit1.ColumnStyles[0].Width = 40f;

            //uiPanel_heatLimit2
            uiHeatZoneMaxTextsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiHeatZoneMaxTextsPanel.Dock = DockStyle.Fill;
            uiHeatZoneMaxTextsPanel.Margin = new System.Windows.Forms.Padding(0);
            uiHeatZoneMaxTextsPanel.ColumnStyles[0].SizeType = SizeType.Percent;
            uiHeatZoneMaxTextsPanel.ColumnStyles[0].Width = 100f;

            //uiPanel_heatLimit3
            uiHeatZoneMinTextsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiHeatZoneMinTextsPanel.Dock = DockStyle.Fill;
            uiHeatZoneMinTextsPanel.Margin = new System.Windows.Forms.Padding(0);
            uiHeatZoneMinTextsPanel.ColumnStyles[0].SizeType = SizeType.Percent;
            uiHeatZoneMinTextsPanel.ColumnStyles[0].Width = 100f;

            // uiPanel_entryLimit1
            uiPanel_entryLimit1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiPanel_entryLimit1.ColumnStyles[0].SizeType = SizeType.Absolute;
            uiPanel_entryLimit1.ColumnStyles[0].Width = 40f;

            // uiPanel_entryLimit2
            uiEntryZoneMaxPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiEntryZoneMaxPanel.Dock = DockStyle.Fill;
            uiEntryZoneMaxPanel.Margin = new System.Windows.Forms.Padding(0);
            uiEntryZoneMaxPanel.ColumnStyles[0].SizeType = SizeType.Percent;
            uiEntryZoneMaxPanel.ColumnStyles[0].Width = 100f;

            // uiPanel_entryLimit3
            uiEntryZoneMinPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiEntryZoneMinPanel.Dock = DockStyle.Fill;
            uiEntryZoneMinPanel.Margin = new System.Windows.Forms.Padding(0);
            uiEntryZoneMinPanel.ColumnStyles[0].SizeType = SizeType.Percent;
            uiEntryZoneMinPanel.ColumnStyles[0].Width = 100f;

            // uiPanel_coolLimit1
            uiPanel_coolLimit1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiPanel_coolLimit1.ColumnStyles[0].SizeType = SizeType.Absolute;
            uiPanel_coolLimit1.ColumnStyles[0].Width = 40f;

            // uiPanel_coolLimit2
            uiCoolZoneMaxTextsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiCoolZoneMaxTextsPanel.Dock = DockStyle.Fill;
            uiCoolZoneMaxTextsPanel.Margin = new System.Windows.Forms.Padding(0);
            uiCoolZoneMaxTextsPanel.ColumnStyles[0].SizeType = SizeType.Percent;
            uiCoolZoneMaxTextsPanel.ColumnStyles[0].Width = 100f;

            // uiPanel_coolLimit3
            uiCoolZoneMinTextsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiCoolZoneMinTextsPanel.Dock = DockStyle.Fill;
            uiCoolZoneMinTextsPanel.Margin = new System.Windows.Forms.Padding(0);
            uiCoolZoneMinTextsPanel.ColumnStyles[0].SizeType = SizeType.Percent;
            uiCoolZoneMinTextsPanel.ColumnStyles[0].Width = 100f;
        }

        private void InitializeTemperatureLimitText(int heatNo, int coolNo)
        {
            InitializeTempLimitControls();

            TxtUclHeatZones = new TextBox[heatNo];
            TxtLclHeatZones = new TextBox[heatNo];

            InitializeTempLimitTexts(TxtUclHeatZones);
            InitializeTempLimitTexts(TxtLclHeatZones);

            TxtUclEntryZone = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(3), Text = "0" };
            TxtLclEntryZone = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(3), Text = "0" };

            TxtUclCoolZones = new TextBox[_coolZoneNo];
            TxtLclCoolZones = new TextBox[_coolZoneNo];

            InitializeTempLimitTexts(TxtUclCoolZones);
            InitializeTempLimitTexts(TxtLclCoolZones);

            uiHeatZoneMaxTextsPanel.GrowStyle = TableLayoutPanelGrowStyle.AddColumns;
            uiHeatZoneMinTextsPanel.GrowStyle = TableLayoutPanelGrowStyle.AddColumns;
            uiCoolZoneMaxTextsPanel.GrowStyle = TableLayoutPanelGrowStyle.AddColumns;
            uiCoolZoneMinTextsPanel.GrowStyle = TableLayoutPanelGrowStyle.AddColumns;

            InitializeHeatZoneMinMaxTextsPanels(heatNo);

            uiEntryZoneMaxPanel.Controls.Add(TxtUclEntryZone, 0, 0);
            uiEntryZoneMinPanel.Controls.Add(TxtLclEntryZone, 0, 0);

            InitializeCoolZoneMinMaxTextsPanels(coolNo);

            ExitZone_InitialControls();
        }

        private void InitializeHeatZoneMinMaxTextsPanels(int heatNo)
        {

            if (PREF.Get().SetDirectionLeftToRight)
            {
                int idx, idx2;
                float width1 = uiHeatZoneMaxTextsPanel.ColumnStyles[0].Width;
                float width2 = uiHeatZoneMinTextsPanel.ColumnStyles[0].Width;

                for (idx = 1; idx < heatNo; idx++)
                {
                    uiHeatZoneMaxTextsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width1));
                    uiHeatZoneMinTextsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width2));
                }

                for (idx = 0, idx2 = 0; idx < heatNo; idx++, idx2++)
                {
                    uiHeatZoneMaxTextsPanel.Controls.Add(TxtUclHeatZones[idx], idx2, 0);
                    uiHeatZoneMinTextsPanel.Controls.Add(TxtLclHeatZones[idx], idx2, 0);
                    idx++;
                    uiHeatZoneMaxTextsPanel.Controls.Add(TxtUclHeatZones[idx], idx2, 1);
                    uiHeatZoneMinTextsPanel.Controls.Add(TxtLclHeatZones[idx], idx2, 1);
                }
            }
            else
            {
                int idx, idx2;
                float width1 = uiHeatZoneMaxTextsPanel.ColumnStyles[0].Width;
                float width2 = uiHeatZoneMinTextsPanel.ColumnStyles[0].Width;

                for (idx = 1; idx < heatNo; idx++)
                {
                    uiHeatZoneMaxTextsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width1));
                    uiHeatZoneMinTextsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width2));
                }

                for (idx = heatNo - 1, idx2 = 0; idx >= 0; idx--, idx2++)
                {
                    uiHeatZoneMaxTextsPanel.Controls.Add(TxtUclHeatZones[idx], idx2, 1);
                    uiHeatZoneMinTextsPanel.Controls.Add(TxtLclHeatZones[idx], idx2, 1);
                    idx--;
                    uiHeatZoneMaxTextsPanel.Controls.Add(TxtUclHeatZones[idx], idx2, 0);
                    uiHeatZoneMinTextsPanel.Controls.Add(TxtLclHeatZones[idx], idx2, 0);
                }

            }
        }

        private void InitializeCoolZoneMinMaxTextsPanels(int coolNo)
        {
            int idx;
            float width1 = uiCoolZoneMaxTextsPanel.ColumnStyles[0].Width;
            float width2 = uiCoolZoneMinTextsPanel.ColumnStyles[0].Width;

            for (idx = 1; idx < coolNo; idx++)
            {
                uiCoolZoneMaxTextsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width1));
                uiCoolZoneMinTextsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width2));
            }

            for (idx = 0; idx < coolNo; idx++)
            {
                uiCoolZoneMaxTextsPanel.Controls.Add(TxtUclCoolZones[idx], idx, 0);
                uiCoolZoneMinTextsPanel.Controls.Add(TxtLclCoolZones[idx], idx, 0);
            }

        }

        #endregion

        private void StartClosingTimer()
        {
            Cursor = Cursors.WaitCursor;

            btnOk.Text = Langs.TRANSFERRING_DATA;
            btnOk.ForeColor = Color.Red;
            btnOk.Click -= BtnApply_Click;

            var count = 0;
            var timer = new System.Timers.Timer(500);
            timer.AutoReset = false;
            timer.Elapsed += (s, e) =>
            {
                if (_main._plcPort.IsEmptyWriteCommands() || count > 20)
                {
                    Invoke(new Action(() =>
                    {
                        _main.AutoSaveSettings();

                        DialogResult = DialogResult.OK;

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

        public void SetPSATankValve(int v)
        {
            if (uiPsaValveDisplay != null)
            {
                uiPsaValveDisplay.SetValve(v);
            }
        }

        public void SetPSATankSwingTime(int v)
        {
            if (uiPsaValveDisplay != null)
            {
                uiPsaValveDisplay.SetPSATankSwingTime(v);
            }
        }

        public string[] GetTmpHexes(ref bool changeTemp)
        {
            var hexes = new string[2];
            var values = new ArrayList();
            var totalCount = 0;

            hexes[0] = "";
            hexes[1] = "";

            WD.Get.Tmps = new float[32];

            for (int i = 0; i < TxtValHeatZones?.Length; i++)
            {
                if (TxtValHeatZones[i].Enabled)
                {
                    int val = TxtValHeatZones[i].GetIntValue();
                    if (!changeTemp && val != _main.SV_TMP[_main.GetIdx_ZoneAdr(totalCount)])
                        changeTemp = true;

                    var val1 = (decimal)Data.DecimalPointable.Get().MultiplyTen(val);
                    var val2 = TempOffset.Get.ConvertValueDisplayToReal(i, val1);

                    WD.Get.Tmps[_main.GetIdx_ZoneAdr(totalCount)] = (float)val2;
                    values.Add(val2.ToHex());

                    totalCount++;
                }
            }

            if (PREF.Get().SetFrontZoneUse)
            {
                int val = TxtValEntryZone.GetIntValue();

                if (!changeTemp && val != _main.SV_TMP[_main.GetIdx_ZoneAdr(totalCount)])
                    changeTemp = true;

                var val1 = (decimal)Data.DecimalPointable.Get().MultiplyTen(val);
                var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF.Get().IdxEntryZone, val1);

                WD.Get.Tmps[PREF.Get().IdxEntryZone] = (float)val2;
                values.Add(val2.ToHex());


                totalCount++;
            }

            if (PREF.Get().SetCoolZoneUse)
            {
                if (PREF.Get().Options_OnlyUse1stCoolZone)
                {
                    int val = TxtValCoolZones[0].GetIntValue();

                    if (!changeTemp && val != _main.SV_TMP[_main.GetIdx_ZoneAdr(totalCount)])
                        changeTemp = true;

                    var val1 = (decimal)Data.DecimalPointable.Get().MultiplyTen(val);
                    var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF.Get().IdxCoolZone, val1);

                    WD.Get.Tmps[PREF.Get().IdxCoolZone] = (float)val2;
                    values.Add(val2.ToHex(4));

                    totalCount++;
                }
                else
                {
                    for (int i = 0; i < PREF.Get().NumCoolZone; i++)
                    {
                        int val = TxtValCoolZones[i].GetIntValue();

                        if (!changeTemp && val != _main.SV_TMP[_main.GetIdx_ZoneAdr(totalCount)])
                            changeTemp = true;

                        var val1 = (decimal)Data.DecimalPointable.Get().MultiplyTen(val);
                        var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF.Get().IdxCoolZone + i, val1);

                        WD.Get.Tmps[PREF.Get().IdxCoolZone + i] = (float)val2;
                        values.Add(val2.ToHex(4));

                        totalCount++;
                    }
                }
            }

            if (PREF2.Get.UseExitZone)
            {
                var val = TxtValExitZone.Text.ToInt();

                if (!changeTemp && val != _main.SV_TMP[PREF2.Get.IndexExitZone])
                {
                    changeTemp = true;
                }

                var val1 = (decimal)Data.DecimalPointable.Get().MultiplyTen(val);
                var val2 = TempOffset.Get.ConvertValueDisplayToReal(PREF2.Get.IndexExitZone, val1);

                WD.Get.Tmps[PREF2.Get.IndexExitZone] = (float)val2;
                values.Add(val2.ToHex());

                totalCount++;
            }

            var tcChannels = PREF.Get().SetHardwareChannelAssigns;

            for (int i = 0; i < 32; i++)
            {
                int index = Array.IndexOf(tcChannels, i);// hwcas.IndexOf( i );
                if (index >= 0 && index < values.Count)
                {
                    if (i < 16)
                    {
                        hexes[0] += (string)values[index];
                    }
                    else
                    {
                        hexes[1] += (string)values[index];
                    }
                }
                else
                {
                    if (i < 16)
                    {
                        hexes[0] += PREF.Get().SetSVTempNotChannelAssigns[i].ToHex();
                    }
                    else
                    {
                        hexes[1] += PREF.Get().SetSVTempNotChannelAssigns[i].ToHex();
                    }
                }
            }

            return hexes;
        }

        public string GetConveyorWidthHex()
        {
            bool changeConveyorWidth = false;
            return GetConveyorWidthHex(ref changeConveyorWidth);
        }

        public string GetConveyorWidthHex(ref bool changeCvw)
        {
            var value = "";

            for (int i = 0; i < TxtCvwValues?.Length; i++)
            {
                if (!changeCvw)
                {
                    if (TxtCvwValues[i].Decimal.OutOfRange(PV.Get.CvwToleranceLcl[i], PV.Get.CvwToleranceUcl[i]))
                    {
                        changeCvw = true;
                    }
                }
                value += Convert.ToInt32(TxtCvwValues[i].Float * 10).ToHex();
            }

            return value;
        }

        //public string GetConveyorSpeedHex()
        //{
        //    var value = "";

        //    for (int i = 0; i < uiConveyorSpeedTexts?.Length; i++)
        //    {
        //        value += ((int) _main.ConvertCvsToMilimeter(uiConveyorSpeedTexts[i].GetFloat())).ToHex();
        //    }

        //    return value;
        //}

        public int GetCvs(int idx)
        {
            return (int)_main.ConvertCvsToMilimeter(TxtValCvss[idx].GetFloat());
        }

        public string GetAirHex(ref bool changeO2)
        {
            var value = TxtValAir.GetFloat();

            if (!PREF.Get().SetAirMode && uiN2ModeOptionRadio.Checked)
            {
                //changeO2 = uiMain.AirSv_Unconverted != value;
                changeO2 = PV.Get.AirSv != value;
            }

            if (RdoPercentUnitOption.Checked)
            {
                value = value * 10000; // % => ppm 환산
            }

            if (PREF.Get().OPT_UseFloatPointForN2)
            {
                value *= 10f; // 소수점 1자리 기능 사용 시 환산
            }

            return value.ToHex();
        }

        public string GetInverterHex()
        {
            string value = "";
            string v1 = "";
            for (int i = 0; i < TxtValBlowers.Length; i++)
            {
                v1 = String.Format("{0:X4}", _main.ApplyBlowerValue(TxtValBlowers[i].GetIntValue()));
                value += (v1 + v1);
            }
            return value;
        }

        public int GetD39Hex(bool changeTmp)
        {
            int d39 = 0;

            d39 = d39.SetBit(REF.D39.B00_TMP_ACTIVATE_SWITCH, changeTmp);
            d39 = d39.SetBit(REF.D39.B01_ALM_ACTIVATE_SWITCH);
            d39 = d39.SetBit(REF.D39.B02_BMS_ACTIVATE_SWITCH);
            d39 = d39.SetBit(REF.D39.B03_AIR_ACTIVATE_SWITCH);
            d39 = d39.SetBit(REF.D39.B09_AIR_MODE, uiN2ModeOptionRadio.Checked);
            d39 = d39.SetBit(REF.D39.B10_AIR_PERCENT, RdoPercentUnitOption.Checked);
            d39 = d39.SetBit(REF.D39.B11_AIR_PPM, RdoPpmUnitOption.Checked);
            d39 = d39.SetBit(REF.D39.B12_SUB_MOTOR_OFF_SWITCH, uiOnlyCool1On.Checked);

            return d39;
        }


        private void ApplySettings()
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

            if (!IsAllSettingsValid())
            {
                MessageBox.Show(Langs.MESSAGE_SET_VALUE_IS_INCORRECT_PLEASE_RE_ENTER, "TSM_Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ApplySetting_BuiltInPSA();

            //PREF.Get().SetN2SupplyType = RdoN2SupplyNormal.Checked ? PREF.N2_SUPPLY_NORMAL :
            //                             RdoN2SupplyControl.Checked && RdoN2SupplyControl.Enabled ? PREF.N2_SUPPLY_FLUX :
            //                             PREF.N2_SUPPLY_NORMAL;

            // 추가: 현재 PSA 탭 입력값을 자동운전 재전송 기준값에도 저장한다.
            if (!SaveCurrentPsaTimingForAutoRun())
            {
                MessageBox.Show(
                    "PSA 시간 설정값이 올바르지 않아 저장할 수 없습니다.",
                    "TSM Reflow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (TabBuiltInPSA != null)
            {
                PREF.Get().SetPSAModeChange = uiPsaEnableCheck.Checked;
            }

            _main.SetAutoCleanBtnEnabled();

            // 260408 버그 수정
            PREF.Get().SetZoneTopName = uiTopHeatZoneNameText.Text;
            PREF.Get().SetZoneBotName = uiBotHeatZoneNameText.Text;
            PREF.Get().SetZoneFrontName = uiEntryZoneNameText.Text;
            PREF.Get().SetZoneCoolName = uiCoolZoneNameText.Text;
            PREF2.Get.N2ModeName = uiN2ModeNameSet.Text; //lkb 김걸진과장님 요청 n2모드 이름 변경할 수 있게 수정

            PREF.Set();

            PREF2.Get.UseConfirmationMessageForCvw = uiUseConfirmationMessageForCvw.Checked;
            PREF2.Get.UseConfirmationMessageForAcw = uiUseConfirmationMessageForAcw.Checked;
            PREF2.Get.ExitZoneName = TxtExitZoneName.Text;
            PREF2.Get.IsSmemaIntervalSec = RdoSmemaIntervalSec.Checked;

            // 260307 jdh %<->ppm 설정시 MMI에 표시되는 데이터 오류 수정
            PREF2.Get.PpmUnitOption = RdoPpmUnitOption.Checked;

            // 외부 PSA(LS/XGT, RS-485) UI 값을 PREF2에 반영합니다.
            // PREF2.Set() 직전에 호출되어야 디스크 직렬화에 포함됩니다.
            // 통신 전송은 [설정 전송 TEST] 또는 PSA [테스트] 버튼에서 수행하며,
            // 여기서는 저장만 합니다(현장 연결 불안정 시 통신 에러 누적 방지).
            ApplyExternalPsaSettingsUiToPref2();

            PREF2.Set();

            WritePlc();

            StartClosingTimer();
        }

        /// <summary>
        /// PSA 탭의 현재 시간 설정값을 자동운전 시 재전송 기준값에도 반영합니다.
        /// 
        /// 이유:
        /// - [설정 전송 TEST]는 화면값을 바로 외부 PSA로 전송하므로 성공할 수 있음.
        /// - 하지만 자동운전 진입 시 WritePLC_PSASettings()는 화면값이 아니라
        ///   PREF.Get().PSASettings / _D234_PSASwingTimes 기준으로 다시 전송함.
        /// - 따라서 저장 버튼 시점에 화면값, PREF, PREF2, _D234 캐시를 같이 맞춰야
        ///   자동운전 때 디폴트값으로 롤백되지 않음.
        /// </summary>
        private bool SaveCurrentPsaTimingForAutoRun()
        {
            if (TabBuiltInPSA == null)
            {
                return true;
            }

            if (TxtBuiltInPSA_SwingTime == null ||
                TxtBuiltInPSA_VentTime == null ||
                TxtBuiltInPSA_VentDelayTime == null ||
                TxtBuiltInPSA_EqTime == null ||
                TxtBuiltInPSA_SwingDelayTime == null)
            {
                return true;
            }

            if (TxtBuiltInPSA_SwingTime.HasError ||
                TxtBuiltInPSA_VentDelayTime.HasError ||
                TxtBuiltInPSA_EqTime.HasError ||
                TxtBuiltInPSA_SwingDelayTime.HasError)
            {
                return false;
            }

            // Vent Time은 Swing - VentDelay - EQ - SwingDelay 기준으로 재계산
            SetTxtPSAVentTime(true);

            int swingSec = TxtBuiltInPSA_SwingTime.GetIntValue();
            int ventSec = TxtBuiltInPSA_VentTime.GetIntValue();
            int ventDelaySec = TxtBuiltInPSA_VentDelayTime.GetIntValue();
            int eqSec = TxtBuiltInPSA_EqTime.GetIntValue();
            int swingDelaySec = TxtBuiltInPSA_SwingDelayTime.GetIntValue();

            if (ventSec < 0)
            {
                ventSec = swingSec - ventDelaySec - eqSec - swingDelaySec;
            }

            if (ventSec < 0)
            {
                ventSec = 0;
            }

            int index = PREF.Get().PSASettingIndex;

            if (ChkUsePSASettings.Checked &&
                CbbSelectedSetting_BuiltInPSA != null &&
                CbbSelectedSetting_BuiltInPSA.SelectedItem != null)
            {
                string[] parts = CbbSelectedSetting_BuiltInPSA.SelectedItem.ToString().Split('_');
                if (parts.Length > 0)
                {
                    int no = parts[0].ToInt();
                    if (no > 0)
                    {
                        index = no - 1;
                    }
                }
            }

            // 자동운전 TryResolvePsaSwingTiming()이 읽는 Swing 기준값
            if (PREF.Get().PSASettings != null &&
                index >= 0 &&
                index < PREF.Get().PSASettings.Length)
            {
                PREF.Get().PSASettingIndex = index;
                PREF.Get().PSASettings[index].SwingTimeD234 = swingSec;
            }

            // 외부 PSA에서 D234 read-back이 아직 갱신되지 않은 상황 대비.
            // 자동운전 계산에서 fallback/default로 떨어지지 않게 PREF2에도 저장.
            PREF2.Get.ExternalPSAVentDelayTimeSec = ventDelaySec;
            PREF2.Get.ExternalPSAEqTimeSec = eqSec;
            PREF2.Get.ExternalPSASwingDelayTimeSec = swingDelaySec;

            // 현재 실행 중인 Main 캐시도 즉시 갱신.
            // 저장 직후 자동운전으로 넘어가도 _D234_PSASwingTimes 구값을 쓰지 않게 함.
            if (_main != null &&
                _main._D234_PSASwingTimes != null &&
                _main._D234_PSASwingTimes.Length >= 5)
            {
                _main._D234_PSASwingTimes[0] = swingSec * 10;
                _main._D234_PSASwingTimes[1] = ventSec * 10;
                _main._D234_PSASwingTimes[2] = ventDelaySec * 10;
                _main._D234_PSASwingTimes[3] = eqSec * 10;
                _main._D234_PSASwingTimes[4] = swingDelaySec * 10;
            }

            try
            {
                Debugs.Get.MMI.Info(
                    "[PSA] Save current PSA timing for auto-run. " +
                    "Index=" + index + ", " +
                    "Swing=" + swingSec + ", " +
                    "Vent=" + ventSec + ", " +
                    "VentDelay=" + ventDelaySec + ", " +
                    "EQ=" + eqSec + ", " +
                    "SwingDelay=" + swingDelaySec);
            }
            catch
            {
            }

            return true;
        }

        private void LoadSwingTime()
        {
            if (_isPsaEnabled && uiPsaValveDisplay != null)
            {
                if (ChkUsePSASettings.Checked && ChkUsePSASettings.Enabled)
                {
                    if (CbbSelectedSetting_BuiltInPSA.SelectedItem != null)
                    {
                        var splited = CbbSelectedSetting_BuiltInPSA.SelectedItem.ToString().Split('_');
                        var i = splited[0].ToInt() - 1;

                        if (0 <= i && i < PREF.Get().PSASettings.Length)
                        {
                            TxtBuiltInPSA_SwingTime.SetValue(PREF.Get().PSASettings[i].SwingTimeD234);
                            SetTxtPSAVentTime(true);
                        }
                    }
                }
                else
                {
                    TxtBuiltInPSA_SwingTime.SetValue(_main._D234_PSASwingTimes[0] / 10);
                }
            }
        }

        private void InitializePSASettings()
        {
            ChkUsePSASettings.Checked = PREF.Get().UsePSASettings;

            InitializeCbbSelectedPSASetting(PREF.Get().PSASettings);

            LoadPSASetting();

            ShowUI_AboutBuiltInPSA();

            LoadSwingTime();
        }

        /// <summary>
        /// PSA 전송/저장/D234 계산에 사용할 최종 시간값입니다.
        /// Eco PSA 사용 시 SwingTime은 PREF.Get().PSASettings[선택인덱스]에서 가져오고,
        /// VentDelay/EQ/SwingDelay는 기존 PSA 상세 시간 입력값을 사용합니다.
        /// </summary>
        private sealed class PsaTimingSnapshot
        {
            public int SettingIndex;
            public bool FromEcoPsa;

            public int SwingSec;
            public int VentSec;
            public int VentDelaySec;
            public int EqSec;
            public int SwingDelaySec;

            public int SwingRaw10 { get { return SwingSec * 10; } }
            public int VentRaw10 { get { return VentSec * 10; } }
            public int VentDelayRaw10 { get { return VentDelaySec * 10; } }
            public int EqRaw10 { get { return EqSec * 10; } }
            public int SwingDelayRaw10 { get { return SwingDelaySec * 10; } }
        }

        /// <summary>
        /// Eco PSA 설정을 사용할 수 있는 상태인지 확인합니다.
        /// </summary>
        private bool IsEcoPsaTimingSelected()
        {
            return ChkUsePSASettings != null &&
                   ChkUsePSASettings.Checked &&
                   CbbSelectedSetting_BuiltInPSA != null &&
                   CbbSelectedSetting_BuiltInPSA.SelectedItem != null &&
                   PREF.Get().PSASettings != null &&
                   PREF.Get().PSASettings.Length > 0;
        }

        /// <summary>
        /// 현재 선택된 Eco PSA 인덱스를 반환합니다.
        /// 선택값이 없으면 PREF.Get().PSASettingIndex를 사용합니다.
        /// </summary>
        private int GetSelectedEcoPsaSettingIndex()
        {
            int index = PREF.Get().PSASettingIndex;

            try
            {
                if (CbbSelectedSetting_BuiltInPSA != null &&
                    CbbSelectedSetting_BuiltInPSA.SelectedItem != null)
                {
                    string[] parts = CbbSelectedSetting_BuiltInPSA.SelectedItem.ToString().Split('_');
                    if (parts.Length > 0)
                    {
                        int no = parts[0].ToInt();
                        if (no > 0)
                        {
                            index = no - 1;
                        }
                    }
                }
            }
            catch
            {
            }

            if (PREF.Get().PSASettings == null ||
                index < 0 ||
                index >= PREF.Get().PSASettings.Length)
            {
                return -1;
            }

            return index;
        }

        /// <summary>
        /// 현재 UI/선택 상태 기준으로 PSA 최종 시간값을 만든다.
        /// 
        /// 중요:
        /// - Eco PSA 사용 시 SwingTime은 Eco PSA 테이블에서 가져온다.
        /// - PSA 상세 시간값으로 Eco PSA 테이블을 덮어쓰지 않는다.
        /// - VentTime은 Swing - VentDelay - EQ - SwingDelay로 계산한다.
        /// </summary>
        private PsaTimingSnapshot GetEffectivePsaTimingFromUi(bool applyToTextBoxes)
        {
            if (TabBuiltInPSA == null)
            {
                return null;
            }

            if (TxtBuiltInPSA_SwingTime == null ||
                TxtBuiltInPSA_VentTime == null ||
                TxtBuiltInPSA_VentDelayTime == null ||
                TxtBuiltInPSA_EqTime == null ||
                TxtBuiltInPSA_SwingDelayTime == null)
            {
                return null;
            }

            bool fromEcoPsa = IsEcoPsaTimingSelected();
            int selectedIndex = GetSelectedEcoPsaSettingIndex();

            int swingSec;

            if (fromEcoPsa && selectedIndex >= 0)
            {
                // 핵심: Eco PSA가 원본이다.
                // PSA 화면값으로 PREF.Get().PSASettings[]를 덮어쓰지 않는다.
                swingSec = PREF.Get().PSASettings[selectedIndex].SwingTimeD234;
            }
            else
            {
                if (TxtBuiltInPSA_SwingTime.HasError)
                {
                    return null;
                }

                swingSec = TxtBuiltInPSA_SwingTime.GetIntValue();
            }

            if (swingSec <= 0)
            {
                return null;
            }

            if (TxtBuiltInPSA_VentDelayTime.HasError ||
                TxtBuiltInPSA_EqTime.HasError ||
                TxtBuiltInPSA_SwingDelayTime.HasError)
            {
                return null;
            }

            int ventDelaySec = TxtBuiltInPSA_VentDelayTime.GetIntValue();
            int eqSec = TxtBuiltInPSA_EqTime.GetIntValue();
            int swingDelaySec = TxtBuiltInPSA_SwingDelayTime.GetIntValue();

            int ventSec = swingSec - ventDelaySec - eqSec - swingDelaySec;
            if (ventSec < 0)
            {
                ventSec = 0;
            }

            if (applyToTextBoxes)
            {
                TxtBuiltInPSA_SwingTime.SetValue(swingSec);
                TxtBuiltInPSA_VentTime.SetValue(ventSec);
            }

            return new PsaTimingSnapshot
            {
                SettingIndex = selectedIndex,
                FromEcoPsa = fromEcoPsa,

                SwingSec = swingSec,
                VentSec = ventSec,
                VentDelaySec = ventDelaySec,
                EqSec = eqSec,
                SwingDelaySec = swingDelaySec
            };
        }

        /// <summary>
        /// 현재 Eco PSA 선택값을 실제 PSA 런타임 캐시에 반영합니다.
        /// 
        /// 목적:
        /// - 저장 직후 자동운전으로 넘어가도 _main._D234_PSASwingTimes 구값/디폴트값을 쓰지 않게 함.
        /// - 단, PREF.Get().PSASettings[] 원본 테이블은 절대 수정하지 않음.
        /// </summary>
        private bool ApplySelectedEcoPsaToPsaRuntimeCache()
        {
            PsaTimingSnapshot timing = GetEffectivePsaTimingFromUi(true);
            if (timing == null)
            {
                return false;
            }

            if (timing.FromEcoPsa && timing.SettingIndex >= 0)
            {
                PREF.Get().PSASettingIndex = timing.SettingIndex;
            }

            if (_main != null &&
                _main._D234_PSASwingTimes != null &&
                _main._D234_PSASwingTimes.Length >= 5)
            {
                _main._D234_PSASwingTimes[0] = timing.SwingRaw10;
                _main._D234_PSASwingTimes[1] = timing.VentRaw10;
                _main._D234_PSASwingTimes[2] = timing.VentDelayRaw10;
                _main._D234_PSASwingTimes[3] = timing.EqRaw10;
                _main._D234_PSASwingTimes[4] = timing.SwingDelayRaw10;
            }

            // 외부 PSA 자동전송 fallback 기준값도 동일하게 맞춘다.
            PREF2.Get.ExternalPSAVentDelayTimeSec = timing.VentDelaySec;
            PREF2.Get.ExternalPSAEqTimeSec = timing.EqSec;
            PREF2.Get.ExternalPSASwingDelayTimeSec = timing.SwingDelaySec;

            try
            {
                Debugs.Get.MMI.Info(
                    "[PSA] Eco PSA -> PSA timing. " +
                    "FromEcoPsa=" + timing.FromEcoPsa + ", " +
                    "Index=" + timing.SettingIndex + ", " +
                    "Swing=" + timing.SwingSec + ", " +
                    "Vent=" + timing.VentSec + ", " +
                    "VentDelay=" + timing.VentDelaySec + ", " +
                    "EQ=" + timing.EqSec + ", " +
                    "SwingDelay=" + timing.SwingDelaySec);
            }
            catch
            {
            }

            return true;
        }

        private void NotifyPsaEnabledChanged()
        {
            _isPsaEnabled = PREF.Get().UsePSA && _main._d42.IsBitOn(4);

            if (_isPsaEnabled)
            {
                uiPsaValveDisplay = new PsaValveDisplay();
                uiPsaValveDisplay.Location = new Point(28, 30);
                uiPsaValveDisplayPanel1.Controls.Add(uiPsaValveDisplay);
                uiPsaEnableCheck.Checked = PREF.Get().SetPSAModeChange;

                TxtBuiltInPSA_SwingTime.SetValue(_main._D234_PSASwingTimes[0] / 10);
                TxtBuiltInPSA_VentTime.SetValue(_main._D234_PSASwingTimes[1] / 10);
                TxtBuiltInPSA_VentDelayTime.SetValue(_main._D234_PSASwingTimes[2] / 10);
                TxtBuiltInPSA_EqTime.SetValue(_main._D234_PSASwingTimes[3] / 10);
                TxtBuiltInPSA_SwingDelayTime.SetValue(_main._D234_PSASwingTimes[4] / 10);

                uiPsaTestButton.ForeColor = (_main._d35 & REF.B12) == REF.B12 ? Color.Red : Color.Black;

                SetTxtPSAVentTime(false);
            }
            else
            {
                psaTab.TabPages.Remove(TabBuiltInPSA);
                TabBuiltInPSA = null;
            }
        }

        private void ShowUI_AboutBuiltInPSA()
        {
            bool visible = ChkUsePSASettings.Checked;

            CbbSelectedSetting_BuiltInPSA.Visible = visible;

            LblSwingTime_PSA.Visible = visible;
            LblFlow1_PSA.Visible = visible;
            LblFlow3_PSA.Visible = visible;
            LblFlow2_PSA.Visible = visible;
            LblO2Level_PSA.Visible = visible;

            //RdoN2SupplyControl.Enabled = visible;


        }

        private void LoadPSASetting()
        {
            if (CbbSelectedSetting_BuiltInPSA.SelectedItem != null)
            {
                var splited = CbbSelectedSetting_BuiltInPSA.SelectedItem.ToString().Split('_');
                var i = splited[0].ToInt() - 1;

                if (0 <= i && i < PREF.Get().PSASettings.Length)
                {
                    var setting = PREF.Get().PSASettings[i];

                    LblSwingTime_PSA.Text = setting.SwingTimeD234.ToString();             // Swing Time (seconds)
                    LblFlow1_PSA.Text = setting.Flow.ToString();                  // L/min. Liter Per Minute.
                    LblFlow2_PSA.Text = (setting.Flow * 0.06f).ToString();        // m3/h. Cubic Meter Per Hour.
                    LblFlow3_PSA.Text = (setting.Flow * 2.11888f).ToString();     // SCFH. Standard Cubic Feet Per Hour.
                    LblO2Level_PSA.Text = setting.O2Level.ToString();             // O2 ppm.
                }
            }
        }

        private void ApplySetting_BuiltInPSA()
        {
            if (ChkUsePSASettings.Checked)
            {
                if (CbbSelectedSetting_BuiltInPSA.SelectedItem != null)
                {
                    var str = CbbSelectedSetting_BuiltInPSA.SelectedItem.ToString().Split('_');
                    var no = str[0].ToInt();
                    PREF.Get().PSASettingIndex = no - 1;
                }
            }

            PREF.Get().UsePSASettings = ChkUsePSASettings.Checked;

            if (PREF.Get().UsePSASettings)
            {
                PV.Get.SetSetting_PSA();
            }
        }

        private void InitializeZoneAndCleanSettingPanels()
        {
            pnlCoolZone.Visible = _coolZoneNo > 0;
            pnlEntryZone.Visible = _entryZoneNo > 0;
            pnlExitZone.Visible = PREF2.Get.UseExitZone;

            //if( _cleanZoneNo == 0 )
            //{
            //    uiCleanSettingPanel1.Enabled = false;
            //}

            //if (!ACMSettings.Get.IsUsed)
            //{
            //    uiCleanSettingPanel1.Enabled = false;
            //}
        }

        private void ApplyTempLimitSettings()
        {
            //var pref = PREF.Get();
            //var tmps2 = Data.Temperature2.Get();

            //for (int i = 0; i < pref.NumHeatZone; i++)
            //{
            //    tmps2.LoLimit[i] = uiHeatZoneMinTexts[i].Text.ToInt();
            //    tmps2.UpLimit[i] = uiHeatZoneMaxTexts[i].Text.ToInt();
            //}

            //for (var i = 0; i < pref.NumEntryZone; i++)
            //{
            //    tmps2.LoLimit[pref.IdxEntryZone] = uiEntryZoneMinText.Text.ToInt();
            //    tmps2.UpLimit[pref.IdxEntryZone] = uiEntryZoneMaxText.Text.ToInt();
            //}
            //if (PREF.Get().Options_OnlyUse1stCoolZone)
            //{
            //    tmps2.LoLimit[pref.IdxCoolZone] = uiCoolZoneMinTexts[0].Text.ToInt();
            //    tmps2.UpLimit[pref.IdxCoolZone] = uiCoolZoneMaxTexts[0].Text.ToInt();
            //}
            //else
            //{
            //    for (int i = 0; i < pref.NumCoolZone; i++)
            //    {
            //        tmps2.LoLimit[pref.IdxCoolZone + i] = uiCoolZoneMinTexts[i].Text.ToInt();
            //        tmps2.UpLimit[pref.IdxCoolZone + i] = uiCoolZoneMaxTexts[i].Text.ToInt();
            //    }
            //}

            //ExitZone_ApplySV(tmps2);


        }

        private void WritePlc()
        {
            var changeTmp = false;
            var tmpSv = GetTmpHexes(ref changeTmp);
            var changeO2 = false;
            var d39 = GetD39Hex(changeTmp);
            var d40 = PLC.Get[DM.D40_SWITCH];
            var plc = new Dictionary<DM, string>();

            #region Change Cvw Acw
            var willChangeCvw1 = false;
            var willChangeCvw2 = false;
            var willChangeAcw1 = false;
            var willChangeAcw2 = false;

            if (PREF2.Get.IsCvw1Enabled)
            {
                var isSvChangedCvw1 = PV.Get.CvwSvs[0] != TxtCvwValues[0].Decimal;
                var isOutOfToleranceRangeOfCvw1 = PV.Get.CvwPvs[0].OutOfRange(TxtCvwValues[0].Decimal - PV.Get.D159CvwTolerance, TxtCvwValues[0].Decimal + PV.Get.D159CvwTolerance);
                willChangeCvw1 = isSvChangedCvw1 || isOutOfToleranceRangeOfCvw1;
                if (PV.Get.PcbExists[0])
                {
                    willChangeCvw1 = false;
                    Debugs.Get.MMI.Info("1레인에서 제품이 생산 중이므로 폭 변경 명령을 취소합니다.");
                }

                if (willChangeCvw1)
                {
                    plc.Add(DM.D282_SV_CVW1, (TxtCvwValues[0].Float * 10).ToHex());
                    d39 = d39.SetBit(REF.D39.B04_CVW1_ACTIVATE_SWITCH);
                }

                if (PREF.Get().IsSingleAcwEnabled)
                {
                    var isSvChangedAcw1 = PV.Get.AcwSvs[0] != (decimal)TxtValAcws[0].GetFloat();
                    var isOutOfToleranceRangeOfAcw1 = PV.Get.AcwPvs[0].OutOfRange((decimal)TxtValAcws[0].GetFloat() - PV.Get.AcwTolerance, (decimal)TxtValAcws[0].GetFloat() + PV.Get.AcwTolerance);
                    willChangeAcw1 = isSvChangedAcw1 || isOutOfToleranceRangeOfAcw1;
                    if (PV.Get.PcbExists[0])
                    {
                        willChangeAcw1 = false;
                        Debugs.Get.MMI.Info("1레인에서 제품이 생산 중이므로 안티 폭 변경 명령을 취소합니다.");
                    }

                    if (willChangeCvw1 || willChangeAcw1)
                    {
                        plc.Add(DM.D283_SV_CVW2, (TxtValAcws[0].GetFloat() * 10).ToHex());
                        d39 = d39.SetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                    }
                }

                if (PREF.Get().IsDualAcwEnabled)
                {
                    var isSvChangedAcw1 = PV.Get.AcwSvs[0] != (decimal)TxtValAcws[0].GetFloat();
                    var isOutOfToleranceRangeOfAcw1 = PV.Get.AcwPvs[0].OutOfRange((decimal)TxtValAcws[0].GetFloat() - PV.Get.AcwTolerance, (decimal)TxtValAcws[0].GetFloat() + PV.Get.AcwTolerance);
                    willChangeAcw1 = isSvChangedAcw1 || isOutOfToleranceRangeOfAcw1;
                    if (PV.Get.PcbExists[0])
                    {
                        willChangeAcw1 = false;
                        Debugs.Get.MMI.Info("1레인에서 제품이 생산 중이므로 안티 폭 변경 명령을 취소합니다.");
                    }

                    if (willChangeCvw1 || willChangeAcw1)
                    {
                        plc.Add(DM.D8200_ACW_SV1, (TxtValAcws[0].GetFloat() * 10).ToHex());
                        d40 = d40.SetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                    }
                }
            }

            if (PREF2.Get.IsCvw2Enabled)
            {
                var isSvChangedCvw2 = PV.Get.CvwSvs[1] != TxtCvwValues[1].Decimal;
                var isOutOfToleranceRangeOfCvw2 = PV.Get.CvwPvs[1].OutOfRange(TxtCvwValues[1].Decimal - PV.Get.D159CvwTolerance, TxtCvwValues[1].Decimal + PV.Get.D159CvwTolerance);
                willChangeCvw2 = isSvChangedCvw2 || isOutOfToleranceRangeOfCvw2;
                if (PV.Get.PcbExists[1])
                {
                    willChangeCvw2 = false;
                    Debugs.Get.MMI.Info("2레인에서 제품이 생산 중이므로 폭 변경 명령을 취소합니다.");
                }

                if (willChangeCvw2)
                {
                    plc.Add(DM.D283_SV_CVW2, (TxtCvwValues[1].Float * 10).ToHex());
                    d39 = d39.SetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                }

                if (PREF.Get().IsDualAcwEnabled)
                {
                    var isSvChangedAcw2 = PV.Get.AcwSvs[1] != (decimal)TxtValAcws[1].GetFloat();
                    var isOutOfToleranceRangeOfAcw2 = PV.Get.AcwPvs[1].OutOfRange((decimal)TxtValAcws[1].GetFloat() - PV.Get.AcwTolerance, (decimal)TxtValAcws[1].GetFloat() + PV.Get.AcwTolerance);
                    willChangeAcw2 = isSvChangedAcw2 || isOutOfToleranceRangeOfAcw2;
                    if (PV.Get.PcbExists[1])
                    {
                        willChangeAcw2 = false;
                        Debugs.Get.MMI.Info("2레인에서 제품이 생산 중이므로 안티 폭 변경 명령을 취소합니다.");
                    }

                    if (willChangeCvw2 || willChangeAcw2)
                    {
                        if (PREF.Get().IsDualAcwEnabled)
                        {
                            plc.Add(DM.D8300_ACW_SV2, (TxtValAcws[1].GetFloat() * 10).ToHex());
                            d40 = d40.SetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);
                        }
                    }
                }
            }

            // 폭 변경을 할 것인지 물어본다. 변경을 하지 않는다면 폭 변경을 중지한다.
            if (willChangeCvw1 || willChangeCvw2)
            {
                if (PREF2.Get.UseConfirmationMessageForCvw)
                {
                    if (TsmLangs.No == MsgBox2.ShowDialog(this, "TSM Reflow", Langs.MESSAGE_CONVEYOR_WIDTH_ADJUST, TsmLangs.Yes, TsmLangs.No))
                    {
                        if (PREF2.Get.IsCvw1Enabled) d39 = d39.ResetBit(REF.D39.B04_CVW1_ACTIVATE_SWITCH);
                        if (PREF2.Get.IsCvw2Enabled) d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);

                        //if(willChangeAcw1 || willChangeAcw2)
                        //{
                        //    if(PREF2.Get.UseConfirmationMessageForAcw)
                        //    {
                        //        if(TsmLangs.No == MsgBox2.ShowDialog(this, "TSM Reflow", Langs.MESSAGE_ANTI_CONVEYOR_WIDTH_ADJUST, TsmLangs.Yes, TsmLangs.No))
                        //        {
                        //            if(PREF2.Get.IsCvw1Enabled && PREF.Get().IsSingleAcwEnabled) d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                        //            if(PREF2.Get.IsCvw1Enabled && PREF.Get().IsDualAcwEnabled) d40 = d40.ResetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                        //            if(PREF2.Get.IsCvw2Enabled && PREF.Get().IsDualAcwEnabled) d40 = d40.ResetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);
                        //        }
                        //    }
                        //}
                    }
                }
            }
            if (willChangeAcw1 || willChangeAcw2)
            {
                if (PREF2.Get.UseConfirmationMessageForAcw)
                {
                    if (TsmLangs.No == MsgBox2.ShowDialog(this, "TSM Reflow", Langs.MESSAGE_ANTI_CONVEYOR_WIDTH_ADJUST, TsmLangs.Yes, TsmLangs.No))
                    {
                        if (PREF2.Get.IsCvw1Enabled && PREF.Get().IsSingleAcwEnabled) d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                        if (PREF2.Get.IsCvw1Enabled && PREF.Get().IsDualAcwEnabled) d40 = d40.ResetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                        if (PREF2.Get.IsCvw2Enabled && PREF.Get().IsDualAcwEnabled) d40 = d40.ResetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);
                    }
                }
            }

            //// 제품이 생산 중이면 폭 변경을 중지한다.
            //if (PREF2.Get.IsCvw1Enabled && PV.Get.PcbExists[0])
            //{
            //    d39 = d39.ResetBit(REF.D39.B04_CVW1_ACTIVATE_SWITCH);
            //    if (PREF.Get().IsSingleAcwEnabled)
            //    {
            //        d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
            //    }
            //    if (PREF.Get().IsDualAcwEnabled)
            //    {
            //        d40 = d40.ResetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
            //    }
            //}
            //if (PREF2.Get.IsCvw2Enabled && PV.Get.PcbExists[1])
            //{
            //    d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
            //    if (PREF.Get().IsDualAcwEnabled)
            //    {
            //        d40 = d40.ResetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);
            //    }
            //}
            #endregion

            if (PREF2.Get.IsCvs1Enabled && !PV.Get.PcbExists[0]) plc.Add(DM.D284_SV_CVS1, GetCvs(0).ToHex());
            if (PREF2.Get.IsCvs2Enabled && !PV.Get.PcbExists[1]) plc.Add(DM.D285_SV_CVS2, GetCvs(1).ToHex());

            plc.Add(DM.D200_16CH_SV_TMP01, tmpSv[0]);
            plc.Add(DM.D216_16CH_SV_TMP16, tmpSv[1]);
            plc.Add(DM.D264_SV_BMS1, GetInverterHex());
            plc.Add(DM.D287_SV_AIR, GetAirHex(ref changeO2));
            plc.Add(DM.D260_SV_SMEMA_INTERVAL, GetSmemaIntervalHex());
            //plc.Add(DM.D239_SV_PSAFlowValveVoltage, GetD239_PSAFlowValveVoltage());
            plc.Add(DM.D234_5CH_SV_PSASwingTime, GetD234_SwingTime_BuiltInPSA());

            if (PREF.Get().useEachTmpAlarm)
            {
                #region Tmp Errors
                WD.Get.ClearTmpErrs();

                #region Save Data
                var pref = PREF.Get();
                for (int i = 0; i < pref.NumHeatZone; i++)
                {
                    WD.Get.TmpErrUcls[i] = TxtUclHeatZones[i].Text.ToInt();
                    if (PREF.Get().UseNewHanyoungController)
                        WD.Get.TmpErrLcls[i] = TxtLclHeatZones[i].Text.ToInt();
                    else
                        WD.Get.TmpErrLcls[i] = -TxtLclHeatZones[i].Text.ToInt();
                }
                for (var i = 0; i < pref.NumEntryZone; i++)
                {
                    WD.Get.TmpErrUcls[pref.IdxEntryZone] = TxtUclEntryZone.Text.ToInt();
                    if (PREF.Get().UseNewHanyoungController)
                        WD.Get.TmpErrLcls[pref.IdxEntryZone] = TxtLclEntryZone.Text.ToInt();
                    else
                        WD.Get.TmpErrLcls[pref.IdxEntryZone] = -TxtLclEntryZone.Text.ToInt();
                }
                if (PREF.Get().Options_OnlyUse1stCoolZone)
                {
                    WD.Get.TmpErrUcls[pref.IdxCoolZone] = TxtUclCoolZones[0].Text.ToInt();
                    if (PREF.Get().UseNewHanyoungController)
                        WD.Get.TmpErrLcls[pref.IdxCoolZone] = TxtLclCoolZones[0].Text.ToInt();
                    else
                        WD.Get.TmpErrLcls[pref.IdxCoolZone] = -TxtLclCoolZones[0].Text.ToInt();
                }
                else
                {
                    for (int i = 0; i < pref.NumCoolZone; i++)
                    {
                        WD.Get.TmpErrUcls[pref.IdxCoolZone + i] = TxtUclCoolZones[i].Text.ToInt();
                        if (PREF.Get().UseNewHanyoungController)
                            WD.Get.TmpErrLcls[pref.IdxCoolZone + i] = TxtLclCoolZones[i].Text.ToInt();
                        else
                            WD.Get.TmpErrLcls[pref.IdxCoolZone + i] = -TxtLclCoolZones[i].Text.ToInt();
                    }
                }
                if (PREF2.Get.UseExitZone)
                {
                    WD.Get.TmpErrUcls[PREF2.Get.IndexExitZone] = TxtUclExitZone.Text.ToInt();
                    if (PREF.Get().UseNewHanyoungController)
                        WD.Get.TmpErrLcls[PREF2.Get.IndexExitZone] = TxtLclExitZone.Text.ToInt();
                    else
                        WD.Get.TmpErrLcls[PREF2.Get.IndexExitZone] = -TxtLclExitZone.Text.ToInt();
                }
                #endregion

                var ucl = WD.Get.TmpErrUcls.Select(x => x.ToHex()).ToArray().Join("");
                var lcl = WD.Get.TmpErrLcls.Select(x => ((short)x).ToHex()).ToArray().Join("");

                plc.Add(DM.D2300_16CH_SV_TMP_UPPER_ERROR_EX + 00, ucl.Substring(00, 64));
                plc.Add(DM.D2300_16CH_SV_TMP_UPPER_ERROR_EX + 16, ucl.Substring(64, 64));

                plc.Add(DM.D2400_16CH_SV_TMP_LOWER_ERROR_EX + 00, lcl.Substring(00, 64));
                plc.Add(DM.D2400_16CH_SV_TMP_LOWER_ERROR_EX + 16, lcl.Substring(64, 64));

                Debugs.Get.MMI.Info(
                    $"온도 에러 범위 설정 변경." +
                    $"\r\n{WD.Get.TmpErrUcls.ToJson()}" +
                    $"\r\n{WD.Get.TmpErrLcls.ToJson()}");
                #endregion
                #region Tmp Warnings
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
                #endregion
            }

            _main._plcPort.Write(plc, true);

            // 설정값을 모두 전송한 뒤 기존 제어 주소 순서대로 적용 명령을 전송한다.
            _main._plcPort.Write(
                new int[]
                {
                    (int)DM.D39_SettingChanged,
                    (int)DM.D40_SWITCH,
                    (int)DM.D42_SWITCH
                },
                new string[]
                {
                    d39.ToHex(),
                    d40.ToHex(),
                    GetD42().ToHex()
                });
            WD.Set();
        }

        private bool IsAllSettingsValid()
        {
            for (int i = 0; i < TxtValHeatZones?.Length; i++)
            {
                if (TxtValHeatZones[i].HasError)
                {
                    psaTab.SelectedTab = TabControl_Setup_Temp;
                    return false;
                }
            }

            if (TxtValEntryZone?.HasError ?? false)
            {
                psaTab.SelectedTab = TabControl_Setup_Temp;
                return false;
            }

            for (int i = 0; i < TxtValCoolZones?.Length; i++)
            {
                if (TxtValCoolZones[i].HasError)
                {
                    psaTab.SelectedTab = TabControl_Setup_Temp;
                    return false;
                }
            }

            if (ExitZoneTmp_CheckError()) return false;

            for (int i = 0; i < TxtValBlowers?.Length; i++)
            {
                if (TxtValBlowers[i].HasError)
                {
                    psaTab.SelectedTab = TabControl_Setup_BlowerFan;
                    return false;
                }
            }

            for (int i = 0; i < TxtValCvss?.Length; i++)
            {
                if (TxtValCvss[i].HasError)
                {
                    psaTab.SelectedTab = TabControl_Setup_Conveyor;
                    return false;
                }
            }

            for (int i = 0; i < TxtCvwValues?.Length; i++)
            {
                if (TxtCvwValues[i].IsRangeOut)
                {
                    psaTab.SelectedTab = TabControl_Setup_Conveyor;
                    return false;
                }
            }

            for (var i = 0; i < TxtValAcws?.Length; i++)
            {
                if (TxtValAcws[i].HasError)
                {
                    psaTab.SelectedTab = TabControl_Setup_Conveyor;
                    return false;
                }
            }

            if (TxtValAir?.HasError ?? false)
            {
                psaTab.SelectedTab = TabControl_Setup_N2Air;
                return false;
            }
            /*
            if (textSMEMATime.HasError)
            {
                button1.Enabled = false;
                return;
            }*/
            //if (textN2StopTime.HasError) {
            //  customTabContorl1.SelectedTab = TabControl_Setup_N2Air;
            //  return false;
            //}
            //if (textPcbStopSv.HasError) {
            //customTabContorl1.SelectedTab = TabControl_Setup_Conveyor;
            //return false;
            //}

            //if( TabControl_Setup_Clean != null )
            //{
            //    if( textCleanTime != null && textCleanTime.Enabled && textCleanTime.HasError )
            //    {
            //        psaTab.SelectedTab = TabControl_Setup_Clean;
            //        return false;
            //    }

            //    if( uiCleanTexts != null )
            //    {
            //        for( int i = 0; i < uiCleanTexts.Length; i++ )
            //        {
            //            if( uiCleanTexts[i].HasError )
            //            {
            //                psaTab.SelectedTab = TabControl_Setup_Clean;
            //                return false;
            //            }
            //        }
            //    }
            //}

            if (TabBuiltInPSA != null)
            {
                if (SetTxtPSAVentTime(false))
                {
                    psaTab.SelectedTab = TabBuiltInPSA;
                    return false;
                }
            }

            return true;
        }

        private void NotifyAirModeOptionChanged()
        {
            var b = uiN2ModeOptionRadio.Checked;

            RdoPercentUnitOption.Enabled = b;
            RdoPpmUnitOption.Enabled = b;
            TxtValAir.Enabled = b;

            b = uiN2ModeOptionRadio.Checked && PREF.Get().UsePSA;
            uiEmbeddedPsaOptionPanel1.Enabled = b;

            //RdoN2SupplyControl.Enabled = (b && ChkUsePSASettings.Checked);
        }

        private void ComputePcbStopTime()
        {
            int b = uiTxt_PcbSize.GetIntValue();
            try
            {
                b = (60 * b) / Convert.ToInt32(uiTxt_CVS.Text);
            }
            catch
            {
            }
            uiComputedPcbStopTimeText.Text = (b + 10).ToString();
        }

        private void SetGlobalLanguage()
        {
            this.Text = Langs.SETUP;

            label1.Text = Langs.TOP;
            label2.Text = Langs.BOTTOM;
            TabControl_Setup_Temp.Text = Langs.OVEN_SETTING_DIALOG_TAB_TEMP_SETTING;
            TabControl_Setup_BlowerFan.Text = Langs.OVEN_SETTING_DIALOG_TAB_BLOWERFAN;
            TabControl_Setup_Conveyor.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER;
            TabControl_Setup_N2Air.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR;

            //if( TabControl_Setup_Clean != null )
            //{
            //    TabControl_Setup_Clean.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN;
            //}
            if (TabBuiltInPSA != null)
            {
                TabBuiltInPSA.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA;
            }
            label_Setup_TabTemp_Oven.Text = Langs.OVEN_SETTING_DIALOG_TAB_TEMP_SETTING_OVEN;
            label_Setup_TabTemp_InputZone.Text = Langs.OVEN_SETTING_DIALOG_TAB_TEMP_SETTING_FRONT_ZONE;
            label_Setup_TabTemp_CoolingZone.Text = Langs.OVEN_SETTING_DIALOG_TAB_TEMP_SETTING_COOL_ZONE;
            label_Setup_TabBlowerFan_Blower.Text = Langs.OVEN_SETTING_DIALOG_TAB_BLOWERFAN_BLOWERFAN + " (" + PREF.Get().GetBlowerUnitString() + ")";
            label_Setup_TabBlowerFan_Cooling.Text = Langs.OVEN_SETTING_DIALOG_TAB_BLOWERFAN_COOL;
            label5.Text = Langs.OVEN_SETTING_DIALOG_TAB_BLOWERFAN_BLOWERFAN;
            //label_Setup_TabBlowerFan_Cooling_Cooling.Text = Langs.OVEN_SETTING_DIALOG_TAB_BLOWERFAN_COOL;
            label_Setup_TabConveyor_CVS.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER_CVS + " (" + PREF.Get().GetCvsUnitString() + ")";
            label_Setup_TabConveyor_CVW.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER_CVW;
            conveyerTestButton.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER_CVW_BUTTON;
            label_Setup_TabConveyor_BoardStopTime.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER_PCB_STOP;
            label9.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER_PCB_STOP_INSPECTION_TIME;
            label4.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER_PCB_STOP_BOARD_SIZE;
            label7.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER_PCB_STOP_CVS;
            label12.Text = Langs.OVEN_SETTING_DIALOG_TAB_CONVYER_PCB_STOP_VIRTURE_TIME;
            uiN2SettingTitleLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_AIR_INFO;
            uiAirModeOptionGroup.Text = Langs.LOGIN_DIALLOG_GROUPBOX_MODE_SELECT;
            uiAirUnitOptionLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_AIR_INFO_AIR_DENSITY_SETTING;
            uiO2InterlockLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_AIR_INFO_PRODUCT_INPUT_O2_INTERLOCK_SETTING;
            uiSmemaIntervalTitleLabel.Text = Langs.ALARM_LELVEL_SETUP_OPTION;
            uiSmemaIntervalLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_OPTION_SMEMA_TIME;
            uiOnlyCool1On.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_OPTION_ONLY_FIRTS_FAN_START;
            ChkUsePSASettings.Text = Langs.USE;
            uiEmbeddedPsaSettingTitleLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_FLOW_RATE;
            label_Setup_TabN2Air_N2FlowRate_No.Text = Langs.NUMBER;
            label_Setup_TabN2Air_N2FlowRate_Volt.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_FLOW_RATE_FLOW_RATE + "[" + Langs.UNIT_FLOWRATE_L_PER_MIN + "]";
            label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_FLOW_RATE_FLOW_RATE + "[" + Langs.UNIT_FLOWRATE_CUBE_PER_HOUR + "]";
            label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_FLOW_RATE_FLOW_RATE + "[" + Langs.UNIT_FLOWRATE_SCFH + "]";
            label_Setup_TabN2Air_N2FlowRate_O2PPM.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_FLOW_RATE_O2 + "[" + Langs.PPM + "]";
            uiEmbeddedPsaSettingApplyButton.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2_FLOW_RATE_BUTTON;
            //label18.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2SUPPLY;
            //RdoN2SupplyNormal.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2SUPPLY_GENERAL;
            //RdoN2SupplyControl.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2SUPPLY_FLOW_RATE;
            //uiCleanSettingTitleLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN_USE_SETTING;
            //label_Setup_TabClean_UseSetting_OperatingTime.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN_USE_SETTING_RUN_TIME;
            //label_Setup_TabClean_UseSetting_OperatingTimeLimit.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN_USE_SETTING_RUN_TIME_UNIT;
            //label_Setup_TabClean_UseSetting_Setting.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN_USE_SETTING_SETTING;
            //groupbox_Setup_TabClean_UseSetting_AfterOperation.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN_USE_SETTING_AFTER_WORK;
            //radiobox_Setup_TabClean_UseSetting_ChangeAutoStop.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN_USE_SETTING_AFTER_WORK_AUTOSTOP;
            //radiobox_Setup_TabClean_UseSetting_ChangeAutoMode.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN_USE_SETTING_AFTER_WORK_AUTO;
            //radiobox_Setup_TabClean_UseSetting_ChangeManualMode.Text = Langs.OVEN_SETTING_DIALOG_TAB_CLEAN_USE_SETTING_AFTER_WORK_MANUAL;
            psaSettingsLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING;
            uiPsaSettingsGroup.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_SETTING_TIME;
            uiPsaSwingTimeLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_SWING_TIME;
            uiPsaVentTimeLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_VENT_TIME;
            uiPsaVentDelayTimeLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_VENT_DELAY_TIME;
            uiPsaEqTimeLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_EQ_TIME;
            uiPsaSwingDelayTimeLabel.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_SWING_DELAY_TIME;
            uiPsaEnableCheck.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_ON_OFF;
            uiPsaDefaultButton.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_BUTTON_DEFAULT;
            uiPsaTestButton.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA_SETTING_BUTTON_TEST;

            uiPsaEnableCheckLabel1.Text = Langs.MESSAGE_PSA_ON_WHEN_AUTO_CLEAN_MODE_TO_CHANGED;
            uiPsaEnableCheckLabel2.Text = Langs.MESSAGE_PSA_OFF_WHEN_AUTOSTOP_STOP_MODE_TO_CHANGED;

            tabPage1.Text = Langs.OVEN_SETTING_DIALOG_TAB_ZONE_NAME;
            label32.Text = Langs.OVEN_SETTING_DIALOG_TAB_ZONE_NAME;
            label35.Text = Langs.OVEN_SETTING_DIALOG_TAB_ZONE_NAME_TOP_ZONE_NAME;
            label33.Text = Langs.OVEN_SETTING_DIALOG_TAB_ZONE_NAME_BOT_ZONE_NAME;
            label28.Text = Langs.OVEN_SETTING_DIALOG_TAB_ZONE_NAME_FRONT_ZONE_NAME;
            label29.Text = Langs.OVEN_SETTING_DIALOG_TAB_ZONE_NAME_COOL_ZONE_NAME;
            labelN2ModeName.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2_MODE_NAME;

            btnOk.Text = Langs.BUTTON_OK;
            buttonCancel.Text = Langs.BUTTON_CANCEL;

            uiGrp_UpTmpErr.Text = Langs.TmpUpperLimit1;
            uiGrp_LoTmpErr.Text = Langs.TmpLowerLimit1;
            uiLabel_entryLimit1.Text = Langs.TmpUpperLimit1;
            uiLabel_entryLimit2.Text = Langs.TmpLowerLimit1;
            uiLabel_coolLimit1.Text = Langs.TmpUpperLimit1;
            uiLabel_coolLimit2.Text = Langs.TmpLowerLimit1;
            uiButton_heatAllApply.Text = Langs.TmpAllApply;
            uiButton_coolAllApply.Text = Langs.TmpAllApply;

            uiAutoAcwTitle.Text = Langs.AutoAcwTitle;

            uiUseConfirmationMessageForAcw.Text = Langs.UseConfirmationMessage;
            uiUseConfirmationMessageForCvw.Text = Langs.UseConfirmationMessage;
        }

        private void SetTempLimitEnabled(bool bShow)
        {
            uiGrp_UpTmpErr.Visible = bShow;
            uiGrp_LoTmpErr.Visible = bShow;
            uiPanel_entryLimit1.Visible = bShow;
            uiPanel_coolLimit1.Visible = bShow;
        }

        private bool SetTxtPSAVentTime(bool isVentTimeSet)
        {
            bool error = false;

            if (TabBuiltInPSA == null)
            {
                return error;
            }

            if (TxtBuiltInPSA_SwingTime.HasError)
            {
                error = true;
            }

            if (TxtBuiltInPSA_VentDelayTime.HasError)
            {
                error = true;
            }

            if (TxtBuiltInPSA_EqTime.HasError)
            {
                error = true;
            }

            if (TxtBuiltInPSA_SwingDelayTime.HasError)
            {
                error = true;
            }

            if (isVentTimeSet)
            {
                int v = TxtBuiltInPSA_SwingTime.GetIntValue() - TxtBuiltInPSA_VentDelayTime.GetIntValue() - TxtBuiltInPSA_EqTime.GetIntValue() - TxtBuiltInPSA_SwingDelayTime.GetIntValue();

                if (v < 0)
                {
                    v = 0;
                }

                TxtBuiltInPSA_VentTime.SetValue(v);
            }

            return error;
        }

        private bool IsRange(int index, int maxIndex)
        {
            if (0 < index && index <= maxIndex)
                return true;
            else
                return false;
        }

        private int GetD42()
        {
            int d42 = _main._d42;
            if (!PREF.Get().SetAirMode)
            {
                if (uiO2ModeOptionRadio.Checked)
                {
                    //d42 = REF.SetOff( d42, REF.A04 );
                    d42 = d42.SetBit(REF.D42.B04_PSA_ENA, false);
                }
                else if (PREF.Get().UsePSA)
                {
                    //d42 = REF.SetOn( d42, REF.A04 );
                    d42 = d42.SetBit(REF.D42.B04_PSA_ENA, true);
                }
            }

            return d42;
        }

        //private string GetD239_PSAFlowValveVoltage()
        //{
        //    try
        //    {
        //        if (!PREF.Get().SetAirMode &&
        //            ChkUsePSASettings.Enabled &&
        //            ChkUsePSASettings.Checked)
        //        {
        //            var splited = CbbSelectedSetting_BuiltInPSA.SelectedItem.ToString().Split('_');
        //            var index = splited[0].ToInt() - 1;

        //            if (0 <= index && index < PREF.Get().PSASettings.Length)
        //            {
        //                var valveVoltage = PREF.Get().PSASettings[index].FlowValveD239 * VOLTAGE_FACTOR;

        //                return valveVoltage.ToHex();
        //            }
        //        }
        //    }
        //    catch
        //    {
        //    }

        //    return "0000";
        //}

        private string GetD234_SwingTime_BuiltInPSA()
        {
            if (TabBuiltInPSA == null)
            {
                return null;
            }

            PsaTimingSnapshot timing = GetEffectivePsaTimingFromUi(true);
            if (timing == null)
            {
                return null;
            }

            return timing.SwingRaw10.ToHex() +
                   timing.VentRaw10.ToHex() +
                   timing.VentDelayRaw10.ToHex() +
                   timing.EqRaw10.ToHex() +
                   timing.SwingDelayRaw10.ToHex();
        }

        private void InitializeAntiConveyorWidthControls()
        {
            if (PREF.Get().AcwUsed)
            {
                acwPanel1.Visible = true;

                uiAntiConveyorWidthEnabledCheck = new CheckBox[PREF.Get().AcwCnt];
                uiAntiConveyorWidthLabels = new Label[PREF.Get().AcwCnt];
                TxtValAcws = new NTextBox[PREF.Get().AcwCnt];

                var width = uiAutoAcwNamePanel.Width / PREF.Get().AcwCnt - 5;
                for (var i = 0; i < PREF.Get().AcwCnt; i++)
                {
                    uiAntiConveyorWidthLabels[i] = GetNewLabelForAntiConveyorWidth(i, width);
                    uiAntiConveyorWidthEnabledCheck[i] = GetNewCheckBoxForAntiConveyorWidth(i, uiAntiConveyorWidthLabels[i].Right);
                    TxtValAcws[i] = GetNewTextBoxForAntiConveyorWidth(i, width);

                    uiAutoAcwNamePanel.Controls.Add(uiAntiConveyorWidthLabels[i]);
                    uiAutoAcwValuePanel.Controls.Add(TxtValAcws[i]);
                    uiAutoAcwNamePanel.Controls.Add(uiAntiConveyorWidthEnabledCheck[i]);
                }

                uiAcwEnabledCheck_CheckedChanged(null, null);
            }
            else
            {
                acwPanel1.Visible = false;
            }
        }

        //private void ACW_UpdateUI()
        //{
        //    if (PREF.Get().AcwUsed)
        //    {
        //        for (var i = 0; i < PREF.Get().AcwCnt; i++)
        //        {
        //            uiAntiConveyorWidthLabels[i].Text = PREF.Get().AcwNames[i];

        //            TxtAcwValues[i].SetValue((double) PV.Get.AcwSvs[i]);
        //            TxtAcwValues[i].SetMax = (double) PV.Get.CvwSvs[i] - 50.0f;
        //            TxtAcwValues[i].SetMin = (double) PREF.Get().AcwOrg;
        //        }
        //    }
        //}

        private void uiAcwEnabledCheck_CheckedChanged(object s, EventArgs e)
        {
            for (var i = 0; i < uiAntiConveyorWidthEnabledCheck?.Length; i++)
            {
                if (uiAntiConveyorWidthEnabledCheck[i].Checked)
                {
                    TxtValAcws[i].Enabled = true;
                    TxtValAcws[i].SetMin = (double)PREF.Get().AcwOrg;
                    TxtValAcws[i].SetValue((double)PV.Get.AcwSvs[i]);
                }
                else
                {
                    TxtValAcws[i].Enabled = false;
                    TxtValAcws[i].SetMin = (double)PREF.Get().AcwOrg;
                    TxtValAcws[i].SetValue((double)PREF.Get().AcwOrg);
                }
            }
        }

        private CheckBox GetNewCheckBoxForAntiConveyorWidth(int i, int location)
        {
            var chk = new CheckBox();

            chk.Text = "Use";
            chk.TextAlign = ContentAlignment.MiddleRight;
            chk.Size = new Size(50, uiAutoAcwNamePanel.Height);
            chk.Location = new Point(location, 0);
            chk.CheckAlign = ContentAlignment.MiddleRight;
            chk.Checked = PV.Get.AcwSvs[i] > PREF.Get().AcwOrg ? true : false;
            chk.CheckedChanged += uiAcwEnabledCheck_CheckedChanged;

            return chk;
        }

        private Label GetNewLabelForAntiConveyorWidth(int i, int width)
        {
            var lbl = new Label();

            lbl.Text = PREF.Get().AcwNames[i];
            lbl.Size = new Size(width - 50, uiAutoAcwNamePanel.Height);
            lbl.Location = new Point(5 + (width + 5) * i, 0);
            lbl.TextAlign = ContentAlignment.MiddleLeft;

            return lbl;
        }

        private NTextBox GetNewTextBoxForAntiConveyorWidth(int i, int width)
        {
            var tbx = new NTextBox(i, (double)PV.Get.AcwSvs[i], (double)PREF.Get().AcwOrg, (float)(PV.Get.CvwSvs[i] - 50m), "mm", PREF.Get().AcwNames[i], true, 1);

            tbx.Size = new Size(width, uiAutoAcwValuePanel.Height);
            tbx.Location = new Point(5 + (width + 5) * i, 0);
            tbx.TextAlign = HorizontalAlignment.Left;

            return tbx;
        }

        private void TxtCvwValues_KeyUp2(object s, EventArgs e)
        {
            if (!PREF2.Get.IsSamsungMedison)
            {
                return;
            }
            if (!SamsungMedison.CFG.Get.Enabled)
            {
                return;
            }

            var txt = s as TTextBox;
            var id = txt.ID;

            var totalWidthLimit = SamsungMedison.CFG.Get.TotalCvWidth - SamsungMedison.CFG.Get.MinGapBetween1LaneAnd2Lane;
            var totalWidthPv = TxtCvwValues[0].Decimal + TxtCvwValues[1].Decimal;

            Debug.WriteLine($"CVW1 = {TxtCvwValues[0].Decimal}, CVW2 = {TxtCvwValues[1].Decimal}");
            Debug.WriteLine($"total width limit = {totalWidthLimit}, sum cvw = {totalWidthPv}");

            if (id == 0)
            {
                if (totalWidthPv > totalWidthLimit)
                {
                    var old = TxtCvwValues[1].Decimal;
                    TxtCvwValues[1].Decimal = totalWidthLimit - TxtCvwValues[0].Decimal;

                    MsgBox2.ShowDialog(this, "Warning", $"1 레인의 설정값이 폭 최대 범위를 초과하여 2레인 폭 설정값을 변경합니다. [{old} → {TxtCvwValues[1].Decimal}]", "OK");
                }
            }
            else
            {
                if (totalWidthPv > totalWidthLimit)
                {
                    var old = TxtCvwValues[0].Decimal;
                    TxtCvwValues[0].Decimal = totalWidthLimit - TxtCvwValues[1].Decimal;

                    MsgBox2.ShowDialog(this, "Warning", $"2 레인의 설정값이 폭 최대 범위를 초과하여 1레인 폭 설정값을 변경합니다. [{old} → {TxtCvwValues[0].Decimal}]", "OK");
                }
            }
        }

        private void chkCvwApplyAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCvwApplyAll.Checked)
            {
                if (TxtCvwValues != null && TxtCvwValues.Length == 2 &&
                    TxtCvwValues[0] != null && TxtCvwValues[1] != null)
                {
                    TxtCvwValues[1].Int = TxtCvwValues[0].Int;
                }
            }
        }

        #region SmemaInterval
        private void InitSmemaInterval()
        {
            if (PREF2.Get.IsSmemaIntervalSec)
            {
                RdoSmemaIntervalSec.Checked = true;
                TxtSmemaIntervalSec.Enabled = RdoSmemaIntervalSec.Checked;
                NumSmemaIntervalMm.Enabled = RdoSmemaIntervalMm.Checked;

                TxtSmemaIntervalSec.SetMax = 120;
                TxtSmemaIntervalSec.SetMin = 0;
                TxtSmemaIntervalSec.Enabled = PREF.Get().SetSmemaOnOff || PREF2.Get.UseSLSeongseoHermes;

            }
            else
            {
                RdoSmemaIntervalMm.Checked = true;
                TxtSmemaIntervalSec.Enabled = RdoSmemaIntervalSec.Checked;
                NumSmemaIntervalMm.Enabled = RdoSmemaIntervalMm.Checked;

                TxtSmemaIntervalSec.SetValue(PV.Get.D260SmemaInterval.ToDouble());
            }

            TxtSmemaIntervalSec.SetValue(PV.Get.D260SmemaInterval.ToDouble());
            if (!PREF.Get().SetSmemaOnOff && !PREF2.Get.UseSLSeongseoHermes)
            {
                TxtSmemaIntervalSec.SetValue(0);
                TxtSmemaIntervalSec.SetMin = 0;
            }
            NumSmemaIntervalMm.Decimal = (PV.Get.D260SmemaInterval * PV.Get.CvsSvMmPerMin[0] / 60m).Round(0);
        }

        public string GetSmemaIntervalHex()
        {
            if (PREF2.Get.IsSmemaIntervalSec)
            {
                return (TxtSmemaIntervalSec.GetIntValue() * 10).ToHex();
            }
            else
            {
                var mm = NumSmemaIntervalMm.Int;
                var mmPerMin = PV.Get.CvsSvMmPerMin[0];
                var minutes = mm / mmPerMin;
                var seconds = minutes * 60;

                Debugs.Get.MMI.Info($"{mm}");
                Debugs.Get.MMI.Info($"{mmPerMin}");
                Debugs.Get.MMI.Info($"{minutes}");
                Debugs.Get.MMI.Info($"{seconds}");

                return (seconds * 10).Round(0).ToHex();
            }
        }

        private void rdoSmemaIntervalSec_CheckedChanged(object sender, EventArgs e)
        {
            TxtSmemaIntervalSec.Enabled = RdoSmemaIntervalSec.Checked;
            NumSmemaIntervalMm.Enabled = RdoSmemaIntervalMm.Checked;
        }

        private void rdoSmemaIntervalMm_CheckedChanged(object sender, EventArgs e)
        {
            //if (rdoSmemaIntervalMm.Checked)
            //{
            //    TxtValSmemaIntervalSec.Enabled = true;
            //    numSmemaIntervalMm.Enabled = false;
            //}
        }
        #endregion
    }
}

