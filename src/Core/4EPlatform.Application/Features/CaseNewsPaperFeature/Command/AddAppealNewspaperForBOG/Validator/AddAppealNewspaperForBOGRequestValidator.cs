using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddAppealNewspaperForBOG.Validator
{
    public class AddAppealNewspaperForBOGRequestValidator : AbstractValidator<AddAppealNewspaperForBOGRequest>
    {
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public AddAppealNewspaperForBOGRequestValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.stringLocalizer = stringLocalizer;

            RuleFor(x => x.CaseId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseIdRequired"]);

           
        }
    }
}
