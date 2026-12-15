using GEM2;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SKH_ICN_2F_N70E103M
{
    partial class GemProtocol
    {
        // S2F23-S2F24 : Trace initialize send. (auto reply)

        // S2F13-F14 (ECV request) : 자동 응답.
        // S2F29-F30 (ECID name list request) : 자동 응답.


        protected override void OnS2F15Received(int id, short wbit, int length)
        {
            Debugs.Get.SKHICN2.Info(new { id, wbit, length });
            var setEcids = new Dictionary<int, string>();
            var count = GetLOpen(id);
            {
                for (int i = 0; i < count; i++)
                {
                    GetLOpen(id);
                    {
                        try
                        {
                            var ecidInfo = typeof(Ecid).GetAllCustomAttributes<EcidAttribute>();
                            var ecid = (int)GetU2(id);
                            string ecv = "";
                            Gem.GetItem(id, ref ecv);
                            setEcids.TrySet(ecid, ecv);
                        }
                        catch (Exception)
                        {

                        }
                    }
                    GetLClose(id);
                }
            }
            GetLClose(id);

            Debugs.Get.SKHICN2.Info(new { ECID = setEcids.ToJson() });

            try
            {
                for (int i = 0; i < setEcids?.Count; i++)
                {
                    var value = setEcids.ElementAt(i);
                    SetEcValue(value.Key, value.Value);
                }
                ReplyS2F16(id, 0);
            }
            catch (Exception ex)
            {
                Debugs.Get.SKHICN2.Error(ex);
                ReplyS2F16(id, 1);
            }
        }

        protected virtual void ReplyS2F16(int id, byte ack)
        {
            Debugs.Get.SKHICN2.Info(new { ack });
            using (var reply = new ReplyMsg(Gem, id))
            {
                var rid = reply.ReplyId;
                AddB(rid, ack);
            }
        }

        protected override void OnS2F33DefineReportReceived(int id, short wbit, int length)
        {
            //var rptidVid = new Dictionary<int, List<string>>();
            //// define이 사양대로 됐는지 확인.
            //using (var l1 = new GetList(Gem, id))
            //{
            //    var dataid = GetU4(id);

            //    using (var l2 = new GetList(Gem, id))
            //    {
            //        var listCount = l2.ListCount;
            //        for (int i = 0; i < listCount; i++)
            //        {
            //            using (var l3 = new GetList(Gem, id))
            //            {
            //                var rptid = GetU4(id);
            //                var vids = new List<string>();
            //                using (var l4 = new GetList(Gem, id))
            //                {
            //                    for (int j = 0; j < l4.ListCount; j++)
            //                    {
            //                        var vid = GetA(id);
            //                        vids.Add(vid);
            //                    }
            //                }
            //                rptidVid.TrySet((int) rptid, vids);
            //            }
            //        }
            //    }
            //}



            // 다시 자동 응답으로 변경.
            ResetAutoReply(id);
        }

        protected override void OnS2F35LinkEventReceived(int id, short wbit, int length)
        {
            //var linkEvents = new Dictionary<double, List<double>>();
            //// define이 사양대로 됐는지 확인.
            //using (new GetList(Gem, id))
            //{
            //    var dataid = GetU4(id);
            //    using (var l2 = new GetList(Gem, id))
            //    {
            //        var listCount = l2.ListCount;
            //        for (int i = 0; i < listCount; i++)
            //        {
            //            using (new GetList(Gem, id))
            //            {
            //                var ceid = GetU4(id);
            //                var rptids = new List<double>();
            //                using (var l4 = new GetList(Gem, id))
            //                {
            //                    for (int j = 0; j < l4.ListCount; j++)
            //                    {
            //                        var rptid = GetU4(id);
            //                        rptids.Add(rptid);
            //                    }
            //                }
            //                linkEvents.TrySet(ceid, rptids);
            //            }
            //        }
            //    }
            //}

            //var ceidRptidPair = typeof(Ceid).GetAllCustomAttributes<CeidAttribute>().ToDictionary(x => x.ID, x=> x.ID);

            //if (ceidRptidPair.Where(x => x.Key == x.Value)
            //{

            //}



            // 다시 자동 응답으로 변경.
            ResetAutoReply(id);
        }

        // PP select.

        protected override void OnS2F41Received(int id, short wbit, int length)
        {
            Debugs.Get.SKHICN2.Info();

            string rcmd;
            var values = new Dictionary<string, string>();

            GetLOpen(id);
            {
                rcmd = GetA(id);
                var count = GetLOpen(id);
                {
                    for (int i = 0; i < count; i++)
                    {
                        GetLOpen(id);
                        {
                            var cpname = GetA(id);
                            var value = GetA(id);
                            values.Add(cpname, value);
                        }
                        GetLClose(id);
                    }
                }
                GetLClose(id);
            }
            GetLClose(id);

            Debugs.Get.SKHICN2.Info(new { values = values.ToJson() });

            switch (rcmd.StringValueToEnum<Rcmd>())
            {
                case Rcmd.Start: HandleStart(id, values); break;

                //case Rcmd.ControlMode: OnS2F41Received_ControlMode(id, values); break;

                case Rcmd.PcbLoadConfirm: HandlePcbLoadConfirm(id, values); break;

                case Rcmd.PpSelect: HandlePPSelect(id, values); break;
            }
        }

        private void SendS2F42(int id, HCACK hcack, Dictionary<string, CPACK> results)
        {
            Debugs.Get.SKHICN2.Info(new { id, hcack, results = results.ToJson() });

            using (var reply = new ReplyMsg(Gem, id))
            {
                var rid = reply.ReplyId;

                AddLOpen(rid);
                {
                    AddB(rid, (byte)hcack);
                    AddLOpen(rid);
                    {
                    }
                    AddLClose(rid);
                }
                AddLClose(rid);
            }
        }


        private void HandleStart(int id, Dictionary<string, string> values)
        {
            Debugs.Get.SKHICN2.Info(new { ID = id, Values = values.ToJson() });

            var results = new Dictionary<string, CPACK>();

            if (values.ContainsKey("COMMENT") && !values["COMMENT"].IsNullOrEmpty())
            {
                results.Add("COMMENT", CPACK.Ok);
            }
            else
            {
                results.Add("COMMENT", CPACK.IllegalValueForCpval);
            }

            SendS2F42(id, HCACK.OK, results);

            _rf.ChangeReflowMode(REFLOW_MODE.AUTO);
        }

        private void HandleControlMode(int id, Dictionary<string, string> values)
        {
            Debugs.Get.SKHICN2.Info(new { ID = id, Values = values.ToJson() });

            var results = new Dictionary<string, CPACK>();

            if (!values.ContainsKey("MODE"))
            {
                results.TrySet("MODE", CPACK.IllegalFormatForCpval);
                SendS2F42(id, HCACK.InvalidObject, results);
                return;
            }
            if (values["MODE"].IsNullOrEmpty())
            {
                results.TrySet("MODE", CPACK.IllegalValueForCpval);
            }

            results.Add("MODE", CPACK.IllegalValueForCpval);

            SendS2F42(id, HCACK.OK, results);

            if (values.ContainsKey("MODE") && !values["MODE"].IsNullOrEmpty())
            {
                switch (values["MODE"].ToInt())
                {
                    case 1: ChangeControlState(ControlState.Offline); break;
                    case 4: ChangeControlState(ControlState.Local); break;
                    case 5: ChangeControlState(ControlState.Remote); break;
                }
            }
        }

        private void HandlePcbLoadConfirm(int id, Dictionary<string, string> values)
        {
            Debugs.Get.SKHICN2.Info(new { ID = id, Values = values.ToJson() });

            try
            {
                var info = new PcbLoadConfirmInfo();
                var results = new Dictionary<string, CPACK>();

                if (values.ContainsKey("CONFIRM_FLAG"))
                {
                    info.ConfirmFlag = values["CONFIRM_FLAG"];
                    results.Add("CONFIRM_FLAG", CPACK.Ok);
                }
                if (values.ContainsKey("PCB_ID"))
                {
                    info.PcbId = values["PCB_ID"];
                    results.Add("PCB_ID", CPACK.Ok);
                }
                if (values.ContainsKey("LOT_ID"))
                {
                    info.LotId = values["LOT_ID"];
                    results.Add("LOT_ID", CPACK.Ok);
                }
                if (values.ContainsKey("OPER_ID"))
                {
                    info.OperId = values["OPER_ID"];
                    results.Add("OPER_ID", CPACK.Ok);
                }
                if (values.ContainsKey("PROD_ID"))
                {
                    info.ProdId = values["PROD_ID"];
                    results.Add("PROD_ID", CPACK.Ok);
                }
                if (values.ContainsKey("RECIPE_NAME"))
                {
                    info.RecipeName = values["RECIPE_NAME"];
                    results.Add("RECIPE_NAME", CPACK.Ok);
                }
                if (values.ContainsKey("CONFIRM_MSG"))
                {
                    info.ConfirmMsg = values["CONFIRM_MSG"];
                    results.Add("CONFIRM_MSG", CPACK.Ok);
                }

                // 한 레인만 PCB_LOAD_CONFIRM을 기다릴 수 있으므로 반대 레인이 비어 있어도 ACK 흐름을 유지한다.
                // 단, 대기 중인 바코드와 일치하지 않는 Confirm은 어떤 레인의 투입 허가로도 사용하지 않는다.
                var pendingBarcode1 = _NewBarcodeInfo?.Barcode;
                var lane1Matched =
                    !string.IsNullOrWhiteSpace(pendingBarcode1) &&
                    !string.IsNullOrWhiteSpace(info.PcbId) &&
                    string.Equals(pendingBarcode1, info.PcbId, StringComparison.Ordinal);
                Debugs.Get.SKHICN2.Info(
                    $"_NewBarcodeInfo.Barcode = {pendingBarcode1}, " +
                    $"info.PcbId = {info.PcbId}");
                if (lane1Matched)
                {
                    _IsPcbLoadConfirmReceived = true;
                    _PcbLoadConfirmInfo = info;
                }

                var pendingBarcode2 = _NewBarcodeInfo2?.Barcode;
                var lane2Matched =
                    !string.IsNullOrWhiteSpace(pendingBarcode2) &&
                    !string.IsNullOrWhiteSpace(info.PcbId) &&
                    string.Equals(pendingBarcode2, info.PcbId, StringComparison.Ordinal);
                Debugs.Get.SKHICN2.Info(
                    $"_NewBarcodeInfo2.Barcode = {pendingBarcode2}, " +
                    $"info.PcbId = {info.PcbId}");
                if (lane2Matched)
                {
                    _IsPcbLoadConfirmReceived2 = true;
                    _PcbLoadConfirmInfo2 = info;
                }

                if (!lane1Matched && !lane2Matched)
                {
                    Debugs.Get.SKHICN2.Error(
                        $"PCB_LOAD_CONFIRM unmatched. " +
                        $"PcbId = {info.PcbId}, " +
                        $"Lane1Pending = {pendingBarcode1}, " +
                        $"Lane2Pending = {pendingBarcode2}");
                }

                SendS2F42(id, HCACK.OK, results);
            }
            catch (Exception ex)
            {
                Debugs.Get.SKHICN2.Error(ex);
            }
        }

        private void HandlePPSelect(int id, Dictionary<string, string> values)
        {
            Debugs.Get.SKHICN2.Info(new { ID = id, Values = values.ToJson() });

            var results = new Dictionary<string, CPACK>();

            if (values.ContainsKey("PPID"))
            {
                if (!values["PPID"].IsNullOrEmpty())
                {
                    Debugs.Get.SKHICN2.Info("OK");
                    results.Add("PPID", CPACK.Ok);
                    SendS2F42(id, HCACK.OK, results);
                    
                    _rf.ChangeJob(values["PPID"]);
                }
                else
                {
                    Debugs.Get.SKHICN2.Info("NG. Invalid object.");
                    results.Add("PPID", CPACK.IllegalValueForCpval);
                    SendS2F42(id, HCACK.InvalidObject, results);
                }
            }
            else
            {
                Debugs.Get.SKHICN2.Info("NG. Parameter error.");
                SendS2F42(id, HCACK.ParameterError, results);
            }
        }
    }
}
