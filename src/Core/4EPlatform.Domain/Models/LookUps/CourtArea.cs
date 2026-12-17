
namespace _4EPlatform.Domain.Models.LookUps
{

    // المحكمة 
    public class CourtArea : AuditEntity<Guid>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; } = false;

        public Guid? LKCourtTypeId { get; set; }
        public virtual CourtType ? lKCourtType { get; set; }

        public virtual ICollection<CaseStage> Cases { get; set; } = new HashSet<CaseStage>();

    }
}
