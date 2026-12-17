using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos
{
    public class CaseByIdCategoryDto
    {
        public Guid? Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }

        public List<ClassificationsType> ClassificationsType { get; set; }
        // Recursive children
        public List<CaseByIdCategoryDto>? StudyCategories { get; set; } = new List<CaseByIdCategoryDto>();

    }
}
