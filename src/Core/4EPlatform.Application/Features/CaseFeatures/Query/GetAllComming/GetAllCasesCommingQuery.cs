namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming
{
    public class GetAllCasesCommingQuery : IRequest<Result<GetAllCasesCommingResponse>>
    {
        public GetAllCasesCommingRequest Request { get; set; }
    }
}
