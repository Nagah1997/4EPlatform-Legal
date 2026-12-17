namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class CaseNewsPaperField : AuditEntity<Guid>
    {
        public string FieldName { get; set; }

        public string? FieldValue { get; set; }
        public Guid FiledIdentity { get; set; }
        public FieldsType FieldsType { get; set; }

        public Guid CaseNewsPaperDepartmentId { get; set; }
        public virtual CaseNewsPaperDepartment CaseNewsPaperDepartment { get; set; }

        public virtual ICollection<CaseNewsPaperFieldOptin> CaseNewsPaperFieldOptins { get; set; } = new HashSet<CaseNewsPaperFieldOptin>();
    }
}
