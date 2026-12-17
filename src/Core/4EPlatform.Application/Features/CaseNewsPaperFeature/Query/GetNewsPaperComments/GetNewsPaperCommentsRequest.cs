using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperComments
{
    public class GetNewsPaperCommentsRequest
    {
        public GetNewsPaperCommentRequestDto Dto { get; set; }

        public GetNewsPaperCommentsRequest(GetNewsPaperCommentRequestDto dto)
        {
            Dto = dto;
        }

    }
}
