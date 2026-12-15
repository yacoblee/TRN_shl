using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace SamsungCheonanAVP
{
    /// <summary>
    /// 삼성전자 천안 PLP AVP 공정.
    /// TRN3-A124S
    /// 로더와 TCP/IP 통신.
    /// ※ 1분 마다 FDC 파일을 저장한다.
    /// ※ FDC 파일이 90일 넘으면 삭제한다.
    /// </summary>
    public partial class MainProcess : IMainProcess
    {
        #region Events
        public event TEvent<string> ChangeRecipeRequested;

        protected virtual void OnChangeRecipeRequested(string recipeName)
        {
            ChangeRecipeRequested?.BeginInvoke(this, recipeName, new AsyncCallback((ar) =>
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
        private ToolStripLabel LblComState;
        private ToolStripMenuItem mnuMain;
        private ToolStripMenuItem mnuShowSetting;
        private ToolStripMenuItem mnuShowLog;

        private FdcData FdcData;
        private EcData EcData;
        private RecipeData RecipeData;

        private IRF irf;
        private HostSocket HostSocket;
        //private System.Timers.Timer FdcWriteTimer;
        private string[] RecipeList;
        private bool IsStandby;
        private int HeatZoneCount;
        private int EntryZoneCount;
        private int CoolZoneCount;
        private int ExitZoneCount;
        private Form ParentForm;
        private IPV PvData;
        private IRppmData RppmData;
        private IRtpmData RtpmData;
        private FileRemover FileRemover1;
        private FileRemover FileRemover2;
        private bool ConnectedWithLoader;
        private int EntryZoneIndex => HeatZoneCount;
        private int CoolZoneIndex => EntryZoneIndex + EntryZoneCount;
        private int ExitZoneIndex => CoolZoneIndex + CoolZoneCount;

        private AutoResetEvent AutoResetEventAskPermissionToCreateRecipe = new AutoResetEvent(false);
        private AutoResetEvent AutoResetEventAskPermissionToModifyRecipe = new AutoResetEvent(false);
        private AutoResetEvent AutoResetEventAskPermissionToDeleteRecipe = new AutoResetEvent(false);

        private bool? PermissionToCreateRecipe = null;
        private bool? PermissionToModifyRecipe = null;
        private bool? PermissionToDeleteRecipe = null;
        #endregion

        // >>> public #####################################################################

        public MainProcess(IRF irf, IPV pv, IRppmData rppm, IRtpmData rtpm)
        {
            Logs.Get.SeAvp.Info("Begin.");

            this.irf = irf;
            ParentForm = irf.MainForm;
            PvData = pv;
            RppmData = rppm;
            RtpmData = rtpm;

            FdcData = new FdcData();

            InitializeRfData();
            InitializeHostSocket();

            if (LblComState == null)
            {
                LblComState = new ToolStripLabel()
                {
                    Text = Langs.disconnected,
                    Font = new System.Drawing.Font("맑은 고딕", 15, System.Drawing.FontStyle.Bold),
                    AutoSize = true,
                    ForeColor = System.Drawing.Color.DarkGray,
                    BackColor = System.Drawing.Color.LightCoral,
                    Alignment = ToolStripItemAlignment.Left,
                };

                this.irf.AddToolStripLabel(LblComState);
            }
            if (mnuShowSetting == null)
            {
                mnuShowSetting = new ToolStripMenuItem(Langs.LoaderComSettings);
                mnuShowSetting.Click += MnuShowSetting_Click;
            }
            if (mnuShowLog == null)
            {
                mnuShowLog = new ToolStripMenuItem(Langs.ShowLog);
                mnuShowLog.Click += MnuShowLog_Click;
            }
            if (mnuMain == null)
            {
                mnuMain = new ToolStripMenuItem("AVP Options");
                mnuMain.DropDownItems.Add(mnuShowSetting);
                mnuMain.DropDownItems.Add(mnuShowLog);

                this.irf.AddMenu(mnuMain);
            }

            FileRemover1 = new FileRemover()
            {
                CheckCycleTime = 10 * 60000, // 10 minutes.
                FileRetentionPeriod = TimeSpan.FromDays(90), // 90 days
                RemovedDirectoryPath = Settings.Get.FdcFileSaveDir,
            };
            FileRemover1.Start();
            FileRemover2 = new FileRemover()
            {
                CheckCycleTime = 10 * 60000, // 10 minutes.
                FileRetentionPeriod = TimeSpan.FromDays(90), // 90 days
                RemovedDirectoryPath = @"C:\LDO",
            };
            FileRemover2.Start();
        }

        private void MnuShowLog_Click(object sender, EventArgs e)
        {
            try
            {
                Logs.Get.SeAvp.Info("The menu button to show the log is clicked.");
                Process.Start("baretail.exe", Logs.Get.SeAvp.GetLogFilePath());
            }
            catch (Exception ex)
            {
                Logs.Get.SeAvp.Error(ex);
            }
        }

        public void Dispose()
        {
            Logs.Get.SeAvp?.Info("End.");


            if (mnuMain != null)
            {
                irf.RemoveMenu(mnuMain);

                if (mnuShowSetting != null && mnuMain.DropDownItems.Contains(mnuShowSetting))
                    mnuMain.DropDownItems.Remove(mnuShowSetting);
                if (mnuShowLog != null && mnuMain.DropDownItems.Contains(mnuShowLog))
                    mnuMain.DropDownItems.Remove(mnuShowLog);

                mnuMain.Dispose();
                mnuMain = null;
            }
            if (mnuShowSetting != null)
            {
                mnuShowSetting.Click -= MnuShowSetting_Click;
                mnuShowSetting.Dispose();
                mnuShowSetting = null;
            }
            if (mnuShowLog != null)
            {
                mnuShowLog.Click -= MnuShowLog_Click;
                mnuShowLog.Dispose();
                mnuShowLog = null;
            }

            if (LblComState != null)
            {
                irf.RemoveMenu(mnuShowSetting);

                LblComState.Dispose();
                LblComState = null;
            }

            if (FileRemover1 != null)
            {
                FileRemover1.Dispose();
                FileRemover1 = null;
            }

            if (FileRemover2 != null)
            {
                FileRemover2.Dispose();
                FileRemover2 = null;
            }

            //if (FdcWriteTimer != null) {
            //    FdcWriteTimer.Stop();
            //    FdcWriteTimer.Elapsed -= FdcWriteTimer_Elapsed;
            //    FdcWriteTimer.Dispose();
            //    FdcWriteTimer = null;
            //}

            if (HostSocket != null)
            {
                HostSocket.Dispose();
                HostSocket = null;
            }

            DisposeRfData();
        }

        public void SendReplyRecipe(bool ok)
        {
            Logs.Get.SeAvp?.Info($"The recipe change has been requested. {ok}");
            HostSocket?.ReplyRecipe(ok);
        }

        public void InitializeParameters(JOB job, string[] recipeList, bool standby)
        {
            Logs.Get.SeAvp?.Info($"Initializing. {RecipeList.ToJson()}\r\n{standby}");
            HeatZoneCount = PvData.HeatZoneCount * 2;
            EntryZoneCount = PvData.EntrZoneCount;
            CoolZoneCount = PvData.CoolZoneCount;
            ExitZoneCount = PvData.ExitZoneCount;

            RecipeList = recipeList;

            IsStandby = standby;

            InitializeFdcData();
            InitializeEcData();

            HostSocket.Start();

            if (IsStandby)
            {
                HostSocket?.SendStandby();
            }
        }

        public void SendStandby()
        {
            IsStandby = true;
            HostSocket?.SendStandby();
        }

        public async Task<bool?> AskPermissionToCreateRecipe(JOB jobData)
        {
            Logs.Get.SeAvp?.Info($"Start to ask a permission to create a recipe : {jobData.ToJson()}");
            AutoResetEventAskPermissionToCreateRecipe.Reset();
            await Task.Run(() =>
            {
                var recipeData = new RecipeData(jobData, irf);
                // todo : a메시지를 보내고 응답이 없으면 3번 리트라이하고 에러를 출력해야 한다.
                HostSocket?.SendRecipeCreateReq(recipeData);

                AutoResetEventAskPermissionToCreateRecipe.WaitOne();
            });

            return PermissionToCreateRecipe;
        }

        public async Task<bool?> AskPermissionToModifyRecipe(JOB jobData)
        {
            Logs.Get.SeAvp?.Info($"start to ask a permission to modify a recipe : {jobData.ToJson()}");
            AutoResetEventAskPermissionToModifyRecipe.Reset();
            await Task.Run(() =>
            {
                var recipeData = new RecipeData(jobData, irf);
                HostSocket?.SendRecipeModifyReq(recipeData);

                AutoResetEventAskPermissionToModifyRecipe.WaitOne();
            });
            return PermissionToModifyRecipe;
        }

        public async Task<bool?> AskPermissionToDeleteRecipe(JOB jobData)
        {
            Logs.Get.SeAvp?.Info($"start to ask a permission to delete a recipe : {jobData.ToJson()}");
            AutoResetEventAskPermissionToDeleteRecipe.Reset();
            await Task.Run(() =>
            {
                var recipeData = new RecipeData(jobData, irf);
                HostSocket?.SendRecipeDeleteReq(recipeData);

                AutoResetEventAskPermissionToDeleteRecipe.WaitOne();
            });

            return PermissionToDeleteRecipe;
        }

        // <<< public #####################################################################

        private void InitializeFdcData()
        {
            Logs.Get.SeAvp?.Info("Initialize FDC data.");
            FdcData = new FdcData();
            FdcData.SetPvTemperatures(PvData.TmpPv, HeatZoneCount, EntryZoneCount, CoolZoneCount, ExitZoneCount);
            FdcData.SetPvInverters(PvData.BmsPv);

            FdcData.BELT_SPEED = $"{PvData.CvsPvConverted[0]}";
            FdcData.O2_PPM_ACTUAL = $"{PvData.AirPv}";

            // RPPM

            FdcData.SetRppmData(RppmData.PPM);

            // RTPM

            FdcData.SetRtpmData(RtpmData);

            // etc.

            FdcData.N2_PRESSURE = "";
            FdcData.FRONT_FMS_FLUX_LIMITS_1 = "";
        }

        private void InitializeEcData()
        {
            Logs.Get.SeAvp?.Info("Initialize EC data.");
            EcData = new EcData(irf);

        }

        private void MnuShowSetting_Click(object sender, EventArgs e)
        {
            Logs.Get.SeAvp?.Info("The menu button to show the settings is clicked.");
            var dlg = new SettingForm();
            dlg.Show();
        }

        #region 로더(코리아테크노)와 통신을 한다.

        private void InitializeHostSocket()
        {
            if (HostSocket == null)
            {
                Logs.Get.SeAvp?.Info("intialize socket.");
                HostSocket = new HostSocket(irf.MainForm);
                HostSocket.Connected += HostSocket_Connected;
                HostSocket.Received += HostSocket_Received;
                HostSocket.Sent += HostSocket_Sent;
                HostSocket.ChangeRecipe += HostSocket_ChangeRecipe;
                HostSocket.RequestFdcData += HostSocket_RequestFdcData;
                HostSocket.RequestRecipeList += HostSocket_RequestRecipeList;
                HostSocket.CurRecipeNameReceived += HostSocket_CurRecipeNameReceived;
                HostSocket.RecipeParaValueListReceived += HostSocket_RecipeParaValueListReceived;
                HostSocket.RecipeCreateAckReceived += HostSocket_RecipeCreateAckReceived;
                HostSocket.RecipeModifyAckReceived += HostSocket_RecipeModifyAckReceived;
                HostSocket.RecipeDeleteAckReceived += HostSocket_RecipeDeleteAckReceived;
                HostSocket.EcParaValueListReceived += HostSocket_EcParaValueListReceived;
                HostSocket.RetryMessageFailed += HostSocket_RetryMessageFailed;
            }
        }

        private void HostSocket_RetryMessageFailed(object s, string msgName)
        {
            Logs.Get.SeAvp?.Info($"Message name failed to retry : {msgName}");

            switch (msgName)
            {
                case "RecipeCreateReq":
                {
                    PermissionToCreateRecipe = null;
                    AutoResetEventAskPermissionToCreateRecipe.Set();
                }
                break;
                case "RecipeModifyReq":
                {
                    PermissionToModifyRecipe = null;
                    AutoResetEventAskPermissionToModifyRecipe.Set();
                }
                break;
                case "RecipeDeleteReq":
                {
                    PermissionToDeleteRecipe = null;
                    AutoResetEventAskPermissionToDeleteRecipe.Set();
                }
                break;

                case "Standby":
                {
                }
                break;
                case "EcModifyRequest":
                {
                }
                break;
            }


        }

        private void HostSocket_Connected(object s, bool connected)
        {
            Logs.Get.SeAvp?.Info($"Socket is connected : {connected}");
            if (ParentForm?.InvokeRequired == true)
            {
                ParentForm?.Invoke(new TEvent<bool>(HostSocket_Connected), s, connected);
            }
            else
            {
                if (LblComState == null)
                    return;


                if (ConnectedWithLoader != connected)
                {
                    ConnectedWithLoader = connected;
                    if (connected)
                    {
                        LblComState.Text = Langs.connected;
                        LblComState.ForeColor = System.Drawing.Color.WhiteSmoke;
                        LblComState.BackColor = System.Drawing.Color.SteelBlue;
                    }
                    else
                    {
                        LblComState.Text = Langs.disconnected;
                        LblComState.ForeColor = System.Drawing.Color.DarkGray;
                        LblComState.BackColor = System.Drawing.Color.LightCoral;
                    }

                    //Logs.Get.DebugSEAVP?.Info($"Connected = {connected}");
                }
            }
        }

        private void HostSocket_Received(object s, string msg)
        {
            Logs.Get.SeAvp?.Info($"Received message : {msg.Replace("\\r\\n", "\r\n")}");
        }

        private void HostSocket_Sent(object s, string msg)
        {
            Logs.Get.SeAvp?.Info($"Sent message : {msg.Replace("\\r\\n", "\r\n")}");
        }

        private void HostSocket_ChangeRecipe(object s, string recipeName)
        {
            Logs.Get.SeAvp?.Info($"The change recipe is requested : {recipeName}");
            OnChangeRecipeRequested(recipeName);
        }

        private void HostSocket_RequestFdcData(object s, params object[] e)
        {
            Logs.Get.SeAvp?.Info($"The FDC data has been requested.");
            if (e?.Length > 0)
            {
                if (e[0] is DateTime time)
                {
                    var day = time.ToString("ddd", System.Globalization.CultureInfo.CreateSpecificCulture("en-US"));
                    var month = time.ToString("MMM", System.Globalization.CultureInfo.CreateSpecificCulture("en-US"));

                    FdcData.DATE_AND_TIME = $"{day} {month} {time:dd yyyy HH:mm:ss}"; // Fri Sep 15 2020 13:55:49
                    HostSocket?.ReplyFdcReq(FdcData);

                    //WriteFdcFile(time, Settings.Get.FdcFileSaveDir, FdcData);
                }
            }
        }

        private void HostSocket_RequestRecipeList(object s, params object[] e)
        {
            Logs.Get.SeAvp?.Info($"The recipe list has been requested.");
            RecipeList = irf.Pv.JobNames;
            HostSocket?.ReplyRecipeList(RecipeList);
        }

        private void HostSocket_CurRecipeNameReceived(object s, params object[] e)
        {
            Logs.Get.SeAvp?.Info($"The current recipe name has been requested.");
            HostSocket?.ReplyCurRecipeName(irf.Pv.JobNameNoExt);
        }

        private void HostSocket_RecipeParaValueListReceived(object s, string recipeNameNoExt)
        {
            Logs.Get.SeAvp?.Info($"The recipe values have been requested. {recipeNameNoExt}");
            if (recipeNameNoExt.IsNullOrEmpty())
            {
                MsgBox2.Show(irf.MainForm, "Loader Communication Error", "레시피 파라미터 요청 메시지에서 레시피 이름이 없습니다. 확인해주십시요.", TsmLangs.OK);
                return;
            }
            var jobFilePath = irf.Pref2.GetJobFilePath(recipeNameNoExt.GetFileNameNoExt());
            var recipeData = new RecipeData(JOB.LoadJob(jobFilePath), irf);
            HostSocket?.ReplyRecipeParaValueList(recipeData);
        }

        private void HostSocket_RecipeCreateAckReceived(object s, bool isAck)
        {
            Logs.Get.SeAvp?.Info($"The recipe create ack has been received. {isAck}");
            // 메시지를 잘 받았다는 응답.
            HostSocket?.ReplyRecipeCreateAck();

            PermissionToCreateRecipe = isAck;

            AutoResetEventAskPermissionToCreateRecipe.Set();
        }

        private void HostSocket_RecipeModifyAckReceived(object s, bool isAck)
        {
            Logs.Get.SeAvp?.Info($"The recipe modify ack has been received. {isAck}");
            // 메시지를 잘 받았다는 응답.
            HostSocket?.ReplyRecipeModifyAck();

            PermissionToModifyRecipe = isAck;

            AutoResetEventAskPermissionToModifyRecipe.Set();
        }

        // 레시피 삭제를 진행할지 말지에 대한 응답이다.
        private void HostSocket_RecipeDeleteAckReceived(object s, bool isAck)
        {
            Logs.Get.SeAvp?.Info($"The recipe delete ack has been received. {isAck}");
            // 메시지를 잘 받았다는 응답.
            HostSocket?.ReplyRecipeDeleteAck();

            PermissionToDeleteRecipe = isAck;

            AutoResetEventAskPermissionToDeleteRecipe.Set();
        }

        private void HostSocket_EcParaValueListReceived(object s, params object[] e)
        {
            Logs.Get.SeAvp?.Info($"The EC values has been requested.");
            var ecList = new EcData(irf);
            HostSocket?.ReplyEcParaValueList(ecList);
        }

        #endregion

        #region Update FdcData
        private void DisposeRfData()
        {
            irf.GlobalLanguageChanged -= RfData_GlobalLanguageChanged;
            irf.JobListChanged -= RfData_JobListChanged;
            irf.JobFileSelected -= RfData_JobFileSelected;
            irf.StandbyChanged -= RfData_EQ_StandbyChanged;

            irf.CvsUnitChanged -= RfData_SV_CVS_UnitChanged;
            irf.CvsSvChanged -= RfData_SV_CVS_ValueChanged;
            irf.CvsLclChanged -= RfData_SvCvsLowerLimitChanged;
            irf.CvsUclChanged -= RfData_SvCvsUpperLimitChanged;

            irf.CvwLclChanged -= RfData_SvCvwLowerLimitChanged;
            irf.CvwUclChanged -= RfData_SvCvwUpperLimitChanged;

            irf.AirUnitChanged -= RfData_SV_AIR_UnitChanged;
            irf.BmsUnitChanged -= RfData_SV_BMS_UnitChanged;
            irf.AirLclChanged -= RfData_SvPpmLowerLimitChanged;
            irf.AirUclChanged -= RfData_SvPpmUpperLimitChanged;

            irf.TmpSvChanged -= RfData_SV_TMP_ValueChanged;
            irf.BmsSvChanged -= RfData_SV_BMS_ValueChanged;
            irf.AirSvChanged -= RfData_SV_PPM_ValueChanged;

            irf.BmsLclChanged -= RfData_SvBmsLowerLimitChanged;
            irf.BmsUclChanged -= RfData_SvBmsUpperLimitChanged;

            irf.SV_HeatZoneCountChanged -= RfData_SV_HeatZoneNo_Changed;
            irf.SV_EntrZoneCountChanged -= RfData_SV_EntrZoneNo_Changed;
            irf.SV_CoolZoneCountChanged -= RfData_SV_CoolZoneNo_Changed;
            irf.SV_ExitZoneCountChanged -= RfData_SV_ExitZoneCountChanged;

            irf.TmpPvChanged -= RfData_PV_TMP_ValueChanged;
            irf.CvsPvChanged -= RfData_PV_CVS_ValueChanged;
            irf.AirPvChanged -= RfData_PV_PPM_ValueChanged;
            irf.BmsPvChanged -= RfData_PV_BMS_ValueChanged;

            irf.AirModeChanged -= RfData_AirModeChanged;
            irf.CvsUnitChanged -= RfData_CvsUnitChanged;
            irf.CvwUnitChanged -= RfData_CvwUnitChanged;

            // rppm

            irf.RppmPvChanged -= RfData_RPPM_PV_PPM_ValueChanged;

            // rtpm

            irf.RtpmSensorChanged -= RfData_RTPM_SensorChanged;

            irf.RtpmRcp1stSoakSlopeValueChanged -= RfData_RTPM_SV_1stSoak_SLP_ValueChanged;
            irf.RtpmRcpPreHeatTimeValueChanged -= RfData_RTPM_SV_PreHeat_TIM_ValueChanged;
            irf.RtpmRcp2ndSoakSlopeValueChanged -= RfData_RTPM_SV_2ndSoak_SLP_ValueChanged;
            irf.RtpmRcpReflowTimeValueChanged -= RfData_RTPM_SV_Reflow__TIM_ValueChanged;
            irf.RtpmRcpPeakTmpTempValueChanged -= RfData_RTPM_SV_PeakTmp_TMP_ValueChanged;
            irf.RtpmRcpCoolingSlopeValueChanged -= RfData_RTPM_SV_Cooling_SLP_ValueChanged;

            irf.RtpmPvPreheat_SlopeValueChanged -= RfData_RtpmPv1stSoakSlopeValueChanged;
            irf.RtpmPvSoaking_TimeValueChanged -= RfData_RtpmPvPreHeatTimeValueChanged;
            irf.RtpmPvRampUp_SlopeValueChanged -= RfData_RtpmPv2ndSoakSlopeValueChanged;
            irf.RtpmPvReflow_TimeValueChanged -= RfData_RtpmPvReflowTimeValueChanged;
            irf.RtpmPvPeakTmp_TempValueChanged -= RfData_RtpmPvPeakTmpTempValueChanged;
            irf.RtpmPvCooling_SlopeValueChanged -= RfData_RtpmPvCoolingSlopeValueChanged;

            irf.PsaFlowrateChanged -= RfData_SvPsaFlowrateChanged;
            irf.TmpErrorLclChanged -= RfData_SvTempErrorLowersChanged;
            irf.TmpErrorUclChanged -= RfData_SvTempErrorUppersChanged;
        }

        private void InitializeRfData()
        {
            irf.GlobalLanguageChanged += RfData_GlobalLanguageChanged;
            irf.JobListChanged += RfData_JobListChanged;
            irf.JobFileSelected += RfData_JobFileSelected;
            irf.StandbyChanged += RfData_EQ_StandbyChanged;

            irf.CvsUnitChanged += RfData_SV_CVS_UnitChanged;
            irf.CvsSvChanged += RfData_SV_CVS_ValueChanged;
            irf.CvsLclChanged += RfData_SvCvsLowerLimitChanged;
            irf.CvsUclChanged += RfData_SvCvsUpperLimitChanged;

            irf.CvwLclChanged += RfData_SvCvwLowerLimitChanged;
            irf.CvwUclChanged += RfData_SvCvwUpperLimitChanged;

            irf.AirUnitChanged += RfData_SV_AIR_UnitChanged;
            irf.BmsUnitChanged += RfData_SV_BMS_UnitChanged;
            irf.AirLclChanged += RfData_SvPpmLowerLimitChanged;
            irf.AirUclChanged += RfData_SvPpmUpperLimitChanged;

            irf.TmpSvChanged += RfData_SV_TMP_ValueChanged;
            irf.BmsSvChanged += RfData_SV_BMS_ValueChanged;
            irf.AirSvChanged += RfData_SV_PPM_ValueChanged;

            irf.BmsLclChanged += RfData_SvBmsLowerLimitChanged;
            irf.BmsUclChanged += RfData_SvBmsUpperLimitChanged;

            irf.SV_HeatZoneCountChanged += RfData_SV_HeatZoneNo_Changed;
            irf.SV_EntrZoneCountChanged += RfData_SV_EntrZoneNo_Changed;
            irf.SV_CoolZoneCountChanged += RfData_SV_CoolZoneNo_Changed;
            irf.SV_ExitZoneCountChanged += RfData_SV_ExitZoneCountChanged;

            irf.TmpPvChanged += RfData_PV_TMP_ValueChanged;
            irf.CvsPvChanged += RfData_PV_CVS_ValueChanged;
            irf.AirPvChanged += RfData_PV_PPM_ValueChanged;
            irf.BmsPvChanged += RfData_PV_BMS_ValueChanged;

            irf.AirModeChanged += RfData_AirModeChanged;
            irf.CvsUnitChanged += RfData_CvsUnitChanged;
            irf.CvwUnitChanged += RfData_CvwUnitChanged;

            // rppm

            irf.RppmPvChanged += RfData_RPPM_PV_PPM_ValueChanged;

            // rtpm

            irf.RtpmSensorChanged += RfData_RTPM_SensorChanged;

            irf.RtpmRcp1stSoakSlopeValueChanged += RfData_RTPM_SV_1stSoak_SLP_ValueChanged;
            irf.RtpmRcpPreHeatTimeValueChanged += RfData_RTPM_SV_PreHeat_TIM_ValueChanged;
            irf.RtpmRcp2ndSoakSlopeValueChanged += RfData_RTPM_SV_2ndSoak_SLP_ValueChanged;
            irf.RtpmRcpReflowTimeValueChanged += RfData_RTPM_SV_Reflow__TIM_ValueChanged;
            irf.RtpmRcpPeakTmpTempValueChanged += RfData_RTPM_SV_PeakTmp_TMP_ValueChanged;
            irf.RtpmRcpCoolingSlopeValueChanged += RfData_RTPM_SV_Cooling_SLP_ValueChanged;

            irf.RtpmPvPreheat_SlopeValueChanged += RfData_RtpmPv1stSoakSlopeValueChanged;
            irf.RtpmPvSoaking_TimeValueChanged += RfData_RtpmPvPreHeatTimeValueChanged;
            irf.RtpmPvRampUp_SlopeValueChanged += RfData_RtpmPv2ndSoakSlopeValueChanged;
            irf.RtpmPvReflow_TimeValueChanged += RfData_RtpmPvReflowTimeValueChanged;
            irf.RtpmPvPeakTmp_TempValueChanged += RfData_RtpmPvPeakTmpTempValueChanged;
            irf.RtpmPvCooling_SlopeValueChanged += RfData_RtpmPvCoolingSlopeValueChanged;

            irf.PsaFlowrateChanged += RfData_SvPsaFlowrateChanged;
            irf.TmpErrorLclChanged += RfData_SvTempErrorLowersChanged;
            irf.TmpErrorUclChanged += RfData_SvTempErrorUppersChanged;
        }

        private void RfData_CvwUnitChanged(object s, string cvwUnit)
        {

        }

        private void RfData_CvsUnitChanged(object s, string cvsUnit)
        {
        }

        private void RfData_AirModeChanged(object s, string airMode)
        {
            EcData.O2_MODE = airMode;
            HostSocket?.SendEcModifyRequest(EcData);
        }

        private void RfData_JobFileSelected(object s, string filePath)
        {
            EcData.RECIPE_FILE_SAVED_FOLDER = filePath.GetDirName();
            HostSocket?.SendEcModifyRequest(EcData);
        }

        private void RfData_SvPsaFlowrateChanged(object s, float[] value)
        {
            if (value == null || value.Length != 5)
                return;

            //FdcData.PSA_FLOWRATE_1 = $"{value[0]}";
            //FdcData.PSA_FLOWRATE_2 = $"{value[1]}";
            //FdcData.PSA_FLOWRATE_3 = $"{value[2]}";
            //FdcData.PSA_O2 = $"{value[3]}";
            //FdcData.PSA_SWING_TIME = $"{value[4]}";
        }

        private void RfData_SvTempErrorUppersChanged(object s, float[] value)
        {
            EcData.SetSvTempUcl(value, HeatZoneCount, EntryZoneCount, CoolZoneCount, ExitZoneCount);
            HostSocket?.SendEcModifyRequest(EcData);
        }

        private void RfData_SvTempErrorLowersChanged(object s, float[] value)
        {
            EcData.SetSvTempLcl(value, HeatZoneCount, EntryZoneCount, CoolZoneCount, ExitZoneCount);
            HostSocket?.SendEcModifyRequest(EcData);
        }

        private void RfData_SV_PPM_ValueChanged(object s, float pre, float value)
        {
            //FdcData.O2_DENSITY_SET = $"{value}";
        }

        private void RfData_SV_CVS_ValueChanged(object s, int index, float pre, float value)
        {
        }

        private void RfData_SV_BMS_ValueChanged(object s, int index, float pre, float value)
        {
            switch (index)
            {
                case 0: EcData.BLOWER_FAN_SPEED_SET_1 = $"{value}"; break;
                case 1: EcData.BLOWER_FAN_SPEED_SET_2 = $"{value}"; break;
                case 2: EcData.BLOWER_FAN_SPEED_SET_3 = $"{value}"; break;
                case 3: EcData.BLOWER_FAN_SPEED_SET_4 = $"{value}"; break;
                case 4: EcData.BLOWER_FAN_SPEED_SET_5 = $"{value}"; break;
            }
            HostSocket?.SendEcModifyRequest(EcData);
        }

        private void RfData_SV_TMP_ValueChanged(object s, int index, float pre, float value)
        {
            if (EntryZoneIndex <= index && index < EntryZoneIndex + EntryZoneCount)
            {
                EcData.ENTRY_HEATER_TEMP_SET = $"{value}";
                HostSocket?.SendEcModifyRequest(EcData);
            }
        }

        private void RfData_FmsFluxLimitsChanged(object s, decimal lcl, decimal ucl)
        {
            FdcData.FRONT_FMS_FLUX_LIMITS_1 = $"{lcl}";
            //FdcData.REAR_FMS_FLUX_LIMITS_1 = $"{ucl}";
        }

        private void RfData_N2PressureChanged(object s, decimal value)
        {
            FdcData.N2_PRESSURE = $"{value}";
        }

        private void RfData_RtpmPvCoolingSlopeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: FdcData.TC1_MAX_FALLING_SLOPE = $"{value}"; break;
                case 01: FdcData.TC2_MAX_FALLING_SLOPE = $"{value}"; break;
                case 02: FdcData.TC3_MAX_FALLING_SLOPE = $"{value}"; break;
                case 03: FdcData.TC4_MAX_FALLING_SLOPE = $"{value}"; break;
                case 04: FdcData.TC5_MAX_FALLING_SLOPE = $"{value}"; break;
                case 05: FdcData.TC6_MAX_FALLING_SLOPE = $"{value}"; break;
                case 06: FdcData.TC7_MAX_FALLING_SLOPE = $"{value}"; break;
                case 07: FdcData.TC8_MAX_FALLING_SLOPE = $"{value}"; break;
                case 08: FdcData.TC9_MAX_FALLING_SLOPE = $"{value}"; break;
                    //case 09: FdcData.TC10_MAX_FALLING_SLOPE = $"{value}"; break;
                    //case 10: FdcData.TC11_MAX_FALLING_SLOPE = $"{value}"; break;
                    //case 11: FdcData.TC12_MAX_FALLING_SLOPE = $"{value}"; break;
            }
        }

        private void RfData_RtpmPvPeakTmpTempValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: FdcData.TC1_PEAK_TEMP = $"{value}"; break;
                case 01: FdcData.TC2_PEAK_TEMP = $"{value}"; break;
                case 02: FdcData.TC3_PEAK_TEMP = $"{value}"; break;
                case 03: FdcData.TC4_PEAK_TEMP = $"{value}"; break;
                case 04: FdcData.TC5_PEAK_TEMP = $"{value}"; break;
                case 05: FdcData.TC6_PEAK_TEMP = $"{value}"; break;
                case 06: FdcData.TC7_PEAK_TEMP = $"{value}"; break;
                case 07: FdcData.TC8_PEAK_TEMP = $"{value}"; break;
                case 08: FdcData.TC9_PEAK_TEMP = $"{value}"; break;
                    //case 09: FdcData.TC10_PEAK_TEMP = $"{value}"; break;
                    //case 10: FdcData.TC11_PEAK_TEMP = $"{value}"; break;
                    //case 11: FdcData.TC12_PEAK_TEMP = $"{value}"; break;
            }
        }

        private void RfData_RtpmPvReflowTimeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: FdcData.TC1_REFLOW_TIME = $"{value}"; break;
                case 01: FdcData.TC2_REFLOW_TIME = $"{value}"; break;
                case 02: FdcData.TC3_REFLOW_TIME = $"{value}"; break;
                case 03: FdcData.TC4_REFLOW_TIME = $"{value}"; break;
                case 04: FdcData.TC5_REFLOW_TIME = $"{value}"; break;
                case 05: FdcData.TC6_REFLOW_TIME = $"{value}"; break;
                case 06: FdcData.TC7_REFLOW_TIME = $"{value}"; break;
                case 07: FdcData.TC8_REFLOW_TIME = $"{value}"; break;
                case 08: FdcData.TC9_REFLOW_TIME = $"{value}"; break;
                    //case 09: FdcData.TC10_REFLOW_TIME = $"{value}"; break;
                    //case 10: FdcData.TC11_REFLOW_TIME = $"{value}"; break;
                    //case 11: FdcData.TC12_REFLOW_TIME = $"{value}"; break;
            }
        }

        private void RfData_RtpmPv2ndSoakSlopeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: FdcData.TC1_MAX_RISING_SLOPE = $"{value}"; break;
                case 01: FdcData.TC2_MAX_RISING_SLOPE = $"{value}"; break;
                case 02: FdcData.TC3_MAX_RISING_SLOPE = $"{value}"; break;
                case 03: FdcData.TC4_MAX_RISING_SLOPE = $"{value}"; break;
                case 04: FdcData.TC5_MAX_RISING_SLOPE = $"{value}"; break;
                case 05: FdcData.TC6_MAX_RISING_SLOPE = $"{value}"; break;
                case 06: FdcData.TC7_MAX_RISING_SLOPE = $"{value}"; break;
                case 07: FdcData.TC8_MAX_RISING_SLOPE = $"{value}"; break;
                case 08: FdcData.TC9_MAX_RISING_SLOPE = $"{value}"; break;
                    //case 09: FdcData.TC10_MAX_RISING_SLOPE = $"{value}"; break;
                    //case 10: FdcData.TC11_MAX_RISING_SLOPE = $"{value}"; break;
                    //case 11: FdcData.TC12_MAX_RISING_SLOPE = $"{value}"; break;
            }
        }

        private void RfData_RtpmPvPreHeatTimeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: FdcData.TC1_SOAK_TIME = $"{value}"; break;
                case 01: FdcData.TC2_SOAK_TIME = $"{value}"; break;
                case 02: FdcData.TC3_SOAK_TIME = $"{value}"; break;
                case 03: FdcData.TC4_SOAK_TIME = $"{value}"; break;
                case 04: FdcData.TC5_SOAK_TIME = $"{value}"; break;
                case 05: FdcData.TC6_SOAK_TIME = $"{value}"; break;
                case 06: FdcData.TC7_SOAK_TIME = $"{value}"; break;
                case 07: FdcData.TC8_SOAK_TIME = $"{value}"; break;
                case 08: FdcData.TC9_SOAK_TIME = $"{value}"; break;
                    //case 09: FdcData.TC10_SOAK_TIME = $"{value}"; break;
                    //case 10: FdcData.TC11_SOAK_TIME = $"{value}"; break;
                    //case 11: FdcData.TC12_SOAK_TIME = $"{value}"; break;
            }
        }

        private void RfData_RtpmPv1stSoakSlopeValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: FdcData.TC1_SOAK_RISING_SLOPE = $"{value}"; break;
                case 01: FdcData.TC2_SOAK_RISING_SLOPE = $"{value}"; break;
                case 02: FdcData.TC3_SOAK_RISING_SLOPE = $"{value}"; break;
                case 03: FdcData.TC4_SOAK_RISING_SLOPE = $"{value}"; break;
                case 04: FdcData.TC5_SOAK_RISING_SLOPE = $"{value}"; break;
                case 05: FdcData.TC6_SOAK_RISING_SLOPE = $"{value}"; break;
                case 06: FdcData.TC7_SOAK_RISING_SLOPE = $"{value}"; break;
                case 07: FdcData.TC8_SOAK_RISING_SLOPE = $"{value}"; break;
                case 08: FdcData.TC9_SOAK_RISING_SLOPE = $"{value}"; break;
                    //case 09: FdcData.TC10_SOAK_RISING_SLOPE = $"{value}"; break;
                    //case 10: FdcData.TC11_SOAK_RISING_SLOPE = $"{value}"; break;
                    //case 11: FdcData.TC12_SOAK_RISING_SLOPE = $"{value}"; break;
            }
        }

        private void RfData_RTPM_SV_Cooling_SLP_ValueChanged(object s, float lcl, float ucl)
        {
            //FdcData.MAX_FALLING_SLOPE_LCL = $"{lcl}";
            //FdcData.MAX_FALLING_SLOPE_UCL = $"{ucl}";
        }

        private void RfData_RTPM_SV_PeakTmp_TMP_ValueChanged(object s, float lcl, float ucl)
        {
            //FdcData.PEAK_TEMP_LCL = $"{lcl}";
            //FdcData.PEAK_TEMP_UCL = $"{ucl}";
        }

        private void RfData_RTPM_SV_Reflow__TIM_ValueChanged(object s, float lcl, float ucl)
        {
            //FdcData.REFLOW_TIME_LCL = $"{lcl}";
            //FdcData.REFLOW_TIME_UCL = $"{ucl}";
        }

        private void RfData_RTPM_SV_2ndSoak_SLP_ValueChanged(object s, float lcl, float ucl)
        {
            //FdcData.MAX_RISING_SLOPE_LCL = $"{lcl}";
            //FdcData.MAX_RISING_SLOPE_UCL = $"{ucl}";
        }

        private void RfData_RTPM_SV_PreHeat_TIM_ValueChanged(object s, float lcl, float ucl)
        {
            //FdcData.SOAK_TIME_LCL = $"{lcl}";
            //FdcData.SOAK_TIME_UCL = $"{ucl}";
        }

        private void RfData_RTPM_SV_1stSoak_SLP_ValueChanged(object s, float lcl, float ucl)
        {
            //FdcData.SOAK_RISING_SLOPE_LCL = $"{lcl}";
            //FdcData.SOAK_RISING_SLOPE_UCL = $"{ucl}";
        }

        private void RfData_RTPM_SensorChanged(object s, int index, float value)
        {
            var isFront = index % 2 == 0;
            var sensorIndex = index / 2;
            if (isFront)
            {
                switch (sensorIndex)
                {
                    case 00: FdcData.RTPM_FRONT_SENSOR1 = value.ToString("0.00"); break;
                    case 01: FdcData.RTPM_FRONT_SENSOR2 = value.ToString("0.00"); break;
                    case 02: FdcData.RTPM_FRONT_SENSOR3 = value.ToString("0.00"); break;
                    case 03: FdcData.RTPM_FRONT_SENSOR4 = value.ToString("0.00"); break;
                    case 04: FdcData.RTPM_FRONT_SENSOR5 = value.ToString("0.00"); break;
                    case 05: FdcData.RTPM_FRONT_SENSOR6 = value.ToString("0.00"); break;
                    case 06: FdcData.RTPM_FRONT_SENSOR7 = value.ToString("0.00"); break;
                    case 07: FdcData.RTPM_FRONT_SENSOR8 = value.ToString("0.00"); break;
                    case 08: FdcData.RTPM_FRONT_SENSOR9 = value.ToString("0.00"); break;
                    case 09: FdcData.RTPM_FRONT_SENSOR10 = value.ToString("0.00"); break;
                    case 10: FdcData.RTPM_FRONT_SENSOR11 = value.ToString("0.00"); break;
                    case 11: FdcData.RTPM_FRONT_SENSOR12 = value.ToString("0.00"); break;
                    case 12: FdcData.RTPM_FRONT_SENSOR13 = value.ToString("0.00"); break;
                    case 13: FdcData.RTPM_FRONT_SENSOR14 = value.ToString("0.00"); break;
                    case 14: FdcData.RTPM_FRONT_SENSOR15 = value.ToString("0.00"); break;
                    case 15: FdcData.RTPM_FRONT_SENSOR16 = value.ToString("0.00"); break;
                    case 16: FdcData.RTPM_FRONT_SENSOR17 = value.ToString("0.00"); break;
                    case 17: FdcData.RTPM_FRONT_SENSOR18 = value.ToString("0.00"); break;
                    case 18: FdcData.RTPM_FRONT_SENSOR19 = value.ToString("0.00"); break;
                    case 19: FdcData.RTPM_FRONT_SENSOR20 = value.ToString("0.00"); break;
                }
            }
            else
            {
                switch (sensorIndex)
                {
                    case 00: FdcData.RTPM_REAR_SENSOR1 = value.ToString("0.00"); break;
                    case 01: FdcData.RTPM_REAR_SENSOR2 = value.ToString("0.00"); break;
                    case 02: FdcData.RTPM_REAR_SENSOR3 = value.ToString("0.00"); break;
                    case 03: FdcData.RTPM_REAR_SENSOR4 = value.ToString("0.00"); break;
                    case 04: FdcData.RTPM_REAR_SENSOR5 = value.ToString("0.00"); break;
                    case 05: FdcData.RTPM_REAR_SENSOR6 = value.ToString("0.00"); break;
                    case 06: FdcData.RTPM_REAR_SENSOR7 = value.ToString("0.00"); break;
                    case 07: FdcData.RTPM_REAR_SENSOR8 = value.ToString("0.00"); break;
                    case 08: FdcData.RTPM_REAR_SENSOR9 = value.ToString("0.00"); break;
                    case 09: FdcData.RTPM_REAR_SENSOR10 = value.ToString("0.00"); break;
                    case 10: FdcData.RTPM_REAR_SENSOR11 = value.ToString("0.00"); break;
                    case 11: FdcData.RTPM_REAR_SENSOR12 = value.ToString("0.00"); break;
                    case 12: FdcData.RTPM_REAR_SENSOR13 = value.ToString("0.00"); break;
                    case 13: FdcData.RTPM_REAR_SENSOR14 = value.ToString("0.00"); break;
                    case 14: FdcData.RTPM_REAR_SENSOR15 = value.ToString("0.00"); break;
                    case 15: FdcData.RTPM_REAR_SENSOR16 = value.ToString("0.00"); break;
                    case 16: FdcData.RTPM_REAR_SENSOR17 = value.ToString("0.00"); break;
                    case 17: FdcData.RTPM_REAR_SENSOR18 = value.ToString("0.00"); break;
                    case 18: FdcData.RTPM_REAR_SENSOR19 = value.ToString("0.00"); break;
                    case 19: FdcData.RTPM_REAR_SENSOR20 = value.ToString("0.00"); break;
                }
            }
        }

        private void RfData_RPPM_PV_PPM_ValueChanged(object s, int index, float value)
        {
            switch (index)
            {
                case 00: FdcData.ZPPM1 = $"{value}"; break;
                case 01: FdcData.ZPPM2 = $"{value}"; break;
                case 02: FdcData.ZPPM3 = $"{value}"; break;
                case 03: FdcData.ZPPM4 = $"{value}"; break;
                case 04: FdcData.ZPPM5 = $"{value}"; break;
                case 05: FdcData.ZPPM6 = $"{value}"; break;
                case 06: FdcData.ZPPM7 = $"{value}"; break;
                case 07: FdcData.ZPPM8 = $"{value}"; break;
                case 08: FdcData.ZPPM9 = $"{value}"; break;
                case 09: FdcData.ZPPM10 = $"{value}"; break;
                case 10: FdcData.ZPPM11 = $"{value}"; break;
                case 11: FdcData.ZPPM12 = $"{value}"; break;
                case 12: FdcData.ZPPM13 = $"{value}"; break;
                case 13: FdcData.ZPPM14 = $"{value}"; break;
                case 14: FdcData.ZPPM15 = $"{value}"; break;
                case 15: FdcData.ZPPM16 = $"{value}"; break;
            }
        }

        private void RfData_PV_BMS_ValueChanged(object s, int index, float pre, float value)
        {
            switch (index)
            {
                case 0: FdcData.FAN_SPEED1 = $"{value}"; break;
                case 1: FdcData.FAN_SPEED2 = $"{value}"; break;
                case 2: FdcData.FAN_SPEED3 = $"{value}"; break;
                case 3: FdcData.FAN_SPEED4 = $"{value}"; break;
                case 4: FdcData.FAN_SPEED5 = $"{value}"; break;
            }
        }

        private void RfData_PV_PPM_ValueChanged(object s, float pre, float value)
        {
            FdcData.O2_PPM_ACTUAL = $"{value}";
        }

        private void RfData_PV_CVS_ValueChanged(object s, int index, float pre, float value)
        {
            if (index == 0)
                FdcData.BELT_SPEED = $"{value}";
        }

        private void RfData_SvBmsUpperLimitChanged(object s, decimal t1)
        {
            //FdcData.BLOWER_FAN_SPEED_UCL_1 = $"{t1}";
            //FdcData.BLOWER_FAN_SPEED_UCL_2 = $"{t1}";
            //FdcData.BLOWER_FAN_SPEED_UCL_3 = $"{t1}";
            //FdcData.BLOWER_FAN_SPEED_UCL_4 = $"{t1}";
            //FdcData.BLOWER_FAN_SPEED_UCL_5 = $"{t1}";
        }

        private void RfData_SvBmsLowerLimitChanged(object s, decimal t1)
        {
            //FdcData.BLOWER_FAN_SPEED_LCL_1 = $"{t1}";
            //FdcData.BLOWER_FAN_SPEED_LCL_2 = $"{t1}";
            //FdcData.BLOWER_FAN_SPEED_LCL_3 = $"{t1}";
            //FdcData.BLOWER_FAN_SPEED_LCL_4 = $"{t1}";
            //FdcData.BLOWER_FAN_SPEED_LCL_5 = $"{t1}";
        }

        private void RfData_SvCvwUpperLimitChanged(object s, decimal t1)
        {
            //FdcData.CONVEYOR_WIDTH_UCL = $"{t1}";
        }

        private void RfData_SvCvwLowerLimitChanged(object s, decimal t1)
        {
            //FdcData.CONVEYOR_WIDTH_LCL = $"{t1}";
        }

        private void RfData_SvCvsUpperLimitChanged(object s, decimal t1)
        {
            //FdcData.CONVEYOR_SPEED_UCL = $"{t1}";
        }

        private void RfData_SvCvsLowerLimitChanged(object s, decimal t1)
        {
            //FdcData.CONVEYOR_SPEED_LCL = $"{t1}";
        }

        private void RfData_SvPpmUpperLimitChanged(object s, decimal t1)
        {
            //FdcData.O2_DENSITY_UCL = $"{t1}";
        }

        private void RfData_SvPpmLowerLimitChanged(object s, decimal t1)
        {
            //FdcData.O2_DENSITY_LCL = $"{t1}";
        }

        private void RfData_SV_BMS_UnitChanged(object s, string unit)
        {
            EcData.BLOWER_FAN_SPEED_UNIT = unit;
            HostSocket?.SendEcModifyRequest(EcData);
        }

        private void RfData_SV_AIR_UnitChanged(object s, string unit)
        {
        }

        private void RfData_SV_CVS_UnitChanged(object s, string unit)
        {
            //FdcData.CONVEYOR_SPEED_UNIT = unit;
        }

        private async void RfData_PV_TMP_ValueChanged(object s, int index, float pre, float value)
        {
            await Task.Run(() =>
            {
                var temp = PvData.TmpPv;
                if (0 <= index && index < HeatZoneCount)
                {
                    if (index % 2 == 0)
                    {
                        var index2 = index / 2;
                        switch (index2)
                        {
                            case 0: FdcData.TOP_TEMP_SENSOR_1 = $"{value}"; break;
                            case 1: FdcData.TOP_TEMP_SENSOR_2 = $"{value}"; break;
                            case 2: FdcData.TOP_TEMP_SENSOR_3 = $"{value}"; break;
                            case 3: FdcData.TOP_TEMP_SENSOR_4 = $"{value}"; break;
                            case 4: FdcData.TOP_TEMP_SENSOR_5 = $"{value}"; break;
                            case 5: FdcData.TOP_TEMP_SENSOR_6 = $"{value}"; break;
                            case 6: FdcData.TOP_TEMP_SENSOR_7 = $"{value}"; break;
                            case 7: FdcData.TOP_TEMP_SENSOR_8 = $"{value}"; break;
                            case 8: FdcData.TOP_TEMP_SENSOR_9 = $"{value}"; break;
                            case 9: FdcData.TOP_TEMP_SENSOR_10 = $"{value}"; break;
                            case 10: FdcData.TOP_TEMP_SENSOR_11 = $"{value}"; break;
                            case 11: FdcData.TOP_TEMP_SENSOR_12 = $"{value}"; break;
                            case 12: FdcData.TOP_TEMP_SENSOR_13 = $"{value}"; break;
                            case 13: FdcData.TOP_TEMP_SENSOR_14 = $"{value}"; break;
                            case 14: FdcData.TOP_TEMP_SENSOR_15 = $"{value}"; break;
                            case 15: FdcData.TOP_TEMP_SENSOR_16 = $"{value}"; break;
                        }
                    }
                    else
                    {
                        var index2 = index / 2;
                        switch (index2)
                        {
                            case 0: FdcData.BOT_TEMP_SENSOR_1 = $"{value}"; break;
                            case 1: FdcData.BOT_TEMP_SENSOR_2 = $"{value}"; break;
                            case 2: FdcData.BOT_TEMP_SENSOR_3 = $"{value}"; break;
                            case 3: FdcData.BOT_TEMP_SENSOR_4 = $"{value}"; break;
                            case 4: FdcData.BOT_TEMP_SENSOR_5 = $"{value}"; break;
                            case 5: FdcData.BOT_TEMP_SENSOR_6 = $"{value}"; break;
                            case 6: FdcData.BOT_TEMP_SENSOR_7 = $"{value}"; break;
                            case 7: FdcData.BOT_TEMP_SENSOR_8 = $"{value}"; break;
                            case 8: FdcData.BOT_TEMP_SENSOR_9 = $"{value}"; break;
                            case 9: FdcData.BOT_TEMP_SENSOR_10 = $"{value}"; break;
                            case 10: FdcData.BOT_TEMP_SENSOR_11 = $"{value}"; break;
                            case 11: FdcData.BOT_TEMP_SENSOR_12 = $"{value}"; break;
                            case 12: FdcData.BOT_TEMP_SENSOR_13 = $"{value}"; break;
                            case 13: FdcData.BOT_TEMP_SENSOR_14 = $"{value}"; break;
                            case 14: FdcData.BOT_TEMP_SENSOR_15 = $"{value}"; break;
                            case 15: FdcData.BOT_TEMP_SENSOR_16 = $"{value}"; break;
                        }
                    }
                }
                else if (EntryZoneCount > 0 && index == EntryZoneIndex)
                {
                    FdcData.ENTRY_TEMP_SENSOR = $"{value}";
                }
                else if (CoolZoneCount > 0 && CoolZoneIndex <= index && index < CoolZoneIndex + CoolZoneCount)
                {
                    var index2 = index - CoolZoneIndex;
                    switch (index2)
                    {
                        case 0: FdcData.COOL_TEMP_SENSOR_1 = $"{value}"; break;
                        case 1: FdcData.COOL_TEMP_SENSOR_2 = $"{value}"; break;
                        case 2: FdcData.COOL_TEMP_SENSOR_3 = $"{value}"; break;
                        case 3: FdcData.COOL_TEMP_SENSOR_4 = $"{value}"; break;
                        case 4: FdcData.COOL_TEMP_SENSOR_5 = $"{value}"; break;
                    }
                }
                else if (ExitZoneCount > 0 && index == ExitZoneIndex)
                {
                    FdcData.EXIT_TEMP_SENSOR = $"{value}";
                }
            });
        }

        private void RfData_SV_ExitZoneCountChanged(object s, int count)
        {
            ExitZoneCount = count;
        }

        private void RfData_SV_CoolZoneNo_Changed(object s, int count)
        {
            CoolZoneCount = count;
        }

        private void RfData_SV_EntrZoneNo_Changed(object s, int count)
        {
            EntryZoneCount = count;
        }

        private void RfData_SV_HeatZoneNo_Changed(object s, int count)
        {
            HeatZoneCount = count * 2;
        }

        private void RfData_EQ_StandbyChanged(object s, bool standby)
        {
            if (IsStandby != standby)
            {
                IsStandby = standby;
                if (IsStandby)
                {
                    HostSocket?.SendStandby();
                }
            }
        }

        private void RfData_GlobalLanguageChanged(object s, System.Globalization.CultureInfo culture)
        {
            Langs.Culture = culture;

            mnuShowSetting.Text = Langs.LoaderComSettings;
            LblComState.Text = ConnectedWithLoader ?
                Langs.connected :
                Langs.disconnected;
        }

        private void RfData_JobListChanged(object s, string[] recipeList)
        {
            this.RecipeList = recipeList;
        }

        #endregion

    }
}
