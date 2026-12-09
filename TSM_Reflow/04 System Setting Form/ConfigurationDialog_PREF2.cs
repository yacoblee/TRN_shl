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
        #region PREF2
        private void LoadPREF2()
        {
            opt_chkDisableAutoStopWhenPcbExists.Checked = PREF2.Get.Opt_DisableAutoStopWhenPcbExists;

            chkSleepModeEnabled.Checked = PREF2.Get.SleepModeEnabled;
            ChkUseMonitoringOfFmsCirculationTemperature.Checked = PREF2.Get.UseFmsTempMonitoring;
            chkEnabledFlashingUI.Checked = PREF2.Get.EnabledFlashingUI;
            chkEnabledDiaplayOutOfRange.Checked = PREF2.Get.EnabledDisplayOutOfRange;
            chkEnableDisplay_SMEMA.Checked = PREF2.Get.EnableDisplay_SMEMA;
            chkEnableDisplay_TC.Checked = PREF2.Get.EnableDisplay_TC;
            chkEnableDisplay_N2.Checked = PREF2.Get.EnableDisplay_N2;
            chkUseRPMS.Checked = PREF2.Get.UseRPMS;
            chkHoMonitor.Checked = PREF2.Get.HO_Enabled;
            chkNoneBlinkMode.Checked = PREF2.Get.SamsungTowerLamp;

            txtEntryGap.Text = PREF2.Get.DistanceSensorEntryZone_mm.ToString();
            txtExitGap.Text = PREF2.Get.DistanceSensorExitZone_mm.ToString();

            NumCvsTolerancePercent.Value = PREF2.Get.CvsTolerancePercent;

            ChkNewPcbDropSettingsUsed.Checked = PREF2.Get.NewPcbDropSettingsUsed;

            chkUseTurningOffTowerLampInManualMode.Checked = PREF2.Get.UseTurningOffTowerLampInManualMode;
            chkShowBigPcbIcon.Checked = PREF2.Get.ShowBigPcbIcon;

            chkUseExitZone.Checked = PREF2.Get.UseExitZone;

            chkUseAlarmLevels2.Checked = PREF2.Get.UseAlarmLevels2;

            numLogRetentionDays.Value = PREF2.Get.LogRetentionDays;

            ///260819 로그보관기간 설정
            numNewLogRetentionDays.Value = PREF2.Get.NewLogRetentionDays;
            chkUseNewLogRemove.Checked = PREF2.Get.useNewLogRetentionDays;
            
            chkUseDebugLog.Checked = PREF2.Get.DebugLogEnabled;
            chkUseFamecsAutoCvwChange.Checked = PREF2.Get.UseFamecsAutoCvwChange;
            chkUseVerifyCvs.Checked = PREF2.Get.UseVerifyCvs;

            chkUseEcMonitorHeaters.Checked = PREF2.Get.UseEcMonitorHeaters;
            chkUseEcMonitorMotors.Checked = PREF2.Get.UseEcMonitorMotors;

            // N2 Flux Control & Monitor
            ChkEnabledPlc2.Checked = PREF2.Get.Plc2Enabled;
            CmbPortNamePlc2.Enabled = PREF2.Get.Plc2Enabled;
            pnlN2FluxMonitor.Enabled = PREF2.Get.Plc2Enabled;
            pnlRegulatorMonitor.Enabled = PREF2.Get.Plc2Enabled;
            pnlDuctMonitor.Enabled = PREF2.Get.Plc2Enabled;

            // 260727 jdh
            chkUseRppmConnectAlarmTimer.Checked = PREF2.Get.UseRppmConnectAlarmTimer;
            chkUseRtpmConnectAlarmTimer.Checked = PREF2.Get.UseRtpmConnectAlarmTimer;

            // 261008 jdh 삼성전자 온양 흡입형 리플로우 설정창에서 순차기동 옵션 설정 못하게 하는 기능 추가
            ChkLockSequentialStartupSetting.Checked = PREF2.Get.LockSequentialStartupSetting;

            CmbPortNamePlc2.Items.Clear();
            CmbPortNamePlc2.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames());
            CmbPortNamePlc2.SelectedItem = PREF2.Get.PortName_Plc2;
            //txtLogInterval_Plc2.Value = PREF2.Get.LogInterval_Plc2;

            ChkEnabledRegulatorMonitor.Checked = RegulatorPressureMonitor.CFG.Get.Use;
            chkRegulator1.Checked = RegulatorPressureMonitor.CFG.Get.Enableds[0];
            chkRegulator2.Checked = RegulatorPressureMonitor.CFG.Get.Enableds[1];
            chkRegulator3.Checked = RegulatorPressureMonitor.CFG.Get.Enableds[2];
            chkRegulator4.Checked = RegulatorPressureMonitor.CFG.Get.Enableds[3];
            chkRegulator5.Checked = RegulatorPressureMonitor.CFG.Get.Enableds[4];

            ChkEnabledFlowrateMonitor.Checked = N2FlowrateControl.CFG.Get.Use;
            chkN2Flux1.Checked = N2FlowrateControl.CFG.Get.Enableds[0];
            chkN2Flux2.Checked = N2FlowrateControl.CFG.Get.Enableds[1];
            chkN2Flux3.Checked = N2FlowrateControl.CFG.Get.Enableds[2];
            chkN2Flux4.Checked = N2FlowrateControl.CFG.Get.Enableds[3];
            chkN2Flux5.Checked = N2FlowrateControl.CFG.Get.Enableds[4];
            chkN2Flux6.Checked = N2FlowrateControl.CFG.Get.Enableds[5];
            chkN2Flux7.Checked = N2FlowrateControl.CFG.Get.Enableds[6];
            chkN2Flux8.Checked = N2FlowrateControl.CFG.Get.Enableds[7];
            chkN2Flux9.Checked = N2FlowrateControl.CFG.Get.Enableds[8];
            chkN2Flux10.Checked = N2FlowrateControl.CFG.Get.Enableds[9];

            ChkEnabledDuctMonitor.Checked = ExhaustDuctControl.CFG.Get.Use;
            chkDuct1.Checked = ExhaustDuctControl.CFG.Get.Enableds[0];
            chkDuct2.Checked = ExhaustDuctControl.CFG.Get.Enableds[1];
            chkDuct3.Checked = ExhaustDuctControl.CFG.Get.Enableds[2];
            chkDuct4.Checked = ExhaustDuctControl.CFG.Get.Enableds[3];

            TxtLogIntervalDuctMonitor.Decimal = ExhaustDuctControl.CFG.Get.LogInterval;
            TxtLogIntervalFlowrateMonitor.Decimal = N2FlowrateControl.CFG.Get.LogInterval;
            TxtLogIntervalRegulatorMonitor.Decimal = RegulatorPressureMonitor.CFG.Get.LogInterval;
        }

        private void SavePREF2()
        {
            PREF2.Get.Opt_DisableAutoStopWhenPcbExists = opt_chkDisableAutoStopWhenPcbExists.Checked;
            PREF2.Get.SleepModeEnabled = chkSleepModeEnabled.Checked;
            PREF2.Get.UseFmsTempMonitoring = ChkUseMonitoringOfFmsCirculationTemperature.Checked;
            PREF2.Get.EnabledFlashingUI = chkEnabledFlashingUI.Checked;
            PREF2.Get.EnabledDisplayOutOfRange = chkEnabledDiaplayOutOfRange.Checked;
            PREF2.Get.EnableDisplay_SMEMA = chkEnableDisplay_SMEMA.Checked;
            PREF2.Get.EnableDisplay_TC = chkEnableDisplay_TC.Checked;
            PREF2.Get.EnableDisplay_N2 = chkEnableDisplay_N2.Checked;
            PREF2.Get.UseRPMS = chkUseRPMS.Checked;
            PREF2.Get.HO_Enabled = chkHoMonitor.Checked;
            PREF2.Get.SamsungTowerLamp = chkNoneBlinkMode.Checked;

            PREF2.Get.DistanceSensorEntryZone_mm = txtEntryGap.Text.ToInt();
            PREF2.Get.DistanceSensorExitZone_mm = txtExitGap.Text.ToInt();

            PREF2.Get.CvsTolerancePercent = (int)NumCvsTolerancePercent.Value;
            PREF2.Get.NewPcbDropSettingsUsed = ChkNewPcbDropSettingsUsed.Checked;

            PREF2.Get.UseTurningOffTowerLampInManualMode = chkUseTurningOffTowerLampInManualMode.Checked;
            PREF2.Get.ShowBigPcbIcon = chkShowBigPcbIcon.Checked;
            PREF2.Get.UseExitZone = chkUseExitZone.Checked;

            PREF2.Get.UseAlarmLevels2 = chkUseAlarmLevels2.Checked;

            PREF2.Get.LogRetentionDays = (int)numLogRetentionDays.Value;

            ///260819 lkb 로그보관기간 설정
            PREF2.Get.NewLogRetentionDays = (int)numNewLogRetentionDays.Value;
            PREF2.Get.useNewLogRetentionDays = chkUseNewLogRemove.Checked;

            PREF2.Get.DebugLogEnabled = chkUseDebugLog.Checked;

            PREF2.Get.UseFamecsAutoCvwChange = chkUseFamecsAutoCvwChange.Checked;
            PREF2.Get.UseVerifyCvs = chkUseVerifyCvs.Checked;

            PREF2.Get.UseEcMonitorHeaters = chkUseEcMonitorHeaters.Checked;
            PREF2.Get.UseEcMonitorMotors = chkUseEcMonitorMotors.Checked;

            if (CmbPortNamePlc2.SelectedItem != null)
            {
                var portName = CmbPortNamePlc2.SelectedItem.ToString();
                if (portName.ToUpper().StartsWith("COM"))
                {
                    PREF2.Get.PortName_Plc2 = portName;
                }
            }
            PREF2.Get.Plc2Enabled = ChkEnabledPlc2.Checked;
            //PREF2.Get.LogInterval_Plc2 = (int)txtLogInterval_Plc2.Value;

            // 260307 jdh 전시회
            PREF2.Get.AutoN2Concentration = chkAutoN2Concentration.Checked;
            // 261020 lkb TRN N2 발란스 적용
            PREF2.Get.UseN2BalanceMode = chkUseN2BalanceMode.Checked;

            // 261105 jdh 삼성전자 흡입형 f82sW 이머전시1~4, 과열알람1~2, 도어 Open시 메세지 박스 등장하는 기능
            PREF2.Get.UseInterlockMessageBoxSuctionType = ChkUseInterlockMessageBoxSuctionType.Checked; 

            // 261111 lkb 오일 자동급유 적용
            PREF2.Get.UseAutoOilLubricattion = chkUseAutoOilLubrication.Checked;
            
            // 260716 삼현 은일장비와 폭정보 송수신
            PREF2.Get.UseEunilInterface = chkUseEuninInterface.Checked;

            // 260820 lkb 알람가이드 사용
            PREF2.Get.UseAlarmGuide = chkUseAlarmGuide.Checked;

            // 260727 jdh
            PREF2.Get.UseRppmConnectAlarmTimer = chkUseRppmConnectAlarmTimer.Checked;
            PREF2.Get.UseRtpmConnectAlarmTimer = chkUseRtpmConnectAlarmTimer.Checked;

            // 261008 jdh 삼성전자 온양 흡입형 리플로우 설정창에서 순차기동 옵션 설정 못하게 하는 기능 추가
            PREF2.Get.LockSequentialStartupSetting = ChkLockSequentialStartupSetting.Checked;

            PREF2.Set();

            // N2 Flux Control & Monitor
            N2FlowrateControl.CFG.Get.Use = ChkEnabledFlowrateMonitor.Checked;
            N2FlowrateControl.CFG.Get.LogInterval = (int)TxtLogIntervalFlowrateMonitor.Decimal;
            N2FlowrateControl.CFG.Get.Enableds[0] = chkN2Flux1.Checked;
            N2FlowrateControl.CFG.Get.Enableds[1] = chkN2Flux2.Checked;
            N2FlowrateControl.CFG.Get.Enableds[2] = chkN2Flux3.Checked;
            N2FlowrateControl.CFG.Get.Enableds[3] = chkN2Flux4.Checked;
            N2FlowrateControl.CFG.Get.Enableds[4] = chkN2Flux5.Checked;
            N2FlowrateControl.CFG.Get.Enableds[5] = chkN2Flux6.Checked;
            N2FlowrateControl.CFG.Get.Enableds[6] = chkN2Flux7.Checked;
            N2FlowrateControl.CFG.Get.Enableds[7] = chkN2Flux8.Checked;
            N2FlowrateControl.CFG.Get.Enableds[8] = chkN2Flux9.Checked;
            N2FlowrateControl.CFG.Get.Enableds[9] = chkN2Flux10.Checked;
            N2FlowrateControl.CFG.Set();

            RegulatorPressureMonitor.CFG.Get.Use = ChkEnabledRegulatorMonitor.Checked;
            RegulatorPressureMonitor.CFG.Get.LogInterval = (int)TxtLogIntervalRegulatorMonitor.Decimal;
            RegulatorPressureMonitor.CFG.Get.Enableds[0] = chkRegulator1.Checked;
            RegulatorPressureMonitor.CFG.Get.Enableds[1] = chkRegulator2.Checked;
            RegulatorPressureMonitor.CFG.Get.Enableds[2] = chkRegulator3.Checked;
            RegulatorPressureMonitor.CFG.Get.Enableds[3] = chkRegulator4.Checked;
            RegulatorPressureMonitor.CFG.Get.Enableds[4] = chkRegulator5.Checked;
            RegulatorPressureMonitor.CFG.Set();

            ExhaustDuctControl.CFG.Get.Use = ChkEnabledDuctMonitor.Checked;
            ExhaustDuctControl.CFG.Get.LogInterval = (int)TxtLogIntervalDuctMonitor.Decimal;
            ExhaustDuctControl.CFG.Get.Enableds[0] = chkDuct1.Checked;
            ExhaustDuctControl.CFG.Get.Enableds[1] = chkDuct2.Checked;
            ExhaustDuctControl.CFG.Get.Enableds[2] = chkDuct3.Checked;
            ExhaustDuctControl.CFG.Get.Enableds[3] = chkDuct4.Checked;
            ExhaustDuctControl.CFG.Set();



        }
        #endregion
    }
}
