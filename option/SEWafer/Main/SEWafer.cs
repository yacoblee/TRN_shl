using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;

using TsmReference;
using SEWafer.Languages;
using System.Runtime.Remoting.Messaging;

namespace SEWafer
{
    /// <summary>
    /// 삼성전자 천안 웨이퍼 생산 모델.
    /// TRN3A124S
    /// 로더와 소켓 통신.
    /// * 1분 마다 FDC 파일을 저장한다.
    /// FDC 파일이 90일 넘으면 삭제한다.
    /// </summary>
    public partial class SEWafer
    {
        #region Events
        public event TEvent<string> ChangeRecipe;

        protected virtual void OnChangeRecipe(string recipeName)
        {
            ChangeRecipe?.BeginInvoke(this, recipeName, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<string>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        #endregion

        #region Variables
        //private NLogger5 _logger;

        private IRF _reflowEvents;

        private Protocol _protocol;

        private ToolStripMenuItem menuShowSettings;
        private ToolStripLabel tslComState;

        private System.Timers.Timer _fdcWriteTimer;
        private FdcData _fdcData;
        private string[] _recipeList;
        private bool _isStandby;

        private int _heatZoneCount;
        private int _entryZoneCount;
        private int _coolZoneCount;
        private int _exitZoneCount;

        private int _entryZoneIndex => _heatZoneCount;
        private int _coolZoneIndex => _entryZoneIndex + _entryZoneCount;
        private int _exitZoneIndex => _coolZoneIndex + _coolZoneCount;

        private Form _parent;
        private IPV _pv;
        private IRppmData _rppm;
        private IRtpmData _rtpm;

        private FileRemover _fileRemover1;
        private FileRemover _fileRemover2;

        private bool _connectedWithLoader;
        #endregion

        public SEWafer(object parent, IPV pv, IRppmData rppm, IRtpmData rtpm)
        {
            _parent = parent as Form;
            _pv = pv;
            _rppm = rppm;
            _rtpm = rtpm;

            //_logger = new NLogger5("SEWafer_Main");
            Debugs.Get.SEWafer.Info();

            _fdcData = new FdcData();

            _reflowEvents = parent as IRF;
            SubscribeReflowEvents();

            _protocol = new Protocol();
            _protocol.Connected += Protocol_Connected;
            _protocol.Received += Protocol_Received;
            _protocol.Sent += Protocol_Sent;
            _protocol.ChangeRecipe += Protocol_ChangeRecipe;
            _protocol.RequestFdcData += Protocol_RequestFdcData;
            _protocol.RequestRecipeList += Protocol_RequestRecipeList;

            menuShowSettings = new ToolStripMenuItem(Langs.LoaderComSettings);
            menuShowSettings.Click += ShowSettingsMenu_Click;

            tslComState = new ToolStripLabel()
            {
                Text = Langs.disconnected,
                Font = new System.Drawing.Font("맑은 고딕", 20, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                ForeColor = System.Drawing.Color.WhiteSmoke,
                BackColor = System.Drawing.Color.SteelBlue,
                Alignment = ToolStripItemAlignment.Left,
            };

            _fileRemover1 = new FileRemover()
            {
                CheckCycleTime = 10 * 60000, // 10 minutes.
                FileRetentionPeriod = TimeSpan.FromDays(90), // 90 days
                RemovedDirectoryPath = Settings.Get.FdcFileSaveDir,
            };
            _fileRemover1.Start();
            _fileRemover2 = new FileRemover()
            {
                CheckCycleTime = 10 * 60000, // 10 minutes.
                FileRetentionPeriod = TimeSpan.FromDays(90), // 90 days
                RemovedDirectoryPath = @"C:\LDO",
            };
            _fileRemover2.Start();
        }

        public void InitializeParameters(JOB job, string[] recipeList, bool standby)
        {
            _heatZoneCount = _pv.HeatZoneCount * 2;
            _entryZoneCount = _pv.EntrZoneCount;
            _coolZoneCount = _pv.CoolZoneCount;
            _exitZoneCount = _pv.ExitZoneCount;

            _recipeList = recipeList;

            _isStandby = standby;

            //ReflowEvents_JobChanged(null, job);

            InitializeFdcData();

            _protocol.Start();

            if (_isStandby)
            {
                _protocol?.SendStandby();
            }
        }

        public void SendStandby()
        {
            _isStandby = true;
            _protocol?.SendStandby();
        }

        public void StartFdcWriteTimer()
        {
            if (_fdcWriteTimer == null)
            {
                _fdcWriteTimer = new System.Timers.Timer(60000);
                _fdcWriteTimer.Elapsed += FdcWriteTimer_Elapsed;
            }

            _fdcWriteTimer?.Start();
        }

        private void FdcWriteTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            var time = DateTime.Now;
            var day = time.ToString("ddd", System.Globalization.CultureInfo.CreateSpecificCulture("en-US"));
            var month = time.ToString("MMM", System.Globalization.CultureInfo.CreateSpecificCulture("en-US"));

            _fdcData.DATE_AND_TIME = $"{day} {month} {time:dd yyyy HH:mm:ss}"; //Fri Sep 15 2020 13:55:49
            WriteFdcFile(time, Settings.Get.FdcFileSaveDir, _fdcData);
        }

        public void Dispose()
        {
            Debugs.Get.SEWafer?.Info();
            if (_fileRemover1 != null)
            {
                _fileRemover1.Dispose();
                _fileRemover1 = null;
            }
            if (_fileRemover2 != null)
            {
                _fileRemover2.Dispose();
                _fileRemover2 = null;
            }

            if (_fdcWriteTimer != null)
            {
                _fdcWriteTimer.Stop();
                _fdcWriteTimer.Elapsed -= FdcWriteTimer_Elapsed;
                _fdcWriteTimer.Dispose();
                _fdcWriteTimer = null;
            }

            if (_protocol != null)
            {
                _protocol.Dispose();
                _protocol = null;
            }

            UnsubscribeReflowEvents();
        }

        public ToolStripMenuItem GetMenu()
        {
            return menuShowSettings;
        }

        public ToolStripLabel GetDspComState()
        {
            return tslComState;
        }

        private void ShowSettingsMenu_Click(object sender, EventArgs e)
        {
            Debugs.Get.SEWafer?.Info();
            var dlg = new UI.SettingsForm();
            dlg.Show();
        }

        public void SendReplyRecipe(bool ok)
        {
            _protocol?.ReplyRecipe(ok);
        }

        // Protocol EventHandlers

        private void Protocol_RequestRecipeList(object s, params object[] e)
        {
            _recipeList = _reflowEvents.Pv.JobNames;
            _protocol?.ReplyRecipeList(_recipeList);
        }

        private void Protocol_RequestFdcData(object s, params object[] e)
        {
            if (e?.Length > 0)
            {
                if (e[0] is DateTime time)
                {
                    var day = time.ToString("ddd", System.Globalization.CultureInfo.CreateSpecificCulture("en-US"));
                    var month = time.ToString("MMM", System.Globalization.CultureInfo.CreateSpecificCulture("en-US"));

                    _fdcData.DATE_AND_TIME = $"{day} {month} {time:dd yyyy HH:mm:ss}"; // Fri Sep 15 2020 13:55:49
                    _protocol?.ReplyFdcReq(_fdcData);

                    WriteFdcFile(time, Settings.Get.FdcFileSaveDir, _fdcData);
                }
            }
        }

        private void Protocol_ChangeRecipe(object s, string recipeName)
        {
            OnChangeRecipe(recipeName);
        }

        private void Protocol_Sent(object s, string msg)
        {
            Debugs.Get.SEWafer?.Info($"[S] {msg}");
        }

        private void Protocol_Received(object s, string msg)
        {
            Debugs.Get.SEWafer?.Info($"[R] {msg}");
        }

        private void Protocol_Connected(object s, bool connected)
        {
            if (_parent?.InvokeRequired == true)
            {
                _parent?.Invoke(new TEvent<bool>(Protocol_Connected), s, connected);
            }
            else
            {
                if (tslComState == null)
                    return;


                if (_connectedWithLoader != connected)
                {
                    _connectedWithLoader = connected;
                    if (connected)
                    {
                        tslComState.Text = Langs.connected;
                        tslComState.ForeColor = System.Drawing.Color.WhiteSmoke;
                        tslComState.BackColor = System.Drawing.Color.SteelBlue;
                    }
                    else
                    {
                        tslComState.Text = Langs.disconnected;
                        tslComState.ForeColor = System.Drawing.Color.DarkGray;
                        tslComState.BackColor = System.Drawing.Color.LightCoral;
                    }

                    Debugs.Get.SEWafer?.Info($"Connected = {connected}");
                }
            }
        }

        // Reflow EventHandlers

        private void UnsubscribeReflowEvents()
        {
            _reflowEvents.GlobalLanguageChanged -= ReflowEvents_GlobalLanguageChanged;
            _reflowEvents.JobListChanged -= ReflowEvents_JobListChanged;
            _reflowEvents.JobFileSelected -= _reflowEvents_JobFileSelected;
            _reflowEvents.StandbyChanged -= ReflowEvents_EQ_StandbyChanged;

            _reflowEvents.CvsUnitChanged -= ReflowEvents_SV_CVS_UnitChanged;
            _reflowEvents.CvsSvChanged -= _reflowEvents_SV_CVS_ValueChanged;
            _reflowEvents.CvsLclChanged -= ReflowEvents_SvCvsLowerLimitChanged;
            _reflowEvents.CvsUclChanged -= ReflowEvents_SvCvsUpperLimitChanged;

            _reflowEvents.CvwLclChanged -= ReflowEvents_SvCvwLowerLimitChanged;
            _reflowEvents.CvwUclChanged -= ReflowEvents_SvCvwUpperLimitChanged;

            _reflowEvents.AirUnitChanged -= ReflowEvents_SV_AIR_UnitChanged;
            _reflowEvents.BmsUnitChanged -= ReflowEvents_SV_BMS_UnitChanged;
            _reflowEvents.AirLclChanged -= ReflowEvents_SvPpmLowerLimitChanged;
            _reflowEvents.AirUclChanged -= ReflowEvents_SvPpmUpperLimitChanged;

            _reflowEvents.TmpSvChanged -= _reflowEvents_SV_TMP_ValueChanged;
            _reflowEvents.BmsSvChanged -= _reflowEvents_SV_BMS_ValueChanged;
            _reflowEvents.AirSvChanged -= _reflowEvents_SV_PPM_ValueChanged;

            _reflowEvents.BmsLclChanged -= ReflowEvents_SvBmsLowerLimitChanged;
            _reflowEvents.BmsUclChanged -= ReflowEvents_SvBmsUpperLimitChanged;

            _reflowEvents.SV_HeatZoneCountChanged -= ReflowEvents_SV_HeatZoneNo_Changed;
            _reflowEvents.SV_EntrZoneCountChanged -= ReflowEvents_SV_EntrZoneNo_Changed;
            _reflowEvents.SV_CoolZoneCountChanged -= ReflowEvents_SV_CoolZoneNo_Changed;
            _reflowEvents.SV_ExitZoneCountChanged -= ReflowEvents_SV_ExitZoneCountChanged;

            _reflowEvents.TmpPvChanged -= ReflowEvents_PV_TMP_ValueChanged;
            _reflowEvents.CvsPvChanged -= ReflowEvents_PV_CVS_ValueChanged;
            _reflowEvents.AirPvChanged -= ReflowEvents_PV_PPM_ValueChanged;
            _reflowEvents.BmsPvChanged -= ReflowEvents_PV_BMS_ValueChanged;

            _reflowEvents.RppmPvChanged -= ReflowEvents_RPPM_PV_PPM_ValueChanged;

            _reflowEvents.RtpmSensorChanged -= ReflowEvents_RTPM_SensorChanged;

            _reflowEvents.RtpmRcp1stSoakSlopeValueChanged -= ReflowEvents_RTPM_SV_1stSoak_SLP_ValueChanged;
            _reflowEvents.RtpmRcpPreHeatTimeValueChanged -= ReflowEvents_RTPM_SV_PreHeat_TIM_ValueChanged;
            _reflowEvents.RtpmRcp2ndSoakSlopeValueChanged -= ReflowEvents_RTPM_SV_2ndSoak_SLP_ValueChanged;
            _reflowEvents.RtpmRcpReflowTimeValueChanged -= ReflowEvents_RTPM_SV_Reflow__TIM_ValueChanged;
            _reflowEvents.RtpmRcpPeakTmpTempValueChanged -= ReflowEvents_RTPM_SV_PeakTmp_TMP_ValueChanged;
            _reflowEvents.RtpmRcpCoolingSlopeValueChanged -= ReflowEvents_RTPM_SV_Cooling_SLP_ValueChanged;

            _reflowEvents.RtpmPvPreheat_SlopeValueChanged -= ReflowEvents_RtpmPv1stSoakSlopeValueChanged;
            _reflowEvents.RtpmPvSoaking_TimeValueChanged -= ReflowEvents_RtpmPvPreHeatTimeValueChanged;
            _reflowEvents.RtpmPvRampUp_SlopeValueChanged -= ReflowEvents_RtpmPv2ndSoakSlopeValueChanged;
            _reflowEvents.RtpmPvReflow_TimeValueChanged -= ReflowEvents_RtpmPvReflowTimeValueChanged;
            _reflowEvents.RtpmPvPeakTmp_TempValueChanged -= ReflowEvents_RtpmPvPeakTmpTempValueChanged;
            _reflowEvents.RtpmPvCooling_SlopeValueChanged -= ReflowEvents_RtpmPvCoolingSlopeValueChanged;

            _reflowEvents.PsaFlowrateChanged -= _reflowEvents_SvPsaFlowrateChanged;
            _reflowEvents.TmpErrorLclChanged -= _reflowEvents_SvTempErrorLowersChanged;
            _reflowEvents.TmpErrorUclChanged -= _reflowEvents_SvTempErrorUppersChanged;
        }

        private void SubscribeReflowEvents()
        {
            _reflowEvents.GlobalLanguageChanged += ReflowEvents_GlobalLanguageChanged;
            _reflowEvents.JobListChanged += ReflowEvents_JobListChanged;
            _reflowEvents.JobFileSelected += _reflowEvents_JobFileSelected;
            _reflowEvents.StandbyChanged += ReflowEvents_EQ_StandbyChanged;

            _reflowEvents.CvsUnitChanged += ReflowEvents_SV_CVS_UnitChanged;
            _reflowEvents.CvsSvChanged += _reflowEvents_SV_CVS_ValueChanged;
            _reflowEvents.CvsLclChanged += ReflowEvents_SvCvsLowerLimitChanged;
            _reflowEvents.CvsUclChanged += ReflowEvents_SvCvsUpperLimitChanged;

            _reflowEvents.CvwLclChanged += ReflowEvents_SvCvwLowerLimitChanged;
            _reflowEvents.CvwUclChanged += ReflowEvents_SvCvwUpperLimitChanged;

            _reflowEvents.AirUnitChanged += ReflowEvents_SV_AIR_UnitChanged;
            _reflowEvents.BmsUnitChanged += ReflowEvents_SV_BMS_UnitChanged;
            _reflowEvents.AirLclChanged += ReflowEvents_SvPpmLowerLimitChanged;
            _reflowEvents.AirUclChanged += ReflowEvents_SvPpmUpperLimitChanged;

            _reflowEvents.TmpSvChanged += _reflowEvents_SV_TMP_ValueChanged;
            _reflowEvents.BmsSvChanged += _reflowEvents_SV_BMS_ValueChanged;
            _reflowEvents.AirSvChanged += _reflowEvents_SV_PPM_ValueChanged;

            _reflowEvents.BmsLclChanged += ReflowEvents_SvBmsLowerLimitChanged;
            _reflowEvents.BmsUclChanged += ReflowEvents_SvBmsUpperLimitChanged;

            _reflowEvents.SV_HeatZoneCountChanged += ReflowEvents_SV_HeatZoneNo_Changed;
            _reflowEvents.SV_EntrZoneCountChanged += ReflowEvents_SV_EntrZoneNo_Changed;
            _reflowEvents.SV_CoolZoneCountChanged += ReflowEvents_SV_CoolZoneNo_Changed;
            _reflowEvents.SV_ExitZoneCountChanged += ReflowEvents_SV_ExitZoneCountChanged;

            _reflowEvents.TmpPvChanged += ReflowEvents_PV_TMP_ValueChanged;
            _reflowEvents.CvsPvChanged += ReflowEvents_PV_CVS_ValueChanged;
            _reflowEvents.AirPvChanged += ReflowEvents_PV_PPM_ValueChanged;
            _reflowEvents.BmsPvChanged += ReflowEvents_PV_BMS_ValueChanged;

            // rppm

            _reflowEvents.RppmPvChanged += ReflowEvents_RPPM_PV_PPM_ValueChanged;

            // rtpm

            _reflowEvents.RtpmSensorChanged += ReflowEvents_RTPM_SensorChanged;

            _reflowEvents.RtpmRcp1stSoakSlopeValueChanged += ReflowEvents_RTPM_SV_1stSoak_SLP_ValueChanged;
            _reflowEvents.RtpmRcpPreHeatTimeValueChanged += ReflowEvents_RTPM_SV_PreHeat_TIM_ValueChanged;
            _reflowEvents.RtpmRcp2ndSoakSlopeValueChanged += ReflowEvents_RTPM_SV_2ndSoak_SLP_ValueChanged;
            _reflowEvents.RtpmRcpReflowTimeValueChanged += ReflowEvents_RTPM_SV_Reflow__TIM_ValueChanged;
            _reflowEvents.RtpmRcpPeakTmpTempValueChanged += ReflowEvents_RTPM_SV_PeakTmp_TMP_ValueChanged;
            _reflowEvents.RtpmRcpCoolingSlopeValueChanged += ReflowEvents_RTPM_SV_Cooling_SLP_ValueChanged;

            _reflowEvents.RtpmPvPreheat_SlopeValueChanged += ReflowEvents_RtpmPv1stSoakSlopeValueChanged;
            _reflowEvents.RtpmPvSoaking_TimeValueChanged += ReflowEvents_RtpmPvPreHeatTimeValueChanged;
            _reflowEvents.RtpmPvRampUp_SlopeValueChanged += ReflowEvents_RtpmPv2ndSoakSlopeValueChanged;
            _reflowEvents.RtpmPvReflow_TimeValueChanged += ReflowEvents_RtpmPvReflowTimeValueChanged;
            _reflowEvents.RtpmPvPeakTmp_TempValueChanged += ReflowEvents_RtpmPvPeakTmpTempValueChanged;
            _reflowEvents.RtpmPvCooling_SlopeValueChanged += ReflowEvents_RtpmPvCoolingSlopeValueChanged;

            _reflowEvents.PsaFlowrateChanged += _reflowEvents_SvPsaFlowrateChanged;
            _reflowEvents.TmpErrorLclChanged += _reflowEvents_SvTempErrorLowersChanged;
            _reflowEvents.TmpErrorUclChanged += _reflowEvents_SvTempErrorUppersChanged;
        }

        private void _reflowEvents_JobFileSelected(object s, string filePath)
        {
            _fdcData.FILE_NAME = System.IO.Path.GetFileNameWithoutExtension(filePath);
            _fdcData.RECIPE_FILE_NAME = _pv.JobFileName;
            _fdcData.RECIPE_FILE_SAVED_FOLDER = Path.GetDirectoryName(_pv.JobFileName);
        }

        private void _reflowEvents_SvPsaFlowrateChanged(object s, float[] value)
        {
            if (value == null || value.Length != 5)
                return;

            _fdcData.PSA_FLOWRATE_1 = $"{value[0]}";
            _fdcData.PSA_FLOWRATE_2 = $"{value[1]}";
            _fdcData.PSA_FLOWRATE_3 = $"{value[2]}";
            _fdcData.PSA_O2 = $"{value[3]}";
            _fdcData.PSA_SWING_TIME = $"{value[4]}";
        }

        private void _reflowEvents_SvTempErrorUppersChanged(object s, float[] value)
        {
            _fdcData.SetSvTempUcl(value, _heatZoneCount, _entryZoneCount, _coolZoneCount, _exitZoneCount);
        }

        private void _reflowEvents_SvTempErrorLowersChanged(object s, float[] value)
        {
            _fdcData.SetSvTempLcl(value, _heatZoneCount, _entryZoneCount, _coolZoneCount, _exitZoneCount);
        }

        private void _reflowEvents_SV_PPM_ValueChanged(object s, float pre, float value)
        {
            _fdcData.O2_DENSITY_SET = $"{value}";
        }

        private void _reflowEvents_SV_CVS_ValueChanged(object s, int index, float pre, float value)
        {
            if (index != 0)
                return;

            _fdcData.CONVEYOR_SPEED_SET = $"{value}";
        }

        private void _reflowEvents_SV_BMS_ValueChanged(object s, int index, float pre, float value)
        {

            switch (index)
            {
                case 0: _fdcData.BLOWER_FAN_SPEED_SET_1 = $"{value}"; break;
                case 1: _fdcData.BLOWER_FAN_SPEED_SET_2 = $"{value}"; break;
                case 2: _fdcData.BLOWER_FAN_SPEED_SET_3 = $"{value}"; break;
                case 3: _fdcData.BLOWER_FAN_SPEED_SET_4 = $"{value}"; break;
                case 4: _fdcData.BLOWER_FAN_SPEED_SET_5 = $"{value}"; break;
            }

        }

        private void _reflowEvents_SV_TMP_ValueChanged(object s, int index, float pre, float value)
        {
            if (index < _heatZoneCount)
            {
                switch (index)
                {
                    case 00: _fdcData.TOP_HEATER_TEMP_SET_1 = $"{value}"; break;
                    case 02: _fdcData.TOP_HEATER_TEMP_SET_2 = $"{value}"; break;
                    case 04: _fdcData.TOP_HEATER_TEMP_SET_3 = $"{value}"; break;
                    case 06: _fdcData.TOP_HEATER_TEMP_SET_4 = $"{value}"; break;
                    case 08: _fdcData.TOP_HEATER_TEMP_SET_5 = $"{value}"; break;
                    case 10: _fdcData.TOP_HEATER_TEMP_SET_6 = $"{value}"; break;
                    case 12: _fdcData.TOP_HEATER_TEMP_SET_7 = $"{value}"; break;
                    case 14: _fdcData.TOP_HEATER_TEMP_SET_8 = $"{value}"; break;
                    case 16: _fdcData.TOP_HEATER_TEMP_SET_9 = $"{value}"; break;
                    case 18: _fdcData.TOP_HEATER_TEMP_SET_10 = $"{value}"; break;
                    case 20: _fdcData.TOP_HEATER_TEMP_SET_11 = $"{value}"; break;
                    case 22: _fdcData.TOP_HEATER_TEMP_SET_12 = $"{value}"; break;
                    case 24: _fdcData.TOP_HEATER_TEMP_SET_13 = $"{value}"; break;
                    case 26: _fdcData.TOP_HEATER_TEMP_SET_14 = $"{value}"; break;
                    case 28: _fdcData.TOP_HEATER_TEMP_SET_15 = $"{value}"; break;
                    case 30: _fdcData.TOP_HEATER_TEMP_SET_16 = $"{value}"; break;

                    case 01: _fdcData.BOT_HEATER_TEMP_SET_1 = $"{value}"; break;
                    case 03: _fdcData.BOT_HEATER_TEMP_SET_2 = $"{value}"; break;
                    case 05: _fdcData.BOT_HEATER_TEMP_SET_3 = $"{value}"; break;
                    case 07: _fdcData.BOT_HEATER_TEMP_SET_4 = $"{value}"; break;
                    case 09: _fdcData.BOT_HEATER_TEMP_SET_5 = $"{value}"; break;
                    case 11: _fdcData.BOT_HEATER_TEMP_SET_6 = $"{value}"; break;
                    case 13: _fdcData.BOT_HEATER_TEMP_SET_7 = $"{value}"; break;
                    case 15: _fdcData.BOT_HEATER_TEMP_SET_8 = $"{value}"; break;
                    case 17: _fdcData.BOT_HEATER_TEMP_SET_9 = $"{value}"; break;
                    case 19: _fdcData.BOT_HEATER_TEMP_SET_10 = $"{value}"; break;
                    case 21: _fdcData.BOT_HEATER_TEMP_SET_11 = $"{value}"; break;
                    case 23: _fdcData.BOT_HEATER_TEMP_SET_12 = $"{value}"; break;
                    case 25: _fdcData.BOT_HEATER_TEMP_SET_13 = $"{value}"; break;
                    case 27: _fdcData.BOT_HEATER_TEMP_SET_14 = $"{value}"; break;
                    case 29: _fdcData.BOT_HEATER_TEMP_SET_16 = $"{value}"; break;
                    case 31: _fdcData.BOT_HEATER_TEMP_SET_15 = $"{value}"; break;
                }
            }
            if (_entryZoneIndex <= index && index < _entryZoneIndex + _entryZoneCount)
            {
                _fdcData.ENTRY_HEATER_TEMP_SET = $"{value}";
            }
            if (_coolZoneIndex <= index && index < _coolZoneIndex + _coolZoneCount)
            {
                switch (index - _coolZoneIndex)
                {
                    case 0: _fdcData.COOL_HEATER_TEMP_SET_1 = $"{value}"; break;
                    case 1: _fdcData.COOL_HEATER_TEMP_SET_2 = $"{value}"; break;
                    case 2: _fdcData.COOL_HEATER_TEMP_SET_3 = $"{value}"; break;
                    case 3: _fdcData.COOL_HEATER_TEMP_SET_4 = $"{value}"; break;
                    case 4: _fdcData.COOL_HEATER_TEMP_SET_5 = $"{value}"; break;
                }
            }
            if (_exitZoneIndex <= index && index < _exitZoneIndex + _exitZoneCount)
            {
                _fdcData.EXIT_HEATER_TEMP_SET = $"{value}";
            }
        }

        private void ReflowEvents_FmsFluxLimitsChanged(object s, decimal lcl, decimal ucl)
        {
            _fdcData.FRONT_FMS_FLUX_LIMITS_1 = $"{lcl}";
            _fdcData.REAR_FMS_FLUX_LIMITS_1 = $"{ucl}";
        }

        private void ReflowEvents_N2PressureChanged(object s, decimal value)
        {
            _fdcData.N2_PRESSURE = $"{value}";
        }

        private void ReflowEvents_RtpmPvCoolingSlopeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: _fdcData.TC1_MAX_FALLING_SLOPE = $"{value}"; break;
                case 01: _fdcData.TC2_MAX_FALLING_SLOPE = $"{value}"; break;
                case 02: _fdcData.TC3_MAX_FALLING_SLOPE = $"{value}"; break;
                case 03: _fdcData.TC4_MAX_FALLING_SLOPE = $"{value}"; break;
                case 04: _fdcData.TC5_MAX_FALLING_SLOPE = $"{value}"; break;
                case 05: _fdcData.TC6_MAX_FALLING_SLOPE = $"{value}"; break;
                case 06: _fdcData.TC7_MAX_FALLING_SLOPE = $"{value}"; break;
                case 07: _fdcData.TC8_MAX_FALLING_SLOPE = $"{value}"; break;
                case 08: _fdcData.TC9_MAX_FALLING_SLOPE = $"{value}"; break;
                case 09: _fdcData.TC10_MAX_FALLING_SLOPE = $"{value}"; break;
                case 10: _fdcData.TC11_MAX_FALLING_SLOPE = $"{value}"; break;
                case 11: _fdcData.TC12_MAX_FALLING_SLOPE = $"{value}"; break;
            }
        }

        private void ReflowEvents_RtpmPvPeakTmpTempValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: _fdcData.TC1_PEAK_TEMP = $"{value}"; break;
                case 01: _fdcData.TC2_PEAK_TEMP = $"{value}"; break;
                case 02: _fdcData.TC3_PEAK_TEMP = $"{value}"; break;
                case 03: _fdcData.TC4_PEAK_TEMP = $"{value}"; break;
                case 04: _fdcData.TC5_PEAK_TEMP = $"{value}"; break;
                case 05: _fdcData.TC6_PEAK_TEMP = $"{value}"; break;
                case 06: _fdcData.TC7_PEAK_TEMP = $"{value}"; break;
                case 07: _fdcData.TC8_PEAK_TEMP = $"{value}"; break;
                case 08: _fdcData.TC9_PEAK_TEMP = $"{value}"; break;
                case 09: _fdcData.TC10_PEAK_TEMP = $"{value}"; break;
                case 10: _fdcData.TC11_PEAK_TEMP = $"{value}"; break;
                case 11: _fdcData.TC12_PEAK_TEMP = $"{value}"; break;
            }
        }

        private void ReflowEvents_RtpmPvReflowTimeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: _fdcData.TC1_REFLOW_TIME = $"{value}"; break;
                case 01: _fdcData.TC2_REFLOW_TIME = $"{value}"; break;
                case 02: _fdcData.TC3_REFLOW_TIME = $"{value}"; break;
                case 03: _fdcData.TC4_REFLOW_TIME = $"{value}"; break;
                case 04: _fdcData.TC5_REFLOW_TIME = $"{value}"; break;
                case 05: _fdcData.TC6_REFLOW_TIME = $"{value}"; break;
                case 06: _fdcData.TC7_REFLOW_TIME = $"{value}"; break;
                case 07: _fdcData.TC8_REFLOW_TIME = $"{value}"; break;
                case 08: _fdcData.TC9_REFLOW_TIME = $"{value}"; break;
                case 09: _fdcData.TC10_REFLOW_TIME = $"{value}"; break;
                case 10: _fdcData.TC11_REFLOW_TIME = $"{value}"; break;
                case 11: _fdcData.TC12_REFLOW_TIME = $"{value}"; break;
            }
        }

        private void ReflowEvents_RtpmPv2ndSoakSlopeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: _fdcData.TC1_MAX_RISING_SLOPE = $"{value}"; break;
                case 01: _fdcData.TC2_MAX_RISING_SLOPE = $"{value}"; break;
                case 02: _fdcData.TC3_MAX_RISING_SLOPE = $"{value}"; break;
                case 03: _fdcData.TC4_MAX_RISING_SLOPE = $"{value}"; break;
                case 04: _fdcData.TC5_MAX_RISING_SLOPE = $"{value}"; break;
                case 05: _fdcData.TC6_MAX_RISING_SLOPE = $"{value}"; break;
                case 06: _fdcData.TC7_MAX_RISING_SLOPE = $"{value}"; break;
                case 07: _fdcData.TC8_MAX_RISING_SLOPE = $"{value}"; break;
                case 08: _fdcData.TC9_MAX_RISING_SLOPE = $"{value}"; break;
                case 09: _fdcData.TC10_MAX_RISING_SLOPE = $"{value}"; break;
                case 10: _fdcData.TC11_MAX_RISING_SLOPE = $"{value}"; break;
                case 11: _fdcData.TC12_MAX_RISING_SLOPE = $"{value}"; break;
            }
        }

        private void ReflowEvents_RtpmPvPreHeatTimeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: _fdcData.TC1_SOAK_TIME = $"{value}"; break;
                case 01: _fdcData.TC2_SOAK_TIME = $"{value}"; break;
                case 02: _fdcData.TC3_SOAK_TIME = $"{value}"; break;
                case 03: _fdcData.TC4_SOAK_TIME = $"{value}"; break;
                case 04: _fdcData.TC5_SOAK_TIME = $"{value}"; break;
                case 05: _fdcData.TC6_SOAK_TIME = $"{value}"; break;
                case 06: _fdcData.TC7_SOAK_TIME = $"{value}"; break;
                case 07: _fdcData.TC8_SOAK_TIME = $"{value}"; break;
                case 08: _fdcData.TC9_SOAK_TIME = $"{value}"; break;
                case 09: _fdcData.TC10_SOAK_TIME = $"{value}"; break;
                case 10: _fdcData.TC11_SOAK_TIME = $"{value}"; break;
                case 11: _fdcData.TC12_SOAK_TIME = $"{value}"; break;
            }
        }

        private void ReflowEvents_RtpmPv1stSoakSlopeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: _fdcData.TC1_SOAK_RISING_SLOPE = $"{value}"; break;
                case 01: _fdcData.TC2_SOAK_RISING_SLOPE = $"{value}"; break;
                case 02: _fdcData.TC3_SOAK_RISING_SLOPE = $"{value}"; break;
                case 03: _fdcData.TC4_SOAK_RISING_SLOPE = $"{value}"; break;
                case 04: _fdcData.TC5_SOAK_RISING_SLOPE = $"{value}"; break;
                case 05: _fdcData.TC6_SOAK_RISING_SLOPE = $"{value}"; break;
                case 06: _fdcData.TC7_SOAK_RISING_SLOPE = $"{value}"; break;
                case 07: _fdcData.TC8_SOAK_RISING_SLOPE = $"{value}"; break;
                case 08: _fdcData.TC9_SOAK_RISING_SLOPE = $"{value}"; break;
                case 09: _fdcData.TC10_SOAK_RISING_SLOPE = $"{value}"; break;
                case 10: _fdcData.TC11_SOAK_RISING_SLOPE = $"{value}"; break;
                case 11: _fdcData.TC12_SOAK_RISING_SLOPE = $"{value}"; break;
            }
        }

        private void ReflowEvents_RTPM_SV_Cooling_SLP_ValueChanged(object s, float lcl, float ucl)
        {
            _fdcData.MAX_FALLING_SLOPE_LCL = $"{lcl}";
            _fdcData.MAX_FALLING_SLOPE_UCL = $"{ucl}";
        }

        private void ReflowEvents_RTPM_SV_PeakTmp_TMP_ValueChanged(object s, float lcl, float ucl)
        {
            _fdcData.PEAK_TEMP_LCL = $"{lcl}";
            _fdcData.PEAK_TEMP_UCL = $"{ucl}";
        }

        private void ReflowEvents_RTPM_SV_Reflow__TIM_ValueChanged(object s, float lcl, float ucl)
        {
            _fdcData.REFLOW_TIME_LCL = $"{lcl}";
            _fdcData.REFLOW_TIME_UCL = $"{ucl}";
        }

        private void ReflowEvents_RTPM_SV_2ndSoak_SLP_ValueChanged(object s, float lcl, float ucl)
        {
            _fdcData.MAX_RISING_SLOPE_LCL = $"{lcl}";
            _fdcData.MAX_RISING_SLOPE_UCL = $"{ucl}";
        }

        private void ReflowEvents_RTPM_SV_PreHeat_TIM_ValueChanged(object s, float lcl, float ucl)
        {
            _fdcData.SOAK_TIME_LCL = $"{lcl}";
            _fdcData.SOAK_TIME_UCL = $"{ucl}";
        }

        private void ReflowEvents_RTPM_SV_1stSoak_SLP_ValueChanged(object s, float lcl, float ucl)
        {
            _fdcData.SOAK_RISING_SLOPE_LCL = $"{lcl}";
            _fdcData.SOAK_RISING_SLOPE_UCL = $"{ucl}";
        }

        private void ReflowEvents_RTPM_SensorChanged(object s, int index, float value)
        {
            var isFront = index % 2 == 0;
            var sensorIndex = index / 2;
            if (isFront)
            {
                switch (sensorIndex)
                {
                    case 00: _fdcData.RTPM_FRONT_SENSOR1 = value.ToString("0.00"); break;
                    case 01: _fdcData.RTPM_FRONT_SENSOR2 = value.ToString("0.00"); break;
                    case 02: _fdcData.RTPM_FRONT_SENSOR3 = value.ToString("0.00"); break;
                    case 03: _fdcData.RTPM_FRONT_SENSOR4 = value.ToString("0.00"); break;
                    case 04: _fdcData.RTPM_FRONT_SENSOR5 = value.ToString("0.00"); break;
                    case 05: _fdcData.RTPM_FRONT_SENSOR6 = value.ToString("0.00"); break;
                    case 06: _fdcData.RTPM_FRONT_SENSOR7 = value.ToString("0.00"); break;
                    case 07: _fdcData.RTPM_FRONT_SENSOR8 = value.ToString("0.00"); break;
                    case 08: _fdcData.RTPM_FRONT_SENSOR9 = value.ToString("0.00"); break;
                    case 09: _fdcData.RTPM_FRONT_SENSOR10 = value.ToString("0.00"); break;
                    case 10: _fdcData.RTPM_FRONT_SENSOR11 = value.ToString("0.00"); break;
                    case 11: _fdcData.RTPM_FRONT_SENSOR12 = value.ToString("0.00"); break;
                    case 12: _fdcData.RTPM_FRONT_SENSOR13 = value.ToString("0.00"); break;
                    case 13: _fdcData.RTPM_FRONT_SENSOR14 = value.ToString("0.00"); break;
                    case 14: _fdcData.RTPM_FRONT_SENSOR15 = value.ToString("0.00"); break;
                    case 15: _fdcData.RTPM_FRONT_SENSOR16 = value.ToString("0.00"); break;
                    case 16: _fdcData.RTPM_FRONT_SENSOR17 = value.ToString("0.00"); break;
                    case 17: _fdcData.RTPM_FRONT_SENSOR18 = value.ToString("0.00"); break;
                    case 18: _fdcData.RTPM_FRONT_SENSOR19 = value.ToString("0.00"); break;
                    case 19: _fdcData.RTPM_FRONT_SENSOR20 = value.ToString("0.00"); break;
                }
            }
            else
            {
                switch (sensorIndex)
                {
                    case 00: _fdcData.RTPM_REAR_SENSOR1 = value.ToString("0.00"); break;
                    case 01: _fdcData.RTPM_REAR_SENSOR2 = value.ToString("0.00"); break;
                    case 02: _fdcData.RTPM_REAR_SENSOR3 = value.ToString("0.00"); break;
                    case 03: _fdcData.RTPM_REAR_SENSOR4 = value.ToString("0.00"); break;
                    case 04: _fdcData.RTPM_REAR_SENSOR5 = value.ToString("0.00"); break;
                    case 05: _fdcData.RTPM_REAR_SENSOR6 = value.ToString("0.00"); break;
                    case 06: _fdcData.RTPM_REAR_SENSOR7 = value.ToString("0.00"); break;
                    case 07: _fdcData.RTPM_REAR_SENSOR8 = value.ToString("0.00"); break;
                    case 08: _fdcData.RTPM_REAR_SENSOR9 = value.ToString("0.00"); break;
                    case 09: _fdcData.RTPM_REAR_SENSOR10 = value.ToString("0.00"); break;
                    case 10: _fdcData.RTPM_REAR_SENSOR11 = value.ToString("0.00"); break;
                    case 11: _fdcData.RTPM_REAR_SENSOR12 = value.ToString("0.00"); break;
                    case 12: _fdcData.RTPM_REAR_SENSOR13 = value.ToString("0.00"); break;
                    case 13: _fdcData.RTPM_REAR_SENSOR14 = value.ToString("0.00"); break;
                    case 14: _fdcData.RTPM_REAR_SENSOR15 = value.ToString("0.00"); break;
                    case 15: _fdcData.RTPM_REAR_SENSOR16 = value.ToString("0.00"); break;
                    case 16: _fdcData.RTPM_REAR_SENSOR17 = value.ToString("0.00"); break;
                    case 17: _fdcData.RTPM_REAR_SENSOR18 = value.ToString("0.00"); break;
                    case 18: _fdcData.RTPM_REAR_SENSOR19 = value.ToString("0.00"); break;
                    case 19: _fdcData.RTPM_REAR_SENSOR20 = value.ToString("0.00"); break;
                }
            }
        }

        private void ReflowEvents_RPPM_PV_PPM_ValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: _fdcData.ZPPM1 = $"{value}"; break;
                case 01: _fdcData.ZPPM2 = $"{value}"; break;
                case 02: _fdcData.ZPPM3 = $"{value}"; break;
                case 03: _fdcData.ZPPM4 = $"{value}"; break;
                case 04: _fdcData.ZPPM5 = $"{value}"; break;
                case 05: _fdcData.ZPPM6 = $"{value}"; break;
                case 06: _fdcData.ZPPM7 = $"{value}"; break;
                case 07: _fdcData.ZPPM8 = $"{value}"; break;
                case 08: _fdcData.ZPPM9 = $"{value}"; break;
                case 09: _fdcData.ZPPM10 = $"{value}"; break;
                case 10: _fdcData.ZPPM11 = $"{value}"; break;
                case 11: _fdcData.ZPPM12 = $"{value}"; break;
                case 12: _fdcData.ZPPM13 = $"{value}"; break;
                case 13: _fdcData.ZPPM14 = $"{value}"; break;
                case 14: _fdcData.ZPPM15 = $"{value}"; break;
                case 15: _fdcData.ZPPM16 = $"{value}"; break;
            }
        }

        private void ReflowEvents_PV_BMS_ValueChanged(object s, int index, float pre, float value)
        {
            switch (index)
            {
                case 0: _fdcData.FAN_SPEED1 = $"{value}"; break;
                case 1: _fdcData.FAN_SPEED2 = $"{value}"; break;
                case 2: _fdcData.FAN_SPEED3 = $"{value}"; break;
                case 3: _fdcData.FAN_SPEED4 = $"{value}"; break;
                case 4: _fdcData.FAN_SPEED5 = $"{value}"; break;
            }
        }

        private void ReflowEvents_PV_PPM_ValueChanged(object s, float pre, float value)
        {
            _fdcData.O2_PPM_ACTUAL = $"{value}";
        }

        private void ReflowEvents_PV_CVS_ValueChanged(object s, int index, float pre, float value)
        {
            if (index == 0)
                _fdcData.BELT_SPEED = $"{value}";
        }

        private void ReflowEvents_SvBmsUpperLimitChanged(object s, decimal t1)
        {
            _fdcData.BLOWER_FAN_SPEED_UCL_1 = $"{t1}";
            _fdcData.BLOWER_FAN_SPEED_UCL_2 = $"{t1}";
            _fdcData.BLOWER_FAN_SPEED_UCL_3 = $"{t1}";
            _fdcData.BLOWER_FAN_SPEED_UCL_4 = $"{t1}";
            _fdcData.BLOWER_FAN_SPEED_UCL_5 = $"{t1}";
        }

        private void ReflowEvents_SvBmsLowerLimitChanged(object s, decimal t1)
        {
            _fdcData.BLOWER_FAN_SPEED_LCL_1 = $"{t1}";
            _fdcData.BLOWER_FAN_SPEED_LCL_2 = $"{t1}";
            _fdcData.BLOWER_FAN_SPEED_LCL_3 = $"{t1}";
            _fdcData.BLOWER_FAN_SPEED_LCL_4 = $"{t1}";
            _fdcData.BLOWER_FAN_SPEED_LCL_5 = $"{t1}";
        }

        private void ReflowEvents_SvCvwUpperLimitChanged(object s, decimal t1)
        {
            _fdcData.CONVEYOR_WIDTH_UCL = $"{t1}";
        }

        private void ReflowEvents_SvCvwLowerLimitChanged(object s, decimal t1)
        {
            _fdcData.CONVEYOR_WIDTH_LCL = $"{t1}";
        }

        private void ReflowEvents_SvCvsUpperLimitChanged(object s, decimal t1)
        {
            _fdcData.CONVEYOR_SPEED_UCL = $"{t1}";
        }

        private void ReflowEvents_SvCvsLowerLimitChanged(object s, decimal t1)
        {
            _fdcData.CONVEYOR_SPEED_LCL = $"{t1}";
        }

        private void ReflowEvents_SvPpmUpperLimitChanged(object s, decimal t1)
        {
            _fdcData.O2_DENSITY_UCL = $"{t1}";
        }

        private void ReflowEvents_SvPpmLowerLimitChanged(object s, decimal t1)
        {
            _fdcData.O2_DENSITY_LCL = $"{t1}";
        }

        private void ReflowEvents_SV_BMS_UnitChanged(object s, string unit)
        {
            _fdcData.BLOWER_FAN_SPEED_UNIT = unit;
        }

        private void ReflowEvents_SV_AIR_UnitChanged(object s, string unit)
        {
            _fdcData.O2_UNIT = unit;
        }

        private void ReflowEvents_SV_CVS_UnitChanged(object s, string unit)
        {
            _fdcData.CONVEYOR_SPEED_UNIT = unit;
        }

        private async void ReflowEvents_PV_TMP_ValueChanged(object s, int index, float pre, float value)
        {
            await Task.Run(() =>
            {
                var temp = _pv.TmpPv;
                if (0 <= index && index < _heatZoneCount)
                {
                    if (index % 2 == 0)
                    {
                        var index2 = index / 2;
                        switch (index2)
                        {
                            case 0: _fdcData.TOP_TEMP_SENSOR_1 = $"{value}"; break;
                            case 1: _fdcData.TOP_TEMP_SENSOR_2 = $"{value}"; break;
                            case 2: _fdcData.TOP_TEMP_SENSOR_3 = $"{value}"; break;
                            case 3: _fdcData.TOP_TEMP_SENSOR_4 = $"{value}"; break;
                            case 4: _fdcData.TOP_TEMP_SENSOR_5 = $"{value}"; break;
                            case 5: _fdcData.TOP_TEMP_SENSOR_6 = $"{value}"; break;
                            case 6: _fdcData.TOP_TEMP_SENSOR_7 = $"{value}"; break;
                            case 7: _fdcData.TOP_TEMP_SENSOR_8 = $"{value}"; break;
                            case 8: _fdcData.TOP_TEMP_SENSOR_9 = $"{value}"; break;
                            case 9: _fdcData.TOP_TEMP_SENSOR_10 = $"{value}"; break;
                            case 10: _fdcData.TOP_TEMP_SENSOR_11 = $"{value}"; break;
                            case 11: _fdcData.TOP_TEMP_SENSOR_12 = $"{value}"; break;
                            case 12: _fdcData.TOP_TEMP_SENSOR_13 = $"{value}"; break;
                            case 13: _fdcData.TOP_TEMP_SENSOR_14 = $"{value}"; break;
                            case 14: _fdcData.TOP_TEMP_SENSOR_15 = $"{value}"; break;
                            case 15: _fdcData.TOP_TEMP_SENSOR_16 = $"{value}"; break;
                        }
                    }
                    else
                    {
                        var index2 = index / 2;
                        switch (index2)
                        {
                            case 0: _fdcData.BOT_TEMP_SENSOR_1 = $"{value}"; break;
                            case 1: _fdcData.BOT_TEMP_SENSOR_2 = $"{value}"; break;
                            case 2: _fdcData.BOT_TEMP_SENSOR_3 = $"{value}"; break;
                            case 3: _fdcData.BOT_TEMP_SENSOR_4 = $"{value}"; break;
                            case 4: _fdcData.BOT_TEMP_SENSOR_5 = $"{value}"; break;
                            case 5: _fdcData.BOT_TEMP_SENSOR_6 = $"{value}"; break;
                            case 6: _fdcData.BOT_TEMP_SENSOR_7 = $"{value}"; break;
                            case 7: _fdcData.BOT_TEMP_SENSOR_8 = $"{value}"; break;
                            case 8: _fdcData.BOT_TEMP_SENSOR_9 = $"{value}"; break;
                            case 9: _fdcData.BOT_TEMP_SENSOR_10 = $"{value}"; break;
                            case 10: _fdcData.BOT_TEMP_SENSOR_11 = $"{value}"; break;
                            case 11: _fdcData.BOT_TEMP_SENSOR_12 = $"{value}"; break;
                            case 12: _fdcData.BOT_TEMP_SENSOR_13 = $"{value}"; break;
                            case 13: _fdcData.BOT_TEMP_SENSOR_14 = $"{value}"; break;
                            case 14: _fdcData.BOT_TEMP_SENSOR_15 = $"{value}"; break;
                            case 15: _fdcData.BOT_TEMP_SENSOR_16 = $"{value}"; break;
                        }
                    }
                }
                else if (_entryZoneCount > 0 && index == _entryZoneIndex)
                {
                    _fdcData.ENTRY_TEMP_SENSOR = $"{value}";
                }
                else if (_coolZoneCount > 0 && _coolZoneIndex <= index && index < _coolZoneIndex + _coolZoneCount)
                {
                    var index2 = index - _coolZoneIndex;
                    switch (index2)
                    {
                        case 0: _fdcData.COOL_TEMP_SENSOR_1 = $"{value}"; break;
                        case 1: _fdcData.COOL_TEMP_SENSOR_2 = $"{value}"; break;
                        case 2: _fdcData.COOL_TEMP_SENSOR_3 = $"{value}"; break;
                        case 3: _fdcData.COOL_TEMP_SENSOR_4 = $"{value}"; break;
                        case 4: _fdcData.COOL_TEMP_SENSOR_5 = $"{value}"; break;
                    }
                }
                else if (_exitZoneCount > 0 && index == _exitZoneIndex)
                {
                    _fdcData.EXIT_TEMP_SENSOR = $"{value}";
                }
            });
        }

        private void ReflowEvents_SV_ExitZoneCountChanged(object s, int count)
        {
            _exitZoneCount = count;
        }

        private void ReflowEvents_SV_CoolZoneNo_Changed(object s, int count)
        {
            _coolZoneCount = count;
        }

        private void ReflowEvents_SV_EntrZoneNo_Changed(object s, int count)
        {
            _entryZoneCount = count;
        }

        private void ReflowEvents_SV_HeatZoneNo_Changed(object s, int count)
        {
            _heatZoneCount = count * 2;
        }

        private void ReflowEvents_EQ_StandbyChanged(object s, bool standby)
        {
            if (_isStandby != standby)
            {
                _isStandby = standby;
                if (_isStandby)
                {
                    _protocol?.SendStandby();
                }
            }
        }

        private void ReflowEvents_GlobalLanguageChanged(object s, System.Globalization.CultureInfo culture)
        {
            Langs.Culture = culture;

            menuShowSettings.Text = Langs.LoaderComSettings;
            tslComState.Text = _connectedWithLoader ?
                Langs.connected :
                Langs.disconnected;
        }

        private void ReflowEvents_JobListChanged(object s, string[] recipeList)
        {
            this._recipeList = recipeList;
        }

        public void WriteFdcFile(DateTime time, string path, FdcData fdc)
        {
            try
            {
                var sb = new StringBuilder();

                sb.AppendLine($"RECIPE_FILE_SAVED_FOLDER={fdc.RECIPE_FILE_SAVED_FOLDER}");
                sb.AppendLine($"RECIPE_FILE_NAME={fdc.RECIPE_FILE_NAME}");
                sb.AppendLine($"CONVEYOR_SPEED_UNIT={fdc.CONVEYOR_SPEED_UNIT}");
                sb.AppendLine($"CONVEYOR_SPEED_SET={fdc.CONVEYOR_SPEED_SET}");
                sb.AppendLine($"CONVEYOR_SPEED_LCL={fdc.CONVEYOR_SPEED_LCL}");
                sb.AppendLine($"CONVEYOR_SPEED_UCL={fdc.CONVEYOR_SPEED_UCL}");
                sb.AppendLine($"CONVEYOR_WIDTH_SET={fdc.CONVEYOR_WIDTH_SET}");
                sb.AppendLine($"CONVEYOR_WIDTH_LCL={fdc.CONVEYOR_WIDTH_LCL}");
                sb.AppendLine($"CONVEYOR_WIDTH_UCL={fdc.CONVEYOR_WIDTH_UCL}");
                sb.AppendLine($"PCB_STOP_ERROR_DELAY_TIME={fdc.PCB_STOP_ERROR_DELAY_TIME}");
                sb.AppendLine($"ONLY_COOL_FAN_1={fdc.ONLY_COOL_FAN_1}");
                sb.AppendLine($"SMEMA_DELAY_TIME={fdc.SMEMA_DELAY_TIME}");
                sb.AppendLine($"N2_BLOCK_TIME={fdc.N2_BLOCK_TIME}");
                sb.AppendLine($"O2_MODE={fdc.O2_MODE}");
                sb.AppendLine($"O2_UNIT={fdc.O2_UNIT}");
                sb.AppendLine($"O2_DENSITY_SET={fdc.O2_DENSITY_SET}");
                sb.AppendLine($"O2_DENSITY_LCL={fdc.O2_DENSITY_LCL}");
                sb.AppendLine($"O2_DENSITY_UCL={fdc.O2_DENSITY_UCL}");
                sb.AppendLine($"PSA_FLOWRATE_1={fdc.PSA_FLOWRATE_1}");
                sb.AppendLine($"PSA_FLOWRATE_2={fdc.PSA_FLOWRATE_2}");
                sb.AppendLine($"PSA_FLOWRATE_3={fdc.PSA_FLOWRATE_3}");
                sb.AppendLine($"PSA_O2={fdc.PSA_O2}");
                sb.AppendLine($"PSA_SWING_TIME={fdc.PSA_SWING_TIME}");
                sb.AppendLine($"BLOWER_FAN_SPEED_UNIT={fdc.BLOWER_FAN_SPEED_UNIT}");
                sb.AppendLine($"BLOWER_FAN_SPEED_SET_1={fdc.BLOWER_FAN_SPEED_SET_1}");
                sb.AppendLine($"BLOWER_FAN_SPEED_SET_2={fdc.BLOWER_FAN_SPEED_SET_2}");
                sb.AppendLine($"BLOWER_FAN_SPEED_SET_3={fdc.BLOWER_FAN_SPEED_SET_3}");
                sb.AppendLine($"BLOWER_FAN_SPEED_SET_4={fdc.BLOWER_FAN_SPEED_SET_4}");
                sb.AppendLine($"BLOWER_FAN_SPEED_SET_5={fdc.BLOWER_FAN_SPEED_SET_5}");
                sb.AppendLine($"BLOWER_FAN_SPEED_LCL_1={fdc.BLOWER_FAN_SPEED_LCL_1}");
                sb.AppendLine($"BLOWER_FAN_SPEED_LCL_2={fdc.BLOWER_FAN_SPEED_LCL_2}");
                sb.AppendLine($"BLOWER_FAN_SPEED_LCL_3={fdc.BLOWER_FAN_SPEED_LCL_3}");
                sb.AppendLine($"BLOWER_FAN_SPEED_LCL_4={fdc.BLOWER_FAN_SPEED_LCL_4}");
                sb.AppendLine($"BLOWER_FAN_SPEED_LCL_5={fdc.BLOWER_FAN_SPEED_LCL_5}");
                sb.AppendLine($"BLOWER_FAN_SPEED_UCL_1={fdc.BLOWER_FAN_SPEED_UCL_1}");
                sb.AppendLine($"BLOWER_FAN_SPEED_UCL_2={fdc.BLOWER_FAN_SPEED_UCL_2}");
                sb.AppendLine($"BLOWER_FAN_SPEED_UCL_3={fdc.BLOWER_FAN_SPEED_UCL_3}");
                sb.AppendLine($"BLOWER_FAN_SPEED_UCL_4={fdc.BLOWER_FAN_SPEED_UCL_4}");
                sb.AppendLine($"BLOWER_FAN_SPEED_UCL_5={fdc.BLOWER_FAN_SPEED_UCL_5}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_1={fdc.TOP_HEATER_TEMP_SET_1}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_2={fdc.TOP_HEATER_TEMP_SET_2}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_3={fdc.TOP_HEATER_TEMP_SET_3}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_4={fdc.TOP_HEATER_TEMP_SET_4}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_5={fdc.TOP_HEATER_TEMP_SET_5}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_6={fdc.TOP_HEATER_TEMP_SET_6}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_7={fdc.TOP_HEATER_TEMP_SET_7}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_8={fdc.TOP_HEATER_TEMP_SET_8}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_9={fdc.TOP_HEATER_TEMP_SET_9}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_10={fdc.TOP_HEATER_TEMP_SET_10}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_11={fdc.TOP_HEATER_TEMP_SET_11}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_12={fdc.TOP_HEATER_TEMP_SET_12}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_13={fdc.TOP_HEATER_TEMP_SET_13}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_14={fdc.TOP_HEATER_TEMP_SET_14}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_15={fdc.TOP_HEATER_TEMP_SET_15}");
                sb.AppendLine($"TOP_HEATER_TEMP_SET_16={fdc.TOP_HEATER_TEMP_SET_16}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_1={fdc.BOT_HEATER_TEMP_SET_1}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_2={fdc.BOT_HEATER_TEMP_SET_2}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_3={fdc.BOT_HEATER_TEMP_SET_3}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_4={fdc.BOT_HEATER_TEMP_SET_4}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_5={fdc.BOT_HEATER_TEMP_SET_5}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_6={fdc.BOT_HEATER_TEMP_SET_6}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_7={fdc.BOT_HEATER_TEMP_SET_7}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_8={fdc.BOT_HEATER_TEMP_SET_8}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_9={fdc.BOT_HEATER_TEMP_SET_9}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_10={fdc.BOT_HEATER_TEMP_SET_10}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_11={fdc.BOT_HEATER_TEMP_SET_11}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_12={fdc.BOT_HEATER_TEMP_SET_12}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_13={fdc.BOT_HEATER_TEMP_SET_13}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_14={fdc.BOT_HEATER_TEMP_SET_14}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_15={fdc.BOT_HEATER_TEMP_SET_15}");
                sb.AppendLine($"BOT_HEATER_TEMP_SET_16={fdc.BOT_HEATER_TEMP_SET_16}");
                sb.AppendLine($"ENTRY_HEATER_TEMP_SET={fdc.ENTRY_HEATER_TEMP_SET}");
                sb.AppendLine($"COOL_HEATER_TEMP_SET_1={fdc.COOL_HEATER_TEMP_SET_1}");
                sb.AppendLine($"COOL_HEATER_TEMP_SET_2={fdc.COOL_HEATER_TEMP_SET_2}");
                sb.AppendLine($"COOL_HEATER_TEMP_SET_3={fdc.COOL_HEATER_TEMP_SET_3}");
                sb.AppendLine($"COOL_HEATER_TEMP_SET_4={fdc.COOL_HEATER_TEMP_SET_4}");
                sb.AppendLine($"COOL_HEATER_TEMP_SET_5={fdc.COOL_HEATER_TEMP_SET_5}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_1={fdc.TOP_HEATER_TEMP_LCL_1}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_2={fdc.TOP_HEATER_TEMP_LCL_2}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_3={fdc.TOP_HEATER_TEMP_LCL_3}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_4={fdc.TOP_HEATER_TEMP_LCL_4}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_5={fdc.TOP_HEATER_TEMP_LCL_5}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_6={fdc.TOP_HEATER_TEMP_LCL_6}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_7={fdc.TOP_HEATER_TEMP_LCL_7}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_8={fdc.TOP_HEATER_TEMP_LCL_8}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_9={fdc.TOP_HEATER_TEMP_LCL_9}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_10={fdc.TOP_HEATER_TEMP_LCL_10}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_11={fdc.TOP_HEATER_TEMP_LCL_11}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_12={fdc.TOP_HEATER_TEMP_LCL_12}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_13={fdc.TOP_HEATER_TEMP_LCL_13}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_14={fdc.TOP_HEATER_TEMP_LCL_14}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_15={fdc.TOP_HEATER_TEMP_LCL_15}");
                sb.AppendLine($"TOP_HEATER_TEMP_LCL_16={fdc.TOP_HEATER_TEMP_LCL_16}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_1={fdc.BOT_HEATER_TEMP_LCL_1}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_2={fdc.BOT_HEATER_TEMP_LCL_2}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_3={fdc.BOT_HEATER_TEMP_LCL_3}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_4={fdc.BOT_HEATER_TEMP_LCL_4}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_5={fdc.BOT_HEATER_TEMP_LCL_5}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_6={fdc.BOT_HEATER_TEMP_LCL_6}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_7={fdc.BOT_HEATER_TEMP_LCL_7}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_8={fdc.BOT_HEATER_TEMP_LCL_8}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_9={fdc.BOT_HEATER_TEMP_LCL_9}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_10={fdc.BOT_HEATER_TEMP_LCL_10}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_11={fdc.BOT_HEATER_TEMP_LCL_11}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_12={fdc.BOT_HEATER_TEMP_LCL_12}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_13={fdc.BOT_HEATER_TEMP_LCL_13}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_14={fdc.BOT_HEATER_TEMP_LCL_14}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_15={fdc.BOT_HEATER_TEMP_LCL_15}");
                sb.AppendLine($"BOT_HEATER_TEMP_LCL_16={fdc.BOT_HEATER_TEMP_LCL_16}");
                sb.AppendLine($"ENTRY_HEATER_TEMP_LCL={fdc.ENTRY_HEATER_TEMP_LCL}");
                sb.AppendLine($"COOL_HEATER_TEMP_LCL_1={fdc.COOL_HEATER_TEMP_LCL_1}");
                sb.AppendLine($"COOL_HEATER_TEMP_LCL_2={fdc.COOL_HEATER_TEMP_LCL_2}");
                sb.AppendLine($"COOL_HEATER_TEMP_LCL_3={fdc.COOL_HEATER_TEMP_LCL_3}");
                sb.AppendLine($"COOL_HEATER_TEMP_LCL_4={fdc.COOL_HEATER_TEMP_LCL_4}");
                sb.AppendLine($"COOL_HEATER_TEMP_LCL_5={fdc.COOL_HEATER_TEMP_LCL_5}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_1={fdc.TOP_HEATER_TEMP_UCL_1}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_2={fdc.TOP_HEATER_TEMP_UCL_2}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_3={fdc.TOP_HEATER_TEMP_UCL_3}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_4={fdc.TOP_HEATER_TEMP_UCL_4}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_5={fdc.TOP_HEATER_TEMP_UCL_5}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_6={fdc.TOP_HEATER_TEMP_UCL_6}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_7={fdc.TOP_HEATER_TEMP_UCL_7}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_8={fdc.TOP_HEATER_TEMP_UCL_8}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_9={fdc.TOP_HEATER_TEMP_UCL_9}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_10={fdc.TOP_HEATER_TEMP_UCL_10}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_11={fdc.TOP_HEATER_TEMP_UCL_11}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_12={fdc.TOP_HEATER_TEMP_UCL_12}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_13={fdc.TOP_HEATER_TEMP_UCL_13}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_14={fdc.TOP_HEATER_TEMP_UCL_14}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_15={fdc.TOP_HEATER_TEMP_UCL_15}");
                sb.AppendLine($"TOP_HEATER_TEMP_UCL_16={fdc.TOP_HEATER_TEMP_UCL_16}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_1={fdc.BOT_HEATER_TEMP_UCL_1}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_2={fdc.BOT_HEATER_TEMP_UCL_2}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_3={fdc.BOT_HEATER_TEMP_UCL_3}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_4={fdc.BOT_HEATER_TEMP_UCL_4}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_5={fdc.BOT_HEATER_TEMP_UCL_5}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_6={fdc.BOT_HEATER_TEMP_UCL_6}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_7={fdc.BOT_HEATER_TEMP_UCL_7}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_8={fdc.BOT_HEATER_TEMP_UCL_8}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_9={fdc.BOT_HEATER_TEMP_UCL_9}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_10={fdc.BOT_HEATER_TEMP_UCL_10}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_11={fdc.BOT_HEATER_TEMP_UCL_11}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_12={fdc.BOT_HEATER_TEMP_UCL_12}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_13={fdc.BOT_HEATER_TEMP_UCL_13}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_14={fdc.BOT_HEATER_TEMP_UCL_14}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_15={fdc.BOT_HEATER_TEMP_UCL_15}");
                sb.AppendLine($"BOT_HEATER_TEMP_UCL_16={fdc.BOT_HEATER_TEMP_UCL_16}");
                sb.AppendLine($"ENTRY_HEATER_TEMP_UCL={fdc.ENTRY_HEATER_TEMP_UCL}");
                sb.AppendLine($"COOL_HEATER_TEMP_UCL_1={fdc.COOL_HEATER_TEMP_UCL_1}");
                sb.AppendLine($"COOL_HEATER_TEMP_UCL_2={fdc.COOL_HEATER_TEMP_UCL_2}");
                sb.AppendLine($"COOL_HEATER_TEMP_UCL_3={fdc.COOL_HEATER_TEMP_UCL_3}");
                sb.AppendLine($"COOL_HEATER_TEMP_UCL_4={fdc.COOL_HEATER_TEMP_UCL_4}");
                sb.AppendLine($"COOL_HEATER_TEMP_UCL_5={fdc.COOL_HEATER_TEMP_UCL_5}");
                sb.AppendLine($"EXIT_HEATER_TEMP_SET={fdc.EXIT_HEATER_TEMP_SET}");
                sb.AppendLine($"EXIT_HEATER_TEMP_LCL={fdc.EXIT_HEATER_TEMP_LCL}");
                sb.AppendLine($"EXIT_HEATER_TEMP_UCL={fdc.EXIT_HEATER_TEMP_UCL}");

                sb.AppendLine("[Process Info]");
                sb.AppendLine($"File Name={fdc.FILE_NAME}");

                sb.AppendLine("[VP_DATA_BOARD]");
                sb.AppendLine($"Date_and_Time={fdc.DATE_AND_TIME}");

                sb.AppendLine($"TOP Temp Sensor1={fdc.TOP_TEMP_SENSOR_1}");
                sb.AppendLine($"TOP Temp Sensor2={fdc.TOP_TEMP_SENSOR_2}");
                sb.AppendLine($"TOP Temp Sensor3={fdc.TOP_TEMP_SENSOR_3}");
                sb.AppendLine($"TOP Temp Sensor4={fdc.TOP_TEMP_SENSOR_4}");
                sb.AppendLine($"TOP Temp Sensor5={fdc.TOP_TEMP_SENSOR_5}");
                sb.AppendLine($"TOP Temp Sensor6={fdc.TOP_TEMP_SENSOR_6}");
                sb.AppendLine($"TOP Temp Sensor7={fdc.TOP_TEMP_SENSOR_7}");
                sb.AppendLine($"TOP Temp Sensor8={fdc.TOP_TEMP_SENSOR_8}");
                sb.AppendLine($"TOP Temp Sensor9={fdc.TOP_TEMP_SENSOR_9}");
                sb.AppendLine($"TOP Temp Sensor10={fdc.TOP_TEMP_SENSOR_10}");
                sb.AppendLine($"TOP Temp Sensor11={fdc.TOP_TEMP_SENSOR_11}");
                sb.AppendLine($"TOP Temp Sensor12={fdc.TOP_TEMP_SENSOR_12}");
                sb.AppendLine($"TOP Temp Sensor13={fdc.TOP_TEMP_SENSOR_13}");
                sb.AppendLine($"TOP Temp Sensor14={fdc.TOP_TEMP_SENSOR_14}");
                sb.AppendLine($"TOP Temp Sensor15={fdc.TOP_TEMP_SENSOR_15}");
                sb.AppendLine($"TOP Temp Sensor16={fdc.TOP_TEMP_SENSOR_16}");

                sb.AppendLine($"BOT Temp Sensor1={fdc.BOT_TEMP_SENSOR_1}");
                sb.AppendLine($"BOT Temp Sensor2={fdc.BOT_TEMP_SENSOR_2}");
                sb.AppendLine($"BOT Temp Sensor3={fdc.BOT_TEMP_SENSOR_3}");
                sb.AppendLine($"BOT Temp Sensor4={fdc.BOT_TEMP_SENSOR_4}");
                sb.AppendLine($"BOT Temp Sensor5={fdc.BOT_TEMP_SENSOR_5}");
                sb.AppendLine($"BOT Temp Sensor6={fdc.BOT_TEMP_SENSOR_6}");
                sb.AppendLine($"BOT Temp Sensor7={fdc.BOT_TEMP_SENSOR_7}");
                sb.AppendLine($"BOT Temp Sensor8={fdc.BOT_TEMP_SENSOR_8}");
                sb.AppendLine($"BOT Temp Sensor9={fdc.BOT_TEMP_SENSOR_9}");
                sb.AppendLine($"BOT Temp Sensor10={fdc.BOT_TEMP_SENSOR_10}");
                sb.AppendLine($"BOT Temp Sensor11={fdc.BOT_TEMP_SENSOR_11}");
                sb.AppendLine($"BOT Temp Sensor12={fdc.BOT_TEMP_SENSOR_12}");
                sb.AppendLine($"BOT Temp Sensor13={fdc.BOT_TEMP_SENSOR_13}");
                sb.AppendLine($"BOT Temp Sensor14={fdc.BOT_TEMP_SENSOR_14}");
                sb.AppendLine($"BOT Temp Sensor15={fdc.BOT_TEMP_SENSOR_15}");
                sb.AppendLine($"BOT Temp Sensor16={fdc.BOT_TEMP_SENSOR_16}");

                sb.AppendLine($"ENTRY TEMP SENSOR={fdc.ENTRY_TEMP_SENSOR}");

                sb.AppendLine($"COOL TEMP SENSOR1={fdc.COOL_TEMP_SENSOR_1}");
                sb.AppendLine($"COOL TEMP SENSOR2={fdc.COOL_TEMP_SENSOR_2}");
                sb.AppendLine($"COOL TEMP SENSOR3={fdc.COOL_TEMP_SENSOR_3}");
                sb.AppendLine($"COOL TEMP SENSOR4={fdc.COOL_TEMP_SENSOR_4}");
                sb.AppendLine($"COOL TEMP SENSOR5={fdc.COOL_TEMP_SENSOR_5}");

                sb.AppendLine($"EXIT TEMP SENSOR={fdc.EXIT_TEMP_SENSOR}");

                sb.AppendLine($"BeltSpeed={fdc.BELT_SPEED}");

                sb.AppendLine($"O2_PPM_Actual={fdc.O2_PPM_ACTUAL}");

                sb.AppendLine($"Fan_Speed1={fdc.FAN_SPEED1}");
                sb.AppendLine($"Fan_Speed2={fdc.FAN_SPEED2}");
                sb.AppendLine($"Fan_Speed3={fdc.FAN_SPEED3}");
                sb.AppendLine($"Fan_Speed4={fdc.FAN_SPEED4}");
                sb.AppendLine($"Fan_Speed5={fdc.FAN_SPEED5}");

                sb.AppendLine($"Zppm1={fdc.ZPPM1}");
                sb.AppendLine($"Zppm2={fdc.ZPPM2}");
                sb.AppendLine($"Zppm3={fdc.ZPPM3}");
                sb.AppendLine($"Zppm4={fdc.ZPPM4}");
                sb.AppendLine($"Zppm5={fdc.ZPPM5}");
                sb.AppendLine($"Zppm6={fdc.ZPPM6}");
                sb.AppendLine($"Zppm7={fdc.ZPPM7}");
                sb.AppendLine($"Zppm8={fdc.ZPPM8}");
                sb.AppendLine($"Zppm9={fdc.ZPPM9}");
                sb.AppendLine($"Zppm10={fdc.ZPPM10}");
                sb.AppendLine($"Zppm11={fdc.ZPPM11}");
                sb.AppendLine($"Zppm12={fdc.ZPPM12}");
                sb.AppendLine($"Zppm13={fdc.ZPPM13}");
                sb.AppendLine($"Zppm14={fdc.ZPPM14}");
                sb.AppendLine($"Zppm15={fdc.ZPPM15}");
                sb.AppendLine($"Zppm16={fdc.ZPPM16}");

                sb.AppendLine($"RTPM FRONT SENSOR1={fdc.RTPM_FRONT_SENSOR1}");
                sb.AppendLine($"RTPM FRONT SENSOR2={fdc.RTPM_FRONT_SENSOR2}");
                sb.AppendLine($"RTPM FRONT SENSOR3={fdc.RTPM_FRONT_SENSOR3}");
                sb.AppendLine($"RTPM FRONT SENSOR4={fdc.RTPM_FRONT_SENSOR4}");
                sb.AppendLine($"RTPM FRONT SENSOR5={fdc.RTPM_FRONT_SENSOR5}");
                sb.AppendLine($"RTPM FRONT SENSOR6={fdc.RTPM_FRONT_SENSOR6}");
                sb.AppendLine($"RTPM FRONT SENSOR7={fdc.RTPM_FRONT_SENSOR7}");
                sb.AppendLine($"RTPM FRONT SENSOR8={fdc.RTPM_FRONT_SENSOR8}");
                sb.AppendLine($"RTPM FRONT SENSOR9={fdc.RTPM_FRONT_SENSOR9}");
                sb.AppendLine($"RTPM FRONT SENSOR10={fdc.RTPM_FRONT_SENSOR10}");
                sb.AppendLine($"RTPM FRONT SENSOR11={fdc.RTPM_FRONT_SENSOR11}");
                sb.AppendLine($"RTPM FRONT SENSOR12={fdc.RTPM_FRONT_SENSOR12}");
                sb.AppendLine($"RTPM FRONT SENSOR13={fdc.RTPM_FRONT_SENSOR13}");
                sb.AppendLine($"RTPM FRONT SENSOR14={fdc.RTPM_FRONT_SENSOR14}");
                sb.AppendLine($"RTPM FRONT SENSOR15={fdc.RTPM_FRONT_SENSOR15}");
                sb.AppendLine($"RTPM FRONT SENSOR16={fdc.RTPM_FRONT_SENSOR16}");
                sb.AppendLine($"RTPM FRONT SENSOR17={fdc.RTPM_FRONT_SENSOR17}");
                sb.AppendLine($"RTPM FRONT SENSOR18={fdc.RTPM_FRONT_SENSOR18}");
                sb.AppendLine($"RTPM FRONT SENSOR19={fdc.RTPM_FRONT_SENSOR19}");
                sb.AppendLine($"RTPM FRONT SENSOR20={fdc.RTPM_FRONT_SENSOR20}");
                sb.AppendLine($"RTPM FRONT SENSOR21={fdc.RTPM_FRONT_SENSOR21}");
                sb.AppendLine($"RTPM FRONT SENSOR22={fdc.RTPM_FRONT_SENSOR22}");
                sb.AppendLine($"RTPM FRONT SENSOR23={fdc.RTPM_FRONT_SENSOR23}");
                sb.AppendLine($"RTPM FRONT SENSOR24={fdc.RTPM_FRONT_SENSOR24}");
                sb.AppendLine($"RTPM FRONT SENSOR25={fdc.RTPM_FRONT_SENSOR25}");
                sb.AppendLine($"RTPM FRONT SENSOR26={fdc.RTPM_FRONT_SENSOR26}");
                sb.AppendLine($"RTPM FRONT SENSOR27={fdc.RTPM_FRONT_SENSOR27}");
                sb.AppendLine($"RTPM FRONT SENSOR28={fdc.RTPM_FRONT_SENSOR28}");
                sb.AppendLine($"RTPM FRONT SENSOR29={fdc.RTPM_FRONT_SENSOR29}");
                sb.AppendLine($"RTPM FRONT SENSOR30={fdc.RTPM_FRONT_SENSOR30}");
                sb.AppendLine($"RTPM FRONT SENSOR31={fdc.RTPM_FRONT_SENSOR31}");
                sb.AppendLine($"RTPM FRONT SENSOR32={fdc.RTPM_FRONT_SENSOR32}");

                sb.AppendLine($"RTPM REAR SENSOR1={fdc.RTPM_REAR_SENSOR1}");
                sb.AppendLine($"RTPM REAR SENSOR2={fdc.RTPM_REAR_SENSOR2}");
                sb.AppendLine($"RTPM REAR SENSOR3={fdc.RTPM_REAR_SENSOR3}");
                sb.AppendLine($"RTPM REAR SENSOR4={fdc.RTPM_REAR_SENSOR4}");
                sb.AppendLine($"RTPM REAR SENSOR5={fdc.RTPM_REAR_SENSOR5}");
                sb.AppendLine($"RTPM REAR SENSOR6={fdc.RTPM_REAR_SENSOR6}");
                sb.AppendLine($"RTPM REAR SENSOR7={fdc.RTPM_REAR_SENSOR7}");
                sb.AppendLine($"RTPM REAR SENSOR8={fdc.RTPM_REAR_SENSOR8}");
                sb.AppendLine($"RTPM REAR SENSOR9={fdc.RTPM_REAR_SENSOR9}");
                sb.AppendLine($"RTPM REAR SENSOR10={fdc.RTPM_REAR_SENSOR10}");
                sb.AppendLine($"RTPM REAR SENSOR11={fdc.RTPM_REAR_SENSOR11}");
                sb.AppendLine($"RTPM REAR SENSOR12={fdc.RTPM_REAR_SENSOR12}");
                sb.AppendLine($"RTPM REAR SENSOR13={fdc.RTPM_REAR_SENSOR13}");
                sb.AppendLine($"RTPM REAR SENSOR14={fdc.RTPM_REAR_SENSOR14}");
                sb.AppendLine($"RTPM REAR SENSOR15={fdc.RTPM_REAR_SENSOR15}");
                sb.AppendLine($"RTPM REAR SENSOR16={fdc.RTPM_REAR_SENSOR16}");
                sb.AppendLine($"RTPM REAR SENSOR17={fdc.RTPM_REAR_SENSOR17}");
                sb.AppendLine($"RTPM REAR SENSOR18={fdc.RTPM_REAR_SENSOR18}");
                sb.AppendLine($"RTPM REAR SENSOR19={fdc.RTPM_REAR_SENSOR19}");
                sb.AppendLine($"RTPM REAR SENSOR20={fdc.RTPM_REAR_SENSOR20}");
                sb.AppendLine($"RTPM REAR SENSOR21={fdc.RTPM_REAR_SENSOR21}");
                sb.AppendLine($"RTPM REAR SENSOR22={fdc.RTPM_REAR_SENSOR22}");
                sb.AppendLine($"RTPM REAR SENSOR23={fdc.RTPM_REAR_SENSOR23}");
                sb.AppendLine($"RTPM REAR SENSOR24={fdc.RTPM_REAR_SENSOR24}");
                sb.AppendLine($"RTPM REAR SENSOR25={fdc.RTPM_REAR_SENSOR25}");
                sb.AppendLine($"RTPM REAR SENSOR26={fdc.RTPM_REAR_SENSOR26}");
                sb.AppendLine($"RTPM REAR SENSOR27={fdc.RTPM_REAR_SENSOR27}");
                sb.AppendLine($"RTPM REAR SENSOR28={fdc.RTPM_REAR_SENSOR28}");
                sb.AppendLine($"RTPM REAR SENSOR29={fdc.RTPM_REAR_SENSOR29}");
                sb.AppendLine($"RTPM REAR SENSOR30={fdc.RTPM_REAR_SENSOR30}");
                sb.AppendLine($"RTPM REAR SENSOR31={fdc.RTPM_REAR_SENSOR31}");
                sb.AppendLine($"RTPM REAR SENSOR32={fdc.RTPM_REAR_SENSOR32}");

                sb.AppendLine($"Soak Rising Slope LCL={fdc.SOAK_RISING_SLOPE_LCL}");
                sb.AppendLine($"Soak Rising Slope UCL={fdc.SOAK_RISING_SLOPE_UCL}");
                sb.AppendLine($"Soak Time LCL={fdc.SOAK_TIME_LCL}");
                sb.AppendLine($"Soak Time UCL={fdc.SOAK_TIME_UCL}");
                sb.AppendLine($"Max Rising Slope LCL={fdc.MAX_RISING_SLOPE_LCL}");
                sb.AppendLine($"Max Rising Slope UCL={fdc.MAX_RISING_SLOPE_UCL}");
                sb.AppendLine($"Reflow Time LCL={fdc.REFLOW_TIME_LCL}");
                sb.AppendLine($"Reflow Time UCL={fdc.REFLOW_TIME_UCL}");
                sb.AppendLine($"Peak Temp LCL={fdc.PEAK_TEMP_LCL}");
                sb.AppendLine($"Peak Temp UCL={fdc.PEAK_TEMP_UCL}");
                sb.AppendLine($"Max Falling Slope LCL={fdc.MAX_FALLING_SLOPE_LCL}");
                sb.AppendLine($"Max Falling Slope UCL={fdc.MAX_FALLING_SLOPE_UCL}");

                sb.AppendLine($"TC1 Soak Rising Slope={fdc.TC1_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC1 Soak Time={fdc.TC1_SOAK_TIME}");
                sb.AppendLine($"TC1 Max Rising Slope={fdc.TC1_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC1 Reflow Time={fdc.TC1_REFLOW_TIME}");
                sb.AppendLine($"TC1 Peak Temp={fdc.TC1_PEAK_TEMP}");
                sb.AppendLine($"TC1 Max Falling Slope={fdc.TC1_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC2 Soak Rising Slope={fdc.TC2_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC2 Soak Time={fdc.TC2_SOAK_TIME}");
                sb.AppendLine($"TC2 Max Rising Slope={fdc.TC2_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC2 Reflow Time={fdc.TC2_REFLOW_TIME}");
                sb.AppendLine($"TC2 Peak Temp={fdc.TC2_PEAK_TEMP}");
                sb.AppendLine($"TC2 Max Falling Slope={fdc.TC2_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC3 Soak Rising Slope={fdc.TC3_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC3 Soak Time={fdc.TC3_SOAK_TIME}");
                sb.AppendLine($"TC3 Max Rising Slope={fdc.TC3_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC3 Reflow Time={fdc.TC3_REFLOW_TIME}");
                sb.AppendLine($"TC3 Peak Temp={fdc.TC3_PEAK_TEMP}");
                sb.AppendLine($"TC3 Max Falling Slope={fdc.TC3_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC4 Soak Rising Slope={fdc.TC4_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC4 Soak Time={fdc.TC4_SOAK_TIME}");
                sb.AppendLine($"TC4 Max Rising Slope={fdc.TC4_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC4 Reflow Time={fdc.TC4_REFLOW_TIME}");
                sb.AppendLine($"TC4 Peak Temp={fdc.TC4_PEAK_TEMP}");
                sb.AppendLine($"TC4 Max Falling Slope={fdc.TC4_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC5 Soak Rising Slope={fdc.TC5_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC5 Soak Time={fdc.TC5_SOAK_TIME}");
                sb.AppendLine($"TC5 Max Rising Slope={fdc.TC5_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC5 Reflow Time={fdc.TC5_REFLOW_TIME}");
                sb.AppendLine($"TC5 Peak Temp={fdc.TC5_PEAK_TEMP}");
                sb.AppendLine($"TC5 Max Falling Slope={fdc.TC5_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC6 Soak Rising Slope={fdc.TC6_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC6 Soak Time={fdc.TC6_SOAK_TIME}");
                sb.AppendLine($"TC6 Max Rising Slope={fdc.TC6_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC6 Reflow Time={fdc.TC6_REFLOW_TIME}");
                sb.AppendLine($"TC6 Peak Temp={fdc.TC6_PEAK_TEMP}");
                sb.AppendLine($"TC6 Max Falling Slope={fdc.TC6_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC7 Soak Rising Slope={fdc.TC7_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC7 Soak Time={fdc.TC7_SOAK_TIME}");
                sb.AppendLine($"TC7 Max Rising Slope={fdc.TC7_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC7 Reflow Time={fdc.TC7_REFLOW_TIME}");
                sb.AppendLine($"TC7 Peak Temp={fdc.TC7_PEAK_TEMP}");
                sb.AppendLine($"TC7 Max Falling Slope={fdc.TC7_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC8 Soak Rising Slope={fdc.TC8_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC8 Soak Time={fdc.TC8_SOAK_TIME}");
                sb.AppendLine($"TC8 Max Rising Slope={fdc.TC8_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC8 Reflow Time={fdc.TC8_REFLOW_TIME}");
                sb.AppendLine($"TC8 Peak Temp={fdc.TC8_PEAK_TEMP}");
                sb.AppendLine($"TC8 Max Falling Slope={fdc.TC8_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC9 Soak Rising Slope={fdc.TC9_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC9 Soak Time={fdc.TC9_SOAK_TIME}");
                sb.AppendLine($"TC9 Max Rising Slope={fdc.TC9_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC9 Reflow Time={fdc.TC9_REFLOW_TIME}");
                sb.AppendLine($"TC9 Peak Temp={fdc.TC9_PEAK_TEMP}");
                sb.AppendLine($"TC9 Max Falling Slope={fdc.TC9_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC10 Soak Rising Slope={fdc.TC10_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC10 Soak Time={fdc.TC10_SOAK_TIME}");
                sb.AppendLine($"TC10 Max Rising Slope={fdc.TC10_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC10 Reflow Time={fdc.TC10_REFLOW_TIME}");
                sb.AppendLine($"TC10 Peak Temp={fdc.TC10_PEAK_TEMP}");
                sb.AppendLine($"TC10 Max Falling Slope={fdc.TC10_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC11 Soak Rising Slope={fdc.TC11_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC11 Soak Time={fdc.TC11_SOAK_TIME}");
                sb.AppendLine($"TC11 Max Rising Slope={fdc.TC11_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC11 Reflow Time={fdc.TC11_REFLOW_TIME}");
                sb.AppendLine($"TC11 Peak Temp={fdc.TC11_PEAK_TEMP}");
                sb.AppendLine($"TC11 Max Falling Slope={fdc.TC11_MAX_FALLING_SLOPE}");

                sb.AppendLine($"TC12 Soak Rising Slope={fdc.TC12_SOAK_RISING_SLOPE}");
                sb.AppendLine($"TC12 Soak Time={fdc.TC12_SOAK_TIME}");
                sb.AppendLine($"TC12 Max Rising Slope={fdc.TC12_MAX_RISING_SLOPE}");
                sb.AppendLine($"TC12 Reflow Time={fdc.TC12_REFLOW_TIME}");
                sb.AppendLine($"TC12 Peak Temp={fdc.TC12_PEAK_TEMP}");
                sb.AppendLine($"TC12 Max Falling Slope={fdc.TC12_MAX_FALLING_SLOPE}");

                sb.AppendLine($"N2 공급 압력={fdc.N2_PRESSURE}");
                sb.AppendLine($"FMS Flux 잔량 Limits 검출1={fdc.FRONT_FMS_FLUX_LIMITS_1}");
                sb.AppendLine($"FMS Flux 잔량 Limits 검출1={fdc.REAR_FMS_FLUX_LIMITS_1}");

                // SLDO 디렉토리에 저장.
                var fileName = $"{time:yyMMddHHmm}.ini";
                var filePath1 = Path.Combine(Settings.Get.FdcFileSaveDir, fileName);
                TFile.Overwrite(Encoding.UTF8, filePath1, sb.ToString());

                // LDO 디렉토리에 저장.
                var filePath2 = Path.Combine(@"C:\LDO", fileName);
                TFile.Overwrite(Encoding.UTF8, filePath2, sb.ToString());
            }
            catch (Exception ex)
            {
                Debugs.Get.SEWafer.Error(ex);
            }
        }

        private void InitializeFdcData()
        {
            _fdcData.CONVEYOR_SPEED_UNIT = _pv.CvsUnit;
            _fdcData.BLOWER_FAN_SPEED_UNIT = _pv.BmsUnit;
            _fdcData.O2_UNIT = _pv.AirUnit;

            _fdcData.FILE_NAME = Path.GetFileNameWithoutExtension(_pv.JobFileName);

            _fdcData.RECIPE_FILE_SAVED_FOLDER = Path.GetDirectoryName(_pv.JobFileName);
            _fdcData.RECIPE_FILE_NAME = _pv.JobFileName;

            if (_pv.CvsSvConverted != null && _pv.CvsSvConverted.Length > 0) _fdcData.CONVEYOR_SPEED_SET = $"{_pv.CvsSvConverted[0]}";
            if (_pv.CvwSvs != null && _pv.CvwSvs.Length > 0) _fdcData.CONVEYOR_WIDTH_SET = $"{_pv.CvwSvs[0]}";

            _fdcData.PCB_STOP_ERROR_DELAY_TIME = $"{_pv.D286PcbStopErrorCheckTime}";
            _fdcData.ONLY_COOL_FAN_1 = $"{_pv.SubFanTurnOff}";
            _fdcData.SMEMA_DELAY_TIME = $"{_pv.D260SmemaInterval}";
            _fdcData.N2_BLOCK_TIME = $"{_pv.D261N2BlockingTime}";

            _fdcData.O2_MODE = $"{_pv.AirMode}";
            _fdcData.O2_UNIT = $"{_pv.AirUnit}";
            _fdcData.O2_DENSITY_SET = $"{_pv.AirSv}";

            _fdcData.PSA_FLOWRATE_1 = $"{_pv.PresentSetting_PSA[0]}";
            _fdcData.PSA_FLOWRATE_2 = $"{_pv.PresentSetting_PSA[1]}";
            _fdcData.PSA_FLOWRATE_3 = $"{_pv.PresentSetting_PSA[2]}";
            _fdcData.PSA_O2 = $"{_pv.PresentSetting_PSA[3]}";
            _fdcData.PSA_SWING_TIME = $"{_pv.PresentSetting_PSA[4]}";

            _fdcData.SetSvInverters(_pv.BmsSv);

            _fdcData.SetSvTemp(_pv.TmpSv, _heatZoneCount, _entryZoneCount, _coolZoneCount, _exitZoneCount);
            _fdcData.SetSvTempLcl(_pv.TempErrorLowers, _heatZoneCount, _entryZoneCount, _coolZoneCount, _exitZoneCount);
            _fdcData.SetSvTempUcl(_pv.TempErrorUppers, _heatZoneCount, _entryZoneCount, _coolZoneCount, _exitZoneCount);

            // PV

            _fdcData.SetPvTemperatures(_pv.TmpPv, _heatZoneCount, _entryZoneCount, _coolZoneCount, _exitZoneCount);
            _fdcData.SetPvInverters(_pv.BmsPv);

            _fdcData.BELT_SPEED = $"{_pv.CvsPvConverted[0]}";
            _fdcData.O2_PPM_ACTUAL = $"{_pv.AirPv}";

            // RPPM

            _fdcData.SetRppmData(_rppm.PPM);

            // RTPM

            _fdcData.SetRtpmData(_rtpm);

            // etc.

            _fdcData.N2_PRESSURE = "";
            _fdcData.FRONT_FMS_FLUX_LIMITS_1 = "";
            _fdcData.REAR_FMS_FLUX_LIMITS_1 = "";
        }
    }
}
