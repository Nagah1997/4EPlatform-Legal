using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddAppealNewspaperForBOG
{
    public class AddAppealNewspaperForBOGRequest
    {
        public Guid CaseId { get; set; }
        public Guid CaseStageId { get; set; }
        public bool IsExecution { get; set; }
        public Guid CourtAreaId { get; set; }
        public Guid? TemplateId { get; set; }
        [ScriptEditorAttribute]
        public string? NewsPaperTemplateContent { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; }
        public List<CaseNewsPaperDepartmentRequsetDto> CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();
    }
}
