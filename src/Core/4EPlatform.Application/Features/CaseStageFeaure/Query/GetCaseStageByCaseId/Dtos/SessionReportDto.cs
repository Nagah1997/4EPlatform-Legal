using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class SessionReportDto
    {
        public Guid Id { get; set; }
        public bool IsAttended { get; set; } = true; // حضور الجلسة
        public SessionResult SessionResult { get; set; } // نتيجة الجلسة
        public CaseResult? CaseResult { get; set; } // نتيجة القضية
        public JudgmentStatus? JudmentStatus { get; set; } // نتيجة القضية
        public SummeryJudgmenType? SummeryJudgmenType { get; set; } // نوع الحكم المختصر
        public string? JudgmentComment { get; set; } // منطوق الحكم 
        public string? Reason { get; set; } 
        public string? Notes { get; set; } // ملاحظات
        public DateTime? ReturnCaseDuration { get; set; } // مدة معاودة السير
        public Guid CaseStageSessionId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public List<CaseStageSessionReportAttachmentGroupDto> Attachments { get; set; } = new List<CaseStageSessionReportAttachmentGroupDto>();

    }
}
