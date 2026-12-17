using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport
{ 
    public class AddSessionReportRequest
    {
        public Guid CaseStageSessionId { get; set; }

        public bool IsAttended { get; set; } = true; // حضور الجلسة
        public SessionResult SessionResult { get; set; } // نتيجة الجلسة
        [PreventInjection(allowNewLines: true)]
        public string? Notes { get; set; } // ملاحظات
        public List<AddSessionReportAttachmentDto>? Attachment { get; set; }

        public DelayRequest ? delayRequest { get; set; } // طلب تأجيل الجلسة
                                                         
        public DeletionRequest? deletionRequest { get; set; } // طلب شطب الجلسة

        public JudgmentRequest? judgmentRequest { get; set; } // طلب الحكم في الجلسة

    }
    public class DelayRequest
    {

        public DateTime? SessionDate { get; set; } // تاريخ الجلسة القادمة
        public DateTime? SessionTime { get; set; } // تاريخ الجلسة القادمة
        public DateTime? DateExchangeMemo { get; set; } // تاريخ  تبادل المذكرات
        [PreventInjection(allowNewLines: true)]
        public string? Reason { get; set; } // سبب تأجيل الجلسة

    }

    public class DeletionRequest
    {
        public DateTime? ReturnCaseDuration { get; set; } // مدة معاودة السير
        [PreventInjection(allowNewLines: true)]
        public string? Reason { get; set; } // سبب شطب  الجلسة


    }

    public class JudgmentRequest
    {
        public CaseResult? CaseResult { get; set; } // نتيجة القضية
        public JudgmentStatus? JudmentStatus { get; set; } // نتيجة القضية
        public SummeryJudgmenType? SummeryJudgmenType { get; set; } // نوع الحكم المختصر
        [PreventInjection(allowNewLines: true)]
        public string? JudgmentComment { get; set; } // منطوق الحكم 


    }
}
