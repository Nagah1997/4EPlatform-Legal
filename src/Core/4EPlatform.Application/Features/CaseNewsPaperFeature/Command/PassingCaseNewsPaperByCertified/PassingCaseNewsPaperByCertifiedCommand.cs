
namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByCertified
{
    public class PassingCaseNewsPaperByCertifiedCommand : IRequest<Result<PassingCaseNewsPaperByCertifiedResponse>>
    {
        public PassingCaseNewsPaperByCertifiedCommand(Guid caseId, PassingCaseNewsPaperByCertifiedRequest request)
        {
            CaseId = caseId;
            Request = request;
        }

        public Guid CaseId { get; set; }
        public PassingCaseNewsPaperByCertifiedRequest Request { get; set; }
    }
}
