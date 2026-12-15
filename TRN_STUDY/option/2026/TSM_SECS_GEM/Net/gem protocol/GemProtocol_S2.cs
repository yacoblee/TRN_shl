using GEM2_STANDARD;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;
using TsmStandardSecsGem.Main;

namespace TsmStandardSecsGem
{
    partial class GemProtocol
    {
        /// <summary>
        /// TSM Standard 기본 범위에 포함되지 않은 시간 설정 요청을 거절한다.
        /// </summary>
        protected override void OnS2F31Received(int id, short wbit, int length)
        {
            string requestedTime = string.Empty;

            try
            {
                requestedTime = ReadSecsItemAsString(id);
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
            }

            Debugs.Get.TsmStandardSecsGem.Info(new { id, wbit, length, requestedTime, tiack = TsmStandardSecsGemPolicy.TimeSetRejectedTiack });
            ReplyS2F32(id, TsmStandardSecsGemPolicy.TimeSetRejectedTiack);
        }

        protected virtual void ReplyS2F32(int id, byte tiack)
        {
            using (var reply = new ReplyMsg(Gem, id))
            {
                AddB(reply.ReplyId, tiack);
            }
        }

        /// <summary>
        /// Host의 ECID 변경 요청은 기본 인터페이스에서 허용하지 않고 명확히 거절한다.
        /// </summary>
        protected override void OnS2F15Received(int id, short wbit, int length)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { id, wbit, length, Rejected = "ECID write not enabled by default" });
            ReplyS2F16(id, 1);
        }

        /// <summary>
        /// S2F15에 대한 ECID 변경 거절 응답을 보낸다.
        /// </summary>
        protected virtual void ReplyS2F16(int id, byte ack)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ack });
            using (var reply = new ReplyMsg(Gem, id))
            {
                var rid = reply.ReplyId;
                AddB(rid, ack);
            }
        }

        /// <summary>
        /// Host가 정의한 Report 구성은 GEM 라이브러리 자동 응답 흐름으로 처리한다.
        /// </summary>
        protected override void OnS2F33DefineReportReceived(int id, short wbit, int length)
        {
            ResetAutoReply(id);
        }

        /// <summary>
        /// Host가 연결한 Event/Report 구성은 GEM 라이브러리 자동 응답 흐름으로 처리한다.
        /// </summary>
        protected override void OnS2F35LinkEventReceived(int id, short wbit, int length)
        {
            ResetAutoReply(id);
        }

        /// <summary>
        /// Host가 Event Report 사용/미사용을 바꾸는 요청은 GEM 라이브러리 자동 응답 흐름으로 처리한다.
        /// </summary>
        protected override void OnS2F37Received(int id, short wbit, int length)
        {
            ResetAutoReply(id);
        }

        /// <summary>
        /// Host의 S2F41 원격 명령을 파싱하고 TsmStandardSecsGem 명령 처리기로 분기한다.
        /// </summary>
        protected override void OnS2F41Received(int id, short wbit, int length)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            string rcmd;
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            GetLOpen(id);
            {
                rcmd = ReadSecsItemAsString(id);
                var count = GetLOpen(id);
                {
                    for (int i = 0; i < count; i++)
                    {
                        GetLOpen(id);
                        {
                            var cpname = ReadSecsItemAsString(id);
                            var value = ReadSecsItemAsString(id);
                            if (!cpname.IsNullOrEmpty())
                                values[cpname] = value;
                        }
                        GetLClose(id);
                    }
                }
                GetLClose(id);
            }
            GetLClose(id);

            Debugs.Get.TsmStandardSecsGem.Info(new { values = values.ToJson() });

            switch (NormalizeRemoteCommand(rcmd))
            {
                case TsmStandardSecsGemPolicy.RcmdStart: HandleReflowModeCommand(id, values, TsmStandardSecsGemPolicy.RcmdStart, REFLOW_MODE.AUTO); break;
                case TsmStandardSecsGemPolicy.RcmdAutoStop: HandleReflowModeCommand(id, values, TsmStandardSecsGemPolicy.RcmdAutoStop, REFLOW_MODE.AUTOSTOP); break;
                case TsmStandardSecsGemPolicy.RcmdPpSelect: HandlePPSelect(id, values); break;
                default:
                    Debugs.Get.TsmStandardSecsGem.Info(new { UnsupportedRCMD = rcmd });
                    SendS2F42(id, HCACK.InvalidObject, new Dictionary<string, CPACK>());
                    break;
            }
        }

        /// <summary>
        /// Host가 보낸 CPNAME/CPVAL 형식을 문자열로 읽어 TsmStandardSecsGem 문서 기준 검증 로직에 넘긴다.
        /// Reads Host-sent CPNAME/CPVAL items as strings before the TsmStandardSecsGem document validation logic.
        /// </summary>
        private string ReadSecsItemAsString(int id)
        {
            var value = GetItem(id);
            return value == null ? string.Empty : value.Trim();
        }

        internal static string NormalizeRemoteCommand(string rcmd)
        {
            var key = (rcmd ?? string.Empty).Trim().ToUpperInvariant();

            switch (key)
            {
                case "START":
                    return TsmStandardSecsGemPolicy.RcmdStart;
                case "AUTOSTOP":
                    return TsmStandardSecsGemPolicy.RcmdAutoStop;
                case "PP_SELECT":
                    return TsmStandardSecsGemPolicy.RcmdPpSelect;
                default:
                    return key;
            }
        }

        internal static string NormalizeSecsToken(string value)
        {
            if (value.IsNullOrEmpty())
                return string.Empty;

            return new string(value
                .Where(char.IsLetterOrDigit)
                .Select(char.ToUpperInvariant)
                .ToArray());
        }

        /// <summary>
        /// S2F41 원격 명령 응답을 보낸다.
        /// </summary>
        private void SendS2F42(int id, HCACK hcack, Dictionary<string, CPACK> results)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { id, hcack, results = results.ToJson() });

            if (results == null)
                results = new Dictionary<string, CPACK>();

            using (var reply = new ReplyMsg(Gem, id))
            {
                var rid = reply.ReplyId;

                AddLOpen(rid);
                {
                    AddB(rid, (byte)hcack);
                    AddLOpen(rid);
                    {
                        for (int i = 0; i < results.Count; i++)
                        {
                            var item = results.ElementAt(i);
                            AddLOpen(rid);
                            {
                                AddA(rid, item.Key);
                                AddB(rid, (byte)item.Value);
                            }
                            AddLClose(rid);
                        }
                    }
                    AddLClose(rid);
                }
                AddLClose(rid);
            }
        }


        /// <summary>
        /// Handles a site-enabled Host request to change the Reflow operation mode.
        /// The MMI ChangeReflowMode API remains the final authority for equipment safety conditions.
        /// </summary>
        private void HandleReflowModeCommand(
            int id,
            Dictionary<string, string> values,
            string command,
            REFLOW_MODE targetMode)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ID = id, Command = command, TargetMode = targetMode, Values = values.ToJson() });

            var results = new Dictionary<string, CPACK>();
            if (values.ContainsKey("COMMENT"))
                results["COMMENT"] = values["COMMENT"].IsNullOrEmpty() ? CPACK.IllegalValueForCpval : CPACK.Ok;

            if (!CFG.Get.EnableRestrictedStartCommand)
            {
                Debugs.Get.TsmStandardSecsGem.Info(command + " rejected: remote operation mode commands are disabled by site configuration.");
                SendS2F42(id, HCACK.CanNotDoNow, results);
                return;
            }

            if (_controlStatus != EControlState.Remote)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { MODE_CHANGE_REJECTED = command, TargetMode = targetMode, _controlStatus });
                SendS2F42(id, HCACK.CanNotDoNow, results);
                return;
            }

            try
            {
                if (!_rf.ChangeReflowMode(targetMode))
                {
                    Debugs.Get.TsmStandardSecsGem.Info(command + " rejected: the equipment cannot change to " + targetMode + " in its current state.");
                    SendS2F42(id, HCACK.CanNotDoNow, results);
                    return;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
                SendS2F42(id, HCACK.CanNotDoNow, results);
                return;
            }

            SendS2F42(id, HCACK.OK, results);
        }

        /// <summary>
        /// CONTROL_MODE 원격 명령을 처리한다.
        /// </summary>
        private void HandleControlMode(int id, Dictionary<string, string> values)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ID = id, Values = values.ToJson() });

            var results = new Dictionary<string, CPACK>();

            if (!CFG.Get.EnableRestrictedControlModeCommand)
            {
                Debugs.Get.TsmStandardSecsGem.Info("CONTROL_MODE rejected: restricted / disabled by default.");
                SendS2F42(id, (HCACK)2, results);
                return;
            }

            if (!values.ContainsKey("MODE"))
            {
                results["MODE"] = CPACK.IllegalFormatForCpval;
                SendS2F42(id, HCACK.ParameterError, results);
                return;
            }

            var mode = values["MODE"].ToInt();
            if (mode != 1 && mode != 4 && mode != 5)
            {
                results["MODE"] = CPACK.IllegalValueForCpval;
                SendS2F42(id, HCACK.ParameterError, results);
                return;
            }

            results["MODE"] = CPACK.Ok;
            SendS2F42(id, HCACK.OK, results);

            switch (mode)
            {
                case 1: ChangeControlState(ControlState.Offline); break;
                case 4: ChangeControlState(ControlState.Local); break;
                case 5: ChangeControlState(ControlState.Remote); break;
            }
        }

        /// <summary>
        /// Host가 내려준 PCB 투입 승인 결과를 처리한다.
        /// </summary>
        private void HandlePcbLoadConfirm(int id, Dictionary<string, string> values)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ID = id, Values = values.ToJson() });

            try
            {
                var isAlarmed = IsEquipmentAlarmed();
                if (!CanAcceptHostPcbLoadConfirm(_controlStatus, isAlarmed))
                {
                    var rejectedResults = new Dictionary<string, CPACK>(StringComparer.OrdinalIgnoreCase);
                    Debugs.Get.TsmStandardSecsGem.Info(new
                    {
                        PCB_LOAD_CONFIRM_REJECTED = true,
                        Reason = "Control state is not Remote or equipment is alarmed.",
                        ControlStatus = _controlStatus,
                        IsAlarmed = isAlarmed,
                    });
                    SendS2F42(id, HCACK.CanNotDoNow, rejectedResults);
                    return;
                }

                var validation = BuildPcbLoadConfirmInfo(values, laneNo => GetPcbLoadState(laneNo) != null);
                var info = validation.Info;
                var results = validation.Results;

                if (validation.HasParameterError)
                {
                    SendS2F42(id, HCACK.ParameterError, results);
                    return;
                }

                if (string.Equals(info.ConfirmFlag, TsmStandardSecsGemPolicy.ConfirmRecipeChange, StringComparison.OrdinalIgnoreCase))
                {
                    Debugs.Get.TsmStandardSecsGem.Info(new
                    {
                        PCB_LOAD_CONFIRM_REJECTED = true,
                        Reason = "Recipe change through PCB_LOAD_CONFIRM is not enabled.",
                    });
                    SendS2F42(id, HCACK.CanNotDoNow, results);
                    return;
                }

                HCACK recipeRejectAck;
                if (!ValidatePcbLoadConfirmRecipe(info, results, validation.RecipeKey, out recipeRejectAck))
                {
                    SendS2F42(id, recipeRejectAck, results);
                    return;
                }

                if (!CFG.Get.RequirePcbLoadConfirm)
                {
                    Debugs.Get.TsmStandardSecsGem.Info(new
                    {
                        PCB_LOAD_CONFIRM_COMPATIBILITY_ONLY = true,
                        Reason = "Barcode and PLC/SMEMA load-blocking are not available at the current field setup.",
                        info.PcbId,
                        info.LotId,
                        info.RecipeName,
                        info.LaneNo,
                    });
                    SendS2F42(id, HCACK.OK, results);
                    return;
                }

                if (!ReceivePcbLoadConfirm(info))
                {
                    SendS2F42(id, HCACK.CanNotDoNow, results);
                    return;
                }

                SendS2F42(id, HCACK.OK, results);
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
            }
        }

        /// <summary>
        /// Appendix G 기준 PCB_LOAD_CONFIRM CPNAME/CPVAL 쌍을 파싱하고 검증한다.
        /// Parses and validates Appendix G PCB_LOAD_CONFIRM CPNAME/CPVAL pairs.
        /// 운영 S2F41 처리기와 로컬 self-test가 같은 메서드를 사용하므로
        /// 테스트 계약이 런타임 동작과 어긋나지 않는다.
        /// The production S2F41 handler and local self-test use this same method so the
        /// test contract cannot drift away from runtime behavior.
        /// </summary>
        internal static PcbLoadConfirmValidation BuildPcbLoadConfirmInfo(Dictionary<string, string> values, Func<int, bool> isLaneAllowed)
        {
            var info = new PcbLoadConfirmInfo { ConfirmFlag = TsmStandardSecsGemPolicy.ConfirmAccept };
            var results = new Dictionary<string, CPACK>(StringComparer.OrdinalIgnoreCase);
            string cpname;
            string cpval;
            string confirmFlagKey = string.Empty;
            string pcbIdKey = string.Empty;
            string lotIdKey = string.Empty;
            string recipeKey = string.Empty;
            string laneKey = string.Empty;

            if (values == null)
                values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (TryGetFirstValue(values, out cpname, out cpval, TsmStandardSecsGemPolicy.CpConfirmFlagAliases))
            {
                confirmFlagKey = cpname;
                info.ConfirmFlag = NormalizePcbLoadConfirmFlag(cpval);
                results[cpname] = CPACK.Ok;
            }
            if (TryGetFirstValue(values, out cpname, out cpval, TsmStandardSecsGemPolicy.CpPcbIdAliases))
            {
                pcbIdKey = cpname;
                info.PcbId = cpval;
                results[cpname] = CPACK.Ok;
            }
            if (TryGetFirstValue(values, out cpname, out cpval, TsmStandardSecsGemPolicy.CpLotIdAliases))
            {
                lotIdKey = cpname;
                info.LotId = cpval;
                results[cpname] = CPACK.Ok;
            }
            if (TryGetFirstValue(values, out cpname, out cpval, TsmStandardSecsGemPolicy.CpOperIdAliases))
            {
                info.OperId = cpval;
                results[cpname] = CPACK.Ok;
            }
            if (TryGetFirstValue(values, out cpname, out cpval, TsmStandardSecsGemPolicy.CpProdIdAliases))
            {
                info.ProdId = cpval;
                results[cpname] = CPACK.Ok;
            }
            if (TryGetFirstValue(values, out cpname, out cpval, TsmStandardSecsGemPolicy.CpRecipeAliases))
            {
                recipeKey = cpname;
                info.RecipeName = NormalizeRecipeName(cpval);
                results[cpname] = CPACK.Ok;
            }
            if (info.RecipeName.IsNullOrEmpty() && !info.LotId.IsNullOrEmpty())
            {
                recipeKey = lotIdKey;
                info.RecipeName = NormalizeRecipeName(info.LotId);
            }
            if (TryGetFirstValue(values, out cpname, out cpval, TsmStandardSecsGemPolicy.CpLaneAliases))
            {
                laneKey = cpname;
                info.LaneNo = cpval;
                results[cpname] = CPACK.Ok;
            }
            if (TryGetFirstValue(values, out cpname, out cpval, TsmStandardSecsGemPolicy.CpConfirmMsgAliases))
            {
                info.ConfirmMsg = cpval;
                results[cpname] = CPACK.Ok;
            }

            var laneNo = ParsePcbLoadLaneNo(info.LaneNo);
            ValidateOptionalParam(results, pcbIdKey, info.PcbId);
            ValidateOptionalParam(results, lotIdKey, info.LotId);
            ValidateOptionalParam(results, recipeKey, info.RecipeName);

            if (isLaneAllowed == null)
                isLaneAllowed = lane => lane > 0 && lane <= TsmStandardSecsGemPolicy.LaneCount;

            if (!laneKey.IsNullOrEmpty())
            {
                if (info.LaneNo.IsNullOrEmpty() || laneNo <= 0)
                    results[laneKey] = CPACK.IllegalFormatForCpval;
                else if (!isLaneAllowed(laneNo))
                    results[laneKey] = CPACK.IllegalValueForCpval;
            }

            if (confirmFlagKey.IsNullOrEmpty())
                results[TsmStandardSecsGemPolicy.CpConfirmFlag] = CPACK.IllegalFormatForCpval;
            else if (!IsSupportedPcbLoadConfirmFlag(info.ConfirmFlag))
                results[confirmFlagKey.IsNullOrEmpty() ? TsmStandardSecsGemPolicy.CpConfirmFlag : confirmFlagKey] = CPACK.IllegalValueForCpval;

            if (string.Equals(info.ConfirmFlag, TsmStandardSecsGemPolicy.ConfirmRecipeChange, StringComparison.OrdinalIgnoreCase) &&
                info.RecipeName.IsNullOrEmpty())
            {
                results[recipeKey.IsNullOrEmpty() ? TsmStandardSecsGemPolicy.CpRecipeName : recipeKey] = CPACK.IllegalFormatForCpval;
            }

            return new PcbLoadConfirmValidation(info, results, HasParameterError(results), recipeKey);
        }

        /// <summary>
        /// Appendix G PCB_LOAD_CONFIRM 파싱 및 검증 결과이다.
        /// Result of the Appendix G PCB_LOAD_CONFIRM parse and validation pass.
        /// </summary>
        internal sealed class PcbLoadConfirmValidation
        {
            internal PcbLoadConfirmValidation(PcbLoadConfirmInfo info, Dictionary<string, CPACK> results, bool hasParameterError, string recipeKey)
            {
                Info = info;
                Results = results;
                HasParameterError = hasParameterError;
                RecipeKey = recipeKey ?? string.Empty;
            }

            internal PcbLoadConfirmInfo Info { get; private set; }
            internal Dictionary<string, CPACK> Results { get; private set; }
            internal bool HasParameterError { get; private set; }
            internal string RecipeKey { get; private set; }
        }

        private static void ValidateOptionalParam(Dictionary<string, CPACK> results, string receivedKey, string value)
        {
            if (receivedKey.IsNullOrEmpty() || !value.IsNullOrEmpty())
                return;

            results[receivedKey] = CPACK.IllegalFormatForCpval;
        }

        private static bool HasParameterError(Dictionary<string, CPACK> results)
        {
            return results != null && results.Any(item => item.Value != CPACK.Ok);
        }

        private static bool IsSupportedPcbLoadConfirmFlag(string confirmFlag)
        {
            return string.Equals(confirmFlag, TsmStandardSecsGemPolicy.ConfirmAccept, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(confirmFlag, TsmStandardSecsGemPolicy.ConfirmRecipeChange, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(confirmFlag, TsmStandardSecsGemPolicy.ConfirmReject, StringComparison.OrdinalIgnoreCase);
        }

        internal static string NormalizePcbLoadConfirmFlag(string confirmFlag)
        {
            var key = NormalizeSecsToken(confirmFlag);
            if (key.IsNullOrEmpty())
                return confirmFlag;

            switch (key)
            {
                case "T":
                case "TRUE":
                case "1":
                case "Y":
                case "YES":
                case "OK":
                case "ACCEPT":
                case "ACCEPTED":
                case "PASS":
                case "GO":
                    return TsmStandardSecsGemPolicy.ConfirmAccept;
                case "R":
                case "RECIPECHANGE":
                case "CHANGERECIPE":
                case "CHANGE":
                    return TsmStandardSecsGemPolicy.ConfirmRecipeChange;
                case "F":
                case "FALSE":
                case "0":
                case "N":
                case "NO":
                case "NG":
                case "REJECT":
                case "REJECTED":
                case "FAIL":
                case "STOP":
                case "BLOCK":
                    return TsmStandardSecsGemPolicy.ConfirmReject;
                default:
                    return confirmFlag;
            }
        }

        /// <summary>
        /// 문서에 없는 레시피 검증 입력을 내부 호환 경로로 처리한다.
        /// </summary>
        private void HandleVerifyRecipe(int id, Dictionary<string, string> values)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ID = id, Values = values.ToJson() });

            var results = new Dictionary<string, CPACK>();
            string recipeKey;
            string requestedRecipe;
            bool hasRecipe = TryGetFirstValue(values, out recipeKey, out requestedRecipe, TsmStandardSecsGemPolicy.CpRecipeAliases);

            if (!hasRecipe || requestedRecipe.IsNullOrEmpty())
            {
                results.TrySet("RECIPE_ID", CPACK.IllegalFormatForCpval);
                SendS2F42(id, HCACK.ParameterError, results);
                return;
            }

            requestedRecipe = NormalizeRecipeName(requestedRecipe);
            string currentRecipe = NormalizeRecipeName(_rf.Pv.JobNameNoExt);
            bool matched = IsJobFileExists(requestedRecipe) && IsSameRecipeName(requestedRecipe, currentRecipe);

            results.TrySet(recipeKey, matched ? CPACK.Ok : CPACK.IllegalValueForCpval);
            SetSvValue(Svid.CurrentRecipeId, currentRecipe);
            SetSvValue(Svid.CurrentJobName, currentRecipe);
            SetSvValue(Svid.RecipeVerifyResult, matched ? "1" : "0");

            SendS2F42(id, matched ? HCACK.OK : HCACK.InvalidObject, results);

            if (!matched && CFG.Get.RequireRecipeVerification)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { RecipeVerificationFailed = true, Requested = requestedRecipe, Current = currentRecipe });
            }
        }

        /// <summary>
        /// 여러 호환 CPNAME 중 먼저 들어온 값을 반환한다.
        /// </summary>
        private static string GetFirstValue(Dictionary<string, string> values, params string[] keys)
        {
            string matchedKey;
            string matchedValue;
            return TryGetFirstValue(values, out matchedKey, out matchedValue, keys) ? matchedValue : string.Empty;
        }

        internal static string NormalizeRecipeName(string recipeName)
        {
            if (recipeName.IsNullOrEmpty())
                return string.Empty;

            var text = recipeName.Trim().Replace('/', '\\');
            text = Path.GetFileName(text);
            return Path.GetFileNameWithoutExtension(text).Trim();
        }

        internal static bool IsSameRecipeName(string left, string right)
        {
            return string.Equals(NormalizeRecipeName(left), NormalizeRecipeName(right), StringComparison.OrdinalIgnoreCase);
        }

        private bool ValidatePcbLoadConfirmRecipe(PcbLoadConfirmInfo info, Dictionary<string, CPACK> results, string recipeKey, out HCACK rejectAck)
        {
            rejectAck = HCACK.OK;

            if (info == null)
                return true;

            var resultKey = recipeKey.IsNullOrEmpty() ? TsmStandardSecsGemPolicy.CpRecipeName : recipeKey;
            info.RecipeName = NormalizeRecipeName(info.RecipeName);

            if (string.Equals(info.ConfirmFlag, TsmStandardSecsGemPolicy.ConfirmReject, StringComparison.OrdinalIgnoreCase))
                return true;

            if (!CFG.Get.RequireRecipeVerification)
                return true;

            if (info.RecipeName.IsNullOrEmpty())
            {
                results[resultKey] = CPACK.IllegalFormatForCpval;
                rejectAck = HCACK.ParameterError;
                Debugs.Get.TsmStandardSecsGem.Info(new { RecipeNameMissing = true, ConfirmFlag = info.ConfirmFlag, info.LotId });
                return false;
            }

            if (!IsJobFileExists(info.RecipeName))
            {
                results[resultKey] = CPACK.IllegalValueForCpval;
                rejectAck = HCACK.InvalidObject;
                Debugs.Get.TsmStandardSecsGem.Info(new { RecipeFileNotFound = true, RecipeName = info.RecipeName, info.LotId });
                return false;
            }

            if (string.Equals(info.ConfirmFlag, TsmStandardSecsGemPolicy.ConfirmAccept, StringComparison.OrdinalIgnoreCase))
            {
                var currentRecipe = _rf == null || _rf.Pv == null ? string.Empty : _rf.Pv.JobNameNoExt;
                if (!IsSameRecipeName(info.RecipeName, currentRecipe))
                {
                    results[resultKey] = CPACK.IllegalValueForCpval;
                    rejectAck = HCACK.CanNotDoNow;
                    Debugs.Get.TsmStandardSecsGem.Info(new
                    {
                        RecipeMismatchBlocksPcbLoad = true,
                        RequestedRecipe = info.RecipeName,
                        CurrentRecipe = currentRecipe,
                        LotId = info.LotId,
                    });
                    return false;
                }
            }

            return true;
        }

        private bool IsJobFileExists(string recipeName)
        {
            return _rf != null && _rf.IsJobFileExists(NormalizeRecipeName(recipeName));
        }

        private static bool TryGetFirstValue(Dictionary<string, string> values, out string matchedKey, out string matchedValue, params string[] keys)
        {
            matchedKey = string.Empty;
            matchedValue = string.Empty;

            if (values == null || keys == null)
                return false;

            for (int i = 0; i < keys.Length; i++)
            {
                foreach (var item in values)
                {
                    if (string.Equals(item.Key, keys[i], StringComparison.OrdinalIgnoreCase))
                    {
                        matchedKey = item.Key;
                        matchedValue = item.Value;
                        return true;
                    }
                }
            }

            return false;
        }

        private void HandlePPSelect(int id, Dictionary<string, string> values)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ID = id, Values = values.ToJson() });

            var results = new Dictionary<string, CPACK>();
            string ppidKey;
            string ppid;

            if (!CanAcceptHostOperationCommand(_controlStatus, _rf.Pv.IsAlarmed))
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { PPSELECT_REJECTED = true, _controlStatus, _rf.Pv.IsAlarmed });
                SendS2F42(id, HCACK.CanNotDoNow, results);
                return;
            }

            if (TryGetFirstValue(values, out ppidKey, out ppid, TsmStandardSecsGemPolicy.CpPpid))
            {
                ppid = NormalizeRecipeName(ppid);

                if (!ppid.IsNullOrEmpty() && IsJobFileExists(ppid))
                {
                    if (!_rf.Pv.IsReflowStandby || _rf.Pv.PcbExistsAll)
                    {
                        Debugs.Get.TsmStandardSecsGem.Info(new
                        {
                            PPSELECT_REJECTED = true,
                            Reason = "Equipment must be empty and standby before recipe change.",
                            _rf.Pv.IsReflowStandby,
                            _rf.Pv.PcbExistsAll,
                        });
                        SendS2F42(id, HCACK.CanNotDoNow, results);
                        return;
                    }

                    var previousMode = _rf.Pv.ReflowMode;
                    if (!_rf.ChangeReflowMode(REFLOW_MODE.MANUAL))
                    {
                        SendS2F42(id, HCACK.CanNotDoNow, results);
                        return;
                    }

                    // MANUAL 전환 직전에 들어온 PCB까지 다시 확인한다. 여기서 발견되면
                    // timeout이 없는 공용 ChangeJob 배출 대기에 진입하지 않는다.
                    if (_rf.Pv.PcbExistsAll)
                    {
                        var modeRestored = _rf.ChangeReflowMode(previousMode);
                        Debugs.Get.TsmStandardSecsGem.Info(new
                        {
                            PPSELECT_REJECTED = true,
                            Reason = "PCB was detected while entering manual mode.",
                            ModeRestored = modeRestored,
                        });
                        SendS2F42(id, HCACK.CanNotDoNow, results);
                        if (!modeRestored)
                            _rf.ShowAlarmMessageBox("PP_SELECT was rejected, but the previous Reflow mode could not be restored.");
                        return;
                    }

                    Debugs.Get.TsmStandardSecsGem.Info("OK");
                    results[ppidKey] = CPACK.Ok;
                    SendS2F42(id, HCACK.OK, results);
                    SetSvValue(Svid.RecipeVerifyResult, "1");
                    
                    _rf.ChangeJob(ppid);
                }
                else
                {
                    Debugs.Get.TsmStandardSecsGem.Info("NG. Invalid object.");
                    results[ppidKey] = CPACK.IllegalValueForCpval;
                    SendS2F42(id, HCACK.InvalidObject, results);
                }
            }
            else
            {
                Debugs.Get.TsmStandardSecsGem.Info("NG. Parameter error.");
                SendS2F42(id, HCACK.ParameterError, results);
            }
        }
    }
}
