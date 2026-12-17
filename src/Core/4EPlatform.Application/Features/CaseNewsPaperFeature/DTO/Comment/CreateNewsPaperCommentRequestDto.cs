namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment
{
    public class CreateNewsPaperCommentRequestDto
    {
        public Guid NewsPaperId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Comment { get; set; }
        public List<Guid>? UserIds { get; set; }

    }
}
