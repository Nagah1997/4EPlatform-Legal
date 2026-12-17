using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperComments
{
    public class CreateNewsPaperCommentsRequest
    {
        public CreateNewsPaperCommentRequestDto Dto { get; set; }

        public CreateNewsPaperCommentsRequest(CreateNewsPaperCommentRequestDto dto)
        {
            Dto = dto;
        }

    }
}
