namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferral
{
    public class CreatePublicReferralCommand : IRequest<Result<CreatePublicReferralResponse>>
    {
        public CreatePublicReferralRequest _createNewsPaperCommentsRequest { get; set; }
        public CreatePublicReferralCommand(CreatePublicReferralRequest CreateNewsPaperCommentsRequest)
        {
            _createNewsPaperCommentsRequest = CreateNewsPaperCommentsRequest;
        }

    }
}
