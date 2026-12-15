using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HermesLib
{
    public enum CMD
    {
        CommandUndefined = 0,
        LockInputConveyor = 1,
        UnlockInputConveyor = 2,
        RequestPause = 3,
        ConfirmPause = 4,
        ResumeOperation = 5,
    }

    public enum MSGTYPE
    {
        RcvMachineReady,
        SndMachineReady,

        RcvRevokeMachineReady,
        SndRevokeMachineReady,

        RcvBoardAvailable,
        SndBoardAvailable,
        RcvRevokeBoardAvailable,
        SndRevokeBoardAvailable,

        RcvStartTransport,
        SndStartTransport,

        RcvStopTransport_Completed,
        RcvStopTransport_Incompleted,
        RcvStopTransport_NotStarted,

        SndStopTransport_Completed,
        SndStopTransport_Incompleted,
        SndStopTransport_NotStarted,

        RcvTransportFinished_Completed,
        RcvTransportFinished_Incompleted,
        RcvTransportFinished_NotStarted,
        
        SndTransportFinished_Completed,
        SndTransportFinished_Incompleted,
        SndTransportFinished_NotStarted,
    }

    public enum FlippedBoards
    {
        Unknown = 0,
        TopSide,
        BottomSide
    }

    public enum FailedBoards
    {
        ReadyToAcceptAnyBoard = 0,
        ReadyToAcceptGoodBoard = 1,
        ReadyToAcceptFailedBoard = 2,
    }


    public enum TransferStates
    {
        NotStarted = 1,
        Incomplete = 2,
        Complete = 3,
    }

    public enum NotificationCodes
    {
        ProtocolError = 1,
        ConnectionRefused,
        ConnectionReset,
        ConfigurationError,
        MachineShutdown,
        BoardForecastError,
    }

    public enum Severity
    {
        FatalError = 1,
        Error,
        Warning,
        Info,
    }
    public enum CheckAliveType
    {
        Ping = 1,
        Pong,
    }

    public enum BoardTransfers
    {
        Transferred = 1,
        Loaded,
        Inserted,
    }

    public enum Actions
    {
        ActionUndefined = 0,
        ProcessTheBoard = 1,
        PassThroughTheBoardWithoutProcessing = 2,
    }

    public enum Sts
    {
        SubboardOfUnknownQuality = 0,
        GoodSubboard = 1,
        FailedSubboard = 2,
        MissingSubboard = 3,
        SkipSubboard = 4,
    }
    public enum Statuses
    {
        WorkOrderRejected = 0,
        WorkOrderAcceptedAndReadyForExecution = 1,
        WorkOrderAcceptedAndQueuedForExecution = 2,
    }
}
