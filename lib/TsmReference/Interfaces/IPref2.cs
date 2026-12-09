using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public interface IPREF2
    {
        bool UseSLSeongseoHermes { get; }

        bool Opt_DisableAutoStopWhenPcbExists { get; }

        string JobDirPath { get; }

        //string[] JobNames { get; }
        //string[] JobNamesNoExt { get; }
        
        bool SleepModeEnabled { get; }

        bool EnabledFlashingUI { get; }

        bool EnabledDisplayOutOfRange { get; }

        bool EnableDisplay_SMEMA { get; }

        bool EnableDisplay_TC { get; }

        bool EnableDisplay_N2 { get; }

        bool UseRPMS { get; }

        bool RPMS_IsVisible { get; }

        bool RPMS_EnableCoolMotors { get; }

        bool RPMS_HideValues { get; }

        bool RPMS_UseBot { get; }

        /// <summary>
        /// Enable the % display of the heater outputs.
        /// </summary>
        bool HO_Enabled { get; }

        bool HO_IsVisible { get; }


        //bool FMSMotion_Enable { get; set; }

        //int FMSMotion_SensorNo { get; set; } = 2;

        /// <summary>
        /// FMS Circulating Motors
        /// </summary>
        bool[] FMSOverheat_EnableMotors { get; }

        /// <summary>
        /// FMS cooling motors
        /// </summary>
        bool[] FMSMotion_EnableMotors { get; }

        bool[] UseAutoCleaningMotors { get; }

        bool SamsungTowerLamp { get; }

        bool IsHaengSung { get; }
        bool IsPJE { get; }
        /// <summary>
        /// 삼성전자 온양 2라인 LSC의 FDC 사양 사용.
        /// LDO 폴더에 추가 저장.
        /// </summary>
        bool IsSSOY_FC_LSC_FDC2 { get; }
        bool IsKS2 { get; }
        bool IsWinpac { get; }
        bool IsMobase { get; }
        bool IsPungsan { get; }


        bool HaengsungEnabled { get; }

        string HaengSungLogDirPath { get; }

        int HaengsungLogInterval { get; }

        int ConveyorLength { get; }
        int DistanceSensorEntryZone_mm { get; }
        int DistanceSensorExitZone_mm { get; }

        bool OPT_UseYokokawaN2Controller { get; }


        int CvsTolerancePercent { get; }

        bool UseFmsTempMonitoring { get; }

        bool NewPcbDropSettingsUsed { get; }
        /// <summary>
        /// 엔코더의 [pulse/rotation] = 엔코더 1바퀴 당 펄스 수.
        /// </summary>
        decimal Encoder_PulsePerRotation { get; }        // 360 pulse/rot
        /// <summary>
        /// 엔코더의 [mm/rotation] = 엔코더 1바퀴 당 컨베이어 이동 거리.
        /// </summary>
        decimal Encoder_DistancePerRotation { get; }    // 36.38 mm/rot
        /// <summary>
        /// [pulse/rot] ÷ [mm/rot] = [pulse/mm] = 컨베이어 이동 거리 1mm 당 엔코더 펄스 수.
        /// </summary>
        decimal PulsePerDistance { get; }
        /// <summary>
        /// [mm] ÷ [bit] = [mm/bit]; 낙하에러 감지 위치는 500 bit 고정.
        /// </summary>
        decimal DistancePerBit { get; }
        /// <summary>
        /// [pulse/mm] * [mm/bit] = [pulse/bit]
        /// </summary>
        decimal PulsePerBit { get; }


        bool UseTurningOffTowerLampInManualMode { get; }

        bool ShowBigPcbIcon { get; }
        int BigPcbIconHeight { get; }
        int BigPcbIconWidth { get; }

        bool UseExitZone { get; }

        string ExitZoneName { get; }



        decimal[] ExitZoneSettingLimits { get; }

        bool IsSamsungWafer { get; }

        bool IsSamsungGwangJu { get; }

        bool UseAlarmLevels2 { get; }

        string GetJobFilePath(string jobNameNoExt);

        //System.Windows.Forms.FormWindowState WindowState { get; set; } = System.Windows.Forms.FormWindowState.Maximized;

        //System.Drawing.Size WindowSize { get; set; } = new System.Drawing.Size(1386, 855);

        //System.Drawing.Point WindowLocation { get; set; } = new System.Drawing.Point(0, 0);

        /// <summary>
        /// 1분에 1번씩 FDC 파일을 생성한다.
        /// </summary>
        bool IsSsOyFlipChipFdc2_Sct { get; }

        /// <summary>
        /// 1분에 1번씩 FDC 파일을 생성한다.
        /// </summary>
        bool IsSsOyFlipChipFdc2_Std { get; }

        bool IsLGEP { get; }

        bool IsAjinextek { get; }

        bool IsHanwhaPrecisionMachinery { get; }

        int LogRetentionDays { get; }

        bool DebugLogEnabled { get; }

        bool IsJLTech { get; }

        bool UseFamecsAutoCvwChange { get; }

        bool UseVerifyCvs { get; }

        bool UseEcMonitorHeaters { get; }

        int CountAllZone { get; }
        int CountHeatZone { get; }
        int CountCoolZone { get; }
        int CountEntryZone { get; }
        int CountExitZone { get; }
        int CountHeatTopZone { get; }

        int IndexCoolZone { get; }
        int IndexEntryZone { get; }
        int IndexExitZone { get; }

        /// <summary>
        /// 온도 안정화 지연시간
        /// </summary>
        int TemperatureStabilizationDelayCheckTimeMinutes { get; }

        int CountBlower { get; }
        int CountCvs { get; }
        int CountCvw { get; }
        int CountAcw { get; }

        bool IsSmemaIntervalSec { get; }

        decimal[] ActiveDurationsOfBwdBA { get; }

        bool isSamHyun { get; }
    }
}
