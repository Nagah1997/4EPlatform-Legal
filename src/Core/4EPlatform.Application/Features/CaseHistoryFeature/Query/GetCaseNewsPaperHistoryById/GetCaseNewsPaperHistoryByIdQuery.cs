namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetById
{
    public class GetCaseNewsPaperHistoryByIdQuery : IRequest<Result<GetCaseNewsPaperHistoryByIdResponse>>
    {
        public GetCaseNewsPaperByIdRequest Request { get; set; }
        public GetCaseNewsPaperHistoryByIdQuery(GetCaseNewsPaperByIdRequest request)
        {
            Request = request;
        }
    
    }
}
