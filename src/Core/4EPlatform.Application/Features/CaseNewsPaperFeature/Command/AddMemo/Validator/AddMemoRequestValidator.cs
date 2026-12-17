namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddMemo.Validator
{
    public class AddMemoRequestValidator : AbstractValidator<AddMemoRequest>
    {
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        public AddMemoRequestValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.stringLocalizer = stringLocalizer;

            RuleFor(x => x.TemplateId)
                .NotEmpty()
                .WithMessage(stringLocalizer["TemplateIdRequired"])
                .When(x=>x.SourceType == SourceType.BOG && x.ReplyType != ReplyType.FromCurruntMemo);
          
            RuleFor(x=>x.CaseId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseIdRequired"]);

            RuleFor(x => x.CaseStageId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseStageIdRequired"]);

            RuleFor(x => x.CaseNewsPaperType)
                .IsInEnum()
                .WithMessage(stringLocalizer["CaseNewsPaperTypeRequired"]);

            RuleFor(x => x.CaseStageId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseStageIdRequired"]);

            RuleFor(x => x.RivalAttachment)
                .NotEmpty()
                .WithMessage(stringLocalizer["RivalAttachmentReuired"])
                .When(x => x.SourceType != SourceType.BOG);

            RuleFor(x => x.CaseNewspaperIds)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseNewspaperRequired"])
                .When(x => x.SourceType == SourceType.BOG && x.CaseNewsPaperType == CaseNewsPaperType.ReplyMemo);

            RuleFor(x => x.ReplyType)
                .IsInEnum()
                .WithMessage(stringLocalizer["ReplyTypeRequired"])
                .When(x => x.SourceType == SourceType.BOG && x.CaseNewsPaperType == CaseNewsPaperType.ReplyMemo);

            RuleFor(x => x.CurruntMemoId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CurrentMemoIdRequired"])
                .When(x => x.SourceType == SourceType.BOG && x.ReplyType == ReplyType.FromCurruntMemo);
        }
    }
}
