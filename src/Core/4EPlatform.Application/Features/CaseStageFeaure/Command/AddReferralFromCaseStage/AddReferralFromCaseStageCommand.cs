using _4EPlatform.Application.Features.CaseStageFeaure.DTO.AddReferralFromCaseStageDTOS;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddReferralFromCaseStage
{
    public class AddReferralFromCaseStageCommand : IRequest<Result<AddReferralFromCaseStageResponse>>
    {
        public AddReferralFromCaseStageDTO _PostReferralDTO { get; set; }

        public AddReferralFromCaseStageCommand(AddReferralFromCaseStageDTO postReferralDTO)
        {
            _PostReferralDTO = postReferralDTO;
        }
    }
}