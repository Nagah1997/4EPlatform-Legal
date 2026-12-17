using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByCaseId
{
    public class GetFinalReportsByCaseIdQuery : IRequest<Result<GetFinalReportsByCaseIdResponse>>
    {
        public GetFinalReportsByCaseIdRequest GetFinalReportsByCaseIdRequest { get; set; }

        public GetFinalReportsByCaseIdQuery(GetFinalReportsByCaseIdRequest getFinalReportsByCaseIdRequest)
        {
            GetFinalReportsByCaseIdRequest = getFinalReportsByCaseIdRequest;
        }
    }
}
