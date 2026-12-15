using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LgitClient
{
    public enum Ceid
    {
        // 260710 PS <-> FS서버간 CEID가 다른 경우가 있어 헷갈리므로 뒤의 숫자 제거
        OfflineChangeRequest = 10101,
        OfflineChangedReport = 10102,
        OnlineLocalChangedReport = 10103,
        OnlineRemoteChangedReport = 10104,

        EquipmentConstantChangedReport = 10201,
        EquipmentOperationModeChangedReport = 10301,

        ProcessStateChangedReport = 10401,
        IdleReasonReport = 10402,
        
        // 260706 jdh
        FS_ProcessProgramStateChangedReport = 10601,
        FS_LoadedLotDataReport = 10602,
        FS_ProcessProgramSelectedReport = 10605,
        FS_LotProcessStartedReport = 10606,
        FS_LotProcessCompletedReport = 10607,
        FS_LotCanceledReport = 10608,
        FS_LotDeletedReport = 10612,
        FS_LotPQChangedReport = 10613,

        // PS
        ProcessProgramStateChangedReport = 10501,
        LoadedLotDataReport= 10601,
        LotConfirmedReport = 10602,
        ProcessProgramSelectedReport = 10604,
        LotProcessStartedReport = 10605,
        LotProcessCompletedReport = 10606,
        LotCanceledReport = 10607,
        LotPausedReport = 10608,
        LotResumedReport = 10609,
        LotAbortedReport = 10610,
        LotDeletedReport = 10611,
        LotPQChangedReport = 10612,

        LotEndDataRequest = 10622, // Not Used

        TraceInitializationRequest = 10624,

        // 260706 jdh
        FS_TraceInitializationRequest = 10632,

        PanelProcessingStartReport = 10670, // NEW, 250527.
        PanelProcessingEndReport = 10671, // NEW, 250527.


        // 260706 jdh
        // 260730 jdh 주석 처리
        //FS_PanelActualProcessingDataReport = 10701,
        
        LotActualProcessingDataReport = 10702,
        PanelActualProcessingDataReport = 10703, // NEW, 250527.

        OperatorRecognizedOperatorCallMessage = 10801,
        
        OperatorRecognizedTerminalMessage = 10901,

        T3TimeoutReport = 11001,
        CTTimeoutReport = 11002,
    }
}
