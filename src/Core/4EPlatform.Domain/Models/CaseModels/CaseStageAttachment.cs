using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Domain.Models.CaseModels
{
    public class CaseStageAttachment : AuditEntity<Guid>
    {
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public bool IsJudgementFile { get; set; } = false; // هل هو ملف حكم أم لا
        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public SourceType SourceType { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public Guid? CaseStageSessionId { get; set; }
        public Guid? CaseStageId { get; set; }
        public virtual CaseStage CaseStage { get; set; }
        public virtual CaseStageSession CaseStageSession { get; set; }
    }
}
