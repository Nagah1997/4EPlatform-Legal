using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById
{
    public class GetCaseByIdDto
    {
        public string? SummaryOfTheLawsuit { get; set; } //ملخص الدعوى
        public TeamMemberType? CurrentTeamMemberType { get; set; }
        public TeamMemberType? InprogressTeamMemberType { get; set; }
        public UserCaseStatus? UserCaseStatus { get; set; }
        public Guid? CurrentPleadingStageId { get; set; }        // مرحلة الترافع / التنفيذ
        public string? CurrentPleadingStageAr { get; set; }        // مرحلة الترافع / التنفيذ
        public string? CurrentPleadingStageEn { get; set; }        // مرحلة الترافع / التنفيذ
        public DateTime? CreatedOn { get; set; }
        public TeamMemberChangeType? TeamMemberChangeType { get; set; }
        public bool? IsRepresntor { get; set; }
        public string? LawsuitDescription { get; set; } //موضوع الدعوى
        public Guid? LKSecertLevelId { get; set; }
        public DateTime? SessionDate { get; set; } // تاريخ الجلسة
        public string? CaseName { get; set; } // أسانيد
        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }
        public string? Attribution { get; set; } // أسانيد
        public string? TracsactionNumber { get; set; } // رقم المعاملة
        public Guid? TransactionId { get; set; }
        public string? Code { get; set; }
        public int? Weight { get; set; }
        public CaseResult? CaseResult { get; set; }
        public DateTime? LawsuitDate { get; set; } // تاريخ الدعوى
        public string? Judgment { get; set; } // الحكم
        public Guid? LKLawsuitTypeId { get; set; }
        public string? LKLawsuitTypeNameAr { get; set; } // نوع الدعوى
        public string? LKLawsuitTypeNameEn { get; set; }
        public Guid? LKCourtTypeId { get; set; }
        public string? LKCourtTypeNameAr { get; set; } // نوع المحكمة
        public string? LKCourtTypeNameEn { get; set; }
        public string? CaseDirectionNameAr { get; set; } // جهة التقاضي
        public string? CaseDirectionNameEn { get; set; }
        public CaseStatus? CaseStatus { get; set; } // حالة القضية
        public List<CaseStatus>? AllStatus { get; set; } // حالة القضية
        public PleadingStatus? PleadingStatus { get; set; } // حالة الترافع
        public ExecutionStatus? ExecutionStatus { get; set; } // حالة التنفيذ
        public bool? IsClaimed { get; set; }  //  مدعي عليه او مدعي
        public int? RelatedCasesCount { get; set; } // عدد القضايا ذات الصلة
        public int? RelatedStudiesCount { get; set; } // عدد الدراسات ذات الصلة
        public int? RelatedTransactionsCount { get; set; } // عدد المعاملات ذات الصلة
        public int? RelatedTasksCount { get; set; } // عدد المهام ذات الصلة
        public string? SecretLevelNameAr { get; set; } // مستوى السرية
        public string? SecretLevelNameEn { get; set; } // مستوى السرية
                                                       // public List<string>? CaseNumbers { get; set; } // أرقام القضايا
        public List<LawsuitRequestData>? LawsuitRequests { get; set; } = new List<LawsuitRequestData>(); // طلبات الدعوى
        public GetCaseByIdLKCaseStatusDto? LKCaseStatus { get; set; }
        public CaseByIdRegulatoryDurationDto? CaseByIdRegulatoryDurations { get; set; } // المدد النظامية
        public CaseByIdPleadingStageDto? PleadingStage { get; set; }
        public List<CaseNumbersDto>? CaseNumbers { get; set; } = new List<CaseNumbersDto>();

        public List<CasePersonDto>? CasePersons { get; set; } = new List<CasePersonDto>();
        public List<CaseByIdCategoryDto>? CaseCategories { get; set; } = new List<CaseByIdCategoryDto>();
        public List<CaseByIdOpeningKeyDto>? CaseOpeningKeys { get; set; } = new List<CaseByIdOpeningKeyDto>();
        public List<CaseByIdCompleteDataDto>? CaseByIdCompleteData { get; set; } = new List<CaseByIdCompleteDataDto>(); //بيانات الاستكمال

        public TimeSpan? SessionTime { get; set; } // وقت الجلسة

        // transaction Data 
        public string? LK_SubjectNatureId { get; set; }
        public string? LK_SubjectNatureCode { get; set; }
        public string? LK_SubjectNatureEn { get; set; }
        public string? LK_SubjectNatureAr { get; set; }

    }

    public class LawsuitRequestData
    {
        public string? LawsuitRequest { get; set; } // طلبات الدعوى
        public Guid LawsuitId { get; set; } // طلبات الدعوى


    }
}
