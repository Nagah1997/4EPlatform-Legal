

namespace _4EPlatform.Application.Features.CaseCategory.Query.GetAll
{
    public class GetAllCaseCategoryRequest
    {
        public Guid Id { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
    }
}
