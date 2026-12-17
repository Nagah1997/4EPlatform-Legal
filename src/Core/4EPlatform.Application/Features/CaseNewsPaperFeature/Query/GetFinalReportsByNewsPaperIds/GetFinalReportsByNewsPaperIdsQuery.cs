using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByCaseId;
namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByNewsPaperIds
{
    public class GetFinalReportsByNewsPaperIdsQuery : IRequest<Result<GetFinalReportsByCaseIdResponse>>
    {
        public GetFinalReportsByNewsPaperIdsRequest GetFinalReportsByNewsPaperIdsRequest { get; set; }

        public GetFinalReportsByNewsPaperIdsQuery(GetFinalReportsByNewsPaperIdsRequest getFinalReportsByNewsPaperIdsRequest)
        {
            GetFinalReportsByNewsPaperIdsRequest = getFinalReportsByNewsPaperIdsRequest;
        }
    }
}
