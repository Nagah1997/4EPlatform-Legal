

using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseCategory.Query.GetAll
{
    public class GetAllCaseCategoryResponse : ResponsePagination
    {
        public List<GetAllCaseCategoryDto> CaseCategoryDtos { get; set; } = new List<GetAllCaseCategoryDto>();
    }
}
