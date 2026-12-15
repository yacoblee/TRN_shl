using System;
using System.Collections.Generic;
using System.Linq;

using TsmReference;
using GEM2;
using System.Runtime.InteropServices;

namespace LgitClient
{
    public partial class LgitGem : Gem2
    {
        private Main _main;
        private bool _onceSendCeid10104ForcelyFlag = true;
        private System.Timers.Timer _svid10004ClockTimer;

        public LgitGem(Main main) : base()
        {
            try
            {
                _main = main;
                // 수정

                _svid10004ClockTimer = new System.Timers.Timer(100);
                _svid10004ClockTimer.AutoReset = true;
                _svid10004ClockTimer.Elapsed += _svid10004ClockTimer_Elapsed;

                _establishTimeoutTimer = new System.Timers.Timer();
                _establishTimeoutTimer.Interval = Cfg.Get.EcEstablishTimeout.ToInt() * 1000;
                _establishTimeoutTimer.AutoReset = true;
                _establishTimeoutTimer.Elapsed += _establishTimeoutTimer_Elapsed;

                _heartBeatTimer = new System.Timers.Timer();
                _heartBeatTimer.Interval = Cfg.Get.EcHeartBeatRate.ToInt() * 1000;
                _heartBeatTimer.AutoReset = true;
                _heartBeatTimer.Elapsed += _heartBeatTimer_Elapsed;

                _converstationTimeoutTimer = new System.Timers.Timer();
                _converstationTimeoutTimer.Interval = Cfg.Get.EcConversationTimeout.ToInt() * 1000;
                _converstationTimeoutTimer.AutoReset = false;
                _converstationTimeoutTimer.Elapsed += _converstationTimeoutTimer_Elapsed;

                _t3TimeoutTimer = new System.Timers.Timer();
                _t3TimeoutTimer.Interval = Cfg.Get.T3 * 1000;
                _t3TimeoutTimer.AutoReset = false;
                _t3TimeoutTimer.Elapsed += _t3TimeoutTimer_Elapsed;
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        public override void Dispose()
        {
            try
            {
                if (_svid10004ClockTimer != null)
                {
                    _svid10004ClockTimer.Stop();
                    _svid10004ClockTimer.Elapsed -= _svid10004ClockTimer_Elapsed;
                    _svid10004ClockTimer.Dispose();
                    _svid10004ClockTimer = null;
                }
                if (_converstationTimeoutTimer != null)
                {
                    _converstationTimeoutTimer.Stop();
                    _converstationTimeoutTimer.Elapsed -= _converstationTimeoutTimer_Elapsed;
                    _converstationTimeoutTimer.Dispose();
                    _converstationTimeoutTimer = null;

                }
                if (_establishTimeoutTimer != null)
                {
                    _establishTimeoutTimer.Stop();
                    _establishTimeoutTimer.Elapsed -= _establishTimeoutTimer_Elapsed;
                    _establishTimeoutTimer.Dispose();
                    _establishTimeoutTimer = null;
                }
                if (_heartBeatTimer != null)
                {
                    _heartBeatTimer.Stop();
                    _heartBeatTimer.Elapsed -= _heartBeatTimer_Elapsed;
                    _heartBeatTimer.Dispose();
                    _heartBeatTimer = null;
                }
                if (_t3TimeoutTimer != null)
                {
                    _t3TimeoutTimer.Stop();
                    _t3TimeoutTimer.Elapsed += _t3TimeoutTimer_Elapsed;
                    _t3TimeoutTimer.Dispose();
                    _t3TimeoutTimer = null;
                }

                base.Dispose();
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        public override void Start()
        {
            try
            {
                SetGemConfig();

                InitializeSVID();
                InitializeECID();
                InitializeCEID();
                InitializeALID();
                InitializeRCMD();

                DisableAutoReply();

                _svid10004ClockTimer?.Start();

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    SetSvValue(SvidFs.EquipmentName, Cfg.Get.ModelName);
                    SetSvValue(SvidFs.EquipmentSoftRevision, Cfg.Get.SoftRev);
                    SetSvValue(SvidFs.ApdRecipeName, "");
                    SetSvValue(SvidFs.TrcRecipeName, "");
                    SetSvValue(SvidFs.CurrentPPID, "");
                    SetSvValue(SvidFs.CurrentPPIDVersion, "");
                    SetSvValue(SvidFs.EquipmentConnectionState, 0);
                }
                else
                {
                    SetSvValue(SvidPs.EquipmentModelName, Cfg.Get.ModelName);
                    SetSvValue(SvidPs.EquipmentSoftRevision, Cfg.Get.SoftRev);
                    SetSvValue(SvidPs.ApdRecipeName, "");
                    SetSvValue(SvidPs.TrcRecipeName, "");
                    SetSvValue(SvidPs.CurrentPPID, "");
                    SetSvValue(SvidPs.CurrentPPIDVersion, "");
                    SetSvValue(SvidPs.EquipmentConnectionState, 0);
                }

                // 260622 jdh 중복 데이터 삭제
                //SetSvValue(Svid.EquipmentModelName, Cfg.Get.ModelName);
                //SetSvValue(Svid.EquipmentSoftRevision, Cfg.Get.SoftRev);

                _establishTimeoutTimer.Stop();
                _establishTimeoutTimer.Interval = Cfg.Get.EcEstablishTimeout.ToInt() * 1000;

                _heartBeatTimer.Stop();
                _heartBeatTimer.Interval = Cfg.Get.EcHeartBeatRate.ToInt() * 1000;

                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { SetSvValue(SvidFs.EquipmentID, ""); }
                else { SetSvValue(SvidPs.EquipmentID, ""); }

                var lot = new LotInfo();
                SetSvValueChangedECList(Ecids.Select(x => x.Value).ToList());
                SetSvValueAlarmSetList();
                SetSvValueSubMaterialInfo();
                SetSvValueCurrentSubMaterialListAll();
                SetSvValueCurrentLoadedLotInfo(lot);
                SetSvValueCurrentUserConfirmedLotInfo(lot);
                SetSvValueCurrentPPSelectedLotInfo(lot);
                SetSvValueCurrentStartedLotInfo(lot);
                SetSvValueCurrentCompletedLotInfo(lot);
                SetSvValueCurrentLotListAll();
                SetSvValueDeletedLotInfo(lot);
                SetSvValuePQChangedLotInfo(lot);
                SetSvValueIdleReasonInfo(new List<IdleReasonInfo>());
                SetSvValueLotCancelInfo(lot);
                SetSvValueLotPauseInfo(lot);
                SetSvValueLotResumeInfo(lot);
                SetSvValueLotAbortInfo(lot);
                SetSvValueLastOperatorCallInfo(new OperatorCallInfo());
                SetSvValueLotAPDLotInfo(lot);
                SetSvValueCurrentUserConfirmedSpecInfo(lot);

                // 사용하지 않는 VID지만 등록해서, 이벤트 보고할 때 메시지에 빈값의 리스트라도 있어야 해서 빈값으로 설정.
                SetSvValueOutputSubMaterialInfo();
                SetSvValueTestLotEndLotInfo();
                SetSvValueMaterialAPDMaterialInfo();
                SetSVIDValue((int)SvidPs.SPECInfoRequestLotID, ""); // SPECInfoRequestLotID
                SetSvValuePanelTrackingData();
                SetSvValueLotScrapInfo();
                SetSvValueCurrentLotIDList_All();
                SetSvValuePersonalSeqInsfectionInfo();
                SetSvValueSubMaterialMeasurementInfo();

                base.Start();
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        public override void Stop()
        {
            _converstationTimeoutTimer?.Stop();
            _establishTimeoutTimer?.Stop();
            _heartBeatTimer?.Stop();
            _t3TimeoutTimer?.Stop();

            _svid10004ClockTimer?.Stop();

            base.Stop();
        }

        public void SendTerminalMessage(string message)
        {
            try
            {
                SendS10F1(0, message);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void SetGemConfig()
        {
            try
            {
                Gem.DeviceID = (short)Cfg.Get.DeviceID;
                Gem.PassiveMode = (short)(Cfg.Get.PassiveMode ? 1 : 0);
                // 260615 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    Gem.SetIP(Cfg.Get.FsIP);
                    Gem.Port = (short)Cfg.Get.FsPort;
                }
                else
                {
                    Gem.SetIP(Cfg.Get.PsIP);
                    Gem.Port = (short)Cfg.Get.PsPort;
                }
                Gem.T3 = (short)Cfg.Get.T3;
                Gem.T5 = (short)Cfg.Get.T5;
                Gem.T6 = (short)Cfg.Get.T6;
                Gem.T7 = (short)Cfg.Get.T7;
                Gem.T8 = (short)Cfg.Get.T8;
                Gem.RetryCount = (short)Cfg.Get.RetryCount;
                Gem.LinkTestInterval = (short)Cfg.Get.LinkTestInterval;

                Gem.SetModelName(Cfg.Get.ModelName);
                Gem.SetSoftRev(Cfg.Get.SoftRev);

                if (Cfg.Get.EcTimeFormat == "0")
                {
                    Gem.SetTimeFormat(12);
                }
                else
                {
                    Gem.SetTimeFormat(16);
                }
                Gem.SetLogRetention(30);

                Gem.SetLogFile(string.Format("GemLog\\GEM.LOG"));   // Default Log = "GEM.LOG"

                // S9계열 error메세지를 거르기 위하여 미리 포멧을 정의.
                //Gem.SetFormatFile(string.Format("FORMAT.SML"));
                // 메시지 포멧 체크 사용 설정.
                Gem.SetFormatCheck(false);

                // 연결 횟수 설정.
                Gem.CommRequest = 3;
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void DisableAutoReply()
        {
            try
            {
                Gem.DisableAutoReply(1, 15);
                Gem.DisableAutoReply(1, 17);

                Gem.DisableAutoReply(2, 15);
                Gem.DisableAutoReply(2, 17);
                Gem.DisableAutoReply(2, 18);
                Gem.DisableAutoReply(2, 49);

                Gem.DisableAutoReply(7, 17);
                Gem.DisableAutoReply(7, 19);
                Gem.DisableAutoReply(7, 23);
                Gem.DisableAutoReply(7, 25);

                Gem.DisableAutoReply(10, 1);
                Gem.DisableAutoReply(10, 3);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        public void SendMsgEx(int id, int ceid = 0)
        {
            try
            {
                if (Gem == null)
                    return;

                Gem.SendMsgEx(id, id);

                var sysByte = (int)Gem.GetSysByteEx(id);
                _t3RetryInfos.TrySet(sysByte, ceid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void _svid10004ClockTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            var now = DateTime.Now;
            // 260622 jdh
            if (Cfg.Get.IsFsConnection)
            {
                SetSvValue(SvidFs.Clock, Cfg.Get.EcTimeFormat == "0" ?
                    now.ToString("yyMMddHHmmss") :
                    now.ToString("yyyyMMddHHmmssff"));
            }
            else
            {
                SetSvValue(SvidPs.Clock10004, Cfg.Get.EcTimeFormat == "0" ?
                    now.ToString("yyMMddHHmmss") :
                    now.ToString("yyyyMMddHHmmssff"));
            }
        }

        private void SendCEID10104Forcely()
        {
            try
            {
                var id = CreateMsg(6, 11);
                {
                    AddLOpen(id);
                    {
                        if (Cfg.Get.IsFsConnection)
                        {
                            AddU4(id, 0);
                        }
                        else
                        {
                            AddU4(id, 10104);
                        }
                        AddU4(id, 10104);
                        AddLOpen(id);
                        {
                            AddLOpen(id);
                            {
                                AddU4(id, 10104);
                                AddLOpen(id);
                                {
                                    if (Cfg.Get.IsFsConnection)
                                    {
                                        // 260706 jdh
                                        // EqpID
                                        // "FK1SLD-00091"
                                        AddA(id, Cfg.Get.EqpId); 
                                        // EqpName
                                        AddA(id, Cfg.Get.ModelName);
                                        // LaneNo - Not Used
                                        AddU1(id, 0);
                                        // 이전 컨트롤 상태
                                        AddU1(id, 1);
                                        // 현재 컨트롤 상태
                                        AddU1(id, 5);
                                        // 작업자 ID
                                        AddA(id, Pv.Get.OperatorId);
                                        // Control State Change Order
                                        AddU1(id, 3);
                                        Pv.Get.OfflineRequestInfo.PreviousControlState = "1";
                                        Pv.Get.OfflineRequestInfo.CurrentControlState = "5";
                                        SetSvValue(SvidFs.PreviousControlState, Pv.Get.OfflineRequestInfo.PreviousControlState);
                                        SetSvValue(SvidFs.CurrentControlState, Pv.Get.OfflineRequestInfo.CurrentControlState);
                                    }
                                    else
                                    {
                                        AddA(id, "");
                                        AddU1(id, 1);
                                        AddU1(id, 5);
                                        AddA(id, Pv.Get.OperatorId);
                                        AddU1(id, 3);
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

        [StructLayout(LayoutKind.Sequential)]
        public struct SystemTime
        {
            public ushort wYear;
            public ushort wMonth;
            public ushort wDayOfWeek;
            public ushort wDay;
            public ushort wHour;
            public ushort wMinute;
            public ushort wSecond;
            public ushort wMilliseconds;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetLocalTime(ref SystemTime time);

        private bool ChangeTime(DateTime newTime)
        {
            try
            {
                SystemTime setTime = new SystemTime()
                {
                    wYear = (ushort)newTime.Year,
                    wMonth = (ushort)newTime.Month,
                    wDay = (ushort)newTime.Day,
                    wHour = (ushort)newTime.Hour,
                    wMinute = (ushort)newTime.Minute,
                    wSecond = (ushort)newTime.Second,
                    wMilliseconds = (ushort)newTime.Millisecond,
                };

                return SetLocalTime(ref setTime);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
                return false;
            }
        }

    }
}
