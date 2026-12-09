using System;
using System.Collections.Generic;
using System.Linq;

using TsmReference;
using GEM2;
using System.Globalization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using Microsoft.SqlServer.Server;
using System.Windows.Forms;

namespace LgitClient
{
    public partial class LgitGem
    {
        #region S1
        private void SendS1F1()
        {
            try
            {
                var id = CreateMsg(1, 1);
                SendMsg(id);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void SendS1F13()
        {
            try
            {
                var id = CreateMsg(1, 13);
                {
                    AddLOpen(id);
                    {
                        AddA(id, Cfg.Get.ModelName);
                        AddA(id, Cfg.Get.SoftRev);
                    }
                    AddLClose(id);
                }
                SendMsg(id);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        protected override void OnS1F15Received(int id, short wbit, int length)
        {
            try
            {
                // 260622 jdh
                var svValue = "";
                if (Cfg.Get.IsFsConnection) { svValue = GetSvValue(SvidFs.CurrentControlState); }
                else { svValue = GetSvValue(SvidPs.CurrentControlState); }

                if (svValue == "1" || svValue == "3")
                {
                    SendSxF0(id);
                }
                else if (svValue == "4" || svValue == "5")
                {
                    ReplyS1F16(id);

                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260729 jdh 순서 수정
                        // 10101 -> S2F49 -> 10102
                        _main.StartOfflineRequestByHost();

                        //ChangeControlState(GEM2.ControlState.Offline);
                    }
                    else
                    {
                        ChangeControlState(GEM2.ControlState.Offline);

                        _main.StartOfflineRequestByHost();
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void ReplyS1F16(int id)
        {
            try
            {
                var rid = ReplyMsg(id);
                {
                    AddB(rid, 0); // 0 = ok
                }
                SendMsg(rid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        protected override void OnS1F17Received(int id, short wbit, int length)
        {
            try
            {
                //var svValue = GetSvValue(Svid.CurrentControlState);
                if (ControlState != GEM2.ControlState.Local ||
                    ControlState != GEM2.ControlState.Remote ||
                    ControlState == GEM2.ControlState.Offline)
                {
                    ReplyS1F18(id, ONLACK.OK);

                    var ecValue = GetEcValue(Ecid.DefaultOnlineSubState);
                    if (ecValue == "4")
                    {
                        ChangeControlState(GEM2.ControlState.Local);
                        _main.StartOnlineChangeByHost(GEM2.ControlState.Local);
                    }
                    else if (ecValue == "5")
                    {
                        ChangeControlState(GEM2.ControlState.Remote);
                        _main.StartOnlineChangeByHost(GEM2.ControlState.Remote);
                    }

                }
                //else if (ControlState == GEM2.Control.Offline)
                //{
                //    ReplyS1F18(id, ONLACK.Refused);
                //}
                else
                {
                    ReplyS1F18(id, ONLACK.AlreadyOnline);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void ReplyS1F18(int id, ONLACK ack)
        {
            try
            {
                var rid = ReplyMsg(id);
                {
                    AddB(rid, (byte)ack);
                }
                SendMsg(rid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }
        #endregion

        #region S2
        protected override void OnS2F15Received(int id, short wbit, int length)
        {
            try
            {
                byte ack = 0;

                int count = GetLOpen(id);
                {
                    for (int i = 0; i < count; i++)
                    {
                        GetLOpen(id);
                        {
                            var ecid = (int)GetU4(id);
                            string ecv = "";
                            Gem.GetItem(id, ref ecv);

                            if (Ecids.ContainsKey(ecid))
                            {
                                Ecids.TryGet(ecid).Value = ecv;
                                base.SetEcValue(ecid, ecv);

                                // 260622 jdh
                                if (Cfg.Get.IsFsConnection)
                                {
                                    if (ecid == (int)SvidFs.EquipmentID)
                                    {
                                        SetSvValue(SvidFs.EquipmentID, ecv);
                                    }
                                }
                                else
                                {
                                    //if (ecid == 201)
                                    if (ecid == (int)SvidPs.EquipmentID)
                                    {
                                        SetSvValue(SvidPs.EquipmentID, ecv);
                                    }
                                }
                            }
                            else
                            {
                                ack = 1;
                                break;
                            }
                        }
                        GetLClose(id);
                    }
                }
                GetLClose(id);

                ReplyS2F16(id, ack);

                var list = Ecids.Select(x => x.Value).ToList();
                _main.StartEcValueChangeByHost(list);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void ReplyS2F16(int id, byte ack)
        {
            try
            {
                var rid = ReplyMsg(id);
                {
                    AddB(rid, ack);
                }
                SendMsg(rid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        public void SendS2F17()
        {
            try
            {
                int id = CreateMsg(2, 17);
                SendMsgEx(id);
                Debugs.Get.LgitGm.Info("Send S2F17");
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        protected override void OnS2F18Received(int id, short wbit, int length)
        {
            var time = GetA(id);

            if (Cfg.Get.EcTimeFormat == "0") // 12
            {
                DateTime.TryParseExact(time, "yyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime resultTime);
                ChangeTime(resultTime);
            }
            else // 16
            {
                DateTime.TryParseExact(time, "yyyyMMddHHmmssff", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime resultTime);
                ChangeTime(resultTime);
            }
            Debugs.Get.LgitGm.Info(new { time });
        }

        protected override void OnS2F17Received(int id, short wbit, int length)
        {
            Debugs.Get.LgitGm.Info(new { id });
            ReplyS2F18(id);
        }

        private void ReplyS2F18(int id)
        {
            Debugs.Get.LgitGm.Info(new { id });
            try
            {
                var time = "";
                var rid = ReplyMsg(id);
                {
                    if (Cfg.Get.EcTimeFormat == "0")
                    {
                        time = $"{DateTime.Now:yyMMddHHmmss}";
                        AddA(rid, time);
                    }
                    else
                    {
                        time = $"{DateTime.Now:yyyyMMddHHmmssff}";
                        AddA(rid, time);
                    }
                }
                SendMsg(rid);
                Debugs.Get.LgitGm.Info(new { id, time });
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
                throw;
            }
        }

        #region S2F49
        protected override void OnS2F49Received(int id, short wbit, int length)
        {
            try
            {
                double dataid;
                string objspec, rcmd;

                GetLOpen(id);
                {
                    dataid = GetU4(id);
                    objspec = GetA(id);
                    rcmd = GetA(id);

                    // 260706 jdh
                    switch (rcmd)
                    {
                        case "CTRLSTATE_CHG_REQ": S2F49_CtrlStateChgReq(id); break;
                        case "LGIT_CTRLSTATE_CHG_REQ":
                            if (Cfg.Get.IsFsConnection) { S2F49_CtrlStateChgReq(id); }
                            break;

                        case "PP-SELECT": S2F49_PpSelect(id); break;
                        case "LGIT_PP_SELECT": // 260716 jdh LGIT_PP-SELECT -> LGIT_PP_SELECT
                            if (Cfg.Get.IsFsConnection) { S2F49_PpSelect(id); }
                            break;

                        case "START": S2F49_Start(id); break;
                        case "LGIT_LOT_START": // 260716 jdh LGIT_START -> LGIT_LOT_START
                            if (Cfg.Get.IsFsConnection) { S2F49_Start(id); }
                            break;

                        case "CANCEL": S2F49_Cancel(id); break;
                        case "LGIT_LOT_CANCEL": // 260716 jdh LGIT_CANCEL -> LGIT_LOT_CANCEL
                            if (Cfg.Get.IsFsConnection) { S2F49_Cancel(id); }
                            break;

                        case "PAUSE": S2F49_Pause(id); break;
                        case "LGIT_PAUSE":
                            if (Cfg.Get.IsFsConnection) { S2F49_Pause(id); }
                            break;

                        case "ABORT": S2F49_Abort(id); break;
                        case "LGIT_ABORT":
                            if (Cfg.Get.IsFsConnection) { S2F49_Abort(id); }
                            break;

                        case "OP_CALL": S2F49_OpCall(id); break;
                        case "LGIT_OP_CALL":
                            if (Cfg.Get.IsFsConnection) { S2F49_OpCall(id); }
                            break;

                        case "SETCODE_OFFLINE_REASON": S2F49_SetCodeOfflineReason(id); break;
                        case "LGIT_SETCODE_OFFLINE_REASON":
                            if (Cfg.Get.IsFsConnection) { S2F49_SetCodeOfflineReason(id); }
                            break;
                        case "SETCODE_IDLE_REASON": S2F49_SetCodeIdleReason(id); break;
                        case "LGIT_SETCODE_IDLE_REASON":
                            if (Cfg.Get.IsFsConnection) { S2F49_SetCodeIdleReason(id); }
                            break;

                        case "SETCODE_CANCEL_REASON": S2F49_SetCodeCancelReason(id); break;
                        case "LGIT_SETCODE_CANCEL_REASON":
                            if (Cfg.Get.IsFsConnection) { S2F49_SetCodeCancelReason(id); }
                            break;

                        case "SETCODE_PAUSE_REASON": S2F49_SetCodePauseReason(id); break;
                        case "LGIT_SETCODE_PAUSE_REASON":
                            if (Cfg.Get.IsFsConnection) { S2F49_SetCodePauseReason(id); }
                            break;

                        case "SETCODE_ABORT_REASON": S2F49_SetCodeAbortReason(id); break;
                        case "LGIT_SETCODE_ABORT_REASON":
                            if (Cfg.Get.IsFsConnection) { S2F49_SetCodeAbortReason(id); }
                            break;

                        case "LOT_DELETE": S2F49_LotDelete(id); break;
                        case "LGIT_LOT_DELETE":
                            if (Cfg.Get.IsFsConnection) { S2F49_LotDelete(id); }
                            break;

                        case "PQ_CHANGE": S2F49_PqChange(id); break;
                        case "LGIT_PQ_CHANGE":
                            if (Cfg.Get.IsFsConnection) { S2F49_PqChange(id); }
                            break;

                        case "IDLE_REASON_INPUT_REQUEST": S2F49_IdleReasonInputRequest(id); break;
                        case "LGIT_IDLE_REASON_INPUT_REQUEST":
                            if (Cfg.Get.IsFsConnection) { S2F49_IdleReasonInputRequest(id); }
                            break;
                    }
                }
                GetLClose(id);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        #region S2F49_SetCode
        private void S2F49_SetCodeIdleReason(int id)
        {
            try
            {
                var hcack = GetCpValues2(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                Pv.Get.SetcodeIdleReason = cpValues;
                Debugs.Get.LgitGm.Info(new { SetCodeIdleReason = Pv.Get.SetcodeIdleReason.ToJson() });
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_SetCodeCancelReason(int id)
        {
            try
            {
                var hcack = GetCpValues2(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                Pv.Get.SetcodeCancelReason = cpValues;
                Debugs.Get.LgitGm.Info(new { SetCodeCancelReason = Pv.Get.SetcodeCancelReason.ToJson() });
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_SetCodePauseReason(int id)
        {
            try
            {
                var hcack = GetCpValues2(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                Pv.Get.SetcodePauseReason = cpValues;
                Debugs.Get.LgitGm.Info(new { SetcodePauseReason = Pv.Get.SetcodePauseReason.ToJson() });
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_SetCodeAbortReason(int id)
        {
            try
            {
                var hcack = GetCpValues2(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                Pv.Get.SetcodeAbortReason = cpValues;
                Debugs.Get.LgitGm.Info(new { SetCodeAbortReason = Pv.Get.SetcodeAbortReason.ToJson() });
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }
        #endregion

        private void S2F49_LotDelete(int id)
        {
            try
            {
                var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                _main.StartLotDeleteByHost(cpValues);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_PqChange(int id)
        {
            try
            {
                var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                _main.StartPqChangeByHost(cpValues);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_IdleReasonInputRequest(int id)
        {
            try
            {
                var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                _main.StartIdleReasonReportByHost(cpValues);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_SetCodeOfflineReason(int id)
        {
            try
            {
                var hcack = GetCpValues2(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                Pv.Get.SetcodeOfflineReason = cpValues;
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_OpCall(int id)
        {
            try
            {
                var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                _main.StartOpCallByHost(cpValues);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_Abort(int id)
        {
            try
            {
                var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                _main.StartLotAbortByHost(cpValues);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_Pause(int id)
        {
            try
            {
                var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                _main.StartLotPauseByHost(cpValues);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_Cancel(int id)
        {
            try
            {
                if (Pv.Get.CtData.Mexp == "S2F49" && Pv.Get.CtData.Edid.Contains("CANCEL"))
                {
                    _converstationTimeoutTimer.Enabled = false;
                }

                if (Cfg.Get.IsFsConnection)
                {
                    // 260716 jdh
                    HCACK hcack = HCACK.CanNotDoNow;
                    Dictionary<string, string> cpValues = new Dictionary<string, string>();
                    try
                    {
                        int cnt = GetLOpen(id);
                        {
                            for (int i = 0; i < cnt; i++)
                            {
                                GetLOpen(id);
                                {
                                    string name = GetA(id);
                                    string val = GetA(id);
                                    cpValues.Add(name, val);
                                }
                                GetLClose(id);
                            }
                        }
                        GetLClose(id);
                        hcack = HCACK.OK;
                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.LgitGm.Error(ex);

                        hcack = HCACK.CanNotDoNow;
                    }

                    ReplyS2F50(id, hcack);

                    string eqpId = cpValues?.TryGet("EQPID");
                    string eqpName = cpValues?.TryGet("EQPNAME");
                    string lotId = cpValues?.TryGet("LOTID");
                    string code = cpValues?.TryGet("CANCEL_CODE");
                    string text = cpValues?.TryGet("CANCEL_TEXT");

                    var info = LotInfoListSv.Get.LotList.TryGet(lotId);
                    if (info == null)
                    {
                        info = new LotInfo();
                        info.LotId = lotId;
                    }
                    info.EqpId = eqpId;
                    info.EqpName = eqpName;
                    info.CancelCode = code;
                    info.CancelText = text;

                    _main.StartLotCancelByHost(info);
                }
                else
                {
                    var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                    ReplyS2F50(id, hcack);

                    var lotId = cpValues?.TryGet("LOTID");
                    var code = cpValues?.TryGet("CANCEL_CODE");
                    var text = cpValues?.TryGet("CANCEL_TEXT");

                    var info = LotInfoListSv.Get.LotList.TryGet(lotId);
                    if (info == null)
                    {
                        info = new LotInfo();
                        info.LotId = lotId;
                    }

                    info.CancelCode = code;
                    info.CancelText = text;

                    _main.StartLotCancelByHost(info);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }


        private void S2F49_Start(int id)
        {
            try
            {
                if (Pv.Get.CtData.Mexp == "S2F49" && Pv.Get.CtData.Edid.Contains("START"))
                {
                    _converstationTimeoutTimer.Enabled = false;
                }

                if (Cfg.Get.IsFsConnection)
                {
                    // 260716 jdh
                    HCACK hcack = HCACK.CanNotDoNow;
                    Dictionary<string, string> cpValues = new Dictionary<string, string>();
                    try
                    {
                        int cnt = GetLOpen(id);
                        {
                            for (int i = 0; i < cnt; i++)
                            {
                                GetLOpen(id);
                                {
                                    string name = GetA(id);
                                    string val = GetA(id);
                                    cpValues.Add(name, val);
                                }
                                GetLClose(id);
                            }
                        }
                        GetLClose(id);
                        hcack = HCACK.OK;
                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.LgitGm.Error(ex);

                        hcack = HCACK.CanNotDoNow;
                    }

                    ReplyS2F50(id, hcack);

                    string eqpId = cpValues?.TryGet("EQPID");
                    string eqpName = cpValues?.TryGet("EQPNAME");
                    string lotId = cpValues?.TryGet("LOTID");
                    string procId = cpValues?.TryGet("PROCID");
                    string recipeId = cpValues?.TryGet("RECIPEID");
                    string tq = cpValues?.TryGet("TQ");
                    string pq = cpValues?.TryGet("PQ");

                    var info = Pv.Get.CurrentPPSelectedLotInfo;
                    if (info == null)
                    {
                        info = new LotInfo();
                    }
                    info.EqpId = eqpId;
                    info.EqpName = eqpName;
                    info.LotId = lotId;
                    info.ProcessId = procId;
                    info.TotalQty = tq.ToInt();
                    info.ProcessingQty = pq.ToInt();

                    if (hcack == HCACK.OK)
                    {
                        // 1) START
                        // 2) 레시피 변경
                        // 3) 장비 안정화 (IDLE)
                        // 4) 제품 투입 (EXECUTING)
                        // 5) Lot Process Started Report 보고.

                        _main.StartLotProcess(info);
                    }
                    else
                    {
                        _main.ReactNack(info, hcack.GetEnumStringValue());
                    }
                }
                else
                {
                    var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                    ReplyS2F50(id, hcack);

                    var info = Pv.Get.CurrentPPSelectedLotInfo;
                    //var info = Pv.Get.CurrentLotInfo;
                    if (info == null)
                        info = new LotInfo();
                    info.LotId = cpValues?.TryGet("LOTID");
                    info.ProcessId = cpValues?.TryGet("PROCID");
                    info.RecipeId = cpValues?.TryGet("RECIPEID");
                    info.TotalQty = cpValues?.TryGet("START_TQ")?.ToInt() ?? 0;
                    info.ProcessingQty = cpValues?.TryGet("START_PQ")?.ToInt() ?? 0;

                    if (hcack == HCACK.OK)
                    {
                        // 1) START
                        // 2) 레시피 변경
                        // 3) 장비 안정화 (IDLE)
                        // 4) 제품 투입 (EXECUTING)
                        // 5) Lot Process Started Report 보고.

                        _main.StartLotProcess(info);
                    }
                    else
                    {
                        _main.ReactNack(info, hcack.GetEnumStringValue());
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_PpSelect(int id)
        {
            try
            {
                if (Pv.Get.CtData.Mexp == "S2F49" && Pv.Get.CtData.Edid.Contains("PP_SELECT"))
                {
                    _converstationTimeoutTimer.Enabled = false;
                }

                var hcack = HCACK.OK;

                var cpValues = new Dictionary<string, string>();
                var specInfo = new Dictionary<string, string>();
                var subMtrlInfo = new Dictionary<string, string>();
                if (Cfg.Get.IsFsConnection)
                {
                    // 260716 jdh
                    int cnt = GetLOpen(id);
                    {
                        for (int i = 0; i < cnt - 2; i++)
                        {
                            GetLOpen(id);
                            {
                                GetCpValue(id, ref cpValues);
                            }
                            GetLClose(id);
                        }

                        GetLOpen(id);
                        {
                            string name = GetA(id);
                            int listCount = GetLOpen(id);
                            {
                                for (int j = 0; j < listCount; j++)
                                {
                                    GetLOpen(id);
                                    {
                                        GetCpValue(id, ref specInfo);
                                    }
                                    GetLClose(id);
                                }
                            }
                            GetLClose(id);
                        }
                        GetLClose(id);

                        GetLOpen(id);
                        {
                            string name = GetA(id);
                            int listCount = GetLOpen(id);
                            {
                                for (int j = 0; j < listCount; j++)
                                {
                                    GetLOpen(id);
                                    {
                                        GetCpValue(id, ref subMtrlInfo);
                                    }
                                    GetLClose(id);
                                }
                            }
                            GetLClose(id);
                        }
                        GetLClose(id);
                    }
                    GetLClose(id);

                    string eqpId = cpValues?.TryGet("EQPID");
                    string eqpName = cpValues?.TryGet("EQPNAME");
                    string lotId = cpValues?.TryGet("LOTID");
                    string procId = cpValues?.TryGet("PROCID");
                    string procSeq = cpValues?.TryGet("PROCSEQ");
                    string wipseq = cpValues?.TryGet("WIPSEQ");
                    string recipeId = cpValues?.TryGet("RECIPEID");
                    string prodId = cpValues?.TryGet("PRODID");
                    string tq = cpValues?.TryGet("TQ");
                    string pq = cpValues?.TryGet("PQ");
                    string userConfirm = cpValues?.TryGet("ENABLE_USER_CONFIRM");

                    var lotInfo = new LotInfo()
                    {
                        EqpId = eqpId, // 260716 jdh
                        EqpName = eqpName, // 260716 jdh
                        LotId = lotId,
                        ProcessId = procId,
                        ProcessSeq = (byte)procSeq.ToInt(),
                        WipSeq = wipseq.ToInt(),
                        RecipeId = recipeId,
                        ProductId = prodId,
                        TotalQty = tq.ToInt(),
                        ProcessingQty = pq.ToInt(),
                        StartOrder = 1,
                        StartFlag = (byte)Pv.Get.LatestControlState,//(byte)GetSvValue(Svid.CurrentControlState).ToInt(),
                        UserLotConfirmedResult = 0,
                        LotSplit = "N",
                        SpecInfo = specInfo,
                        SubMtrlInfo = subMtrlInfo, // 260716
                    };

                    if (!Pv.Get.GetJobNameList().Contains(recipeId))
                    {
                        hcack = HCACK.InvalidObject;
                    }

                    ReplyS2F50(id, hcack);

                    if (hcack == HCACK.OK)
                    {
                        _main.ReactAck_S2F49_PPSelect(lotInfo, userConfirm);
                    }
                    else
                    {
                        _main.ReactNack(lotInfo, hcack.GetEnumStringValue());
                    }
                }
                else
                {
                    GetLOpen(id);
                    {
                        for (int i = 0; i < 9; i++)
                        {
                            GetLOpen(id);
                            {
                                GetCpValue(id, ref cpValues);
                            }
                            GetLClose(id);
                        }
                        GetLOpen(id);
                        {
                            var name = GetA(id);
                            var listCount = GetLOpen(id);
                            {
                                for (int j = 0; j < listCount; j++)
                                {
                                    GetLOpen(id);
                                    {
                                        GetCpValue(id, ref specInfo);
                                    }
                                    GetLClose(id);
                                }
                            }
                            GetLClose(id);
                        }
                        GetLClose(id);
                    }
                    GetLClose(id);

                    var lotId = cpValues?.TryGet("LOTID");
                    var procId = cpValues?.TryGet("PROCID");
                    var procSeq = cpValues?.TryGet("PROCSEQ");
                    var recipeId = cpValues?.TryGet("RECIPEID");
                    var prodId = cpValues?.TryGet("PRODID");
                    var tq = cpValues?.TryGet("TQ");
                    var pq = cpValues?.TryGet("PQ");
                    var lotType = cpValues?.TryGet("LOT_RUNNING_TYPE");
                    var userConfirm = cpValues?.TryGet("ENABLE_USER_CONFIRM");

                    var lotInfo = new LotInfo()
                    {
                        LotId = lotId,
                        LotRunningType = (byte)lotType.ToInt(),
                        ProductId = prodId,
                        RecipeId = recipeId,
                        ProcessId = procId,
                        ProcessSeq = (byte)procSeq.ToInt(),
                        TotalQty = tq.ToInt(),
                        ProcessingQty = pq.ToInt(),
                        StartOrder = 1,
                        StartFlag = (byte)Pv.Get.LatestControlState,//(byte)GetSvValue(Svid.CurrentControlState).ToInt(),
                        UserLotConfirmedResult = 0,
                        LotSplit = "N",
                        SpecInfo = specInfo,
                    };

                    if (!Pv.Get.GetJobNameList().Contains(recipeId))
                    {
                        hcack = HCACK.InvalidObject;
                    }

                    ReplyS2F50(id, hcack);

                    if (hcack == HCACK.OK)
                    {
                        _main.ReactAck_S2F49_PPSelect(lotInfo, userConfirm);
                    }
                    else
                    {
                        _main.ReactNack(lotInfo, hcack.GetEnumStringValue());
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void S2F49_CtrlStateChgReq(int id)
        {
            try
            {
                if (Pv.Get.CtData.Mexp == "S2F49" && Pv.Get.CtData.Edid == "CTRLSTATE_CHG_REQ")
                {
                    _converstationTimeoutTimer.Enabled = false;
                }

                var hcack = GetCpValues(id, out Dictionary<string, string> cpValues);
                ReplyS2F50(id, hcack);

                _main.StartOfflineRequestByHost(cpValues);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }
        #endregion

        private void ReplyS2F50(int id, HCACK hcack)
        {
            try
            {
                int rid = Gem.CreateReplyMsg(id);
                Gem.OpenListItem(rid);
                {
                    AddB(rid, (byte)hcack);
                    Gem.OpenListItem(rid);
                    {
                        // pp-select에서 recipe id 만 체크해서 문제가 있을 경우 추가한다.
                    }
                    Gem.CloseListItem(rid);
                }
                Gem.CloseListItem(rid);
                Gem.SendMsg(rid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }
        #endregion

        #region S7

        protected override void OnReceiveS7F17_DeleteRecipe(int id, short wbit, int length)
        {
            try
            {
                var ppids = new List<string>();

                int cnt = GetLOpen(id);
                {
                    for (int i = 0; i < cnt; i++)
                    {
                        ppids.Add(GetA(id));
                    }
                }
                GetLClose(id);

                // Accepted,
                // PermissionNotGranted,
                // LengthError,
                // MatrixOverflow,
                // PPIDNotFound,
                // UnsupportedMode,
                // InitiatedForAsynchronousCompletion,
                // StorageLimitError,

                ReplyS7F18_DeleteProcessProgramAcknowledge(id, ACKC7.Accepted);

                for (int i = 0; i < ppids?.Count; i++)
                {
                    _main.StartJobDeleteRequestByHost(ppids[i]);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void ReplyS7F18_DeleteProcessProgramAcknowledge(int id, ACKC7 ack)
        {
            try
            {
                var rid = ReplyMsg(id);
                {
                    AddB(rid, (byte)ack);
                }
                SendMsg(rid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        protected override void OnReceiveS7F19_RequestRecipeList(int id, short wbit, int length)
        {
            ReplyS7F20_CurrentEPPDData(id);
        }

        private void ReplyS7F20_CurrentEPPDData(int id)
        {
            try
            {
                int rid = ReplyMsg(id);
                {
                    var list = Pv.Get.GetJobNameList();
                    AddLOpen(rid);
                    {
                        for (int i = 0; i < list?.Length; i++)
                        {
                            AddA(rid, list[i]);
                        }
                    }
                    AddLClose(rid);
                }
                SendMsg(rid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        // download by host.
        protected override void OnReceiveS7F23_FormattedPPSend(int id, short wbit, int length)
        {
            try
            {
                var paramList = new Dictionary<string, string>();
                var ppid = "";
                var code = "";


                GetLOpen(id);
                {
                    ppid = GetA(id);
                    var mdln = GetA(id);
                    var softrev = GetA(id);
                    GetLOpen(id);
                    {
                        GetLOpen(id);
                        {
                            code = GetA(id);

                            int count1 = GetLOpen(id);
                            {
                                for (int j = 0; j < count1; j++)
                                {
                                    GetLOpen(id);
                                    {
                                        var name = GetA(id);
                                        string value = "";
                                        Gem.GetItem(id, ref value);
                                        //var value = GetA(id);

                                        paramList.Add(name, value);
                                    }
                                    GetLClose(id);
                                }
                            }
                            GetLClose(id);
                        }
                        GetLClose(id);
                    }
                    GetLClose(id);
                }
                GetLClose(id);

                var ack = ACKC7.Accepted;
                //if (!Pv.Get.GetJobNameList().Contains(ppid))
                //{
                //    ack = ACKC7.PPIDNotFound;
                //}

                ReplyS7F24_FormattedPPAcknowledge(id, ack);

                if (ack != ACKC7.Accepted)
                {
                    _main.ReactNack(Pv.Get.CurrentPPSelectedLotInfo, ack.GetEnumStringValue());
                }

                _main.StartDownloadJobParamsByHost(ppid, code, paramList);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void ReplyS7F24_FormattedPPAcknowledge(int id, ACKC7 ack)
        {
            try
            {
                var rid = ReplyMsg(id);
                {
                    AddB(rid, (byte)ack);
                }
                SendMsg(rid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        // upload by equipment.
        public void SendS7F23_FormattedPPSend(string ppid)
        {
            try
            {
                var jobFilePath = System.IO.Path.Combine(Pv.Get.JobDirPath, $"{ppid}.tsm");
                var recipeInfo = Recipe.Load(jobFilePath);

                var ccode = "";
                var id = CreateMsg(7, 23);
                {
                    AddLOpen(id);
                    {
                        AddA(id, ppid);
                        AddA(id, Cfg.Get.ModelName);
                        AddA(id, Cfg.Get.SoftRev);
                        AddLOpen(id);
                        {
                            AddLOpen(id);
                            {
                                AddA(id, ccode);
                                AddLOpen(id);
                                {
                                    for (int j = 0; j < recipeInfo?.Count; j++)
                                    {
                                        AddLOpen(id);
                                        {
                                            AddA(id, recipeInfo.ElementAt(j).Key);
                                            AddA(id, recipeInfo.ElementAt(j).Value);
                                        }
                                        AddLClose(id);
                                    }
                                }
                                AddLClose(id);
                            }
                            AddLClose(id);
                        }
                        AddLClose(id);
                    }
                    AddLClose(id);
                }
                SendMsg(id);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        protected override void OnReceiveS7F24_FormattedPPAcknowledge(int id, short wbit, int length)
        {
            var ack = GetB(id);
        }

        // upload by host.
        protected override void OnReceiveS7F25_UploadRecipe(int id, short wbit, int length)
        {
            var ppid = GetA(id);

            ReplyS7F26_FormattedPPData(id, ppid);
        }

        private void ReplyS7F26_FormattedPPData(int id, string ppid)
        {
            try
            {
                var jobFilePath = System.IO.Path.Combine(Pv.Get.JobDirPath, $"{ppid}.tsm");
                var recipeInfo = Recipe.Load(jobFilePath);

                var ccode = "";
                var rid = ReplyMsg(id);

                AddLOpen(rid);
                {
                    AddA(rid, ppid);
                    AddA(rid, Cfg.Get.ModelName);
                    AddA(rid, Cfg.Get.SoftRev);
                    AddLOpen(rid);
                    {
                        AddLOpen(rid);
                        {
                            AddA(rid, ccode);
                            AddLOpen(rid);
                            {
                                for (int j = 0; j < recipeInfo?.Count; j++)
                                {
                                    var key = recipeInfo.ElementAt(j).Key;
                                    var list = UploadRecipeParameterListSv.Get.UploadParameterList.TryGet(ppid);
                                    if (list == null || list.ContainsKey(key))
                                    {
                                        AddLOpen(rid);
                                        {
                                            AddA(rid, key);
                                            switch (key)
                                            {
                                                case "RECIPE_FILE_SAVED_FOLDER":
                                                    AddA(rid, recipeInfo.ElementAt(j).Value);
                                                    break;
                                                case "RECIPE_FILE_NAME":
                                                    AddA(rid, recipeInfo.ElementAt(j).Value);
                                                    break;
                                                case "CONVEYOR_SPEED_UNIT":
                                                    AddA(rid, recipeInfo.ElementAt(j).Value);
                                                    break;
                                                case "O2_MODE":
                                                    AddA(rid, recipeInfo.ElementAt(j).Value);
                                                    break;
                                                case "O2_UNIT":
                                                    AddA(rid, recipeInfo.ElementAt(j).Value);
                                                    break;
                                                case "BLOWER_FAN_SPEED_UNIT":
                                                    AddA(rid, recipeInfo.ElementAt(j).Value);
                                                    break;
                                                case "ONLY_COOL_FAN_1":
                                                    AddB(rid, recipeInfo.ElementAt(j).Value.ToByte());
                                                    break;
                                                default:
                                                    AddF4(rid, recipeInfo.ElementAt(j).Value.ToFloat());
                                                    break;
                                            }
                                        }
                                        AddLClose(rid);
                                    }
                                }
                            }
                            AddLClose(rid);
                        }
                        AddLClose(rid);
                    }
                    AddLClose(rid);
                }
                AddLClose(rid);

                SendMsg(rid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        // download by equipment.
        public void SendS7F25_FormattedPPRequest(string ppid)
        {
            var id = CreateMsg(7, 25);
            {
                AddA(id, ppid);
            }
            SendMsgEx(id);
        }

        protected override void OnReceiveS7F26_DownloadRecipe(int id, short wbit, int length)
        {
            try
            {
                var paramList = new Dictionary<string, string>();
                var ppid = "";
                var code = "";

                GetLOpen(id);
                {
                    ppid = GetA(id);
                    var mdln = GetA(id);
                    var softrev = GetA(id);
                    GetLOpen(id);
                    {
                        GetLOpen(id);
                        {
                            code = GetA(id);

                            int count1 = GetLOpen(id);
                            {
                                for (int j = 0; j < count1; j++)
                                {
                                    GetLOpen(id);
                                    {
                                        var name = GetA(id);
                                        //var value = GetA(id);
                                        string value = "";
                                        Gem.GetItem(id, ref value);

                                        paramList.Add(name, value);
                                    }
                                    GetLClose(id);
                                }
                            }
                            GetLClose(id);
                        }
                        GetLClose(id);
                    }
                    GetLClose(id);
                }
                GetLClose(id);

                _main.StartJobDownloadByHost(ppid, paramList);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        #endregion

        #region S9
        public void SendS9F13(string mexp, string edid)
        {
            var id = CreateMsg(9, 13, 0);
            {
                AddLOpen(id);
                {
                    AddA(id, mexp);
                    AddA(id, edid);
                }
                AddLClose(id);
            }

            SendMsg(id);
        }

        // CEID 정보 매칭 및 얻기를 위해 사용.
        //private ManagerEvent _pManagerEvent = new ManagerEvent();
        private Dictionary<int, int> _t3RetryInfos = new Dictionary<int, int>();

        // 메시지 정보를 얻기 위해 사용.
        //private T3Item _T3Item = new T3Item();
        private void OnS9F9(int id)
        {
            try
            {
                short nStream = 0, nFunction = 0, nWbit = 0;
                int nLength = 0, sysByte = 0;

                Gem.GetMsgInfo(id, ref nStream, ref nFunction, ref nWbit, ref nLength);
                sysByte = (int)Gem.GetSysByte(id);

                var ceid = _t3RetryInfos.TryGet(sysByte);
                _t3RetryInfos.TryRemove(sysByte);
                if ((nStream == 6) && (nFunction == 11))
                {
                    // 260706 jdh
                    if (Cfg.Get.IsFsConnection)
                    {
                        if (ceid == Ceid.OfflineChangedReport.ToInt() ||
                            ceid == Ceid.OnlineLocalChangedReport.ToInt() ||
                            ceid == Ceid.OnlineRemoteChangedReport.ToInt())
                        {
                            Send_T3TimeoutReport(1);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.FS_LoadedLotDataReport.ToInt())
                        {
                            Send_T3TimeoutReport(3);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.FS_ProcessProgramSelectedReport.ToInt())
                        {
                            Send_T3TimeoutReport(4);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.FS_LotProcessStartedReport.ToInt())
                        {
                            Send_T3TimeoutReport(5);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.FS_LotProcessCompletedReport.ToInt())
                        {
                            Send_T3TimeoutReport(6);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.FS_LotDeletedReport.ToInt())
                        {
                            Send_T3TimeoutReport(7);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.FS_LotPQChangedReport.ToInt())
                        {
                            Send_T3TimeoutReport(8);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else
                        {
                            CloseMsg(id);
                        }
                    }
                    else
                    {
                        if (ceid == Ceid.OfflineChangedReport.ToInt() ||
                            ceid == Ceid.OnlineLocalChangedReport.ToInt() ||
                            ceid == Ceid.OnlineRemoteChangedReport.ToInt())
                        {
                            Send_T3TimeoutReport(1);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.LoadedLotDataReport.ToInt())
                        {
                            Send_T3TimeoutReport(3);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.ProcessProgramSelectedReport.ToInt())
                        {
                            Send_T3TimeoutReport(4);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.LotProcessStartedReport.ToInt())
                        {
                            Send_T3TimeoutReport(5);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.LotProcessCompletedReport.ToInt())
                        {
                            Send_T3TimeoutReport(6);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.LotDeletedReport.ToInt())
                        {
                            Send_T3TimeoutReport(7);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else if (ceid == Ceid.LotPQChangedReport.ToInt())
                        {
                            Send_T3TimeoutReport(8);
                            _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                        }
                        else
                        {
                            CloseMsg(id);
                        }
                    }
                }
                else if (nStream == 2 && nFunction == 17)
                {
                    Send_T3TimeoutReport(2);
                    _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                }
                else if (nStream == 7 && nFunction == 25)
                {
                    Send_T3TimeoutReport(9);
                    _main?.ShowT3TimeoutForm(nStream, nFunction, ceid, sysByte, id);
                }
                else
                {
                    CloseMsg(id);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }
        #endregion

        #region S10
        private void SendS10F1(byte tid, string text)
        {
            int id = CreateMsg(10, 1);
            {
                AddLOpen(id);
                {
                    AddB(id, tid);
                    AddA(id, text);
                }
                AddLClose(id);
            }
            SendMsg(id);
        }

        protected override void OnS10F2Received(int id, short wbit, int length)
        {
            var ack = GetB(id);
        }

        protected override void OnS10F3Received(int id, short wbit, int length)
        {
            try
            {
                short tid;
                string text;

                GetLOpen(id);
                {
                    tid = GetB(id);
                    text = GetA(id);
                }
                GetLClose(id);

                ReplyS10F4(id, ACK10.AcceptedForDisplay);

                _main.StartTerminalMessageDisplayByHost(text);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void ReplyS10F4(int id, ACK10 ack)
        {
            int rid = ReplyMsg(id);
            {
                // 0 - accepted for display
                // 1 - message will not be displayed
                // 2 - terminal not available
                AddB(rid, (byte)ack);
            }
            SendMsg(rid);
        }
        #endregion

        private void GetCpValue(int id, ref Dictionary<string, string> cpValues)
        {
            GetLOpen(id);
            {
                var name = GetA(id);
                var value = GetA(id);
                cpValues.Add(name, value);
            }
            GetLClose(id);
        }

        private HCACK GetCpValues(int id, out Dictionary<string, string> cpValues)
        {
            cpValues = new Dictionary<string, string>();

            try
            {
                var count = GetLOpen(id);
                {
                    for (int i = 0; i < count; i++)
                    {
                        GetLOpen(id);
                        {
                            var name = GetA(id);
                            var value = "";
                            Gem.GetItem(id, ref value);
                            cpValues.Add(name, value);
                            //switch (GetNextItemFormat(id))
                            //{
                            //    case FORMAT.A:
                            //        cpValues.Add(name, GetA(id));
                            //        break;

                            //    case FORMAT.U1:
                            //        cpValues.Add(name, GetU1(id).ToString());
                            //        break;
                            //}
                        }
                        GetLClose(id);
                    }
                }
                GetLClose(id);

                return HCACK.OK;
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);

                return HCACK.CanNotDoNow;
            }
        }

        private HCACK GetCpValues2(int id, out Dictionary<string, string> cpValues)
        {
            cpValues = new Dictionary<string, string>();

            try
            {
                if (Cfg.Get.IsFsConnection)
                {
                    // 260708 jdh
                    // List L3
                    int cnt1 = GetLOpen(id);
                    {
                        // EQP ID L2
                        // A EQPID
                        // A '~~~~'
                        GetLOpen(id);
                        {
                        }
                        GetLClose(id);
                        // EQP NAME L2
                        // A EQPNAME
                        // A 'Reflow #8'
                        GetLOpen(id);
                        {
                        }
                        GetLClose(id);
                        // List L2
                        GetLOpen(id);
                        {
                            // REASON
                            // A 'IDLE_REASON'
                            string reason = GetA(id);
                            // List L28
                            int cnt3 = GetLOpen(id);
                            {
                                // List L2
                                for (int i = 0; i < cnt3; i++)
                                {
                                    GetLOpen(id);
                                    {
                                        // A 'BA001'
                                        // A '휴무일'
                                        string name = GetA(id);
                                        string value = GetA(id);
                                        cpValues.Add(name, value);
                                    }
                                    GetLClose(id);
                                }
                            }
                            GetLClose(id);
                        }
                        GetLClose(id);
                    }
                    GetLClose(id);
                }
                else
                {
                    GetLOpen(id);
                    {
                        GetLOpen(id);
                        {
                            GetA(id);
                            var count2 = GetLOpen(id);
                            {
                                for (int i = 0; i < count2; i++)
                                {
                                    GetLOpen(id);
                                    {
                                        //cpValues.Add(GetA(id), GetA(id));
                                        var name = GetA(id);
                                        var value = "";
                                        Gem.GetItem(id, ref value);
                                        cpValues.Add(name, value);
                                    }
                                    GetLClose(id);
                                }
                            }
                            GetLClose(id);
                        }
                        GetLClose(id);
                    }
                    GetLClose(id);
                }
                return HCACK.OK;
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);

                return HCACK.CanNotDoNow;
            }
        }
    }
}
