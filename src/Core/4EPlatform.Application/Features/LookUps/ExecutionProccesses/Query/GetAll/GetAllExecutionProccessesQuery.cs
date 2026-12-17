

namespace _4EPlatform.Application.Features.LookUps.ExecutionProccesses.Query.GetAll
{
    public class GetAllExecutionProccessesQuery : IRequest<Result<GetAllExecutionProccessesResponse>>
    {
        public GetAllExecutionProccessesRequest requestdto { get; set; }

        public GetAllExecutionProccessesQuery(GetAllExecutionProccessesRequest Requestdto)
        {
            requestdto = Requestdto;
        }
    
    }
}
