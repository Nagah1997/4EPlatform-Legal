namespace _4EPlatform.Domain.Models.CaseModels
{
    public class CasePermission : AuditEntity<Guid>
    {
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; }
        public virtual CaseTeamMember CaseTeamMember { get; set; }
        public Guid CaseTeamMemberId { get; set; }
        public Guid ActionPermissionId { get; set; }

    }
}
