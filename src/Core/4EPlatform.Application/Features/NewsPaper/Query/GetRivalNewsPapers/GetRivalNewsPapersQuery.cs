namespace _4EPlatform.Application.Features.NewsPaper.Query.GetRivalNewsPapers
{
    public class GetRivalNewsPapersQuery : IRequest<Result<GetRivalNewsPapersResponse>>
    {
        public GetRivalNewsPapersRequest Request { get; set; }

        public GetRivalNewsPapersQuery(GetRivalNewsPapersRequest request)
        {
            Request = request;
        }
    }
}
