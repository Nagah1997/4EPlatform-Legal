namespace _4EPlatform.Application.Features.pleadingFeatures.Query.ParentClass
{
    public class GetAllpleadingRequest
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

        public pleadingType? pleadingType { get; set; }
        public PleadingData? PleadingData { get; set; }

    }
}
