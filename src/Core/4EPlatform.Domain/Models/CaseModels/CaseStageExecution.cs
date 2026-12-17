namespace _4EPlatform.Domain.Models.CaseModels
{
    public class CaseStageExecution : AuditEntity<Guid>
    {
        public bool IsExecution { get; set; }
        public Guid CaseStageId { get; set; }
        public virtual CaseStage CaseStage { get; set; }
    }
}
