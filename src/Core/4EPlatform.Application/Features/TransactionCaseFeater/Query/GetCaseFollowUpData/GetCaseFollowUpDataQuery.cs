
namespace _4EPlatform.Application.Features.TransactionCaseFeater.Query.GetCaseFollowUpData
{
    public class GetCaseFollowUpDataQuery : IRequest<Result<GetCaseFollowUpDataResponse>>
    {
        public Guid CaseId { get; set; }

        public GetCaseFollowUpDataQuery(Guid caseId)
        {
            CaseId = caseId;
        }
    }
}
