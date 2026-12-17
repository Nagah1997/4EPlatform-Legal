

namespace _4EPlatform.Domain.Models.LookUps
{
    // جهة القضية
    public class CaseDirection : AuditEntity<Guid>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; } = false;
        public virtual ICollection<CourtType> LKCourtTypes { get; set; } = new HashSet<CourtType>();


    }
}
