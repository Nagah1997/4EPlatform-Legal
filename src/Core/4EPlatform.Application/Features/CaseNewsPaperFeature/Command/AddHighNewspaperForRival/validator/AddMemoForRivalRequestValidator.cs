using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForRival.validator
{
    public class AddMemoForRivalRequestValidator : AbstractValidator<AddHighNewspaperForRivalRequest>
    {
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public AddMemoForRivalRequestValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.stringLocalizer = stringLocalizer;

            RuleFor(x => x.CaseId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseIdRequired"]);

           
        }
    }
}
