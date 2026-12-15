using System;

using GEM2;

using TsmReference;

namespace LgitClient
{
    public partial class LgitGem
    {
        public event Action<Exception> Excepted;

        protected virtual void OnExcepted(Exception ex)
        {
            Excepted?.Invoke(ex);
        }

        protected override void OnConnectedChanged(bool connected)
        {
            base.OnConnectedChanged(connected);

            if (connected)
            {
                switch ((DefaultCtrlState)Cfg.Get.EcControlState.ToInt())
                {
                    case DefaultCtrlState.EquipmentOffline:
                    ChangeControlState(ControlState.Offline);
                    break;

                    case DefaultCtrlState.AttemptOnline:
                    ChangeControlState(ControlState.Remote);
                    break;

                    case DefaultCtrlState.HostOffline:
                    ChangeControlState(ControlState.Offline);
                    break;

                    case DefaultCtrlState.OnlineLocal:
                    ChangeControlState(ControlState.Local);
                    break;

                    case DefaultCtrlState.OnlineRemote:
                    ChangeControlState(ControlState.Remote);
                    break;

                    default:
                    ChangeControlState(ControlState.Remote);
                    break;
                }

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.EquipmentConnectionState, 1); }
                else { SetSvValue(SvidPs.EquipmentConnectionState, 1); }

                _establishTimeoutTimer.Start();
                _heartBeatTimer.Stop();
            }
            else
            {
                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.EquipmentConnectionState, 0); }
                else { SetSvValue(SvidPs.EquipmentConnectionState, 0); }

                _establishTimeoutTimer.Stop();
                _heartBeatTimer.Stop();

                _onceSendCeid10104ForcelyFlag = true;
            }
        }

        protected override void OnCommunicatedChanged(bool communicated)
        {
            base.OnCommunicatedChanged(communicated);


            if (communicated)
            {
                // 260715 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    Send_EquipmentConstantChangedReport("2");
                }
                _establishTimeoutTimer.Stop();
                _heartBeatTimer.Start();
            }
            else
            {
                _establishTimeoutTimer.Start();
                _heartBeatTimer.Stop();
            }
        }

        protected override void OnControlStateChanged(GEM2.ControlState controlState)
        {
            base.OnControlStateChanged(controlState);

            if (controlState == GEM2.ControlState.Remote && Communicated && _onceSendCeid10104ForcelyFlag)
            {
                _onceSendCeid10104ForcelyFlag = false;
                Pv.Get.LatestControlState = EControlState.OnlineRemote_5;
                SendCEID10104Forcely();
            }
        }

        protected override void OnEventOccurred(EventID eventId, int msgId)
        {
            switch (eventId)
            {
                case EventID.TransactionTimeout:
                OnS9F9(msgId);
                break;
            }
        }
    }
}
