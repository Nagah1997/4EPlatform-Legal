using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllInProgressCases
{
    public class GetAllInProgressCasesResponse : ResponsePagination
    {
        public List<GetAllInProgressCasesDto> AllCases { get; set; } = new List<GetAllInProgressCasesDto>();

    }
    public class GetAllInProgressCasesDto : GetAllCasesResponse
    {
        public string? SummaryOfTheLawsuit { get; set; }         // ملخص موضوع الدعوى

    }
}
