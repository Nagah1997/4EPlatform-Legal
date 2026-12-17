
namespace _4EPlatform.Domain.Models.LookUps
{
    //نوع الدعوى
    public class LawsuitType : AuditEntity<Guid>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; } = false;
        public virtual ICollection<Case> Cases { get; set; } = new HashSet<Case>();

    }
}
