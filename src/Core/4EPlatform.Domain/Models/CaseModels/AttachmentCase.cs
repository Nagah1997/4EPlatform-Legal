
namespace _4EPlatform.Domain.Models.CaseModels
{
    public class AttachmentCase : AuditEntity<Guid>
    {
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public CaseAttachmentType CaseAttachmentType { get; set; }
        public bool IsAttachmentMain { get; set; } = false;
        public UrlType UrlType { get; set; }
        public Guid? CaseId { get; set; }
        public virtual Case? Case { get; set; }
        public virtual TransactionAttachmentNote? TransactionAttachmentNote { get; set; }
        public Guid? TransactionAttachmentNoteId { get; set; }
    }
}
