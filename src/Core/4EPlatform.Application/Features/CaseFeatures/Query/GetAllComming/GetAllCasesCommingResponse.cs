using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming
{
    public class GetAllCasesCommingResponse : ResponsePagination
    {
        public List<GetAllCasesCommingDto> AllCases { get; set; } = new List<GetAllCasesCommingDto>();
    }
    public class GetAllCasesCommingDto : GetAllCasesResponse
    {
        // رقم القضية / الطلب
        public string? SummaryOfTheLawsuit { get; set; }         // ملخص موضوع الدعوى





    }

    public class AllCaseCategoryDto
    {
        public Guid CaseCategoryId { get; set; }
        public string? CaseCategoryEn { get; set; }        // نوع المحكمة 
        public string? CaseCategoryAr { get; set; }
    }


}
