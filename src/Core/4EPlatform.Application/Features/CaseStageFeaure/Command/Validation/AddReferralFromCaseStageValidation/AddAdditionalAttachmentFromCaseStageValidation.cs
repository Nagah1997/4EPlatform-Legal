using _4EPlatform.Application.Features.CaseStageFeaure.DTO.AddReferralFromCaseStageDTOS;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation.AddReferralFromCaseStageValidation
{
    public class AddAdditionalAttachmentFromCaseStageValidation : AbstractValidator<List<AddAdditionalAttachmentFromCaseStageDTO>>
    {
        public AddAdditionalAttachmentFromCaseStageValidation(IStringLocalizer<SharedResource> shareLocalizer)
        {
            RuleFor(x => x.Select(a => a.LkSecretLevelId))
                .NotEmpty()
                .WithMessage(shareLocalizer["LkSecretLevelIdRequired"]);

            RuleFor(x => x.Select(a => a.LkAttachmentTypeId))
                .NotEmpty()
                .WithMessage(shareLocalizer["LkAttachmentTypeIdRequired"]);



        }
    }
}
