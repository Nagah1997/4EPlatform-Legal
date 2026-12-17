using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForBOG.Validator
{
    public class AddHighNewspaperForBOGRequestValidator : AbstractValidator<AddHighNewspaperForBOGRequest>
    {
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public AddHighNewspaperForBOGRequestValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.stringLocalizer = stringLocalizer;

            RuleFor(x => x.CaseId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseIdRequired"]);

            
        }
    }
}
