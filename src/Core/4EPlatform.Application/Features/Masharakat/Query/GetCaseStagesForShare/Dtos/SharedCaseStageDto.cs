namespace _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare.Dtos
{
    public class SharedCaseStageDto
    {
        public Guid Id { get; set; }
        public int? Index { get; set; }
        public CaseStageType CaseStageType { get; set; }
        public bool IsExecution { get; set; }
        public string? PleadingStageNameAr { get; set; }
        public string? PleadingStageNameEn { get; set; }
        public List<SharedAttachmentDto> CaseStageAttachments { get; set; } = new();
        public List<SharedNewsPaperDto> CaseNewsPapers { get; set; } = new();
        public List<SharedSessionDto> CaseStageSessions { get; set; } = new();
    }
}