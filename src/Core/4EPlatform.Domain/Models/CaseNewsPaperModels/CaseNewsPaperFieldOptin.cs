namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class CaseNewsPaperFieldOptin : AuditEntity<Guid>
    {
        public string OptionName { get; set; }
        public bool OptionValue { get; set; }

        public Guid CaseNewsPaperFieldId { get; set; }

        public virtual CaseNewsPaperField CaseNewsPaperField { get; set; }

    }
}
