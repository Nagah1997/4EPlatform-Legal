

namespace _4EPlatform.Domain.Models.CaseModels
{
    // المدعي أو المدعى عليه
    public class Litigant : AuditEntity<Guid>
    {
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public Guid? LKIdentityTypeId { get; set; }
        public string? IdentityNumber { get; set; }
        public string? Template { get; set; }
        public bool IsBureau { get; set; } //هل هو الديوان أم لا
        public virtual ICollection<CasePerson> CasePersons { get; set; } = new HashSet<CasePerson>();


    }
}
