namespace _4EPlatform.Domain.Models.CaseModels
{
    // ربط مراحل القضية بأعضاء فريق القضية
    public class TeamCaseStage : AuditEntity<Guid>
    {
        public Guid? CaseStageId { get; set; }
        public virtual CaseStage? CaseStage { get; set; }
        public Guid? CaseTeamMemberId { get; set; }
        public virtual CaseTeamMember? CaseTeamMember { get; set; }
    }

}
