
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Domain.Models.CaseModels
{
    // أعضاء فريق القضية
    public class CaseTeamMember : AuditEntity<Guid>
    {
        public int Index { get; set; }
        public Guid? UserId { get; set; }
        public string? ExternalUserName { get; set; }
        public int MemberWeight { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public StageTeamMemberType StageTeamMemberType { get; set; } // المشاركة فريق العمل في الترافع او التنفيذ
        public CaseMemberProgress CaseMemberProgress { get; set; }
        public bool IsRepresntor { get; set; } = false; // البديل
        public virtual Case Case { get; set; }
        public Guid CaseId { get; set; }
        public bool IsActive { get; set; }
        public TeamMemberChangeType teamMemberChangeType { get; set; } = TeamMemberChangeType.Main;
        public virtual ICollection<CasePermission> CasePermissions { get; set; } = new HashSet<CasePermission>();
        public virtual ICollection<TeamCaseStage> TeamCaseStages { get; set; } = new HashSet<TeamCaseStage>();
        public virtual ICollection<History> Histories { get; set; } = new HashSet<History>();
        public virtual ICollection<CommentMention> CommentMentions { get; set; } = new HashSet<CommentMention>();
        public virtual ICollection<CaseNewsPaper> CaseNewsPapers { get; set; } = new HashSet<CaseNewsPaper>();

    }

  
}
