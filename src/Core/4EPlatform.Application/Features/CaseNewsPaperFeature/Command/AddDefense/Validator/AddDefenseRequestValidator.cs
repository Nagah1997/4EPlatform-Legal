using Azure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddDefense.Validator
{
    public class AddDefenseRequestValidator : AbstractValidator<AddDefenseRequest>
    {
        private readonly IStringLocalizer<SharedResource> localizer;

        public AddDefenseRequestValidator(IStringLocalizer<SharedResource> localizer)
        {
            this.localizer = localizer;
            RuleForEach(x=>x.defenses)
                .ChildRules(defense =>
                {
                    defense.RuleFor(x => x.DefenseTypeId)
                        .NotEmpty().WithMessage(localizer["DefenseTypeIdRequired"]);

                    defense.RuleFor(x => x.DefenseText)
                        .NotEmpty().WithMessage(localizer["DefenseTextRequired"]);
                        
                }).When(x=>x.defenses.Count != 0 && x.defenses.All(x => x.DefenseId == null));
        }
    }
}
