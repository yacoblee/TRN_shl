using GEM2_STANDARD;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// TsmStandardSecsGem 장비가 Host에 보고하는 CEID 목록이다.
    /// 값은 SECS_GEM_Communication.docx Appendix C를 기준으로 고정한다.
    /// </summary>
    public enum Ceid
    {
        [Ceid(1000, "CONTROL_STATUS_CHANGE_OF", "Control state changes to OFFLINE")] ControlStatusChangeOffline = 1000,
        [Ceid(1001, "CONTROL_STATUS_CHANGE_OL", "Control state changes to ONLINE LOCAL")] ControlStatusChangeOnlineLocal = 1001,
        [Ceid(1002, "CONTROL_STATUS_CHANGE_OR", "Control state changes to ONLINE REMOTE")] ControlStatusChangeOnlineRemote = 1002,
        [Ceid(1003, "EQP_STATUS_CHANGE", "Limited GEM-visible equipment processing state changes")] EqpStatusChange = 1003,
        [Ceid(1004, "ALARM_SET_CLEAR", "Limited GEM alarm set/clear report. Direct alarm report also uses S5F1.")] AlarmSetClear = 1004,
        [Ceid(1005, "PCB_LOAD", "PCB In / Load event. Default report is snapshot at inlet/load timing.")] PcbLoad = 1005,
        [Ceid(1006, "PP_SELECT", "Process program / recipe selection command accepted or completed")] PpSelect = 1006,
        [Ceid(1007, "PCB_UNLOAD", "PCB Out / Unload event. Default report is snapshot at outlet/unload timing.")] PcbUnload = 1007,
        [Ceid(1008, "TRACE_DATA_READY", "Trace/profile data available at PCB output or agreed trace timing")] TraceDataReady = 1008,
        [Ceid(1009, "RECIPE_SELECT", "Recipe is selected or changed")] RecipeSelect = 1009,
        [Ceid(1010, "RECIPE_SAVE", "Recipe is saved")] RecipeSave = 1010,
        [Ceid(1011, "RECIPE_CREATE", "Recipe is created")] RecipeCreate = 1011,
        [Ceid(1012, "RECIPE_DELETE", "Recipe is deleted")] RecipeDelete = 1012,
        [Ceid(1013, "RECIPE_RENAME", "Recipe is renamed")] RecipeRename = 1013,

        /// <summary>
        /// 기존 코드 경로와 호환하기 위한 별칭이다.
        /// </summary>
        AlarmSet = AlarmSetClear,
        AlarmClear = AlarmSetClear,
    }
}
