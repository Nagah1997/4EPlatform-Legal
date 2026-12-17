using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models.SessionModels
{
    public class SessionReport : AuditEntity<Guid>
    {
        public bool IsAttended { get; set; } = true; // حضور الجلسة
        public SessionResult SessionResult { get; set; } // نتيجة الجلسة
        public CaseResult? CaseResult { get; set; } // نتيجة القضية
        public JudgmentStatus? JudmentStatus { get; set; } // نتيجة القضية
        public SummeryJudgmenType? SummeryJudgmenType { get; set; } // نوع الحكم المختصر
        public string? JudgmentComment { get; set; } // منطوق الحكم 
        public string? Notes { get; set; } // ملاحظات
        public DateTime? ReturnCaseDuration { get; set; } // مدة معاودة السير
        public Guid CaseStageSessionId { get; set; }

        public virtual CaseStageSession CaseStageSession { get; set; }
        public string? Reason { get; set; }

        [InverseProperty("OldSessionReport")] // Points to OldSessionReport in CaseStageSession
        public virtual  CaseStageSession ? NewSessions { get; set; }  // Navigation property for the New Session

        public virtual ICollection<SessionReportAttachment> SessionReportAttachments { get; set; } = new HashSet<SessionReportAttachment>();    

    }
}
