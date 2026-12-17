namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePassingRefferal
{
    public class CreatePassingRefferalCommand : IRequest<Result<CreatePassingRefferalResponse>>
    {
        public CreatePassingRefferalRequest request { get; set; }

        public CreatePassingRefferalCommand(CreatePassingRefferalRequest createPassingRefferalRequest)
        {
            request = createPassingRefferalRequest;
        }
    }
}
