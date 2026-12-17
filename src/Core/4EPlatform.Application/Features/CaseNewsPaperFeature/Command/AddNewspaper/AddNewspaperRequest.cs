using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaper
{
    public class AddNewspaperRequest
    {
        [PreventInjection(allowNewLines: true)]
        public string? Name { get; set; }
        public Guid CaseId { get; set; }
        public Guid? TemplateId { get; set; }
        
        [ScriptEditor]
        public string? NewsPaperTemplateContent { get; set; }
        public Guid CaseStageId { get; set; }
        public Guid? CaseStageSessionId { get; set; }
        [ScriptEditor]
        public string? FieldContained { get; set; } // الحقول الموجودة في الصحيفة
        public IFormFile? Attachment { get; set; }
        public SourceType ? SourceType { get; set; }= Domain.SourceType.BOG;
        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; } 
        public List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();
    }
}
