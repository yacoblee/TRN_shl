using System;

namespace DeokilDIA.Data
{
    // DIMES V3 does not define these four flows.  Keep their definitions in
    // configuration so that a confirmed vendor reply can be represented
    // without changing the fixed TR95001 / TR95009 / TR95032 production flow.
    public class DeokilMesWorkflowConfig
    {
        public DeokilMesProtocolDefinition DynamicEquipmentSelection { get; set; } =
            new DeokilMesProtocolDefinition();

        public DeokilMesProtocolDefinition WorkOrderRecipeSelection { get; set; } =
            new DeokilMesProtocolDefinition();

        // 호기 등록.xls에서 확인된 Reflow 호기만 기본 허용한다. MES 동적
        // 목록 기능이 확정되더라도 서버가 돌려준 임의 REF01을 바로 승인하지
        // 않고, 현장 승인 목록을 명시적으로 갱신해야 한다.
        public string AllowedReflowEquipmentIds { get; set; } =
            "S1-REF01-001|S2-REF01-001";

        // 통화상 작업지시와 로컬 Reflow 레시피의 매핑 방식은 미확정이다.
        // 기본은 작업자 수동 선택이며, 업체가 RecipeKey 규칙을 확정한 경우에만
        // 파일명 일치 검증을 설정으로 활성화한다.
        public DeokilMesRecipeMatchMode WorkOrderRecipeMatchMode { get; set; } =
            DeokilMesRecipeMatchMode.ManualLocalSelection;

        // DIMES V3의 Reflow TR95032 절에는 성공 응답 형식과 요청 상관키가
        // 정의되어 있지 않다. 수신 프레임은 진단 telemetry로만 해석하며,
        // 업체가 명시적으로 ACK 규칙을 확정하기 전에는 성공으로 단정하지 않는다.
        public DeokilMesInspectionAcknowledgementConfig InspectionResultAcknowledgement { get; set; } =
            new DeokilMesInspectionAcknowledgementConfig();

        // DIMES V3 p.8: XOUT3 또는 전 배열 XOUT1/2는 정지하고,
        // 정상 배열과 XOUT1/2가 혼재한 경우에만 진행한다.
        public DeokilMesXoutPolicy BarcodeXoutPolicy { get; set; } =
            DeokilMesXoutPolicy.RequireMixedOkAndXout12;

        public void EnsureDefaults()
        {
            if (DynamicEquipmentSelection == null) { DynamicEquipmentSelection = new DeokilMesProtocolDefinition(); }
            if (WorkOrderRecipeSelection == null) { WorkOrderRecipeSelection = new DeokilMesProtocolDefinition(); }
            if (InspectionResultAcknowledgement == null)
            {
                InspectionResultAcknowledgement = new DeokilMesInspectionAcknowledgementConfig();
            }
        }
    }

    public class DeokilMesInspectionAcknowledgementConfig
    {
        public bool Confirmed { get; set; } = false;
        public bool AcceptAnyNonErrorResponse { get; set; } = false;
        public int ExpectedRecordCount { get; set; } = -1;
        public string SuccessMsgCodes { get; set; } = "";
        public string SuccessMessages { get; set; } = "";
        public string SuccessBodies { get; set; } = "";
        public string SuccessMessageContains { get; set; } = "";
        public string SuccessBodyContains { get; set; } = "";

        public bool HasConfirmedRule
        {
            get
            {
                return Confirmed && (AcceptAnyNonErrorResponse || ExpectedRecordCount >= 0 ||
                    !string.IsNullOrWhiteSpace(SuccessMsgCodes) ||
                    !string.IsNullOrWhiteSpace(SuccessMessages) ||
                    !string.IsNullOrWhiteSpace(SuccessBodies) ||
                    !string.IsNullOrWhiteSpace(SuccessMessageContains) ||
                    !string.IsNullOrWhiteSpace(SuccessBodyContains));
            }
        }
    }

    public enum DeokilMesXoutPolicy
    {
        LegacySafe = 0,
        RequireMixedOkAndXout12 = 1,
        BlockAnyXout = 2,
        AllowAnyXoutWithBarcodeRows = 3
    }

    public enum DeokilMesRecipeMatchMode
    {
        ManualLocalSelection = 0,
        ExactFileName = 1,
        ExactFileNameWithoutExtension = 2
    }

    // A protocol is deliberately incomplete until the vendor supplies both
    // numeric TR codes and the exact semicolon field order for query/select.
    // Zero/empty values are safe defaults and never cause a TCP request.
    public class DeokilMesProtocolDefinition
    {
        public bool Enabled { get; set; } = false;
        public int ListTrCode { get; set; } = 0;
        public byte ListPacketId { get; set; } = 0x90;
        public bool ListRequestBodyRequired { get; set; } = false;
        public int SelectTrCode { get; set; } = 0;
        public byte SelectPacketId { get; set; } = 0x92;
        // Some DIMES flows establish the local choice solely through TR95001
        // or a later result TR.  In that case there is no select packet.
        public bool RequireSelectAcknowledgement { get; set; } = false;
        public string ListRequestFields { get; set; } = "";
        public string ListResponseFields { get; set; } = "";
        public string SelectRequestFields { get; set; } = "";
        // DIMES input TR acknowledgements may be Header-only.  Keep this false
        // unless the vendor explicitly defines a response Body field order.
        public bool SelectAckBodyRequired { get; set; } = false;
        public string SelectResponseFields { get; set; } = "";
        // When an ACK body is required, explicitly name the field whose value
        // proves success (for example Status with OK|SUCCESS). This prevents an
        // ErrGu=0 response containing NG/FAIL from completing the selection.
        public string SelectSuccessField { get; set; } = "";
        public string SelectSuccessValues { get; set; } = "";
        public DeokilMesListResponseMode ListResponseMode { get; set; } = DeokilMesListResponseMode.RecordCountTotal;
        public int ListResponseSettleMilliseconds { get; set; } = 250;

        public bool IsConfigured
        {
            get
            {
                return Enabled && ListTrCode > 0 && IsSupportedPacketId(ListPacketId) &&
                    (!ListRequestBodyRequired || !string.IsNullOrWhiteSpace(ListRequestFields)) &&
                    !string.IsNullOrWhiteSpace(ListResponseFields) &&
                    (!RequireSelectAcknowledgement ||
                        (SelectTrCode > 0 && IsSupportedPacketId(SelectPacketId) && !string.IsNullOrWhiteSpace(SelectRequestFields) &&
                         (!SelectAckBodyRequired ||
                            (!string.IsNullOrWhiteSpace(SelectResponseFields) &&
                             !string.IsNullOrWhiteSpace(SelectSuccessField) &&
                             !string.IsNullOrWhiteSpace(SelectSuccessValues)))));
            }
        }
        private static bool IsSupportedPacketId(byte value)
        {
            return value == 0x90 || value == 0x92;
        }
    }

    public enum DeokilMesListResponseMode
    {
        RecordCountTotal = 0,
        SequentialUntilQuiet = 1,
        Single = 2
    }
}
