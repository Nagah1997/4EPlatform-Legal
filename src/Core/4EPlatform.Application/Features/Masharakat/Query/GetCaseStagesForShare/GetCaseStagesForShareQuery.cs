namespace _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare
{
    public class GetCaseStagesForShareQuery : IRequest<Result<GetCaseStagesForShareResponse>>
    {
        public GetCaseStagesForShareQuery(GetCaseStagesForShareRequest request)
        {
            Request = request;
        }

        public GetCaseStagesForShareRequest Request { get; }
    }
}