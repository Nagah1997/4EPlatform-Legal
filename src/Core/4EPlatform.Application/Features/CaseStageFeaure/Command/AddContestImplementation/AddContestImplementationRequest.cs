
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddContestImplementation
{

    // اضافة منازعة تنفيذ
    public class AddContestImplementationRequest
    {
        public Guid CaseId { get; set; }

        public SourceType SourceType { get; set; }

        // ================== مشترك ==================
        public Guid? CourtAreaId { get; set; }   //  الدائرة
        [PreventInjection(allowNewLines: true)]
        public string? JudgementName { get; set; }

        // ================== خاص بالخصوم ==================
        public IFormFile? File { get; set; } // صحيفة المنازعة

        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public DateTime? DateExchangeMemo { get; set; }// تاريخ انتهاء تبادل المذكرات  

        // ================== خاص بالديوان ==================
        public Guid? TemplateId { get; set; } // نموذج المنازعة
        [PreventInjection(allowNewLines: true)]
        public string? Notes { get; set; }

        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; } = string.Empty;
        public List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();
    }
}
