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
        // conversation timeout / 버튼 클릭
        public void StartLotCancelByOperator(LotInfo lotInfo)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = lotInfo.ToJson() });

            //var lotInfo = Pv.Get.CurrentLotListAll[cancelLotId];
            var dlg = new LotCancelForm(lotInfo, Pv.Get.SetcodeCancelReason);
            var res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                Debugs.Get.LgitGm.Info($"OK button was clicked.");

                CancelLot(lotInfo);
            }
        }

        // 버튼 클릭
        public void StartLotPauseByOperator(LotInfo lotInfo)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = lotInfo.ToJson() });

            var dlg = new LotPauseForm(lotInfo, false);
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                //// 리플로우를 수동 운전으로 변경하여, 제품 투입을 차단한다.
                //ChangeReflowPause();
                //_gemSocket.SendLotPausedReport(lotInfo);

                PauseLot(lotInfo);
            }
        }

        // 버튼 클릭
        public void StartLotResumeByOperator(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = info.ToJson() });

            // SVID를 갱신하고, 이벤트를 보고 한다.
            _gemSocket.Send_LotResumedReport(info);

            // Auto Run으로 변경한다.
            ChangeReflowResume();
            AddNotice("리플로우를 [자동 운전]으로 변경한다.");

            // 안정화가 되면 idle/executing 이벤트가 보고된다.

            // 장비 상태를 변경하고, 이벤트를 보고한다.
            //ChangeProcessState(ProcessState.EXECUTING);

            uiLotList.ChangeProcessing(info.LotId);
        }

        // 버튼 클릭
        public void StartLotAbortByOperator(LotInfo lotInfo)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = lotInfo.ToJson() });

            var dlg = new LotAbortForm(lotInfo, false);
            var res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                AbortLot(lotInfo);
            }
        }

        // 버튼 클릭
        public void StartLotDeleteByOperator(LotInfo info)
        {
            Debugs.Get.LgitGm.Info(new { lotInfo = info.ToJson() });

            var dlg = new LotDeleteForm(info, false);
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                //_gemSocket.SendLotDeletedReport(info);

                //var id = info.LotId;
                //Cfg.Get.CurrentLotListAll.TryRemove(id);
                //_gemSocket.SetSvValueCurrentLotListAll();
                //uiLotList.RemoveLot(id);
                DeleteLot(info);
            }

        }

        // 버튼 클릭
        public void StartLotPqChangeByOperator(LotInfo lotInfo)
        {
            Debugs.Get.LgitGm.Info(new { LotInfo = lotInfo.ToJson() });

            var dlg = new LotPqChangeForm(lotInfo, false);
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                //_gemSocket.SetSvValueCurrentLotListAll();
                //_gemSocket.SendLotPQChangedReport(lotInfo);

                //uiLotList.ChangePq(lotInfo.LotId, lotInfo.TotalQty, lotInfo.ProcessingQty);
                ChangeLotPq(lotInfo);
            }
        }

        // 작업자에 의해 신규 레시피 생성 시 호출
        public void StartNewRecipeCreationByOperator(string ppid)
        {
            Debugs.Get.LgitGm.Info(new { ppid });

            _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 1, 2);
        }

        // 레시피 수정 이벤트 수신 시
        public void StartRecipeModificationByOperator(string ppid)
        {
            Debugs.Get.LgitGm.Info(new { ppid });

            _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 2, 2);
        }

        // button click
        public void StartRecipeDownloadRequestByOperator()
        {
            Debugs.Get.LgitGm.Info();

            // 레시피 다운로드 요청 화면을 띄운다.
            var dlg = new RecipeUploadDownloadForm(this, true);
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.Cancel)
                return;

            // 다운로드 요청
            if (dlg.DialogResult == DialogResult.Yes)
            {
                _gemSocket.SendS7F25_FormattedPPRequest(dlg.SelectedRecipeId);
            }
            else if (dlg.DialogResult == DialogResult.OK)
            {
                // 적용
                ChangeReflowRecipe(dlg.SelectedRecipeId);
            }
        }

        // Button click
        public void StartUploadRecipeParamsByOperator()
        {
            Debugs.Get.LgitGm.Info();

            var dlg = new RecipeUploadDownloadForm(this, false);
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.Cancel)
                return;

            var ppid = dlg.SelectedRecipeId;
            var items = dlg.SelectedRecipeItems;

            //Cfg.Get.PPUploadDownloadParameterListSetting = items;
            //Cfg.Set();

            UploadRecipeParameterListSv.Get.UploadParameterList.TrySet(ppid, items);
            UploadRecipeParameterListSv.Set();

            _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 4, 2);
        }

        // recipe delete
        public void StartRecipeDeleteRequestByOperator(string ppid)
        {
            Debugs.Get.LgitGm.Info();

            // 이벤트 보고한다.
            _gemSocket.Send_ProcessProgramStateChangedReport(ppid, 3, 2);
        }

        public void StartTerminalMessageDisplayByOperator()
        {
            Debugs.Get.LgitGm.Info();

            var dlg = new TerminalMessageInputForm();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                var text = dlg.Message;
                if (Cfg.Get.IsFsConnection) { _gemSocket.SetSvValue(SvidFs.EqpTerminalMessage, text); }
                else { _gemSocket.SetSvValue(SvidPs.EqpTerminalMessage, text); }
                _gemSocket.SendTerminalMessage(text);

                var logText = $"[TERMINAL]\t [O] {text}";
                Logs.Get.LgitClientTerminalAndOpcall.Info(logText);
            }
        }

        public void StartTimeSyncRequestByOperator()
        {
            Debugs.Get.LgitGm.Info();

            _gemSocket.SendS2F17();

        }

        // 7.9.4 operator changes equipment constant
        public void StartECChangedByOperator()
        {
            Debugs.Get.LgitGm.Info();

            _gemSocket.SetEcValue(Ecid.EstablishCommunicationsTimeout, Cfg.Get.EcEstablishTimeout);
            _gemSocket.SetEcValue(Ecid.HeartBeatRate, Cfg.Get.EcHeartBeatRate);
            _gemSocket.SetEcValue(Ecid.DefaultCommState, Cfg.Get.EcCommState);
            _gemSocket.SetEcValue(Ecid.DefaultCtrlState, Cfg.Get.EcControlState);
            _gemSocket.SetEcValue(Ecid.DefCtrlOfflineState, Cfg.Get.EcOfflineState);
            _gemSocket.SetEcValue(Ecid.TimeFormat, Cfg.Get.EcTimeFormat);
            _gemSocket.SetEcValue(Ecid.DefaultOnlineSubState, Cfg.Get.EcOnlineState);
            _gemSocket.SetEcValue(Ecid.ConversationTimeoutCount, Cfg.Get.EcConversationTimeout);

            _gemSocket.Send_EquipmentConstantChangedReport("2");
        }

        // 10101
        public void StartOfflineRequestByOperator()
        {
            Debugs.Get.LgitGm.Info();

            var dlg = new ControlChangeRequestForm(Pv.Get.SetcodeOfflineReason);
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                var code = dlg.ReasonCode;
                var text = dlg.ReasonText;

                _gemSocket.SendOfflineChangeRequest("1", code, text, "2");
            }
        }

        // 10103, 10104
        public void StartOnlineChangeByOperator(GEM2.ControlState control)
        {
            Debugs.Get.LgitGm.Info(new { control });

            if (control == GEM2.ControlState.Local)
            {
                _gemSocket.ChangeControlState(GEM2.ControlState.Local);
                _gemSocket.SendOnlineLocalChangedReport("4", "2");
            }
            else if (control == GEM2.ControlState.Remote)
            {
                _gemSocket.ChangeControlState(GEM2.ControlState.Remote);
                _gemSocket.SendOnlineRemoteChangedReport("5", "2");
            }
        }

        // 10301
        public void StartEquipmentOperationModeChangedByOperator(EquipmentOperationMode mode)
        {
            Debugs.Get.LgitGm.Info(new { mode });

            _gemSocket.Send_EquipmentOperationModeChangedReport(mode.ToInt().ToString(), "2");

            UpdateUi_EquipmentOperationMode(mode);
        }

    }
}
