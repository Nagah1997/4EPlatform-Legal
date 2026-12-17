
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddProcedure
{
    public class AddProcedureRequest
    {
        public Guid CaseStageId { get; set; }
        public Guid? ExecutionProccessId { get; set; }
        public Guid? TemplateId { get; set; }
       
        [ScriptEditor]
        public string? NewsPaperTemplateContent { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Note { get; set; }
        public SourceType? SourceType { get; set; }
        public IFormFile? ProcedureAttachement { get; set; }
        public List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();
    }
}
