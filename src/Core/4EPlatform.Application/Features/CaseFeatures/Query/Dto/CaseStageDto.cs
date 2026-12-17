using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.Dto
{
    public class CaseStageDto
    {
        public Guid Id { get; set; }
        public PleadingStageDto? LKPleadingStage { get; set; }
        public LkCaseStatusDto? CaseStatus { get; set; }
        public ExectionDocument? ExectionDocument { get; set; }
        public string? JudgmentNumber { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }

    }
}