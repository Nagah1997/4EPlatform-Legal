using _4EPlatform.Application.Features.CaseStageFeaure.Command.AddClaimForPerformance;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation
{
    public class AddClaimForPerformanceValidation : AbstractValidator<AddClaimForPerformanceCommand>
    {
        public AddClaimForPerformanceValidation(
            IStringLocalizer<SharedResource> shareLocalizer)
        {
            RuleFor(x => x.Request.CaseId)
                .NotEmpty()
                .WithMessage(shareLocalizer["CaseIdRequired"]);

            RuleFor(x => x.Request.TemplateId)
                .NotEmpty()
                .WithMessage(shareLocalizer["TemplateIdRequired"]);
        }
    }
}
