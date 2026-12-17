using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.Dto
{
    public class AttachmentCaseDto
    {
        public Guid Id { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public CaseAttachmentType CaseAttachmentType { get; set; }
        public bool IsAttachmentMain { get; set; }
        public UrlType UrlType { get; set; }
        public string? CreateOn { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public string? LkSecretLevelNameAr { get; set; }
        public string? LKSecretLevelNameEn { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? LKAttachmentTypeAr { get; set; }
        public string? LKAttachmentTypeEn { get; set; }
    }
}