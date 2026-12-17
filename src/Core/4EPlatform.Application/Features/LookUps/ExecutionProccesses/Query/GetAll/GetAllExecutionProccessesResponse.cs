
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.LookUps.ExecutionProccesses.Query.GetAll
{
    public class GetAllExecutionProccessesResponse : ResponsePagination
    {
        public List<GetAllExecutionProccessesDTO> dto { get; set; }
    
        
    }
}
