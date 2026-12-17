namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class CaseNewsPaperDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public Guid? TemplateId { get; set; }
        public Guid? ExecutionProccessId { get; set; }
        public string? Description { get; set; }
        public bool IsFinished { get; set; }
        public DateTime CreatedOn { get; set; }
        public CaseNewsPaperType CaseNewsPaperType { get; set; }
        public CaseStatus CaseStatus { get; set; }
        public Guid? CurrentTeamMember { get; set; }
        public SourceType SourceType { get; set; }
        public string? FilePath { get; set; }
        public string? Note { get; set; }
        public List<CaseNewsPaperDto>? MainNewsPaperReplies { get; set; } = new List<CaseNewsPaperDto>();

        public List<CaseNewsPaperDto>? ReplyNewsPaperReplies { get; set; } = new List<CaseNewsPaperDto>();
        public List<CaseNewsPaperAttachmentGroupDto> CaseNewsPaperAttachments { get; set; } = new List<CaseNewsPaperAttachmentGroupDto>();
        public ExecutionProccessDto? ExecutionProccess { get; set; }

        public TeamMemberType? OwnerTeamMemberType { get; set; }

        public bool? IsApproved { get; set; }

        public string? TemplateContetn { get; set; }

        public List<CaseNewsPaperDepartmentDTO> CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentDTO>();

    }

    public class CaseNewsPaperDepartmentDTO
    {
        public Guid CaseNewsPaperDepartmentID { get; set; }
        public Guid DepartmentIdentity { get; set; }
        public List<CaseNewsPaperFieldDTO> CaseNewsPaperFieldDTO { get; set; } = new List<CaseNewsPaperFieldDTO>();

    }
    public class CaseNewsPaperFieldDTO
    {
        public Guid CaseNewsPaperFieldID { get; set; }
        public Guid FiledIdentity { get; set; }
        public List<CaseNewsPaperFieldOptinDto>? CaseNewsPaperFieldOptinDtos { get; set; }
    }
    public class CaseNewsPaperFieldOptinDto
    {
        public Guid CaseNewsPaperFieldOptinID { get; set; }
        public Guid CaseNewsPaperFieldOptinIdentity { get; set; }
    }


}
