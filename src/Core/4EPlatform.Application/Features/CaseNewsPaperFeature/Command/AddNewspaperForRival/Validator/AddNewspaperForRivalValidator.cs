using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaperForRival.Validator
{
    public class AddNewspaperForRivalValidator : AbstractValidator<AddNewspaperForRivalRequest>
    {
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public AddNewspaperForRivalValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.stringLocalizer = stringLocalizer;

            RuleFor(x => x.CaseId)
             .NotEmpty()
             .WithMessage(stringLocalizer["CaseIdRequired"]);

           
            

        }
    }
}
