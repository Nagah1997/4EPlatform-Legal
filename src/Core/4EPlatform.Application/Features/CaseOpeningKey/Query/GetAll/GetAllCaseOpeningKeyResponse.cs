

using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseOpeningKey.Query.GetAll
{
    public class GetAllCaseOpeningKeyResponse : ResponsePagination
    {
        public List<GetAllCaseOpeningKeyDto> CaseOpeningKeyDtos { get; set; } = new List<GetAllCaseOpeningKeyDto>();
    }
}
