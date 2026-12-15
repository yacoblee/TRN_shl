using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTPM
{
    /// <summary>
    /// 프로파일 분석 타입
    /// </summary>
    public enum AnalysisType
    {
        Default = 0,
        Seilieco = 1,
        Kick = 2,
        DeltaT,
        Div,
    }

    /// <summary>
    /// 회사타입
    /// </summary>
    public enum CompanyType
    {
        Default = 0,
        Samsung_Module = 1
    }

    /// <summary>
    /// 프로파일러 타입
    /// </summary>
    public enum ProfileType
    {
        TSM_REAL,
        SMP306,
        SUPER_MOLE,
        CIRCUIT,
        KIC1,
        UISYS,
        MALCOM,
        KIC2,
        SMP612,
        SMP308,
        UI301A6V,
        SMP609,
    }
}
