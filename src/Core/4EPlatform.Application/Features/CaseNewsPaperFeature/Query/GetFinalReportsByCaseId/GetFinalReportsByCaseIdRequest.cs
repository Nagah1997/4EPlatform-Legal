using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByCaseId
{
    public class GetFinalReportsByCaseIdRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public Guid CaseId { get; set; }
    }
}
