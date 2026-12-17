
namespace _4EPlatform.Domain.Models.CaseModels
{
    // الاطراف في القضية
    public class CasePerson : AuditEntity<Guid>
    {
        public CasePersonType CasePersonType { get; set; }
        public virtual Case Case { get; set; } 
        public Guid CaseId { get; set; }
        public virtual Litigant Litigant { get; set; }
        public Guid LitigantId { get; set; }

    }
}
