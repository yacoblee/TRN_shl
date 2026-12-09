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
    public partial class ConfigurationDialog
    {
        #region Assign GUI
        private void AssignmentGUI()
        {
            AssignmentGUI_PasswordPage();
            AssignmentGUI_MainPage();
            AssignmentGUI_LimitPage();
            AssignmentGUI_HeatingStep();
            AssignmentGUI_AlarmMsgs();
            AssignmentGUI_MaintenanceMsgs();
            AssignmentGUI_Flowrate();
            AssignmentGUI_MotorSensors();
            AssignmentGUI_InputMonitor();
            AssignmentGUI_OutputMonitor();

            HeatStep_Validated();
            Names_Validated(uiMain_Tbx_BmSpeedName, uiLmt_Lbl_BMS, uiLmt_Tbx_BmsUpper, uiLmt_Tbx_BmsLower);
            Names_Validated(uiMain_Tbx_CvSpeedName, uiLmt_Lbl_CVS, uiLmt_Tbx_CvsUpper, uiLmt_Tbx_CvsLower);
            Names_Validated(uiMain_Tbx_CvWidthName, uiLmt_Lbl_CVW, uiLmt_Tbx_CvwUpper, uiLmt_Tbx_CvwLower);
        }

        private void AssignmentGUI_MainPage()
        {
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                uiMain_Cbx_ReflowPort.Items.Add(port);
                uiMain_Cbx_UPSPort.Items.Add(port);
            }

            for (int i = 0; i < CVS_ITEMS.Length; i++)
            {
                uiMain_Cbx_UnitCvSpeed.Items.Add(CVS_ITEMS[i]);
            }

            for (int i = 0; i < BLOWER_ITEMS.Length; i++)
            {
                uiMain_Cbx_UnitBlower.Items.Add(BLOWER_ITEMS[i]);
            }

            //#region uiMain_Gbx_TmpOffset
            //for( int i = 0, j = 1; i < 16; i++, j++ ) {
            //    var isVisible = i < uiMain_Tbx_NumZoneH.GetIntValue();

            //    uiMain_Lbl_TmpOffset[i] = uiMain_Gbx_TmpOffset.Controls["labelOffsetZ" + j] as Label;
            //    uiMain_Lbl_TmpOffset[i].Visible = isVisible;

            //    uiMain_Tbx_TmpOffset_Top[i] = uiMain_Gbx_TmpOffset.Controls["textTOT" + j] as NTextBox;
            //    uiMain_Tbx_TmpOffset_Top[i].Enabled = uiMain_Chk_TmpOffsetSW.Checked;
            //    uiMain_Tbx_TmpOffset_Top[i].Visible = isVisible;
            //    uiMain_Tbx_TmpOffset_Top[i].KeyUp += uiMain_Tbx_TmpOffset_Top_KeyUp;

            //    uiMain_Tbx_TmpOffset_Bot[i] = uiMain_Gbx_TmpOffset.Controls["textTOB" + j] as NTextBox;
            //    uiMain_Tbx_TmpOffset_Bot[i].Enabled = uiMain_Chk_TmpOffsetSW.Checked;
            //    uiMain_Tbx_TmpOffset_Bot[i].Visible = isVisible;
            //    uiMain_Tbx_TmpOffset_Bot[i].KeyUp += uiMain_Tbx_TmpOffset_Bot_KeyUp;
            //}
            //#endregion
            InitUI_TmpOffset();

            #region uiMain_Tbx_TmpChannel
            // Zone H
            for (int i = 0, j = 1; i < 32; i++, j++)
            {
                uiMain_Txt_TCChannels[i] = (NTextBox)uiMain_Gbx_TmpChannel.Controls["textHW" + j];
                uiMain_Txt_TCChannels[i].Visible = i < uiMain_Tbx_NumZoneH.GetIntValue() * 2 ?
                    uiMain_Chk_OnlyTopTmp.Checked ? i % 2 == 0 : true :
                    false;
            }

            // Zone E
            uiMain_Txt_TCChannels[32] = (NTextBox)uiMain_Gbx_TmpChannel.Controls["textHW" + (33)];
            uiMain_Txt_TCChannels[32].Visible = chkUseEntryZone.Checked;

            // Zone C
            if (PREF.Get().Options_OnlyUse1stCoolZone)
            {
                for (int i = 0, j = 34; i < 5; i++, j++)
                {
                    uiMain_Txt_TCChannels[33 + i] = (NTextBox)uiMain_Gbx_TmpChannel.Controls["textHW" + j];
                    uiMain_Txt_TCChannels[33 + i].Validated += uiMain_Tbx_TmpChannel_Validated;
                    uiMain_Txt_TCChannels[33 + i].Visible = uiMain_Chk_UseZoneC.Checked ? i < 1 ? true : false : false;
                }
            }
            else
            {
                for (int i = 0, j = 34; i < 5; i++, j++)
                {
                    uiMain_Txt_TCChannels[33 + i] = (NTextBox)uiMain_Gbx_TmpChannel.Controls["textHW" + j];
                    uiMain_Txt_TCChannels[33 + i].Validated += uiMain_Tbx_TmpChannel_Validated;
                    uiMain_Txt_TCChannels[33 + i].Visible = uiMain_Chk_UseZoneC.Checked ? i < uiMain_Txt_NumberOfZoneC.GetIntValue() ? true : false : false;
                }
            }
            #endregion

            #region uiMain_Gbx_TmpChannel_NA
            for (int i = 0, j = 1; i < uiMain_Txt_DisableTCChannels.Length; i++, j++)
            {
                uiMain_Txt_DisableTCChannels[i] = (NTextBox)uiMain_Gbx_TmpChannel_NA.Controls["textNotHW" + i];
                //if( i < PREF.Get().SetSVTempNotChannelAssigns.Count ) {
                if (i < PREF.Get().SetSVTempNotChannelAssigns.Length)
                {
                    uiMain_Txt_DisableTCChannels[i].SetValue(PREF.Get().SetSVTempNotChannelAssigns[i]);
                }
            }
            #endregion

            uiMain_Chk_TmpOffsetAllApply.Enabled = uiMain_Chk_TmpOffsetSW.Checked;

            for (int i = 0; i < IMAGE_TYPES.Length; i++)
            {
                uiMain_Cbx_ThermoType.Items.Add(IMAGE_TYPES[i]);
            }

            uiMain_Cbx_LanguageType.SelectedIndex = 0;
        }

        private void AssignmentGUI_LimitPage()
        {
            // About the zone H.
            for (int i = 0, j = 1; i < 16; i++, j++)
            {
                var isVisible = i < uiMain_Tbx_NumZoneH.GetIntValue();

                uiLmt_Lbl_Tmp[i] = uiLimits_Gbx_Tmp.Controls["labelZ" + j] as Label;
                uiLmt_Lbl_Tmp[i].Visible = isVisible;

                uiLmt_Tbx_TmpTop_Lower[i] = (NTextBox)uiLimits_Gbx_Tmp.Controls["textTempLowerTopZ" + j];
                uiLmt_Tbx_TmpTop_Lower[i].Visible = isVisible;
                uiLmt_Tbx_TmpTop_Lower[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_TmpLower_KeyUp);

                uiLmt_Tbx_TmpTop_Upper[i] = (NTextBox)uiLimits_Gbx_Tmp.Controls["textTempUpperTopZ" + j];
                uiLmt_Tbx_TmpTop_Upper[i].Visible = isVisible;
                uiLmt_Tbx_TmpTop_Upper[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_TmpUpper_KeyUp);

                uiLmt_Tbx_TmpBot_Lower[i] = (NTextBox)uiLimits_Gbx_Tmp.Controls["textTempLowerBotZ" + j];
                uiLmt_Tbx_TmpBot_Lower[i].Visible = isVisible;
                uiLmt_Tbx_TmpBot_Lower[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_TmpLower_KeyUp);

                uiLmt_Tbx_TmpBot_Upper[i] = (NTextBox)uiLimits_Gbx_Tmp.Controls["textTempUpperBotZ" + j];
                uiLmt_Tbx_TmpBot_Upper[i].Visible = isVisible;
                uiLmt_Tbx_TmpBot_Upper[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_TmpUpper_KeyUp);
            }

            // About the zone C.
            for (int i = 0; i < 5; i++)
            {
                uiTbx_CoolingSettingLimits.Add(uiTpn_TmpLimits.Controls["uiTbx_CoolLower" + i] as NTextBox);
                uiTbx_CoolingSettingLimits.Add(uiTpn_TmpLimits.Controls["uiTbx_CoolUpper" + i] as NTextBox);
            }

            // About the inverters
            for (int i = 0, j = 1; i < 5; i++, j++)
            {
                uiLmt_Lbl_BMS[i] = uiLimits_Gbx_Inv.Controls["labelFan" + j] as Label;

                uiLmt_Tbx_BmsLower[i] = uiLimits_Gbx_Inv.Controls["textFan" + j + "Lower"] as NTextBox;
                uiLmt_Tbx_BmsLower[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_BmsLower_KeyUp);

                uiLmt_Tbx_BmsUpper[i] = uiLimits_Gbx_Inv.Controls["textFan" + j + "Upper"] as NTextBox;
                uiLmt_Tbx_BmsUpper[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_BmsUpper_KeyUp);
            }

            // About the conveyor speed.
            for (int i = 0, j = 1; i < uiLmt_Tbx_CvsLower.Length; i++, j++)
            {
                uiLmt_Lbl_CVS[i] = uiLimits_Gbx_CVS.Controls["labelCvs" + j] as Label;

                uiLmt_Tbx_CvsLower[i] = uiLimits_Gbx_CVS.Controls["textCvs" + j + "Lower"] as NTextBox;
                uiLmt_Tbx_CvsLower[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_CvsLower_KeyUp);

                uiLmt_Tbx_CvsUpper[i] = uiLimits_Gbx_CVS.Controls["textCvs" + j + "Upper"] as NTextBox;
                uiLmt_Tbx_CvsUpper[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_CvsUpper_KeyUp);
            }


            // About the conveyor width.
            for (int i = 0, j = 1; i < uiLmt_Tbx_CvwLower.Length; i++, j++)
            {
                uiLmt_Lbl_CVW[i] = uiLimits_Gbx_CVW.Controls["labelCvw" + j] as Label;

                uiLmt_Tbx_CvwLower[i] = uiLimits_Gbx_CVW.Controls["textCvw" + j + "Lower"] as NTextBox;
                uiLmt_Tbx_CvwLower[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_CvwLower_KeyUp);

                uiLmt_Tbx_CvwUpper[i] = uiLimits_Gbx_CVW.Controls["textCvw" + j + "Upper"] as NTextBox;
                uiLmt_Tbx_CvwUpper[i].KeyUp += new KeyEventHandler(uiLmt_Tbx_CvwUpper_KeyUp);
            }

            uiLmt_Tbx_PcbStopUpper.KeyUp += new KeyEventHandler(uiLmt_Tbx_PcbStop_KeyUp);
            uiLmt_Tbx_PcbStopLower.KeyUp += new KeyEventHandler(uiLmt_Tbx_PcbStop_KeyUp);

            uiLmt_Tbx_PSASwingTimeMin.KeyUp += new KeyEventHandler(uiLmt_Tbx_PSASwingTime_KeyUp);
            uiLmt_Tbx_PSASwingTimeMax.KeyUp += new KeyEventHandler(uiLmt_Tbx_PSASwingTime_KeyUp);

            uiLmt_Tbx_N2PPMLower.KeyUp += new KeyEventHandler(uiLmt_Tbx_N2PPM_KeyUp);
            uiLmt_Tbx_N2PPMUpper.KeyUp += new KeyEventHandler(uiLmt_Tbx_N2PPM_KeyUp);

            uiLmt_Tbx_N2PercentUpper.KeyUp += new KeyEventHandler(uiLmt_Tbx_N2Percent_KeyUp);
            uiLmt_Tbx_N2PercentLower.KeyUp += new KeyEventHandler(uiLmt_Tbx_N2Percent_KeyUp);

            uiLmt_Tbx_LubricationMin.KeyUp += new KeyEventHandler(uiLmt_Tbx_Lubrication_KeyUp);
            uiLmt_Tbx_LubricationMax.KeyUp += new KeyEventHandler(uiLmt_Tbx_Lubrication_KeyUp);
            uiLmt_Tbx_LubricationDefault.KeyUp += new KeyEventHandler(uiLmt_Tbx_Lubrication_KeyUp);

            ACW_InitUI();
        }

        private void AssignmentGUI_PasswordPage()
        {
            PnlPassword.Location = new Point(0, 0);
            PnlPassword.Size = new Size(this.Width, this.Height);
        }

        private void AssignmentGUI_HeatingStep()
        {
            for (int i = 0; i < HeaterStepLabels.Length; i++)
            {

                HeaterStepLabels[i] = new Label[3][];
                HeaterStepTopChecks[i] = new CheckBox[3][];
                HeaterStepBottomChecks[i] = new CheckBox[3][];
                _heatingStepEntryExitCheckBoxes[i] = new CheckBox[3][];
                HeaterStepCoolChecks[i] = new CheckBox[3][];

                for (int j = 0; j < HeaterStepLabels[i].Length; j++)
                {
                    HeaterStepLabels[i][j] = new Label[16];
                    HeaterStepTopChecks[i][j] = new CheckBox[16];
                    HeaterStepBottomChecks[i][j] = new CheckBox[16];
                    _heatingStepEntryExitCheckBoxes[i][j] = new CheckBox[2];

                    HeaterStepCoolChecks[i][j] = new CheckBox[5];

                    //if (i == 0)
                    //{
                    //    if (j == 0)
                    //    {
                    //        panel1.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j]);
                    //    }
                    //    else if (j == 1)
                    //    {
                    //        panel2.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j]);
                    //    }
                    //    else if (j == 2)
                    //    {
                    //        panel3.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j]);
                    //    }
                    //}
                    //else if (i == 1)
                    //{
                    //    if (j == 0)
                    //    {
                    //        panel4.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j]);
                    //    }
                    //    else if (j == 1)
                    //    {
                    //        panel5.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j]);
                    //    }
                    //    else if (j == 2)
                    //    {
                    //        panel6.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j]);
                    //    }
                    //}

                    for (int k = 0; k < HeaterStepLabels[i][j].Length; k++)
                    {
                        HeaterStepLabels[i][j][k] = GetHeaterStepLabel((k + 1) + "Z", 124 + k * 30, 28);
                        HeaterStepTopChecks[i][j][k] = GetHeaterStepCheck(124 + k * 30, 50, TOP_HEATER_STEP, i == 0);
                        HeaterStepBottomChecks[i][j][k] = GetHeaterStepCheck(124 + k * 30, 72, BOTTOM_HEATER_STEP, i == 0);



                        HeaterStepLabels[i][j][k].Visible = PREF.Get().SetZoneNo > k;
                        HeaterStepTopChecks[i][j][k].Visible = PREF.Get().SetZoneNo > k;
                        HeaterStepBottomChecks[i][j][k].Visible = !PREF.Get().SetTopTempControlModel && PREF.Get().SetZoneNo > k;
                        if (k == 0)
                        {
                            _heatingStepEntryExitCheckBoxes[i][j][k] = GetHeaterStepCheck(124 + k * 30, 94, FRONT_HEATER_STEP, i == 0);
                            _heatingStepEntryExitCheckBoxes[i][j][k].Visible = PREF.Get().SetFrontZoneUse;
                        }
                        if (k == 1)
                        {
                            _heatingStepEntryExitCheckBoxes[i][j][k] = GetHeaterStepCheck(124 + k * 30, 94, FRONT_HEATER_STEP, i == 0);
                            _heatingStepEntryExitCheckBoxes[i][j][k].Visible = PREF2.Get.UseExitZone;
                        }
                        if (k < HeaterStepCoolChecks[i][j].Length)
                        {
                            HeaterStepCoolChecks[i][j][k] = GetHeaterStepCheck(124 + k * 30, 116, COOL_HEATER_STEP, i == 0);
                            HeaterStepCoolChecks[i][j][k].Visible = (PREF.Get().SetCoolZoneUse ? PREF.Get().Options_OnlyUse1stCoolZone ? 1 : PREF.Get().SetCoolNo : 0) > k;
                        }

                        if (i == 0)
                        {
                            if (j == 0)
                            {
                                panel1.Controls.Add(HeaterStepLabels[i][j][k]);
                                panel1.Controls.Add(HeaterStepTopChecks[i][j][k]);
                                panel1.Controls.Add(HeaterStepBottomChecks[i][j][k]);
                                if (k < _heatingStepEntryExitCheckBoxes[i][j].Length)
                                {
                                    panel1.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j][k]);
                                }
                                if (k < HeaterStepCoolChecks[i][j].Length)
                                {
                                    panel1.Controls.Add(HeaterStepCoolChecks[i][j][k]);
                                }
                            }
                            else if (j == 1)
                            {
                                panel2.Controls.Add(HeaterStepLabels[i][j][k]);
                                panel2.Controls.Add(HeaterStepTopChecks[i][j][k]);
                                panel2.Controls.Add(HeaterStepBottomChecks[i][j][k]);
                                if (k < _heatingStepEntryExitCheckBoxes[i][j].Length)
                                {
                                    panel2.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j][k]);
                                }
                                if (k < HeaterStepCoolChecks[i][j].Length)
                                {
                                    panel2.Controls.Add(HeaterStepCoolChecks[i][j][k]);
                                }
                            }
                            else if (j == 2)
                            {
                                panel3.Controls.Add(HeaterStepLabels[i][j][k]);
                                panel3.Controls.Add(HeaterStepTopChecks[i][j][k]);
                                panel3.Controls.Add(HeaterStepBottomChecks[i][j][k]);
                                if (k < _heatingStepEntryExitCheckBoxes[i][j].Length)
                                {
                                    panel3.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j][k]);
                                }
                                if (k < HeaterStepCoolChecks[i][j].Length)
                                {
                                    panel3.Controls.Add(HeaterStepCoolChecks[i][j][k]);
                                }
                            }
                        }
                        else if (i == 1)
                        {
                            if (j == 0)
                            {
                                panel4.Controls.Add(HeaterStepLabels[i][j][k]);
                                panel4.Controls.Add(HeaterStepTopChecks[i][j][k]);
                                panel4.Controls.Add(HeaterStepBottomChecks[i][j][k]);
                                if (k < _heatingStepEntryExitCheckBoxes[i][j].Length)
                                {
                                    panel4.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j][k]);
                                }
                                if (k < HeaterStepCoolChecks[i][j].Length)
                                {
                                    panel4.Controls.Add(HeaterStepCoolChecks[i][j][k]);
                                }
                            }
                            else if (j == 1)
                            {
                                panel5.Controls.Add(HeaterStepLabels[i][j][k]);
                                panel5.Controls.Add(HeaterStepTopChecks[i][j][k]);
                                panel5.Controls.Add(HeaterStepBottomChecks[i][j][k]);
                                if (k < _heatingStepEntryExitCheckBoxes[i][j].Length)
                                {
                                    panel5.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j][k]);
                                }
                                if (k < HeaterStepCoolChecks[i][j].Length)
                                {
                                    panel5.Controls.Add(HeaterStepCoolChecks[i][j][k]);
                                }
                            }
                            else if (j == 2)
                            {
                                panel6.Controls.Add(HeaterStepLabels[i][j][k]);
                                panel6.Controls.Add(HeaterStepTopChecks[i][j][k]);
                                panel6.Controls.Add(HeaterStepBottomChecks[i][j][k]);
                                if (k < _heatingStepEntryExitCheckBoxes[i][j].Length)
                                {
                                    panel6.Controls.Add(_heatingStepEntryExitCheckBoxes[i][j][k]);
                                }
                                if (k < HeaterStepCoolChecks[i][j].Length)
                                {
                                    panel6.Controls.Add(HeaterStepCoolChecks[i][j][k]);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void AssignmentGUI_AlarmMsgs()
        {

            // 261107 jdh 알람5 추가
            for (int i = 0; i < 66; i++)
            {
                int div = 33;
                int startCnt = i;
                var x1 = (startCnt / div) * 270 + 5;
                var x2 = (startCnt / div) * 270 + 75;

                var y1 = 20 * (startCnt % div) + 3;
                var y2 = 20 * (startCnt % div) + 2;
                uiLblList_AlarmMsg[i] = GetLblAlarmMessage("Error " + (startCnt + 1), x1, y1);
                uiTbxList_AlarmMsg[i] = GetTxtAlarmMessage("", x2, y2);

                englishPage.Controls.Add(uiLblList_AlarmMsg[i]);
                englishPage.Controls.Add(uiTbxList_AlarmMsg[i]);
            }

            for (int i = 66; i < PREF.Get().AlarmMsgs.Length; i++)
            {
                int div = 16;
                int startCnt = i - 66;
                var x1 = (startCnt / div) * 270 + 5;
                var x2 = (startCnt / div) * 270 + 75;

                var y1 = 20 * (startCnt % div) + 3;
                var y2 = 20 * (startCnt % div) + 2;
                uiLblList_AlarmMsg[i] = GetLblAlarmMessage("Error " + (startCnt + 1), x1, y1);
                uiTbxList_AlarmMsg[i] = GetTxtAlarmMessage("", x2, y2);

                ErrorMessagePage2.Controls.Add(uiLblList_AlarmMsg[i]);
                ErrorMessagePage2.Controls.Add(uiTbxList_AlarmMsg[i]);
            }

            // 261107 jdh 알람5 추가
            //int divide = (int)Math.Ceiling(uiLblList_AlarmMsg.Length / 2d);
            
            //for (int i = 0; i < PREF.Get().AlarmMsgs.Length; i++)
            //{
            //    var x1 = (i / divide) * 270 + 5;
            //    var x2 = (i / divide) * 270 + 75;

            //    var y1 = 20 * (i % divide) + 3;
            //    var y2 = 20 * (i % divide) + 2;
            //    uiLblList_AlarmMsg[i] = GetLblAlarmMessage("Error " + (i + 1), x1, y1);
            //    uiTbxList_AlarmMsg[i] = GetTxtAlarmMessage("", x2, y2);

            //    englishPage.Controls.Add(uiLblList_AlarmMsg[i]);
            //    englishPage.Controls.Add(uiTbxList_AlarmMsg[i]);
            //}
        }

        private void AssignmentGUI_MaintenanceMsgs()
        {
            uiMaintenanceMessageTexts[0] = uiTbx_MT01;
            uiMaintenanceMessageTexts[1] = uiTbx_MT02;
            uiMaintenanceMessageTexts[2] = uiTbx_MT03;
            uiMaintenanceMessageTexts[3] = uiTbx_MT04;
            uiMaintenanceMessageTexts[4] = uiTbx_MT05;
            uiMaintenanceMessageTexts[5] = uiTbx_MT06;
            uiMaintenanceMessageTexts[6] = uiTbx_MT07;
            uiMaintenanceMessageTexts[7] = uiTbx_MT08;
            uiMaintenanceMessageTexts[8] = uiTbx_MT09;
            uiMaintenanceMessageTexts[9] = uiTbx_MT10;

            uiLbl_MaintenanceMessages[0] = uiLbl_MT01;
            uiLbl_MaintenanceMessages[1] = uiLbl_MT02;
            uiLbl_MaintenanceMessages[2] = uiLbl_MT03;
            uiLbl_MaintenanceMessages[3] = uiLbl_MT04;
            uiLbl_MaintenanceMessages[4] = uiLbl_MT05;
            uiLbl_MaintenanceMessages[5] = uiLbl_MT06;
            uiLbl_MaintenanceMessages[6] = uiLbl_MT07;
            uiLbl_MaintenanceMessages[7] = uiLbl_MT08;
            uiLbl_MaintenanceMessages[8] = uiLbl_MT09;
            uiLbl_MaintenanceMessages[9] = uiLbl_MT10;
        }

        private void AssignmentGUI_Flowrate()
        {
            CtrPSASettings[0] = nFluxVoltageControl1;
            CtrPSASettings[1] = nFluxVoltageControl2;
            CtrPSASettings[2] = nFluxVoltageControl3;
            CtrPSASettings[3] = nFluxVoltageControl4;
            CtrPSASettings[4] = nFluxVoltageControl5;
            CtrPSASettings[5] = nFluxVoltageControl6;
            CtrPSASettings[6] = nFluxVoltageControl7;
            CtrPSASettings[7] = nFluxVoltageControl8;
            CtrPSASettings[8] = nFluxVoltageControl9;
            CtrPSASettings[9] = nFluxVoltageControl10;
        }

        private void AssignmentGUI_MotorSensors()
        {
            int x = labelSensorTop.Location.X + labelSensorTop.Width + 1;

            for (int i = 0; i < ChkTopSensors.Length; i++)
            {
                ChkTopSensors[i] = GetDefaultCheckBox_TabMotorSensor(x, labelSensorTop.Location.Y);
                ChkBotSensors[i] = GetDefaultCheckBox_TabMotorSensor(x, labelSensorBottom.Location.Y);
                ChkCoolSensors[i] = GetDefaultCheckBox_TabMotorSensor(x, labelSensorCool.Location.Y);

                uiSen_Gbx_MotorSensors.Controls.Add(ChkTopSensors[i]);
                uiSen_Gbx_MotorSensors.Controls.Add(ChkBotSensors[i]);
                uiSen_Gbx_MotorSensors.Controls.Add(ChkCoolSensors[i]);

                x += ChkTopSensors[i].Width + 1;
            }

            x = labelSensorTop.Right + 1;
            for (int i = 0; i < chkFmsCirculatingMotors?.Length; i++)
            {
                chkFmsCirculatingMotors[i] = GetDefaultCheckBox_TabMotorSensor(x, lblFmsCirculatingMotors.Top);
                x += ChkTopSensors[i].Width + 1;
            }
            uiSen_Gbx_MotorSensors.Controls.AddRange(chkFmsCirculatingMotors);

            x = labelSensorTop.Right + 1;
            for (int i = 0; i < chkFmsCoolingMotors?.Length; i++)
            {
                chkFmsCoolingMotors[i] = GetDefaultCheckBox_TabMotorSensor(x, lblFmsCoolingMotors.Top);
                x += ChkTopSensors[i].Width + 1;
            }
            uiSen_Gbx_MotorSensors.Controls.AddRange(chkFmsCoolingMotors);

            LocateUiAutoCleaningMotors();
        }

        private void LocateUiAutoCleaningMotors()
        {
            int x = labelSensorTop.Location.X + labelSensorTop.Width + 1;

            for (int i = 0; i < chkAutoCleaningMotors?.Length; i++)
            {
                chkAutoCleaningMotors[i] = GetDefaultCheckBox_TabMotorSensor(x, lblAutoCleaningMotors.Top);
                x += chkAutoCleaningMotors[i].Width + 1;
            }
            uiSen_Gbx_MotorSensors.Controls.AddRange(chkAutoCleaningMotors);
        }

        private void AssignmentGUI_InputMonitor()
        {
            int x = labelInputAddr1.Location.X;
            int y = labelInputAddr1.Location.Y + labelInputAddr1.Height + 1;
            int x1 = labelInputName1.Location.X;
            int y1 = labelInputName1.Location.Y + labelInputName1.Height + 1;
            int xx = labelInputAddr2.Location.X;
            int yy = labelInputAddr2.Location.Y + labelInputAddr2.Height + 1;
            int xx1 = labelInputName2.Location.X;
            int yy1 = labelInputName2.Location.Y + labelInputName2.Height + 1;
            float c = 0.00f;

            for (int i = 0; i < InputAddr1.Length; i++)
            {

                if (i % 16 == 0 && c != 0f)
                {
                    c = c + 0.84f;
                }

                InputAddr1[i] = GetDefaultLabel_TabInOutMonitor(x, y);
                InputAddr1[i].Text = String.Format("I{0:0.00}", c);
                InputName1[i] = GetDefaultTextBox_TabInOutMonitor(x1, y1);
                InputAddr2[i] = GetDefaultLabel_TabInOutMonitor(xx, yy);
                InputAddr2[i].Text = String.Format("I{0:0.00}", c + 8f);
                InputName2[i] = GetDefaultTextBox_TabInOutMonitor(xx1, yy1);

                tabPage1.Controls.Add(InputAddr1[i]);
                tabPage1.Controls.Add(InputName1[i]);
                tabPage1.Controls.Add(InputAddr2[i]);
                tabPage1.Controls.Add(InputName2[i]);
                y += InputAddr1[i].Height + 1;
                y1 += InputName1[i].Height + 1;
                yy += InputAddr2[i].Height + 1;
                yy1 += InputName2[i].Height + 1;

                c += 0.01f;

            }

            //x = labelInputName1.Location.X;
            //y = labelInputName1.Location.Y + labelInputAddr1.Height + 1;
            //xx = labelInputName2.Location.X;
            //yy = labelInputName2.Location.Y + labelInputAddr2.Height + 1;
        }

        private void AssignmentGUI_OutputMonitor()
        {
            int x = labelOutputAddr1.Location.X;
            int y = labelOutputAddr1.Location.Y + labelInputAddr1.Height + 1;
            int x1 = labelOutputName1.Location.X;
            int y1 = labelOutputName1.Location.Y + labelInputName1.Height + 1;
            int xx = labelOutputAddr2.Location.X;
            int yy = labelOutputAddr2.Location.Y + labelInputAddr2.Height + 1;
            int xx1 = labelOutputName2.Location.X;
            int yy1 = labelOutputName2.Location.Y + labelInputName2.Height + 1;
            float c = 4.00f;

            for (int i = 0; i < OutputAddr1.Length; i++)
            {
                if (i % 16 == 0 && c != 4f)
                {
                    c = c + 0.84f;
                }

                OutputAddr1[i] = GetDefaultLabel_TabInOutMonitor(x, y);
                OutputAddr1[i].Text = String.Format("Q{0:0.00}", c);
                OutputName1[i] = GetDefaultTextBox_TabInOutMonitor(x1, y1);
                OutputAddr2[i] = GetDefaultLabel_TabInOutMonitor(xx, yy);
                OutputAddr2[i].Text = String.Format("Q{0:0.00}", c + 8f);
                OutputName2[i] = GetDefaultTextBox_TabInOutMonitor(xx1, yy1);

                tabPage2.Controls.Add(OutputAddr1[i]);
                tabPage2.Controls.Add(OutputName1[i]);
                tabPage2.Controls.Add(OutputAddr2[i]);
                tabPage2.Controls.Add(OutputName2[i]);
                y += OutputAddr1[i].Height + 1;
                y1 += OutputName1[i].Height + 1;
                yy += OutputAddr2[i].Height + 1;
                yy1 += OutputName2[i].Height + 1;

                c += 0.01f;
            }

            //x = labelOutputName1.Location.X;
            //y = labelOutputName1.Location.Y + labelOutputAddr1.Height + 1;
            //xx = labelOutputName2.Location.X;
            //yy = labelOutputName2.Location.Y + labelOutputAddr2.Height + 1;
        }
        #endregion

        #region Update GUI
        private void UpdateGUI()
        {
            UpdateGUI_MainPage();
            UpdateGUI_HeatingStep();
            UpdateGUI_LimitPage();
            UpdateGUI_AlarmMsgs();
            UpdateGUI_MaintenanceMsgs();
            LoadPSASettings();
            UpdateGUI_MotorSensors();
            UpdateGUI_IOMonitor();
            UpdateGUI_SSMC();
            UpdateGUI_OptionPage(_preference);
        }

        private void UpdateGUI_HeatingStep()
        {
            int[][][] heaterSteps = PREF.Get().SetHeaterSteps;

            for (int i = 0; i < HeaterStepLabels.Length; i++)
            {
                for (int j = 0; j < HeaterStepLabels[i].Length; j++)
                {
                    if (heaterSteps[i][j] != null && heaterSteps[i][j].Length > 0)
                    {
                        for (int k = 0; k < heaterSteps[i][j].Length; k++)
                        {
                            int v = heaterSteps[i][j][k];
                            SetHeaterSteapChecked(i, j, v);
                        }
                    }
                }
            }
        }

        private void UpdateGUI_MainPage()
        {
            string[] ports = SerialPort.GetPortNames();
            if (ports != null && ports.Length >= 1)
            {
                uiMain_Cbx_ReflowPort.SelectedItem = PREF.Get().SetSequencer;
                uiMain_Cbx_UPSPort.SelectedItem = PREF.Get().SetUPSSequencer;
            }

            uiMain_Tbx_NumZoneH.SetValue(PREF.Get().SetZoneNo);
            uiMain_Txt_NumberOfZoneC.SetValue(PREF.Get().SetCoolNo);
            uiMain_Tbx_MakerName.Text = PREF.Get().SetCompany;
            uiMain_Tbx_ModelName.Text = PREF.Get().SetType;
            uiMain_Chk_CVDirection.Checked = !PREF.Get().SetDirectionLeftToRight;
            uiMain_Tbx_BmSpeedName.Text = PREF.Get().SetBlowerName;
            uiMain_Tbx_CvSpeedName.Text = PREF.Get().SetCvsName;
            uiMain_Tbx_CvWidthName.Text = PREF.Get().SetCvwName;
            uiMain_Tbx_CvWidthName.Text = PREF.Get().SetCvwName;
            uiMain_Rdo_Air.Checked = PREF.Get().SetAirMode;
            uiMain_Rdo_N2.Checked = !uiMain_Rdo_Air.Checked;
            uiMain_Chk_N2Only.Checked = PREF.Get().SetN2ModeOnly;

            if (PREF.Get().SetN2ModeOnly)
            {
                uiMain_Rdo_N2.Checked = true;
            }
            uiMain_Rdo_Air.Enabled = !uiMain_Chk_N2Only.Checked;

            uiMain_Chk_N2Quick.Enabled = uiMain_Rdo_N2.Checked;
            uiMain_Chk_N2Quick.Checked = uiMain_Rdo_N2.Checked ? PREF.Get().SetN2QuickCharge : false;

            ChkUsePSA.Enabled = uiMain_Rdo_N2.Checked;
            ChkUsePSA.Checked = uiMain_Rdo_N2.Checked ? PREF.Get().UsePSA : false;
            UpdateMovingPsaOptionStateFromPreference();

            var usePsa = ChkUsePSA.Enabled && ChkUsePSA.Checked;

            //ChkUsePSALog.Enabled = usePsa;
            //ChkUsePSALog.Checked = usePsa ? PREF.Get().UsePSALog : false;

            //ChkUsePSATuning.Enabled = usePsa;
            //ChkUsePSATuning.Checked = usePsa ? PREF.Get().UsePSATuning : false;


            uiMain_Chk_UPS.Checked = PREF.Get().SetUseUPS;

            uiMain_Cbx_UPSPort.Enabled = uiMain_Chk_UPS.Checked;

            uiMain_Chk_InnerPurity.Checked = PREF.Get().SetShowInnerPurity;

            uiMain_Chk_IOMonitor.Checked = PREF.Get().SetShowIOMonitor;

            uiMain_Chk_AirLmtDsp.Checked = PREF.Get().SetShowN2O2UpLow;
            uiMain_Tbx_CVWOrg.SetValue(PREF.Get().SetCvwOrg);
            txtMaxDisplayTemp.SetValue(PREF.Get().SetTempMax);
            txtPcbMonitorCount.SetValue(PREF.Get().SetPWBMonitor);
            uiMain_Tbx_AutoStopTime.SetValue(PREF.Get().SetASTime);
            uiMain_Chk_PCOff.Checked = PREF.Get().SetAutoStopAfterPcOff;
            uiMain_Chk_Lubrication.Checked = PREF.Get().SetLubication;

            uiMain_Tbx_LogInterval.SetValue(PREF.Get().SetPVLogSaveTime);
            uiMain_Chk_LogInterval.Checked = PREF.Get().SetPVLogUse;
            uiMain_Tbx_LogInterval.Enabled = uiMain_Chk_LogInterval.Checked;

            uiMain_Chk_PVLog.Checked = PREF.Get().SetPVSubLogUse;
            uiMain_Tbx_PVLog.Text = PREF.Get().SetPVSubLogDirectory;

            uiMain_Chk_FDCLog.Checked = PREF.Get().SetFDCLogUse;
            uiMain_Tbx_FDCLog.Text = PREF.Get().SetFDCLogDirectory;

            uiMain_chk_StatusLog.Checked = PREF.Get().SetStatusLogUse;
            uiMain_Tbx_StatusLog.Text = PREF.Get().SetStatusLogDirectory;

            uiMain_Chk_PrdCntLog.Checked = PREF.Get().ProductCountLogUse;
            uiMain_Tbx_PrdCntLog.Text = PREF.Get().ProductCountLogDirectory;

            uiMain_Tbx_Line.SetValue(PREF.Get().SetLineNumber);
            uiMain_Cbx_EquipType.SelectedItem = PREF.Get().SetMachineLaneType;

            chkUseEntryZone.Checked = PREF.Get().SetFrontZoneUse;
            uiMain_Chk_UseZoneC.Checked = PREF.Get().SetCoolZoneUse;
            uiMain_Chk_OnlyTopTmp.Checked = PREF.Get().SetTopTempControlModel;
            uiMain_Chk_GEM.Checked = PREF.Get().SetUseSECS_GEM;
            uiMain_Cbx_GEMType.Enabled = uiMain_Chk_GEM.Checked;
            uiMain_Cbx_GEMType.SelectedIndex = PREF.Get().SetSecsGemType;

            uiMain_Chk_CoolingOnOff.Checked = PREF.Get().SetCoolMotorOnOff;
            uiMain_Chk_SMEMA.Checked = PREF.Get().SetSmemaOnOff;

            uiMain_Chk_Legend.Checked = PREF.Get().SetShowLegend;
            uiMain_Chk_YURA.Checked = PREF.Get().SetUseScanner;
            uiMain_Chk_BoxRepainting.Checked = !PREF.Get().NotRepaintMainDiaplay;
            uiMain_Btn_ColorZoneH.BackColor = PREF.Get().SetHeatingGraphColor;
            uiMain_Btn_ColorZoneE.BackColor = PREF.Get().SetFrontGraphColor;
            uiMain_Btn_ColorZoneC.BackColor = PREF.Get().SetCoolGraphColor;

            uiMain_Cbx_UnitCvSpeed.SelectedItem = CVS_ITEMS[PREF.Get().SetCvsUnit];

            uiMain_Cbx_UnitBlower.SelectedItem = BLOWER_ITEMS[PREF.Get().SetBlowerUnit];

            uiMain_Cbx_LanguageType.SelectedIndex = PREF.Get().Language;

            ArrayList IOMonitorItems = GetIoMonitorIniFile("IO");
            if (IOMonitorItems != null && IOMonitorItems.Count > 0)
            {
                for (int i = 0; i < IOMonitorItems.Count; i++)
                {
                    if (!string.IsNullOrEmpty(IOMonitorItems[i].ToString()))
                    {
                        CmbIoMonitor.Items.Add(IOMonitorItems[i].ToString());
                    }
                }
                CmbIoMonitor.SelectedItem = PREF.Get().SetIOMonitorFileName != null ? PREF.Get().SetIOMonitorFileName :
                                                                                     IOMonitorItems[0];
            }

            uiMain_Cbx_ThermoType.SelectedItem = IMAGE_TYPES[PREF.Get().SetImageType];

            ChangeThermometer();

            chkUseAutoClean.Checked = AutoCleanSettings.Get.IsUsed;

            UpdateUI_MatchingTCChannels();

            UpdateUI_TmpOffset();

            uiMain_Chk_SSMC.Checked = PREF.Get().SetUseSSMC;

            uiMain_Cbx_Company.SelectedIndex = PREF.Get().CompanyIndex; // KMH_0514
        }

        private void UpdateUI_MatchingTCChannels()
        {
            int useChannelCount = 0;
            int v = 0;
            for (int i = 0; i < uiMain_Txt_TCChannels?.Length; i++)
            {
                if (uiMain_Txt_TCChannels[i].Visible)
                {
                    if (useChannelCount < PREF.Get().SetHardwareChannelAssigns.Length)
                    {
                        v = PREF.Get().SetHardwareChannelAssigns[useChannelCount++];
                    }
                    else
                    {
                        v += 1;
                    }

                    uiMain_Txt_TCChannels[i].SetValue(v + 1);

                    if (uiMain_Txt_DisableTCChannels.Length > v)
                    {
                        uiMain_Txt_DisableTCChannels[v].Visible = false;
                    }
                }

            }
        }

        private void UpdateGUI_AlarmMsgs()
        {
            for (int i = 0; i < PREF.Get().AlarmMsgs.Length; i++)
            {
                uiTbxList_AlarmMsg[i].Text = PREF.Get().AlarmMsgs[i];
            }
        }

        private void UpdateGUI_MaintenanceMsgs()
        {
            for (int i = 0; i < PREF.Get().MaintenanceMsgs.Length; i++)
            {
                uiMaintenanceMessageTexts[i].Text = PREF.Get().MaintenanceMsgs[i];
            }
        }

        private void LoadPSASettings()
        {
            var settings = PREF.Get().PSASettings;

            for (int i = 0; i < CtrPSASettings.Length; i++)
            {
                CtrPSASettings[i].Number = (i + 1).ToString();
                CtrPSASettings[i].PSASwingTime = settings[i].SwingTimeD234;
                CtrPSASettings[i].Flux = settings[i].Flow;
                CtrPSASettings[i].Flux1 = (settings[i].Flow * 0.06f).ToString();
                CtrPSASettings[i].Flux2 = (settings[i].Flow * 2.11888f).ToString();
                CtrPSASettings[i].O2Level = settings[i].O2Level;
                CtrPSASettings[i].CycleTime = settings[i].CycleTime;
                CtrPSASettings[i].Use = settings[i].Use;
            }
        }

        private void UpdateGUI_MotorSensors()
        {
            for (int i = 0, hexvalue = 0; i < ChkTopSensors.Length; i++)
            {
                hexvalue = hexvalue == 0 ? 1 : hexvalue * 2;
                ChkTopSensors[i].Checked = REF.IsOn(PREF.Get().SetTopMotorSensors, hexvalue);
                ChkBotSensors[i].Checked = REF.IsOn(PREF.Get().SetBottomMotorSensors, hexvalue);
                ChkCoolSensors[i].Checked = REF.IsOn(PREF.Get().SetCoolMotorSensors, hexvalue);
            }
            UpdateDataFmsCirculatingMotors();
            UpdateDataFmsCoolingMotors();
            UpdateDataAutoCleaningMotors();

            uiSen_Chk_MotorSensor.Checked = PREF.Get().SetUseMotorSensor;
            //chkFMSMotionEnable.Checked = PREF2.Get().FMSMotion_Enable;
            //txtFMSMotionSensorNo.Int = PREF2.Get().FMSMotion_SensorNo;
            uiSen_Chk_ElecPower.Checked = PREF.Get().SetUseElectricEnergy;
            uiSen_Chk_N2Flowrate.Checked = PREF.Get().SetUseFlowMeter;
            uiSen_Cbx_UnitFlowrate.Enabled = uiSen_Chk_N2Flowrate.Checked;
            uiSen_Cbx_UnitFlowrate.SelectedIndex = PREF.Get().SetFlowMeterUnit;

            EnableChkSensor(uiSen_Chk_MotorSensor.Checked);
            EnableFmsCirculatingMotors();
            EnableFmsCoolingMotors();
            EnableAutoCleaningMotors();
        }

        private void UpdateDataFmsCirculatingMotors()
        {
            for (int i = 0; i < chkFmsCirculatingMotors?.Length; i++)
            {
                chkFmsCirculatingMotors[i].Checked = PREF2.Get.FMSOverheat_EnableMotors[i];
            }
        }

        private void UpdateDataFmsCoolingMotors()
        {
            for (int i = 0; i < chkFmsCoolingMotors?.Length; i++)
            {
                chkFmsCoolingMotors[i].Checked = PREF2.Get.FMSMotion_EnableMotors[i];
            }
        }

        private void UpdateDataAutoCleaningMotors()
        {
            for (int i = 0; i < chkAutoCleaningMotors?.Length; i++)
            {
                chkAutoCleaningMotors[i].Checked = PREF2.Get.UseAutoCleaningMotors[i];
            }
        }

        private void EnableFmsCirculatingMotors()
        {
            var b = uiSen_Chk_MotorSensor.Checked;
            for (int i = 0; i < chkFmsCirculatingMotors?.Length; i++)
            {
                chkFmsCirculatingMotors[i].Enabled = b;
                if (!b) chkFmsCirculatingMotors[i].Checked = b;
            }
            chkFmsCirculatingMotorsAll.Enabled = b;
            if (!b) chkFmsCirculatingMotorsAll.Checked = b;
        }

        private void EnableFmsCoolingMotors()
        {
            var b = uiSen_Chk_MotorSensor.Checked;
            for (int i = 0; i < chkFmsCoolingMotors?.Length; i++)
            {
                chkFmsCoolingMotors[i].Enabled = b;
                if (!b) chkFmsCoolingMotors[i].Checked = b;
            }
            chkFmsCoolingMotorsAll.Enabled = b;
            if (!b) chkFmsCoolingMotorsAll.Checked = b;
        }

        private void EnableAutoCleaningMotors()
        {
            var b = uiSen_Chk_MotorSensor.Checked;
            for (int i = 0; i < chkAutoCleaningMotors?.Length; i++)
            {
                chkAutoCleaningMotors[i].Enabled = b;
                if (!b) chkAutoCleaningMotors[i].Checked = b;
            }
            chkAutoCleaningMotorsAll.Enabled = b;
            if (!b) chkAutoCleaningMotorsAll.Checked = b;
        }

        private void UpdateGUI_IOMonitor()
        {
            string[] savedInputnames1 = PREF.Get().SetInputNames1;
            string[] savedInputnames2 = PREF.Get().SetInputNames2;

            for (int i = 0; i < InputAddr1.Length; i++)
            {
                InputName1[i].Text = savedInputnames1[i].ToString();
                InputName2[i].Text = savedInputnames2[i].ToString();
            }


            string[] savedOutputnames1 = PREF.Get().SetOutputNames1;
            string[] savedOutputnames2 = PREF.Get().SetOutputNames2;

            for (int i = 0; i < OutputAddr1.Length; i++)
            {
                OutputName1[i].Text = savedOutputnames1[i].ToString();
                OutputName2[i].Text = savedOutputnames2[i].ToString();
            }
        }

        private void UpdateGUI_SSMC()
        {
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
            string hostIP = string.Empty;

            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    hostIP = ip.ToString();
                }
            }

            uiSSMC_Tbx_IP.Text = hostIP;
            main.ssmcAddress = hostIP;
            uiSSMC_Tbx_Port.Text = Convert.ToString(PREF.Get().SetSSMCPort);
        }

        private void UpdateGUI_LimitPage()
        {
            UpdateGUI_LimitPage_ZoneH();
            UpdateGUI_LimitPage_ZoneE();
            UpdateGUI_LimitPage_ZoneC();
            UpdateGUI_LimitPage_BMS();
            UpdateGUI_LimitPage_CVW();
            UpdateGUI_LimitPage_CVS();
            UpdateGUI_LimitPage_PCBStop();
            UpdateGUI_LimitPage_PSA();
            UpdateGUI_LimitPage_N2();
            UpdateGUI_LimitPage_Lubrication();
            ACW_UpdateGUI_LimitPage();
        }

        private void UpdateGUI_LimitPage_Lubrication()
        {
            uiLmt_Tbx_LubricationMin.SetValue(PREF.Get().SetLubricationTimes[0]);
            uiLmt_Tbx_LubricationMax.SetValue(PREF.Get().SetLubricationTimes[1]);
            uiLmt_Tbx_LubricationDefault.SetValue(PREF.Get().SetLubricationTimes[2]);
        }

        private void UpdateGUI_LimitPage_N2()
        {
            uiLmt_Tbx_N2PPMLower.SetValue(PREF.Get().SetPpmLowerLimit);
            uiLmt_Tbx_N2PPMUpper.SetValue(PREF.Get().SetPpmUpperLimit);

            uiLmt_Tbx_N2PercentUpper.SetValue(PREF.Get().SetPpmPercentUpperLimit);
            uiLmt_Tbx_N2PercentLower.SetValue(PREF.Get().SetPpmPercentLowerLimit);
        }

        private void UpdateGUI_LimitPage_PSA()
        {
            uiLmt_Tbx_PSASwingTimeMin.SetValue(PREF.Get().SetPSASwingTimeMin);
            uiLmt_Tbx_PSASwingTimeMax.SetValue(PREF.Get().SetPSASwingTimeMax);
            uiLmt_Tbx_PSACommand0.Text = PREF.Get().SetPSASwingTimeCommand;
            uiLmt_Tbx_PSACommand1.Text = PREF.Get().SetPSASwingTimeCommand1;
        }

        private void UpdateGUI_LimitPage_PCBStop()
        {
            uiLmt_Tbx_PcbStopLower.SetValue(PREF.Get().SetPcbStopLowerLimit);
            uiLmt_Tbx_PcbStopUpper.SetValue(PREF.Get().SetPcbStopUpperLimit);
        }

        private void UpdateGUI_LimitPage_CVS()
        {
            float[] cvslower = PREF.Get().SetCvsLowerLimit;
            float[] cvsupper = PREF.Get().SetCvsUpperLimit;

            for (int i = 0; i < uiLmt_Tbx_CvsLower.Length; i++)
            {
                uiLmt_Tbx_CvsLower[i].SetValue(cvslower[i]);
                uiLmt_Tbx_CvsUpper[i].SetValue(cvsupper[i]);
            }

            Names_Validated(uiMain_Tbx_CvSpeedName, uiLmt_Lbl_CVS, uiLmt_Tbx_CvsUpper, uiLmt_Tbx_CvsLower);
        }

        private void UpdateGUI_LimitPage_CVW()
        {
            float[] cvwlower = PREF.Get().SetCvwLowerLimit;
            float[] cvwupper = PREF.Get().SetCvwUpperLimit;

            for (int i = 0; i < uiLmt_Tbx_CvwLower.Length; i++)
            {
                uiLmt_Tbx_CvwLower[i].SetValue(cvwlower[i]);
                uiLmt_Tbx_CvwUpper[i].SetValue(cvwupper[i]);
            }

            Names_Validated(uiMain_Tbx_CvWidthName, uiLmt_Lbl_CVW, uiLmt_Tbx_CvwUpper, uiLmt_Tbx_CvwLower);
        }

        private void UpdateGUI_LimitPage_BMS()
        {
            int[] fanlower = PREF.Get().SetFanLowerLimit;
            int[] fanupper = PREF.Get().SetFanUpperLimit;

            for (int i = 0; i < uiLmt_Tbx_BmsLower.Length; i++)
            {
                uiLmt_Tbx_BmsLower[i].SetValue(fanlower[i]);
                uiLmt_Tbx_BmsUpper[i].SetValue(fanupper[i]);
            }

            Names_Validated(uiMain_Tbx_BmSpeedName, uiLmt_Lbl_BMS, uiLmt_Tbx_BmsUpper, uiLmt_Tbx_BmsLower);
        }

        private void UpdateGUI_LimitPage_ZoneC()
        {
            PREF.Get().CoolingSettingLimits = PREF.Get().CoolingSettingLimits ?? new int[10] { 0, 350, 0, 350, 0, 350, 0, 350, 0, 350 };

            for (int i = 0; i < 10; i++)
            {
                if (uiChk_Options_OnlyUse1stCoolZone.Checked)
                {
                    uiTbx_CoolingSettingLimits[i].Visible = uiMain_Chk_UseZoneC.Checked ? i < 2 ? true : false : false;
                }
                else
                {
                    uiTbx_CoolingSettingLimits[i].Visible = uiMain_Chk_UseZoneC.Checked ? i < uiMain_Txt_NumberOfZoneC.GetIntValue() * 2 ? true : false : false;
                }

                uiTbx_CoolingSettingLimits[i].SetMin = 0;
                uiTbx_CoolingSettingLimits[i].SetMax = 400;

                uiTbx_CoolingSettingLimits[i].SetValue(PREF.Get().CoolingSettingLimits[i]);
            }
        }

        private void UpdateGUI_LimitPage_ZoneE()
        {
            PREF.Get().EntrySettingLimits = PREF.Get().EntrySettingLimits ?? new int[2] { 0, 350 };

            uiTbx_EntLower.SetValue(PREF.Get().EntrySettingLimits[0]);
            uiTbx_EntLower.Visible = chkUseEntryZone.Checked ? true : false;
            uiTbx_EntLower.SetMax = 400;
            uiTbx_EntLower.SetMin = 0;
            uiTbx_EntLower.SetValue(PREF.Get().EntrySettingLimits[0]);

            uiTbx_EntUpper.SetValue(PREF.Get().EntrySettingLimits[1]);
            uiTbx_EntUpper.Visible = chkUseEntryZone.Checked ? true : false;
            uiTbx_EntUpper.SetMax = 400;
            uiTbx_EntUpper.SetMin = 0;
            uiTbx_EntUpper.SetValue(PREF.Get().EntrySettingLimits[1]);
        }

        private void UpdateGUI_LimitPage_ZoneH()
        {
            int[] templowerTop = PREF.Get().SetTempLowerTopLimit;
            int[] templowerBot = PREF.Get().SetTempLowerBottomLimit;
            int[] tempupperTop = PREF.Get().SetTempUpperTopLimit;
            int[] tempupperBot = PREF.Get().SetTempUpperBottomLimit;

            for (int i = 0; i < uiLmt_Tbx_TmpTop_Lower.Length; i++)
            {
                var isRngIn = i < uiMain_Tbx_NumZoneH.GetIntValue();

                uiLmt_Lbl_Tmp[i].Visible = isRngIn;

                uiLmt_Tbx_TmpTop_Lower[i].Visible = isRngIn;
                uiLmt_Tbx_TmpTop_Lower[i].SetValue(templowerTop[i]);

                uiLmt_Tbx_TmpTop_Upper[i].Visible = isRngIn;
                uiLmt_Tbx_TmpTop_Upper[i].SetValue(tempupperTop[i]);

                uiLmt_Tbx_TmpBot_Lower[i].Visible = isRngIn;
                uiLmt_Tbx_TmpBot_Lower[i].SetValue(templowerBot[i]);

                uiLmt_Tbx_TmpBot_Upper[i].Visible = isRngIn;
                uiLmt_Tbx_TmpBot_Upper[i].SetValue(tempupperBot[i]);
            }
        }

        private void UpdateGUI_OptionPage(PREF pref)
        {
            uiMain_Cbx_DisableBuzzer.Checked = pref.DisableBuzzer;
            uiMain_Chk_CoolSVInvisible.Checked = pref.IsCoolSvInvisible;
            uiMain_Cbx_PLCCheck.Checked = pref.DidNewPlcCheckUse;

            uiOpt_Cbx_EachTmpErr.Checked = pref.useEachTmpAlarm;

            uiOpt_Cbx_UseDigitTmp.Checked = pref.useTmpWithDecimalPoint;
            uiOpt_Cbx_UseDigitBms.Checked = pref.useBmsWithDecimalPoint;

            uiOpt_Cbx_UseRms.Checked = pref.useRMS;
            uiOpt_Cbx_UseTms.Checked = pref.useTMS;

            uiOpt_Chk_NewHanyoungController.Checked = pref.UseNewHanyoungController;

            uiOpt_Chk_UseSecondLogInterval.Checked = pref.UseSecondLogInterval;

            uiChkTestModeUsed.Checked = pref.TestModeActivated;
            uiChkILNBUsed.Checked = pref.ILNBUsed;

            uiMain_Cbx_AntiFlex.Checked = PREF.Get().UseAntiFlex;

            uiChk_EnableRSMS.Checked = PREF.Get().RsmsEnabled;
            uiChk_Options_OnlyUse1stCoolZone.Checked = PREF.Get().Options_OnlyUse1stCoolZone;
            uiChk_Options_HideEntranceZone.Checked = PREF.Get().Options_HideEntranceZone;
            uiChk_Options_HideCoolZone.Checked = PREF.Get().Options_HideCoolZone;
            uiChk_Options_UseSuction.Checked = PREF.Get().UseRTSMLink;
            uiChk_Options_UseAutoRemovePcbIcon.Checked = PREF.Get().Options_UseAutoRemovePcbIcon;
            uiChk_Options_UseBarcodeSystem.Checked = PREF.Get().OPT_UseBarcodeSystem;
            uiChk_Options_UseFloatPointForN2.Checked = PREF.Get().OPT_UseFloatPointForN2;
            uiChkOpt_UseYokokwaN2Ctrl.Checked = PREF2.Get.OPT_UseYokokawaN2Controller;
            uiChk_Options_UseHandScannerSystem.Checked = PREF.Get().OPT_UseHandScannerSystem;

            // 260307 jdh 전시회
            chkAutoN2Concentration.Checked = PREF2.Get.AutoN2Concentration;
            // 261020 lkb TRN N2발란스 젹용
            chkUseN2BalanceMode.Checked = PREF2.Get.UseN2BalanceMode;
            // 261111 lkb 오일 자동급유 적용
            chkUseAutoOilLubrication.Checked = PREF2.Get.UseAutoOilLubricattion;

            // 261105 jdh 삼성전자 흡입형 f82sW 이머전시1~4, 과열알람1~2, 도어 Open시 메세지 박스 등장하는 기능
            ChkUseInterlockMessageBoxSuctionType.Checked = PREF2.Get.UseInterlockMessageBoxSuctionType;

            //260716 lkb 삼현 은일장비와 폭정보 송수신
            chkUseEuninInterface.Checked = PREF2.Get.UseEunilInterface;
            chkUseTsmStandardSecsGem.Checked = PREF.Get().UseTsmStandardSecsGem;
            //260716 lkb 알람가이드 사용
            chkUseAlarmGuide.Checked = PREF2.Get.UseAlarmGuide;
            ACW_UpdateUI();

            // 온양 삼성전자 흡입형 리플로우 FDC 항목 임시 고정.
            uiOption_Txt_FdcBmsName.Text = PREF.Get().FDC1_2ndIvtName;
            uiOption_Txt_FdcBmsValue.Text = PREF.Get().FDC1_2ndIvtPv;

            LoadPREF2();
        }

        #endregion
    }
}
