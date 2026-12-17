using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByCaseId
{
    public class GetFinalReportsByCaseIdResponse : ResponsePagination
    {
        public List<GetNewsPaperDtoResponse> DtoResponse { get; set; }
    }
}
