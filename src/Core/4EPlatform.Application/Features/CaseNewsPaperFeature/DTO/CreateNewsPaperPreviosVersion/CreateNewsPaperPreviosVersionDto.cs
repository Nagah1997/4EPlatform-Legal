namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreateNewsPaperPreviosVersion
{
    public class CreateNewsPaperPreviosVersionDto
    {
        public Guid NewsPaperId { get; set; }
        [ScriptEditor]
        public string Comment { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? name { get; set; }


    }
}
