namespace KccSecsGem.Models
{
    /// <summary>
    /// Panel 처리 과정에서 관측할 수 있는 식별 정보를 서로 독립된 값으로 보존한다.
    /// Panel ID, Barcode, JOBID, RJOBID 및 Recipe ID 사이의 파생·대체 규칙이 아직 없으므로 빈 값을 다른 필드로 채우거나 문자열을 조합하지 않는다.
    /// </summary>
    public sealed class KccPanelContext
    {
        /// <summary>
        /// 설비에서 관측한 각 식별자와 선택적인 Lane 번호를 그대로 보존하는 Context를 만든다.
        /// </summary>
        /// <param name="panelId">설비 내부에서 사용하는 Panel 식별자이다.</param>
        /// <param name="barcode">Barcode Reader에서 받은 원본 식별 문자열이다.</param>
        /// <param name="jobId">Host 또는 설비에서 명시적으로 받은 JOBID이다.</param>
        /// <param name="rjobId">Host 또는 설비에서 명시적으로 받은 RJOBID이다.</param>
        /// <param name="recipeId">해당 시점에 명시적으로 확인한 Recipe 식별자이다.</param>
        /// <param name="laneNumber">설비에서 Lane을 구분할 수 있을 때의 번호이며, 구조가 확정되지 않았으면 null이다.</param>
        public KccPanelContext(
            string panelId,
            string barcode,
            string jobId,
            string rjobId,
            string recipeId,
            int? laneNumber)
        {
            PanelId = panelId ?? string.Empty;
            Barcode = barcode ?? string.Empty;
            JobId = jobId ?? string.Empty;
            RjobId = rjobId ?? string.Empty;
            RecipeId = recipeId ?? string.Empty;
            LaneNumber = laneNumber;
        }

        /// <summary>설비 내부에서 명시적으로 관측한 Panel 식별자를 가져온다.</summary>
        public string PanelId { get; private set; }

        /// <summary>Barcode Reader에서 명시적으로 관측한 원본 값을 가져온다.</summary>
        public string Barcode { get; private set; }

        /// <summary>다른 식별자에서 유도하지 않은 JOBID를 가져온다.</summary>
        public string JobId { get; private set; }

        /// <summary>다른 식별자에서 유도하지 않은 RJOBID를 가져온다.</summary>
        public string RjobId { get; private set; }

        /// <summary>해당 시점에 명시적으로 확인한 Recipe 식별자를 가져온다.</summary>
        public string RecipeId { get; private set; }

        /// <summary>확인된 Lane 번호를 가져오며, Lane 구조가 없거나 미확정이면 null이다.</summary>
        public int? LaneNumber { get; private set; }
    }
}
