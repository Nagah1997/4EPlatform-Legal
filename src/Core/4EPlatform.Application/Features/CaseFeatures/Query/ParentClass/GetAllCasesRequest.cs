namespace _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass
{
    public class GetAllCasesRequest
    {
        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Search
        [PreventInjection]
        public string? Search { get; set; }



        // ===== Filter Modal =====

        // Row 1
        public bool? IsClaimed { get; set; }                    // صفة الديوان
        public Guid? CaseStatusId { get; set; }             // حالة القضية
        public Guid? LKPleadingStageId { get; set; }      // مرحلة الترافع / التنفيذ

        // Row 2
        // public string? Judgment { get; set; }                   // نتيجة القضية
        public PleadingStatus? PleadingStatus { get; set; }     // حالة الترافع
        public ExecutionStatus? ExecutionStatus { get; set; }   // حالة التنفيذ

        // Row 3
        public CaseStatus? CaseStatus { get; set; }               // الحالة النسبية
        public List<Guid>? UserIds { get; set; }                // فريق القضية

        public DateTime? JudgmentDateFrom { get; set; }         // من تاريخ الحكم
        public DateTime? JudgmentDateTo { get; set; }         // الي تاريخ الحكم 

        public DateTime? LawsuitDateFrom { get; set; }          // عام الدعوى من
        public DateTime? LawsuitDateTo { get; set; }            // عام الدعوى إلى
        public DateTime? AppealDateFrom { get; set; }           // عام الاستئناف من
        public DateTime? AppealDateTo { get; set; }             // عام الاستئناف إلى
        public DateTime? objectionDateFrom { get; set; }           // عام الاعتراض من
        public DateTime? objectionDateTo { get; set; }             // عام الاعتراض إلى

        public pleadingType? pleadingType { get; set; } // نوع المرافعة

        public PleadingData? pleadingData { get; set; } // نوع بيانات المرافعة

        public Guid? LKCaseDirectionId { get; set; }            // جهة التقاضي

        public Guid? CategoryId { get; set; }              // تصنيف الدعوى

        public Guid? CourtAreaId { get; set; }              // الدائرة

        public CaseResult? caseResult { get; set; }     // نتيجة القضية


    }
}
