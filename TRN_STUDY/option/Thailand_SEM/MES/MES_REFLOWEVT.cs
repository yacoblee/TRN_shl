using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmTCP.Standard;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace SEMThailand
{
    public partial class MES
    {
        #region Reflow Events

        private void UnsubscribeReflowEvents()
        {
            reflow.RunModeChanged -= Reflow_EQ_ModeChanged;
            reflow.AlarmedChanged -= Reflow_EQ_AlarmedChanged;
            reflow.PcbExists -= Reflow_EQ_PCBExists;

            reflow.AlarmStateChanged -= Reflow_AL_StateChanged;
            //reflow.AL_EnabledChanged -= Reflow_AL_EnabledChanged;
            reflow.AlarmLevelSettingChanged -= Reflow_AL_LevelChanged;
            reflow.AlarmTitleSettingChanged -= Reflow_AL_TitleChanged;

            reflow.PcbBarcodeRead -= Reflow_PCB_BarcodeRead;
            reflow.PcbLoaded -= Reflow_PCB_Loaded;
            reflow.PcbUnloaded -= Reflow_PCB_Unloaded;

            reflow.JobFileSelected -= Reflow_RCP_Selected;
            reflow.JobFileCreated -= Reflow_RCP_Created;
            reflow.JobFileDeleted -= Reflow_RCP_Deleted;
            reflow.JobFileRevised -= Reflow_RCP_Revised;

            reflow.AccPowerChanged += Reflow_PV_AccPowerChanged;
            reflow.CurPowerChanged += Reflow_PV_CurPowerChanged;
            reflow.AccN2FluxChanged += Reflow_PV_AccN2FluxChanged;
            reflow.CurN2FluxChanged += Reflow_PV_CurN2FluxChanged;

            reflow.LoginStateChanged -= Reflow_PV_LoginChanged;

            reflow.BmsUnitChanged -= Reflow_SV_BMS_UnitChanged;
            reflow.CvsUnitChanged -= Reflow_SV_CVS_UnitChanged;
            reflow.AirUnitChanged -= Reflow_SV_AIR_UnitChanged;

            reflow.TmpSvChanged -= Reflow_SV_TMP_ValueChanged;
            reflow.BmsSvChanged -= Reflow_SV_BMS_ValueChanged;
            reflow.CvwSvChanged -= Reflow_SV_CVW_ValueChanged;
            reflow.CvsSvChanged -= Reflow_SV_CVS_ValueChanged;
            reflow.AirSvChanged -= Reflow_SV_PPM_ValueChanged;

            reflow.TmpPvChanged -= Reflow_PV_TMP_ValueChanged;
            reflow.BmsPvChanged -= Reflow_PV_BMS_ValueChanged;
            reflow.CvwPvChanged -= Reflow_PV_CVW_ValueChanged;
            reflow.CvsPvChanged -= Reflow_PV_CVS_ValueChanged;
            reflow.AirPvChanged -= Reflow_PV_PPM_ValueChanged;

            //reflow.SV_TMP_ErrUclChanged -= Reflow_SV_TMP_ErrUclChanged;
            //reflow.SV_TMP_ErrLclChanged -= Reflow_SV_TMP_ErrLclChanged;
            //reflow.SV_TMP_WrnUclChanged -= Reflow_SV_TMP_WrnUclChanged;
            //reflow.SV_TMP_WrnLclChanged -= Reflow_SV_TMP_WrnLclChanged;

            reflow.RppmPvChanged -= Reflow_RPPM_PV_PPM_ValueChanged;

            reflow.RtpmSensorChanged -= Reflow_RTPM_SensorChanged;

            reflow.RtpmSvRising1TimeValueChanged -= Reflow_RTPM_CH_1stSoak_TIM_ValueChanged;
            reflow.RtpmSvRising1PwiValueChanged -= Reflow_RTPM_CH_1stSoak_PWI_ValueChanged;
            reflow.RtpmSvRising1SlopeValueChanged -= Reflow_RTPM_CH_1stSoak_SLP_ValueChanged;

            reflow.RtpmSvPreHeatTimeValueChanged -= Reflow_RTPM_CH_PreHeat_TIM_ValueChanged;
            reflow.RtpmSvPreHeatPwiValueChanged -= Reflow_RTPM_CH_PreHeat_PWI_ValueChanged;
            reflow.RtpmSvPreHeatSlopeValueChanged -= Reflow_RTPM_CH_PreHeat_SLP_ValueChanged;

            reflow.RtpmSvRising2TimeValueChanged -= Reflow_RTPM_CH_2ndSoak_TIM_ValueChanged;
            reflow.RtpmSvRising2PwiValueChanged -= Reflow_RTPM_CH_2ndSoak_PWI_ValueChanged;
            reflow.RtpmSvRising2SlopeValueChanged -= Reflow_RTPM_CH_2ndSoak_SLP_ValueChanged;

            reflow.RtpmSvReflowTimeValueChanged -= Reflow_RTPM_CH_Reflow__TIM_ValueChanged;
            reflow.RtpmSvReflowPwiValueChanged -= Reflow_RTPM_CH_Reflow__PWI_ValueChanged;

            reflow.RtpmSvCoolingTimeValueChanged -= Reflow_RTPM_CH_Cooling_TIM_ValueChanged;
            reflow.RtpmSvCoolingPwiValueChanged -= Reflow_RTPM_CH_Cooling_PWI_ValueChanged;
            reflow.RtpmSvCoolingSlopeValueChanged -= Reflow_RTPM_CH_Cooling_SLP_ValueChanged;

            reflow.RtpmSvPeakTmpTempValueChanged -= Reflow_RTPM_CH_PeakTmp_TMP_ValueChanged;
            reflow.RtpmSvPeakTmpPwiValueChanged -= Reflow_RTPM_CH_PeakTmp_PWI_ValueChanged;


            reflow.RtpmPvPreheat_TimeValueChanged -= Reflow_RTPM_TC_1stSoak_TIM_ValueChanged;
            reflow.RtpmPvPreheat_PwiValueChanged -= Reflow_RTPM_TC_1stSoak_PWI_ValueChanged;
            reflow.RtpmPvPreheat_SlopeValueChanged -= Reflow_RTPM_TC_1stSoak_SLP_ValueChanged;

            reflow.RtpmPvSoaking_TimeValueChanged -= Reflow_RTPM_TC_PreHeat_TIM_ValueChanged;
            reflow.RtpmPvSoaking_PwiValueChanged -= Reflow_RTPM_TC_PreHeat_PWI_ValueChanged;
            reflow.RtpmPvSoaking_SlopeValueChanged -= Reflow_RTPM_TC_PreHeat_SLP_ValueChanged;

            reflow.RtpmPvRampUp_TimeValueChanged -= Reflow_RTPM_TC_2ndSoak_TIM_ValueChanged;
            reflow.RtpmPvRampUp_PwiValueChanged -= Reflow_RTPM_TC_2ndSoak_PWI_ValueChanged;
            reflow.RtpmPvRampUp_SlopeValueChanged -= Reflow_RTPM_TC_2ndSoak_SLP_ValueChanged;

            reflow.RtpmPvReflow_TimeValueChanged -= Reflow_RTPM_TC_Reflow__TIM_ValueChanged;
            reflow.RtpmPvReflow_PwiValueChanged -= Reflow_RTPM_TC_Reflow__PWI_ValueChanged;

            reflow.RtpmPvCooling_TimeValueChanged -= Reflow_RTPM_TC_Cooling_TIM_ValueChanged;
            reflow.RtpmPvCooling_PwiValueChanged -= Reflow_RTPM_TC_Cooling_PWI_ValueChanged;
            reflow.RtpmPvCooling_SlopeValueChanged -= Reflow_RTPM_TC_Cooling_SLP_ValueChanged;

            reflow.RtpmPvPeakTmp_TempValueChanged -= Reflow_RTPM_TC_PeakTmp_TMP_ValueChanged;
            reflow.RtpmPvPeakTmp_PwiValueChanged -= Reflow_RTPM_TC_PeakTmp_PWI_ValueChanged;
        }

        private void SubscribeReflowEvents()
        {
            reflow.RunModeChanged += Reflow_EQ_ModeChanged;
            reflow.AlarmedChanged += Reflow_EQ_AlarmedChanged;
            reflow.PcbExists += Reflow_EQ_PCBExists;

            reflow.AlarmStateChanged += Reflow_AL_StateChanged;
            //reflow.AL_EnabledChanged += Reflow_AL_EnabledChanged;
            reflow.AlarmLevelSettingChanged += Reflow_AL_LevelChanged;
            reflow.AlarmTitleSettingChanged += Reflow_AL_TitleChanged;

            reflow.PcbBarcodeRead += Reflow_PCB_BarcodeRead;
            reflow.PcbLoaded += Reflow_PCB_Loaded;
            reflow.PcbUnloaded += Reflow_PCB_Unloaded;

            reflow.JobFileSelected += Reflow_RCP_Selected;
            reflow.JobFileCreated += Reflow_RCP_Created;
            reflow.JobFileDeleted += Reflow_RCP_Deleted;
            reflow.JobFileRevised += Reflow_RCP_Revised;

            reflow.AccPowerChanged += Reflow_PV_AccPowerChanged;
            reflow.CurPowerChanged += Reflow_PV_CurPowerChanged;
            reflow.AccN2FluxChanged += Reflow_PV_AccN2FluxChanged;
            reflow.CurN2FluxChanged += Reflow_PV_CurN2FluxChanged;

            reflow.LoginStateChanged += Reflow_PV_LoginChanged;

            reflow.BmsUnitChanged += Reflow_SV_BMS_UnitChanged;
            reflow.CvsUnitChanged += Reflow_SV_CVS_UnitChanged;
            reflow.AirUnitChanged += Reflow_SV_AIR_UnitChanged;

            reflow.TmpSvChanged += Reflow_SV_TMP_ValueChanged;
            reflow.BmsSvChanged += Reflow_SV_BMS_ValueChanged;
            reflow.CvwSvChanged += Reflow_SV_CVW_ValueChanged;
            reflow.CvsSvChanged += Reflow_SV_CVS_ValueChanged;
            reflow.AirSvChanged += Reflow_SV_PPM_ValueChanged;

            reflow.TmpPvChanged += Reflow_PV_TMP_ValueChanged;
            reflow.BmsPvChanged += Reflow_PV_BMS_ValueChanged;
            reflow.CvwPvChanged += Reflow_PV_CVW_ValueChanged;
            reflow.CvsPvChanged += Reflow_PV_CVS_ValueChanged;
            reflow.AirPvChanged += Reflow_PV_PPM_ValueChanged;

            //reflow.SV_TMP_ErrUclChanged += Reflow_SV_TMP_ErrUclChanged;
            //reflow.SV_TMP_ErrLclChanged += Reflow_SV_TMP_ErrLclChanged;
            //reflow.SV_TMP_WrnUclChanged += Reflow_SV_TMP_WrnUclChanged;
            //reflow.SV_TMP_WrnLclChanged += Reflow_SV_TMP_WrnLclChanged;

            reflow.RppmPvChanged += Reflow_RPPM_PV_PPM_ValueChanged;

            reflow.RtpmSensorChanged += Reflow_RTPM_SensorChanged;

            reflow.RtpmSvRising1TimeValueChanged += Reflow_RTPM_CH_1stSoak_TIM_ValueChanged;
            reflow.RtpmSvRising1PwiValueChanged += Reflow_RTPM_CH_1stSoak_PWI_ValueChanged;
            reflow.RtpmSvRising1SlopeValueChanged += Reflow_RTPM_CH_1stSoak_SLP_ValueChanged;

            reflow.RtpmSvPreHeatTimeValueChanged += Reflow_RTPM_CH_PreHeat_TIM_ValueChanged;
            reflow.RtpmSvPreHeatPwiValueChanged += Reflow_RTPM_CH_PreHeat_PWI_ValueChanged;
            reflow.RtpmSvPreHeatSlopeValueChanged += Reflow_RTPM_CH_PreHeat_SLP_ValueChanged;

            reflow.RtpmSvRising2TimeValueChanged += Reflow_RTPM_CH_2ndSoak_TIM_ValueChanged;
            reflow.RtpmSvRising2PwiValueChanged += Reflow_RTPM_CH_2ndSoak_PWI_ValueChanged;
            reflow.RtpmSvRising2SlopeValueChanged += Reflow_RTPM_CH_2ndSoak_SLP_ValueChanged;

            reflow.RtpmSvReflowTimeValueChanged += Reflow_RTPM_CH_Reflow__TIM_ValueChanged;
            reflow.RtpmSvReflowPwiValueChanged += Reflow_RTPM_CH_Reflow__PWI_ValueChanged;

            reflow.RtpmSvCoolingTimeValueChanged += Reflow_RTPM_CH_Cooling_TIM_ValueChanged;
            reflow.RtpmSvCoolingPwiValueChanged += Reflow_RTPM_CH_Cooling_PWI_ValueChanged;
            reflow.RtpmSvCoolingSlopeValueChanged += Reflow_RTPM_CH_Cooling_SLP_ValueChanged;

            reflow.RtpmSvPeakTmpTempValueChanged += Reflow_RTPM_CH_PeakTmp_TMP_ValueChanged;
            reflow.RtpmSvPeakTmpPwiValueChanged += Reflow_RTPM_CH_PeakTmp_PWI_ValueChanged;


            reflow.RtpmPvPreheat_TimeValueChanged += Reflow_RTPM_TC_1stSoak_TIM_ValueChanged;
            reflow.RtpmPvPreheat_PwiValueChanged += Reflow_RTPM_TC_1stSoak_PWI_ValueChanged;
            reflow.RtpmPvPreheat_SlopeValueChanged += Reflow_RTPM_TC_1stSoak_SLP_ValueChanged;

            reflow.RtpmPvSoaking_TimeValueChanged += Reflow_RTPM_TC_PreHeat_TIM_ValueChanged;
            reflow.RtpmPvSoaking_PwiValueChanged += Reflow_RTPM_TC_PreHeat_PWI_ValueChanged;
            reflow.RtpmPvSoaking_SlopeValueChanged += Reflow_RTPM_TC_PreHeat_SLP_ValueChanged;

            reflow.RtpmPvRampUp_TimeValueChanged += Reflow_RTPM_TC_2ndSoak_TIM_ValueChanged;
            reflow.RtpmPvRampUp_PwiValueChanged += Reflow_RTPM_TC_2ndSoak_PWI_ValueChanged;
            reflow.RtpmPvRampUp_SlopeValueChanged += Reflow_RTPM_TC_2ndSoak_SLP_ValueChanged;

            reflow.RtpmPvReflow_TimeValueChanged += Reflow_RTPM_TC_Reflow__TIM_ValueChanged;
            reflow.RtpmPvReflow_PwiValueChanged += Reflow_RTPM_TC_Reflow__PWI_ValueChanged;

            reflow.RtpmPvCooling_TimeValueChanged += Reflow_RTPM_TC_Cooling_TIM_ValueChanged;
            reflow.RtpmPvCooling_PwiValueChanged += Reflow_RTPM_TC_Cooling_PWI_ValueChanged;
            reflow.RtpmPvCooling_SlopeValueChanged += Reflow_RTPM_TC_Cooling_SLP_ValueChanged;

            reflow.RtpmPvPeakTmp_TempValueChanged += Reflow_RTPM_TC_PeakTmp_TMP_ValueChanged;
            reflow.RtpmPvPeakTmp_PwiValueChanged += Reflow_RTPM_TC_PeakTmp_PWI_ValueChanged;
        }

        private async void Reflow_PV_CurN2FluxChanged( object s, float pre, float pv )
        {
            await Task.Run( () =>
            {
                var key = $"InstaFlow";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_PV_AccN2FluxChanged( object s, float pre, float pv )
        {
            await Task.Run( () =>
            {
                var key = $"TotalFlow";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }

        private async void Reflow_PV_AccPowerChanged( object s, float pre, float pv )
        {
            await Task.Run( () =>
            {
                var key = $"TotalEnergy";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_PV_CurPowerChanged( object s, float pre, float pv )
        {
            await Task.Run( () =>
            {
                var key = $"InstaEnergy";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }



        private async void Reflow_SV_AIR_UnitChanged( object s, string unit )
        {
            await Task.Run( () =>
            {
                var key = "PPM_SV";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].UNIT = unit;
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.UNIT} " );
                }
                key = "PPM_PV";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].UNIT = unit;
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.UNIT} " );
                }
            } );
        }

        private async void Reflow_SV_BMS_UnitChanged( object s, string unit )
        {
            await Task.Run( () =>
            {
                var key = "";
                for( int i = 0; i < 5; i++ )
                {
                    key = $"BMS_PV{i}";
                    if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                    {
                        SVIDS.Get().SVIDs[key].UNIT = unit;
                        var svid = SVIDS.Get().SVIDs[key];
                        //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.UNIT} " );
                    }

                    key = $"BMS_SV{i}";
                    if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                    {
                        SVIDS.Get().SVIDs[key].UNIT = unit;
                        var svid = SVIDS.Get().SVIDs[key];
                        //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.UNIT} " );
                    }
                }
            } );
        }

        private async void Reflow_SV_CVS_UnitChanged( object s, string unit )
        {
            await Task.Run( () =>
            {
                var key = "";
                for( int i = 0; i < 2; i++ )
                {
                    key = $"CVS_SV{i}";
                    if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                    {
                        SVIDS.Get().SVIDs[key].UNIT = unit;
                        var svid = SVIDS.Get().SVIDs[key];
                        //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.UNIT} " );
                    }
                    key = $"CVS_PV{i}";
                    if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                    {
                        SVIDS.Get().SVIDs[key].UNIT = unit;
                        var svid = SVIDS.Get().SVIDs[key];
                        //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.UNIT} " );
                    }
                }
            } );
        }

        private async void Reflow_EQ_PCBExists( object s, bool exists )
        {
            await Task.Run( () =>
            {
                if( PV.Get().IsPcbExists != exists )
                {
                    PV.Get().IsPcbExists = exists;
                    SetEQUIPMENTSTATE( PV.Get().GetEQST() );
                    //SemtMesLogger.Info1( "Event", $"PCB Exists = {exists}" );
                }
            } );
        }

        private async void Reflow_EQ_AlarmedChanged( object s, bool alarmed )
        {
            await Task.Run( () =>
            {
                //if( PV.Get().IsAlarmed != alarmed )
                //{
                //    PV.Get().IsAlarmed = alarmed;
                //    SetEQUIPMENTSTATE( PV.Get().GetEQST() );
                //    Logger.Info( "Event", $"Alarmed = {alarmed}" );
                //}
            } );
        }

        private async void Reflow_EQ_ModeChanged( object s, REFLOW_MODE mode )
        {
            await Task.Run( () =>
            {
                if( PV.Get().ReflowMode != mode )
                {
                    PV.Get().ReflowMode = mode;
                    SetEQUIPMENTSTATE( PV.Get().GetEQST() );

                    //SemtMesLogger.Info1( "Event", $"Reflow Mode = {mode}" );
                }
            } );
        }

        private async void Reflow_RCP_Selected( object s, string filePath )
        {
            await Task.Run( () =>
            {
                PV.Get().PRERECIPEID = PV.Get().PRERECIPEID;
                PV.Get().RECIPEID = System.IO.Path.GetFileNameWithoutExtension(filePath);
                PV.Set();

                //SemtMesLogger.Info1( "Event", $"Recipe Selected. RECIPEID = {recipeid}" );

                SendREPORT_SELECTED_RECIPE();
            } );
        }

        private async void Reflow_RCP_Created( object s, string filePath )
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", $"Recipe created. RECIPEID = {recipeid}" );
                SendREPORT_CREATED_RECIPE( System.IO.Path.GetFileNameWithoutExtension(filePath) );
            } );
        }

        private async void Reflow_RCP_Deleted( object s, string filePath )
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", $"Recipe deleted. RECIPEID = {recipeid}" );
                SendREPORT_DELETED_RECIPE( System.IO.Path.GetFileNameWithoutExtension(filePath) );
            } );
        }

        private async void Reflow_RCP_Revised( object s, string filePath )
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", $"Recipe revised. RECIPEID = {recipeid}" );
                SendREPORT_MODIFIED_RECIPE( System.IO.Path.GetFileNameWithoutExtension(filePath) );
            } );
        }

        private async void Reflow_PCB_BarcodeRead( object s, int laneidx, string barcode )
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", $"Barcode Read. PCBID = {barcode}" );
                SetPCBID( barcode );
                SendREAD_PCB( barcode );
            } );
        }

        private async void Reflow_PCB_Loaded( object s, PCBInfo pcb)
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", "PCB loaded." );
                //SetEQUIPMENTSTATE( PV.Get().GetEQST() );
            } );
        }

        private async void Reflow_PCB_Unloaded( object s, PCBInfo pcb)
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", "PCB unloaded." );
                SendEnd_PCB( pcb.Barcode );
                //SetEQUIPMENTSTATE( PV.Get().GetEQST() );

                if( 0 < PV.Get().PRODUCTIDs.Count ) PV.Get().PRODUCTIDs.Dequeue();
                if( 0 < PV.Get().LOTNAMEs.Count ) PV.Get().LOTNAMEs.Dequeue();

                //if( PV.Get().PCBINFOS.Count > 0 )
                //{
                //    var pcbinfo = PV.Get().PCBINFOS.Dequeue();
                //    PV.Set();
                //}
            } );
        }

        private async void Reflow_PV_LoginChanged( object s, bool isLogin, string userid, LOGIN_LV usertype )
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", "Login Changed." );
                SetUSERID( userid );
            } );
        }

        private async void Reflow_AL_StateChanged( object s, int alid, bool alst, string altx )
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", $"Alarm State Changed. ID = {alid}, Alarmed = {alst}, Title = {altx}" );
                var alarmcode = alst ? "1" : "0";
                var alarmid = $"{9000 + alid}";
                var alarmmessage = altx;

                ALIDS.Get().ALIDs[alarmid].IsAlarmed = alst;

                SendREPORT_ALARM_DATA( alarmid, alarmcode, alarmmessage );

                var isAlarmed = ALIDS.Get().ALIDs.Any( x => ( x.Value.GRADE == "A" || x.Value.GRADE == "B" ) && x.Value.IsAlarmed );
                if( PV.Get().IsAlarmed != isAlarmed )
                {
                    PV.Get().IsAlarmed = isAlarmed;
                    SetEQUIPMENTSTATE( PV.Get().GetEQST() );
                    //SemtMesLogger.Info1( "Event", $"Alarmed = {isAlarmed}" );
                }
            } );
        }

        private async void Reflow_AL_LevelChanged( object s, int i, ALARM_LEVEL level )
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", $"Alarm Level Changed. ID = {i}, LEVEL = {level}" );
                var key = $"{9000 + i}";
                if( i == 3 || i == 10 || i == 13 || i == 14 || i == 15 || i == 17 || i == 19 || i == 20 || i == 22 || i == 23 || i == 30 || i == 31 )
                    return;
                if( i <= 34 && i <= 50 )
                    return;
                if( ALIDS.Get().ALIDs.ContainsKey( key ) == true )
                {
                    ALIDS.Get().ALIDs[key].GRADE =
                      level == ALARM_LEVEL.LV1 ? "C" :
                      level == ALARM_LEVEL.LV2 ? "C" :
                      level == ALARM_LEVEL.LV3 ? "B" :
                      level == ALARM_LEVEL.LV4 ? "A" :
                      "";
                    ALIDS.Set();
                }
            } );
        }

        private async void Reflow_AL_TitleChanged( object s, int i, string title )
        {
            await Task.Run( () =>
            {
                //SemtMesLogger.Info1( "Event", $"Alarm Title Changed. ID = {i}, Title = {title}" );

                var key = $"{9000 + i}";

                if( ALIDS.Get().ALIDs.ContainsKey( key ) )
                {
                    ALIDS.Get().ALIDs[key].MESSAGE = title;
                    ALIDS.Set();
                }
                else
                {
                    ALIDS.Get().ALIDs.Add( key, new ALID( key, "", title ) );
                    ALIDS.Set();
                }
            } );
        }

        //private async void Reflow_AL_EnabledChanged( object s, int i, bool enabled )
        //{
        //    await Task.Run( () => { } );
        //}

        #region MMI PARAMETERS

        private async void Reflow_SV_TMP_ValueChanged( object s, int i, float pre, float sv )
        {
            await Task.Run( () =>
            {
                var key = $"TMP_SV{i}";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = sv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_SV_BMS_ValueChanged( object s, int i, float pre, float sv )
        {
            await Task.Run( () =>
            {
                var key = $"BMS_SV{i}";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = sv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_SV_CVS_ValueChanged( object s, int i, float pre, float sv )
        {
            await Task.Run( () =>
            {
                var key = $"CVS_SV{i}";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = sv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_SV_CVW_ValueChanged( object s, int i, decimal pre, decimal sv )
        {
            await Task.Run( () =>
            {
                var key = $"CVW_SV{i}";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = sv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_SV_PPM_ValueChanged( object s, float pre, float sv )
        {
            await Task.Run( () =>
            {
                var key = "PPM_SV";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = sv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }

        private async void Reflow_PV_TMP_ValueChanged( object s, int i, float pre, float pv )
        {
            await Task.Run( () =>
            {
                var key = $"TMP_PV{i}";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_PV_BMS_ValueChanged( object s, int i, float pre, float pv )
        {
            await Task.Run( () =>
            {
                var key = $"BMS_PV{i}";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_PV_CVS_ValueChanged( object s, int i, float pre, float pv )
        {
            await Task.Run( () =>
            {
                var key = $"CVS_PV{i}";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_PV_CVW_ValueChanged( object s, int i, decimal pre, decimal pv )
        {
            await Task.Run( () =>
            {
                var key = $"CVW_PV{i}";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }
        private async void Reflow_PV_PPM_ValueChanged( object s, float pre, float pv )
        {
            await Task.Run( () =>
            {
                var key = "PPM_PV";
                if( SVIDS.Get().SVIDs.ContainsKey( key ) )
                {
                    SVIDS.Get().SVIDs[key].VALUE = pv.ToString();
                    var svid = SVIDS.Get().SVIDs[key];
                    //SemtMesLogger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
                }
            } );
        }

        //private async void Reflow_SV_TMP_ErrLclChanged( object s, int i, float lcl )
        //{
        //    await Task.Run( () =>
        //    {
        //        var key = $"TMP_ERR_LCL{i}";
        //        if( SVIDS.Get().SVIDs.ContainsKey( key ) )
        //        {
        //            SVIDS.Get().SVIDs[key].VALUE = lcl.ToString();
        //            var svid = SVIDS.Get().SVIDs[key];
        //            Logger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
        //        }
        //    } );
        //}
        //private async void Reflow_SV_TMP_ErrUclChanged( object s, int i, float ucl )
        //{
        //    await Task.Run( () =>
        //    {
        //        var key = $"TMP_ERR_LCL{i}";
        //        if( SVIDS.Get().SVIDs.ContainsKey( key ) )
        //        {
        //            SVIDS.Get().SVIDs[key].VALUE = ucl.ToString();
        //            var svid = SVIDS.Get().SVIDs[key];
        //            Logger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
        //        }
        //    } );
        //}
        //private async void Reflow_SV_TMP_WrnLclChanged( object s, int i, float lcl )
        //{
        //    await Task.Run( () =>
        //    {
        //        var key = $"TMP_WRN_LCL{i}";
        //        if( SVIDS.Get().SVIDs.ContainsKey( key ) )
        //        {
        //            SVIDS.Get().SVIDs[key].VALUE = lcl.ToString();
        //            var svid = SVIDS.Get().SVIDs[key];
        //            Logger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
        //        }
        //    } );
        //}
        //private async void Reflow_SV_TMP_WrnUclChanged( object s, int i, float ucl )
        //{
        //    await Task.Run( () =>
        //    {
        //        var key = $"TMP_WRN_UCL{i}";
        //        if( SVIDS.Get().SVIDs.ContainsKey( key ) )
        //        {
        //            SVIDS.Get().SVIDs[key].VALUE = ucl.ToString();
        //            var svid = SVIDS.Get().SVIDs[key];
        //            Logger.Info( $"[SET] {svid.NAME} = {svid.VALUE} " );
        //        }
        //    } );
        //}

        #endregion // PARAMETERS

        #region RTPM PARAMETERS

        private async void Reflow_RTPM_SensorChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_SENSOR{i}" ) )
                    SVIDS.Get().SVIDs[$"RTPM_SENSOR{i}"].VALUE = value.ToString();
            } );
        }

        #region RTPM CH

        private async void Reflow_RTPM_CH_1stSoak_TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_1STSOAK_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_1STSOAK_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_1stSoak_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_1STSOAK_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_1STSOAK_PWI"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_1stSoak_SLP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_1STSOAK_SLP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_1STSOAK_SLP"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_CH_PreHeat_TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_PREHEAT_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_PREHEAT_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_PreHeat_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_PREHEAT_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_PREHEAT_PWI"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_PreHeat_SLP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_PREHEAT_SLP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_PREHEAT_SLP"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_CH_2ndSoak_TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_2NDSOAK_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_2NDSOAK_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_2ndSoak_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_2NDSOAK_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_2NDSOAK_PWI"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_2ndSoak_SLP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_2NDSOAK_SLP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_2NDSOAK_SLP"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_CH_Reflow__TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_REFLOW_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_REFLOW_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_Reflow__PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_REFLOW_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_REFLOW_PWI"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_CH_Cooling_TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_COOLING_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_COOLING_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_Cooling_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_COOLING_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_COOLING_PWI"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_Cooling_SLP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_COOLING_SLP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_COOLING_SLP"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_CH_PeakTmp_TMP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_PEAKTMP_TMP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_PEAKTMP_TMP"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_CH_PeakTmp_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_CH{i}_PEAKTMP_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_CH{i}_PEAKTMP_PWI"].VALUE = value.ToString();
            } );
        }

        #endregion

        #region RTPM TC

        private async void Reflow_RTPM_TC_1stSoak_TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_1STSOAK_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_1STSOAK_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_1stSoak_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_1STSOAK_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_1STSOAK_PWI"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_1stSoak_SLP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_1STSOAK_SLP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_1STSOAK_SLP"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_TC_PreHeat_TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_PREHEAT_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_PREHEAT_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_PreHeat_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_PREHEAT_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_PREHEAT_PWI"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_PreHeat_SLP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_PREHEAT_SLP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_PREHEAT_SLP"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_TC_2ndSoak_TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_2NDSOAK_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_2NDSOAK_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_2ndSoak_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_2NDSOAK_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_2NDSOAK_PWI"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_2ndSoak_SLP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_2NDSOAK_SLP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_2NDSOAK_SLP"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_TC_Reflow__TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_REFLOW_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_REFLOW_TIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_Reflow__PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_REFLOW_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_REFLOW_PWI"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_TC_Cooling_TIM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_COOLING_TIM" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_COOLINGTIM"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_Cooling_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_COOLING_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_COOLING_PWI"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_Cooling_SLP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_COOLING_SLP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_COOLING_SLP"].VALUE = value.ToString();
            } );
        }

        private async void Reflow_RTPM_TC_PeakTmp_TMP_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_PEAKTMP_TMP" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_PEAKTMP_TMP"].VALUE = value.ToString();
            } );
        }
        private async void Reflow_RTPM_TC_PeakTmp_PWI_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RTPM_TC{i}_PEAKTMP_PWI" ) )
                    SVIDS.Get().SVIDs[$"RTPM_TC{i}_PEAKTMP_PWI"].VALUE = value.ToString();
            } );
        }

        #endregion

        #endregion // RTPM PARAMETERS

        #region RPPM PARAMETERS

        private async void Reflow_RPPM_PV_PPM_ValueChanged( object s, int i, float value )
        {
            await Task.Run( () =>
            {
                if( SVIDS.Get().SVIDs.ContainsKey( $"RPPM_SENSOR{i}" ) )
                    SVIDS.Get().SVIDs[$"RPPM_SENSOR{i}"].VALUE = value.ToString();
            } );
        }

        #endregion // RPPM PARAMETERS

        #endregion // Reflow Events
    }
}
