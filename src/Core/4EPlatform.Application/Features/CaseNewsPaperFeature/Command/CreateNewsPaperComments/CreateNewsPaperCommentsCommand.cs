namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperComments
{
    public class CreateNewsPaperCommentsCommand : IRequest<Result<CreateNewsPaperCommentsResponse>>
    {
        public CreateNewsPaperCommentsRequest _createNewsPaperCommentsRequest { get; set; }
        public CreateNewsPaperCommentsCommand(CreateNewsPaperCommentsRequest CreateNewsPaperCommentsRequest)
        {
            _createNewsPaperCommentsRequest = CreateNewsPaperCommentsRequest;
        }

    }
}
