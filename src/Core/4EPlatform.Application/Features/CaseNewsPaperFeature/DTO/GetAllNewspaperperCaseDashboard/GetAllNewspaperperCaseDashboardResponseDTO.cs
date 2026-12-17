namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.GetAllNewspaperperCaseDashboard
{
    public class GetAllNewspaperperCaseDashboardResponseDTO
    {
        public Guid? Id { get; set; }
        public Guid? caseID { get; set; }
        public string? Name { get; set; }                                           // اسم الصحيفة
        public CaseNewsPaperType? CaseNewsPaperType { get; set; }                   // نوع الصحيفة
        public CaseStatus? CaseStatus { get; set; }                                // حالة الصحيفة
        public SourceType? SourceType { get; set; }                               // مصدر الصحيفة
        public string? FileUrl { get; set; }                                    // رابط الملف
        public int? CreatedFrom { get; set; }                                   //  منذ متى تم انشاء الصحيفة
        public PleadingData? pleadingData { get; set; }                        //  مذكرة ايه او صحيفة ايه 
        public string? CaseName { get; set; }                                 // اسم القضية
        public int? RegulatoryDuration { get; set; }                         // المدة النظامية للصحيفة
        public String? RegulatoryDurationNameEn { get; set; }                         // المدة النظامية للصحيفة
        public String? RegulatoryDurationNameArNameAr { get; set; }                         // المدة النظامية للصحيفة
        public RegulatoryDurationType? regulatoryDurationType { get; set; }        // المدة النظامية للصحيفة
        public bool? IsReplayed { get; set; }                               // هل تم الرد عليها ام لا

        public DateTime? DepositDate { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? ApprovalDate { get; set; }


        public TeamMemerInfo? createdByData { get; set; }                               // من انشاء الصحيفة
        public List<TeamMemerInfo>? teamMemerInfos { get; set; } = new List<TeamMemerInfo>(); // اعضاء الفريق المرتبطين بالصحيفة

    }


}
