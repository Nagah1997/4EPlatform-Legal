

namespace _4EPlatform.Domain.Models.CaseModels
{
    // طلبات الدعوى
    public class LawsuitRequest : AuditEntity<Guid>
    {
        public string? Description { get; set; }
        public virtual Case Case { get; set; }
        public Guid CaseId { get; set; }
    }
}
