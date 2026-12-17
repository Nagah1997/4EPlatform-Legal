namespace _4EPlatform.Domain.Models.CaseModels
{
    public class CaseHistoryAttachment : AuditEntity<Guid>
    {
        public virtual History? History { get; set; }
        public Guid HistoryId { get; set; }
        public string? FieldName { get; set; }
        public string? Name { get; set; }
        public string? Path { get; set; }
    }
}
