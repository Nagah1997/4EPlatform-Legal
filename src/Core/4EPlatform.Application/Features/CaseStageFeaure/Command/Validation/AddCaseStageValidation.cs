using _4EPlatform.Application.Features.CaseStageFeaure.DTO;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation
{
    public class AddCaseStageValidation : AbstractValidator<AddCaseStageFromSecrterDTO>
    {
        public AddCaseStageValidation(IStringLocalizer<SharedResource> shareLocalizer)
        {
            RuleFor(x => x.CaseID)
                .NotEmpty()
                .WithMessage(shareLocalizer["CaseIdRequired"]);

            RuleFor(x => x.PleadingID)
                .NotEmpty()
                .WithMessage(shareLocalizer["PleadingIdRequired"]);

            RuleFor(x => x.ExectionDocument)
                .NotEmpty()
                .WithMessage(shareLocalizer["ExectionDocumentRequired"]);

            RuleFor(x => x.Isclaimed)
                .NotEmpty()
                .WithMessage(shareLocalizer["IsclaimedRequired"]);

        }
    }
}
