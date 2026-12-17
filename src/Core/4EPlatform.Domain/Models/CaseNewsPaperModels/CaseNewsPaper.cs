using _4EPlatform.Domain.Models.SessionModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class CaseNewsPaper : AuditEntity<Guid> // الصحف القضائية و المذكرات
    {
        public string? Name { get; set; }
        public Guid? TemplateId { get; set; }
        public Guid? ExecutionProccessId { get; set; }
        public string? Description { get; set; }
        public bool IsFinished { get; set; } = false;
        public string? FilePath { get; set; }
        public string? Note { get; set; }
        //public string? NewsPaperTemplateContent { get; set; }
        public CaseNewsPaperType CaseNewsPaperType { get; set; }
        public CaseStatus CaseStatus { get; set; }
        public SourceType SourceType { get; set; }
        public Guid? CaseStageId { get; set; }
        public Guid? CaseId { get; set; }
        public Guid? CaseTeamMemberId { get; set; }
        public Guid? CaseStageSessionId { get; set; }
        public virtual Case? Case { get; set; }

        public string? FieldContained { get; set; } // الحقول الموجودة في الصحيفة

        public virtual CaseTeamMember? CaseTeamMember { get; set; }
        public virtual CaseStage? CaseStage { get; set; }
        public virtual CaseStageSession? CaseStageSession { get; set; }
        public virtual ExecutionProccess? ExecutionProccess { get; set; }
        public virtual ICollection<CaseNewsPaperComment> CaseNewsPaperComments { get; set; } = new HashSet<CaseNewsPaperComment>();
        public virtual ICollection<History> Histories { get; set; } = new HashSet<History>();
        public virtual ICollection<CaseNewsPaperDefense> CaseNewsPaperDefenses { get; set; } = new HashSet<CaseNewsPaperDefense>();
        public virtual ICollection<CaseNewsPaperAttachment> CaseNewsPaperAttachments { get; set; } = new HashSet<CaseNewsPaperAttachment>();

        [InverseProperty(nameof(NewsPaperReply.MainCaseNewsPaper))]
        public virtual ICollection<NewsPaperReply> MainNewsPaperReplies { get; set; } = new HashSet<NewsPaperReply>();

        [InverseProperty(nameof(NewsPaperReply.ReplyCaseNewsPaper))]
        public virtual ICollection<NewsPaperReply> ReplyNewsPaperReplies { get; set; } = new HashSet<NewsPaperReply>();

        public virtual ICollection<CaseReferral> CaseReferrals { get; set; } = new HashSet<CaseReferral>();
        public virtual ICollection<CaseNewsPaperDepartment> CaseNewsPaperDepartments { get; set; } = new HashSet<CaseNewsPaperDepartment>();
        public DateTime? DepositDate { get; set; }
        public DateTime? ApprovalDate { get; set; } // SourceType==SourceType.BOG And  all CaseNewsPaperType but not CaseNewsPaperType.FinalReport and CaseNewsPaperType.ExecutionCourtRelpy
                                                    // and IsFinished ==true

        public bool? IsApproved { get; set; }  // يستخدم للقبول او الرفض من المحكمه للصحيفه بس    
    }
}
