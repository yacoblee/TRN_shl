using TsmReference;

namespace LgitClient
{
    public partial class LgitGem
    {
        public void SendOnlineLocalChangedReport(string state, string order)
        {
            try
            {
                Pv.Get.LatestControlState = (EControlState)state.ToInt();

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.PreviousControlState, GetSvValue(SvidFs.CurrentControlState));
                    SetSvValue(SvidFs.CurrentControlState, state);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidFs.ControlStateChangeOrder, order);
                }
                else
                {
                    SetSvValue(SvidPs.PreviousControlState, GetSvValue(SvidPs.CurrentControlState));
                    SetSvValue(SvidPs.CurrentControlState, state);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidPs.ControlStateChangeOrder, order);
                }

                SendEventReportEx(Ceid.OnlineLocalChangedReport);

                _main.AddNotice($"RMS에 [10103] 이벤트를 보고합니다. {state}, {order}");
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        public void SendOnlineRemoteChangedReport(string state, string order)
        {
            try
            {
                Pv.Get.LatestControlState = (EControlState)state.ToInt();

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.PreviousControlState, GetSvValue(SvidFs.CurrentControlState));
                    SetSvValue(SvidFs.CurrentControlState, state);
                    SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidFs.ControlStateChangeOrder, order);
                }
                else
                {
                    SetSvValue(SvidPs.PreviousControlState, GetSvValue(SvidPs.CurrentControlState));
                    SetSvValue(SvidPs.CurrentControlState, state);
                    SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    SetSvValue(SvidPs.ControlStateChangeOrder, order);
                }

                SendEventReportEx(Ceid.OnlineRemoteChangedReport);

                _main.AddNotice($"RMS에 [10104] 이벤트를 보고합니다. {state}, {order}");
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }


    }
}
