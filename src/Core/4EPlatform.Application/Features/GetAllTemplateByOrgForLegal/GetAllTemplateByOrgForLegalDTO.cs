namespace _4EPlatform.Application.Features.GetAllTemplateByOrgForLegal
{
    public class GetAllTemplateByOrgForLegalDTO
    {
        public Guid TemplatId { get; set; }
        public int RelatedCount { get; set; }

        public List<CaseNewsPaperDepartmentDto> CaseNewsPaperDepartmentDto { get; set; } = new List<CaseNewsPaperDepartmentDto>();
    }


    public class CaseNewsPaperDepartmentDto
    {
        public Guid CaseNewsPaperDepartmentID { get; set; }
        public Guid DepartmentIdentity { get; set; }
        public List<CaseNewsPaperFieldDto> CaseNewsPaperFields { get; set; } = new List<CaseNewsPaperFieldDto>();
        public Guid CaseNewsPaperId { get; set; }

    }
    public class CaseNewsPaperFieldDto
    {
        public Guid CaseNewsPaperFieldID { get; set; }
        public Guid FiledIdentity { get; set; }
        public List<CaseNewsPaperFieldOptinDto> CaseNewsPaperFieldOptinDto { get; set; } = new List<CaseNewsPaperFieldOptinDto>();

    }
    public class CaseNewsPaperFieldOptinDto
    {
        public Guid CaseNewsPaperFieldOptinId { get; set; }
        public Guid CaseNewsPaperFieldOptinIdentity { get; set; }
    }



}

