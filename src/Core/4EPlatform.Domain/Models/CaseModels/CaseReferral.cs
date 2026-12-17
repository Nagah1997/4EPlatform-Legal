

using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Domain.Models.CaseModels
{
    // إحالة القضية
    public class CaseReferral : AuditEntity<Guid>
    {
        public Guid? UserId { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public string Note { get; set; }
        public virtual Case Case { get; set; }
        public Guid CaseId { get; set; }
        public MemberAction? MemberAction { get; set; }

        public Guid? CaseNewsPaperID { get; set; }
        public virtual CaseNewsPaper? CaseNewsPaper { get; set; }

        public TeamMemberType? FreomTeammemberType { get; set; }

    }
}
