using TsmReference;

namespace LgitClient
{
    public partial class LgitGem
    {
        public void SendOfflineChangeRequest(string controlState, string code, string text, string order)
        {
            try
            {
                Pv.Get.LatestControlState = (EControlState)controlState.ToInt();

                if (Cfg.Get.IsFsConnection) { Pv.Get.OfflineRequestInfo.PreviousControlState = GetSvValue(SvidFs.CurrentControlState); }
                else { Pv.Get.OfflineRequestInfo.PreviousControlState = GetSvValue(SvidPs.CurrentControlState); }
                Pv.Get.OfflineRequestInfo.CurrentControlState = controlState;
                Pv.Get.OfflineRequestInfo.ControlStateChangeReasonCode = code;
                Pv.Get.OfflineRequestInfo.ControlStateChangeReasonText = text;
                Pv.Get.OfflineRequestInfo.ControlStateChangeOrder = order;

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.PreviousControlState, Pv.Get.OfflineRequestInfo.PreviousControlState);
                    SetSvValue(SvidFs.CurrentControlState, Pv.Get.OfflineRequestInfo.CurrentControlState);
                    SetSvValue(SvidFs.ControlStateChangeReasonCode, Pv.Get.OfflineRequestInfo.ControlStateChangeReasonCode);
                    SetSvValue(SvidFs.ControlStateChangeReasonText, Pv.Get.OfflineRequestInfo.ControlStateChangeReasonText);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidFs.ControlStateChangeOrder, Pv.Get.OfflineRequestInfo.ControlStateChangeOrder);
                }
                else
                {
                    SetSvValue(SvidPs.PreviousControlState, Pv.Get.OfflineRequestInfo.PreviousControlState);
                    SetSvValue(SvidPs.CurrentControlState, Pv.Get.OfflineRequestInfo.CurrentControlState);
                    SetSvValue(SvidPs.ControlStateChangeReasonCode, Pv.Get.OfflineRequestInfo.ControlStateChangeReasonCode);
                    SetSvValue(SvidPs.ControlStateChangeReasonText, Pv.Get.OfflineRequestInfo.ControlStateChangeReasonText);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidPs.ControlStateChangeOrder, Pv.Get.OfflineRequestInfo.ControlStateChangeOrder);
                }

                SendEventReport(Ceid.OfflineChangeRequest);

                _main.AddNotice($"RMS에 [10101] 이벤트를 보고합니다. {controlState}, {code}, {text}, {order}");

                Pv.Get.CtData.CtTimeoutData = "1";
                Pv.Get.CtData.Mexp = "S2F49";
                Pv.Get.CtData.Edid = "CTRLSTATE_CHG_REQ";
                Pv.Get.CtData.ControlState = controlState;
                Pv.Get.CtData.Code = code;
                Pv.Get.CtData.Text = text;
                Pv.Get.CtData.Order = order;
                _converstationTimeoutTimer.Enabled = true;
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        public void SendOfflineChangedReport()
        {
            try
            {
                Pv.Get.LatestControlState = (EControlState)Pv.Get.OfflineRequestInfo.CurrentControlState.ToInt();

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.PreviousControlState, Pv.Get.OfflineRequestInfo.PreviousControlState);
                    SetSvValue(SvidFs.CurrentControlState, Pv.Get.OfflineRequestInfo.CurrentControlState);
                    SetSvValue(SvidFs.ControlStateChangeReasonCode, Pv.Get.OfflineRequestInfo.ControlStateChangeReasonCode);
                    SetSvValue(SvidFs.ControlStateChangeReasonText, Pv.Get.OfflineRequestInfo.ControlStateChangeReasonText);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidFs.ControlStateChangeOrder, Pv.Get.OfflineRequestInfo.ControlStateChangeOrder);
                }
                else
                {
                    SetSvValue(SvidPs.PreviousControlState, Pv.Get.OfflineRequestInfo.PreviousControlState);
                    SetSvValue(SvidPs.CurrentControlState, Pv.Get.OfflineRequestInfo.CurrentControlState);
                    SetSvValue(SvidPs.ControlStateChangeReasonCode, Pv.Get.OfflineRequestInfo.ControlStateChangeReasonCode);
                    SetSvValue(SvidPs.ControlStateChangeReasonText, Pv.Get.OfflineRequestInfo.ControlStateChangeReasonText);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidPs.ControlStateChangeOrder, Pv.Get.OfflineRequestInfo.ControlStateChangeOrder);
                }

                SendEventReportEx(Ceid.OfflineChangedReport);

                _main.AddNotice($"RMS에 [10102] 이벤트를 보고합니다.");
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }


    }
}
