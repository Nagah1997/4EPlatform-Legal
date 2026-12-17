using _4EPlatform.Application.Features.CaseStageFeaure.Command.AddClaimForPerformanceForBOG;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation
{
    public class AddClaimForPerformanceForBOGValidation : AbstractValidator<AddClaimForPerformanceForBOGCommand>
    {
        public AddClaimForPerformanceForBOGValidation(IStringLocalizer<SharedResource> shareLocalizer)
        {
            RuleFor(x => x.Request.CaseId)
                .NotEmpty()
                .WithMessage(shareLocalizer["CaseIdRequired"]);
        }
    }
}
