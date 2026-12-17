using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperComments
{
    public class GetNewsPaperCommentsQuery : IRequest<Result<GetNewsPaperCommentsResponse>>
    {
        public GetNewsPaperCommentRequestDto _createNewsPaperCommentsRequest { get; set; }
        public GetNewsPaperCommentsQuery(GetNewsPaperCommentRequestDto CreateNewsPaperCommentsRequest)
        {
            _createNewsPaperCommentsRequest = CreateNewsPaperCommentsRequest;
        }

    }
}
