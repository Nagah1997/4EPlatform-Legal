namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class CaseNewsPaperAttachment : AuditEntity<Guid>
    {
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public AttachmentAction AttachmentAction { get; set; } = AttachmentAction.Main;
        public Guid? LkSecretLevelId { get; set; }
        public Guid? CaseNewsPaperCommentId { get; set; }
        public virtual CaseNewsPaper CaseNewsPaper { get; set; }


    }
}
