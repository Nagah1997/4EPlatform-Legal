using _4EPlatform.Domain.Models.CaseModels;

namespace _4EPlatform.Application.Features.CaseStage.Query.GetCompleteStage
{
    public class GetCompleteStageResponse
    {
        public Guid CaseStageId { get; set; }

        public string? JudgeName { get; set; }

        public CaseStageStatus CaseStageStatus { get; set; }

        public Guid? PleadingStageId { get; set; }
        public string? PleadingStageNameAr { get; set; }
        public string? PleadingStageNameEn { get; set; }

        public Guid? CaseStatusId { get; set; }
        public string? CaseStatusNameAr { get; set; }
        public string? CaseStatusNameEn { get; set; }
    }
}