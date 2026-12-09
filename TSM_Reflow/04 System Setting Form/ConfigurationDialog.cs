using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;
using System.Collections;
using System.Runtime.InteropServices;
using NamkangControls;
using TSM_Reflow.Controls;
using System.Net;
using System.Net.Sockets;
using System.Globalization;
using System.Threading;
using TsmReference;
using System.Linq;

namespace TSM_Reflow
{
    public partial class ConfigurationDialog : Form
    {
        public ConfigurationDialog(Main main)
        {
            InitializeComponent();

            this.main = main;
            _preference = PREF.Get();

            AssignmentGUI();
            InitializeMovingPsaOptionControls();

            InitializeGlobalLanguage();

            InitializeTblTempOffset();
        }

        private void StartClosingTimer()
        {
            Cursor = Cursors.WaitCursor;

            BtnSave.Text = Langs.TRANSFERRING_DATA;
            BtnSave.ForeColor = Color.Red;
            BtnSave.Click -= BtnApply_Click;

            var count = 0;
            var timer = new System.Timers.Timer(500);
            timer.AutoReset = false;
            timer.Elapsed += (s, e) =>
            {
                if (main._plcPort.IsEmptyWriteCommands() || count > 20)
                {
                    Invoke(new Action(() =>
                    {
                        Applied?.Invoke(this);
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

        private void SaveConfiguration()
        {
            try
            {
                if (VisibleStep == VISIBLE_HEATER_STEP)
                {
                    int coolnumber = PREF.Get().SetCoolZoneUse ? PREF.Get().SetCoolNo : 0;
                    int maxnumber = PREF.Get().SetZoneNo > coolnumber ? PREF.Get().SetZoneNo : coolnumber;

                    if (CheckHeterSteps(maxnumber))
                    {
                        if (AskToApply() == DialogResult.OK)
                        {
                            SaveHeaterSteps();
                            PREF.Set();
                            StartClosingTimer();
                        }
                    }
                }
                else if (VisibleStep == VISIBLE_FLUX_VOLTAGE)
                {
                    if (AskToApply() == DialogResult.OK)
                    {
                        SaveSettings_PSA();

                        StartClosingTimer();
                    }
                }
                else
                {
                    _reStart = false;
                    if (AskToApply() == DialogResult.OK)
                    {
                        if (ApplyConfiguration())
                        {
                            StartClosingTimer();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                System.Diagnostics.Process.Start("notepad.exe", Debugs.Get.MMI.GetFilePath());
            }
        }

        private bool ApplyConfiguration()
        {
            if (!CheckChannelNumber())
            {
                return false;
            }

            if (uiMain_Tbx_AutoStopTime.HasError)
            {
                TabMain.SelectedTab = TabBasicPage;
                uiMain_Tbx_AutoStopTime.Focus();
                return false;
            }

            if (uiMain_Chk_LogInterval.Checked && uiMain_Tbx_LogInterval.HasError)
            {
                TabMain.SelectedTab = TabBasicPage;
                uiMain_Tbx_LogInterval.Focus();
                return false;
            }

            var selectedTab = TabMain.SelectedTab;
            TabMain.SelectedTab = TabBasicPage;

            var tcChannels = new List<int>();
            for (var i = 0; i < uiMain_Txt_TCChannels?.Length; i++)
            {
                if (uiMain_Txt_TCChannels[i].Visible)
                {
                    if (uiMain_Txt_TCChannels[i].HasError || uiMain_Txt_TCChannels[i].ForeColor == Color.Red)
                    {
                        TabMain.SelectedTab = TabBasicPage;
                        uiMain_Txt_TCChannels[i].Focus();
                        tcChannels.Clear();
                        tcChannels = null;
                        return false;
                    }
                    else
                    {
                        tcChannels.Add((uiMain_Txt_TCChannels[i].GetIntValue() - 1));
                    }
                }
            }

            var nothwcas = new List<int>();
            for (var i = 0; i < uiMain_Txt_DisableTCChannels.Length; i++)
            {
                if (uiMain_Txt_DisableTCChannels[i].Visible && uiMain_Txt_DisableTCChannels[i].HasError)
                {
                    TabMain.SelectedTab = TabBasicPage;
                    uiMain_Txt_DisableTCChannels[i].Focus();
                    nothwcas.Clear();
                    nothwcas = null;
                    return false;
                }
                else
                {
                    nothwcas.Add(uiMain_Txt_DisableTCChannels[i].GetIntValue());
                }
            }
            TabMain.SelectedTab = selectedTab;

            var length = PREF.Get().SetTempLowerTopLimit.Length;
            var templowerTop = new int[length];
            var templowerBot = new int[length];
            var tempupperTop = new int[length];
            var tempupperBot = new int[length];

            for (int i = 0; i < length; i++)
            {
                templowerTop[i] = uiLmt_Tbx_TmpTop_Lower[i].GetIntValue();
                tempupperTop[i] = uiLmt_Tbx_TmpTop_Upper[i].GetIntValue();
                templowerBot[i] = uiLmt_Tbx_TmpBot_Lower[i].GetIntValue();
                tempupperBot[i] = uiLmt_Tbx_TmpBot_Upper[i].GetIntValue();

                if (templowerTop[i] > tempupperTop[i])
                {
                    TabMain.SelectedTab = TabLimits;
                    uiLmt_Tbx_TmpTop_Lower[i].Focus();
                    return false;
                }
                if (templowerBot[i] > tempupperBot[i])
                {
                    TabMain.SelectedTab = TabLimits;
                    uiLmt_Tbx_TmpBot_Lower[i].Focus();
                    return false;
                }
            }

            PREF.Get().EntrySettingLimits[0] = Convert.ToInt32(uiTbx_EntLower.Text ?? "0");
            PREF.Get().EntrySettingLimits[1] = Convert.ToInt32(uiTbx_EntUpper.Text ?? "350");

            for (int i = 0; i < 10; i++)
            {
                PREF.Get().CoolingSettingLimits[i] = uiTbx_CoolingSettingLimits[i].GetIntValue();
            }

            length = PREF.Get().SetCvsUpperLimit.Length;

            var cvsupper = new float[length];
            var cvslower = new float[length];
            var cvwupper = new float[length];
            var cvwlower = new float[length];

            for (int i = 0; i < length; i++)
            {
                cvwlower[i] = uiLmt_Tbx_CvwLower[i].GetFloat();
                cvwupper[i] = uiLmt_Tbx_CvwUpper[i].GetFloat();
                cvslower[i] = uiLmt_Tbx_CvsLower[i].GetFloat();
                cvsupper[i] = uiLmt_Tbx_CvsUpper[i].GetFloat();

                if (cvwlower[i] > cvwupper[i])
                {
                    TabMain.SelectedTab = TabLimits;
                    uiLmt_Tbx_CvwLower[i].Focus();
                    return false;
                }
                if (cvslower[i] > cvsupper[i])
                {
                    TabMain.SelectedTab = TabLimits;
                    uiLmt_Tbx_CvsLower[i].Focus();
                    return false;
                }
            }

            length = PREF.Get().SetFanUpperLimit.Length;
            var fanupper = new int[length];
            var fanlower = new int[length];

            for (int i = 0; i < length; i++)
            {
                fanupper[i] = uiLmt_Tbx_BmsUpper[i].GetIntValue();
                fanlower[i] = uiLmt_Tbx_BmsLower[i].GetIntValue();

                if (fanlower[i] > fanupper[i])
                {
                    TabMain.SelectedTab = TabLimits;
                    uiLmt_Tbx_BmsLower[i].Focus();
                    return false;
                }
            }

            if (uiLmt_Tbx_PcbStopLower.GetIntValue() > uiLmt_Tbx_PcbStopUpper.GetIntValue())
            {
                TabMain.SelectedTab = TabLimits;
                uiLmt_Tbx_PcbStopLower.Focus();
                return false;
            }

            if (uiLmt_Tbx_LubricationMin.GetIntValue() > uiLmt_Tbx_LubricationMax.GetIntValue())
            {
                TabMain.SelectedTab = TabLimits;
                uiLmt_Tbx_LubricationMin.Focus();
                return false;
            }
            if (uiLmt_Tbx_LubricationDefault.GetIntValue() > uiLmt_Tbx_LubricationMax.GetIntValue() ||
                uiLmt_Tbx_LubricationDefault.GetIntValue() < uiLmt_Tbx_LubricationMin.GetIntValue())
            {
                TabMain.SelectedTab = TabLimits;
                uiLmt_Tbx_LubricationDefault.Focus();
                return false;
            }

            if (uiLmt_Tbx_PSASwingTimeMin.GetIntValue() > uiLmt_Tbx_PSASwingTimeMax.GetIntValue())
            {
                TabMain.SelectedTab = TabLimits;
                uiLmt_Tbx_PSASwingTimeMin.Focus();
                return false;
            }

            if (uiLmt_Tbx_N2PPMLower.GetIntValue() > uiLmt_Tbx_N2PPMUpper.GetIntValue())
            {
                TabMain.SelectedTab = TabLimits;
                uiLmt_Tbx_N2PPMLower.Focus();
                return false;
            }
            if (uiLmt_Tbx_N2PercentLower.GetIntValue() > uiLmt_Tbx_N2PercentUpper.GetIntValue())
            {
                TabMain.SelectedTab = TabLimits;
                uiLmt_Tbx_N2PercentLower.Focus();
                return false;
            }

            if (!CheckHeterSteps(uiMain_Tbx_NumZoneH.GetIntValue()))
            {
                return false;
            }

            if (!_reStart)
            {
                if (uiMain_Cbx_ReflowPort != null && uiMain_Cbx_ReflowPort.SelectedItem != null)
                {
                    _reStart = !PREF.Get().SetSequencer.Equals(uiMain_Cbx_ReflowPort.SelectedItem.ToString());
                }
            }

            if (!_reStart)
            {
                if (uiMain_Cbx_UPSPort != null && uiMain_Cbx_UPSPort.SelectedItem != null)
                {
                    _reStart = !PREF.Get().SetUPSSequencer.Equals(uiMain_Cbx_UPSPort.SelectedItem.ToString());
                }
            }

            if (!_reStart)
            {
                _reStart = PREF.Get().SetDirectionLeftToRight != !uiMain_Chk_CVDirection.Checked;
            }

            if (!_reStart)
            {
                _reStart = PREF.Get().SetZoneNo != uiMain_Tbx_NumZoneH.GetIntValue();
            }
            if (!_reStart)
            {
                _reStart = PREF.Get().SetCoolNo != uiMain_Txt_NumberOfZoneC.GetIntValue();
            }
            if (!_reStart)
            {
                _reStart = !PREF.Get().SetBlowerName.Equals(uiMain_Tbx_BmSpeedName.Text);
            }
            if (!_reStart)
            {
                _reStart = !PREF.Get().SetCvsName.Equals(uiMain_Tbx_CvSpeedName.Text);
            }
            if (!_reStart)
            {
                _reStart = !PREF.Get().SetCvwName.Equals(uiMain_Tbx_CvWidthName.Text);
            }
            if (!_reStart)
            {
                _reStart = PREF.Get().SetAirMode != uiMain_Rdo_Air.Checked;
            }
            if (!_reStart)
            {
                _reStart = PREF.Get().SetLubication != uiMain_Chk_Lubrication.Checked;
            }
            if (!_reStart)
            {
                _reStart = PREF.Get().SetCvsUnit != uiMain_Cbx_UnitCvSpeed.SelectedIndex;
            }
            if (!_reStart)
            {
                _reStart = PREF.Get().SetBlowerUnit != uiMain_Cbx_UnitBlower.SelectedIndex;
            }
            if (!_reStart)
            {
                _reStart = PREF.Get().Language != uiMain_Cbx_LanguageType.SelectedIndex;
            }
            if (!_reStart)
            {
                _reStart = PREF.Get().SetImageType != uiMain_Cbx_ThermoType.SelectedIndex;
            }
            if (!_reStart)
            {
                _reStart = PREF.Get().SetShowN2O2UpLow != uiMain_Chk_AirLmtDsp.Checked;
            }

            if (uiMain_Cbx_ReflowPort != null && uiMain_Cbx_ReflowPort.SelectedItem != null)
            {
                PREF.Get().SetSequencer = uiMain_Cbx_ReflowPort.SelectedItem.ToString();
            }
            if (uiMain_Cbx_UPSPort != null && uiMain_Cbx_UPSPort.SelectedItem != null)
            {
                PREF.Get().SetUPSSequencer = uiMain_Cbx_UPSPort.SelectedItem.ToString();
            }

            PREF.Get().SetShowInnerPurity = uiMain_Chk_InnerPurity.Checked;
            PREF.Get().SetShowN2O2UpLow = uiMain_Chk_AirLmtDsp.Checked;
            PREF.Get().SetShowIOMonitor = uiMain_Chk_IOMonitor.Checked;
            PREF.Get().SetUseUPS = uiMain_Chk_UPS.Checked;

            PREF.Get().SetShowQuickCharge = uiMain_Chk_N2Quick.Checked;
            PREF.Get().SetCompany = uiMain_Tbx_MakerName.Text;
            PREF.Get().SetType = uiMain_Tbx_ModelName.Text;
            PREF.Get().SetDirectionLeftToRight = !uiMain_Chk_CVDirection.Checked;
            PREF.Get().SetZoneNo = uiMain_Tbx_NumZoneH.GetIntValue();
            PREF.Get().SetCoolNo = uiMain_Txt_NumberOfZoneC.GetIntValue();
            PREF.Get().SetBlowerName = uiMain_Tbx_BmSpeedName.Text;
            PREF.Get().SetCvsName = uiMain_Tbx_CvSpeedName.Text;
            PREF.Get().SetCvwName = uiMain_Tbx_CvWidthName.Text;
            PREF.Get().SetAirMode = uiMain_Rdo_Air.Checked;
            PREF.Get().SetN2ModeOnly = uiMain_Chk_N2Only.Checked;
            PREF.Get().UsePSA = ChkUsePSA.Checked;
            //PREF.Get().UsePSALog = ChkUseLog_BuiltInPSA.Checked;
            //PREF.Get().UsePSATuning = ChkUseTuning_BuiltInPSA.Enabled && ChkUseTuning_BuiltInPSA.Checked;

            // 내장 PSA와 Moving PSA는 별도 옵션입니다.
            // 둘 다 켤 수 있으므로 ChkUsePSA 값을 Moving PSA에 미러링하지 않습니다.
            PREF2.Get.UseMovingPSA = GetMovingPsaOptionChecked();
            // UseExternalPSA는 PREF2 내부에서 UseMovingPSA와 같은 backing field를 쓰는 호환 alias다.
            // 여기서 별도 값을 다시 쓰지 않는다.
            PREF.Get().SetN2QuickCharge = uiMain_Chk_N2Quick.Checked;
            //radioN2.Checked = !radioAir.Checked;
            PREF.Get().SetCvwOrg = uiMain_Tbx_CVWOrg.GetIntValue();
            PREF.Get().SetTempMax = txtMaxDisplayTemp.GetIntValue();
            PREF.Get().SetPWBMonitor = txtPcbMonitorCount.GetIntValue();
            PREF.Get().SetASTime = uiMain_Tbx_AutoStopTime.GetIntValue();
            PREF.Get().SetAutoStopAfterPcOff = uiMain_Chk_PCOff.Checked;
            PREF.Get().SetLubication = uiMain_Chk_Lubrication.Checked;
            PREF.Get().SetCvsUnit = uiMain_Cbx_UnitCvSpeed.SelectedIndex;
            PREF.Get().SetBlowerUnit = uiMain_Cbx_UnitBlower.SelectedIndex;

            //260820 lkb 기존 언어와 선택한 언어를 비교한다.
            bool alarmGuideLanguageChanged = PREF.Get().Language != uiMain_Cbx_LanguageType.SelectedIndex;

            PREF.Get().Language = uiMain_Cbx_LanguageType.SelectedIndex;
            PREF.Get().LanguageName = uiMain_Cbx_LanguageType.SelectedItem.ToString();

            //260820 lkb 언어가 실제로 변경된 경우에만 알람 가이드 기본 번역을 변경한다.
            if (alarmGuideLanguageChanged) PREF2.Get.RefreshAlarmGuidesLanguage();

            PREF.Get().SetImageType = uiMain_Cbx_ThermoType.SelectedIndex;
            PREF.Get().SetCoolMotorOnOff = uiMain_Chk_CoolingOnOff.Checked;
            PREF.Get().SetSmemaOnOff = uiMain_Chk_SMEMA.Checked;
            PREF.Get().SetHeatingGraphColor = uiMain_Btn_ColorZoneH.BackColor;
            PREF.Get().SetCoolGraphColor = uiMain_Btn_ColorZoneC.BackColor;
            PREF.Get().SetFrontGraphColor = uiMain_Btn_ColorZoneE.BackColor;
            PREF.Get().SetPVLogUse = uiMain_Chk_LogInterval.Checked;
            if (PREF.Get().SetPVLogUse)
            {
                PREF.Get().SetPVLogSaveTime = uiMain_Tbx_LogInterval.GetIntValue();
            }
            PREF.Get().SetPVSubLogUse = uiMain_Chk_PVLog.Checked;
            PREF.Get().SetPVSubLogDirectory = uiMain_Tbx_PVLog.Text;
            PREF.Get().SetFDCLogUse = uiMain_Chk_FDCLog.Checked;
            PREF.Get().SetFDCLogDirectory = uiMain_Tbx_FDCLog.Text;
            PREF.Get().SetStatusLogUse = uiMain_chk_StatusLog.Checked;
            PREF.Get().SetStatusLogDirectory = uiMain_Tbx_StatusLog.Text;
            PREF.Get().ProductCountLogUse = uiMain_Chk_PrdCntLog.Checked;
            PREF.Get().ProductCountLogDirectory = uiMain_Tbx_PrdCntLog.Text;
            PREF.Get().SetLineNumber = uiMain_Tbx_Line.GetIntValue();
            PREF.Get().SetMachineLaneType = uiMain_Cbx_EquipType.SelectedItem.ToString();
            PREF.Get().SetFrontZoneUse = chkUseEntryZone.Checked;
            PREF.Get().SetCoolZoneUse = uiMain_Chk_UseZoneC.Checked;
            PREF.Get().SetTopTempControlModel = uiMain_Chk_OnlyTopTmp.Checked;
            PREF.Get().SetUseSECS_GEM = uiMain_Chk_GEM.Checked;
            PREF.Get().SetSecsGemType = uiMain_Cbx_GEMType.SelectedIndex;
            PREF.Get().SetShowLegend = uiMain_Chk_Legend.Checked;
            PREF.Get().SetUseScanner = uiMain_Chk_YURA.Checked;
            PREF.Get().NotRepaintMainDiaplay = !uiMain_Chk_BoxRepainting.Checked;
            PREF.Get().SetUseSSMC = uiMain_Chk_SSMC.Checked;
            PREF.Get().DidNewPlcCheckUse = uiMain_Cbx_PLCCheck.Checked;
            PREF.Get().UseAntiFlex = uiMain_Cbx_AntiFlex.Checked;
            PREF.Get().CompanyIndex = uiMain_Cbx_Company.SelectedIndex;
            PREF.Get().DisableBuzzer = uiMain_Cbx_DisableBuzzer.Checked;
            PREF.Get().IsCoolSvInvisible = uiMain_Chk_CoolSVInvisible.Checked;

            PREF.Get().SetTempLowerTopLimit = templowerTop;
            PREF.Get().SetTempLowerBottomLimit = templowerBot;
            PREF.Get().SetTempUpperTopLimit = tempupperTop;
            PREF.Get().SetTempUpperBottomLimit = tempupperBot;

            PREF.Get().SetCvsUpperLimit = cvsupper;
            PREF.Get().SetCvsLowerLimit = cvslower;
            PREF.Get().SetCvwUpperLimit = cvwupper;
            PREF.Get().SetCvwLowerLimit = cvwlower;

            PREF.Get().SetFanUpperLimit = fanupper;
            PREF.Get().SetFanLowerLimit = fanlower;

            PREF.Get().SetPcbStopUpperLimit = uiLmt_Tbx_PcbStopUpper.GetIntValue();
            PREF.Get().SetPcbStopLowerLimit = uiLmt_Tbx_PcbStopLower.GetIntValue();
            PREF.Get().SetPSASwingTimeMin = uiLmt_Tbx_PSASwingTimeMin.GetIntValue();
            PREF.Get().SetPSASwingTimeMax = uiLmt_Tbx_PSASwingTimeMax.GetIntValue();
            PREF.Get().SetLubricationTimes = new int[] { uiLmt_Tbx_LubricationMin.GetIntValue(), uiLmt_Tbx_LubricationMax.GetIntValue(), uiLmt_Tbx_LubricationDefault.GetIntValue() };
            PREF.Get().SetPSASwingTimeCommand = uiLmt_Tbx_PSACommand0.Text;
            PREF.Get().SetPSASwingTimeCommand1 = uiLmt_Tbx_PSACommand1.Text;
            PREF.Get().SetPpmLowerLimit = uiLmt_Tbx_N2PPMLower.GetIntValue();
            PREF.Get().SetPpmUpperLimit = uiLmt_Tbx_N2PPMUpper.GetIntValue();
            PREF.Get().SetPpmPercentUpperLimit = uiLmt_Tbx_N2PercentUpper.GetIntValue();
            PREF.Get().SetPpmPercentLowerLimit = uiLmt_Tbx_N2PercentLower.GetIntValue();

            for (int i = 0; i < InputAddr1.Length; i++)
            {
                PREF.Get().SetInputNames1[i] = InputName1[i].Text;
                PREF.Get().SetInputNames2[i] = InputName2[i].Text;
                PREF.Get().SetOutputNames1[i] = OutputName1[i].Text;
                PREF.Get().SetOutputNames2[i] = OutputName2[i].Text;
            }

            UpdateData_TmpOffset();

            SaveHeaterSteps();
            SaveSettings_PSA();

            int hexvalue = 0;
            int topSensor = 0;
            int bottomSensor = 0;
            int coolSensor = 0;
            for (int i = 0; i < ChkTopSensors.Length; i++)
            {
                hexvalue = hexvalue == 0 ? 1 : hexvalue * 2;
                if (ChkTopSensors[i].Checked)
                {
                    topSensor += hexvalue;
                }
                if (ChkBotSensors[i].Checked)
                {
                    bottomSensor += hexvalue;
                }
                if (ChkCoolSensors[i].Checked)
                {
                    coolSensor += hexvalue;
                }
            }

            PREF.Get().SetUseElectricEnergy = uiSen_Chk_ElecPower.Checked;
            PREF.Get().SetUseFlowMeter = uiSen_Chk_N2Flowrate.Checked;
            PREF.Get().SetFlowMeterUnit = uiSen_Cbx_UnitFlowrate.SelectedIndex;
            PREF.Get().SetUseMotorSensor = uiSen_Chk_MotorSensor.Checked;
            PREF2.Get.FMSOverheat_EnableMotors = chkFmsCirculatingMotors.Select(x => x.Checked).ToArray();
            PREF2.Get.FMSMotion_EnableMotors = chkFmsCoolingMotors.Select(x => x.Checked).ToArray();
            PREF2.Get.UseAutoCleaningMotors = chkAutoCleaningMotors.Select(x => x.Checked).ToArray();

            PREF.Get().SetTopMotorSensors = topSensor;
            PREF.Get().SetBottomMotorSensors = bottomSensor;
            PREF.Get().SetCoolMotorSensors = coolSensor;
            PREF.Get().SetHardwareChannelAssigns = tcChannels.ToArray();
            PREF.Get().SetSVTempNotChannelAssigns = nothwcas.ToArray();

            for (int i = 0; i < uiMaintenanceMessageTexts.Length; i++)
            {
                PREF.Get().MaintenanceMsgs[i] = uiMaintenanceMessageTexts[i].Text;
            }

            for (int i = 0; i < uiTbxList_AlarmMsg.Length; i++)
            {
                PREF.Get().AlarmMsgs[i] = uiTbxList_AlarmMsg[i].Text.Trim();
            }

            if (CmbIoMonitor.SelectedItem != null)
            {
                PREF.Get().SetIOMonitorFileName = CmbIoMonitor.SelectedItem.ToString();
            }

            PREF.Get().SetSSMCPort = uiSSMC_Tbx_Port.GetIntValue();

            PREF.Get().useEachTmpAlarm = uiOpt_Cbx_EachTmpErr.Checked;
            PREF.Get().useTmpWithDecimalPoint = uiOpt_Cbx_UseDigitTmp.Checked;
            PREF.Get().useBmsWithDecimalPoint = uiOpt_Cbx_UseDigitBms.Checked;
            PREF.Get().useRMS = uiOpt_Cbx_UseRms.Checked;
            PREF.Get().useTMS = uiOpt_Cbx_UseTms.Checked;

            PREF.Get().UseNewHanyoungController = uiOpt_Chk_NewHanyoungController.Checked;
            PREF.Get().UseSecondLogInterval = uiOpt_Chk_UseSecondLogInterval.Checked;

            PREF.Get().TestModeActivated = uiChkTestModeUsed.Checked;
            PREF.Get().ILNBUsed = uiChkILNBUsed.Checked;

            ACW_UpdateData();

            PREF.Get().RsmsEnabled = uiChk_EnableRSMS.Checked;
            PREF.Get().Options_OnlyUse1stCoolZone = uiChk_Options_OnlyUse1stCoolZone.Checked;
            PREF.Get().Options_HideEntranceZone = uiChk_Options_HideEntranceZone.Checked;
            PREF.Get().Options_HideCoolZone = uiChk_Options_HideCoolZone.Checked;
            PREF.Get().UseRTSMLink = uiChk_Options_UseSuction.Checked;
            PREF.Get().Options_UseAutoRemovePcbIcon = uiChk_Options_UseAutoRemovePcbIcon.Checked;
            PREF.Get().OPT_UseBarcodeSystem = uiChk_Options_UseBarcodeSystem.Checked;
            PREF.Get().OPT_UseFloatPointForN2 = uiChk_Options_UseFloatPointForN2.Checked;
            PREF2.Get.OPT_UseYokokawaN2Controller = uiChkOpt_UseYokokwaN2Ctrl.Checked;
            PREF.Get().OPT_UseHandScannerSystem = uiChk_Options_UseHandScannerSystem.Checked;

            // 온양 삼성전자 흡입형 리플로우 FDC 항목 임시 고정.
            PREF.Get().FDC1_2ndIvtName = uiOption_Txt_FdcBmsName.Text;
            PREF.Get().FDC1_2ndIvtPv = uiOption_Txt_FdcBmsValue.Text;

            PREF.Set();

            SavePREF2();
            main?.ApplySecsGemOptionsFromConfiguration();
            SaveTblTempOffset();
            ApplyAutoCleanSettings();
            main?.ApplyMovingPsa();

            return true;
        }

        private void ApplyAutoCleanSettings()
        {
            AutoCleanSettings.Get.IsUsed = chkUseAutoClean.Checked;
            AutoCleanSettings.Set();
        }

        private DialogResult AskToApply()
        {
            return MessageBox.Show(this, Langs.MESSAGE_APPLY, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
        }

        private Hashtable GetTableByINIFile(string filename, string path, char separator, string commentstart)
        {
            Hashtable ret = null;
            string inifile = filename;
            if (inifile != null)
            {
                string fullfilename = path + inifile + ".ini";
                try
                {
                    if (new FileInfo(fullfilename).Exists)
                    {
                        using (StreamReader sr = new StreamReader(fullfilename, Encoding.Default))
                        {
                            string line = string.Empty;
                            while ((line = sr.ReadLine()) != null)
                            {
                                int index = line.IndexOf(commentstart);
                                string[] s = index > 0 ? line.Substring(0, index).Trim().Split(separator) : line.Trim().Split(separator);
                                if (s != null)
                                {
                                    if (s.Length == 2)
                                    {
                                        if (ret == null)
                                        {
                                            ret = new Hashtable();
                                        }
                                        ret.Add(s[0].Trim(), s[1].Trim());
                                    }
                                }
                                else
                                {
                                    MessageBox.Show(Langs.MESSAGE_INI_FILE_INVALID + " [" + filename + ".ini] ", "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show(Langs.MESSAGE_INI_FILE_INVALID + " [" + filename + ".ini] ", "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Console.WriteLine(e.StackTrace);
                }
            }

            return ret;
        }

        private void ExportIOMonitorINI()
        {
            string path = Path.GetDirectoryName(Application.ExecutablePath) + "\\IO";
            string filename = "IO";
            string date = DateTime.Now.ToString("yyyyMMdd");
            string ext = ".ini";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string fullfilename = string.Empty;
            string[] files = Directory.GetFiles(path);
            int c = 0;
            if (files != null && files.Length > 0)
            {
                foreach (string fname in files)
                {
                    if (fname.Contains(date + "_" + filename))
                    {
                        c++;
                    }
                }
            }

            fullfilename = path + "\\" + date + "_" + filename + (c > 0 ? "_" + c : "") + ext;

            try
            {
                using (var st = new FileStream(fullfilename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                {
                    using (var writer = new StreamWriter(st, Encoding.UTF8))
                    {

                        writer.WriteLine("****************************************");
                        writer.WriteLine("* TSM MMI IO Monitoring System INI File");
                        writer.WriteLine("* Version 1.0");
                        writer.WriteLine("* Generate Date " + DateTime.Now.ToString("yyyy-MM-dd"));
                        writer.WriteLine("****************************************");
                        writer.WriteLine();
                        writer.WriteLine("[INPUT]");
                        int length = InputName1.Length;
                        for (int i = 0; i < length; i++)
                        {
                            writer.WriteLine(InputAddr1[i].Text + " = " + InputName1[i].Text);
                        }
                        for (int i = 0; i < length; i++)
                        {
                            writer.WriteLine(InputAddr2[i].Text + " = " + InputName2[i].Text);
                        }
                        writer.WriteLine();
                        writer.WriteLine("[OUTPUT]");
                        for (int i = 0; i < length; i++)
                        {
                            writer.WriteLine(OutputAddr1[i].Text + " = " + OutputName1[i].Text);
                        }
                        for (int i = 0; i < length; i++)
                        {
                            writer.WriteLine(OutputAddr2[i].Text + " = " + OutputName2[i].Text);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private void SetIOMonitorNames(string filename)
        {
            string path = Path.GetDirectoryName(Application.ExecutablePath) + "\\IO\\";
            Hashtable values = GetTableByINIFile(filename, path, '=', "//");
            if (values != null)
            {
                for (int i = 0; i < InputAddr1.Length; i++)
                {
                    string addr = InputAddr1[i].Text;
                    if (values[addr] != null)
                    {
                        InputName1[i].Text = values[addr].ToString();
                    }
                }

                for (int i = 0; i < InputAddr2.Length; i++)
                {
                    string addr = InputAddr2[i].Text;
                    if (values[addr] != null)
                    {
                        InputName2[i].Text = values[addr].ToString();
                    }
                }

                for (int i = 0; i < OutputAddr1.Length; i++)
                {
                    string addr = OutputAddr1[i].Text;
                    if (values[addr] != null)
                    {
                        OutputName1[i].Text = values[addr].ToString();
                    }
                }

                for (int i = 0; i < OutputAddr2.Length; i++)
                {
                    string addr = OutputAddr2[i].Text;
                    if (values[addr] != null)
                    {
                        OutputName2[i].Text = values[addr].ToString();
                    }
                }
            }
        }

        private void ChangeThermometer()
        {
            uiMain_Thermo.ImageType = Main.getImageType(uiMain_Cbx_ThermoType.SelectedIndex);
            uiMain_Thermo.SetDrawImage = uiMain_Thermo.ImageType != ImageType.TYPE8;
            uiMain_Thermo.StartColor = uiMain_Btn_ColorZoneH.BackColor;
            uiMain_Thermo.Invalidate();
        }

        private void InitializeTCChannels()
        {
            if (uiMain_Tbx_NumZoneH != null && chkUseEntryZone != null && uiMain_Txt_NumberOfZoneC != null && uiMain_Txt_TCChannels != null)
            {
                // Heating Zones.

                var channelNo = 1;
                int heatZoneCount = uiMain_Tbx_NumZoneH.GetIntValue();
                if (heatZoneCount > 16)
                {
                    heatZoneCount = 16;
                }

                for (int i = 0; i < 32; i++)
                {
                    if (uiMain_Chk_OnlyTopTmp.Checked)
                    {
                        var isTop = i % 2 != 1;
                        if (uiMain_Txt_TCChannels[i].Visible = isTop && i < heatZoneCount * 2)
                            uiMain_Txt_TCChannels[i].SetValue(channelNo++);
                    }
                    else
                    {
                        if (uiMain_Txt_TCChannels[i].Visible = i < heatZoneCount * 2)
                            uiMain_Txt_TCChannels[i].SetValue(channelNo++);
                    }
                }

                // An Entrance Zone.

                if (uiMain_Txt_TCChannels[32].Visible = chkUseEntryZone.Checked)
                    uiMain_Txt_TCChannels[32].SetValue(channelNo++);

                // Cooling Zones.

                var coolZoneCount = 0;
                if (uiChk_Options_OnlyUse1stCoolZone.Checked)
                {
                    coolZoneCount = uiMain_Chk_UseZoneC.Checked ? 1 : 0;
                }
                else
                {
                    coolZoneCount = uiMain_Chk_UseZoneC.Checked ? uiMain_Txt_NumberOfZoneC.GetIntValue() : 0;
                }
                if (5 < coolZoneCount) coolZoneCount = 5;
                for (int i = 33, j = 0; i < uiMain_Txt_TCChannels.Length; i++, j++)
                {
                    if (uiMain_Txt_TCChannels[i].Visible = j < coolZoneCount)
                        uiMain_Txt_TCChannels[i].SetValue(channelNo++);
                }

                // No Use TC Channels

                for (int i = 0; i < uiMain_Txt_DisableTCChannels.Length; i++)
                {
                    uiMain_Txt_DisableTCChannels[i].Visible = i < channelNo - 1 ? false : true;
                }

                //var index = 0;
                //for( int i = 0; i < uiMain_Txt_TCChannels.Length; i++ )
                //{
                //    if( !uiMain_Txt_TCChannels[i].Visible )
                //        continue;

                //    if( index < uiMain_Txt_DisableTCChannels.Length )
                //    {
                //        uiMain_Txt_DisableTCChannels[index++].Visible = false;
                //    }
                //}
            }
        }

        private void PassButtonClick()
        {
            if (TxtPassword.Text.Equals(PASSWORD))
            {
                PnlPassword.Visible = false;
                TabMain.Visible = true;
                BtnSave.Visible = true;
                BtnCancel.Visible = true;

                if (VisibleStep == VISIBLE_HEATER_STEP)
                {
                    TabMain.Controls.Clear();
                    {
                        UpdateGUI_HeatingStep();
                    }
                    TabMain.Controls.Add(TabHeatingStep);
                }
                else if (VisibleStep == VISIBLE_FLUX_VOLTAGE)
                {
                    TabMain.Controls.Clear();
                    {
                        LoadPSASettings();
                    }
                    TabMain.Controls.Add(TabPSA);
                }
                else
                {
                    TabMain.Controls.Clear();
                    {
                        UpdateGUI();
                    }
                    TabMain.Controls.Add(TabBasicPage);
                    TabMain.Controls.Add(TabHeatingStep);
                    TabMain.Controls.Add(TabLimits);
                    TabMain.Controls.Add(TabMsgs);
                    TabMain.Controls.Add(TabPSA);
                    TabMain.Controls.Add(TabSensors);
                    TabMain.Controls.Add(TabIOMonitor);
                    TabMain.Controls.Add(TabSSMC);
                    TabMain.Controls.Add(TabOptions1);
                    TabMain.Controls.Add(TabOptions2);
                    TabMain.Controls.Add(TabOptions3);
                    TabMain.Controls.Add(TabTempOffset);
                }
            }
            else
            {
                TxtPassword.Focus();
                TxtPassword.SelectAll();
            }
        }

        public DialogResult ShowDialog_VisibleStep(int visibleStep)
        {
            VisibleStep = visibleStep;

            return ShowDialog();
        }

        private Label GetHeaterStepLabel(string text, int x, int y)
        {
            var ret = new Label();

            ret.BackColor = Color.FromArgb(64, 64, 64);
            ret.BorderStyle = BorderStyle.FixedSingle;
            ret.Font = new Font("맑은 고딕", 8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 129);
            ret.ForeColor = Color.Red;
            ret.Location = new Point(x, y);
            ret.Size = new Size(29, 21);
            ret.Text = text;
            ret.TextAlign = ContentAlignment.MiddleCenter;

            return ret;
        }

        private CheckBox GetHeaterStepCheck(int x, int y, int heaterStep, bool isOneStep)
        {
            var ret = new CheckBox();

            ret.BackColor = Color.Turquoise;
            ret.CheckAlign = ContentAlignment.MiddleCenter;
            ret.Location = new Point(x, y);
            ret.Size = new Size(29, 21);
            ret.UseVisualStyleBackColor = false;
            ret.EnabledChanged += check_EnabledChanged;

            if (isOneStep)
            {
                if (heaterStep == TOP_HEATER_STEP) ret.CheckedChanged += checkStep1Top_CheckedChanged;
                else if (heaterStep == BOTTOM_HEATER_STEP) ret.CheckedChanged += checkStep1Bottom_CheckedChanged;
                else if (heaterStep == FRONT_HEATER_STEP) ret.CheckedChanged += checkStep1Front_CheckedChanged;
                else if (heaterStep == COOL_HEATER_STEP) ret.CheckedChanged += checkStep1Cool_CheckedChanged;
                else if (heaterStep == EXIT_HEATER_STEP) ret.CheckedChanged += ChkHeatingStep1Exit_CheckedChanged;
            }
            else
            {
                if (heaterStep == TOP_HEATER_STEP) ret.CheckedChanged += checkStep2Top_CheckedChanged;
                else if (heaterStep == BOTTOM_HEATER_STEP) ret.CheckedChanged += checkStep2Bottom_CheckedChanged;
                else if (heaterStep == FRONT_HEATER_STEP) ret.CheckedChanged += checkStep2Front_CheckedChanged;
                else if (heaterStep == COOL_HEATER_STEP) ret.CheckedChanged += checkStep2Cool_CheckedChanged;
                else if (heaterStep == EXIT_HEATER_STEP) ret.CheckedChanged += ChkHeatingStep2Exit_CheckedChanged;
            }

            return ret;
        }

        private Label GetLblAlarmMessage(string text, int x, int y)
        {
            var ret = new Label();

            ret.BackColor = Color.FromArgb(64, 64, 64);
            ret.BorderStyle = BorderStyle.FixedSingle;
            ret.Font = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point, 129);
            ret.ForeColor = SystemColors.ButtonHighlight;
            ret.Location = new Point(x, y);
            ret.Size = new Size(70, 20);
            ret.Text = text;
            ret.TextAlign = ContentAlignment.MiddleCenter;

            return ret;
        }

        private TextBox GetTxtAlarmMessage(string text, int x, int y)
        {
            var ret = new TextBox();

            ret.Font = new Font("맑은 고딕", 8F, FontStyle.Regular, GraphicsUnit.Point, 129);
            ret.ForeColor = Color.Black;
            ret.Location = new Point(x, y);
            ret.Size = new Size(200, 20);
            ret.Text = text;

            return ret;
        }

        private ArrayList GetIniFiles(ArrayList list, string path)
        {
            var dir = Path.GetDirectoryName(Application.ExecutablePath) + "\\" + path;

            if (Directory.Exists(dir))
            {
                var files = Directory.GetFiles(dir);

                if (files != null && files.Length > 0)
                {
                    foreach (string s in files)
                    {
                        if (System.IO.File.Exists(s))
                        {
                            var fname = s.Substring(s.LastIndexOf("\\") + 1);

                            fname = fname.Remove(fname.LastIndexOf("."));

                            var ext = s.Substring(s.LastIndexOf(".") + 1).ToUpper();

                            if (!string.IsNullOrEmpty(ext) && ext.Equals("INI"))
                            {
                                list.Add(fname);
                            }
                        }
                    }
                }
            }
            return list;
        }

        private ArrayList GetIoMonitorIniFile(string path)
        {
            CmbIoMonitor.Items.Clear();

            var ret = new ArrayList();
            ret = GetIniFiles(ret, path);

            return ret;
        }

        private CheckBox GetDefaultCheckBox_TabMotorSensor(int x, int y)
        {
            var ret = new CheckBox();

            ret.BackColor = Color.DarkSlateGray;
            ret.CheckAlign = ContentAlignment.MiddleCenter;
            ret.Location = new Point(x, y);
            ret.Size = new Size(29, 21);
            ret.UseVisualStyleBackColor = false;
            ret.CheckedChanged += ChkSensorCheckedChanged;

            return ret;
        }

        private TextBox GetDefaultTextBox_TabInOutMonitor(int x, int y)
        {
            var ret = new TextBox();

            ret.TextAlign = HorizontalAlignment.Center;
            ret.Location = new Point(x, y);
            ret.Size = new Size(150, 21);
            ret.Font = new Font("맑은 고딕", 7F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 129);

            return ret;
        }

        private Label GetDefaultLabel_TabInOutMonitor(int x, int y)
        {
            var ret = new Label();

            ret.TextAlign = ContentAlignment.MiddleCenter;
            ret.Location = new Point(x, y);
            ret.Size = new Size(80, 20);
            ret.ForeColor = Color.White;
            ret.BackColor = Color.FromArgb(64, 64, 64);

            return ret;
        }

        private List<int> GetHeaterSteapChecked(int step, int panel)
        {
            var returnValues = new List<int>();
            var zoneNo = uiMain_Tbx_NumZoneH.GetIntValue();
            var useTop = uiMain_Chk_OnlyTopTmp.Checked;
            var useFront = chkUseEntryZone.Checked;
            var coolNo = uiMain_Chk_UseZoneC.Checked ? uiMain_Txt_NumberOfZoneC.GetIntValue() : 0;
            var count = 0;

            for (int i = 0; i < HeaterStepTopChecks[step][panel].Length; i++)
            {
                if (zoneNo > i)
                {
                    if (HeaterStepTopChecks[step][panel][i].Checked)
                    {
                        returnValues.Add(count);
                    }
                    count++;
                }
                if (!useTop && zoneNo > i)
                {
                    if (HeaterStepBottomChecks[step][panel][i].Checked)
                    {
                        returnValues.Add(count);
                    }
                    count++;
                }
            }
            if (useFront)
            {
                if (_heatingStepEntryExitCheckBoxes[step][panel][0].Checked)
                {
                    returnValues.Add(count);
                }
                count++;
            }
            for (int i = 0; i < HeaterStepCoolChecks[step][panel].Length; i++)
            {
                if (coolNo > i)
                {
                    if (HeaterStepCoolChecks[step][panel][i].Checked)
                    {
                        returnValues.Add(count);
                    }
                    count++;
                }
            }
            if (chkUseExitZone.Checked)
            {
                if (_heatingStepEntryExitCheckBoxes[step][panel][1].Checked)
                {
                    returnValues.Add(count);
                }
                count++;
            }
            return returnValues;
        }

        private void SetHeaterSteapChecked(int step, int panel, int index)
        {
            int zonnumber = uiMain_Tbx_NumZoneH.GetIntValue();
            bool topuse = uiMain_Chk_OnlyTopTmp.Checked;
            bool frontuse = chkUseEntryZone.Checked;
            int coolnumber = uiMain_Chk_UseZoneC.Checked ? uiMain_Txt_NumberOfZoneC.GetIntValue() : 0;
            int k = 0;

            // Zone H
            for (int i = 0; i < HeaterStepTopChecks[step][panel].Length; i++)
            {
                if (zonnumber > i)
                {
                    if (index == k)
                    {
                        HeaterStepTopChecks[step][panel][i].Checked = true;
                        return;
                    }
                    k++;
                }
                if (!topuse && zonnumber > i)
                {
                    if (index == k)
                    {
                        HeaterStepBottomChecks[step][panel][i].Checked = true;
                        return;
                    }
                    k++;
                }
            }

            // Zone E
            if (frontuse)
            {
                if (index == k)
                {
                    _heatingStepEntryExitCheckBoxes[step][panel][0].Checked = true;
                    return;
                }
                k++;
            }

            // Zone C
            for (int i = 0; i < HeaterStepCoolChecks[step][panel].Length; i++)
            {
                if (coolnumber > i)
                {
                    if (index == k)
                    {
                        HeaterStepCoolChecks[step][panel][i].Checked = true;
                        return;
                    }
                    k++;
                }
            }
            if (chkUseExitZone.Checked)
            {
                if (index == k)
                {
                    _heatingStepEntryExitCheckBoxes[step][panel][1].Checked = true;
                    return;
                }
                k++;
            }
        }

        private void Names_Validated(TextBox box, Label[] labels, NTextBox[] uppers, NTextBox[] lowers)
        {
            string[] token = box.Text.Split(',');
            int count = 0;
            for (int i = 0; i < token.Length; i++)
            {
                if (token[i].Trim().Length != 0)
                {
                    count++;
                }
            }
            if (count > labels.Length)
            {
                count = labels.Length;
            }
            string text = "";
            for (int i = 0; i < count; i++)
            {
                if (token[i].Trim().Length != 0)
                {
                    labels[i].Visible = true;
                    uppers[i].Visible = true;
                    lowers[i].Visible = true;
                    labels[i].Text = token[i].Trim();
                    text += (i == 0 ? "" : ", ") + labels[i].Text;
                }
            }
            box.Text = text;

            for (int i = count; i < labels.Length; i++)
            {
                labels[i].Visible = false;
                uppers[i].Visible = false;
                lowers[i].Visible = false;
            }
        }

        private bool CheckChannelNumber()
        {
            int channelNumber = uiMain_Tbx_NumZoneH.GetIntValue();
            if (!uiMain_Chk_OnlyTopTmp.Checked)
            {
                channelNumber += uiMain_Tbx_NumZoneH.GetIntValue();
            }
            if (chkUseEntryZone.Checked)
            {
                channelNumber += 1;
            }
            if (uiMain_Chk_UseZoneC.Checked)
            {
                channelNumber += uiMain_Txt_NumberOfZoneC.GetIntValue();
            }
            if (channelNumber > 32)
            {
                MessageBox.Show(Langs.MESSAGE_YOU_CAN_NOT_USE_MORE_THAN_32_CHANNELS, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Error);
                uiMain_Tbx_NumZoneH.Focus();
                return false;
            }
            return true;
        }

        private bool SaveSettings_PSA()
        {
            for (int i = 0; i < CtrPSASettings.Length; i++)
            {
                PREF.Get().PSASettings[i].SwingTimeD234 = CtrPSASettings[i].PSASwingTime;
                PREF.Get().PSASettings[i].Flow = CtrPSASettings[i].Flux;
                PREF.Get().PSASettings[i].O2Level = CtrPSASettings[i].O2Level;
                PREF.Get().PSASettings[i].CycleTime = (int)CtrPSASettings[i].CycleTime;
                PREF.Get().PSASettings[i].Use = CtrPSASettings[i].Use;
            }

            PREF.Set();

            return true;
        }

        private bool CheckHeterSteps(int maxnumber)
        {
            for (int i = 0; i < HeaterStepLabels.Length; i++)
            {
                for (int k = 0; k < maxnumber; k++)
                {
                    if (HasStepError(i, k))
                    {
                        TabMain.SelectedTab = TabHeatingStep;
                        tabControl2.SelectedTab = i == 0 ? tabPage5 : tabPage6;
                        HeaterStepTopChecks[i][0][k].Focus();
                        return false;
                    }
                }
            }
            return true;
        }

        private void SaveHeaterSteps()
        {
            int[][][] ret = new int[2][][];

            for (int step = 0; step < 2; step++)
            {
                ret[step] = new int[3][];
                for (int panel = 0; panel < 3; panel++)
                {
                    List<int> ret1 = GetHeaterSteapChecked(step, panel);

                    if (ret1.Count > 0)
                    {
                        ret[step][panel] = new int[ret1.Count];
                        for (int k = 0; k < ret1.Count; k++)
                        {
                            ret[step][panel][k] = ret1[k];
                        }
                    }
                }
            }
            PREF.Get().SetHeaterSteps = ret;
        }

        private void HeatStep_Validated()
        {
            if (HeaterStepTopChecks != null && HeaterStepTopChecks[0] != null && HeaterStepTopChecks[0].Length > 0)
            {
                int zonnumber = uiMain_Tbx_NumZoneH.GetIntValue();
                bool topuse = uiMain_Chk_OnlyTopTmp.Checked;
                bool frontuse = chkUseEntryZone.Checked;
                int coolnumber = uiMain_Chk_UseZoneC.Checked ? uiChk_Options_OnlyUse1stCoolZone.Checked ? 1 : uiMain_Txt_NumberOfZoneC.GetIntValue() : 0;

                for (int i = 0; i < HeaterStepTopChecks.Length; i++)
                {
                    bool haserror = false;
                    for (int j = 0; j < HeaterStepTopChecks[i].Length; j++)
                    {
                        for (int k = 0; k < HeaterStepCoolChecks[i][j].Length; k++)
                        {
                            HeaterStepCoolChecks[i][j][k].Visible = coolnumber > k;
                        }
                        for (int k = 0; k < HeaterStepTopChecks[i][j].Length; k++)
                        {
                            HeaterStepLabels[i][j][k].Visible = zonnumber > k;
                            HeaterStepTopChecks[i][j][k].Visible = zonnumber > k;
                            HeaterStepBottomChecks[i][j][k].Visible = !topuse && zonnumber > k;

                            if (k == 0)
                            {
                                _heatingStepEntryExitCheckBoxes[i][j][k].Visible = frontuse;
                            }
                            if (k == 1)
                            {
                                _heatingStepEntryExitCheckBoxes[i][j][k].Visible = chkUseExitZone.Checked;
                            }
                            bool b = !HasStepError(i, k);
                            if (!haserror && !b)
                            {
                                haserror = true;
                            }
                            for (int a = 0; a < HeaterStepTopChecks[i].Length; a++)
                            {
                                HeaterStepLabels[i][a][k].ForeColor = b ? System.Drawing.SystemColors.ButtonHighlight : Color.Red;
                            }
                        }
                    }

                    if (i == 0)
                    {
                        labelError.Visible = haserror;
                    }
                    else if (i == 1)
                    {
                        labelError1.Visible = haserror;
                    }
                }
            }
        }

        private void HeaterStepCheckAll(CheckBox[] checks, bool b)
        {
            for (int k = 0; k < checks.Length; k++)
            {
                if (checks[k].Visible && checks[k].Enabled)
                {
                    checks[k].Checked = b;
                }
            }
        }

        private bool HasStepError(int i, int k)
        {
            int zoneno = uiMain_Tbx_NumZoneH.GetIntValue();
            bool topuse = uiMain_Chk_OnlyTopTmp.Checked;
            bool frontuse = chkUseEntryZone.Checked;
            int coolno = uiMain_Chk_UseZoneC.Checked ? uiChk_Options_OnlyUse1stCoolZone.Checked ? 1 : uiMain_Txt_NumberOfZoneC.GetIntValue() : 0;

            //Console.WriteLine("check : " + zoneno + "----" + topuse + " :" + frontuse + " : " + coolno);
            for (int a = 0; a < 3; a++)
            {
                if (k < zoneno && HeaterStepTopChecks[i][a][k].Enabled && !HeaterStepTopChecks[i][a][k].Checked)
                {
                    return true;
                }
                if (!topuse && k < zoneno && HeaterStepBottomChecks[i][a][k].Enabled && !HeaterStepBottomChecks[i][a][k].Checked)
                {
                    return true;
                }

                if (frontuse && k == 0 && _heatingStepEntryExitCheckBoxes[i][a][k].Enabled && !_heatingStepEntryExitCheckBoxes[i][a][k].Checked)
                {
                    return true;
                }
                if (chkUseExitZone.Checked && k == 1 && _heatingStepEntryExitCheckBoxes[i][a][k].Enabled && !_heatingStepEntryExitCheckBoxes[i][a][k].Checked)
                {
                    return true;
                }
                if (k < coolno && HeaterStepCoolChecks[i][a][k].Enabled && !HeaterStepCoolChecks[i][a][k].Checked)
                {
                    return true;
                }
            }
            return false;
        }

        private void SetStepLabelColor(int i, int k)
        {
            bool b = !HasStepError(i, k);
            for (int a = 0; a < HeaterStepTopChecks[i].Length; a++)
            {
                HeaterStepLabels[i][a][k].ForeColor = b ? System.Drawing.SystemColors.ButtonHighlight : Color.Red;
            }

            bool hasError = false;
            int zone = uiMain_Tbx_NumZoneH.GetIntValue();
            int cool = uiMain_Chk_UseZoneC.Checked ? uiMain_Txt_NumberOfZoneC.GetIntValue() : 0;
            int max = zone > cool ? zone : cool;
            for (int k1 = 0; k1 < max; k1++)
            {
                if (HasStepError(i, k1))
                {
                    hasError = true;
                    break;
                }
            }
            if (i == 0)
            {
                labelError.Visible = hasError;
            }
            else if (i == 1)
            {
                labelError1.Visible = hasError;
            }
        }

        private void EnableChkSensor(bool enable)
        {
            for (int i = 0; i < ChkTopSensors.Length; i++)
            {
                ChkTopSensors[i].Enabled = enable;
                ChkBotSensors[i].Enabled = enable;
                ChkCoolSensors[i].Enabled = enable;

                if (!enable)
                {
                    ChkTopSensors[i].Checked = enable;
                    ChkBotSensors[i].Checked = enable;
                    ChkCoolSensors[i].Checked = enable;
                }
            }

            ChkTopSensorAll.Enabled = enable;
            ChkBotSensorAll.Enabled = enable;
            ChkCoolSensorAll.Enabled = enable;

            if (!enable)
            {
                ChkTopSensorAll.Checked = enable;
                ChkBotSensorAll.Checked = enable;
                ChkCoolSensorAll.Checked = enable;
            }
        }

        private void buttonErrorMessageDefault2_Click(object sender, EventArgs e)
        {
            TxtAlarmMessages_Init();
        }
    }
}
