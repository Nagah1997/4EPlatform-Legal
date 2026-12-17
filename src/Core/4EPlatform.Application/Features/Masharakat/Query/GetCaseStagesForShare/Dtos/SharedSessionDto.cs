namespace _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare.Dtos
{
    public class SharedSessionDto
    {
        public Guid Id { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public List<SharedAttachmentDto> CaseStageAttachments { get; set; } = new();
        public List<SharedNewsPaperDto> CaseNewsPapers { get; set; } = new();
    }
}