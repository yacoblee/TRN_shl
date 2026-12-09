using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;

using TsmReference;
using TsmTCP;
using EZGemPlusCS;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using GEM2;

namespace LgitClient
{
    public partial class Main
    {
        // s2 f49 lot cancel
        public void StartLotCancelByHost(LotInfo lotInfo)
        {
            Debugs.Get.LgitGm.Info(new { lotInfo = lotInfo.ToJson() });

            var dlg = new LotCancelForm(lotInfo, Pv.Get.SetcodeCancelReason);
            var res = dlg.ShowDialog();
            Debugs.Get.LgitGm?.Info($"Show LotCancelForm.");
            if (res == DialogResult.Retry)
            {
                Debugs.Get.LgitGm.Info($"Retry button was clicked.");
                // retry
                StartLotIdReading();
            }
            else if (res == DialogResult.Cancel)
            {
                Debugs.Get.LgitGm.Info($"Cancel button was clicked.");
                // cancel
                CancelLot(lotInfo);
            }
        }

        // s2 f49 lot pause
        public void StartLotPauseByHost(Dictionary<string, string> cpValues)
        {
            Debugs.Get.LgitGm.Info(new { cpValues = cpValues.ToJson() });

            var lotId = cpValues["LOTID"];
            var info = LotInfoListSv.Get.LotList.TryGet(lotId);
            if (info == null)
                return;

            info.PauseCode = cpValues["PAUSE_CODE"];
            info.PauseText = cpValues["PAUSE_TEXT"];

            var dlg = new LotPauseForm(info, true);
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                //// 리플로우를 수동 운전으로 변경하여, 제품 투입을 차단한다.
                //ChangeReflowPause();
                //// SVID를 갱신하고, 이벤트를 보고 한다.
                //_gemSocket.SendLotPausedReport(lotInfo);
                // 장비 상태를 변경한다.
                //ChangeProcessState(ProcessState.PAUSED); //메뉴얼로 변경되면 이벤트 발생한다.
                //uiLotList.ChangePause(lotInfo.LotId);

                PauseLot(info);
            }
        }

        // s2 f49 lot abort
        public void StartLotAbortByHost(Dictionary<string, string> cpValues)
        {
            Debugs.Get.LgitGm.Info(new { cpValues = cpValues.ToJson() });

            try
            {
                var lotId = cpValues["LOTID"];
                var code = cpValues["ABORT_CODE"];
                var text = cpValues["ABORT_TEXT"];

                var info = LotInfoListSv.Get.LotList.TryGet(lotId);
                if (info == null)
                    return;

                info.AbortCode = code;
                info.AbortText = text;

                var dlg = new LotAbortForm(info, true);
                dlg.ShowDialog();
                if (dlg.DialogResult == DialogResult.OK)
                {
                    AbortLot(info);
                    //_gemSocket.SendLotAbortedReport(info);

                    //ChangeReflowAbort();

                    //// 공정 상태를 변경한다.
                    //ChangeProcessState(ProcessState.IDLE);

                    //uiLotList.ChangeAbort(info.LotId);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        // s2 f49 lot delete
        public void StartLotDeleteByHost(Dictionary<string, string> cpValues)
        {
            Debugs.Get.LgitGm.Info(new { cpValues = cpValues.ToJson() });
            try
            {
                var lotId = cpValues["LOTID"];
                var eqpId = cpValues["DELETED_EQPID"];

                var info = LotInfoListSv.Get.LotList.TryGet(lotId);

                // 이벤트 보고
                DeleteLot(info);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        // s2 f49 PQ change
        public void StartPqChangeByHost(Dictionary<string, string> cpValues)
        {
            Debugs.Get.LgitGm.Info(new { cpValues = cpValues.ToJson() });
            try
            {
                var lotId = cpValues["LOTID"];
                var procId = cpValues["PROCID"];
                var recipeId = cpValues["RECIPEID"];
                var pqChangeTq = cpValues["PQ_CHANGE_TQ"];
                var pqChangePq = cpValues["PQ_CHANGE_PQ"];
                var pqChangeEqpId = cpValues["PQ_CHANGE_EQPID"];
                var LotRunningType = cpValues["LOT_RUNNING_TYPE"];

                var info = LotInfoListSv.Get.LotList.TryGet(lotId);
                if (info == null)
                    return;

                info.TotalQty = pqChangeTq.ToInt();
                info.ProcessingQty = pqChangePq.ToInt();

                ChangeLotPq(info);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        // s2 f49 idle reason input request
        public void StartIdleReasonReportByHost(Dictionary<string, string> cpValues)
        {
            Debugs.Get.LgitGm.Info(new { cpValues = cpValues.ToJson() });
            try
            {
                var eioSeq = Cfg.Get.IsFsConnection ? cpValues["TRANSACTION_SERIAL_NO"] : cpValues["EIOSEQ"];
                var idleStDttm = cpValues["IDLE_ST_DTTM"];
                var idleEdDttm = cpValues["IDLE_ED_DTTM"];

                // 260730 jdh
                Pv.Get.IdleReasonInfos.Clear();

                Pv.Get.IdleReasonInfos.Add(new IdleReasonInfo()
                {
                    EioSeq = eioSeq,
                    IdleStartTime = idleStDttm,
                    IdleEndTime = idleEdDttm
                });


                if (Cfg.Get.IsFsConnection)
                {
                    // 업체 요청으로 주석 처리. CNS 이상수 선임.
                    // 260729 jdh 주석 해제
                    var dlg = new IdleReasonInputForm();
                    var result = dlg.ShowDialog(this);
                    if (result == DialogResult.OK)
                    {
                        _gemSocket.Send_IdleReasonReport(dlg.IdleReasonInfos);
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        // S7 F26 job download
        public void StartJobDownloadByHost(string ppid, Dictionary<string, string> paramList)
        {
            Debugs.Get.LgitGm.Info(new { ppid, ParamList = paramList.ToJson() });

            var jobFilePath = Pv.Get.GetJobFilePath(ppid);
            Recipe.Save(jobFilePath, paramList);

            _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 2, 2);
        }
        public void StartJobDownloadByHost(string ppid)
        {
            Debugs.Get.LgitGm.Info(new { ppid });
            _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 2, 1);
        }

        // S7F 23 job parameter download
        public void StartDownloadJobParamsByHost(string ppid, string code, Dictionary<string, string> paramList)
        {
            Debugs.Get.LgitGm.Info(new { ppid, code, paramList = paramList.ToJson() });

            if (code == "CREATE")
            {
                var jobFilePath = Pv.Get.GetJobFilePath(ppid);

                Recipe.Save(jobFilePath, paramList);

                _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 1, 1);
            }
            else if (code == "SET_VALUE")
            {
                var jobFilePath = Pv.Get.GetJobFilePath(ppid);
                var infos = Recipe.Load(jobFilePath);
                var list = UploadRecipeParameterListSv.Get.UploadParameterList.TryGet(ppid);
                for (int i = 0; i < paramList.Count; i++)
                {
                    var param = paramList.ElementAt(i);
                    if (list == null || list.ContainsKey(param.Key))
                    {
                        infos.TrySet(param.Key, param.Value);
                    }
                }
                Recipe.Save(jobFilePath, infos);

                _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 2, 1);
            }
            else if (code == "CHANGE_UPLOAD_LIST")
            {
                var jobFilePath = Pv.Get.GetJobFilePath(ppid);
                var infos = Recipe.Load(jobFilePath);
                for (int i = 0; i < paramList.Count; i++)
                {
                    var param = paramList.ElementAt(i);
                    infos.TrySet(param.Key, param.Value);
                }
                //Recipe.Save(jobFilePath, infos);

                UploadRecipeParameterListSv.Get.UploadParameterList.TrySet(ppid, paramList);
                UploadRecipeParameterListSv.Set();

                _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 4, 1);
            }
            else if (code == "CHANGE_UPLOAD_LIST_ALL")
            {
                var jobFilePath = Pv.Get.GetJobFilePath(ppid);

                UploadRecipeParameterListSv.Get.UploadParameterList.TrySet(ppid, null);
                UploadRecipeParameterListSv.Set();

                _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 4, 1);
            }

        }

        // s7 f17 job delete
        public void StartJobDeleteRequestByHost(string ppid)
        {
            Debugs.Get.LgitGm.Info(new { ppid });

            // 정의된 백업 폴더로 이동한다.
            var jobFilePath = Pv.Get.GetJobFilePath(ppid);
            var destFilePath = Path.Combine(Cfg.Get.BackupDirPath, $"{ppid}.tsm");


            try
            {
                if (!Directory.Exists(Cfg.Get.BackupDirPath))
                {
                    Directory.CreateDirectory(Cfg.Get.BackupDirPath);
                }

                if (File.Exists(jobFilePath))
                {
                    File.Copy(jobFilePath, destFilePath, true);
                    File.Delete(jobFilePath);
                }

                var log = $"[recipe delete by host] copy {jobFilePath} => {destFilePath}";
                AddNotice(log);
                Debugs.Get.LgitGm.Info(log);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }

            // 이벤트 보고한다.
            _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 3, 1);
        }

        // S2 F49 operator call
        public async void StartOpCallByHost(Dictionary<string, string> cpValues)
        {
            Debugs.Get.LgitGm.Info(new { cpValues = cpValues.ToJson() });

            var callType = cpValues["CALLTYPE"];
            var code = cpValues["OPCALL_CODE"];
            var text = cpValues["OPCALL_TEXT"];

            var receptionTime = $"{DateTime.Now:yyyy-MM-dd (ddd) HH:mm:ss}";
            var confirmationTime = "";

            if (callType == "0")
            {
                // message only display
                await MsgBox2.ShowDialogAsync(this, $"Host로부터 OPCALL [{code}] 명령 수신 !!!", text, TsmLangs.OK);
                confirmationTime = $"{DateTime.Now:yyyy-MM-dd (ddd) HH:mm:ss}";
            }
            else if (callType == "1")
            {
                // message + signal + buzzer
                _LocalSocket.TurnOnBuzzer(true);

                await MsgBox2.ShowDialogAsync(this, $"Host로부터 OPCALL [{code}] 명령 수신 !!!", text, TsmLangs.OK);

                _LocalSocket.TurnOnBuzzer(false);
                confirmationTime = $"{DateTime.Now:yyyy-MM-dd (ddd) HH:mm:ss}";
            }

            var logText = $"[OPCALL]\t 수신시간 = {receptionTime} | 확인 시간 = {confirmationTime} | Type = {callType} | Code = {code} | Text = {text}";
            Logs.Get.LgitClientTerminalAndOpcall.Info(logText);

            var info = new OperatorCallInfo()
            {
                CallType = callType.ToByte(),
                OpcallCode = code,
                OpcallText = text,
            };
            _gemSocket.Send_OperatorRecognizedOperatorCallMessage(info);

        }

        // s10 f3 terminal message
        public void StartTerminalMessageDisplayByHost(string text)
        {
            Debugs.Get.LgitGm.Info(new { text });

            // 새로운 메시지가 수신되면 새로운 내용으로 다시 보여준다.
            if (_terminalMessageForm != null && _terminalMessageForm.Visible == true)
            {
                _terminalMessageForm.Close();
                _terminalMessageForm.Dispose();
                _terminalMessageForm = null;
            }

            var logText = $"[TERMINAL]\t [I] {text}";
            Logs.Get.LgitClientTerminalAndOpcall.Info(logText);

            _terminalMessageForm = new TerminalMessageDisplayForm(text);
            _terminalMessageForm.ShowDialog();
            if (_terminalMessageForm.DialogResult == DialogResult.OK)
            {
                _gemSocket.Send_OperatorRecognizedTerminalMessage(text);
            }
        }

        // s2 f15 set ec value
        public void StartEcValueChangeByHost(List<GEM2.ECID> ecs)
        {
            Debugs.Get.LgitGm.Info(new { ecids = ecs.ToJson() });

            for (int i = 0; i < ecs?.Count; i++)
            {
                var id = (Ecid)ecs[i].ID;
                var value = ecs[i].Value;
                switch (id)
                {
                    case Ecid.EstablishCommunicationsTimeout:
                        {
                            _gemSocket.SetEcValue(Ecid.EstablishCommunicationsTimeout, value);
                        }
                        break;
                    case Ecid.HeartBeatRate:
                        {
                            _gemSocket.SetEcValue(Ecid.HeartBeatRate, value);
                        }
                        break;
                    case Ecid.DefaultCommState:
                        {
                            _gemSocket.SetEcValue(Ecid.DefaultCommState, value);
                        }
                        break;
                    case Ecid.DefaultCtrlState:
                        {
                            _gemSocket.SetEcValue(Ecid.DefaultCtrlState, value);
                        }
                        break;
                    case Ecid.DefCtrlOfflineState:
                        {
                            _gemSocket.SetEcValue(Ecid.DefCtrlOfflineState, value);
                        }
                        break;
                    case Ecid.TimeFormat:
                        {
                            _gemSocket.SetEcValue(Ecid.TimeFormat, value);
                        }
                        break;
                    case Ecid.DefaultOnlineSubState:
                        {
                            _gemSocket.SetEcValue(Ecid.DefaultOnlineSubState, value);
                        }
                        break;
                    case Ecid.ConversationTimeoutCount:
                        {
                            _gemSocket.SetEcValue(Ecid.ConversationTimeoutCount, value);
                        }
                        break;
                    case Ecid.EquipmentID:
                        {
                            _gemSocket.SetEcValue(Ecid.EquipmentID, value);
                        }
                        break;
                    case Ecid.EquipmentName_1:
                        {
                            // 260622 jdh
                            if (Cfg.Get.IsFsConnection)
                            {
                                _gemSocket.SetEcValue(Ecid.EquipmentName_1, value);
                            }
                        }
                        break;
                }
            }

            Cfg.Set();
            uiConfiguration?.UpdateData();

            _gemSocket.Send_EquipmentConstantChangedReport("1");
        }

        // s2 f49 control state change request
        public void StartOfflineRequestByHost(Dictionary<string, string> cpValues)
        {
            Debugs.Get.LgitGm.Info(new { cpValues = cpValues.ToJson() });

            var resultCode = cpValues["CONFIRMFLAG"];
            if (resultCode == "Y")
            {
                _gemSocket.SendOfflineChangedReport();

                _gemSocket.ChangeControlState(GEM2.ControlState.Offline);
            }
            else
            {
                var dlg = new ControlChangeRetryForm(Pv.Get.SetcodeOfflineReason, cpValues["RESULT_CODE"], cpValues["RESULT_TEXT"]);
                dlg.ShowDialog();
                if (dlg.DialogResult == DialogResult.Retry)
                {
                    StartOfflineRequestByOperator();
                }
            }
        }

        // s1 f15 offline request
        public void StartOfflineRequestByHost()
        {
            Debugs.Get.LgitGm.Info();
            _gemSocket.SendOfflineChangeRequest("3", "HOST001", "Host에서 OFF-LINE 전환 하였습니다.", "1");
        }

        // s1 f17 online request
        public void StartOnlineChangeByHost(GEM2.ControlState control)
        {
            Debugs.Get.LgitGm.Info(new { controlState = control });

            if (control == GEM2.ControlState.Local)
            {
                //_gemSocket.ChangeControlState(GEM2.Control.Local);
                _gemSocket.SendOnlineLocalChangedReport("4", "1");
            }
            else if (control == GEM2.ControlState.Remote)
            {
                //_gemSocket.ChangeControlState(GEM2.Control.Remote);
                _gemSocket.SendOnlineRemoteChangedReport("5", "1");
            }
        }


    }
}
