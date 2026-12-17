namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper
{
    public class CaseNewsPaperDepartmentRequsetDto
    {
        public string DepartmentName { get; set; }

        public Guid DepartmentIdentity { get; set; }

        public List<CaseNewsPaperFieldRequsetDto> CaseNewsPaperFields { get; set; } = new List<CaseNewsPaperFieldRequsetDto>();
    }
}
