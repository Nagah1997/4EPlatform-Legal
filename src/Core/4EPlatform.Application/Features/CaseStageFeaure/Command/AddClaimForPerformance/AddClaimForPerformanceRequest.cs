using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddClaimForPerformance
{
    public class AddClaimForPerformanceRequest
    {
        public Guid CaseId { get; set; }
        public Guid? TemplateId { get; set; }
        [ScriptEditorAttribute]
        public string? NewsPaperTemplateContent { get; set; }
        public List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();
    }
}
