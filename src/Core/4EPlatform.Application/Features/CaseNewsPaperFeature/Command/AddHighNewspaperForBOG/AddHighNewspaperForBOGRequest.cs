using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForBOG
{
    public class AddHighNewspaperForBOGRequest
    {
        public Guid CaseId { get; set; }
        public Guid CaseStageId { get; set; }
        public bool IsExecution { get; set; }
        public Guid CourtAreaId { get; set; }
        public Guid? TemplateId { get; set; }
        [ScriptEditorAttribute]
        public string? NewsPaperTemplateContent { get; set; }
        [ScriptEditorAttribute]
        public string? FieldContained { get; set; } // الحقول الموجودة في الصحيفة
        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; }
        public List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();
    }
}
