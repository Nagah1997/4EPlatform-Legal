using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.CreateFullCase
{
    public class CreateTeamDetailsRequestValidator : AbstractValidator<CreateTeamDetailsRequest>
    {
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public CreateTeamDetailsRequestValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.stringLocalizer = stringLocalizer;
            RuleFor(x => x.CaseWeight)
                .GreaterThan(0)
                .WithMessage(stringLocalizer["CaseWeightMustBeGreaterThanZero"]);
        }
    }
}
