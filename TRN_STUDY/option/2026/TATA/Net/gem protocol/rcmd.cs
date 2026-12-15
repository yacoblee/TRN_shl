using GEM2_TATA;
using TsmReference;

namespace TATA
{
    /// <summary>
    /// 코드 탐색과 기존 옵션 호환을 위해 보존하는 원격 명령 이름이다.
    /// Remote command names retained for code navigation and legacy option compatibility.
    /// GEM 등록은 이 enum 전체가 아니라 GemProtocol.GetRegisteredRemoteCommands()의 Appendix G 공식 목록만 사용한다.
    /// GEM registration uses only the Appendix G canonical list from GemProtocol.GetRegisteredRemoteCommands(), not every enum value.
    /// 아래 호환 명령은 S2F41 입력을 PCB_LOAD_CONFIRM 또는 PP_SELECT로 해석하기 위한 별칭이며 Host에 광고하지 않는다.
    /// Compatibility commands below are aliases accepted in S2F41 parsing and are not advertised to the Host.
    /// </summary>
    public enum Rcmd
    {
        [StringValue(TataSecsGemPolicy.RcmdStart)] Start,
        [StringValue(TataSecsGemPolicy.RcmdAuto)] Auto,
        [StringValue(TataSecsGemPolicy.RcmdStop)] Stop,
        [StringValue(TataSecsGemPolicy.RcmdAutoStop)] AutoStop,
        [StringValue(TataSecsGemPolicy.RcmdManual)] Manual,
        [StringValue(TataSecsGemPolicy.RcmdPpSelect)] PpSelect,
        [StringValue(TataSecsGemPolicy.RcmdPcbLoadConfirm)] PcbLoadConfirm,
        [StringValue(TataSecsGemPolicy.RcmdControlMode)] ControlMode,
        [StringValue(TataSecsGemPolicy.RcmdPpidSelect)] PpidSelect,
        [StringValue(TataSecsGemPolicy.RcmdRecipeSelect)] RecipeSelect,
        [StringValue(TataSecsGemPolicy.RcmdVerifyRecipe)] VerifyRecipe,
        [StringValue(TataSecsGemPolicy.RcmdRecipeVerify)] RecipeVerify,
        [StringValue(TataSecsGemPolicy.RcmdVerifyPpid)] VerifyPpid,
        [StringValue(TataSecsGemPolicy.RcmdPpidVerify)] PpidVerify,
        [StringValue(TataSecsGemPolicy.RcmdLoadConfirm)] LoadConfirm,
        [StringValue(TataSecsGemPolicy.RcmdBoardLoadConfirm)] BoardLoadConfirm,
        [StringValue(TataSecsGemPolicy.RcmdPanelLoadConfirm)] PanelLoadConfirm,
        [StringValue(TataSecsGemPolicy.RcmdBoardIdAssign)] BoardIdAssign,
        [StringValue(TataSecsGemPolicy.RcmdAssignBoardId)] AssignBoardId,
        [StringValue(TataSecsGemPolicy.RcmdSetBoardId)] SetBoardId,
        [StringValue(TataSecsGemPolicy.RcmdBoardId)] BoardId,
        [StringValue(TataSecsGemPolicy.RcmdBoardInfo)] BoardInfo,
        [StringValue(TataSecsGemPolicy.RcmdBoardInfoAssign)] BoardInfoAssign,
        [StringValue(TataSecsGemPolicy.RcmdPcbId)] PcbId,
        [StringValue(TataSecsGemPolicy.RcmdPcbIdAssign)] PcbIdAssign,
        [StringValue(TataSecsGemPolicy.RcmdAssignPcbId)] AssignPcbId,
        [StringValue(TataSecsGemPolicy.RcmdSetPcbId)] SetPcbId,
        [StringValue(TataSecsGemPolicy.RcmdPanelId)] PanelId,
        [StringValue(TataSecsGemPolicy.RcmdPanelIdAssign)] PanelIdAssign,
        [StringValue(TataSecsGemPolicy.RcmdAssignPanelId)] AssignPanelId,
        [StringValue(TataSecsGemPolicy.RcmdSetPanelId)] SetPanelId,
        [StringValue(TataSecsGemPolicy.RcmdSetControlMode)] SetControlMode,
        [StringValue(TataSecsGemPolicy.RcmdAutoStopAlias)] AutoStopAlias,
    }
}
