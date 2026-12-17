namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByNewsPaperIds
{
    public class GetCaseStageByNewsPaperIdsQuery : IRequest<Result<GetCaseStageByNewsPaperIdsResponse>>
    {
        public GetCaseStageByNewsPaperIdsRequest Request { get; set; }

        public GetCaseStageByNewsPaperIdsQuery(GetCaseStageByNewsPaperIdsRequest request)
        {
            Request = request;
        }
    }
}
