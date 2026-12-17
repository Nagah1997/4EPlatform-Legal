
namespace _4EPlatform.Domain.Models.CaseModels
{
    // علاقة القضايا
    public class CaseRelation : AuditEntity<Guid>
    {
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; }
        public string RelatedReferenceId { get; set; } //dto
        public CaseRelationReference CaseRelationReference { get; set; } //dto
    }
}
