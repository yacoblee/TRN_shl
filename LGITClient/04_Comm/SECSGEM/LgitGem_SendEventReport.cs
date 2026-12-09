using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;
using static System.Net.Mime.MediaTypeNames;


namespace LgitClient
{
    public partial class LgitGem
    {
        /// <summary>
        /// <br>PS: 10201</br>
        /// <br>FS: 10201</br>
        /// </summary>
        /// <param name="orderType"></param>
        public void Send_EquipmentConstantChangedReport(string orderType)
        {
            Debugs.Get.LgitGm.Info(new { orderType });
            try
            {
                var ecList = Ecids.Select(x => x.Value).ToList();
                if (ecList == null)
                {
                    var dlg = new MsgBox("ERROR - EquipmentConstantChangedReport", "ChangedECList = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                SetSvValueChangedECList(ecList);

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.ECChangeOrderType, orderType);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                }
                else
                {
                    SetSvValue(SvidPs.ECChangeOrderType, orderType);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                }

                if (Cfg.Get.IsFsConnection && Communicated)
                {
                    // 260715 jdh FS일 경우 연결된 후 이벤트 보고
                    SendEventReport(Ceid.EquipmentConstantChangedReport);
                    _main.AddNotice("RMS에 [10201] 이벤트를 보고합니다.");
                }
                else if (!Cfg.Get.IsFsConnection)
                {
                    // 260715 jdh PS일 경우
                    SendEventReport(Ceid.EquipmentConstantChangedReport);
                    _main.AddNotice("RMS에 [10201] 이벤트를 보고합니다.");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10301</br>
        /// <br>FS: 10301</br>
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="order"></param>
        public void Send_EquipmentOperationModeChangedReport(string mode, string order)
        {
            Debugs.Get.LgitGm.Info(new { mode, order });
            try
            {
                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.EquipmentOperationMode, mode);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidFs.EqpOperationModeChangeOrderType, order);
                }
                else
                {
                    SetSvValue(SvidPs.EquipmentOperationMode, mode);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidPs.EqpOperationModeChangeOrderType, order);
                }

                SendEventReport(Ceid.EquipmentOperationModeChangedReport);
                _main.AddNotice("RMS에 [10301] 이벤트를 보고합니다.");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10401</br>
        /// <br>FS: 10401</br>
        /// </summary>
        public void Send_ProcessStateChangedReport()
        {
            Debugs.Get.LgitGm.Info();
            try
            {
                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.PreviousProcessState, (int)Pv.Get.PreviousProcessState);
                    SetSvValue(SvidFs.CurrentProcessState, (int)Pv.Get.CurrentProcessState);
                }
                else
                {
                    SetSvValue(SvidPs.PreviousProcessState, (int)Pv.Get.PreviousProcessState);
                    SetSvValue(SvidPs.CurrentProcessState, (int)Pv.Get.CurrentProcessState);
                }
                SetSvValueAlarmSetList();

                SendEventReport(Ceid.ProcessStateChangedReport);
                _main.AddNotice("RMS에 [10401] 이벤트를 보고합니다.");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10402</br>
        /// <br>FS: 10402</br>
        /// </summary>
        /// <param name="infos"></param>
        public void Send_IdleReasonReport(List<IdleReasonInfo> infos)
        {
            Debugs.Get.LgitGm.Info(new { IdleReasonInfoList = infos.ToJson() });
            try
            {
                if (infos == null)
                {
                    var dlg = new MsgBox("ERROR - IdleReasonReport", "IdleReasonInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                SetSvValueIdleReasonInfo(infos);

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                SendEventReport(Ceid.IdleReasonReport);
                _main.AddNotice("RMS에 [10402] 이벤트를 보고합니다.");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10501</br>
        /// <br>FS: 10601</br>
        /// </summary>
        /// <param name="ppid"></param>
        /// <param name="ppState"></param>
        /// <param name="orderType"></param>
        public void Send_ProcessProgramStateChangedReport(string ppid, byte ppState, byte orderType)
        {
            Debugs.Get.LgitGm.Info(new { ppid, ppState, orderType });
            try
            {
                if (ppid == null)
                {
                    var dlg = new MsgBox("ERROR - ProcessProgramStateChangedReport", "PPStateChangedPPID = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.PPStateChangedPPID, ppid);
                    SetSvValue(SvidFs.PPChangedState, ppState);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidFs.PPChangeOrderType, orderType);


                    if (_main.InitializeFinished)
                    {
                        // 연결됐을때 날려야함
                        SendEventReport(Ceid.FS_ProcessProgramStateChangedReport);

                        _main.AddNotice("RMS에 [10601] 이벤트를 보고합니다.");
                    }
                }
                else
                {
                    SetSvValue(SvidPs.PPStateChangedPPID, ppid);
                    SetSvValue(SvidPs.PPChangedState, ppState);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidPs.PPChangeOrderType, orderType);

                    SendEventReport(Ceid.ProcessProgramStateChangedReport);

                    _main.AddNotice("RMS에 [10501] 이벤트를 보고합니다.");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10601</br>
        /// <br>FS: 10602</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LoadedLotDataReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { lotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LoadedLotDataReport", "CurrentLoadedLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                SetSvValueCurrentLoadedLotInfo(info);

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    // 260706 jdh
                    SendEventReportEx(Ceid.FS_LoadedLotDataReport);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10602] 이벤트를 보고합니다.");
                }
                else
                {
                    SendEventReportEx(Ceid.LoadedLotDataReport);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10601] 이벤트를 보고합니다.");
                }

                Pv.Get.CtData.CtTimeoutData = "2";
                Pv.Get.CtData.Mexp = "S2F49";
                Pv.Get.CtData.Edid = "START/CANCEL/PP_SELECT";
                Pv.Get.CtData.Lot = info;

                _converstationTimeoutTimer.Enabled = true;
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10602</br>
        /// <br>FS: 10603 (Not Used)</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotConfirmedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotConfirmedReport", "CurrentUserConfirmedLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                SetSvValueCurrentUserConfirmedLotInfo(info);

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                }
                else
                {
                    // 260706 jdh
                    // FS의 경우에는 LotConfirmedReport(10603) 사용하지않음
                    SendEventReport(Ceid.LotConfirmedReport);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10602] 이벤트를 보고합니다.");
                }

            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10604</br>
        /// <br>FS: 10605</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_PPSelectedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - ProcessProgramSelectedReport", "CurrentPPSelectedLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                SetSvValueCurrentPPSelectedLotInfo(info);

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    // 260706 jdh
                    SendEventReportEx(Ceid.FS_ProcessProgramSelectedReport);
                    
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10605] 이벤트를 보고합니다.");
                }
                else
                {
                    SendEventReportEx(Ceid.ProcessProgramSelectedReport);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10604] 이벤트를 보고합니다.");
                }

                Pv.Get.CtData.CtTimeoutData = "3";
                Pv.Get.CtData.Mexp = "S2F49";
                Pv.Get.CtData.Edid = "START/CANCEL";
                Pv.Get.CtData.Lot = info;
                _converstationTimeoutTimer.Enabled = true;
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10605</br>
        /// <br>FS: 10606</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotProcessStartedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotProcessStartedReport", "CurrentStartedLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                SetSvValueCurrentStartedLotInfo(info);
                SetSvValueSubMaterialInfo();
                SetSvValuePersonalSeqInsfectionInfo();

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    // 260706 jdh
                    SendEventReportEx(Ceid.FS_LotProcessStartedReport);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10606] 이벤트를 보고합니다.");
                }
                else
                {
                    SendEventReportEx(Ceid.LotProcessStartedReport);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10605] 이벤트를 보고합니다.");
                }

            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10606</br>
        /// <br>FS: 10607</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotProcessCompletedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotProcessCompletedReport", "CurrentCompletedLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                SetSvValueCurrentCompletedLotInfo(info);

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    // 260706 jdh
                    SendEventReport(Ceid.FS_LotProcessCompletedReport);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10607] 이벤트를 보고합니다.");
                }
                else
                {
                    SendEventReport(Ceid.LotProcessCompletedReport);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10606] 이벤트를 보고합니다.");
                }

                //Pv.Get.Mexp = "S2F29";
                //Pv.Get.Edid = "SUBMTRL_DATA_SEND";
                //_converstationTimeoutTimer.Enabled = true;
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10607</br>
        /// <br>FS: 10608</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotCanceledReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotCanceledReport", "LotCancelInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }
                SetSvValueLotCancelInfo(info);

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    // 260706 jdh
                    SendEventReport(Ceid.FS_LotCanceledReport);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10608] 이벤트를 보고합니다.");
                }
                else
                {
                    SendEventReport(Ceid.LotCanceledReport);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10607] 이벤트를 보고합니다.");
                }

            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10608</br>
        /// <br>FS: 10609 (NotUsed) </br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotPausedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotPausedReport", "LotPauseInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                SetSvValueLotPauseInfo(info);

                if (Cfg.Get.IsFsConnection)
                {
                    // Not Used
                }
                else
                {
                    SendEventReport(Ceid.LotPausedReport);
                    _main.AddNotice("RMS에 [10608] 이벤트를 보고합니다.");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10609</br>
        /// <br>FS: 10610 (Not Used)</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotResumedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotResumedReport", "LotResumeInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                SetSvValueLotResumeInfo(info);
                if (Cfg.Get.IsFsConnection)
                {
                    // Not Used
                }
                else
                {
                    SendEventReport(Ceid.LotResumedReport);
                    _main.AddNotice("RMS에 [10609] 이벤트를 보고합니다.");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10610</br>
        /// <br>FS: 10611 (Not Used)</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotAbortedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotAbortedReport", "LotAbortInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                SetSvValueLotAbortInfo(info);

                if (Cfg.Get.IsFsConnection)
                {
                    // Not Used
                }
                else
                {
                    SendEventReport(Ceid.LotAbortedReport);
                    _main.AddNotice("RMS에 [10610] 이벤트를 보고합니다.");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10611</br>
        /// <br>FS: 10612</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotDeletedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotDeletedReport", "DeletedLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                SetSvValueDeletedLotInfo(info);

                // 260714 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SendEventReportEx(Ceid.FS_LotDeletedReport);
                    _main.AddNotice("RMS에 [10612] 이벤트를 보고합니다.");
                }
                else
                {
                    SendEventReportEx(Ceid.LotDeletedReport);
                    _main.AddNotice("RMS에 [10611] 이벤트를 보고합니다.");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10612</br>
        /// <br>FS: 10613</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotPQChangedReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotPQChangedReport", "PQChangedLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                SetSvValuePQChangedLotInfo(info);

                if (Cfg.Get.IsFsConnection)
                {
                    SendEventReportEx(Ceid.FS_LotPQChangedReport);
                    _main.AddNotice("RMS에 [10613] 이벤트를 보고합니다.");
                }
                else
                {
                    SendEventReportEx(Ceid.LotPQChangedReport);
                    _main.AddNotice("RMS에 [10612] 이벤트를 보고합니다.");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10624</br>
        /// <br>FS: 10632</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_TraceInitializationRequest(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - TraceInitializationRequest", "CurrentStartedLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    // 260714 jdh
                    SendEventReport(Ceid.FS_TraceInitializationRequest);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10632] 이벤트를 보고합니다.");
                }
                else
                {
                    SendEventReport(Ceid.TraceInitializationRequest);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _main.AddNotice("RMS에 [10624] 이벤트를 보고합니다.");
                }

                SetSvValueCurrentStartedLotInfo(info);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private object _eventReportLocker = new object();

        /// <summary>
        /// <br>PS: 10670</br>
        /// <br>FS: 10670</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_PanelProcessingStartReport(PanelProcessingInfo info)
        {
            lock (_eventReportLocker)
            {
                Debugs.Get.LgitGm.Info(new { PanelProcessingInfo = info.ToJson() });
                try
                {
                    if (info == null)
                    {
                        var dlg = new MsgBox("ERROR - PanelProcessingStartReport", "PanelProcessingInfo = NULL.", "OK");
                        dlg.ShowDialog();
                        return;
                    }

                    SetSvValue_PanelProcessingInfo(info);

                    // 260622 jdh
                    if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                    else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                    SendEventReport(Ceid.PanelProcessingStartReport);
                    _main.AddNotice("RMS에 [10670] 이벤트를 보고합니다.");
                }
                catch (Exception ex)
                {
                    Debugs.Get.LgitGm.Error(ex);
                }
            }
        }

        /// <summary>
        /// <br>PS: 10671</br>
        /// <br>FS: 10671</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_PanelProcessingEndReport(PanelProcessingInfo info)
        {
            lock (_eventReportLocker)
            {
                Debugs.Get.LgitGm.Info(new { panelProcessingInfo = info.ToJson() });
                try
                {
                    if (info == null)
                    {
                        var dlg = new MsgBox("ERROR - PanelProcessingEndReport", "PanelProcessingInfo = NULL.", "OK");
                        dlg.ShowDialog();
                        return;
                    }

                    SetSvValue_PanelProcessingInfo(info);

                    // 260622 jdh
                    if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                    else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                    SendEventReport(Ceid.PanelProcessingEndReport);
                    _main.AddNotice("RMS에 [10671] 이벤트를 보고합니다.");
                }
                catch (Exception ex)
                {
                    Debugs.Get.LgitGm.Error(ex);
                }
            }
        }

        /// <summary>
        /// <br>PS: 10702</br>
        /// <br>FS: 10702</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_LotActualProcessingDataReport(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - LotActualProcessingDataReport", "LotAPDLotInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                SetSvValueLotAPDLotInfo(info);

                SendEventReport(Ceid.LotActualProcessingDataReport);
                _main.AddNotice("RMS에 [10702] 이벤트를 보고합니다.");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10703</br>
        /// <br>FS: 10701</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_PanelActualProcessingDataReport(PanelProcessingInfo info)
        {
            lock (_eventReportLocker)
            {
                Debugs.Get.LgitGm.Info(new { panelProcessingInfo = info.ToJson() });
                try
                {
                    if (info == null)
                    {
                        var dlg = new MsgBox("ERROR - PanelActualProcessingDataReport", "PanelProcessingInfo = NULL.", "OK");
                        dlg.ShowDialog();
                        return;
                    }

                    SetSvValue_PanelProcessingInfo(info);

                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260730 jdh
                        // FS에서 사용안함
                        //SendEventReport(Ceid.FS_PanelActualProcessingDataReport);
                        //_main.AddNotice("RMS에 [10701] 이벤트를 보고합니다.");
                    }
                    else
                    {
                        SendEventReport(Ceid.PanelActualProcessingDataReport);
                        _main.AddNotice("RMS에 [10703] 이벤트를 보고합니다.");
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.LgitGm.Error(ex);
                }
            }
        }

        /// <summary>
        /// <br>PS: 10801</br>
        /// <br>FS: 10801</br>
        /// </summary>
        /// <param name="info"></param>
        public void Send_OperatorRecognizedOperatorCallMessage(OperatorCallInfo info)
        {
            Debugs.Get.LgitGm.Info(new { operatorCallInfo = info.ToJson() });
            try
            {
                if (info == null)
                {
                    var dlg = new MsgBox("ERROR - OperatorRecognizedOperatorCallMessage", "LastOperatorCallInfo = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId); }
                else { SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId); }

                SetSvValueLastOperatorCallInfo(info);

                SendEventReport(Ceid.OperatorRecognizedOperatorCallMessage);
                _main.AddNotice("RMS에 [10801] 이벤트를 보고합니다.");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10901</br>
        /// <br>FS: 10901</br>
        /// </summary>
        /// <param name="text"></param>
        public void Send_OperatorRecognizedTerminalMessage(string text)
        {
            Debugs.Get.LgitGm.Info(new { text });
            try
            {
                if (text == null)
                {
                    var dlg = new MsgBox("ERROR - OperatorRecognizedTerminalMessage", "HostTerminalMessage = NULL.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.HostTerminalMessage, text); }
                else { SetSvValue(SvidPs.HostTerminalMessage, text); }

                SendEventReport(Ceid.OperatorRecognizedTerminalMessage);
                _main.AddNotice("RMS에 [10901] 이벤트를 보고합니다.");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 11001</br>
        /// <br>FS: 11001</br>
        /// <br>T3 Timeout Data</br>
        /// <br>1 = Control State Change Timeout</br>
        /// <br>2 = Time Data Request Timeout</br>
        /// <br>3 = Loaded Lot ID Report Timeout</br>
        /// <br>4 = Process Program Selected Report</br>
        /// <br>5 = Lot Process Started Report</br>
        /// <br>6 = Lot process Completed Report</br>
        /// <br>7 = Lot Data Delete Report</br>
        /// <br>8 = Material PQ-CHANGE Report</br>
        /// <br>9 = Formatted Process Program Request(S7F25)</br>
        /// <br>>9 = Reserve</br>
        /// <br>필요 시 Host 담당자와 협의하여 T3 Timeout Data 추가 할 수 있다</br>
        /// </summary>
        public void Send_T3TimeoutReport(int t3TimeoutData)
        {
            Debugs.Get.LgitGm.Info(new { t3TimeoutData });
            try
            {
                if (t3TimeoutData <= 0 || t3TimeoutData > 9)
                {
                    var dlg = new MsgBox("ERROR - T3TimeoutReport", $"T3TimeoutData is invalid. [{t3TimeoutData}]", "OK");
                    dlg.ShowDialog();
                    return;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.T3TimeoutData, t3TimeoutData); }
                else { SetSvValue(SvidPs.T3TimeoutData, t3TimeoutData); }

                SendEventReport(Ceid.T3TimeoutReport);
                _main.AddNotice("RMS에 [11001] 이벤트를 보고합니다.");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }


        /// <summary>
        /// <br>PS: 11002</br>
        /// <br>FS: 11002</br>
        /// </summary>
        /// <param name="ctTimeoutData"></param>
        public void Send_CTTimeoutReport(string ctTimeoutData)
        {
            Debugs.Get.LgitGm.Info(new { ctTimeoutData });
            try
            {
                if (ctTimeoutData == null)
                {
                    var dlg = new MsgBox("ERROR - CTTimeoutReport", "CTTimeoutData = NULL.", "OK");
                    var res = dlg.ShowDialog();
                    return;

                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.CTTimeoutData, ctTimeoutData); }
                else { SetSvValue(SvidPs.CTTimeoutData, ctTimeoutData); }

                SendEventReport(Ceid.CTTimeoutReport);
                _main.AddNotice("RMS에 [11002] 이벤트를 보고합니다.");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

    }
}
