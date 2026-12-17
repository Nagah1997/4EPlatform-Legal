using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetCaseHistoryByCaseId
{
    public class GetCaseHistoryByCaseIdRequest 
    {
        public Guid CaseId { get; set; }
        public Guid? CaseStageId { get; set; }
        public List<LegalTablesFilter>? LegalTablesFilter { get; set; }
        [PreventInjection]
        public string? UserName { get; set; }
        public DateTime? FromDate { get; set; } 
        public DateTime? EndDate { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public bool ? isFromAI { get; set; }

        public List<HistoryAction>? HistoryAction { get; set; } 

    }
}
