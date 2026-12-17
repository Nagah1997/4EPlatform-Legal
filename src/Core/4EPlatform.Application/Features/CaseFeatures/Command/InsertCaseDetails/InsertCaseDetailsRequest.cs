

namespace _4EPlatform.Application.Features.CaseFeatures.Command.InsertCaseDetails
{
    public class InsertCaseDetailsRequest
    {
        [PreventInjection(allowNewLines: true)]
        public string? CaseName { get; set; }
        public string? CaseNumber { get; set; }

        public Guid? LKSecertLevelId { get; set; }
        // أسانيد

        // مرحلة القضية
        public Guid? LKPleadingStageId { get; set; }  // مرحلة الترافع 
        public Guid? LKCaseStatusId { get; set; } // حالة القضيه 
        public ExectionDocument? ExectionDocument { get; set; } // سند التنفيذ
        [PreventInjection(allowNewLines: true)]
        public string? JudgmentNumber { get; set; }
        // البيانات المكمله
        public Guid? LKCourtTypeId { get; set; } // المحكمة
        public Guid? LKLawsuitTypeId { get; set; } // نوع الدعوي
        public DateTime LawsuitDate { get; set; }  // عام الدعوى
        [PreventInjection(allowNewLines: true)]
        public string? Judgment { get; set; }     // المبلغ المطالبة

        // المواضيع والاسانيد
        [PreventInjection(allowNewLines: true)]
        public string? SummaryOfTheLawsuit { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? LawsuitDescription { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Attribution { get; set; }
        // التصنيفات والكلمات الافتتاحية
        public List<Guid> CategoryIds { get; set; } = new List<Guid>();
        public List<Guid> OpeningKeyIds { get; set; } = new List<Guid>();

        // طلبات الدعوى
        [PreventInjection(allowNewLines: true)]
        public List<LawsuitRequestDto>? LawsuitRequestsDto { get; set; }

        public List<CaseAttchmentsDto> CaseAttchments { get; set; } = new List<CaseAttchmentsDto>();

        public List<InsertCaseRelationRequest>? CaseRelations { get; set; }

        [PreventInjection]
        public string? Code { get; set; }

    }

    public class CaseAttchmentsDto
    {
        //[PreventInjection(allowNewLines: true)]
        public string? Name { get; set; }
        public IFormFile Attchment { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Description { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
        public Guid? LkSecretLevelId { get; set; }

    }

    public class InsertCaseRelationRequest
    {
        public string RelatedReferenceId { get; set; }
        public CaseRelationReference CaseRelationReference { get; set; }
    }
    public class LawsuitRequestDto
    {
        [PreventInjection(allowNewLines: true)]
        public string? LawsuitRequest { get; set; }
    }

}
