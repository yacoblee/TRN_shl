using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LgitClient
{
    public enum SvidPs
    {
        EquipmentID = 201,
        EquipmentModelName = 10002,
        EquipmentSoftRevision = 10003,
        /// <summary>
        ///   - 12 of digits(Default) : YYMMDDhhmmss
        ///   - 16 of digits: YYYYMMDDhhmmsscc
        /// Equipment that is not managed until 1/100 sec is managed cc as ’00’
        /// </summary>
        Clock10004 = 10004,
        /// <summary>
        /// | 1 = Equipment Offline
        /// | 2 = Attempt Online   
        /// | 3 = Host Offline     
        /// | 4 = Online Local     
        /// | 5 = Online Remote    
        /// </summary>
        CurrentControlState = 10005,
        /// <summary>
        /// 1 = Equipment Offline |
        /// 2 = Attempt Online |
        /// 3 = Host Offline |
        /// 4 = Online Local |
        /// 5 = Online Remote
        /// </summary>
        PreviousControlState = 10006,
        /// <summary>
        /// Control State Change Reason Code from Onlone Remote/Local to Offline
        /// </summary>
        ControlStateChangeReasonCode = 10007,
        /// <summary>
        /// Control State Change Reason Code Description from Onlone Remote/Local to Offline
        /// </summary>
        ControlStateChangeReasonText = 10008,
        /// <summary>
        /// 설비에 Login된 Operator ID
        /// </summary>
        OperatorID = 10009,
        /// <summary>
        /// 설비에 Login된 Operator ID에 대한 이름
        /// </summary>
        OperatorName = 10010,
        /// <summary>
        /// | 1 = by host
        /// | 2 = by operator
        /// | 3 = by equipment automatically
        /// </summary>
        ControlStateChangeOrder = 10011,
        /// <summary>
        /// | 1 : INIT
        /// | 2 : IDLE
        /// | 3 : SETUP
        /// | 4 : READY
        /// | 5 : EXECUTING
        /// | 6 : PAUSE
        /// </summary>
        CurrentProcessState = 10012,
        /// <summary>
        /// | 1 : INIT
        /// | 2 : IDLE
        /// | 3 : SETUP
        /// | 4 : READY
        /// | 5 : EXECUTING
        /// | 6 : PAUSE
        /// </summary>
        PreviousProcessState = 10013,
        /// <summary>
        /// | 0 : Undefined
        /// | 1 : Full-Auto Mode
        /// | 2 : Semi-Auto Mode
        /// | 3 : Dry Running Mode
        /// | 4 : Skip Mode (Bypass Mode)
        /// | 5 : Prototype Product Mode (LaserMarking, Underfill Only)
        /// | 9 : Manual Mode
        /// </summary>
        EquipmentOperationMode = 10014,
        /// <summary>
        /// | 1 = by Host
        /// | 2 = by Operator
        /// </summary>
        EqpOperationModeChangeOrderType = 10015,
        /// <summary>
        /// 현재 선택된 PPID 혹은 진행중인 PPID
        /// </summary>
        CurrentPPID = 10016,
        /// <summary>
        /// Process Program State가 변경된 PPID
        /// </summary>
        PPStateChangedPPID = 10017,
        /// <summary>
        /// 1 = Created | 2 = Edited | 3 = Delete | 4 = Upload List Changed
        /// </summary>
        PPChangedState = 10018,
        /// <summary>
        /// 1 = by host | 2 = by operator
        /// </summary>
        PPChangeOrderType = 10019,
        /// <summary>
        /// | 1 = Control State Change Timeout
        /// | 2 = Time Data Request Timeout
        /// | 3 = Loaded Lot ID Report Timeout
        /// | 4 = Process Program Selected Report
        /// | 5 = Lot Process Started Report
        /// | 6 = Lot process Completed Report
        /// | 7 = Lot Data Delete Report
        /// | 8 = Material PQ-CHANGE Report
        /// | 9 = Formatted Process Program Request (S7F25)
        /// </summary>
        T3TimeoutData = 10020,
        /// <summary>
        /// | 1 = Offline Change Request
        /// | 2 = Loaded Lot ID Report
        /// | 3 = Process Program Selected Report 
        /// | 4 = Sub Material Verification Request
        /// | 5 = Sub Material Data Request
        /// | 6 = SPEC Info Request
        /// | 7 = Lot End Data Request
        /// </summary>
        CTTimeoutData = 10021,
        /// <summary>
        /// | 0 = Disconnected
        /// | 1 = Connected
        /// </summary>
        EquipmentConnectionState = 10022,
        ChangedECList = 10023,
        /// <summary>
        /// | 1 = by host
        /// | 2 = by operator
        /// </summary>
        ECChangeOrderType = 10024,
        AlarmSetList = 10025,
        SubMaterialInfo = 10026,
        // 260622 jdh Not Used
        OutputSubMaterialInfo = 10027,
        CurrentSubMaterialList_All = 10028,
        CurrentLoadedLotInfo = 10029,
        CurrentUserConfirmedLotInfo = 10030,
        CurrentPPSelectedLotInfo = 10031,
        CurrentStartedLotInfo = 10032,
        CurrentCompletedLotInfo = 10033,
        // 260622 jdh Not Used
        TestLotEndLotInfo = 10034,
        CurrentLotList_All = 10035,
        DeletedLotInfo = 10036,
        PQChangedLotInfo = 10037,
        IdleReasonInfo = 10038,
        LotCancelInfo = 10039,
        LotPauseInfo = 10040,
        LotResumeInfo = 10041,
        LotAbortInfo = 10042,
        LastOperatorCallInfo = 10043,
        HostTerminalMessage = 10044,
        EqpTerminalMessage = 10045,
        // 260622 jdh Not Used
        MaterialAPDMaterialInfo = 10046,
        LotAPDLotInfo = 10047,
        /// <summary>
        /// 현재 선택된 PPID 혹은 진행중인 PPID의 Recipe Version 정보
        /// </summary>
        CurrentPPIDVersion = 10048,
        // 260622 jdh
        SPECInfoRequestLotID = 10049,
        CurrentUserConfirmedSPECInfo = 10050,
        // 260622 jdh
        PanelTrackingData = 10051,
        LotScrapInfo = 10052,
        CurrentLotIDList_All = 10053,
        PersonalSeqInsfectionInfo = 10054,
        SubMaterialMeasurementInfo = 10055,

        PanelProcessingInfo = 10059,

        // Trace Data List.

        TrcInputCount = 40001,
        TrcOutputCount = 40002,
        TrcRecipeName = 40003,
        TrcHeaterTempPV1 = 40004,
        TrcHeaterTempPV2 = 40005,
        TrcHeaterTempPV3 = 40006,
        TrcHeaterTempPV4 = 40007,
        TrcHeaterTempPV5 = 40008,
        TrcHeaterTempPV6 = 40009,
        TrcHeaterTempPV7 = 40010,
        TrcHeaterTempPV8 = 40011,
        TrcHeaterTempPV9 = 40012,
        TrcHeaterTempPV10 = 40013,
        TrcHeaterTempPV11 = 40014,
        TrcHeaterTempPV12 = 40015,
        TrcHeaterTempPV13 = 40016,
        TrcHeaterTempPV14 = 40017,
        TrcHeaterTempPV15 = 40018,
        TrcHeaterTempPV16 = 40019,
        TrcHeaterTempPV17 = 40020,
        TrcHeaterTempPV18 = 40021,
        TrcHeaterTempPV19 = 40022,
        TrcHeaterTempPV20 = 40023,
        TrcHeaterTempPV21 = 40024,
        TrcHeaterTempPV22 = 40025,
        TrcHeaterTempPV23 = 40026,
        TrcHeaterTempPV24 = 40027,
        TrcHeaterTempPV25 = 40028,
        TrcHeaterTempPV26 = 40029,
        TrcHeaterTempPV27 = 40030,
        TrcHeaterTempPV28 = 40031,
        TrcHeaterTempPV29 = 40032,
        TrcHeaterTempPV30 = 40033,
        TrcHeaterTempPV31 = 40034,
        TrcHeaterTempPV32 = 40035,
        TrcConveyorSpeedPV = 40036,
        TrcN2ConcentrationPV = 40037,

        // Panel APD List.
        ApdInputCount = 50001,
        ApdOutputCount = 50002,
        ApdRecipeName = 50003,
        ApdLoginID = 50004,
        ApdHeaterTempPV1 = 50005,
        ApdHeaterTempPV2 = 50006,
        ApdHeaterTempPV3 = 50007,
        ApdHeaterTempPV4 = 50008,
        ApdHeaterTempPV5 = 50009,
        ApdHeaterTempPV6 = 50010,
        ApdHeaterTempPV7 = 50011,
        ApdHeaterTempPV8 = 50012,
        ApdHeaterTempPV9 = 50013,
        ApdHeaterTempPV10 = 50014,
        ApdHeaterTempPV11 = 50015,
        ApdHeaterTempPV12 = 50016,
        ApdHeaterTempPV13 = 50017,
        ApdHeaterTempPV14 = 50018,
        ApdHeaterTempPV15 = 50019,
        ApdHeaterTempPV16 = 50020,
        ApdHeaterTempPV17 = 50021,
        ApdHeaterTempPV18 = 50022,
        ApdHeaterTempPV19 = 50023,
        ApdHeaterTempPV20 = 50024,
        ApdHeaterTempPV21 = 50025,
        ApdHeaterTempPV22 = 50026,
        ApdHeaterTempPV23 = 50027,
        ApdHeaterTempPV24 = 50028,
        ApdHeaterTempPV25 = 50029,
        ApdHeaterTempPV26 = 50030,
        ApdHeaterTempPV27 = 50031,
        ApdHeaterTempPV28 = 50032,
        ApdHeaterTempPV29 = 50033,
        ApdHeaterTempPV30 = 50034,
        ApdHeaterTempPV31 = 50035,
        ApdHeaterTempPV32 = 50036,
        ApdBlowerFanPV1 = 50037,
        ApdBlowerFanPV2 = 50038,
        ApdBlowerFanPV3 = 50039,
        ApdBlowerFanPV4 = 50040,
        ApdBlowerFanPV5 = 50041,
        ApdConveyorSpeedPV = 50042,
        ApdN2ConcentrationPV = 50043,
        ApdHeaterTempSV1 = 50044,
        ApdHeaterTempSV2 = 50045,
        ApdHeaterTempSV3 = 50046,
        ApdHeaterTempSV4 = 50047,
        ApdHeaterTempSV5 = 50048,
        ApdHeaterTempSV6 = 50049,
        ApdHeaterTempSV7 = 50050,
        ApdHeaterTempSV8 = 50051,
        ApdHeaterTempSV9 = 50052,
        ApdHeaterTempSV10 = 50053,
        ApdHeaterTempSV11 = 50054,
        ApdHeaterTempSV12 = 50055,
        ApdHeaterTempSV13 = 50056,
        ApdHeaterTempSV14 = 50057,
        ApdHeaterTempSV15 = 50058,
        ApdHeaterTempSV16 = 50059,
        ApdHeaterTempSV17 = 50060,
        ApdHeaterTempSV18 = 50061,
        ApdHeaterTempSV19 = 50062,
        ApdHeaterTempSV20 = 50063,
        ApdHeaterTempSV21 = 50064,
        ApdHeaterTempSV22 = 50065,
        ApdHeaterTempSV23 = 50066,
        ApdHeaterTempSV24 = 50067,
        ApdHeaterTempSV25 = 50068,
        ApdHeaterTempSV26 = 50069,
        ApdHeaterTempSV27 = 50060,
        ApdHeaterTempSV28 = 50071,
        ApdHeaterTempSV29 = 50072,
        ApdHeaterTempSV30 = 50073,
        ApdHeaterTempSV31 = 50074,
        ApdHeaterTempSV32 = 50075,
        ApdBlowerFanSV1 = 50076,
        ApdBlowerFanSV2 = 50077,
        ApdBlowerFanSV3 = 50078,
        ApdBlowerFanSV4 = 50079,
        ApdBlowerFanSV5 = 50080,
        ApdConveyorSpeedSV = 50081,
        ApdN2ConcentrationSV = 50082,
    }

    // 260622 jdh
    public enum SvidFs
    {
        EquipmentID = 201, // Not Used
        EquipmentName = 10002,
        EquipmentSoftRevision = 10003,
        Clock = 10004,
        CurrentControlState = 10005,
        PreviousControlState = 10006,
        ControlStateChangeReasonCode = 10007,
        ControlStateChangeReasonText = 10008,
        OperatorID = 10009,
        OperatorName = 10010,
        ControlStateChangeOrder = 10011,
        CurrentProcessState = 10012,
        PreviousProcessState = 10013,
        EquipmentOperationMode = 10014,
        EqpOperationModeChangeOrderType = 10015,
        CurrentPPID = 10016,
        PPStateChangedPPID = 10017,
        PPChangedState = 10018,
        PPChangeOrderType = 10019,
        T3TimeoutData = 10020,
        CTTimeoutData = 10021,
        EquipmentConnectionState = 10022,
        ChangedECList = 10023,
        ECChangeOrderType = 10024,
        AlarmSetList = 10025,
        SubMaterialInfo = 10026,
        OutputSubMaterialInfo = 10027,
        CurrentSubMaterialList_All = 10028,
        CurrentLoadedLotInfo = 10029,
        CurrentUserConfirmedLotInfo = 10030,
        CurrentPPSelectedLotInfo = 10031,
        CurrentStartedLotInfo = 10032,
        CurrentCompletedLotInfo = 10033,
        TestLotEndLotInfo = 10034,
        CurrentLotList_All = 10035,
        DeletedLotInfo = 10036,
        PQChangedLotInfo = 10037,
        IdleReasonInfo = 10038,
        LotCancelInfo = 10039,
        LotPauseInfo = 10040,
        LotResumeInfo = 10041,
        LotAbortInfo = 10042,
        LastOperatorCallInfo = 10043,
        HostTerminalMessage = 10044,
        EqpTerminalMessage = 10045,
        MaterialAPDMaterialInfo = 10046,
        LotAPDLotInfo = 10047,
        CurrentPPIDVersion = 10048,
        SPECInfoRequestLotID = 10049,
        CurrentUserConfirmedSPECInfo = 10050,
        PanelTrackingData = 10051,
        LotScrapInfo = 10052,
        CurrentLotIDList_All = 10053,
        PersonalSeqInsfectionInfo = 10054,
        SubMaterialMeasurementInfo = 10055,

        // 260706 jdh
        CarrierInfo = 10056,
        LotInfo = 10057,
        PanelProcessingInfo = 10058,
        LaneNo = 10059,
        ToolInfo = 10060,
        ModelChangeState = 10061,
        PanelInspectionResult = 10062,
        SpecialItems = 10063,
        PanelProcessingListInfo = 10064,
        ProductSeperateInfo = 10065,

        // Apd Data
        ApdInputCount = 30001,
        ApdOutputCount = 30002,
        ApdRecipeName = 30003,
        ApdLoginID = 30004,
        ApdHeaterTempPV1 = 30005,
        ApdHeaterTempPV2 = 30006,
        ApdHeaterTempPV3 = 30007,
        ApdHeaterTempPV4 = 30008,
        ApdHeaterTempPV5 = 30009,
        ApdHeaterTempPV6 = 30010,
        ApdHeaterTempPV7 = 30011,
        ApdHeaterTempPV8 = 30012,
        ApdHeaterTempPV9 = 30013,
        ApdHeaterTempPV10 = 30014,
        ApdHeaterTempPV11 = 30015,
        ApdHeaterTempPV12 = 30016,
        ApdHeaterTempPV13 = 30017,
        ApdHeaterTempPV14 = 30018,
        ApdHeaterTempPV15 = 30019,
        ApdHeaterTempPV16 = 30020,
        ApdHeaterTempPV17 = 30021,
        ApdHeaterTempPV18 = 30022,
        ApdHeaterTempPV19 = 30023,
        ApdHeaterTempPV20 = 30024,
        ApdHeaterTempPV21 = 30025,
        ApdHeaterTempPV22 = 30026,
        ApdHeaterTempPV23 = 30027,
        ApdHeaterTempPV24 = 30028,
        ApdHeaterTempPV25 = 30029,
        ApdHeaterTempPV26 = 30030,
        ApdHeaterTempPV27 = 30031,
        ApdHeaterTempPV28 = 30032,
        ApdHeaterTempPV29 = 30033,
        ApdHeaterTempPV30 = 30034,
        ApdHeaterTempPV31 = 30035,
        ApdHeaterTempPV32 = 30036,
        ApdBlowerFanPV1 = 30037,
        ApdBlowerFanPV2 = 30038,
        ApdBlowerFanPV3 = 30039,
        ApdBlowerFanPV4 = 30040,
        ApdBlowerFanPV5 = 30041,
        ApdConveyorSpeedPV = 30042,
        ApdN2ConcentrationPV = 30043,
        ApdHeaterTempSV1 = 30044,
        ApdHeaterTempSV2 = 30045,
        ApdHeaterTempSV3 = 30046,
        ApdHeaterTempSV4 = 30047,
        ApdHeaterTempSV5 = 30048,
        ApdHeaterTempSV6 = 30049,
        ApdHeaterTempSV7 = 30050,
        ApdHeaterTempSV8 = 30051,
        ApdHeaterTempSV9 = 30052,
        ApdHeaterTempSV10 = 30053,
        ApdHeaterTempSV11 = 30054,
        ApdHeaterTempSV12 = 30055,
        ApdHeaterTempSV13 = 30056,
        ApdHeaterTempSV14 = 30057,
        ApdHeaterTempSV15 = 30058,
        ApdHeaterTempSV16 = 30059,
        ApdHeaterTempSV17 = 30060,
        ApdHeaterTempSV18 = 30061,
        ApdHeaterTempSV19 = 30062,
        ApdHeaterTempSV20 = 30063,
        ApdHeaterTempSV21 = 30064,
        ApdHeaterTempSV22 = 30065,
        ApdHeaterTempSV23 = 30066,
        ApdHeaterTempSV24 = 30067,
        ApdHeaterTempSV25 = 30068,
        ApdHeaterTempSV26 = 30069,
        ApdHeaterTempSV27 = 30060,
        ApdHeaterTempSV28 = 30071,
        ApdHeaterTempSV29 = 30072,
        ApdHeaterTempSV30 = 30073,
        ApdHeaterTempSV31 = 30074,
        ApdHeaterTempSV32 = 30075,
        ApdBlowerFanSV1 = 30076,
        ApdBlowerFanSV2 = 30077,
        ApdBlowerFanSV3 = 30078,
        ApdBlowerFanSV4 = 30079,
        ApdBlowerFanSV5 = 30080,
        ApdConveyorSpeedSV = 30081,
        ApdN2ConcentrationSV = 30082,

        // Trace Data
        TrcInputCount = 40001,
        TrcOutputCount = 40002,
        TrcRecipeName = 40003,
        TrcHeaterTempPV1 = 40004,
        TrcHeaterTempPV2 = 40005,
        TrcHeaterTempPV3 = 40006,
        TrcHeaterTempPV4 = 40007,
        TrcHeaterTempPV5 = 40008,
        TrcHeaterTempPV6 = 40009,
        TrcHeaterTempPV7 = 40010,
        TrcHeaterTempPV8 = 40011,
        TrcHeaterTempPV9 = 40012,
        TrcHeaterTempPV10 = 40013,
        TrcHeaterTempPV11 = 40014,
        TrcHeaterTempPV12 = 40015,
        TrcHeaterTempPV13 = 40016,
        TrcHeaterTempPV14 = 40017,
        TrcHeaterTempPV15 = 40018,
        TrcHeaterTempPV16 = 40019,
        TrcHeaterTempPV17 = 40020,
        TrcHeaterTempPV18 = 40021,
        TrcHeaterTempPV19 = 40022,
        TrcHeaterTempPV20 = 40023,
        TrcHeaterTempPV21 = 40024,
        TrcHeaterTempPV22 = 40025,
        TrcHeaterTempPV23 = 40026,
        TrcHeaterTempPV24 = 40027,
        TrcHeaterTempPV25 = 40028,
        TrcHeaterTempPV26 = 40029,
        TrcHeaterTempPV27 = 40030,
        TrcHeaterTempPV28 = 40031,
        TrcHeaterTempPV29 = 40032,
        TrcHeaterTempPV30 = 40033,
        TrcHeaterTempPV31 = 40034,
        TrcHeaterTempPV32 = 40035,
        TrcConveyorSpeedPV = 40036,
        TrcN2ConcentrationPV = 40037,
    }
}
