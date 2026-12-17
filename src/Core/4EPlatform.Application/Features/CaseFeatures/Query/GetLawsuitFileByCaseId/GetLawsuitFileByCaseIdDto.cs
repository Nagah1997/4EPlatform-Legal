using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;
using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetLawsuitFileByCaseId
{
    public class GetLawsuitFileByCaseIdDto
    {
        // بيانات القضية الأساسية
        public Guid CaseId { get; set; }
        public string? CaseName { get; set; }
        public string? Code { get; set; }


        // بيانات المدة النظامية
        public string? RegulatoryDurationName { get; set; }
        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }
        public SessionAndTime? NextSessionTime { get; set; }
        public CaseStatus? CaseStatus { get; set; }
        public PleadingStatus? PleadingStatus { get; set; }
        public ExecutionStatus? ExecutionStatus { get; set; }
        public CurrentPleadingStageDto? currentPleadingStageDto { get; set; } = new();     // مرحلة الترافع / التنفيذ الحالية
        public GetCaseByIdLKCaseStatusDto? LKCaseStatus { get; set; }

        public string? TracsactionNumber { get; set; }
        public DateTime? CreationDate { get; set; }
        public string? LawsuitTypeName { get; set; }
        public string? LawsuitTypeNameEn { get; set; }
        //public Guid? LKLawsuitTypeId { get; set; }


        public Guid? LKSecertLevelId { get; set; }
        public string? SecretLevelNameAr { get; set; } // مستوى السرية
        public string? SecretLevelNameEn { get; set; } // مستوى السرية

        public List<CaseRelation>? caseRelations { get; set; } 
        public int Weight { get; set; }


        public string? SummaryOfTheLawsuit { get; set; }
        public string? LawsuitDescription { get; set; }
        public string? Judgment { get; set; }

        // بيانات المحكمة
        public CourtTypeDto? courtTypeDto { get; set; } = new();     // نوع المحكمة
        public CaseDirectionDto? caseDirectionDto { get; set; } = new();     // جهة القضية



        public AppelData? appelData { get; set; }
        public Elementarydata? elementarydata { get; set; }
        public Highdata? highdata { get; set; }

        public DateTime? LawsuitDate { get; set; }

        public List<LawsuitRequestData>? LawsuitRequests { get; set; } = new List<LawsuitRequestData>(); // طلبات الدعوى

        // المرفقات
        public List<AttachmentDto> Attachments { get; set; } = new();


        // الملاحظات العامة
        public List<string> CaseGeneralNotes { get; set; } = new();
    }
}
