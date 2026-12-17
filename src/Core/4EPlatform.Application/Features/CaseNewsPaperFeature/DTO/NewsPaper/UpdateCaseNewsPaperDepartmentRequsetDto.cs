using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper
{
    public class UpdateCaseNewsPaperDepartmentRequestDto
    {

        public Guid?  Id { get; set; }
        public string DepartmentName { get; set; }

        public Guid DepartmentIdentity { get; set; }

        public bool IsDeleted { get; set; }
        public List<UpdateCaseNewsPaperFieldRequestDto>? CaseNewsPaperFields { get; set; } = new List<UpdateCaseNewsPaperFieldRequestDto>();
    }
}
