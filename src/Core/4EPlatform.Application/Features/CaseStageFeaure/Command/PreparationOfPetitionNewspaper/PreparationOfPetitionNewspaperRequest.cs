namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.PreparationOfPetitionNewspaper
{
    public class PreparationOfPetitionNewspaperRequest
    {
        public Guid CaseStageId { get; set; }
        public Guid? TemplateId { get; set; }
      
        [ScriptEditor]
        public string? NewsPaperTemplateContent { get; set; }
        public Guid? CourtAreaId { get; set; }

        public Guid pleadingStageId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; } = string.Empty;
    }
}
