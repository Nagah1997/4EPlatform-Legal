namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class CaseNewsPaperDefense : AuditEntity<Guid>
    {
        public Guid DefenseId { get; set; }
        public Guid? CaseNewsPaperId { get; set; }
        public virtual CaseNewsPaper CaseNewsPaper { get; set; }
    }
}
