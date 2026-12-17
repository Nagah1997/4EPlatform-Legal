using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperComments
{
    public class GetNewsPaperCommentsResponse
    {
        public List<GetNewsPaperCommentResponseDto> Comments { get; set; }

        public ResponsePagination ResponsePagination { get; set; } = new ResponsePagination();

    }
}
