using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.EditSessionReport
{
    public class EditSessionReportRequest
    {
        public Guid CaseStageSessionId { get; set; }

        public bool ? IsAttended { get; set; } = true; // حضور الجلسة
       
        public SessionResult  SessionResult { get; set; } // نتيجة الجلسة
      
        
        [PreventInjection(allowNewLines: true)]
        public string? Notes { get; set; } // ملاحظات
        public List<AddSessionReportAttachmentDto>? Attachment { get; set; }

        public EditDelayRequest? delayRequest { get; set; } // طلب تأجيل الجلسة

        public EditDeletionRequest? deletionRequest { get; set; } // طلب شطب الجلسة

        public EditJudgmentRequest? judgmentRequest { get; set; } // طلب الحكم في الجلسة

    }

    public class EditDelayRequest
    {

        public DateTime? SessionDate { get; set; } // تاريخ الجلسة القادمة
        public DateTime? SessionTime { get; set; } // تاريخ الجلسة القادمة
        public DateTime? DateExchangeMemo { get; set; } // تاريخ  تبادل المذكرات
        [PreventInjection(allowNewLines: true)]
        public string? Reason { get; set; } // سبب تأجيل الجلسة

    }

    public class EditDeletionRequest
    {
        public DateTime? ReturnCaseDuration { get; set; } // مدة معاودة السير
        [PreventInjection(allowNewLines: true)]
        public string? Reason { get; set; } // سبب شطب  الجلسة


    }

    public class EditJudgmentRequest
    {
        public SummeryJudgmenType? SummeryJudgmenType { get; set; } // نوع الحكم المختصر
        [PreventInjection(allowNewLines: true)]
        public string? JudgmentComment { get; set; } // منطوق الحكم 


    }
}
