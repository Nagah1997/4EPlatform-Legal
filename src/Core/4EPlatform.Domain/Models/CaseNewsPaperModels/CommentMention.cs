namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class CommentMention : AuditEntity<Guid>
    {

        public Guid CaseTeamMemberId { get; set; }
        public Guid CaseNewsPaperCommentId { get; set; }
        public virtual CaseNewsPaperComment CaseNewsPaperComment { get; set; }
        public virtual CaseTeamMember CaseTeamMember { get; set; }

    }
}
