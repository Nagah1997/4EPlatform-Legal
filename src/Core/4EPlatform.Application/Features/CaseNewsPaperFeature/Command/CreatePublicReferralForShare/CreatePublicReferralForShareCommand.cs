using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferral;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferralForShare
{
    public class CreatePublicReferralForShareCommand : IRequest<Result<CreatePublicReferralResponse>>
    {
        public CreatePublicReferralRequest _createNewsPaperCommentsRequest { get; set; }
        public CreatePublicReferralForShareCommand(CreatePublicReferralRequest CreateNewsPaperCommentsRequest)
        {
            _createNewsPaperCommentsRequest = CreateNewsPaperCommentsRequest;
        }

    }
}
