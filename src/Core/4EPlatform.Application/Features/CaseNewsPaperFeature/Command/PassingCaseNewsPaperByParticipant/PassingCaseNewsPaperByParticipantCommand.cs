

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByParticipant
{
    public class PassingCaseNewsPaperByParticipantCommand : IRequest<Result<PassingCaseNewsPaperByParticipantResponse>>
    {
        public PassingCaseNewsPaperByParticipantCommand(Guid caseId, PassingCaseNewsPaperByParticipantRequest request)
        {
            CaseId = caseId;
            Request = request;
        }

        public Guid CaseId { get; set; }
        public PassingCaseNewsPaperByParticipantRequest Request { get; set; }
    }
}
