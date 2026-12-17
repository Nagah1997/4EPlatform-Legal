namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperDefence
{
    public class GetNewsPaperDefenceQuery : IRequest<Result<GetNewsPaperDefenceResponse>>
    {
        public GetNewsPaperDefenceRequest Request { get; set; }

        public GetNewsPaperDefenceQuery(GetNewsPaperDefenceRequest request)
        {
            Request = request;
        }
    }
}
