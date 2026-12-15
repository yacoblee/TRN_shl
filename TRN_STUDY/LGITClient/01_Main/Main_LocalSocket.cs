using LgitClient.BCR_250520;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

using TsmTCP;

namespace LgitClient
{
    public partial class Main
    {
        private LocalActiveSocket _LocalSocket;

        private Queue<string> _LoadedBcdQueue = new Queue<string>();
        private string _LatestBcd;

        private void InitializeLocalSocket()
        {
            Debugs.Get.LgitGm.Info();

            try
            {
                if (_LocalSocket == null)
                {
                    _LocalSocket = new LocalActiveSocket();

                    _LocalSocket.Connected += _LocalSocket_Connected;
                    _LocalSocket.MessageReceived += _LocalSocket_MessageReceived;
                    _LocalSocket.MessageSent += _LocalSocket_MessageSent;

                    _LocalSocket.JobFileSelected += _LocalSocket_JobFileSelected;
                    _LocalSocket.JobFileCreated += _LocalSocket_JobFileCreated;
                    _LocalSocket.JobFileRevised += _LocalSocket_JobFileRevised;
                    _LocalSocket.JobFileDeleted += _LocalSocket_JobFileDeleted;

                    _LocalSocket.PcbLoaded += _LocalSocket_PcbLoaded;
                    _LocalSocket.PcbUnloaded += _LocalSocket_PcbUnloaded;
                    _LocalSocket.PcbExists += _LocalSocket_PcbExists;

                    _LocalSocket.AlarmStateChanged += _LocalSocket_AlarmStateChanged;
                    _LocalSocket.AlarmedChanged += _LocalSocket_AlarmedChanged;

                    _LocalSocket.StandbyChanged += _LocalSocket_StandbyChanged;

                    _LocalSocket.RunModeChanged += _LocalSocket_RunModeChanged;

                    _LocalSocket.ManualRunButtonClicked += _LocalSocket_ManualRunButtonClicked;
                    _LocalSocket.AutoRunButtonClicked += _LocalSocket_AutoRunButtonClicked;

                    _LocalSocket.PcbIncountChanged += _LocalSocket_PcbIncountChanged;
                    _LocalSocket.PcbOutcountChanged += _LocalSocket_PcbOutcountChanged;

                    _LocalSocket.LoginStateChanged += _LocalSocket_LoginStateChanged;

                    _LocalSocket.TmpPvChanged += _LocalSocket_TmpPvChanged;
                    _LocalSocket.BmsPvChanged += _LocalSocket_BmsPvChanged;
                    _LocalSocket.CvsPvChanged += _LocalSocket_CvsPvChanged;
                    _LocalSocket.CvwPvChanged += _LocalSocket_CvwPvChanged;
                    _LocalSocket.AirPvChanged += _LocalSocket_AirPvChanged;

                    _LocalSocket.TmpSvChanged += _LocalSocket_TmpSvChanged;
                    _LocalSocket.BmsSvChanged += _LocalSocket_BmsSvChanged;
                    _LocalSocket.CvsSvChanged += _LocalSocket_CvsSvChanged;
                    _LocalSocket.CvwSvChanged += _LocalSocket_CvwSvChanged;
                    _LocalSocket.AirSvChanged += _LocalSocket_AirSvChanged;

                    _LocalSocket.BmsUnitChanged += _LocalSocket_BmsUnitChanged;
                    _LocalSocket.CvsUnitChanged += _LocalSocket_CvsUnitChanged;

                    _LocalSocket.IO14Changed += _LocalSocket_IO14Changed;
                    _LocalSocket.IO06Changed += _LocalSocket_IO06Changed;

                    _LocalSocket.Start();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGmLocal.Error(ex);
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void DisposeLocalSocket()
        {
            Debugs.Get.LgitGm.Info();

            try
            {
                if (_LocalSocket != null)
                {
                    _LocalSocket.Dispose();
                    _LocalSocket = null;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGmLocal.Error(ex);
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void _LocalSocket_MessageSent(string message)
        {
            Debugs.Get.LgitGmLocal.Info(new { S = message });
        }

        private void _LocalSocket_MessageReceived(string message)
        {
            Debugs.Get.LgitGmLocal.Info(new { R = message });
        }



        private void _LocalSocket_Connected(bool connected)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<bool>(_LocalSocket_Connected), connected);
            }
            else
            {
                Debugs.Get.LgitGm.Info(new { connected });
                uiReflowLink.ChangeState(connected);

                SendBCRUsedChanged(Cfg.Get.BcrType == BCRTYPE.COMS ? CoMSBCRCfg.Get.UseBCR : EunilBCRCfg.Get.UseBCR);

                // 260730 jdh

            }
        }

        private void _LocalSocket_CvsUnitChanged(string e1)
        {
            Pv.Get.CvsUnit = e1;
            Debugs.Get.LgitGm.Info(new { Pv.Get.CvsUnit });
        }

        private void _LocalSocket_BmsUnitChanged(string e1)
        {
            Pv.Get.BmsUnit = e1;
            Debugs.Get.LgitGm?.Info(new { Pv.Get.BmsUnit });
        }

        private void _LocalSocket_TmpSvChanged(int id, float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, preVal, val });
            // 260622 jdh
            if (Cfg.Get.IsFsConnection) { _gemSocket.SetSvValue(SvidFs.ApdHeaterTempSV1 + id, val); }
            else { _gemSocket.SetSvValue(SvidPs.ApdHeaterTempSV1 + id, val); }
        }

        private void _LocalSocket_TmpPvChanged(int id, float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, preVal, val });
            // 260622 jdh
            if (Cfg.Get.IsFsConnection)
            {
                _gemSocket.SetSvValue(SvidFs.ApdHeaterTempPV1 + id, val);
                _gemSocket.SetSvValue(SvidFs.TrcHeaterTempPV1 + id, val);
            }
            else
            {
                _gemSocket.SetSvValue(SvidPs.ApdHeaterTempPV1 + id, val);
                _gemSocket.SetSvValue(SvidPs.TrcHeaterTempPV1 + id, val);
            }
        }

        private void _LocalSocket_BmsSvChanged(int id, float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, preVal, val });
            // 260622 jdh
            if (Cfg.Get.IsFsConnection) { _gemSocket.SetSvValue(SvidFs.ApdBlowerFanSV1 + id, val); }
            else { _gemSocket.SetSvValue(SvidPs.ApdBlowerFanSV1 + id, val); }
        }

        private void _LocalSocket_BmsPvChanged(int id, float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, preVal, val });
            // 260622 jdh
            if (Cfg.Get.IsFsConnection) { _gemSocket.SetSvValue(SvidFs.ApdBlowerFanPV1 + id, val); }
            else { _gemSocket.SetSvValue(SvidPs.ApdBlowerFanPV1 + id, val); }
        }

        private void _LocalSocket_CvsSvChanged(int id, float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, preVal, val });
            // 260622 jdh
            if (Cfg.Get.IsFsConnection) { _gemSocket.SetSvValue(SvidFs.ApdConveyorSpeedSV + id, val); }
            else { _gemSocket.SetSvValue(SvidPs.ApdConveyorSpeedSV + id, val); }
        }

        private void _LocalSocket_CvsPvChanged(int id, float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, preVal, val });
            // 260622 jdh
            if (Cfg.Get.IsFsConnection)
            {
                _gemSocket.SetSvValue(SvidFs.ApdConveyorSpeedPV, val);
                _gemSocket.SetSvValue(SvidFs.TrcConveyorSpeedPV, val);
            }
            else
            {
                _gemSocket.SetSvValue(SvidPs.ApdConveyorSpeedPV, val);
                _gemSocket.SetSvValue(SvidPs.TrcConveyorSpeedPV, val);
            }
        }

        private void _LocalSocket_CvwSvChanged(int id, float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, preVal, val });
            // 메쉬 타입이어서 사용하지 않는다.

        }

        private void _LocalSocket_CvwPvChanged(int id, float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, preVal, val });
            // 메쉬 타입이어서 사용하지 않는다.

        }

        private void _LocalSocket_AirSvChanged(float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { preVal, val });
            // 260622 jdh
            if (Cfg.Get.IsFsConnection) { _gemSocket.SetSvValue(SvidFs.ApdN2ConcentrationSV, val); }
            else { _gemSocket.SetSvValue(SvidPs.ApdN2ConcentrationSV, val); }
        }

        private void _LocalSocket_AirPvChanged(float preVal, float val)
        {
            Debugs.Get.LgitGmLocal?.Info(new { preVal, val });
            // 260622 jdh
            if (Cfg.Get.IsFsConnection)
            {
                _gemSocket.SetSvValue(SvidFs.ApdN2ConcentrationPV, val);
                _gemSocket.SetSvValue(SvidFs.TrcN2ConcentrationPV, val);
            }
            else
            {
                _gemSocket.SetSvValue(SvidPs.ApdN2ConcentrationPV, val);
                _gemSocket.SetSvValue(SvidPs.TrcN2ConcentrationPV, val);
            }
        }

        private void _LocalSocket_AutoRunButtonClicked()
        {
            Debugs.Get.LgitGmLocal?.Info();
        }

        private void _LocalSocket_ManualRunButtonClicked()
        {
            Debugs.Get.LgitGmLocal?.Info();
        }

        private void _LocalSocket_RunModeChanged(REFLOW_MODE runMode)
        {
            Debugs.Get.LgitGmLocal?.Info(new { runMode });

            Pv.Get.ReflowRunMode = runMode;
            ChangeProcessState(Pv.Get.GetProcessState());

            switch (runMode)
            {
                case REFLOW_MODE.AUTO:
                    StartEquipmentOperationModeChangedByOperator(EquipmentOperationMode.FullAutoMode);
                    break;

                case REFLOW_MODE.AUTOSTOP:
                    StartEquipmentOperationModeChangedByOperator(EquipmentOperationMode.Undefined);
                    break;

                case REFLOW_MODE.MANUAL:
                    StartEquipmentOperationModeChangedByOperator(EquipmentOperationMode.ManualMode);
                    break;

                case REFLOW_MODE.STOP:
                    StartEquipmentOperationModeChangedByOperator(EquipmentOperationMode.Undefined);
                    break;

                case REFLOW_MODE.CLEAN:
                    StartEquipmentOperationModeChangedByOperator(EquipmentOperationMode.Undefined);
                    break;

                case REFLOW_MODE.BYPASS:
                    StartEquipmentOperationModeChangedByOperator(EquipmentOperationMode.BypassMode);
                    break;
            }
        }

        private void _LocalSocket_StandbyChanged(bool standby)
        {
            Debugs.Get.LgitGmLocal?.Info(new { standby });
            if (Pv.Get.IsReflowStandby != standby)
            {
                Pv.Get.IsReflowStandby = standby;
                ChangeProcessState(Pv.Get.GetProcessState());
            }
        }

        private void _LocalSocket_PcbExists(bool exists)
        {
            Debugs.Get.LgitGmLocal?.Info(new { exists });
            if (Pv.Get.IsPcbExists != exists)
            {
                Pv.Get.IsPcbExists = exists;
                ChangeProcessState(Pv.Get.GetProcessState());
            }
        }

        private void _LocalSocket_AlarmedChanged(bool alarmed)
        {
            Debugs.Get.LgitGmLocal?.Info(new { alarmed });
            Pv.Get.Alarmed = alarmed;
            ChangeProcessState(Pv.Get.GetProcessState());
        }

        private void _LocalSocket_AlarmStateChanged(int id, bool alarmed, string text)
        {
            Debugs.Get.LgitGmLocal?.Info(new { id, alarmed, text });

            _gemSocket.SendS5F1_AlarmReport(9000 + id, alarmed);

            if (alarmed)
            {
                ChangeProcessState(ProcessState.PAUSED);
            }
        }

        private void _LocalSocket_LoginStateChanged(bool logined, string id, int level)
        {
            Debugs.Get.LgitGmLocal?.Info(new { logined, id, level });
            if (logined)
            {
                Pv.Get.OperatorId = id;

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    _gemSocket.SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    _gemSocket.SetSvValue(SvidFs.ApdLoginID, Pv.Get.OperatorId);
                    _gemSocket.SetSvValue(SvidFs.OperatorName, Pv.Get.OperatorId);
                }
                else
                {
                    _gemSocket.SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _gemSocket.SetSvValue(SvidPs.ApdLoginID, Pv.Get.OperatorId);
                    _gemSocket.SetSvValue(SvidPs.OperatorName, Pv.Get.OperatorId);
                }
            }
            else
            {
                Pv.Get.OperatorId = "";

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    _gemSocket.SetSvValue(SvidFs.OperatorID, Pv.Get.OperatorId);
                    _gemSocket.SetSvValue(SvidFs.ApdLoginID, Pv.Get.OperatorId);
                    _gemSocket.SetSvValue(SvidFs.OperatorName, Pv.Get.OperatorId);
                }
                else
                {
                    _gemSocket.SetSvValue(SvidPs.OperatorID, Pv.Get.OperatorId);
                    _gemSocket.SetSvValue(SvidPs.ApdLoginID, Pv.Get.OperatorId);
                    _gemSocket.SetSvValue(SvidPs.OperatorName, Pv.Get.OperatorId);
                }
            }
        }

        private void _LocalSocket_JobFileSelected(string jobFilePath)
        {
            Debugs.Get.LgitGmLocal?.Info(new { jobFilePath });

            Pv.Get.JobDirPath = Path.GetDirectoryName(jobFilePath);
            var jobFileName = Path.GetFileNameWithoutExtension(jobFilePath);

            // 260622 jdh
            if (Cfg.Get.IsFsConnection)
            {
                _gemSocket.SetSvValue(SvidFs.ApdRecipeName, jobFileName);
                _gemSocket.SetSvValue(SvidFs.TrcRecipeName, jobFileName);
                _gemSocket.SetSvValue(SvidFs.CurrentPPID, jobFileName);
                _gemSocket.SetSvValue(SvidFs.CurrentPPIDVersion, jobFileName);
            }
            else
            {
                _gemSocket.SetSvValue(SvidPs.ApdRecipeName, jobFileName);
                _gemSocket.SetSvValue(SvidPs.TrcRecipeName, jobFileName);
                _gemSocket.SetSvValue(SvidPs.CurrentPPID, jobFileName);
                _gemSocket.SetSvValue(SvidPs.CurrentPPIDVersion, jobFileName);
            }

            _gemSocket.Send_ProcessProgramStateChangedReport(jobFileName, 2, 2);
        }

        private void _LocalSocket_JobFileRevised(string jobFilePath)
        {
            Debugs.Get.LgitGmLocal?.Info(new { jobFilePath });

            var jobFileName = Path.GetFileNameWithoutExtension(jobFilePath);
            StartRecipeModificationByOperator(jobFileName);
        }

        private void _LocalSocket_JobFileCreated(string jobFilePath)
        {
            Debugs.Get.LgitGmLocal?.Info(new { jobFilePath });

            var jobFileName = Path.GetFileNameWithoutExtension(jobFilePath);
            StartNewRecipeCreationByOperator(jobFileName);
        }

        private void _LocalSocket_JobFileDeleted(string jobFilePath)
        {
            Debugs.Get.LgitGmLocal?.Info(new { jobFilePath });

            var jobFileName = Path.GetFileNameWithoutExtension(jobFilePath);
            StartRecipeDeleteRequestByOperator(jobFileName);
        }

        private void _LocalSocket_IO06Changed(int io)
        {
            Debugs.Get.LgitGmLocal?.Info(new { io });

            var isSmemaOn = io.IsBitOn(1);
            _iBCR?.SetSMEMA(isSmemaOn);
        }

        private void _LocalSocket_IO14Changed(int io)
        {
            Debugs.Get.LgitGmLocal?.Info(new { io });

            var isScannerTriggerOn = io.IsBitOn(0);
            _iBCR?.SetTrigger(isScannerTriggerOn);
        }


        private void _LocalSocket_PcbIncountChanged(int incount)
        {
            Debugs.Get.LgitGmLocal?.Info(new { incount });
            try
            {
                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    _gemSocket?.SetSvValue(SvidFs.ApdInputCount, incount);
                    _gemSocket?.SetSvValue(SvidFs.TrcInputCount, incount);
                }
                else
                {
                    _gemSocket?.SetSvValue(SvidPs.ApdInputCount, incount);
                    _gemSocket?.SetSvValue(SvidPs.TrcInputCount, incount);
                }

                if (incount > 0 && Cfg.Get.Line == LINE.L8_9_10)
                {
                    if (!_iBCR?.BCRUSed ?? false)
                    {
                        _LatestBcd = "BCROFF";
                    }
                    _LoadedBcdQueue?.Enqueue(_LatestBcd);

                    // 260730 jdh FS에서 착공보고가 되지않아 로그 확인용 추가
                    Debugs.Get.LgitGm?.Info($"First Lot Start Check: {Pv.Get.CurrentProcessState}, {incount}, {Pv.Get.StartInProgressFlag}");
                    
                    // Lot 첫 시작인가?
                    if (Pv.Get.CurrentProcessState == ProcessState.EXECUTING && incount == 1 && Pv.Get.StartInProgressFlag == true)
                    {
                        Debugs.Get.LgitGm?.Info(new { Pv.Get.CurrentProcessState, incount, Pv.Get.StartInProgressFlag });
                        //StartLotProcessStarted();
                        Pv.Get.CurrentLotInfo.StartTime = DateTime.Now;
                        Pv.Get.CurrentLotInfo.LotState = LotState.Processing;

                        uiLotList.UpdateLotList();

                        // 착공 보고, p.64
                        _gemSocket.Send_LotProcessStartedReport(Pv.Get.CurrentLotInfo);

                        LotInfoListSv.Get.LotList.TrySet(Pv.Get.CurrentLotInfo.LotId, Pv.Get.CurrentLotInfo);
                        LotInfoListSv.Set();

                        Pv.Get.StartInProgressFlag = false;
                        Debugs.Get.LgitGm?.Info(new { Pv.Get.StartInProgressFlag });
                    }
                    _gemSocket?.Send_PanelProcessingStartReport(GetPanelProcessingInfo(incount, _LatestBcd));
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGmLocal.Error(ex);
                Debugs.Get.LgitGm?.Error(ex);
            }
        }

        private void _LocalSocket_PcbOutcountChanged(int outcount)
        {
            Debugs.Get.LgitGmLocal?.Info(new { outcount });
            try
            {
                // 260730 jdh
                this.OutCount = outcount;

                // 261001 jdh EndLotProcess가 동작하지않아서 확인용
                AddNotice($"OutCount: {this.OutCount}");

                // 260622 jdh
                if (Cfg.Get.IsFsConnection)
                {
                    _gemSocket.SetSvValue(SvidFs.ApdOutputCount, outcount);
                    _gemSocket.SetSvValue(SvidFs.TrcOutputCount, outcount);
                }
                else
                {
                    _gemSocket.SetSvValue(SvidPs.ApdOutputCount, outcount);
                    _gemSocket.SetSvValue(SvidPs.TrcOutputCount, outcount);
                }

                if (outcount > 0)
                {
                    if (_LoadedBcdQueue.Count != 0)
                    {
                        var bcd = _LoadedBcdQueue?.Dequeue();
                        _gemSocket?.Send_PanelProcessingEndReport(GetPanelProcessingInfo(outcount, bcd));
                        _gemSocket?.Send_PanelActualProcessingDataReport(GetPanelProcessingInfo(outcount, bcd));
                    }

                    if (Pv.Get.CurrentLotInfo != null && Pv.Get.CurrentLotInfo.ProcessingQty == outcount)
                    {
                        EndLotProcess();
                        Task.Delay(1000);
                        if (0 < LotInfoListSv.Get.LotList?.Count)
                        {
                            StartLotProcess(LotInfoListSv.Get.LotList.ElementAt(0).Value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\r\n{ex.StackTrace}");
                Debugs.Get.LgitGm?.Error(ex);
            }
        }

        private void _LocalSocket_PcbLoaded(PCBInfo pcb)
        {
            Debugs.Get.LgitGmLocal?.Info(new { pcbInfo = pcb.ToJson() });
            //Send10670_PanelProcessingStartReport(pcb);
            //_gemSocket?.Send10670_PanelProcessingStartReport(GetPanelProcessingInfo(pcb));
        }

        private void _LocalSocket_PcbUnloaded(PCBInfo pcb)
        {
            Debugs.Get.LgitGmLocal?.Info(new { pcbInfo = pcb.ToJson() });
            //Send10671_PanelProcessingEndReport(pcb);
            //Send10703_PanelActualProcessingDataReport(pcb);
            //_gemSocket?.Send10671_PanelProcessingEndReport(GetPanelProcessingInfo(pcb));
            //_gemSocket?.Send10703_PanelActualProcessingDataReport(GetPanelProcessingInfo(pcb));
        }

    }

}


