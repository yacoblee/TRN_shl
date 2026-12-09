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
        #region Languages
        private void InitializeGlobalLanguage()
        {
            MessagePage_InitializeGlobalLanguage();

            TabBasicPage.Text = Langs.SYSTEM_SETTING_TAB_MACHINE;
            TabHeatingStep.Text = Langs.SYSTEM_SETTING_TAB_HEATEING_STEP;
            TabMsgs.Text = Langs.SYSTEM_SETTING_TAB_MESSAGE;
            TabPSA.Text = Langs.SYSTEM_SETTING_TAB_FLUX_RATE_CONTROL;
            TabSensors.Text = Langs.SYSTEM_SETTING_TAB_MOTOR_SENSOR;
            TabIOMonitor.Text = Langs.SYSTEM_SETTING_TAB_IO_MONITORING;
            TabLimits.Text = Langs.SYSTEM_SETTING_TAB_LIMIT;

            uiMain_Lbl_ReflowPort.Text = Langs.SYSTEM_SETTING_MACHINE_PORT_REFLOW;
            uiMain_Lbl_UPSPort.Text = Langs.SYSTEM_SETTING_MACHINE_PORT_UPS;
            uiMain_Lbl_MakerName.Text = Langs.SYSTEM_SETTING_MACHINE_COMPANY;
            label87.Text = Langs.SYSTEM_SETTING_MACHINE_USE_TOP_TEMP;
            uiMain_Lbl_GEM.Text = Langs.SYSTEM_SETTING_MACHINE_SECS_GEM;
            uiMain_Lbl_CVDirection.Text = Langs.SYSTEM_SETTING_MACHINE_CONVEYOR_DIRECTION;
            uiMain_Lbl_ModelName.Text = Langs.SYSTEM_SETTING_MACHINE_MODEL_TYPE;
            uiMain_Lbl_GEMType.Text = Langs.SYSTEM_SETTING_MACHINE_TYPE;
            uiMain_Lbl_Clean.Text = Langs.SYSTEM_SETTING_MACHINE_CLEANING_MODE;
            uiMain_Lbl_BmSpeedName.Text = Langs.SYSTEM_SETTING_MACHINE_BLOWER;
            uiMain_Lbl_UnitBlower.Text = Langs.SYSTEM_SETTING_MACHINE_BLOWER_UNIT;
            uiMain_Lbl_CvSpeedName.Text = Langs.SYSTEM_SETTING_MACHINE_CONVEYOR_SPEED;
            uiMain_Lbl_UnitCvSpeed.Text = Langs.SYSTEM_SETTING_MACHINE_SPEED_UNIT;
            uiMain_Lbl_CvWidthName.Text = Langs.SYSTEM_SETTING_MACHINE_CONVEYOR_WIDTH;
            uiMain_Lbl_NumZoneH.Text = Langs.SYSTEM_SETTING_MACHINE_ZONE_COUNT;
            uiMain_Lbl_CVWOrg.Text = Langs.SYSTEM_SETTING_MACHINE_CONVEYOR_ORIGIN;
            uiMain_Lbl_PCBMntrNum.Text = Langs.SYSTEM_SETTING_MACHINE_PCB_MONITOR_CONVEYOR_RAIL_COUNT;
            uiMain_Lbl_NumZoneC.Text = Langs.SYSTEM_SETTING_MACHINE_COOLING_COUNT;
            uiMain_Lbl_Lubrication.Text = Langs.SYSTEM_SETTING_MACHINE_OIL_LUBRICATION;
            uiMain_Lbl_AutoStopTime.Text = Langs.SYSTEM_SETTING_MACHINE_AUTO_STOP_TIME;
            uiMain_Lbl_Log.Text = Langs.SYSTEM_SETTING_MACHINE_LOG;
            uiMain_Lbl_LogInterval.Text = Langs.SYSTEM_SETTING_MACHINE_SAVE_CYCLE;
            uiMain_Lbl_LogSave.Text = Langs.ON;
            uiMain_Lbl_N2Quick.Text = Langs.SYSTEM_SETTING_MACHINE_N2_QUICK_CHARGE;
            uimain_Lbl_N2Only.Text = Langs.SYSTEM_SETTING_MACHINE_N2_EXCLUSIVE;
            uiMain_Btn_PVLog.Text = Langs.SYSTEM_SETTING_MACHINE_CHANGE;
            uiMain_Btn_FDCLog.Text = Langs.SYSTEM_SETTING_MACHINE_CHANGE;
            uiMain_Btn_StatusLog.Text = Langs.SYSTEM_SETTING_MACHINE_CHANGE;
            uiMain_Btn_PrdCntLog.Text = Langs.SYSTEM_SETTING_MACHINE_CHANGE;
            uiMain_Lbl_PSA.Text = Langs.SYSTEM_SETTING_MACHINE_PSA;
            uiMain_Lbl_MaxTmp.Text = Langs.SYSTEM_SETTING_MACHINE_MAX_TEMP;
            uiMain_Lbl_CoolingOnOff.Text = Langs.SYSTEM_SETTING_MACHINE_COOL_MOTOR_ON_OFF;
            uiMain_Lbl_PSATable.Text = Langs.SYSTEM_SETTING_MACHINE_PSA_TUNING_DISPLAY;
            uiMain_lbl_TempOffsetSW.Text = Langs.SYSTEM_SETTING_MACHINE_TEMP_OFFSET;
            uiMain_Lbl_Language.Text = Langs.SYSTEM_SETTING_MACHINE_LANGUAGE;
            uiMain_Lbl_SMEMA.Text = Langs.SYSTEM_SETTING_MACHINE_SMEMA;
            uiMain_Lbl_Color.Text = Langs.SYSTEM_SETTING_MACHINE_TEMPERATURE_COLOR;
            uiMain_Btn_ColorZoneH.Text = Langs.SYSTEM_SETTING_MACHINE_HEATING_COLOR;
            uiMain_Btn_ColorZoneE.Text = Langs.SYSTEM_SETTING_MACHINE_FRONT_COLOR;
            uiMain_Btn_ColorZoneC.Text = Langs.SYSTEM_SETTING_MACHINE_COOLING_COLOR;
            uiMain_Lbl_InnerPurity.Text = Langs.SYSTEM_SETTING_MACHINE_INNER_PURITY;
            uiMain_Lbl_IOMonitor.Text = Langs.SYSTEM_SETTING_MACHINE_IO_MONITOR;
            uiMain_Lbl_Legend.Text = Langs.SYSTEM_SETTING_MACHINE_LEGEND;
            uiMain_Lbl_ThermoType.Text = Langs.SYSTEM_SETTING_MACHINE_IMAGE_TYPE;
            uiMain_Ctr_ThemoDsp.Text = Langs.SYSTEM_SETTING_MACHINE_TEMPERATURE_SAMPLE;
            uiMain_Gbx_TmpChannel.Text = Langs.SYSTEM_SETTING_MACHINE_HARDWARE_CHANNEL_ASSIGN;
            label146.Text = Langs.SYSTEM_SETTING_MACHINE_HARDWARE_CHANNEL_TOP;
            label145.Text = Langs.SYSTEM_SETTING_MACHINE_HARDWARE_CHANNEL_BOT;
            label148.Text = Langs.SYSTEM_SETTING_MACHINE_HARDWARE_CHANNEL_FRONT;
            label149.Text = Langs.SYSTEM_SETTING_MACHINE_HARDWARE_CHANNEL_COOLING;
            uiMain_Gbx_TmpChannel_NA.Text = Langs.SYSTEM_SETTING_MACHINE_CHANNEL_NOT_ASSIGN_DEFAULT_TEMP_SETTING;
            label167.Text = Langs.SYSTEM_SETTING_MACHINE_CHANNEL_NOT_ASSIGN_DEFAULT_TEMP_SETTING_CHANNEL;
            label169.Text = Langs.SYSTEM_SETTING_MACHINE_CHANNEL_NOT_ASSIGN_DEFAULT_TEMP_SETTING_SET_TEMP;
            label184.Text = Langs.SYSTEM_SETTING_MACHINE_CHANNEL_NOT_ASSIGN_DEFAULT_TEMP_SETTING_CHANNEL;
            label168.Text = Langs.SYSTEM_SETTING_MACHINE_CHANNEL_NOT_ASSIGN_DEFAULT_TEMP_SETTING_SET_TEMP;
            uiMain_Gbx_TmpOffset.Text = Langs.SYSTEM_SETTING_MACHINE_CALIBRATION_TEMP;
            uiMain_Chk_TmpOffsetAllApply.Text = Langs.SYSTEM_SETTING_MACHINE_CALIBRATION_TEMP_ALL_APPLY;
            label20.Text = Langs.SYSTEM_SETTING_MACHINE_CALIBRATION_TEMP_TOP;
            label19.Text = Langs.SYSTEM_SETTING_MACHINE_CALIBRATION_TEMP_BOTTOM;
            uiMain_Lbl_Language.Text = Langs.SYSTEM_SETTING_MACHINE_LANGUAGE;

            label115.Text = Langs.SYSTEM_SETTING_RUN_STEP_SELECT_RUN_STEP;
            tabPage5.Text = Langs.SYSTEM_SETTING_RUN_STEP_2ND_RUN_STEP;
            tabPage6.Text = Langs.SYSTEM_SETTING_RUN_STEP_3RD_RUN_STEP;
            label112.Text = Langs.SYSTEM_SETTING_RUN_STEP_1ST_RUN_SETTING;
            label69.Text = Langs.SYSTEM_SETTING_RUN_STEP_2ND_RUN_SETTING;
            label77.Text = Langs.SYSTEM_SETTING_RUN_STEP_3RD_RUN_SETTING;

            label45.Text = Langs.SYSTEM_SETTING_RUN_STEP_1ST_RUN_SETTING;
            label40.Text = Langs.SYSTEM_SETTING_RUN_STEP_2ND_RUN_SETTING;
            label24.Text = Langs.SYSTEM_SETTING_RUN_STEP_3RD_RUN_SETTING;

            labelError.Text = Langs.SYSTEM_SETTING_RUN_STEP_ERROR_SELECT_UNSPECIFIED_ZONE;
            labelError1.Text = Langs.SYSTEM_SETTING_RUN_STEP_ERROR_SELECT_UNSPECIFIED_ZONE;

            uiLimits_Gbx_PSA.Text = Langs.SYSTEM_SETTING_LIMIT_AUTO_PSA_SWING_TIME_SETTING;
            label103.Text = Langs.SYSTEM_SETTING_LIMIT_FLOWRATE_L_MIN;
            label102.Text = Langs.SYSTEM_SETTING_LIMIT_CONTROL_PURITY_PPM;
            uiLimits_Gbx_Lubri.Text = Langs.SYSTEM_SETTING_LIMIT_OIL_LUBRICATION;
            label129.Text = Langs.SYSTEM_SETTING_LIMIT_OIL_LUBRICATION_MIN;
            label128.Text = Langs.SYSTEM_SETTING_LIMIT_OIL_LUBRICATION_MAX;
            label126.Text = Langs.SYSTEM_SETTING_LIMIT_OIL_LUBRICATION_DEFAULT;
            label93.Text = Langs.SYSTEM_SETTING_FLOW_RATE_CONTROL_NUMBER;
            //label92.Text = Langs.SYSTEM_SETTING_FLOW_RATE_CONTROL_VOLT;
            label91.Text = Langs.SYSTEM_SETTING_FLOW_RATE_CONTROL_FLOW_RATE_L_MIN;
            label90.Text = Langs.SYSTEM_SETTING_FLOW_RATE_CONTROL_FLOW_RATE_M3_H;
            label100.Text = Langs.SYSTEM_SETTING_FLOW_RATE_CONTROL_FLOW_RATE_SCFH;
            label89.Text = Langs.ON;
            uiSen_Lbl_ElecPower.Text = Langs.SYSTEM_SETTING_MOTOR_SENSOR_AND_FLOW_RATE_VOLTAGE_USE_VOLTAGE;
            uiSen_Chk_ElecPower.Text = Langs.USE;
            uiSen_Lbl_N2Flowrate.Text = Langs.SYSTEM_SETTING_MOTOR_SENSOR_AND_FLOW_RATE_VOLTAGE_USE_FLOWRATE;
            uiSen_Chk_N2Flowrate.Text = Langs.USE;
            uiSen_Lbl_MotorSensor.Text = Langs.SYSTEM_SETTING_MOTOR_SENSOR_AND_FLOW_RATE_VOLTAGE_USE_MOTOR_SENSOR;
            uiSen_Chk_MotorSensor.Text = Langs.USE;
            uiSen_Lbl_UnitFlowrate.Text = Langs.SYSTEM_SETTING_MOTOR_SENSOR_AND_FLOW_RATE_VOLTAGE_FLOW_RATE_UNIT;
            labelSensorTop.Text = Langs.SYSTEM_SETTING_MOTOR_SENSOR_AND_FLOW_RATE_VOLTAGE_TOP;
            labelSensorBottom.Text = Langs.SYSTEM_SETTING_MOTOR_SENSOR_AND_FLOW_RATE_VOLTAGE_BOTTOM;
            labelSensorCool.Text = Langs.SYSTEM_SETTING_MOTOR_SENSOR_AND_FLOW_RATE_VOLTAGE_COOLING;
            lblFmsCirculatingMotors.Text = Langs.FmsCirculating;

            uiLimits_Gbx_Tmp.Text = Langs.USER_SETTING_RANGE_TEMP_LIMIT;
            checkTempAllApply.Text = Langs.USER_SETTING_RANGE_ALL_APPLY;
            checkCvsAllApply.Text = Langs.USER_SETTING_RANGE_ALL_APPLY;
            checkCvwAllApply.Text = Langs.USER_SETTING_RANGE_ALL_APPLY;
            checkFanAllApply.Text = Langs.USER_SETTING_RANGE_ALL_APPLY;
            uiLimits_Gbx_CVS.Text = Langs.USER_SETTING_RANGE_CVS_LIMIT;
            uiLimits_Gbx_CVW.Text = Langs.USER_SETTING_RANGE_CVW_LIMIT;
            uiLimits_Gbx_Inv.Text = Langs.USER_SETTING_RANGE_FAN_LIMIT;
            uiLimits_Gbx_PCBStop.Text = Langs.USER_SETTING_RANGE_PCB_STOP_LIMIT;
            uiLimits_Gbx_Air.Text = Langs.USER_SETTING_RANGE_OXGEN_LIMIT;
            label28.Text = Langs.TOP;
            label29.Text = Langs.BOTTOM;
            label49.Text = Langs.USER_SETTING_RANGE_LOWER;
            label48.Text = Langs.USER_SETTING_RANGE_UPPER;
            label51.Text = Langs.USER_SETTING_RANGE_LOWER;
            label50.Text = Langs.USER_SETTING_RANGE_UPPER;
            label35.Text = Langs.USER_SETTING_RANGE_LOWER;
            label34.Text = Langs.USER_SETTING_RANGE_UPPER;
            label38.Text = Langs.USER_SETTING_RANGE_LOWER;
            label37.Text = Langs.USER_SETTING_RANGE_UPPER;
            label31.Text = Langs.USER_SETTING_RANGE_LOWER;
            label30.Text = Langs.USER_SETTING_RANGE_UPPER;
            label55.Text = Langs.USER_SETTING_RANGE_LOWER;
            label54.Text = Langs.USER_SETTING_RANGE_UPPER;
            label56.Text = "ppm" + Langs.USER_SETTING_RANGE_LOWER;
            label53.Text = "ppm" + Langs.USER_SETTING_RANGE_UPPER;
            label58.Text = "%" + Langs.USER_SETTING_RANGE_LOWER;
            label57.Text = "%" + Langs.USER_SETTING_RANGE_UPPER;
            label99.Text = Langs.USER_SETTING_RANGE_PPM_MIN;
            label98.Text = Langs.USER_SETTING_RANGE_PPM_MAX;

            label72.Text = Langs.TOP;
            label71.Text = Langs.BOTTOM;
            label187.Text = Langs.FRONT;
            label186.Text = Langs.COOL;
            label74.Text = Langs.TOP;
            label75.Text = Langs.BOTTOM;
            label188.Text = Langs.FRONT;
            label189.Text = Langs.COOL;
            label79.Text = Langs.TOP_ZONE;
            label80.Text = Langs.BOTTOM;
            label190.Text = Langs.FRONT;
            label191.Text = Langs.COOL;

            label82.Text = Langs.TOP;
            label83.Text = Langs.BOTTOM;
            label192.Text = Langs.FRONT;
            label193.Text = Langs.COOL;
            label42.Text = Langs.TOP;
            label43.Text = Langs.BOTTOM;
            label194.Text = Langs.FRONT;
            label195.Text = Langs.COOL;
            label26.Text = Langs.TOP_ZONE;
            label27.Text = Langs.BOTTOM;
            label196.Text = Langs.FRONT;
            label197.Text = Langs.COOL;

            uiMain_Chk_UPS.Text = Langs.USE;
            chkUseEntryZone.Text = Langs.UseEntry;
            chkUseExitZone.Text = Langs.UseExit;
            uiMain_Chk_OnlyTopTmp.Text = Langs.USE;
            uiMain_Chk_GEM.Text = Langs.USE;
            chkUseAutoClean.Text = Langs.USE;
            uiMain_Chk_Lubrication.Text = Langs.USE;
            uiMain_Chk_PCOff.Text = Langs.SYSTEM_SETTING_TAB_PC_OFF;
            uiMain_Chk_LogInterval.Text = Langs.USE;
            uiMain_Chk_PVLog.Text = Langs.USE;
            uiMain_Chk_N2Quick.Text = Langs.USE;
            //checkBoxYura.Text = Langs.USE;
            ChkUsePSA.Text = Langs.USE;
            //ChkUsePSATuning.Text = Langs.USE;
            uiMain_Chk_SMEMA.Text = Langs.USE;
            uiMain_Chk_PVLog.Text = Langs.USE;
            uiMain_Chk_AirLmtDsp.Text = Langs.USE;
            uiMain_Chk_InnerPurity.Text = Langs.USE;
            uiMain_Chk_IOMonitor.Text = Langs.USE;
            uiMain_Chk_Legend.Text = Langs.USE;
            uiMain_Chk_TmpOffsetSW.Text = Langs.USE;
            uiMain_Chk_CoolingOnOff.Text = Langs.USE;
            uiMain_Chk_UseZoneC.Text = Langs.SYSTEM_SETTING_TAB_CHANNEL_USE;
            uiMain_Chk_FDCLog.Text = Langs.USE;
            uiMain_chk_StatusLog.Text = Langs.USE;
            uiMain_Chk_PrdCntLog.Text = Langs.USE;

            englishPage.Text = Langs.MESSAGE_STATUS_ERROR;
            // 261107 jdh 알람5 추가
            ErrorMessagePage2.Text = Langs.MESSAGE_STATUS_ERROR2;
            MaintenancePage.Text = Langs.MESSAGE_STATUS_MAINTENANCE;



            uiMain_Lbl_EquipType.Text = Langs.SYSTEM_SETTING_MACHINE_OPERATE_TYPE;
            uiMain_Lbl_Line.Text = Langs.SYSTEM_SETTING_LINE_NUMBER;
            label202.Text = Langs.SYSTEM_SETTING_FLOW_RATE_CONTROL_SWINGTIME;
            uiSen_Gbx_MotorSensors.Text = Langs.SYSTEM_SETTING_MOTOR_SENSOR_AND_FLOW_RATE_VOLTAGE_USE_MOTOR_SENSOR;
            label212.Text = Langs.SYSTEM_SETTING_IO_MONITOR_IO_MONITOR_INI_FILE;
            button1.Text = Langs.SYSTEM_SETTING_IO_MONITOR_EXPORT_INI;
            tabPage1.Text = Langs.SYSTEM_SETTING_IO_MONITOR_INPUT;
            tabPage2.Text = Langs.SYSTEM_SETTING_IO_MONITOR_OUTPUT;
            labelInputAddr1.Text = Langs.SYSTEM_SETTING_IO_MONITOR_ADDRESS;
            labelInputName1.Text = Langs.SYSTEM_SETTING_IO_MONITOR_NAME;
            labelInputAddr2.Text = Langs.SYSTEM_SETTING_IO_MONITOR_ADDRESS;
            labelInputName2.Text = Langs.SYSTEM_SETTING_IO_MONITOR_NAME;

            labelOutputAddr1.Text = Langs.SYSTEM_SETTING_IO_MONITOR_ADDRESS;
            labelOutputName1.Text = Langs.SYSTEM_SETTING_IO_MONITOR_NAME;
            labelOutputAddr2.Text = Langs.SYSTEM_SETTING_IO_MONITOR_ADDRESS;
            labelOutputName2.Text = Langs.SYSTEM_SETTING_IO_MONITOR_NAME;

            this.Text = Langs.SYSTEM_SETTING;

            BtnSave.Text = Langs.BUTTON_APPLY;
            BtnCancel.Text = Langs.BUTTON_CANCEL;
            uiLbl_Password.Text = Langs.USER_ACCOUNT_PASSWORD;
            uiBtn_Password.Text = Langs.BUTTON_OK;
            uiMain_Lbl_Company.Text = Langs.CompanyLabel_Preference; //2015-10-20
            uiMain_Lbl_DisableBuzzer.Text = Langs.CFG_BUZZER_DISABLE;
            uiMain_Lbl_CoolSVInvisible.Text = Langs.CFG_COOL_SV_INVISIBLE;

            chkSleepModeEnabled.Title = Langs.SleepModeEnabled;
            ChkUseMonitoringOfFmsCirculationTemperature.Title = Langs.UseMonitoringOfFmsCirculationTemperature;
            chkEnabledFlashingUI.Title = Langs.EnabledFlashingUI;
            chkEnabledDiaplayOutOfRange.Title = Langs.Enabled_display_out_of_range;
            chkEnableDisplay_SMEMA.Title = Langs.EnableDisplay_SMEMA;
            chkEnableDisplay_TC.Title = Langs.EnableDisplay_TC;
            chkEnableDisplay_N2.Title = Langs.EnableDisplay_N2;
            chkUseRPMS.Title = Langs.ChkUseRPMS;
            chkHoMonitor.Title = Langs.EnableHoMonitor;

            chkUseTurningOffTowerLampInManualMode.Title = Langs.chkUseTurningOffTowerLampInManualMode;
            chkUseEcMonitorHeaters.Title = Langs.UseEcMonitor;

            LblLogIntervalPlc2.Text = Langs.LblLogInterval;
            LblLogIntervalDuctMonitor.Text = Langs.LblLogInterval;
            LblLogIntervalFlowrateMonitor.Text = Langs.LblLogInterval;
            LblLogIntervalRegulatorMonitor.Text = Langs.LblLogInterval;

            ChkEnabledPlc2.Text = Langs.ChkEnabledPlc2;
            ChkEnabledDuctMonitor.Text = Langs.ChkEnabledDuctMonitor;
            ChkEnabledFlowrateMonitor.Text = Langs.ChkEnabledFlowrateMonitor;
            ChkEnabledRegulatorMonitor.Text = Langs.ChkEnabledRegulatorMonitor;
        }
        #endregion
    }
}
