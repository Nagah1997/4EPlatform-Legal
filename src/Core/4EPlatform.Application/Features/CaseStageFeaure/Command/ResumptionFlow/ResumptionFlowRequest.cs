namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.ResumptionFlow
{
    public class ResumptionFlowRequest
    {
        public string? CaseNumber { get; set; }
        public Guid? CaseId { get; set; }
        public Guid? CaseStageId { get; set; }
        public bool IsClaimed { get; set; }
        public bool IsExecution { get; set; }
        public SessionDto? Session { get; set; }
    }

    public class SessionDto
    {
        public Guid? CourtAreaId { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public DateTime? DateExchangeMemo { get; set; }// تاريخ انتهاء تبادل المذكرات  
        [PreventInjection(allowNewLines: true)]
        public string? JudgeName { get; set; }
    }
}
