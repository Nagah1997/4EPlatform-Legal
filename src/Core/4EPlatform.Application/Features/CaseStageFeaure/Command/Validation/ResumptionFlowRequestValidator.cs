using _4EPlatform.Application.Features.CaseStageFeaure.Command.ResumptionFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation
{
    public class ResumptionFlowRequestValidator : AbstractValidator<ResumptionFlowRequest>
    {
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public ResumptionFlowRequestValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.stringLocalizer = stringLocalizer;

            RuleFor(x => x.CaseStageId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseStageIdRequired"]);

            RuleFor(x => x.Session)
                .NotEmpty()
                .WithMessage(stringLocalizer["SessionDetailsRequired"])
                .When(x => x.IsClaimed == false);

           RuleFor(x => x.Session.SessionDate)
                .NotEqual(default(DateTime))
                .WithMessage(stringLocalizer["InvalidSessionDate"])
                .When(x => x.IsClaimed == false && x.Session != null);

            RuleFor(x => x.Session.SessionTime)
                .NotEqual(default(TimeSpan))
                .WithMessage(stringLocalizer["InvalidSessionTime"])
                .When(x => x.IsClaimed == false && x.Session != null);
        }
    }
}
