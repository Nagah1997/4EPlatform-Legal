using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddMemo
{
    public class AddMemoRequest
    {
        [PreventInjection(allowNewLines: true)]
        public string? Name { get; set; }
        public Guid CaseId { get; set; }
        public SourceType SourceType { get; set; }
        public CaseNewsPaperType CaseNewsPaperType { get; set; }
        public ReplyType? ReplyType { get; set; }
        public Guid? TemplateId { get; set; }

        [ScriptEditor]
        public string? NewsPaperTemplateContent { get; set; }
        public Guid CaseStageId { get; set; }
        public Guid? CaseStageSessionId { get; set; }
        public IFormFile? RivalAttachment { get; set; }
        public Guid? CurruntMemoId { get; set; }
        public List<Guid> CaseNewspaperIds { get; set; } = new();

        [ScriptEditor]
        public string? FieldContained { get; set; } // الحقول الموجودة في الصحيفة
        public List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments { get; set; } = new List<CaseNewsPaperDepartmentRequsetDto>();

    }


}
