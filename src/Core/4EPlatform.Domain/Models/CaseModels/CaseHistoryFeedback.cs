namespace _4EPlatform.Domain.Models.CaseModels
{
    /// <summary>
    /// A like, a dislike or a comment a user left on a history row produced by the smart assistant.
    ///
    /// Each row is one thing or the other: IsLiked is set on a like row and Comment on a comment
    /// row. A user has at most one like row per history row, while comments are unlimited.
    /// </summary>
    public class CaseHistoryFeedback : AuditEntity<Guid>
    {
        public virtual History? History { get; set; }
        public Guid HistoryId { get; set; }
        public bool? IsLiked { get; set; }
        public string? Comment { get; set; }
    }
}
