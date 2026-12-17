namespace _4EPlatform.Application.Features.pleadingFeatures.Query.Dtos
{
    public class PleadingStageDto
    {
        public Guid Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public Guid? LKCaseStatusId { get; set; }
        public string? LKCaseStatusNameAr { get; set; }
        public string? LKCaseStatusNameEn { get; set; }
    }
}
