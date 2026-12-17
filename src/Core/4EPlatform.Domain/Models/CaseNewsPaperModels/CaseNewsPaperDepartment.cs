namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class CaseNewsPaperDepartment : AuditEntity<Guid>
    {
        public string Name { get; set; }

        public Guid DepartmentIdentity { get; set; }
        public virtual ICollection<CaseNewsPaperField> CaseNewsPaperFields { get; set; } = new HashSet<CaseNewsPaperField>();
        public Guid CaseNewsPaperId { get; set; }
        public virtual CaseNewsPaper CaseNewsPaper { get; set; }

    }
}
