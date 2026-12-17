using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperComments;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperCommentsForShare
{
    public class CreateNewsPaperCommentsForShareCommand : IRequest<Result<CreateNewsPaperCommentsResponse>>
    {
        public CreateNewsPaperCommentsRequest _createNewsPaperCommentsRequest { get; set; }
        public CreateNewsPaperCommentsForShareCommand(CreateNewsPaperCommentsRequest CreateNewsPaperCommentsRequest)
        {
            _createNewsPaperCommentsRequest = CreateNewsPaperCommentsRequest;
        }

    }
}
