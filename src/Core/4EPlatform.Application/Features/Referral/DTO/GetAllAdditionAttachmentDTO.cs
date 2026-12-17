namespace _4EPlatform.Application.Features.Referral.DTO
{
    public class GetAllAdditionAttachmentDTO
    {
        public Guid AttachmentId { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public string? Description { get; set; }
        public string Note { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string lkAttachmentTypeEn { get; set; }
        public string lkAttachmentTypeAr { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public string lkSecretLevelNameEn { get; set; }
        public string lkSecretLevelNameAR { get; set; }
        public CaseAttachmentType CaseAttachmentType { get; set; }
        public string? SecretLevelName { get; set; }
        public bool IsAttachmentMain { get; set; } = false;
        public UrlType UrlType { get; set; }
    }
}
