using DeokilDIA.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DeokilDIA.Model
{
    // This is state only.  It does not infer a DIMES TR number or serialize a
    // request body.  A protocol adapter may consume these contracts only after
    // the vendor has supplied the corresponding definition in configuration.
    public sealed class DeokilMesWorkflowState : EventArgs
    {
        public DeokilMesWorkflowReadiness DynamicEquipmentSelection { get; private set; }
        public DeokilMesWorkflowReadiness WorkOrderRecipeSelection { get; private set; }

        public static DeokilMesWorkflowState Create(DeokilMesWorkflowConfig config)
        {
            if (config == null) { config = new DeokilMesWorkflowConfig(); }
            config.EnsureDefaults();
            return new DeokilMesWorkflowState
            {
                DynamicEquipmentSelection = DeokilMesWorkflowReadiness.Create(
                    "MES equipment list/selection", config.DynamicEquipmentSelection),
                WorkOrderRecipeSelection = DeokilMesWorkflowReadiness.Create(
                    "MES work order/recipe selection", config.WorkOrderRecipeSelection)
            };
        }
    }

    public sealed class DeokilMesWorkflowReadiness
    {
        public string Name { get; private set; }
        public bool IsEnabled { get; private set; }
        public bool IsConfigured { get; private set; }
        public string StatusText { get; private set; }

        internal static DeokilMesWorkflowReadiness Create(string name, DeokilMesProtocolDefinition definition)
        {
            bool enabled = definition != null && definition.Enabled;
            bool configured = definition != null && definition.IsConfigured;
            return new DeokilMesWorkflowReadiness
            {
                Name = name,
                IsEnabled = enabled,
                IsConfigured = configured,
                StatusText = configured
                    ? name + " specification confirmed"
                    : enabled
                        ? name + " TR/field order not confirmed"
                        : name + " disabled (current fixed workflow)"
            };
        }
    }

    // Actual decoded records are published by the future protocol adapter; no
    // candidate is synthesized from a fixed equipment list.
    public sealed class DeokilMesDynamicEquipmentCandidates : EventArgs
    {
        public IList<DeokilMesEquipmentInfo> Equipments { get; private set; }

        public DeokilMesDynamicEquipmentCandidates(IEnumerable<DeokilMesEquipmentInfo> equipments)
        {
            Equipments = (equipments ?? Enumerable.Empty<DeokilMesEquipmentInfo>())
                .Where(item => item != null)
                .Select(item => item.Clone())
                .ToList();
        }
    }

    public sealed class DeokilMesWorkflowResponse
    {
        public bool IsSuccess { get; set; }
        public bool IsError { get; set; }
        public bool RequiresReconnect { get; set; }
        public string Message { get; set; } = "";
        public string SourceEquipmentId { get; set; } = "";
        public int SourceSessionEpoch { get; set; }
        public long SourceEquipmentVerificationGeneration { get; set; }
        public IList<string[]> Rows { get; set; } = new List<string[]>();
        public IList<DeokilMesInspectionResultAcknowledgement> Headers { get; set; } =
            new List<DeokilMesInspectionResultAcknowledgement>();
    }

    public sealed class DeokilMesWorkOrderInfo
    {
        public string SourceEquipmentId { get; set; } = "";
        public int SourceSessionEpoch { get; set; }
        public long SourceEquipmentVerificationGeneration { get; set; }
        public string WorkOrderId { get; set; } = "";
        public string RevisionPartNumber { get; set; } = "";
        public string ItemName { get; set; } = "";
        public string OrderedQuantity { get; set; } = "";
        public string CompletedQuantity { get; set; } = "";
        public string RemainingQuantity { get; set; } = "";
        public string RecipeKey { get; set; } = "";

        public string DisplayText
        {
            get
            {
                string title = string.IsNullOrWhiteSpace(WorkOrderId) ? "Work Order" : WorkOrderId;
                return string.IsNullOrWhiteSpace(RevisionPartNumber) ? title : title + " / " + RevisionPartNumber;
            }
        }
    }

    // This is the handoff from a confirmed MES work-order selection to the
    // existing TRN RecipeForm.  RecipeKey is opaque: it is not treated as a
    // local filename until the vendor mapping is explicitly supplied.
    public sealed class DeokilMesWorkOrderRecipeSelectionRequest : EventArgs
    {
        public string WorkOrderId { get; set; } = "";
        public string RecipeKey { get; set; } = "";
        public DeokilMesRecipeMatchMode RecipeMatchMode { get; set; } =
            DeokilMesRecipeMatchMode.ManualLocalSelection;
        public string SourceTrCode { get; set; } = "";
        public bool Handled { get; set; }
        public bool IsSuccessful { get; set; }
        public string SelectedRecipeFileName { get; set; } = "";
        public string FailureMessage { get; set; } = "";
    }

    public sealed class DeokilMesInspectionResultAcknowledgement : EventArgs
    {
        public long RequestId { get; set; }
        public string MainBarcode { get; set; } = "";
        public string EquipmentId { get; set; } = "";
        public DeokilMesInspectionDeliveryStatus DeliveryStatus { get; set; } =
            DeokilMesInspectionDeliveryStatus.ResponseReceivedUnverified;
        public int TrCode { get; set; }
        public byte PacketId { get; set; }
        public char ErrGu { get; set; }
        public string MsgCd { get; set; } = "";
        public string Msg { get; set; } = "";
        public string Body { get; set; } = "";
        public int RecordCount { get; set; }
        public bool IsError { get; set; }
        public bool IsAccepted { get; set; }
    }

    // TR95032 does not gate physical Reflow operation and completes on guarded
    // TCP write. ACK-related values remain only for old journal compatibility
    // and optional, non-correlated server telemetry.
    public enum DeokilMesInspectionDeliveryStatus
    {
        Pending = 0,
        NotSent = 1,
        Queued = 2,
        SentAwaitingResponse = 3,
        ResponseReceivedUnverified = 4,
        Accepted = 5,
        Rejected = 6,
        CancelledBeforeSend = 7,
        UnknownTimeout = 8,
        UnknownDisconnect = 9,
        // Current terminal value for a successful one-way TCP write.
        Transmitted = 10,
        // The login session is usable for transport testing, but the operator
        // identity was not verified by DIMES. Never auto-retry this result.
        BlockedUnverifiedEmployee = 11
    }

    public sealed class DeokilMesInspectionDeliveryStatusChanged : EventArgs
    {
        public long RequestId { get; set; }
        public string MainBarcode { get; set; } = "";
        public string EquipmentId { get; set; } = "";
        public DeokilMesInspectionDeliveryStatus Status { get; set; }
        public string Message { get; set; } = "";
        public DeokilMesInspectionResultAcknowledgement Acknowledgement { get; set; }

        public bool IsRegistrationStatusUnknown =>
            Status == DeokilMesInspectionDeliveryStatus.UnknownTimeout ||
            Status == DeokilMesInspectionDeliveryStatus.UnknownDisconnect ||
            Status == DeokilMesInspectionDeliveryStatus.ResponseReceivedUnverified;
    }
}
