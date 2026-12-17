using _4EPlatform.Application.Features.CaseStageFeaure.DTO.AddReferralFromCaseStageDTOS;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation.AddReferralFromCaseStageValidation
{
    public class AddReferralFromCaseStageDTOValidation : AbstractValidator<AddReferralFromCaseStageDTO>
    {
        public AddReferralFromCaseStageDTOValidation(IStringLocalizer<SharedResource> shareLocalizer)
        {
            RuleFor(x => x.CaseStageID)
                .NotEmpty()
                .WithMessage(shareLocalizer["CaseStageIDRequired"]);

            RuleFor(x => x.CaseID)
                .NotEmpty()
                .WithMessage(shareLocalizer["CaseIDRequired"]);


        }
    }
}
