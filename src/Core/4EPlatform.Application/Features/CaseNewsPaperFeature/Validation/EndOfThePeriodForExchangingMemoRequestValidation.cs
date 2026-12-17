using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.EndOfThePeriodForExchangingMemo;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Validation
{
    internal class EndOfThePeriodForExchangingMemoRequestValidation : AbstractValidator<EndOfThePeriodForExchangingMemoRequest>
    {
        private readonly IStringLocalizer<SharedResource> _localizer;

        public EndOfThePeriodForExchangingMemoRequestValidation(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;

            RuleFor(x => x.SessionId).NotEmpty().WithMessage(_localizer["SessionIdIsRequired"]);
            RuleFor(x => x.CaseStageId).NotEmpty().WithMessage(_localizer["CaseStageIdIsRequired"]);

        }
    }
}
