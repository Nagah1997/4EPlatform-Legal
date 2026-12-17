using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass
{
    public class GetAllCasesResponse
    {
        public Guid Id { get; set; }
        public string? CaseName { get; set; }

        public string? Code { get; set; }                        // رقم القضية / الطلب
        public string? Judgment { get; set; }                    // منطوق الحكم مخصتر
        public bool? IsClaimed { get; set; }                      // صفة الديوان
        public List<CaseStatus>? CaseStatus { get; set; }  // الحالة النسبية

        public List<CaseStatus> NewsPaperCaseStatus = new List<CaseStatus>();

        public CaseStatus CaseStatuForCase { get; set; }

        public PleadingStatus? PleadingStatus { get; set; }       // حالة الترافع
        public ExecutionStatus? ExecutionStatus { get; set; }     // حالة التنفيذ
        public DateTime? LawsuitDate { get; set; }
        public TeamMemberType? CurrentTeamMemberType { get; set; }



        public string? NumberOfHours { get; set; }               // عدد الساعات

        // مرحلة الترافع الحالية
        public CurrentCaseStatusDto? currentCaseStatusDto { get; set; } = new();

        public CurrentPleadingStageDto? currentPleadingStageDto { get; set; } = new();     // مرحلة الترافع / التنفيذ الحالية


        // جهة القضية

        public CaseDirectionDto? caseDirectionDto { get; set; } = new();     // جهة القضية

        // نوع الدعوي
        public LawsuitTypeDto? lawsuitTypeDto { get; set; } = new();     // نوع الدعوي

        // فريق العمل
        public List<CaseTeamMemberDto> TeamMembers { get; set; } = new();
        // مدعي و مدعي عليه
        public List<AllCasePersonDto> CasePerson { get; set; } = new();
        public List<CurrentOwners> CurrentOwners { get; set; } = new();
        public List<AllCaseCategoryDto> CaseCategories { get; set; } = new();

        public DateTime? JudgmentDate { get; set; }  // تاريخ الحكم

        // نوع المحكمة
        public CourtTypeDto? courtTypeDto { get; set; } = new();     // نوع المحكمة


        public CaseResult? caseResult { get; set; }     // نتيجة القضية

        public AppelData? appelData { get; set; }
        public Elementarydata? elementarydata { get; set; }
        public Highdata? highdata { get; set; }

        public bool isdelation { get; set; }
        public DateTime CaseDate { get; set; }

        public TimeSpan? Regularperiod { get; set; }
        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }
        public SessionAndTime? sessionAndTime { get; set; } = new SessionAndTime();
        public CaseByIdRegulatoryDurationDto? CaseByIdRegulatoryDurations { get; set; } // المدد النظامية
        public string? JudgmentComment { get; set; } // منطوق الحكم 

    }
    public class CurrentOwners
    {
        public Guid? CurrentOwnerId { get; set; }
        public string? CurrentOwnerName { get; set; }
        public string? CurrentOwnerImg { get; set; }
        public int? CurrentOwnerType { get; set; }
    }

    public class CaseTeamMemberDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public int Index { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public int MemberWeight { get; set; }
        public bool IsActive { get; set; }
        public CaseMemberProgress CaseMemberProgress { get; set; }
    }

    public class AllCasePersonDto
    {
        public Guid Id { get; set; }
        public CasePersonType CasePersonType { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? IdentityNumber { get; set; }
    }
    public class AppelData
    {
        public string? AppealNumber { get; set; }        // رقم الاستئناف

        public DateTime? AppealDate { get; set; }        // تاريخ الاستئناف

    }
    public class Elementarydata
    {
        public string? ElementaryNumber { get; set; }    // رقم الابتدائية

        public DateTime? ElementaryDate { get; set; }        // تاريخ الابتدائية

    }
    public class Highdata
    {
        public string? HighNumber { get; set; }    // رقم الاعتراض

        public DateTime? HighDate { get; set; }        // تاريخ الاعتراض

    }
    public class CurrentPleadingStageDto
    {
        public Guid? CurrentPleadingStageId { get; set; }        // مرحلة الترافع / التنفيذ
        public string? CurrentPleadingStageAr { get; set; }        // مرحلة الترافع / التنفيذ
        public string? CurrentPleadingStageEn { get; set; }        // مرحلة الترافع / التنفيذ    }
    }

    public class CaseDirectionDto
    {
        public Guid? CaseDirectionId { get; set; }           // جهة القضية (Guid)
        public string? CaseDirectionEn { get; set; }        // جهة القضية 
        public string? CaseDirectionAr { get; set; }

    }

    public class LawsuitTypeDto
    {
        public Guid? LawsuitTypeId { get; set; }           // نوع الدعوي (Guid)
        public string? LawsuitTypeEn { get; set; }        // نوع الدعوي
        public string? LawsuitTypeAr { get; set; }


    }

    public class CourtTypeDto
    {
        public Guid? CourtTypeId { get; set; }           // نوع المحكمة (Guid)
        public string? CourtTypeEn { get; set; }        // نوع المحكمة 
        public string? CourtTypeAr { get; set; }

    }

    public class CurrentCaseStatusDto
    {
        public Guid? CurrentCaseStatusId { get; set; }           // حالة القضية (Guid)
        public string? CaseStatusEn { get; set; }        // حالة القضية 
        public string? CaseStatusAr { get; set; }


    }

    public class SessionAndTime
    {
        public DateTime? SessionDate { get; set; }        // تاريخ الجلسة
        public TimeSpan? SessionTime { get; set; }        // وقت الجلسة
    }
    public class CaseCategoryDto
    {
        public Guid CategoryId { get; set; }
        public string? CategoryNameAr { get; set; }
        public string? CategoryNameEn { get; set; }
    }
}