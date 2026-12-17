using _4EPlatform.Application.Features.CaseStageFeaure.Command.PreparationOfPetitionNewspaper;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation
{
    public class PreparationOfPetitionNewspaperValidation : AbstractValidator<PreparationOfPetitionNewspaperCommand>
    {
        public PreparationOfPetitionNewspaperValidation(IStringLocalizer<SharedResource> shareLocalizer)
        {
            RuleFor(x => x.Request.CaseStageId)
                .NotEmpty()
                .WithMessage(shareLocalizer["CaseStageIdRequired"]);

            RuleFor(x => x.Request.pleadingStageId)
                .NotEmpty()
                .WithMessage(shareLocalizer["pleadingStageIdRequired"]);
        }
    }
}
