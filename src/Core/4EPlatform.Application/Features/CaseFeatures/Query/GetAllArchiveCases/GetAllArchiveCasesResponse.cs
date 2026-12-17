using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases
{
    public class GetAllArchiveCasesResponse : ResponsePagination
    {
        public List<GetAllArchiveCasesDto> AllCases { get; set; } = new List<GetAllArchiveCasesDto>();

    }
    public class GetAllArchiveCasesDto : GetAllCasesResponse
    {
        public string? SummaryOfTheLawsuit { get; set; }         // ملخص موضوع الدعوى
        public bool HaveExecutionStage { get; set; }  // هل يوجد مرحلة تنفيذية
    }
}
