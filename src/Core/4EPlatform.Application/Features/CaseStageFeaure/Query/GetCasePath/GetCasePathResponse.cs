
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCasePath
{
    public class GetCasePathResponse 
    {
        public List<CasePathDto> CasePath { get; set; } = new List<CasePathDto>();
    }
}
