namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class CaseNewsPaperComment : AuditEntity<Guid>
    {
        public string Comment { get; set; }
        public string? name { get; set; }
        public CommentType CommentType { get; set; }
        public CommentPreviosType CommentPreviosType { get; set; }
        public Guid CaseNewsPaperId { get; set; }
        public virtual CaseNewsPaper CaseNewsPaper { get; set; }
        public virtual ICollection<CommentMention> CommentMentions { get; set; } = new HashSet<CommentMention>();
    }
}
