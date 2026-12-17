
namespace _4EPlatform.Domain.Models.LookUps
{
    // نوع المحكمة
    public class CourtType : AuditEntity<Guid>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; } = false;
        public virtual CaseDirection LKCaseDirection { get; set; } 
        public Guid? LKCaseDirectionId { get; set; } //جهة التقاضي 
        public virtual ICollection<Case> Cases { get; set; } = new HashSet<Case>();
        public virtual ICollection<CourtArea> CourtAreas { get; set; } = new HashSet<CourtArea>();

    }
}
