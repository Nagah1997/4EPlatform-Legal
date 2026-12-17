namespace _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare.Dtos
{
    public class SharedNewsPaperDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? FileUrl { get; set; }
        public SourceType SourceType { get; set; }
        public CaseNewsPaperType CaseNewsPaperType { get; set; }

    }
}