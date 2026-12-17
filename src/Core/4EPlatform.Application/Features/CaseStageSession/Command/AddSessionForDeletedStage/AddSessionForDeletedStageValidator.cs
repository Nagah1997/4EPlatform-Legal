namespace _4EPlatform.Application.Features.CaseStageSession.Command.AddSessionForDeletedStage
{
    public class AddSessionForDeletedStageValidator : AbstractValidator<AddSessionForDeletedStageRequest>
    {
        public AddSessionForDeletedStageValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.CaseStageId)
                .NotEmpty()
                .WithMessage(localizer["CaseStageIdRequired"]);

            RuleFor(x => x.CourtAreaId)
                .NotEmpty()
                .WithMessage(localizer["CourtAreaIdRequired"]);

            RuleFor(x => x.SessionDate)
                .NotEmpty()
                .WithMessage(localizer["SessionDateRequired"]);

            RuleFor(x => x.DateExchangeMemo)
                .NotEmpty()
                .WithMessage(localizer["DateExchangeMemoRequired"]);

            //RuleFor(x => x.JudgementName)
            //    .NotEmpty()
            //    .WithMessage(localizer["JudgementNameRequired"]);
        }
    }
}
