using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaper.Validator
{
    public class AddNewspaperRequestValidator : AbstractValidator<AddNewspaperRequest>
    {
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public AddNewspaperRequestValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.stringLocalizer = stringLocalizer;
            RuleFor(x=>x.TemplateId)
                .NotEmpty()
                .WithMessage(stringLocalizer["TemplateIdRequired"])
                .When(x => x.SourceType == SourceType.BOG);
            RuleFor(x => x.CaseId)
              .NotEmpty()
              .WithMessage(stringLocalizer["CaseIdRequired"]);

            RuleFor(x => x.CaseStageId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseStageIdRequired"]);

            RuleFor(x => x.Attachment)
                .NotEmpty()
                .WithMessage(stringLocalizer["AttachmentFileIsRequired"])
                .When(x => x.SourceType == SourceType.Rival);

            
        }
    }
}
