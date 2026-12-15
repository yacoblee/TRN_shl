using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace LgitClient
{
    public class Pv
    {
        private readonly static object _locker = new object();
        
        private static Pv _pv;

        public static Pv Get
        {
            get
            {
                if (_pv == null)
                {
                    lock (_locker)
                    {
                        _pv = new Pv();
                    }
                }

                return _pv;
            }
        } 

        public CtData CtData { get; set; } = new CtData();

        public Control FocusingControl { get; set; }

        /// <summary>
        /// 현재 진행 중인 Lot 정보. StartLot에서 정보를 대입하고, EndLot에서 정보를 지운다.
        /// </summary>
        public LotInfo CurrentLotInfo { get; set; }

        /// <summary>
        /// * ProcessState - Executing 변경 시 Lot Process Started Report를 Lot 첫 시작시에만 보고해야 해서 Flag를 사용하여 분별한다. 
        /// true  = START 시퀀스 시작.
        /// false = START 시퀀스 종료.
        /// </summary>
        public bool StartInProgressFlag { get; set; }

        public ProcessState GetProcessState()
        {
            var result = ProcessState.INIT;

            if (Alarmed || ReflowRunMode == REFLOW_MODE.STOP || ReflowRunMode == REFLOW_MODE.AUTOSTOP || ReflowRunMode == REFLOW_MODE.CLEAN)
            {
                result = ProcessState.PAUSED;
            }
            else if (ReflowRunMode == REFLOW_MODE.MANUAL)
            {
                result = ProcessState.SETUP;
            }
            else if (ReflowRunMode == REFLOW_MODE.AUTO && IsReflowStandby && IsPcbExists)
            {
                result = ProcessState.EXECUTING;
            }
            else if (ReflowRunMode == REFLOW_MODE.AUTO && IsReflowStandby && !IsPcbExists)
            {
                result = ProcessState.IDLE;
            }

            return result;
        }

        public EControlState LatestControlState { get; set; } = EControlState.EquipmentOffline_1;

        public bool IsAutoRun => ReflowRunMode == REFLOW_MODE.AUTO;

        public REFLOW_MODE ReflowRunMode { get; set; }

        public bool IsReflowStandby { get; set; }

        public bool IsPcbExists { get; set; }

        public bool Alarmed { get; set; }

        private string _jobDirPath = @"C:\TSM\TSM_Reflow\Job";

        public string JobDirPath
        {
            get
            {
                if(_jobDirPath.IsNullOrEmpty())
                    _jobDirPath = @"C:\TSM\TSM_Reflow\Job";
                return _jobDirPath;
            }
            set
            {
                _jobDirPath = value;
            }
        }

        public string GetJobFilePath(string jobName)
        {
            return System.IO.Path.Combine(JobDirPath, $"{jobName}.tsm");
        }

        public string[] GetJobNameList()
        {
            return _jobDirPath.GetFileNamesNoExt("*.tsm");
        }

        public string CvsUnit { get; set; }

        public string BmsUnit { get; set; }

        public string EquipmentId { get; set; }

        public string OperatorId { get; set; }

        /// <summary>
        /// 통신 연결 시 S2F49(SETCODE_OFFLINE_REASON)를 통해서 정보가 수신된다.
        /// </summary>
        public Dictionary<string, string> SetcodeOfflineReason { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 통신 연결 시 S2F49(SETCODE_IDLE_REASON)를 통해서 정보가 수신된다.
        /// </summary>
        public Dictionary<string, string> SetcodeIdleReason { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 통신 연결 시 S2F49(SETCODE_CANCEL_REASON)를 통해서 정보가 수신된다.
        /// </summary>
        public Dictionary<string, string> SetcodeCancelReason { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 통신 연결 시 S2F49(SETCODE_PAUSE_REASON)를 통해서 정보가 수신된다.
        /// </summary>
        public Dictionary<string, string> SetcodePauseReason { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 통신 연결 시 S2F49(SETCODE_ABORT_REASON)를 통해서 정보가 수신된다.
        /// </summary>
        public Dictionary<string, string> SetcodeAbortReason { get; set; } = new Dictionary<string, string>();

        public ProcessState PreviousProcessState { get; set; }

        public ProcessState CurrentProcessState { get; set; }

        public List<string> AlarmSetList { get; set; }

        public LotInfo CurrentSubMaterialList_All { get; set; }

        /// <summary>
        /// (1) [Loaded Lot Data Report]
        /// Lot ID Reading 시 사용. 
        /// </summary>
        public LotInfo CurrentLoadedLotInfo { get; set; }

        /// <summary>
        /// (2) [Lot Confirmed Report]
        /// PP-SELECT 수신하고 중간에 사용자가 Lot 정보 확인 후에 보고되는 이벤트에 사용된다.
        /// </summary>
        public LotInfo CurrentUserConfirmedLotInfo { get; set; }

        /// <summary>
        /// (3) [Process Program Selected Report]
        /// PP-SELECT 시퀀스가 종료되면 보고하는 이벤트에 사용된다.
        /// </summary>
        public LotInfo CurrentPPSelectedLotInfo { get; set; }

        /// <summary>
        /// (4) [Lot Process Started Report]
        /// START 시퀀스가 종료되면 보고될 때 사용된다.
        /// </summary>
        public LotInfo CurrentStartedLotInfo { get; set; }

        /// <summary>
        /// [Lot Process Completed Report]
        /// 완공 보고 시 사용된다.
        /// </summary>
        public LotInfo CurrentCompletedLotInfo { get; set; }

        public LotInfo LotDeleteInfo { get; set; }

        public LotInfo PqChangedLotInfo { get; set; }

        public List<IdleReasonInfo> IdleReasonInfos { get; set; }

        public LotInfo LotCancelInfo { get; set; }

        public LotInfo LotPauseInfo { get; set; }

        public LotInfo LotResumeInfo { get; set; }

        public LotInfo LotAbortInfo { get; set; }

        public OperatorCallInfo LastOperatorCallInfo { get; set; }

        public LotInfo LotApdLotInfo { get; set; }

        public LotInfo CurrentUserConfirmedSpecInfo { get; set; }

        public OfflineInfo OfflineRequestInfo { get; set; } = new OfflineInfo();

        public PanelProcessingInfo PanelProcessingInfo { get; set; }
    }

}
