namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper
{
    public class GetNewsPaperDtoResponse
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; } // مذكرة رد اسمها 
        public SourceType SourceType { get; set; } // مصدر المذكرة
        public CaseNewsPaperType CaseNewsPaperType { get; set; } //اجراء علي 

        public DateTime CreatedOn { get; set; }   // وقت و تاريخ انشاء المذكرة

        public string? CreatedByFullName { get; set; }
        public TeamMemberType? CreatedByRole { get; set; }
        public string? ImgUrl { get; set; }
        public Guid? TemplateId { get; set; }  // id ال template اللي عملت منه المذكرة

        public CaseStatus CaseStatus { get; set; }  // الحالة 

        public string? NewsPaperTemplateContent { get; set; }   // الكلام في المذكرة
        public string? Description { get; set; } // الكلام في المذكرة
        public Guid? CaseId { get; set; }
        public List<CaseNewsPaperAttachmentDto> CaseNewsPaperAttachmentsDto { get; set; }

        public DateTime? DepositDate { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public List<string>? PaperReplies { get; set; }
        public List<CaseNewsPaperDepartmentDto> CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentDto>();


    }

    public class CaseNewsPaperDepartmentDto
    {
        public Guid CaseNewsPaperDepartmentID { get; set; }
        public string Name { get; set; }

        public Guid DepartmentIdentity { get; set; }
        public List<CaseNewsPaperFieldDto> CaseNewsPaperFields { get; set; } = new List<CaseNewsPaperFieldDto>();
        public Guid CaseNewsPaperId { get; set; }

    }
    public class CaseNewsPaperFieldDto
    {
        public Guid CaseNewsPaperFieldID { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
        public Guid FiledIdentity { get; set; }
        public FieldsType FieldsType { get; set; }
        public List<CaseNewsPaperFieldOptinDto> CaseNewsPaperFieldOptinDto { get; set; } = new List<CaseNewsPaperFieldOptinDto>();

    }
    public class CaseNewsPaperFieldOptinDto
    {
        public Guid CaseNewsPaperFieldOptinId { get; set; }
        public string OptionName { get; set; }
        public bool OptionValue { get; set; }

    }


}