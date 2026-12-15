namespace TATA
{
    /// <summary>
    /// SECS_GEM_Communication.docx에서 확정한 TATA SECS/GEM 기준값을 보관한다.
    /// Holds the TATA SECS/GEM contract updated after on-site verification.
    /// RCMD, CPNAME, CEID, SVID, ECID, ALID에 대한 별도 Host deviation 문서가 없으므로
    /// 이 값들이 구현 계약으로 사용된다.
    /// These values are the implementation contract because no separate Host deviation
    /// document is available for RCMD, CPNAME, CEID, SVID, ECID, or ALID.
    /// </summary>
    internal static class TataSecsGemPolicy
    {
        /// <summary>
        /// TATA 옵션 런타임에서 허용하는 최대 Lane 수이다.
        /// Maximum lane count accepted by the TATA option runtime.
        /// 현재 TATA 현장 장비는 Host 보고 기준으로 Lane 1~3을 사용한다.
        /// The current TATA field machine uses lanes 1 through 3 for Host-visible reports.
        /// </summary>
        internal const int LaneCount = 3;

        /// <summary>
        /// TATA Host S2F31 시간 설정 요청의 정상 수신 응답값이다.
        /// </summary>
        internal const byte TimeSetAcceptedTiack = 0x00;

        /// <summary>
        /// 장비가 S2F41 PCB_LOAD_CONFIRM을 기다릴 때 사용하는 폴링 간격이다.
        /// Polling interval while the equipment waits for S2F41 PCB_LOAD_CONFIRM.
        /// </summary>
        internal const int PcbLoadConfirmPollMs = 1000;

        /// <summary>
        /// Host가 PCB_LOAD_CONFIRM을 보내지 않을 때 Lane이 영구 대기하지 않도록 하는 업무 응답 제한시간이다.
        /// HSMS transaction timeout(T3)과는 별개의 투입 승인 대기시간이다.
        /// </summary>
        internal const int PcbLoadConfirmWaitTimeoutMs = 5000;

        /// <summary>
        /// 기본 TSM Reflow Oven 기준에서 실제 보고에 사용하는 가열 Zone 수이다.
        /// Active heating zones confirmed for the current TATA field package.
        /// Appendix B는 최대 15개 Heat Zone을 예약하지만 기본 Snapshot Report는 1~9번만 사용한다.
        /// Appendix B reserves up to 15 heat zones. The TATA field machine uses 1 through 12.
        /// </summary>
        internal const int DefaultHeatZoneCount = 12;

        /// <summary>
        /// 기본 문서 기준에서 실제 보고에 사용하는 Entry/Front Zone 수이다.
        /// Active entry/front zone count confirmed for the current TATA field package.
        /// </summary>
        internal const int DefaultEntryZoneCount = 1;

        /// <summary>
        /// 기본 문서 기준에서 실제 보고에 사용하는 냉각 Zone 수이다.
        /// Active cooling zones confirmed for the current TATA field package.
        /// </summary>
        internal const int DefaultCoolZoneCount = 4;

        /// <summary>
        /// 기본 보고 기준에서 사용하는 Exit Zone 수이다.
        /// Exit zone count for the current TATA field report scope.
        /// 문서는 EXIT SVID를 예약하지만 표준 Snapshot에는 활성 Exit Zone을 포함하지 않는다.
        /// The document keeps EXIT SVIDs reserved but does not include an active exit zone in the standard snapshot.
        /// </summary>
        internal const int DefaultExitZoneCount = 0;

        /// <summary>
        /// RPPM is not installed at the TATA site and must not be exposed through the current Host SVID namelist.
        /// </summary>
        internal static readonly bool EnableRppmSvids = false;

        /// <summary>
        /// RTPM exists at the site, but detailed channel/profile SVIDs are excluded from the current Host scope
        /// until TATA confirms the exact profile channel/report contract.
        /// </summary>
        internal static readonly bool EnableRtpmDetailSvids = false;

        /// <summary>
        /// TRACE_DATA_READY is tied to RTPM/profile data and is not part of the current TATA Host scope.
        /// </summary>
        internal static readonly bool EnableTraceDataReadyEvent = false;

        /// <summary>
        /// TRACE DATA TIME is tied to TRACE_DATA_READY/RTPM profile reporting and is not part of the current TATA Host scope.
        /// </summary>
        internal static readonly bool EnableTraceDataTimeSvid = false;

        /// <summary>
        /// The TATA field conveyor is mesh type, so rail/conveyor-width values are not part of the current Host scope.
        /// </summary>
        internal static readonly bool EnableConveyorWidthSvids = false;

        /// <summary>
        /// The current field PLC does not include MES-controlled SMEMA block/release logic, so SMEMA status SVIDs are hidden.
        /// </summary>
        internal static readonly bool EnableSmemaStatusSvids = false;

        /// <summary>
        /// The current TATA field layout does not expose an Exit Zone in the current Host scope.
        /// This is a site/package decision, not a general TSM reflow default.
        /// </summary>
        internal static readonly bool EnableExitZoneSvids = false;

        internal const int RppmSvidStart = 5000;
        internal const int RppmSvidEnd = 5021;
        internal const int RtpmSvidStart = 6000;
        internal const int RtpmSvidEnd = 6439;

        /// <summary>
        /// Returns whether an SVID is part of the current TATA Host-visible contract.
        /// Dormant option SVID enum values are kept for compatibility but are not registered to GEM.
        /// </summary>
        internal static bool IsDefaultActiveSvid(int svid)
        {
            if (svid >= RppmSvidStart && svid <= RppmSvidEnd)
                return EnableRppmSvids;

            if (svid >= RtpmSvidStart && svid <= RtpmSvidEnd)
                return EnableRtpmDetailSvids;

            if (svid == 1222)
                return EnableTraceDataTimeSvid;

            if (svid == 1120 || svid == 3010 || svid == 3011)
                return EnableConveyorWidthSvids;

            if (svid == 3040 || svid == 3041)
                return EnableSmemaStatusSvids;

            if (svid == 2070 || svid == 2170)
                return EnableExitZoneSvids;

            if (svid >= 1200 && svid <= 1203)
                return svid - 1200 < LaneCount;

            if (svid >= 1210 && svid <= 1213)
                return svid - 1210 < LaneCount;

            return true;
        }

        internal static bool IsDefaultActiveCeid(int ceid)
        {
            if (ceid == 1008)
                return EnableTraceDataReadyEvent;

            return true;
        }

        internal static bool IsDefaultActiveAlid(int alid)
        {
            if (!EnableConveyorWidthSvids && (alid == 9003 || alid == 9004 || alid == 9022))
                return false;

            if (!EnableRppmSvids && alid == 9021)
                return false;

            if (alid == 9032 || alid == 9035 || alid == 9036)
                return false;

            return true;
        }

        /// <summary>
        /// Appendix B가 정의한 최대 Heat Zone SVID 수이다.
        /// Maximum heat zone SVID count defined by Appendix B.
        /// </summary>
        internal const int MaxHeatZoneCount = 15;

        /// <summary>
        /// Appendix B가 정의한 최대 Cooling Zone SVID 수이다.
        /// Maximum cooling zone SVID count defined by Appendix B.
        /// </summary>
        internal const int MaxCoolZoneCount = 10;

        /// <summary>
        /// 기존 S7 Recipe Body 호환 포맷터가 사용하는 Heat Zone 수이다.
        /// Heat-zone count used by the legacy S7 recipe body compatibility formatter.
        /// </summary>
        internal const int RecipeBodyHeatZoneCount = 10;

        /// <summary>
        /// 기존 S7 Recipe Body 호환 포맷터가 사용하는 Cooling Zone 수이다.
        /// Cooling-zone count used by the legacy S7 recipe body compatibility formatter.
        /// </summary>
        internal const int RecipeBodyCoolZoneCount = 2;

        /// <summary>
        /// 기존 S7 Recipe Body 호환 포맷터가 사용하는 BMS 수이다.
        /// BMS count used by the legacy S7 recipe body compatibility formatter.
        /// </summary>
        internal const int RecipeBodyBmsCount = 5;

        /// <summary>
        /// PCB 투입 승인을 의미하는 표준 CONFIRM_FLAG 값이다.
        /// Canonical CONFIRM_FLAG value for accepting PCB loading.
        /// </summary>
        internal const string ConfirmAccept = "T";

        /// <summary>
        /// 레시피 변경 및 재스캔 요청을 의미하는 표준 CONFIRM_FLAG 값이다.
        /// Canonical CONFIRM_FLAG value for requesting recipe change and rescan.
        /// </summary>
        internal const string ConfirmRecipeChange = "R";

        /// <summary>
        /// PCB 투입 거부를 의미하는 표준 CONFIRM_FLAG 값이다.
        /// Canonical CONFIRM_FLAG value for rejecting PCB loading.
        /// </summary>
        internal const string ConfirmReject = "F";

        /// <summary>
        /// 장비가 로컬 승인 결과를 만들 때 기록하는 작업자 값이다.
        /// Operator value recorded when the equipment creates a local accept result.
        /// </summary>
        internal const string LocalConfirmOperator = "SYSTEM";

        /// <summary>
        /// 장비가 로컬 승인 결과를 만들 때 기록하는 메시지 값이다.
        /// Message value recorded when the equipment creates a local accept result.
        /// </summary>
        internal const string LocalConfirmMessage = "AUTO ACCEPTED BY EQUIPMENT";

        /// <summary>
        /// Appendix G의 START 원격 명령이다. 등록은 하지만 옵션에서 명시적으로 허용하기 전에는 차단한다.
        /// Appendix G START remote command. It is registered but blocked unless explicitly enabled.
        /// </summary>
        internal const string RcmdStart = "START";

        /// <summary>
        /// Site-enabled AUTO command. START is retained as a field-compatible synonym.
        /// </summary>
        internal const string RcmdAuto = "AUTO";

        /// <summary>
        /// Site-enabled STOP command.
        /// </summary>
        internal const string RcmdStop = "STOP";

        /// <summary>
        /// Site-enabled AUTOSTOP command.
        /// </summary>
        internal const string RcmdAutoStop = "AUTOSTOP";

        /// <summary>
        /// Site-enabled MANUAL command.
        /// </summary>
        internal const string RcmdManual = "MANUAL";

        /// <summary>
        /// Compatibility spelling accepted as AUTOSTOP input but not registered as an official Host RCMD.
        /// </summary>
        internal const string RcmdAutoStopAlias = "AUTO_STOP";

        /// <summary>
        /// Appendix G의 PP_SELECT 원격 명령이다.
        /// Appendix G PP_SELECT remote command.
        /// </summary>
        internal const string RcmdPpSelect = "PP_SELECT";

        /// <summary>
        /// PP_SELECT로 해석하는 기존 호환 명령명이다.
        /// Legacy command spelling interpreted as PP_SELECT.
        /// </summary>
        internal const string RcmdPpidSelect = "PPID_SELECT";

        /// <summary>
        /// PP_SELECT로 해석하는 기존 호환 명령명이다.
        /// Legacy command spelling interpreted as PP_SELECT.
        /// </summary>
        internal const string RcmdRecipeSelect = "RECIPE_SELECT";

        /// <summary>
        /// 레시피 검증을 위한 내부 호환 명령이다.
        /// Internal compatibility command for recipe verification.
        /// Appendix G에 정의되지 않았으므로 표준 Host 명령으로 광고하지 않는다.
        /// It is not advertised as a canonical Host command because Appendix G does not define it.
        /// </summary>
        internal const string RcmdVerifyRecipe = "VERIFY_RECIPE";

        /// <summary>
        /// 레시피 검증을 위한 내부 호환 명령이다.
        /// Internal compatibility command for recipe verification.
        /// </summary>
        internal const string RcmdRecipeVerify = "RECIPE_VERIFY";

        /// <summary>
        /// PPID 검증을 위한 내부 호환 명령이다.
        /// Internal compatibility command for PPID verification.
        /// </summary>
        internal const string RcmdVerifyPpid = "VERIFY_PPID";

        /// <summary>
        /// PPID 검증을 위한 내부 호환 명령이다.
        /// Internal compatibility command for PPID verification.
        /// </summary>
        internal const string RcmdPpidVerify = "PPID_VERIFY";

        /// <summary>
        /// Appendix G의 PCB 투입 확인 명령이다.
        /// Appendix G PCB load confirmation command.
        /// Board ID, Lot ID, recipe, lane, 투입 판정 데이터는 이 명령을 표준 Host 경로로 사용한다.
        /// This is the canonical Host path for Board ID, Lot ID, recipe, lane, and load decision data.
        /// </summary>
        internal const string RcmdPcbLoadConfirm = "PCB_LOAD_CONFIRM";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdLoadConfirm = "LOAD_CONFIRM";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdBoardLoadConfirm = "BOARD_LOAD_CONFIRM";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdPanelLoadConfirm = "PANEL_LOAD_CONFIRM";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdBoardIdAssign = "BOARD_ID_ASSIGN";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdAssignBoardId = "ASSIGN_BOARD_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdSetBoardId = "SET_BOARD_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdBoardId = "BOARD_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdBoardInfo = "BOARD_INFO";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdBoardInfoAssign = "BOARD_INFO_ASSIGN";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdPcbId = "PCB_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdPcbIdAssign = "PCB_ID_ASSIGN";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdAssignPcbId = "ASSIGN_PCB_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdSetPcbId = "SET_PCB_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdPanelId = "PANEL_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdPanelIdAssign = "PANEL_ID_ASSIGN";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdAssignPanelId = "ASSIGN_PANEL_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력으로 허용하지만 등록하지 않는 기존 호환 명령명이다.
        /// Legacy command spelling accepted as PCB_LOAD_CONFIRM input but not registered.
        /// </summary>
        internal const string RcmdSetPanelId = "SET_PANEL_ID";

        /// <summary>
        /// Appendix G의 CONTROL_MODE 원격 명령이다. 등록은 하지만 옵션에서 명시적으로 허용하기 전에는 차단한다.
        /// Appendix G CONTROL_MODE remote command. It is registered but blocked unless explicitly enabled.
        /// </summary>
        internal const string RcmdControlMode = "CONTROL_MODE";

        /// <summary>
        /// CONTROL_MODE로 해석하는 기존 호환 명령명이다.
        /// Legacy command spelling interpreted as CONTROL_MODE.
        /// </summary>
        internal const string RcmdSetControlMode = "SET_CONTROL_MODE";

        /// <summary>
        /// GEM 라이브러리에 등록할 Appendix G 표준 원격 명령 목록이다.
        /// Remote commands registered to the GEM library as the canonical Appendix G command list.
        /// </summary>
        internal static readonly string[] CanonicalRemoteCommands =
        {
            RcmdStart,
            RcmdAuto,
            RcmdStop,
            RcmdAutoStop,
            RcmdManual,
            RcmdPpSelect,
            RcmdPcbLoadConfirm,
            RcmdControlMode,
        };

        /// <summary>
        /// S2F41 수신 시 허용하는 기존 호환 명령 목록이다. 이 목록은 Host에 공식 RCMD로 등록하지 않는다.
        /// Legacy command aliases accepted during S2F41 parsing. These names are not registered as official Host RCMDs.
        /// </summary>
        internal static readonly string[] CompatibilityRemoteCommandAliases =
        {
            RcmdAutoStopAlias,
            RcmdPpidSelect,
            RcmdRecipeSelect,
            RcmdVerifyRecipe,
            RcmdRecipeVerify,
            RcmdVerifyPpid,
            RcmdPpidVerify,
            RcmdLoadConfirm,
            RcmdBoardLoadConfirm,
            RcmdPanelLoadConfirm,
            RcmdBoardIdAssign,
            RcmdAssignBoardId,
            RcmdSetBoardId,
            RcmdBoardId,
            RcmdBoardInfo,
            RcmdBoardInfoAssign,
            RcmdPcbId,
            RcmdPcbIdAssign,
            RcmdAssignPcbId,
            RcmdSetPcbId,
            RcmdPanelId,
            RcmdPanelIdAssign,
            RcmdAssignPanelId,
            RcmdSetPanelId,
            RcmdSetControlMode,
        };

        /// <summary>
        /// PP_SELECT에서 사용하는 Appendix G PPID CPNAME이다.
        /// Appendix G PPID CPNAME for PP_SELECT.
        /// </summary>
        internal const string CpPpid = "PPID";

        /// <summary>
        /// PCB_LOAD_CONFIRM에서 사용하는 Appendix G CONFIRM_FLAG CPNAME이다.
        /// Appendix G CONFIRM_FLAG CPNAME for PCB_LOAD_CONFIRM.
        /// </summary>
        internal const string CpConfirmFlag = "CONFIRM_FLAG";

        /// <summary>
        /// PCB_LOAD_CONFIRM에서 사용하는 Appendix G PCB_ID CPNAME이다.
        /// Appendix G PCB_ID CPNAME for PCB_LOAD_CONFIRM.
        /// </summary>
        internal const string CpPcbId = "PCB_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM에서 사용하는 Appendix G LOT_ID CPNAME이다.
        /// Appendix G LOT_ID CPNAME for PCB_LOAD_CONFIRM.
        /// </summary>
        internal const string CpLotId = "LOT_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM에서 사용하는 Appendix G OPER_ID CPNAME이다.
        /// Appendix G OPER_ID CPNAME for PCB_LOAD_CONFIRM.
        /// </summary>
        internal const string CpOperId = "OPER_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM에서 사용하는 Appendix G PROD_ID CPNAME이다.
        /// Appendix G PROD_ID CPNAME for PCB_LOAD_CONFIRM.
        /// </summary>
        internal const string CpProdId = "PROD_ID";

        /// <summary>
        /// PCB_LOAD_CONFIRM에서 사용하는 Appendix G RECIPE_NAME CPNAME이다.
        /// Appendix G RECIPE_NAME CPNAME for PCB_LOAD_CONFIRM.
        /// </summary>
        internal const string CpRecipeName = "RECIPE_NAME";

        /// <summary>
        /// PCB_LOAD_CONFIRM에서 사용하는 Appendix G CONFIRM_MSG CPNAME이다.
        /// Appendix G CONFIRM_MSG CPNAME for PCB_LOAD_CONFIRM.
        /// </summary>
        internal const string CpConfirmMsg = "CONFIRM_MSG";

        /// <summary>
        /// PCB_LOAD_CONFIRM 입력에서만 허용하는 기존 호환 Lane CPNAME이다.
        /// Legacy compatibility-only lane CPNAME accepted on PCB_LOAD_CONFIRM input.
        /// </summary>
        internal const string CpLane = "LANE";

        /// <summary>
        /// Appendix G 기준 PCB_LOAD_CONFIRM 표준 CPNAME 목록이다.
        /// Canonical Appendix G PCB_LOAD_CONFIRM CPNAME list.
        /// </summary>
        internal static readonly string[] PcbLoadConfirmCanonicalCpNames =
        {
            CpConfirmFlag,
            CpPcbId,
            CpLotId,
            CpOperId,
            CpProdId,
            CpRecipeName,
            CpConfirmMsg,
        };

        /// <summary>
        /// 허용하는 CONFIRM_FLAG 표기 목록이다. 첫 번째 항목이 표준 CPNAME이다.
        /// Accepted CONFIRM_FLAG spellings. The first item is the canonical CPNAME.
        /// </summary>
        internal static readonly string[] CpConfirmFlagAliases = { CpConfirmFlag, "CONFIRMFLAG", "RESULT", "LOAD_CONFIRM", "LOAD_FLAG" };

        /// <summary>
        /// 허용하는 PCB ID 표기 목록이다. 첫 번째 항목이 표준 CPNAME이다.
        /// Accepted PCB ID spellings. The first item is the canonical CPNAME.
        /// </summary>
        internal static readonly string[] CpPcbIdAliases = { CpPcbId, "PCBID", "BOARD_ID", "BOARDID", "PANEL_ID", "PANELID" };

        /// <summary>
        /// 허용하는 LOT_ID 표기 목록이다. 첫 번째 항목이 표준 CPNAME이다.
        /// Accepted LOT_ID spellings. The first item is the canonical CPNAME.
        /// </summary>
        internal static readonly string[] CpLotIdAliases = { CpLotId, "LOTID" };

        /// <summary>
        /// 허용하는 OPER_ID 표기 목록이다. 첫 번째 항목이 표준 CPNAME이다.
        /// Accepted OPER_ID spellings. The first item is the canonical CPNAME.
        /// </summary>
        internal static readonly string[] CpOperIdAliases = { CpOperId, "OPERID", "OPERATOR_ID", "OPERATORID" };

        /// <summary>
        /// 허용하는 PROD_ID 표기 목록이다. 첫 번째 항목이 표준 CPNAME이다.
        /// Accepted PROD_ID spellings. The first item is the canonical CPNAME.
        /// </summary>
        internal static readonly string[] CpProdIdAliases = { CpProdId, "PRODID", "PRODUCT_ID", "PRODUCTID" };

        /// <summary>
        /// PCB_LOAD_CONFIRM에서 허용하는 recipe 표기 목록이다. 첫 번째 항목이 표준 CPNAME이다.
        /// Accepted recipe spellings for PCB_LOAD_CONFIRM. The first item is the canonical CPNAME.
        /// </summary>
        internal static readonly string[] CpRecipeAliases = { CpRecipeName, "RECIPE_ID", "RECIPEID", CpPpid, "PROFILE_ID", "PROFILEID" };

        /// <summary>
        /// PP_SELECT에서 허용하는 recipe 표기 목록이다. 첫 번째 항목이 표준 CPNAME이다.
        /// Accepted recipe spellings for PP_SELECT. The first item is the canonical CPNAME.
        /// </summary>
        internal static readonly string[] CpPpidAliases = { CpPpid, CpRecipeName, "RECIPE_ID", "RECIPEID", "PROFILE_ID", "PROFILEID" };

        /// <summary>
        /// 허용하는 기존 호환 Lane 표기 목록이다. Appendix G에는 등록하지 않는다.
        /// Accepted legacy lane spellings. These are not registered in Appendix G.
        /// </summary>
        internal static readonly string[] CpLaneAliases = { CpLane, "LANE_NO", "LANENO", "LANE_ID", "LANEID" };

        /// <summary>
        /// 허용하는 확인 메시지 표기 목록이다. 첫 번째 항목이 표준 CPNAME이다.
        /// Accepted confirmation message spellings. The first item is the canonical CPNAME.
        /// </summary>
        internal static readonly string[] CpConfirmMsgAliases = { CpConfirmMsg, "CONFIRMMSG", "MESSAGE", "MSG" };

        /// <summary>
        /// 장비 내부 알람 번호를 Appendix F에 정의된 ALID 값으로 변환한다.
        /// Converts equipment alarm numbers to the ALID values defined by Appendix F.
        /// </summary>
        internal static int MapAlarmToDocumentAlid(int sourceAlarmId)
        {
            switch (sourceAlarmId)
            {
                case 0: return 9000;
                case 1: return 9001;
                case 2: return 9002;
                case 3: return 9003;
                case 4: return 9004;
                case 5: return 9005;
                case 6: return 9006;
                case 7: return 9007;
                case 8: return 9008;
                case 9: return 9009;
                case 10: return 9010;
                case 11: return 9011;
                case 12: return 9012;
                case 13: return 9013;
                case 14: return 9014;
                case 15: return 9015;
                case 16: return 9016;
                case 17: return 9017;
                case 18: return 9018;
                case 19: return 9019;
                case 20: return 9020;
                case 23: return 9021;
                case 24: return 9022;
                case 25: return 9023;
                case 26: return 9024;
                case 27: return 9025;
                case 33: return 9026;
                case 69: return 9026;
                case 29: return 9027;
                case 30: return 9028;
                case 31: return 9029;
                case 32: return 9030;
                case 34: return 9031;
                case 35: return 9032;
                case 47: return 9032;
                case 41: return 9033;
                case 42: return 9034;
                case 45: return 9035;
                case 52: return 9036;
                case 56: return 9037;
                case 57: return 9038;
                case 58: return 9039;
                case 61: return 9040;
                case 63: return 9041;
                default: return 9000;
            }
        }
    }
}
