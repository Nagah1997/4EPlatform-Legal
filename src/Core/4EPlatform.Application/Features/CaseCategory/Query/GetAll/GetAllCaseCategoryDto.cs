

using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;

namespace _4EPlatform.Application.Features.CaseCategory.Query.GetAll
{
    public class GetAllCaseCategoryDto
    {
        public Guid? Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }

        public List<ClassificationsType> ClassificationsType { get; set; }
        // Recursive children
        public List<GetAllCaseCategoryDto>? StudyCategories { get; set; } = new List<GetAllCaseCategoryDto>();
    }

}

