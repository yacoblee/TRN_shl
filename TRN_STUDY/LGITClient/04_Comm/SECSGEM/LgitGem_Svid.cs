using TsmReference;

namespace LgitClient
{
    public partial class LgitGem
    {
        private void InitializeSVID()
        {
            try
            {
                ResetSVID();

                if (Cfg.Get.IsFsConnection)
                {
                    AddSVID((int)SvidFs.EquipmentID, "EquipmentID", "", "A");
                    AddSVID((int)SvidFs.EquipmentName, "EquipmentModelName", "", "A");
                    AddSVID((int)SvidFs.EquipmentSoftRevision, "EquipmentSoftRevision", "", "A");
                    AddSVID((int)SvidFs.Clock, "Clock", "", "A");
                    AddSVID((int)SvidFs.CurrentControlState, "CurrentControlState", "", "U1");
                    AddSVID((int)SvidFs.PreviousControlState, "PreviousControlState", "", "U1");
                    AddSVID((int)SvidFs.ControlStateChangeReasonCode, "ControlStateChangeReasonCode", "", "A");
                    AddSVID((int)SvidFs.ControlStateChangeReasonText, "ControlStateChangeReasonText", "", "A");
                    AddSVID((int)SvidFs.OperatorID, "OperatorID", "", "A");
                    AddSVID((int)SvidFs.OperatorName, "OperatorName", "", "A");
                    AddSVID((int)SvidFs.ControlStateChangeOrder, "ControlStateChangeOrder", "", "U1");
                    AddSVID((int)SvidFs.CurrentProcessState, "CurrentProcessState", "", "U1");
                    AddSVID((int)SvidFs.PreviousProcessState, "PreviousProcessState", "", "U1");
                    AddSVID((int)SvidFs.EquipmentOperationMode, "EquipmentOperationMode", "", "U1");
                    AddSVID((int)SvidFs.EqpOperationModeChangeOrderType, "EqpOperationModeChangeOrderType", "", "U1");
                    AddSVID((int)SvidFs.CurrentPPID, "CurrentPPID", "", "A");
                    AddSVID((int)SvidFs.PPStateChangedPPID, "PPStateChangedPPID", "", "A");
                    AddSVID((int)SvidFs.PPChangedState, "PPChangedState", "", "U1");
                    AddSVID((int)SvidFs.PPChangeOrderType, "PPChangeOrderType", "", "U1");
                    AddSVID((int)SvidFs.T3TimeoutData, "T3TimeoutData", "", "U1");
                    AddSVID((int)SvidFs.CTTimeoutData, "CTTimeoutData", "", "U1");
                    AddSVID((int)SvidFs.EquipmentConnectionState, "EquipmentConnectionState", "", "I2");
                    AddSVID((int)SvidFs.ChangedECList, "ChangedECList", "", "OBJECT");
                    AddSVID((int)SvidFs.ECChangeOrderType, "ECChangeOrderType", "", "U1");
                    AddSVID((int)SvidFs.AlarmSetList, "AlarmSetList", "", "OBJECT");
                    AddSVID((int)SvidFs.SubMaterialInfo, "SubMaterialInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.OutputSubMaterialInfo, "OutputSubMaterialInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentSubMaterialList_All, "CurrentSubMaterialList_All", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentLoadedLotInfo, "CurrentLoadedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentUserConfirmedLotInfo, "CurrentUserConfirmedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentPPSelectedLotInfo, "CurrentPPSelectedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentStartedLotInfo, "CurrentStartedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentCompletedLotInfo, "CurrentCompletedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.TestLotEndLotInfo, "TestLotEndLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentLotList_All, "CurrentLotList_All", "", "OBJECT");
                    AddSVID((int)SvidFs.DeletedLotInfo, "DeletedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.PQChangedLotInfo, "PQChangedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.IdleReasonInfo, "IdleReasonInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.LotCancelInfo, "LotCancelInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.LotPauseInfo, "LotPauseInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.LotResumeInfo, "LotResumeInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.LotAbortInfo, "LotAbortInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.LastOperatorCallInfo, "LastOperatorCallInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.HostTerminalMessage, "HostTerminalMessage", "", "A");
                    AddSVID((int)SvidFs.EqpTerminalMessage, "EqpTerminalMessage", "", "A");
                    AddSVID((int)SvidFs.MaterialAPDMaterialInfo, "MaterialAPDMaterialInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.LotAPDLotInfo, "LotAPDLotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentPPIDVersion, "CurrentPPIDVersion", "", "A");
                    AddSVID((int)SvidFs.SPECInfoRequestLotID, "SPECInfoRequestLotID", "", "A");
                    AddSVID((int)SvidFs.CurrentUserConfirmedSPECInfo, "CurrentUserConfirmedSPECInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.PanelTrackingData, "PanelTrackingData", "", "OBJECT");
                    AddSVID((int)SvidFs.LotScrapInfo, "LotScrapInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.CurrentLotIDList_All, "CurrentLotIDList_All", "", "OBJECT");
                    AddSVID((int)SvidFs.PersonalSeqInsfectionInfo, "PersonalSeqInsfectionInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.SubMaterialMeasurementInfo, "SubMaterialMeasurementInfo", "", "OBJECT");

                    // 260706 jdh
                    AddSVID((int)SvidFs.CarrierInfo, "CarrierInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.LotInfo, "LotInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.PanelProcessingInfo, "PanelProcessingInfo", "", "OBJECT");
                    // 260708 jdh
                    AddSVID((int)SvidFs.LaneNo, "LaneNo", "", "U1");
                    AddSVID((int)SvidFs.ToolInfo, "ToolInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.ModelChangeState, "ModelChangeState", "", "OBJECT");
                    AddSVID((int)SvidFs.PanelInspectionResult, "PanelInspectionResult", "", "OBJECT");
                    AddSVID((int)SvidFs.SpecialItems, "SpecialItems", "", "OBJECT");
                    AddSVID((int)SvidFs.PanelProcessingListInfo, "PanelProcessingListInfo", "", "OBJECT");
                    AddSVID((int)SvidFs.ProductSeperateInfo, "ProductSeperateInfo", "", "OBJECT");

                    // Trace Data List.
                    AddSVID((int)SvidFs.TrcInputCount, "InputCount", "", "U4");
                    AddSVID((int)SvidFs.TrcOutputCount, "OutputCount", "", "U4");
                    AddSVID((int)SvidFs.TrcRecipeName, "RecipeName", "", "A");
                    AddSVID((int)SvidFs.TrcHeaterTempPV1, "HeaterTempPV1", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV2, "HeaterTempPV2", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV3, "HeaterTempPV3", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV4, "HeaterTempPV4", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV5, "HeaterTempPV5", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV6, "HeaterTempPV6", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV7, "HeaterTempPV7", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV8, "HeaterTempPV8", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV9, "HeaterTempPV9", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV10, "HeaterTempPV10", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV11, "HeaterTempPV11", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV12, "HeaterTempPV12", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV13, "HeaterTempPV13", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV14, "HeaterTempPV14", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV15, "HeaterTempPV15", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV16, "HeaterTempPV16", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV17, "HeaterTempPV17", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV18, "HeaterTempPV18", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV19, "HeaterTempPV19", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV20, "HeaterTempPV20", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV21, "HeaterTempPV21", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV22, "HeaterTempPV22", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV23, "HeaterTempPV23", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV24, "HeaterTempPV24", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV25, "HeaterTempPV25", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV26, "HeaterTempPV26", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV27, "HeaterTempPV27", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV28, "HeaterTempPV28", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV29, "HeaterTempPV29", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV30, "HeaterTempPV30", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV31, "HeaterTempPV31", "", "F4");
                    AddSVID((int)SvidFs.TrcHeaterTempPV32, "HeaterTempPV32", "", "F4");
                    AddSVID((int)SvidFs.TrcConveyorSpeedPV, "ConveyorSpeedPV", "", "F4");
                    AddSVID((int)SvidFs.TrcN2ConcentrationPV, "N2ConcentrationPV", "", "F4");

                    // Panel APD List
                    AddSVID((int)SvidFs.ApdInputCount, "InputCount", "", "U4");
                    AddSVID((int)SvidFs.ApdOutputCount, "OutputCount", "", "U4");
                    AddSVID((int)SvidFs.ApdRecipeName, "RecipeName", "", "A");
                    AddSVID((int)SvidFs.ApdLoginID, "LoginID", "", "A");
                    AddSVID((int)SvidFs.ApdHeaterTempPV1, "HeaterTempPV1", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV2, "HeaterTempPV2", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV3, "HeaterTempPV3", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV4, "HeaterTempPV4", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV5, "HeaterTempPV5", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV6, "HeaterTempPV6", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV7, "HeaterTempPV7", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV8, "HeaterTempPV8", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV9, "HeaterTempPV9", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV10, "HeaterTempPV10", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV11, "HeaterTempPV11", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV12, "HeaterTempPV12", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV13, "HeaterTempPV13", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV14, "HeaterTempPV14", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV15, "HeaterTempPV15", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV16, "HeaterTempPV16", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV17, "HeaterTempPV17", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV18, "HeaterTempPV18", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV19, "HeaterTempPV19", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV20, "HeaterTempPV20", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV21, "HeaterTempPV21", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV22, "HeaterTempPV22", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV23, "HeaterTempPV23", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV24, "HeaterTempPV24", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV25, "HeaterTempPV25", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV26, "HeaterTempPV26", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV27, "HeaterTempPV27", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV28, "HeaterTempPV28", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV29, "HeaterTempPV29", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV30, "HeaterTempPV30", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV31, "HeaterTempPV31", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempPV32, "HeaterTempPV32", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanPV1, "BlowerFanPV1", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanPV2, "BlowerFanPV2", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanPV3, "BlowerFanPV3", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanPV4, "BlowerFanPV4", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanPV5, "BlowerFanPV5", "", "F4");
                    AddSVID((int)SvidFs.ApdConveyorSpeedPV, "ConveyorSpeedPV", "", "F4");
                    AddSVID((int)SvidFs.ApdN2ConcentrationPV, "N2ConcentrationPV", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV1, "HeaterTempSV1", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV2, "HeaterTempSV2", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV3, "HeaterTempSV3", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV4, "HeaterTempSV4", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV5, "HeaterTempSV5", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV6, "HeaterTempSV6", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV7, "HeaterTempSV7", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV8, "HeaterTempSV8", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV9, "HeaterTempSV9", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV10, "HeaterTempSV10", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV11, "HeaterTempSV11", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV12, "HeaterTempSV12", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV13, "HeaterTempSV13", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV14, "HeaterTempSV14", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV15, "HeaterTempSV15", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV16, "HeaterTempSV16", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV17, "HeaterTempSV17", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV18, "HeaterTempSV18", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV19, "HeaterTempSV19", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV20, "HeaterTempSV20", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV21, "HeaterTempSV21", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV22, "HeaterTempSV22", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV23, "HeaterTempSV23", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV24, "HeaterTempSV24", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV25, "HeaterTempSV25", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV26, "HeaterTempSV26", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV27, "HeaterTempSV27", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV28, "HeaterTempSV28", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV29, "HeaterTempSV29", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV30, "HeaterTempSV30", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV31, "HeaterTempSV31", "", "F4");
                    AddSVID((int)SvidFs.ApdHeaterTempSV32, "HeaterTempSV32", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanSV1, "BlowerFanSV1", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanSV2, "BlowerFanSV2", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanSV3, "BlowerFanSV3", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanSV4, "BlowerFanSV4", "", "F4");
                    AddSVID((int)SvidFs.ApdBlowerFanSV5, "BlowerFanSV5", "", "F4");
                    AddSVID((int)SvidFs.ApdConveyorSpeedSV, "ConveyorSpeedSV", "", "F4");
                    AddSVID((int)SvidFs.ApdN2ConcentrationSV, "N2ConcentrationSV", "", "F4");
                }
                else
                {
                    AddSVID((int)SvidPs.EquipmentID, "EquipmentID", "", "A");
                    AddSVID((int)SvidPs.EquipmentModelName, "EquipmentModelName", "", "A");
                    AddSVID((int)SvidPs.EquipmentSoftRevision, "EquipmentSoftRevision", "", "A");
                    AddSVID((int)SvidPs.Clock10004, "Clock", "", "A");
                    AddSVID((int)SvidPs.CurrentControlState, "CurrentControlState", "", "U1");
                    AddSVID((int)SvidPs.PreviousControlState, "PreviousControlState", "", "U1");
                    AddSVID((int)SvidPs.ControlStateChangeReasonCode, "ControlStateChangeReasonCode", "", "A");
                    AddSVID((int)SvidPs.ControlStateChangeReasonText, "ControlStateChangeReasonText", "", "A");
                    AddSVID((int)SvidPs.OperatorID, "OperatorID", "", "A");
                    AddSVID((int)SvidPs.OperatorName, "OperatorName", "", "A");
                    AddSVID((int)SvidPs.ControlStateChangeOrder, "ControlStateChangeOrder", "", "U1");
                    AddSVID((int)SvidPs.CurrentProcessState, "CurrentProcessState", "", "U1");
                    AddSVID((int)SvidPs.PreviousProcessState, "PreviousProcessState", "", "U1");
                    AddSVID((int)SvidPs.EquipmentOperationMode, "EquipmentOperationMode", "", "U1");
                    AddSVID((int)SvidPs.EqpOperationModeChangeOrderType, "EqpOperationModeChangeOrderType", "", "U1");
                    AddSVID((int)SvidPs.CurrentPPID, "CurrentPPID", "", "A");
                    AddSVID((int)SvidPs.PPStateChangedPPID, "PPStateChangedPPID", "", "A");
                    AddSVID((int)SvidPs.PPChangedState, "PPChangedState", "", "U1");
                    AddSVID((int)SvidPs.PPChangeOrderType, "PPChangeOrderType", "", "U1");
                    AddSVID((int)SvidPs.T3TimeoutData, "T3TimeoutData", "", "U1");
                    AddSVID((int)SvidPs.CTTimeoutData, "CTTimeoutData", "", "U1");
                    AddSVID((int)SvidPs.EquipmentConnectionState, "EquipmentConnectionState", "", "I2");
                    AddSVID((int)SvidPs.ChangedECList, "ChangedECList", "", "OBJECT");
                    AddSVID((int)SvidPs.ECChangeOrderType, "ECChangeOrderType", "", "U1");
                    AddSVID((int)SvidPs.AlarmSetList, "AlarmSetList", "", "OBJECT");
                    AddSVID((int)SvidPs.SubMaterialInfo, "SubMaterialInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.OutputSubMaterialInfo, "OutputSubMaterialInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentSubMaterialList_All, "CurrentSubMaterialList_All", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentLoadedLotInfo, "CurrentLoadedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentUserConfirmedLotInfo, "CurrentUserConfirmedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentPPSelectedLotInfo, "CurrentPPSelectedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentStartedLotInfo, "CurrentStartedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentCompletedLotInfo, "CurrentCompletedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.TestLotEndLotInfo, "TestLotEndLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentLotList_All, "CurrentLotList_All", "", "OBJECT");
                    AddSVID((int)SvidPs.DeletedLotInfo, "DeletedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.PQChangedLotInfo, "PQChangedLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.IdleReasonInfo, "IdleReasonInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.LotCancelInfo, "LotCancelInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.LotPauseInfo, "LotPauseInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.LotResumeInfo, "LotResumeInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.LotAbortInfo, "LotAbortInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.LastOperatorCallInfo, "LastOperatorCallInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.HostTerminalMessage, "HostTerminalMessage", "", "A");
                    AddSVID((int)SvidPs.EqpTerminalMessage, "EqpTerminalMessage", "", "A");
                    AddSVID((int)SvidPs.MaterialAPDMaterialInfo, "MaterialAPDMaterialInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.LotAPDLotInfo, "LotAPDLotInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentPPIDVersion, "CurrentPPIDVersion", "", "A");
                    AddSVID((int)SvidPs.SPECInfoRequestLotID, "SPECInfoRequestLotID", "", "A");
                    AddSVID((int)SvidPs.CurrentUserConfirmedSPECInfo, "CurrentUserConfirmedSPECInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.PanelTrackingData, "PanelTrackingData", "", "OBJECT");
                    AddSVID((int)SvidPs.LotScrapInfo, "LotScrapInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.CurrentLotIDList_All, "CurrentLotIDList_All", "", "OBJECT");
                    AddSVID((int)SvidPs.PersonalSeqInsfectionInfo, "PersonalSeqInsfectionInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.SubMaterialMeasurementInfo, "SubMaterialMeasurementInfo", "", "OBJECT");
                    AddSVID((int)SvidPs.PanelProcessingInfo, "PanelProcessingInfo", "", "OBJECT");


                    // Trace Data List.
                    AddSVID((int)SvidPs.TrcInputCount, "InputCount", "", "U4");
                    AddSVID((int)SvidPs.TrcOutputCount, "OutputCount", "", "U4");
                    AddSVID((int)SvidPs.TrcRecipeName, "RecipeName", "", "A");
                    AddSVID((int)SvidPs.TrcHeaterTempPV1, "HeaterTempPV1", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV2, "HeaterTempPV2", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV3, "HeaterTempPV3", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV4, "HeaterTempPV4", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV5, "HeaterTempPV5", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV6, "HeaterTempPV6", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV7, "HeaterTempPV7", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV8, "HeaterTempPV8", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV9, "HeaterTempPV9", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV10, "HeaterTempPV10", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV11, "HeaterTempPV11", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV12, "HeaterTempPV12", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV13, "HeaterTempPV13", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV14, "HeaterTempPV14", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV15, "HeaterTempPV15", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV16, "HeaterTempPV16", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV17, "HeaterTempPV17", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV18, "HeaterTempPV18", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV19, "HeaterTempPV19", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV20, "HeaterTempPV20", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV21, "HeaterTempPV21", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV22, "HeaterTempPV22", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV23, "HeaterTempPV23", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV24, "HeaterTempPV24", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV25, "HeaterTempPV25", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV26, "HeaterTempPV26", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV27, "HeaterTempPV27", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV28, "HeaterTempPV28", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV29, "HeaterTempPV29", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV30, "HeaterTempPV30", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV31, "HeaterTempPV31", "", "F4");
                    AddSVID((int)SvidPs.TrcHeaterTempPV32, "HeaterTempPV32", "", "F4");
                    AddSVID((int)SvidPs.TrcConveyorSpeedPV, "ConveyorSpeedPV", "", "F4");
                    AddSVID((int)SvidPs.TrcN2ConcentrationPV, "N2ConcentrationPV", "", "F4");

                    // Panel APD List
                    AddSVID((int)SvidPs.ApdInputCount, "InputCount", "", "U4");
                    AddSVID((int)SvidPs.ApdOutputCount, "OutputCount", "", "U4");
                    AddSVID((int)SvidPs.ApdRecipeName, "RecipeName", "", "A");
                    AddSVID((int)SvidPs.ApdLoginID, "LoginID", "", "A");
                    AddSVID((int)SvidPs.ApdHeaterTempPV1, "HeaterTempPV1", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV2, "HeaterTempPV2", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV3, "HeaterTempPV3", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV4, "HeaterTempPV4", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV5, "HeaterTempPV5", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV6, "HeaterTempPV6", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV7, "HeaterTempPV7", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV8, "HeaterTempPV8", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV9, "HeaterTempPV9", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV10, "HeaterTempPV10", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV11, "HeaterTempPV11", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV12, "HeaterTempPV12", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV13, "HeaterTempPV13", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV14, "HeaterTempPV14", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV15, "HeaterTempPV15", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV16, "HeaterTempPV16", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV17, "HeaterTempPV17", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV18, "HeaterTempPV18", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV19, "HeaterTempPV19", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV20, "HeaterTempPV20", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV21, "HeaterTempPV21", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV22, "HeaterTempPV22", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV23, "HeaterTempPV23", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV24, "HeaterTempPV24", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV25, "HeaterTempPV25", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV26, "HeaterTempPV26", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV27, "HeaterTempPV27", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV28, "HeaterTempPV28", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV29, "HeaterTempPV29", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV30, "HeaterTempPV30", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV31, "HeaterTempPV31", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempPV32, "HeaterTempPV32", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanPV1, "BlowerFanPV1", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanPV2, "BlowerFanPV2", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanPV3, "BlowerFanPV3", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanPV4, "BlowerFanPV4", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanPV5, "BlowerFanPV5", "", "F4");
                    AddSVID((int)SvidPs.ApdConveyorSpeedPV, "ConveyorSpeedPV", "", "F4");
                    AddSVID((int)SvidPs.ApdN2ConcentrationPV, "N2ConcentrationPV", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV1, "HeaterTempSV1", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV2, "HeaterTempSV2", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV3, "HeaterTempSV3", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV4, "HeaterTempSV4", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV5, "HeaterTempSV5", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV6, "HeaterTempSV6", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV7, "HeaterTempSV7", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV8, "HeaterTempSV8", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV9, "HeaterTempSV9", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV10, "HeaterTempSV10", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV11, "HeaterTempSV11", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV12, "HeaterTempSV12", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV13, "HeaterTempSV13", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV14, "HeaterTempSV14", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV15, "HeaterTempSV15", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV16, "HeaterTempSV16", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV17, "HeaterTempSV17", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV18, "HeaterTempSV18", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV19, "HeaterTempSV19", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV20, "HeaterTempSV20", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV21, "HeaterTempSV21", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV22, "HeaterTempSV22", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV23, "HeaterTempSV23", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV24, "HeaterTempSV24", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV25, "HeaterTempSV25", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV26, "HeaterTempSV26", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV27, "HeaterTempSV27", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV28, "HeaterTempSV28", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV29, "HeaterTempSV29", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV30, "HeaterTempSV30", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV31, "HeaterTempSV31", "", "F4");
                    AddSVID((int)SvidPs.ApdHeaterTempSV32, "HeaterTempSV32", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanSV1, "BlowerFanSV1", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanSV2, "BlowerFanSV2", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanSV3, "BlowerFanSV3", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanSV4, "BlowerFanSV4", "", "F4");
                    AddSVID((int)SvidPs.ApdBlowerFanSV5, "BlowerFanSV5", "", "F4");
                    AddSVID((int)SvidPs.ApdConveyorSpeedSV, "ConveyorSpeedSV", "", "F4");
                    AddSVID((int)SvidPs.ApdN2ConcentrationSV, "N2ConcentrationSV", "", "F4");
                }



                RegisterSVID();
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        public void SetSvValue(SvidPs vid, string value)
        {
            SetSVIDValue((int)vid, value);
        }

        public void SetSvValue(SvidPs vid, int value)
        {
            SetSVIDValue((int)vid, value.ToString());
        }

        public void SetSvValue(SvidPs vid, float value)
        {
            SetSVIDValue((int)vid, value.ToString());
        }

        public string GetSvValue(SvidPs svid)
        {
            return GetSVIDValue((int)svid);
        }

        // 260622 jdh
        public void SetSvValue(SvidFs vid, string value)
        {
            SetSVIDValue((int)vid, value);
        }

        // 260622 jdh
        public void SetSvValue(SvidFs vid, int value)
        {
            SetSVIDValue((int)vid, value.ToString());
        }

        // 260622 jdh
        public void SetSvValue(SvidFs vid, float value)
        {
            SetSVIDValue((int)vid, value.ToString());
        }

        // 260622 jdh
        public string GetSvValue(SvidFs svid)
        {
            return GetSVIDValue((int)svid);
        }




    }
}
