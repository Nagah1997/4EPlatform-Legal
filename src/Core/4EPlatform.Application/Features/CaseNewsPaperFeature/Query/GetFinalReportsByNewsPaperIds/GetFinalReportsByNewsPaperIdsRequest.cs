
namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByNewsPaperIds
{
    public class GetFinalReportsByNewsPaperIdsRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public Guid CaseId { get; set; }
        public List<Guid> NewsPaperIds { get; set; } = new();
    }
}
