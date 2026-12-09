using GEM2_STANDARD;
using TsmReference;

namespace TsmStandardSecsGem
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
        [StringValue(TsmStandardSecsGemPolicy.RcmdStart)] Start,
        [StringValue(TsmStandardSecsGemPolicy.RcmdAuto)] Auto,
        [StringValue(TsmStandardSecsGemPolicy.RcmdStop)] Stop,
        [StringValue(TsmStandardSecsGemPolicy.RcmdAutoStop)] AutoStop,
        [StringValue(TsmStandardSecsGemPolicy.RcmdManual)] Manual,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPpSelect)] PpSelect,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPcbLoadConfirm)] PcbLoadConfirm,
        [StringValue(TsmStandardSecsGemPolicy.RcmdControlMode)] ControlMode,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPpidSelect)] PpidSelect,
        [StringValue(TsmStandardSecsGemPolicy.RcmdRecipeSelect)] RecipeSelect,
        [StringValue(TsmStandardSecsGemPolicy.RcmdVerifyRecipe)] VerifyRecipe,
        [StringValue(TsmStandardSecsGemPolicy.RcmdRecipeVerify)] RecipeVerify,
        [StringValue(TsmStandardSecsGemPolicy.RcmdVerifyPpid)] VerifyPpid,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPpidVerify)] PpidVerify,
        [StringValue(TsmStandardSecsGemPolicy.RcmdLoadConfirm)] LoadConfirm,
        [StringValue(TsmStandardSecsGemPolicy.RcmdBoardLoadConfirm)] BoardLoadConfirm,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPanelLoadConfirm)] PanelLoadConfirm,
        [StringValue(TsmStandardSecsGemPolicy.RcmdBoardIdAssign)] BoardIdAssign,
        [StringValue(TsmStandardSecsGemPolicy.RcmdAssignBoardId)] AssignBoardId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdSetBoardId)] SetBoardId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdBoardId)] BoardId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdBoardInfo)] BoardInfo,
        [StringValue(TsmStandardSecsGemPolicy.RcmdBoardInfoAssign)] BoardInfoAssign,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPcbId)] PcbId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPcbIdAssign)] PcbIdAssign,
        [StringValue(TsmStandardSecsGemPolicy.RcmdAssignPcbId)] AssignPcbId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdSetPcbId)] SetPcbId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPanelId)] PanelId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdPanelIdAssign)] PanelIdAssign,
        [StringValue(TsmStandardSecsGemPolicy.RcmdAssignPanelId)] AssignPanelId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdSetPanelId)] SetPanelId,
        [StringValue(TsmStandardSecsGemPolicy.RcmdSetControlMode)] SetControlMode,
        [StringValue(TsmStandardSecsGemPolicy.RcmdAutoStopAlias)] AutoStopAlias,
    }
}
