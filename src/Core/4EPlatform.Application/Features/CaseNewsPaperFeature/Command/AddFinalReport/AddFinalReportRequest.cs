using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddFinalReport
{
    public class AddFinalReportRequest
    {
        [PreventInjection(allowNewLines: true)]
        public string? Name { get; set; }
        public Guid CaseId { get; set; }
        public Guid? TemplateId { get; set; }
        [ScriptEditor]
        public string? NewsPaperTemplateContent { get; set; }
        public List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();
    }
}