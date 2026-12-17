

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCasePath
{
    public class GetCasePathQuery : IRequest<Result<GetCasePathResponse>>
    {
        public Guid CaseId { get; set; }

        public GetCasePathQuery(Guid caseId)
        {
            CaseId = caseId;
        }
    }
}
