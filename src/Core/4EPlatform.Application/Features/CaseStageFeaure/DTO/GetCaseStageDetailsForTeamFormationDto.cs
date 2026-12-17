using _4EPlatform.Application.Features.CaseFeatures.Query.Dto;

namespace _4EPlatform.Application.Features.CaseStageFeaure.DTO
{
    public class GetCaseStageDetailsForTeamFormationDto
    {
        public Guid Id { get; set; }
        public string? TracsactionNumber { get; set; }
        public CaseStatus CaseStatus { get; set; }
        public PleadingStageDto? LKPleadingStage { get; set; }
        public LkCaseStatusDto? LKCaseStatus { get; set; }
        public ExectionDocument? ExectionDocument { get; set; }
        public string? JudgmentNumber { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public bool IsClaimed { get; set; }
        public string? NewspaperName { get; set; }
        public string? NewspaperPath { get; set; }
    }
}
