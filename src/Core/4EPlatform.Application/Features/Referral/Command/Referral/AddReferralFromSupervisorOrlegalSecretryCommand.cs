using _4EPlatform.Application.Features.Referral.DTO;

namespace _4EPlatform.Application.Features.Referral.Command.Referral
{
    public class AddReferralFromSupervisorOrlegalSecretryCommand : IRequest<Result<AddReferralFromSupervisorOrlegalSecretryResponse>>
    {
        public AddReferralFromSupervisorToStudyDTO _PostReferralDTO { get; set; }

        public AddReferralFromSupervisorOrlegalSecretryCommand(AddReferralFromSupervisorToStudyDTO postReferralDTO)
        {
            _PostReferralDTO = postReferralDTO;
        }
    }
}
