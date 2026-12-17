using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById.Dtos
{ 
    public class GetSessionReportByIdDto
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
        public List<GetSessionReportByIdAttachmentDto>? Attachment { get; set; }


        public DateTime? DeleySessionDate { get; set; }
        public TimeSpan? DeleySessionTime { get; set; }
        public DateTime? DateExchangeMemo { get; set; }// تاريخ انتهاء تبادل المذكرات  
        public string? Reason { get; set; } // سبب تأجيل الجلسة
    }
}
