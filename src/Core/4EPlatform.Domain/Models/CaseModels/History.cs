
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace _4EPlatform.Domain.Models.CaseModels
{
    public class History : AuditEntity<Guid>
    {
        public Guid? CaseId { get; set; }
        public virtual Case? Case { get; set; }
        public Guid? CaseStageId { get; set; }
        public virtual CaseStage? CaseStage { get; set; }
        public string? TableName { get; set; }
        public HistoryAction? Action { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public Guid? RecordId { get; set; }

        public TeamMemberType? FromMemberType { get; set; }


        [ForeignKey("ToTeamMemberId")]
        public virtual CaseTeamMember? ToTeamMember { get; set; }
        public Guid? ToTeamMemberId { get; set; }
        public string? Note { get; set; }
        public Guid? CaseNewsPaperId { get; set; }
        public virtual CaseNewsPaper CaseNewsPaper { get; set; }


        public bool IsFromAi { get; set; } = false;
        public virtual ICollection<CaseHistoryAttachment> CaseHistoryAttachments { get; set; }
            = new HashSet<CaseHistoryAttachment>();

        /// <summary>Likes, dislikes and comments users left on this row.</summary>
        public virtual ICollection<CaseHistoryFeedback> CaseHistoryFeedbacks { get; set; }
            = new HashSet<CaseHistoryFeedback>();
    }
}
