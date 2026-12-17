using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.UpdateNewsPaperTemplate
{
    public class UpdateNewsPaperTemplateRequest
    {
        public Guid? TemplateId { get; set; }
        
        [ScriptEditor]
        public string? NewsPaperTemplateContent { get; set; }
    
        [ScriptEditor]
        public string? OldNewsPaperTemplateContent { get; set; }

        public List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();

    }
}
