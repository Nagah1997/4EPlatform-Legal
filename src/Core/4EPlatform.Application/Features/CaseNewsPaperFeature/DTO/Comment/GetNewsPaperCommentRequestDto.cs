namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment
{
    public class GetNewsPaperCommentRequestDto
    {
        public Guid NewsPaperId { get; set; }

        [PreventInjection(allowNewLines: true)]
        public string ? Search {  get; set; }
        public CommentType commentType { get; set; }
        public int ReferalPageNumber { get; set; } = 1;
        public int ReferalPageSize { get; set; } = 10;


    }
}
