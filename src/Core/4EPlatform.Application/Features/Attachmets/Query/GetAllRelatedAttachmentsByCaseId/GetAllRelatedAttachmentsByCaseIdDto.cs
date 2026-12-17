namespace _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByCaseId
{
    public class GetAllRelatedAttachmentsByCaseIdDto
    {
        public Guid Id { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public Guid? AttachmentTypeId { get; set; }
        public string? AttachmentTypeNameAr { get; set; }
        public string? AttachmentTypeNameEn { get; set; }
        public CaseAttachmentType? CaseAttachmentType { get; set; }
        public bool IsAttachmentMain { get; set; } = false;
        public UrlType? UrlType { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? UserFullName { get; set; }
        public string? UserImage { get; set; }
        public SourceType? SourceType { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public GetAllRelatedAttachmentsByCaseIdLKSecertLevelDto? LKSecertLevel { get; set; }
    }
    public class CaseStageDto
    {
        public Guid CaseStageId { get; set; }
        public string? CaseNumber { get; set; }
        public Guid? LKPleadingStageId { get; set; }
        public string? LKPleadingStageNameAr { get; set; }
        public string? LKPleadingStageNameEn { get; set; }
        public Guid? LkCaseStatusId { get; set; }
        public string? LkCaseStatusNameAr { get; set; }
        public string? LkCaseStatusNameEn { get; set; }

        public int AttachmentsCount { get; set; }
        public List<GetAllRelatedAttachmentsByCaseIdDto> StageAttachments { get; set; } = new();
        public List<CaseSessionDto> Sessions { get; set; } = new();

        public List<CaseNewsPaperFileDto> CaseNewsPaperFile { get; set; } = new();
    }
    public class CaseSessionDto
    {
        public Guid SessionId { get; set; }
        public List<GetAllRelatedAttachmentsByCaseIdDto> SessionAttachments { get; set; } = new();
        public List<GetAllRelatedAttachmentsByCaseIdDto> SessionReportAttachment { get; set; } = new();



    }


    public class CaseNewsPaperFileDto
    {
        public string FileUrl { get; set; }
        public CaseNewsPaperType CaseNewsPaperType { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? UserFullName { get; set; }
        public string? UserImage { get; set; }
        public SourceType SourceType { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public GetAllRelatedAttachmentsByCaseIdLKSecertLevelDto? LKSecertLevel { get; set; }
    }
}
