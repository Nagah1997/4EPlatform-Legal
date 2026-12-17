namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperPreviosVersion
{
    public class CreateNewsPaperPreviosVersionCommand : IRequest<Result<CreateNewsPaperPreviosVersionResponse>>
    {
        public CreateNewsPaperPreviosVersionRequest _createNewsPaperCommentsRequest { get; set; }
        public CreateNewsPaperPreviosVersionCommand(CreateNewsPaperPreviosVersionRequest CreateNewsPaperCommentsRequest)
        {
            _createNewsPaperCommentsRequest = CreateNewsPaperCommentsRequest;
        }

    }
}
