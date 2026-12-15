using GEM2;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SKH_ICN_2F_N70E103M
{
    public enum Ceid
    {
        
        [Ceid(1000, "CONTROL_STATUS_CHANGE_OF", "OFFLINE")] ControlStatusChangeOffline = 1000,
        [Ceid(1001, "CONTROL_STATUS_CHANGE_OL", "ONLINE LOCAL")] ControlStatusChangeOnlineLocal,
        [Ceid(1002, "CONTROL_STATUS_CHANGE_OR", "ONLINE REMOTE")] ControlStatusChangeOnlineRemote,
        [Ceid(1003, "EQP_STATUS_CHANGE", "장비의 프로세스 상태가 변경되었을 때")] EqpStatusChange,
        [Ceid(1004, "ALARM_SET", "장비에서 발생되는 Alarm Set과 Clear를 보고하는 이벤트")] AlarmSet,
        [Ceid(1005, "PCB_LOAD", "PCB가 Reflow에 투입 전에 발생되는 이벤트")] PcbLoad,
        [Ceid(1006, "PP_SELECT", "PCB가 Reflow에 투입 후에 발생되는 이벤트")] PpSelect,
        [Ceid(1007, "PCB_UNLOAD", "PCB가 Reflow에 배출 시에 발생되는 이벤트")] PcbUnload,
        [Ceid(1008, "KIC_UNLOAD", "PCB가 Reflow에 배출 시에 발생되는 KIC Data 이벤트")] KicUnload,
        [Ceid(1009, "RECIPE_SELECT", "장비는 레시피 로딩 시 이벤트를 발생한다.")] RecipeSelect,
        [Ceid(1010, "RECIPE_SAVE", "장비는 레시피 저장 시 이벤트를 발생한다.")] RecipeSave,
        [Ceid(1011, "RECIPE_CREATE", "장비는 레시피 생성 시 이벤트를 발생한다.")] RecipeCreate,
        [Ceid(1012, "RECIPE_DELETE", "장비는 레시피 삭제 시 이벤트를 발생한다.")] RecipeDelete,
        [Ceid(1013, "RECIPE_RENAME", "호스트에서 S1F3을 요청 시 S1F4를 응답하고 이벤트를 발생한다.")] RecipeRename,
    }
}
