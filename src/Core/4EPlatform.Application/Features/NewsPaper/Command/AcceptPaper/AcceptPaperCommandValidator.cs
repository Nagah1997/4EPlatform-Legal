namespace _4EPlatform.Application.Features.NewsPaper.Command.AcceptPaper
{
    public class AcceptPaperCommandValidator : AbstractValidator<AcceptPaperCommand>
    {
        public AcceptPaperCommandValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.Request)
                .NotNull().WithMessage(localizer["RequestBodyCannotBeNull"]);

            RuleFor(x => x.Request)
                .SetValidator(new AcceptPaperRequestValidator(localizer)!)
                .When(x => x.Request != null);
        }
    }

    public class AcceptPaperRequestValidator : AbstractValidator<AcceptPaperRequest>
    {
        public AcceptPaperRequestValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.NewPaperId)
                .NotEmpty().WithMessage(localizer["NewsPaperIdRequired"]);

            RuleFor(x => x.CaseNumber)
                .NotEmpty().WithMessage(localizer["CaseNumberRequired"]);

            RuleFor(x => x.SessionDate)
                .NotEmpty().WithMessage(localizer["SessionDateRequired"]);

            RuleFor(x => x.SessionTime)
                .NotEqual(default(TimeSpan)).WithMessage(localizer["SessionTimeRequired"]);

            RuleFor(x => x.CourtAreaId)
                .NotEmpty().WithMessage(localizer["CourtAreaIdRequired"]);

            RuleFor(x => x.RegulatoryDuration)
                .NotEmpty().WithMessage(localizer["RegulatoryDurationRequired"]);
        }
    }
}
