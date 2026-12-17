
namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByStudy
{
    public class PassingCaseNewsPaperByStudyCommand : IRequest<Result<PassingCaseNewsPaperByStudyResponse>>
    {
        public PassingCaseNewsPaperByStudyCommand(Guid caseId, PassingCaseNewsPaperByStudyRequest request)
        {
            CaseId = caseId;
            Request = request;
        }

        public Guid CaseId { get; set; }
        public PassingCaseNewsPaperByStudyRequest Request { get; set; }
    }
}
