using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.CaseCompleteStage.Command.Update
{
    public class UpdateComplationStageRequest
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public Guid? LKPleadingStageId { get; set; }
        public Guid? CourtAreaId { get; set; }
        public Guid LkCourtTypeId { get; set; }

        [PreventInjection(allowNewLines: true)]
        public string? JudgeName { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; }

    }
}