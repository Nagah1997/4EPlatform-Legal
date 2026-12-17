using _4EPlatform.Application.Features.CaseStageFeaure.Command.TheProcessHasNotResumed;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation
{
    public class TheProcessHasNotResumedRequestValidation : AbstractValidator<TheProcessHasNotResumedRequest>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILoginUserValidation loginUserValidation;

        public TheProcessHasNotResumedRequestValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> shareLocalizer, ILoginUserValidation loginUserValidation)
        {
            this.unitOfWork = unitOfWork;
            this.loginUserValidation = loginUserValidation;

            RuleFor(x => x.CaseStageId)
                .NotEmpty()
                .WithMessage(shareLocalizer["CaseStageIdRequired"]);

        }
    }
}
