using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace _4EPlatform.Domain.Models.SessionModels
{
    public class CaseStageSession : AuditEntity<Guid>
    {
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public DateTime? DateExchangeMemo { get; set; }// تاريخ انتهاء تبادل المذكرات  
        public string? Reason { get; set; } // سبب تأجيل الجلسة
        public SessionStatus sessionStatus { get; set; } // حالة الجلسة 
        public Guid CaseStageId { get; set; }
        public SourceType SourceType { get; set; }
        public string? JudgementName { get; set; }

        public Guid ? OldSessionReportId { get; set; } // For Delay Sessions, reference to the original SessionReport  

        [InverseProperty("NewSessions")] // Points to NewSessions in SessionReport
        [ForeignKey("OldSessionReportId")]
        public virtual SessionReport? OldSessionReport { get; set; } // Navigation property for the original SessionReport

        public virtual CaseStage CaseStage { get; set; }
        public virtual ICollection<CaseNewsPaper> CaseNewsPapers { get; set; } = new HashSet<CaseNewsPaper>();
        public virtual ICollection<CaseStageAttachment> CaseStageAttachments { get; set; } = new HashSet<CaseStageAttachment>();
        public virtual ICollection<SessionReport> SessionReport { get; set; } = new HashSet<SessionReport>();
    }
}
