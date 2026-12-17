
namespace _4EPlatform.Application.Features.TransactionCaseFeater.Query.GetCaseCompletedData
{
    public class GetCaseCompletedDataQuery : IRequest<Result<GetCaseCompletedDataResponse>>
    {
        public Guid CaseId { get; set; }

        public GetCaseCompletedDataQuery(Guid caseId)
        {
            CaseId = caseId;
        }
    }
}
