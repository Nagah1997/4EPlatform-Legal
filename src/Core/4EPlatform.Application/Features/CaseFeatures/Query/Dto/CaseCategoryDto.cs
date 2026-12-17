using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.Dto
{
    public class CaseCategoryDto
    {
        public Guid CategoryId { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public List<ClassificationsType> ClassificationsType { get; set; } = new List<ClassificationsType>();
        public List<CaseCategoryDto> StudyCategories { get; set; } = new List<CaseCategoryDto>();
    }
}